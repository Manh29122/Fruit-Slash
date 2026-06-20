
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance
    {
        get { return _instance; }
        set { _instance = value; }
    }



    [Tooltip("Time to spawn object")]
    public float _timeSpawnIncrease;
    [Tooltip("Set wether timescale equal 1.0f or set value")]
    public bool _enableTimeScale;
    [Tooltip("set time scale a value")]
    public float _timeScalse;
    [Tooltip("Enable to spawn pineapple")]
    public bool _enablePineapple;
    private float _currentTime;
    public float _intervalToScale;

    [Tooltip("Enable Spawn High Over Time")]
    public bool _enableSpawnHighOver;

    [Tooltip("Time To Spawn Rate Increase")]
    public float _intervalToSpawn;

    [Tooltip("Time To Enable High Object")]
    public float _intervalToEnableHighObject;
    [Tooltip("variable to enable Dragon Object")]
    public bool _enableDragonObject;

 
    public List<ParticleSystem> _listDust;
    private bool _isEnvironmentRunning = false;


    [Tooltip("Count Sliced Fruit")]
    public int _countSlice = 0;

    public List<GameObject> _listObjectIceEffect = new List<GameObject>();
    public GameObject _bgSlash;
    public TextMeshProUGUI _text;
    public Image _imageHealth;
    public float _health = 10f;

    public Timer _timer;
    public bool _isGameOver = false;
    
    public bool _isPaused = false;

    public bool _isTimeOut = false;
    public List<GameObject> _listTimeout = new List<GameObject>();
    public List<GameObject> _listGameOver = new List<GameObject>();


    public bool _isStart = false;
    public 
    void Start()
    {
        _instance = this;
        _enableDragonObject = true;
        _isTimeOut = false;
        _isGameOver = false;
        Time.timeScale = 1.0f;
        foreach (GameObject iceEffect in _listObjectIceEffect)
        {
            iceEffect.SetActive(false);
        }
        _bgSlash.SetActive(true);   
        foreach (var ps in _listDust) ps.gameObject.SetActive(false);     
        StartDustEnvironment();
        foreach (GameObject timeout in _listTimeout)
        {
            timeout.SetActive(false);
        }
        foreach (GameObject gv in _listGameOver)
        {
            gv.SetActive(false);
        }

    }

    void Update()
    {
        if (_isTimeOut == true)
        {
            foreach (GameObject timeout in _listTimeout)
            {
                timeout.SetActive(true);
            }

            RewardedAdManager.Instance.ShowRewardedAd();
        }
        if (_isGameOver == true)
        {
            foreach (GameObject gv in _listGameOver)
            {
                gv.SetActive(true);
            }
            RewardedAdManager.Instance.ShowRewardedAd();
        }
    }
    public float RandomRepeatRate()
    {
        if (_enableSpawnHighOver == true)
        {
            return _timeSpawnIncrease;
        }
        float repeatrate = Random.Range(0.5f, 3f);
        return repeatrate;
    }
    public void StartTimeScale()
    {
        StartCoroutine(SetTimeScale());
    }

    #region Time Scale
    IEnumerator SetTimeScale()
    {
        Time.timeScale = 0.5f;
        _enableTimeScale = true;
        _enableDragonObject = false;
        _enableSpawnHighOver = true;
        _bgSlash.SetActive(false);
        foreach (GameObject iceEffect in _listObjectIceEffect)
        {
            iceEffect.SetActive(true);
        }
        StartCoroutine(SetSpawnPineappleFruit());
        yield return new WaitForSeconds(_intervalToScale);
        _enableSpawnHighOver = false;
        _enableDragonObject = true;
        _enableTimeScale = false;
        _bgSlash.SetActive(true);
        foreach (GameObject iceEffect in _listObjectIceEffect)
        {
            iceEffect.SetActive(false);
        }
        Time.timeScale = 1.0f;
    }
    IEnumerator SetSpawnPineappleFruit()
    {
        _enablePineapple = false;
        yield return new WaitForSeconds(_intervalToEnableHighObject);
        _enablePineapple = true;
    }

    #endregion

    #region Spawn Rate
    public void StartSpawnRateTimer()
    {
        StartCoroutine(SetSpawnRate());
    }
    IEnumerator SetSpawnDragonDruit()
    {
        _enableDragonObject = false;
        _enableSpawnHighOver = true;
        yield return new WaitForSeconds(_intervalToEnableHighObject);
        _enableSpawnHighOver = false;
        _enableDragonObject = true;
    }
    IEnumerator SetSpawnRate()
    {
        _enableSpawnHighOver = true;
        StartCoroutine(SetSpawnDragonDruit());
        yield return new WaitForSeconds(_intervalToSpawn);
        _enableSpawnHighOver = false;
    }
    #endregion

    #region Dust Environment
    public void StartDustEnvironment()
    {
        if (!_isEnvironmentRunning)
        {
            StartCoroutine(DustRoutine());
        }
    }
    IEnumerator DustRoutine()
    {
        _isEnvironmentRunning = true;

        while (true)
        {
            if(_isGameOver || _isTimeOut || _isPaused || RewardedAdManager.Instance._isStart == false) yield return null;
            // 1. Chọn ngẫu nhiên một hệ thống bụi
            var ranDust = _listDust[Random.Range(0, _listDust.Count)];

          

            // 3. Đợi một khoảng thời gian ngẫu nhiên (10s - 15s)
            float waitTime = Random.Range(15f, 30f);
            yield return new WaitForSeconds(waitTime);
            // 2. Kích hoạt và chạy
            ranDust.gameObject.SetActive(true);
            ranDust.Play();
            yield return new WaitForSeconds(waitTime);
            // 4. Dừng và ẩn (Có thể dùng Stop thay vì SetActive nếu muốn hạt bụi biến mất từ từ)
            ranDust.Stop();
            ranDust.gameObject.SetActive(false);

            // Tùy chọn: Nghỉ một chút trước khi hiện cái tiếp theo
            yield return new WaitForSeconds(1f);

        }
    }
    #endregion

    public void TimeOut()
    {
        _isTimeOut = true;
    }
    public void AddTimer()
    {
         _timer.AddTime(5f);
    }
}
