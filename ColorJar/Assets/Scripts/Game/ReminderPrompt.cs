using UnityEngine;

// ReminderPrompt.cs (Home): our own "Want a reminder?" before the system dialog.
// Shown only after the first level is won, never at launch.
// "Not now" asks again after 3 more levels. A "Don't allow" from the system is final.
public class ReminderPrompt : MonoBehaviour
{
    [SerializeField] GameObject panel;
    const string NextAskKey = "reminder_next_ask_level";

    void Start()
    {
        int level = Services.Save.GetInt("level", 1);
        bool show = !Services.Settings.RemindersOn
                    && level >= Services.Save.GetInt(NextAskKey, 2);
        panel.SetActive(show);
    }

    public async void Yes() // On Click () → ReminderPrompt.Yes
    {
        panel.SetActive(false);
        bool allowed = await Services.Notifications.AskPermissionAsync();
        Services.Settings.RemindersOn = allowed;
        if (!allowed) Services.Save.SetInt(NextAskKey, int.MaxValue);
        Debug.Log($"Reminders: player said yes, system answer = {allowed}");
    }

    public void NotNow() // On Click () → ReminderPrompt.NotNow
    {
        panel.SetActive(false);
        Services.Save.SetInt(NextAskKey, Services.Save.GetInt("level", 1) + 3);
        Debug.Log("Reminders: not now, ask again in 3 levels");
    }
}