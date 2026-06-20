using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [Header("Settings")]
    public float _timeRemaining = 60f; // Thời gian khởi đầu (giây)
    public bool _isTimerRunning = false;

    [Header("UI Reference")]
    public TextMeshProUGUI _timerText;

    void Start()
    {
        // Bắt đầu đếm khi vào game
        _isTimerRunning = true;
    }

    void Update()
    {
        if (_isTimerRunning)
        {
            if (GameManager.Instance._isPaused == true || GameManager.Instance._isGameOver == true ||  RewardedAdManager.Instance._isStart == false ) return;
            if (_timeRemaining > 0)
            {
                // Dùng unscaledDeltaTime để timer vẫn chạy đúng khi bạn làm Slow-motion
                _timeRemaining -= Time.unscaledDeltaTime;
                UpdateTimerDisplay(_timeRemaining);
            }
            else
            {
                Debug.Log("Hết giờ!");
                _timeRemaining = 0;
                _isTimerRunning = false;
                OnTimerEnd();
            }
        }
    }

    void UpdateTimerDisplay(float timeToDisplay)
    {
        // Tính toán phút và giây
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);

        // Hiển thị định dạng 00:00
        _timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void OnTimerEnd()
    {
        //Gọi logic Game Over từ GameManager của bạn
        _timerText.text = string.Format("{0:00}:{1:00}", "00", "00");
        GameManager.Instance.TimeOut(); 
    }

    // Hàm để cộng thêm thời gian (ví dụ chém trúng quả cộng giờ)
    public void AddTime(float amount)
    {
        _timeRemaining += amount;
    }
}
