using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Free Camera góc nhìn thứ 3: luôn bám theo target, giữ chuột trái để xoay,
/// tự động thu ngắn khoảng cách khi gặp tường và bỏ qua khi đang click UI.
/// </summary>
public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target & Distance")]
    public Transform target;
    public float distance = 4.5f;
    public float minDistance = 0.8f;

    [Header("Rotation Settings")]
    public float sensitivity = 3.0f;
    public float minPitch = -20f;
    public float maxPitch = 65f;

    [Header("Collision")]
    public LayerMask obstacleMask = ~0;
    public float collisionRadius = 0.2f;

    private float yaw;
    private float pitch = 15f;
    private bool isRotating;

    private void Start()
    {
        Vector3 euler = transform.eulerAngles;
        yaw = euler.y;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        if (Input.GetMouseButtonDown(0))
        {
            isRotating = EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject();
        }
        if (Input.GetMouseButtonUp(0))
        {
            isRotating = false;
        }

        if (isRotating && Input.GetMouseButton(0))
        {
            yaw += Input.GetAxis("Mouse X") * sensitivity;
            pitch -= Input.GetAxis("Mouse Y") * sensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desiredOffset = rotation * new Vector3(0f, 0f, -distance);
        Vector3 desiredPosition = target.position + desiredOffset;

        Vector3 direction = (desiredPosition - target.position).normalized;
        if (Physics.SphereCast(target.position, collisionRadius, direction, out RaycastHit hit, distance, obstacleMask, QueryTriggerInteraction.Ignore))
        {
            float clampedDist = Mathf.Max(hit.distance - 0.1f, minDistance);
            desiredPosition = target.position + direction * clampedDist;
        }

        transform.position = desiredPosition;
        transform.LookAt(target.position);
    }
}
