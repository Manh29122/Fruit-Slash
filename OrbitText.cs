using System.Collections.Generic;
using UnityEngine;

public class OrbitText : MonoBehaviour
{
    public Transform centerPoint;
    public float radius = 5f;
    public List<GameObject> textObjects; // Kéo 36 object chữ vào đây

    private void Start()
    {
        ArrangeInCircle();
    }

    [ContextMenu("Arrange Objects")]
    public void ArrangeInCircle()
    {
        if (textObjects == null || textObjects.Count == 0) return;

        Vector3 center = centerPoint != null ? centerPoint.position : transform.position;
        int totalPoints = textObjects.Count; // Tự động lấy theo số lượng object bạn có

        for (int i = 0; i < totalPoints; i++)
        {
            if (textObjects[i] == null) continue;

            // 1. Tính góc (Độ và Radian)
            float angleDegrees = i * (360f / totalPoints);
            float angleRadians = angleDegrees * Mathf.Deg2Rad;

            // 2. Tính vị trí trên đường tròn
            float x = center.x + radius * Mathf.Cos(angleRadians);
            float y = center.y + radius * Mathf.Sin(angleRadians);
            Vector3 targetPos = new Vector3(x, y, center.z);

            // 3. Cập nhật vị trí
            textObjects[i].transform.position = targetPos;

            // 4. Xoay hướng: Tính vector từ tâm đến điểm vừa tìm được
            Vector3 direction = targetPos - center;

            // Chuyển hướng đó thành góc xoay (Rotation)
            // Nếu là 2D, chúng ta xoay quanh trục Z
            float rotationAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            // Tùy vào thiết kế của font, bạn có thể cần cộng thêm 90 hoặc -90 độ 
            // để chữ "đứng thẳng" trên đường tròn
            textObjects[i].transform.rotation = Quaternion.Euler(0, 0, rotationAngle-90);
        }
    }
}
