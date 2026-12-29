using System;
using UnityEngine;

// DummyAdsService.cs: the Editor has no ad SDK. "Loads" in 2 s, "plays" for 2 s, then pays.
public class DummyAdsService : MonoBehaviour, IAdsService
{
    Action pending;

    public bool IsRewardedReady { get; private set; }

    public void Initialize()
    {
        Debug.Log("Ads (Editor): initialized");
        Invoke(nameof(Loaded), 2f);
    }

    void Loaded()
    {
        IsRewardedReady = true;
        Debug.Log("Ads (Editor): rewarded ad loaded");
    }

    public void ShowRewarded(Action onReward)
    {
        if (!IsRewardedReady) return;
        IsRewardedReady = false;
        pending = onReward;
        Debug.Log("Ads (Editor): showing a fake ad");
        Invoke(nameof(Finished), 2f);
    }

    void Finished()
    {
        Debug.Log("Ads (Editor): reward earned, next ad loading");
        pending?.Invoke();
        pending = null;
        Invoke(nameof(Loaded), 2f); // the next ad loads after the last one closes
    }
}