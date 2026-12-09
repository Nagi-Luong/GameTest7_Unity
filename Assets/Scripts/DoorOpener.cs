using System.Collections;
using UnityEngine;

/// <summary>
/// Mở cửa ống thông gió mượt mà bằng cách dịch chuyển/xoay cửa và tắt Collider chặn đường.
/// </summary>
public class DoorOpener : MonoBehaviour
{
    [Header("Open Animation")]
    public Vector3 openPositionOffset = new Vector3(0f, 2f, 0f);
    public Vector3 openRotationEuler = Vector3.zero;
    public float openDuration = 0.6f;

    [Header("Colliders to Disable")]
    public Collider[] blockingColliders;

    private bool isOpen;

    public void OpenDoor()
    {
        if (isOpen) return;
        isOpen = true;

        if (blockingColliders != null)
        {
            foreach (Collider col in blockingColliders)
            {
                if (col != null) col.enabled = false;
            }
        }

        StartCoroutine(OpenRoutine());
    }

    private IEnumerator OpenRoutine()
    {
        Vector3 startPos = transform.localPosition;
        Vector3 endPos = startPos + openPositionOffset;
        Quaternion startRot = transform.localRotation;
        Quaternion endRot = startRot * Quaternion.Euler(openRotationEuler);

        float elapsed = 0f;
        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / openDuration);
            transform.localPosition = Vector3.Lerp(startPos, endPos, t);
            transform.localRotation = Quaternion.Slerp(startRot, endRot, t);
            yield return null;
        }

        transform.localPosition = endPos;
        transform.localRotation = endRot;
    }
}
