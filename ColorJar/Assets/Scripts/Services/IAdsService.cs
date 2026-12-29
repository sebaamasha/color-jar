using System;

// IAdsService.cs: screens ask this, only AdMobAdsService knows Google exists
public interface IAdsService
{
    bool IsRewardedReady { get; }
    void Initialize();
    // calls onReward only if the player earned it
    void ShowRewarded(Action onReward);
}