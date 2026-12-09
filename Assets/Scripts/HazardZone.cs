using UnityEngine;

/// <summary>
/// Gắn vào Bẫy hoặc Vực ở phòng 2.fbx (Collider bật Is Trigger = true).
/// Khi Player chạm vào sẽ kích hoạt trạng thái Death.
/// </summary>
public class HazardZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.Die();
            }
        }
    }
}
