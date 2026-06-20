using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class SpiderMove : MonoBehaviour
{

    public List<GameObject> _posList = new List<GameObject>();
    public float moveSpeed = 5f; // Tốc độ di chuyển
    public float rotationSpeed = 10f; // Tốc độ xoay

    private Vector3 targetPosition;
    private Quaternion targetRotation;
    public ParticleSystem _partiDestroy;

    void Start()
    {
        var _parentPos = GameObject.Find("MovedPositionList").transform;
        foreach (Transform child in _parentPos)
        {
            _posList.Add(child.gameObject);
        }
        // Khởi tạo mục tiêu ban đầu là vị trí hiện tại để không bị nhảy ngay lập tức
        Destroy(gameObject, 10f);
        SetNewRandomTarget();
    }

    void Update()
    {
        MoveTowardsTarget();

        // Nếu đã đến rất gần mục tiêu (khoảng cách < 0.1), chọn mục tiêu mới
        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            SetNewRandomTarget();
        }
    }

    void SetNewRandomTarget()
    {
        if (_posList == null || _posList.Count <= 1) return;

        // Lọc các điểm khác với vị trí đích hiện tại để tránh đứng yên
        var validPoints = _posList.Where(x => x.transform.position != targetPosition).ToList();

        if (validPoints.Count > 0)
        {
            var selectedNode = validPoints[Random.Range(0, validPoints.Count)];
            targetPosition = selectedNode.transform.position;

            // Nếu bạn muốn lấy rotation từ điểm đích
            targetRotation = selectedNode.transform.rotation;
        }
    }

    void MoveTowardsTarget()
    {
        // 1. Di chuyển vị trí mượt mà
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        // 2. Xoay mượt mà (chỉ xoay trục Z nếu bạn làm game 2D/Orbit)
        // Nếu muốn trùng khít trục Z không gian như bạn hỏi trước đó:
        //Quaternion.FromToRotation(transform.position, targetPosition);
        Vector3 direction = targetPosition - transform.position;

        if (direction != Vector3.zero)
        {
            // 2. Tạo một rotation mà trục Z hướng về mục tiêu
            // Chúng ta giả định trục 'forward' là hướng tới mục tiêu, 
            // và 'up' là hướng ngược lại của trục Z thế giới để bù trừ
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.back);

            // 3. Vì bạn muốn trục Y hướng tới mục tiêu chứ không phải Z, 
            // ta cần xoay thêm một góc 90 độ quanh trục X
            //targetRotation *= Quaternion.Euler(90, 0, 0);

            // 4. Xoay mượt mà bằng Slerp
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        //Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.back);

        //Quaternion pureZRotation = Quaternion.Euler(0, 0, targetRotation.eulerAngles.z);
        //transform.rotation = Quaternion.Slerp(transform.rotation, pureZRotation, rotationSpeed * Time.deltaTime);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Fruit")
        {
            GameObject parti = Instantiate(_partiDestroy.gameObject, transform.position, _partiDestroy.transform.rotation);
            parti.GetComponent<ParticleSystem>().Play();
        }
    }
}
