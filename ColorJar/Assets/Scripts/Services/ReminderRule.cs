using System;

// ReminderRule.cs: when the reminder fires and what it says (see DECISIONS.md)
public static class ReminderRule
{
    // true = fire after 10 seconds, only for testing on the phone. Set to false before submitting.
    public static readonly bool TestMode = true;

    public const string Title = "Your jars are waiting";
    public static string Text(int level) => $"Level {level} is ready to sort";

    // One reminder, 24 hours after the player leaves, moved into awake hours (09:00-22:00)
    public static DateTime FireTime(DateTime now)
    {
        if (TestMode) return now.AddSeconds(10);
        return AwakeHours(now.AddHours(24));
    }

    static DateTime AwakeHours(DateTime t) =>
        t.Hour < 9 ? t.Date.AddHours(9) :
        t.Hour >= 22 ? t.Date.AddDays(1).AddHours(9) : t;
}