// ISettingsService.cs: player settings, saved with the rest of the progress
public interface ISettingsService
{
    bool SoundOn { get; set; }
    bool VibrationOn { get; set; }   // on by default
    bool RemindersOn { get; set; }   // off until the player says yes
}