using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Quản lý UI: nút Reset load lại scene và bảng thông báo hoàn thành.
/// </summary>
public class GameUIManager : MonoBehaviour
{
    public GameObject winPanel;

    private void Start()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }
    }

    public void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ShowWin()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
    }
}
