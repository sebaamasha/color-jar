using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UnityConsent;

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
        Services.Analytics = new UgsAnalytics();                      // 4 · analytics, behind IAnalyticsService
	#if UNITY_ANDROID && !UNITY_EDITOR
        	Services.Notifications = new AndroidNotifications();
	#else
        	Services.Notifications = new LogNotifications(); // the Editor has no Android
	#endif
	
	 // Both are MonoBehaviours on the Bootstrap object, so they get Update and Invoke
	#if UNITY_ANDROID && !UNITY_EDITOR
  	     Services.Ads = gameObject.AddComponent<AdMobAdsService>();
	#else
   	     Services.Ads = gameObject.AddComponent<DummyAdsService>(); // the Editor has no ad SDK
	#endif

        Services.Ads.Initialize(); // once, at launch
        Services.Notifications.Init();
        Services.Notifications.CancelAll(); // the player is back, old reminders are not true anymore
	#if UNITY_ANDROID && !UNITY_EDITOR
        	Services.Haptics = new AndroidHaptics();
	#else
    	    Services.Haptics = new LogHaptics(); // the Editor has no Java
	#endif

        bool online = await Ugs.StartAsync();                         // 5 · UGS + anonymous sign-in

        // Consent: granted at start, in development only. The real consent screen comes in the privacy lesson.
        // Without it nothing leaves the phone.
        EndUserConsent.SetConsentState(new ConsentState { AnalyticsIntent = ConsentStatus.Granted });

        if (online)
        {
            var remote = await Ugs.LoadConfigAsync(economy);          // 6 · Remote Config, maybe a Game Override
            Services.Config = new ScriptableObjectConfigService(remote);
            Services.Analytics.ConfigAssigned(Ugs.AssignmentId, remote.coinsPerLevel); // which test group
            await Services.Save.LoadAsync();                          // 7 · Cloud Save, with my conflict rule
        }

        Debug.Log($"Bootstrap: ready, online = {online}");
        SceneManager.LoadScene("Home"); // only now: the first screen
    }

     void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            SaveNow();
            Services.Notifications?.ScheduleReminder(Services.Save.GetInt("level", 1));
        }
        else
        {
            Services.Notifications?.CancelAll();
        }
    }

    void OnApplicationFocus(bool hasFocus) { if (!hasFocus) SaveNow(); }

    void SaveNow()
    {
        PlayerPrefs.Save();
        if (Services.Save != null) _ = Services.Save.PushAsync();
        Debug.Log("Bootstrap: saved on leave");
    }
}