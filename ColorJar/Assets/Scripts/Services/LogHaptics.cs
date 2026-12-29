using UnityEngine;

// LogHaptics.cs: the Editor has no Java, so we log every moment instead
public class LogHaptics : IHapticsService
{
    public void Play(Haptic kind)
    {
        if (!Services.Settings.VibrationOn) return;
        Debug.Log($"Haptic: {kind}");
    }
}