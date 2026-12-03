using UnityEngine;
using UnityEngine.SceneManagement;

// The only script in the Bootstrap scene, the first scene in the Scene List.
public class Bootstrap : MonoBehaviour
{
    [SerializeField] EconomyConfig economy; // drag the EconomyConfig asset here

    void Awake()
    {
        DontDestroyOnLoad(gameObject); // Services survives every scene change
        Application.targetFrameRate = 30; // calm puzzle: 30 fps is enough and saves battery and heat

        Services.Save = new PlayerPrefsSaveService();                 // 1 · save
        Services.Config = new ScriptableObjectConfigService(economy); // 2 · config
        Services.Settings = new SettingsService(Services.Save);       // 3 · settings, needs save

        Debug.Log("Bootstrap: services ready");
        SceneManager.LoadScene("Home"); // only now: the first screen
    }
}