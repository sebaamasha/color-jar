// SettingsService.cs: settings stored through ISaveService
public class SettingsService : ISettingsService
{
    readonly ISaveService save;

    public SettingsService(ISaveService save) { this.save = save; }

    public bool SoundOn
    {
        get => save.GetInt("sound_on", 1) == 1;
        set => save.SetInt("sound_on", value ? 1 : 0);
    }

    public bool VibrationOn
    {
        get => save.GetInt("vibration_on", 1) == 1;
        set => save.SetInt("vibration_on", value ? 1 : 0);
    }

    public bool RemindersOn
    {
        get => save.GetInt("reminders_on", 0) == 1;
        set => save.SetInt("reminders_on", value ? 1 : 0);
    }
}