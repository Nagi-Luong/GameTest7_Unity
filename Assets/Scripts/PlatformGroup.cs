using System.Collections;
using UnityEngine;

/// <summary>
/// Quản lý các bậc platform thu gọn ở phòng 2.fbx.
/// Khi game bắt đầu, các bậc được thu gọn theo hiddenOffset; khi bấm nút sẽ mở ra đúng vị trí ban đầu.
/// </summary>
public class PlatformGroup : MonoBehaviour
{
    public Transform[] platforms;
    public Vector3 hiddenOffset = new Vector3(0f, -3f, 0f);
    public float openDuration = 1.0f;

    private Vector3[] openPositions;
    private bool isOpened;

    private void Start()
    {
        openPositions = new Vector3[platforms.Length];
        for (int i = 0; i < platforms.Length; i++)
        {
            if (platforms[i] == null) continue;
            openPositions[i] = platforms[i].localPosition;
            platforms[i].localPosition += hiddenOffset;
        }
    }

    public void OpenPlatforms()
    {
        if (isOpened) return;
        isOpened = true;
        StartCoroutine(OpenRoutine());
    }

    private IEnumerator OpenRoutine()
    {
        Vector3[] startPositions = new Vector3[platforms.Length];
        for (int i = 0; i < platforms.Length; i++)
        {
            if (platforms[i] != null)
            {
                startPositions[i] = platforms[i].localPosition;
            }
        }

        float elapsed = 0f;
        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / openDuration);
            for (int i = 0; i < platforms.Length; i++)
            {
                if (platforms[i] != null)
                {
                    platforms[i].localPosition = Vector3.Lerp(startPositions[i], openPositions[i], t);
                }
            }
            yield return null;
        }
    }
}
