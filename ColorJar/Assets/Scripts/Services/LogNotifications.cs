using System;
using System.Threading.Tasks;
using UnityEngine;

// LogNotifications.cs: the Editor has no Android, so we only log what would happen
public class LogNotifications : INotificationService
{
    public void Init() => Debug.Log("Notifications: channel registered (Editor)");

    public Task<bool> AskPermissionAsync()
    {
        Debug.Log("Notifications: permission asked (Editor), allowed");
        return Task.FromResult(true);
    }

    public void ScheduleReminder(int level)
    {
        if (!Services.Settings.RemindersOn)
        {
            Debug.Log("Notifications: reminders off, nothing scheduled");
            return;
        }
        Debug.Log($"Notifications: reminder for level {level} at {ReminderRule.FireTime(DateTime.Now):dd.MM HH:mm:ss}");
    }

    public void CancelAll() => Debug.Log("Notifications: cancelled all");
}