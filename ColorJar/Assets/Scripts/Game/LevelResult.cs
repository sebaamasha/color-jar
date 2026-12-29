using UnityEngine;
using UnityEngine.SceneManagement;

// LevelResult.cs (Assets/Scripts/Game): stand-in Win and Lose buttons in Level,
// until the real pour-and-sort code decides when a level is won or lost.
public class LevelResult : MonoBehaviour
{
    int level;
    void Start()
    {
        level = Services.Save.GetInt("level", 1);
     
        Services.Analytics.LevelStarted(level);
    }

     int Seconds => Mathf.RoundToInt(PauseMenu.LevelSeconds); // game time, stops while paused

    public void Win() // On Click () → LevelResult.Win
    {
        int reward = Services.Config.Economy.coinsPerLevel; // from config (Remote Config, maybe a Game Override)
        Services.Save.SetInt("coins", Services.Save.GetInt("coins") + reward);
        Services.Save.SetInt("level", level + 1);
        Services.Analytics.LevelCompleted(level, true, reward, Seconds);
        Services.Haptics.Play(Haptic.Win);
        _ = Services.Save.PushAsync(); // checkpoint: level complete
        SceneManager.LoadScene("Home");
    }

    public void Lose() // On Click () → LevelResult.Lose
    {
        Services.Analytics.LevelCompleted(level, false, 0, Seconds);
        SceneManager.LoadScene("Home"); // no reward
    }
}