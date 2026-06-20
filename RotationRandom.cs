using UnityEngine;

public class RotationRandom : MonoBehaviour
{
    public float maxRotation = 30f; // Góc quay tối đa sang mỗi bên
    public float cycleDuration = 2f;

    void Update()
    {

        float t = Mathf.PingPong(Time.time / cycleDuration, 1f);

        // Chuyển đổi t từ dải [0, 1] sang dải [-maxRotation, maxRotation]
        // Sử dụng SmoothStep để chuyển động ở hai đầu trông mượt hơn, không bị giật
        float currentAngle = Mathf.Lerp(-maxRotation, maxRotation, Mathf.SmoothStep(0f, 1f, t));

        // Áp dụng góc xoay vào trục Z
        transform.rotation = Quaternion.Euler(currentAngle, 0, currentAngle);
    }
}
