using UnityEngine.InputSystem;
using UnityEngine;
using System.Collections;

public class ThirdPersonController : MonoBehaviour
{
    [SerializeField] private Transform cameraTarget;
    [SerializeField] private float topClamp = 70.0f;
    [SerializeField] private float bottomClamp = -30.0f;
    [SerializeField] private float lookSpeed = 10f;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private HealthBar healthBar;
    [SerializeField] private bool strafeLockOn = true;
    [SerializeField] private PlayerWeapon weaponHitbox;
    [SerializeField] [Range(0f, 1f)] private float hitboxStartNormalized = 0.2f;
    [SerializeField] [Range(0f, 1f)] private float hitboxEndNormalized = 0.7f;

    private Vector2 move;
    private Vector2 look;
    private bool isGrounded = true;
    private bool isRunning;
    private Rigidbody body;
    private Animator animator;
    private float yaw;
    private float pitch;
    private float currentSpeed;
    private bool stopMovement = false;
    public bool isRolling = false;
    [SerializeField] private float rollSpeed;
    private Vector3 rollDirection;
    private Vector3 lastMoveDirection;

    private const string speedParamName = "Speed";
    private const string groundedParamName = "Grounded";
    private const float lookThreshold = 0.01f;
    private LockOnSystem lockOn;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();;
        lockOn = GetComponent<LockOnSystem>();
    }

    private void Update()
    {
        GroundedCheck();
        UpdateWeaponHitbox();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void LateUpdate()
    {
        if (lockOn == null || !lockOn.IsLockedOn)
        {
            Look();
        } else
        {
            Vector3 euler = cameraTarget.rotation.eulerAngles;
            yaw = euler.y;
            pitch = euler.x > 180f ? euler.x - 360f : euler.x;
        }
    }

    IEnumerator StopMovementCoroutine(float attackDuration)
    {
        stopMovement = true;
        yield return new WaitForSeconds(attackDuration);
        stopMovement = false;
    }

    private void Move()
    {
        if (isRolling)
        {
            body.linearVelocity = new Vector3(
            rollDirection.x * rollSpeed,
            body.linearVelocity.y,
            rollDirection.z * rollSpeed
        );
            return;
        }

        if (!stopMovement) {

        float targetSpeed = (isRunning ? moveSpeed * 2f : moveSpeed) * move.magnitude;
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.fixedDeltaTime * 8f);

        Vector3 forward = cameraTarget.forward;
        Vector3 right = cameraTarget.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = (forward * move.y + right * move.x).normalized;

        if (moveDirection.sqrMagnitude > 0.01f)
        {
            lastMoveDirection = moveDirection;
            bool locked = lockOn != null && lockOn.IsLockedOn;

            if (locked && strafeLockOn)
            {
                Vector3 toTarget = (lockOn.CurrentTarget.position - transform.position);
                toTarget.y = 0f;

                if (toTarget.sqrMagnitude > 0.001f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(toTarget.normalized);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * 15f);
                }
            } else
                {
                    Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * 10f);
                }

            //Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            //transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * 10f);

            Vector3 currentVelocity = body.linearVelocity;
            body.linearVelocity = new Vector3(moveDirection.x * currentSpeed, currentVelocity.y, moveDirection.z * currentSpeed);
        } else
        {
            if (lockOn != null && lockOn.IsLockedOn && strafeLockOn)
                {
                    Vector3 toTarget = (lockOn.CurrentTarget.position - transform.position);
                    toTarget.y = 0f;
                    if (toTarget.sqrMagnitude > 0.001f)
                    {
                        Quaternion targetRotation = Quaternion.LookRotation(toTarget.normalized);
                        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * 15f);
                    }
            }
            Vector3 currentVelocity = body.linearVelocity;
            body.linearVelocity = new Vector3(0f, currentVelocity.y, 0f);
        }

        float normalizedAnimSpeed = currentSpeed / (moveSpeed * 2f);
        animator.SetFloat(speedParamName, normalizedAnimSpeed);
        }
    }

    private void Look()
    {
        if (look.sqrMagnitude >= lookThreshold)
        {
            float deltaTimeMultiplier = Time.deltaTime * lookSpeed;
            yaw += look.x * deltaTimeMultiplier;
            pitch -= look.y * deltaTimeMultiplier;
        }

        yaw = ClampAngle(yaw, float.MinValue, float.MaxValue);
        pitch = ClampAngle(pitch, bottomClamp, topClamp);
        cameraTarget.transform.rotation = Quaternion.Euler(pitch, yaw, 0.0f);
    }

    private float ClampAngle(float lfAngle, float lfMin, float lfMax)
    {
        if (lfAngle < -360f) lfAngle += 360f;
        if (lfAngle > 360f) lfAngle -= 360f;
        return Mathf.Clamp(lfAngle, lfMin, lfMax);
    }

    private void GroundedCheck()
    {
        isGrounded = Physics.CheckSphere(groundCheckPoint.position, groundCheckRadius, groundLayer);
        animator.SetBool(groundedParamName, isGrounded);
    }

    private void OnMove(InputValue inputValue)
    {
        move = inputValue.Get<Vector2>();

    }

    private bool OnRun(InputValue inputValue)
    {
        isRunning = inputValue.isPressed;
        return true;
    }

    private void OnLook(InputValue inputValue)
    {
        look = inputValue.Get<Vector2>();
    }

    private void OnAttack(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            animator.SetTrigger("Attack1");
            StartCoroutine(StopMovementCoroutine(1.1f));
        }
    }

    private void OnShield(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            animator.SetTrigger("Shield");
            StartCoroutine(StopMovementCoroutine(0.6f));
        }
    }

    IEnumerator RollCoroutine(float rollDuration)
    {
        yield return new WaitForSeconds(0.1f);

        isRolling = true;
        body.linearVelocity = new Vector3(rollDirection.x * rollSpeed, body.linearVelocity.y, rollDirection.z * rollSpeed);

        yield return new WaitForSeconds(rollDuration);

        body.linearVelocity = new Vector3(0f, body.linearVelocity.y, 0f);
        isRolling = false;
    }

    private void OnRoll(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            animator.SetTrigger("Roll");

            Vector3 forward = transform.forward;
            Vector3 right = transform.right;

            Vector3 inputDirection = (forward * move.y + right * move.x);

            if (move.sqrMagnitude > 0.01f) {
                rollDirection = lastMoveDirection;
            } else
            {
                rollDirection = forward.normalized;
            }

            StartCoroutine(RollCoroutine(1f));
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheckPoint.position, groundCheckRadius);
    }

    private void UpdateWeaponHitbox()
    {
        if (weaponHitbox == null) return;

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName("Attack1"))
        {
            float normalizedTime = stateInfo.normalizedTime % 1f;
            if (normalizedTime >= hitboxStartNormalized && normalizedTime <= hitboxEndNormalized)
                weaponHitbox.EnableHitbox();
            else
                weaponHitbox.DisableHitbox();
        }
        else
        {
            weaponHitbox.DisableHitbox();
        }
    }

    public void IncreaseSpeed(float percent)
    {
        moveSpeed *= (1f + percent);
    }
}
