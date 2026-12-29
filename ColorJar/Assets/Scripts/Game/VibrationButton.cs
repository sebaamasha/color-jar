using TMPro;
using UnityEngine;

// VibrationButton.cs (Settings): turns every haptic on or off
public class VibrationButton : MonoBehaviour
{
    TMP_Text label;

    void Start()
    {
        label = GetComponentInChildren<TMP_Text>();
        Show();
    }

    public void Flip() // On Click () → VibrationButton.Flip
    {
        Services.Settings.VibrationOn = !Services.Settings.VibrationOn;
        Services.Haptics.Play(Haptic.Tap); // only felt when it was just turned on
        _ = Services.Save.PushAsync();
        Show();
    }

    void Show() => label.text = Services.Settings.VibrationOn ? "Vibration: On" : "Vibration: Off";
}