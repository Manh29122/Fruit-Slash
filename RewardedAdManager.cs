using UnityEngine;
using GoogleMobileAds.Api;
using System;
using System.Collections;

public class RewardedAdManager : MonoBehaviour
{
    public static RewardedAdManager Instance;

    private RewardedAd rewardedAd;

    public bool _isShowAd = false;
    public bool _isStart = false;
    public int _indexShow = 0;

#if UNITY_ANDROID
    private string adUnitId = "ca-app-pub-5085215271963107/2375947827";
    //private string adUnitId = "ca-app-pub-3940256099942544/1033173712";
#elif UNITY_IPHONE
    private string adUnitId = "ca-app-pub-3940256099942544/1712485313";
#else
    private string adUnitId = "unused";
#endif

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(gameObject);
        }

    }

    void Start()
    {
        MobileAds.Initialize(initStatus =>
        {
            LoadRewardedAd();
        });       
    }

    // =============================
    // INTERNET CHECK
    // =============================

    public bool HasNetwork()
    {
        return Application.internetReachability != NetworkReachability.NotReachable;
    }

    IEnumerator CheckInternetAndLoadAd()
    {
        if (!HasNetwork())
        {
            Debug.Log("No network connection");
            yield break;
        }

        // Ping server để kiểm tra internet thật
        using (var www = new UnityEngine.Networking.UnityWebRequest("https://www.google.com"))
        {
            www.method = "HEAD";
            yield return www.SendWebRequest();

            if (www.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
            {
                Debug.Log("Internet OK");
                LoadRewardedAd();
            }
            else
            {
                Debug.Log("No internet access");
            }
        }
    }

    // =============================
    // LOAD AD
    // =============================

    public void LoadRewardedAd()
    {
        if (!HasNetwork())
        {
            Debug.Log("Cannot load ad - No internet");
            _isStart = true;
            return;
        }

        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        AdRequest request = new AdRequest();

        RewardedAd.Load(adUnitId, request, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.Log("Rewarded ad failed to load: " + error);
                return;
            }

            Debug.Log("Rewarded ad loaded");
            rewardedAd = ad;
            RegisterEvents(rewardedAd);
        });
        _isStart = true;
    }

    // =============================
    // SHOW AD
    // =============================

    public void ShowRewardedAd(Action onRewardEarned)
    {

        if (!HasNetwork())
        {
            Debug.Log("No internet - cannot show ad");
            return;
        }

        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {
                Debug.Log("Reward earned: " + reward.Amount);
                onRewardEarned?.Invoke();
            });
        }
        else
        {
            Debug.Log("Ad not ready");
        }

    }
    public void ShowRewardedAd()
    {
        if (_indexShow >= 1) return;
        if (!HasNetwork())
        {
            Debug.Log("No internet - cannot show ad");
            return;
        }

        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {
                Debug.Log("Reward earned: " + reward.Amount);
                _indexShow++;
                LoadRewardedAd();
            });
        }
        else
        {
            Debug.Log("Ad not ready");
        }
    }

    // =============================
    // EVENTS
    // =============================

    private void RegisterEvents(RewardedAd ad)
    {
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Ad closed");
            _isStart = true;
            _indexShow += 1;
            StartCoroutine(CheckInternetAndLoadAd());
        };

        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.Log("Ad failed to show: " + error);
            _isStart = true;
            _indexShow += 1;
            StartCoroutine(CheckInternetAndLoadAd());
        };
    }
    private IEnumerator EnableStart()
    {
        yield return new WaitForSeconds(7f);
        _isStart = true;
    }
}
