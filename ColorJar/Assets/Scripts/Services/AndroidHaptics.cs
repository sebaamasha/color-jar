#if UNITY_ANDROID
using System;
using UnityEngine;
using UnityEngine.Android;

// AndroidHaptics.cs: C# calls Android's Vibrator through JNI (AndroidJavaObject)
public class AndroidHaptics : IHapticsService
{
    readonly AndroidJavaObject vibrator; // looked up once, kept
    readonly AndroidJavaClass effects;

    public AndroidHaptics()
    {
        var activity = AndroidApplication.currentActivity;
        vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
        effects = new AndroidJavaClass("android.os.VibrationEffect");
    }

    public void Play(Haptic kind)
    {
        if (!Services.Settings.VibrationOn) return;

        string name = kind switch
        {
            Haptic.Tap => "EFFECT_TICK",
            Haptic.Win => "EFFECT_HEAVY_CLICK",
            Haptic.Unlock => "EFFECT_DOUBLE_CLICK",
            _ => "EFFECT_CLICK",
        };

        try
        {
	    if (kind == Haptic.Win)
            {
                // EFFECT_HEAVY_CLICK is too weak on some phones (felt nothing on a Xiaomi),
                // so the big moment gets a short 80 ms buzz instead
                using var buzz = effects.CallStatic<AndroidJavaObject>("createOneShot", 80L, -1);
                vibrator.Call("vibrate", buzz);
                return;
            }
            int id = effects.GetStatic<int>(name);
            using var effect = effects.CallStatic<AndroidJavaObject>("createPredefined", id);
            vibrator.Call("vibrate", effect);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Haptic failed: {e.Message}");
        }
    }
}
#endif