using UnityEngine;

public class CameraTargetFollower : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float followSpeed = 20f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.5f, 0f);

    private void Awake()
    {
        transform.position = target.position + offset;
    }

    private void Update()
    {
        transform.position = Vector3.Lerp(
            transform.position,
            target.position + offset,
            Time.deltaTime * followSpeed
        );
    }
}