using System;
using System.Collections.Concurrent;
using GoogleMobileAds.Api;
using UnityEngine;

// AdMobAdsService.cs: the only file with Google's using lines.
// Test IDs only: Google's sample app ID (in Google Mobile Ads Settings) and test rewarded unit.
public class AdMobAdsService : MonoBehaviour, IAdsService
{
    const string Unit = "ca-app-pub-3940256099942544/5224354917"; // Google's test rewarded unit, Android

    RewardedAd rewarded;
    int retries;
    readonly ConcurrentQueue<Action> queue = new(); // Google's events arrive on another thread

    public bool IsRewardedReady => rewarded != null && rewarded.CanShowAd();

    void Update()
    {
        while (queue.TryDequeue(out var a)) a(); // run them on Unity's main thread
    }

    public void Initialize() =>
        MobileAds.Initialize(_ => queue.Enqueue(LoadRewarded));

    void LoadRewarded()
    {
        if (rewarded != null) { rewarded.Destroy(); rewarded = null; } // one ad, one show
        RewardedAd.Load(Unit, new AdRequest(), (RewardedAd ad, LoadAdError err) =>
            queue.Enqueue(() => OnLoaded(ad, err)));
    }

    void OnLoaded(RewardedAd ad, LoadAdError err)
    {
        if (err != null || ad == null)
        {
            Debug.LogWarning($"Ads: load failed: {err?.GetMessage()}");
            if (retries++ < 3) Invoke(nameof(LoadRewarded), 30f); // a few slow retries, then stop
            return;
        }
        retries = 0;
        rewarded = ad;
        Debug.Log("Ads: Rewarded ad loaded.");
        ad.OnAdFullScreenContentClosed += () => queue.Enqueue(LoadRewarded);          // next ad
        ad.OnAdFullScreenContentFailed += (AdError e) => queue.Enqueue(LoadRewarded);
    }

    public void ShowRewarded(Action onReward)
    {
        if (!IsRewardedReady) return;
        rewarded.Show((Reward r) => queue.Enqueue(onReward)); // pay only in the reward callback
    }

    void OnApplicationPause(bool paused)
    {
        // still offline after three tries? try again when the player comes back
        if (!paused && rewarded == null && retries > 3) { retries = 0; LoadRewarded(); }
    }
}