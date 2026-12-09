using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Gắn vào vùng Trigger của Cửa hoặc Nút bấm.
/// Hiện UI icon khi nhân vật đứng cạnh và chạy sự kiện onInteract khi click chuột trái vào icon.
/// </summary>
public class InteractableObject : MonoBehaviour
{
    [Header("UI Icon")]
    public GameObject interactIconUI;
    public bool faceCamera = true;

    [Header("Interaction Event")]
    public UnityEvent onInteract;

    private PlayerController playerInRange;
    private bool hasInteracted;

    private void Start()
    {
        if (interactIconUI != null)
        {
            interactIconUI.SetActive(false);
        }
    }

    private void Update()
    {
        if (faceCamera && interactIconUI != null && interactIconUI.activeSelf && Camera.main != null)
        {
            interactIconUI.transform.forward = Camera.main.transform.forward;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        TryRegisterPlayer(other);
    }

    private void OnTriggerStay(Collider other)
    {
        if (playerInRange == null)
        {
            TryRegisterPlayer(other);
        }
    }

    private void TryRegisterPlayer(Collider other)
    {
        if (hasInteracted) return;
        if (other.CompareTag("Player"))
        {
            playerInRange = other.GetComponent<PlayerController>();
            if (playerInRange != null && !playerInRange.IsDead && interactIconUI != null)
            {
                interactIconUI.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = null;
            if (interactIconUI != null)
            {
                interactIconUI.SetActive(false);
            }
        }
    }

    /// <summary>
    /// Gán hàm này vào sự kiện OnClick() của UI Button tương tác.
    /// </summary>
    public void TriggerInteract()
    {
        if (hasInteracted || playerInRange == null || playerInRange.IsDead) return;

        hasInteracted = true;
        playerInRange.PlayInteract();

        if (interactIconUI != null)
        {
            interactIconUI.SetActive(false);
        }

        onInteract?.Invoke();
    }
}
