using UnityEngine;

/// <summary>
/// Gắn vào vùng đích ở cuối ống thông gió phòng 2.fbx (Collider bật Is Trigger = true).
/// </summary>
public class WinZone : MonoBehaviour
{
    public GameUIManager uiManager;
    private bool hasWon;

    private void OnTriggerEnter(Collider other)
    {
        if (hasWon) return;
        if (other.CompareTag("Player"))
        {
            hasWon = true;
            if (uiManager != null)
            {
                uiManager.ShowWin();
            }
        }
    }
}
