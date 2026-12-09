using UnityEngine;

/// <summary>
/// Điều khiển nhân vật Char9: di chuyển WASD theo hướng camera, nhảy Space,
/// và kích hoạt các trạng thái Animation (Idle, Run, Jump, Interact, Death).
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 12f;
    public float jumpHeight = 1.6f;
    public float gravity = -18f;

    [Header("References")]
    public Animator animator;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isDead;

    public bool IsDead => isDead;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void Update()
    {
        if (isDead) return;

        bool isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        float horizontal = Input.GetAxisRaw("Horizontal"); // A, D
        float vertical = Input.GetAxisRaw("Vertical");     // W, S
        Vector3 inputDir = new Vector3(horizontal, 0f, vertical);

        if (inputDir.sqrMagnitude > 0.01f)
        {
            Vector3 moveDir = GetCameraRelativeDirection(horizontal, vertical);
            controller.Move(moveDir * moveSpeed * Time.deltaTime);

            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            if (animator != null) animator.SetBool("IsRunning", true);
        }
        else
        {
            if (animator != null) animator.SetBool("IsRunning", false);
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            if (animator != null) animator.SetTrigger("Jump");
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        if (animator != null) animator.SetBool("IsGrounded", isGrounded);
    }

    private Vector3 GetCameraRelativeDirection(float horizontal, float vertical)
    {
        if (Camera.main == null)
        {
            return new Vector3(horizontal, 0f, vertical).normalized;
        }

        Transform camTransform = Camera.main.transform;
        Vector3 camForward = Vector3.Scale(camTransform.forward, new Vector3(1f, 0f, 1f)).normalized;
        Vector3 camRight = Vector3.Scale(camTransform.right, new Vector3(1f, 0f, 1f)).normalized;
        return (camForward * vertical + camRight * horizontal).normalized;
    }

    public void PlayInteract()
    {
        if (isDead || animator == null) return;
        animator.SetTrigger("Interact");
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        if (animator != null)
        {
            animator.SetBool("IsRunning", false);
            animator.SetTrigger("Death");
        }
    }
}
