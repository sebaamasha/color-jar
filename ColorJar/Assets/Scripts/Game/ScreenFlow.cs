using UnityEngine;
using UnityEngine.SceneManagement;

// Put it on an empty GameObject in each scene, e.g. one called "ScreenFlow".
public class ScreenFlow : MonoBehaviour
{
    public void Play()                                                 // Play button
    {
        Services.Haptics.Play(Haptic.Tap);
        SceneManager.LoadScene("Level");
    }
    public void Back() => SceneManager.LoadScene("Home");              // Back button
    public void OpenSettings() => SceneManager.LoadScene("Settings");  // Settings button in Home
}