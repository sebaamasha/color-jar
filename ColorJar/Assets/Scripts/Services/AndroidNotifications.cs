#if UNITY_ANDROID
using System;
using System.Threading.Tasks;
using Unity.Notifications.Android;
using UnityEngine;

// AndroidNotifications.cs: local reminders through the Mobile Notifications package
public class AndroidNotifications : INotificationService
{
    const string Channel = "reminders";

    public void Init()
    {
        AndroidNotificationCenter.RegisterNotificationChannel(new AndroidNotificationChannel(
            Channel, "Reminders", "A reminder when your jars are waiting", Importance.Default));
    }

    public async Task<bool> AskPermissionAsync()
    {
        var request = new PermissionRequest(); // the system dialog on Android 13+
        while (request.Status == PermissionStatus.RequestPending)
            await Task.Yield();
        return request.Status == PermissionStatus.Allowed;
    }

    public void ScheduleReminder(int level)
    {
        AndroidNotificationCenter.CancelAllNotifications(); // never stack reminders
        if (!Services.Settings.RemindersOn) return;

        var reminder = new AndroidNotification
        {
            Title = ReminderRule.Title,
            Text = ReminderRule.Text(level),
            FireTime = ReminderRule.FireTime(DateTime.Now),
            SmallIcon = "icon_0",
        };
        AndroidNotificationCenter.SendNotification(reminder, Channel);
        Debug.Log($"Notifications: scheduled for {reminder.FireTime:dd.MM HH:mm:ss}");
    }

    public void CancelAll() => AndroidNotificationCenter.CancelAllNotifications();
}
#endif