using UnityEngine;

public class MoveFollowGraph : MonoBehaviour
{
    [Header("Parameters: Sin(Ax + B)")]
    public float A = 2.0f;          // Tần số (Frequency)
    public float B = 0.0f;          // Độ lệch pha (Phase Shift)
    public float magnitude = 1.0f;  // Biên độ (Độ cao của sóng)

    public float forwardSpeed = 3.0f;
    private Vector3 startPos;
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        MoveLikeSine();
    }
    public void MoveLikeSine()
    {
        // x ở đây đóng vai trò là thời gian trôi qua
        float x = Time.time;

        // Tính toán giá trị Y dựa trên method Sin(Ax + B)
        float y = CalculateSin(A, x, B, magnitude);

        // Di chuyển object tiến về phía trước và uốn lượn theo trục Y
        transform.position += transform.right * forwardSpeed * Time.deltaTime;

        // Cập nhật vị trí Y
        Vector3 currentPos = transform.position;
        currentPos.y = startPos.y + y;
        transform.position = currentPos;
    }
    public float CalculateSin(float frequency, float time, float phase, float amp)
    {
        return Mathf.Sin(frequency * time + phase) * amp;
    }
}
