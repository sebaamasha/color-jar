using UnityEngine;
using UnityEngine.SceneManagement;

// The only script in the Bootstrap scene, the first scene in the Scene List.
// Order: local services first (the game can always play), then the cloud, then Home.
public class Bootstrap : MonoBehaviour
{
    [SerializeField] EconomyConfig economy; // drag the EconomyConfig asset here: the defaults

    async void Start()
    {
        DontDestroyOnLoad(gameObject);     // Services survives every scene change
        Application.targetFrameRate = 30;  // calm puzzle: 30 fps is enough and saves battery and heat

        Services.Save = new CloudSaveService();                       // 1 · save: phone now, cloud later
        Services.Config = new ScriptableObjectConfigService(economy); // 2 · config: the asset as default
        Services.Settings = new SettingsService(Services.Save);       // 3 · settings, saved through save

        bool online = await Ugs.StartAsync();                         // 4 · UGS + anonymous sign-in
        if (online)
        {
            var remote = await Ugs.LoadConfigAsync(economy);          // 5 · Remote Config on top of the asset
            Services.Config = new ScriptableObjectConfigService(remote);
            await Services.Save.LoadAsync();                          // 6 · Cloud Save, with my conflict rule
        }

        Debug.Log($"Bootstrap: ready, online = {online}");
        SceneManager.LoadScene("Home"); // only now: the first screen
    }

    void OnApplicationPause(bool paused)
    {
        if (paused) _ = Services.Save.PushAsync(); // checkpoint: the app goes to the background
    }
}