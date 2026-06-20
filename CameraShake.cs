using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    // Vị trí gốc của camera để quay về sau khi rung xong
    private Vector3 _originalPos;

    void Awake()
    {
        _originalPos = transform.localPosition;
    }

    // Hàm gọi từ bên ngoài (ví dụ khi bom nổ hoặc va chạm Barricade)
    public void Shake(float duration, float magnitude)
    {
        StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0.0f;
        while (elapsed < duration)
        {
            // Tạo một vị trí ngẫu nhiên nhỏ dựa trên cường độ (magnitude)
            float x = Random.Range(-3f, 3f) * magnitude;
            float y = Random.Range(-3f, 3f) * magnitude;

            transform.localPosition = new Vector3(_originalPos.x + x, _originalPos.y + y, _originalPos.z);

            elapsed += Time.deltaTime;

            // Đợi đến frame tiếp theo
            yield return null;
        }

        // Trả camera về vị trí cũ để tránh bị lệch khung hình
        transform.localPosition = _originalPos;
    }
}
