# Color Jar

**Team:** Seba Amasha · **Course:** Mobile Game Development, Shenkar

## The game in one sentence
Pour colors between jars to sort each color into its own jar, and come back every day for a daily coin reward and new jar themes to unlock.

## How to open and build
1. Open the project in Unity 6 LTS (the exact version is on Moodle).
2. File → Build Profiles → Android → Switch Platform.
3. Build and run on an Android phone.

## Repo map
| File | What it is |
|---|---|
| `pitch.md` | One-page pitch of the game |
| `DECISIONS.md` | Every real decision the team made, and why |
| `AGENTS.md` | Context for AI coding tools: architecture, rules, conventions |

## Architecture and data flow (v2)
Bootstrap starts everything in order, then opens Home. The phone always has the fast copy; the cloud gets it at checkpoints.

```mermaid
flowchart TD
    B["Bootstrap<br/>scene 0, no UI"] -->|"1 · Save"| CS["CloudSaveService<br/>behind ISaveService"]
    B -->|"2 · Config (asset as default)"| CFG["ScriptableObjectConfigService<br/>EconomyConfig.asset"]
    B -->|"3 · Settings"| SET["SettingsService (SoundOn)"]
    B -->|"4 · Start UGS, environment 'development'<br/>anonymous sign-in"| AUTH["Authentication<br/>Player ID"]
    AUTH -->|"5 · signed in"| RC["Remote Config<br/>coins_per_level, upgrade_base_cost,<br/>upgrade_growth (asset values are the defaults)"]
    AUTH -->|"6 · LoadAsync, my conflict rule"| CLOUD[("Cloud Save · development<br/>key 'progress'")]
    B -->|"7 · then loads"| H["Home"]

    H -->|"Win / Upgrade / Sound"| SETINT["Services.Save.SetInt"]
    SETINT -->|"instant, works offline"| LOCAL[("Phone: PlayerPrefs<br/>+ save_dirty flag")]
    SETINT -->|"PushAsync at checkpoints:<br/>level won, purchase, settings, app paused"| CLOUD
    CLOUD -.->|"offline: push fails, stays dirty,<br/>retried at the next checkpoint"| LOCAL

    H --> SCR["Settings screen<br/>Player ID, sign up, sign in"]
    SCR -->|"username + password<br/>same Player ID after reinstall"| AUTH
    SCR -->|"LoadAsync(cloudWins)<br/>progress is back"| CLOUD
```

Two assemblies: **Game** (Bootstrap, ScreenFlow, CoinCounter, SoundButton, UpgradeButton, LevelResult, ExtraJarsLabel, AccountScreen, SafeAreaFitter) → **Services** (ISaveService, PlayerPrefsSaveService, CloudSaveService, Ugs, IConfigService, ScriptableObjectConfigService, EconomyConfig, ISettingsService, SettingsService, Services). Services never references Game. Only Services talks to Unity Gaming Services.

## Account video
Reinstall → sign in → progress is back, on a real phone (OnePlus 11, Android, development environment): [video](https://drive.google.com/file/d/1hBDgjyyzqYXQBlnliBQ3h7Lxkj0oiIVj/view?usp=sharing)

1. The game is signed in to my account and shows my coins.
2. I uninstall the app and install it again from the APK.
3. The new install starts as a new anonymous player with 0 coins (new Player ID on the Settings screen).
4. I sign in with my username and password, and my coins and upgrade are back from Cloud Save.

The video is a bit longer than 60 seconds because installing the APK and the phone's security scan take time.


## Economy
- Economy sheet: [Color Jar – Economy sheet](https://docs.google.com/spreadsheets/d/11NBfF-GjFemjhJcRl-Lgsii-D6ruwureKFjtRiFAJ14/edit?usp=sharing)
- Every economy number lives in `ColorJar/Assets/Config/EconomyConfig.asset`, read through `Services.Config.Economy`.
- Sources: 50 coins per level won, about 2 levels per session.
- Sink: the Extra Jar upgrade (one more Extra Jar per level), base cost 80, growth 1.5, max level 3.

## Art
Where every image comes from: [CREDITS.md](CREDITS.md)


## Analytics and Game Override (Milestone 7)
- Event plan: [EVENTS.md](EVENTS.md) (6 custom events, parameters with types, one funnel)
- Analytics is behind `IAnalyticsService` (`UgsAnalytics`); consent is set in Bootstrap after `Ugs.StartAsync()`.
- Game Override "Coins per level test": `coins_per_level` = 80 for 50% of players, 50 for the rest. Every player sends `config_assigned` with the `assignmentId` and the value they got. The plan is in DECISIONS.md.

### Event Browser (development)
![Event Browser](docs/analytics/event_browser.png)

### Funnel
![Funnel](docs/analytics/funnel.png)


## When the phone interrupts

Tested on a Xiaomi phone (Android 13+).

- **Survives a kill:** progress is saved when the game loses focus and when it is paused (`Bootstrap.OnApplicationFocus` / `OnApplicationPause`: `PlayerPrefs.Save()` now, Cloud Save push after), not on quit.
  Video: play, swipe the game away, open it again, the progress is there: [phone video](https://drive.google.com/file/d/1FY1WFz3obi79ObUZ_FFIE5u4DUzrmebj/view?usp=sharing)
- **Pause on return:** coming back during a level shows a pause screen (`PauseMenu`, `Time.timeScale = 0`). The level timer adds up `Time.deltaTime`, so time away is not counted.
- **Return reminder:** Mobile Notifications 2.5.0, channel `reminders`, the permission asked only after our own "Want a reminder?" question (after the first win). One reminder is scheduled when the player leaves, cancelled when they come back, 24 h later inside 09:00-22:00. Rule in `ReminderRule.cs` and DECISIONS.md.

  ![Reminder notification on the phone](docs/interrupts/reminder_notification.png)

- **Haptics through a native call:** `IHapticsService` with `AndroidHaptics` (`VibrationEffect` through `AndroidJavaObject`) on the phone and `LogHaptics` in the Editor. Vibration toggle in Settings.

  | Moment | Effect |
  |---|---|
  | Play button | `EFFECT_TICK` |
  | +10 coins | `EFFECT_CLICK` |
  | Level won | 80 ms one-shot (`EFFECT_HEAVY_CLICK` was too weak to feel on the Xiaomi) |
  | Extra Jar bought | `EFFECT_DOUBLE_CLICK` |

- **Permissions:** every permission in the final manifest and who added it: [PERMISSIONS.md](PERMISSIONS.md)

## Rewarded ad

- **SDK:** Google Mobile Ads for Unity 11.8.0 from OpenUPM, pinned. Notes, steps and the clean pull check: [INTEGRATION.md](INTEGRATION.md)
- **Test IDs only:** Google's sample app ID and test rewarded unit. No real AdMob IDs in the repo.
- **Ads service:** `IAdsService`, registered in Bootstrap. `AdMobAdsService` on Android (the only file with Google's `using` lines), `DummyAdsService` in the Editor.
- **Placement:** "Watch ad: +N coins" on Home, after the first won level. Off until an ad is ready, coins only in the reward callback, the next ad loads after the last one closes. Why it sits there: DECISIONS.md.
- **Video (phone):** tap, test ad, coins: [rewarded ad video](https://drive.google.com/file/d/1ZjdNw3QeYnoRMzff4H--RXD5uy4dAKrO/view?usp=sharing)
- **What the SDK added to the manifest:** [PERMISSIONS.md](PERMISSIONS.md)
