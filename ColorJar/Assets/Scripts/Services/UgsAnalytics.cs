using System;
using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;

// UgsAnalytics.cs: the only class that calls the Analytics SDK.
// Event and parameter names live here, in one place, exactly as in Event Manager (development).
public class UgsAnalytics : IAnalyticsService
{
    class LevelStartedEvent : Unity.Services.Analytics.Event
    {
        public LevelStartedEvent() : base("level_started") { }
        public int LevelIndex { set { SetParameter("level_index", value); } }
    }

    class LevelCompletedEvent : Unity.Services.Analytics.Event
    {
        public LevelCompletedEvent() : base("level_completed") { }
        public int LevelIndex { set { SetParameter("level_index", value); } }
        public string Result { set { SetParameter("result", value); } }
        public int CoinsEarned { set { SetParameter("coins_earned", value); } }
        public int TimeSec { set { SetParameter("time_sec", value); } }
    }

    class UpgradeBoughtEvent : Unity.Services.Analytics.Event
    {
        public UpgradeBoughtEvent() : base("upgrade_bought") { }
        public int UpgradeLevel { set { SetParameter("upgrade_level", value); } }
        public int Price { set { SetParameter("price", value); } }
        public int CoinsLeft { set { SetParameter("coins_left", value); } }
    }

    class AccountCreatedEvent : Unity.Services.Analytics.Event
    {
        public AccountCreatedEvent() : base("account_created") { }
    }

    class SoundChangedEvent : Unity.Services.Analytics.Event
    {
        public SoundChangedEvent() : base("sound_changed") { }
        public bool SoundOn { set { SetParameter("sound_on", value); } }
    }

    class ConfigAssignedEvent : Unity.Services.Analytics.Event
    {
        public ConfigAssignedEvent() : base("config_assigned") { }
        public string AssignmentId { set { SetParameter("assignment_id", value); } }
        public int CoinsPerLevel { set { SetParameter("coins_per_level", value); } }
    }

    public void LevelStarted(int level) =>
        Record(new LevelStartedEvent { LevelIndex = level }, $"level_started {level}");

    public void LevelCompleted(int level, bool won, int coinsEarned, int seconds) =>
        Record(new LevelCompletedEvent
        {
            LevelIndex = level, Result = won ? "won" : "lost", CoinsEarned = coinsEarned, TimeSec = seconds
        }, $"level_completed {level} {(won ? "won" : "lost")} +{coinsEarned} in {seconds}s");

    public void UpgradeBought(int upgradeLevel, int price, int coinsLeft) =>
        Record(new UpgradeBoughtEvent { UpgradeLevel = upgradeLevel, Price = price, CoinsLeft = coinsLeft },
            $"upgrade_bought {upgradeLevel} for {price}, {coinsLeft} left");

    public void AccountCreated() => Record(new AccountCreatedEvent(), "account_created");

    public void SoundChanged(bool soundOn) =>
        Record(new SoundChangedEvent { SoundOn = soundOn }, $"sound_changed {soundOn}");

    public void ConfigAssigned(string assignmentId, int coinsPerLevel) =>
        Record(new ConfigAssignedEvent { AssignmentId = assignmentId ?? "none", CoinsPerLevel = coinsPerLevel },
            $"config_assigned {assignmentId} coins {coinsPerLevel}");

    // Offline or not started: skip quietly. Analytics must never break the game.
    void Record(Unity.Services.Analytics.Event e, string description)
    {
        try
        {
            if (UnityServices.State != ServicesInitializationState.Initialized)
            {
                Debug.Log($"Analytics offline, skipped: {description}");
                return;
            }
            AnalyticsService.Instance.RecordEvent(e); // queued, sent within about 60 s
            Debug.Log($"Analytics: {description}");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Analytics failed: {ex.Message}");
        }
    }
}