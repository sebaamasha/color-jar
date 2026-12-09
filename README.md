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
Sign in, "reinstall", sign in again, progress is back: [video](VIDEO_LINK_HERE)
Recorded in the Unity Editor: "Edit → Clear All PlayerPrefs" stands for a reinstall (it deletes the local save and the anonymous session token, like uninstalling does).


## Economy
- Economy sheet: [Color Jar – Economy sheet](https://docs.google.com/spreadsheets/d/11NBfF-GjFemjhJcRl-Lgsii-D6ruwureKFjtRiFAJ14/edit?usp=sharing)
- Every economy number lives in `ColorJar/Assets/Config/EconomyConfig.asset`, read through `Services.Config.Economy`.
- Sources: 50 coins per level won, about 2 levels per session.
- Sink: the Extra Jar upgrade (one more Extra Jar per level), base cost 80, growth 1.5, max level 3.

## Art
Where every image comes from: [CREDITS.md](CREDITS.md)