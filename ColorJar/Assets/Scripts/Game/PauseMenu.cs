using UnityEngine;
using TMPro;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pausePanel;
    [SerializeField] TMP_Text timerLabel;

    public static float LevelSeconds { get; private set; }

    void Start()
    {
        LevelSeconds = 0f;
        Resume();
    }

    void Update()
    {
        LevelSeconds += Time.deltaTime;
        int s = Mathf.FloorToInt(LevelSeconds);
        if (timerLabel != null) timerLabel.text = $"Time: {s / 60}:{s % 60:00}";
    }

    void OnApplicationPause(bool paused) { if (!paused) Pause(); }

    void OnApplicationFocus(bool hasFocus) { if (!hasFocus) Pause(); }

    public void Pause()
    {
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
        Debug.Log("Level: paused");
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    void OnDestroy() { Time.timeScale = 1f; }
}