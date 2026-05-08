using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using Unity.Cinemachine;

public class LockOnSystem : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float detectionRadius = 15f;
    [SerializeField] private float maxAngle = 60f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private LayerMask obstructionLayer;

    [Header("Camera")]
    [SerializeField] private Transform cameraTarget;
    [SerializeField] private float lockOnLookSpeed = 5f;
    [SerializeField] private Vector3 lockOnOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Target Switch")]
    [SerializeField] private float switchCooldown = 0.4f;
    [SerializeField] private float switchDeadzone = 0.5f;

    [Header("Auto Drop")]
    [SerializeField] private float losGracePeriod = 1.5f;

    public bool IsLockedOn { get; private set; }
    public Transform CurrentTarget { get; private set; }

    private ThirdPersonController playerController;
    private Camera mainCamera;
    private float losTimer;
    private float switchTimer;
    private Vector2 switchInput;

    private void Awake()
    {
        playerController = GetComponent<ThirdPersonController>();
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (IsLockedOn)
        {
            ValidateCurrentTarget();

            if (IsLockedOn)
            {
                HandleTargetSwitch();
            }
        }
    }

    private void OnEnable()
    {
        CinemachineCore.CameraUpdatedEvent.AddListener(OnCinemachineUpdated);
    }

    private void OnDisable()
    {
        CinemachineCore.CameraUpdatedEvent.RemoveListener(OnCinemachineUpdated);
    }

    private void OnCinemachineUpdated(CinemachineBrain brain)
    {   
        if (IsLockedOn)
            ApplyLockOnCamera();
    }

    private void OnLockOn(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            Debug.Log("LockOn pressed, isPressed: " + inputValue.isPressed);
            if (IsLockedOn)
                Unlock();
            else
                TryLockOn();
        }
    }

    private void OnSwitchTarget(InputValue inputValue)
    {
        switchInput = inputValue.Get<Vector2>();
    }

    private void TryLockOn()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius, enemyLayer);
        Debug.Log($"Found {hits.Length} colliders. detectionRadius={detectionRadius}, enemyLayer={enemyLayer.value}");

        Transform best = FindBestTarget();
        Debug.Log($"Best target: {(best != null ? best.name : "NULL")}");
        if (best != null)
        {
            CurrentTarget = best;
            IsLockedOn = true;
            losTimer = 0f;
        }
    }

    public void Unlock()
    {
        IsLockedOn = false;
        CurrentTarget = null;
        losTimer = 0f;
    }

    private Transform FindBestTarget(Transform exclude = null)
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius, enemyLayer);

        Transform best = null;
        float bestScreenDist = float.MaxValue;

        foreach (Collider col in hits)
        {
            ILockable lockable = col.GetComponent<ILockable>();
            if (lockable == null || !lockable.IsAlive) continue;
            if (exclude != null && col.transform == exclude) continue;

            Transform target = lockable.LockOnPoint;

            // Angle check
            Vector3 dirToTarget = (target.position - transform.position).normalized;
            float angle = Vector3.Angle(cameraTarget.forward, dirToTarget);
            if (angle > maxAngle) continue;

            if (!HasLineOfSight(target.position)) continue;

            // Screen center distance check
            Vector3 viewport = mainCamera.WorldToViewportPoint(target.position);
            if (viewport.z < 0f) continue; // Behind camera

            float screenDist = Vector2.Distance(new Vector2(viewport.x, viewport.y), new Vector2(0.5f, 0.5f));
            if (screenDist < bestScreenDist)
            {
                bestScreenDist = screenDist;
                best = col.transform;
            }
        }

        return best;
    }
    private bool HasLineOfSight(Vector3 targetPos)
    {
        Vector3 origin = transform.position + Vector3.up * 1.5f;
        Vector3 direction = targetPos - origin;
        return !Physics.Raycast(origin, direction.normalized, direction.magnitude, obstructionLayer);
    }

    private void ValidateCurrentTarget()
    {
        if (CurrentTarget == null)
        {
            Unlock();
            return;
        }

        ILockable lockable = CurrentTarget.GetComponent<ILockable>();

        if (lockable == null || !lockable.IsAlive)
        {
            TryReacquire();
            return;
        }

        float dist = Vector3.Distance(transform.position, CurrentTarget.position);
        if (dist > detectionRadius * 1.2f)
        {
            TryReacquire();
            return;
        }

        if (!HasLineOfSight(lockable.LockOnPoint.position))
        {
            losTimer += Time.deltaTime;
            if (losTimer >= losGracePeriod)
                TryReacquire();
        }
        else
        {
            losTimer = 0f;
        }
    }

    private void TryReacquire()
    {
        Transform next = FindBestTarget(exclude: CurrentTarget);
        if (next != null)
        {
            CurrentTarget = next;
            losTimer = 0f;
        }
        else
        {
            Unlock();
        }
    }

    private void HandleTargetSwitch()
    {
        switchTimer -= Time.deltaTime;
        if (switchTimer > 0f) return;
        if (switchInput.magnitude < switchDeadzone) return;

        // Find all valid candidates
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius, enemyLayer);
        Transform best = null;
        float bestScore = float.MaxValue;

        Vector3 stickDir = new Vector3(switchInput.x, 0f, switchInput.y).normalized;
        Vector2 screenDir = new Vector2(switchInput.x, switchInput.y).normalized;

        Vector3 currentViewport = mainCamera.WorldToViewportPoint(CurrentTarget.position);
        Vector2 currentScreen = new Vector2(currentViewport.x, currentViewport.y);

        foreach (Collider col in hits)
        {
            if (col.transform == CurrentTarget) continue;

            ILockable lockable = col.GetComponent<ILockable>();
            if (lockable == null || !lockable.IsAlive) continue;
            if (!HasLineOfSight(lockable.LockOnPoint.position)) continue;

            Vector3 viewport = mainCamera.WorldToViewportPoint(lockable.LockOnPoint.position);
            if (viewport.z < 0f) continue;

            Vector2 candidateScreen = new Vector2(viewport.x, viewport.y);
            Vector2 toCandidate = (candidateScreen - currentScreen).normalized;

            float dot = Vector2.Dot(toCandidate, screenDir);
            if (dot < 0.3f) continue;

            float dist = Vector2.Distance(candidateScreen, currentScreen);
            float score = dist / (dot + 0.01f);

            if (score < bestScore)
            {
                bestScore = score;
                best = col.transform;
            }
        }

        if (best != null)
        {
            CurrentTarget = best;
            switchTimer = switchCooldown;
            losTimer = 0f;
        }
    }

    private void ApplyLockOnCamera()
    {
        ILockable lockable = CurrentTarget.GetComponent<ILockable>();
        Vector3 targetPoint = lockable.LockOnPoint.position + lockOnOffset;

        Vector3 lookAtPoint = Vector3.Lerp(transform.position, targetPoint, 0.7f);
        Vector3 dirToLook = lookAtPoint - cameraTarget.position;
        if (dirToLook.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(dirToLook);
        cameraTarget.rotation = Quaternion.Slerp(
            cameraTarget.rotation,
            targetRotation,
            Time.smoothDeltaTime * lockOnLookSpeed
        );
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        if (CurrentTarget != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position + Vector3.up * 1.5f, CurrentTarget.position);
        }
    }
}