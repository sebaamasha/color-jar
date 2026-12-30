# Integration notes: Google Mobile Ads

## Version

- Google Mobile Ads for Unity **11.8.0**, from OpenUPM, pinned in `Packages/manifest.json` (`"com.google.ads.mobile": "11.8.0"`). 11.8.0 was the latest release on 29.12.2026 (GitHub `googleads/googleads-mobile-unity`, latest tag `v11.8.0`).
- It brings External Dependency Manager for Unity (EDM4U).
- Android libraries it resolved (from the merged manifest): `play-services-ads-api 25.6.0`, `play-services-measurement-sdk-api 20.1.2`, `androidx.work:work-runtime 2.7.0`, `androidx.core 1.10.1`.
- Docs used: Google's Unity quick-start (developers.google.com/admob/unity/quick-start) and rewarded ads page (developers.google.com/admob/unity/rewarded).

## Steps we did

1. Edit > Project Settings > Package Manager > Scoped Registries > +: Name `OpenUPM`, URL `https://package.openupm.com`, Scope `com.google`. Save.
2. Window > Package Management > Package Manager > My Registries > OpenUPM > Google Mobile Ads for Unity 11.8.0 > Install. Enabled auto-resolution when EDM4U asked.
3. Assets > Google Mobile Ads > Settings: Android app ID = Google's sample `ca-app-pub-3940256099942544~3347511713`. iOS left empty.
4. Assets > External Dependency Manager > Android Resolver > Force Resolve. It wrote `mainTemplate.gradle`, `gradleTemplate.properties` and `settingsTemplate.gradle` under `Assets/Plugins/Android`, plus resolver settings in `ProjectSettings`.
5. Committed `manifest.json`, `packages-lock.json`, `GoogleMobileAdsSettings.asset`, the Gradle templates and the resolver settings. Never `Library`.
6. Code: `IAdsService`, `AdMobAdsService` (the only file with `using GoogleMobileAds.Api`), `DummyAdsService` in the Editor, picked in `Bootstrap` with `#if UNITY_ANDROID && !UNITY_EDITOR`. Rewarded unit = Google's test unit `ca-app-pub-3940256099942544/5224354917`.
7. Built for Android and checked the test ad on a Xiaomi phone: the button turns on, the ad plays, coins arrive once, the next ad loads.

## Steps the docs didn't mention

- The phone (Xiaomi) blocked install from Unity's Build And Run (`INSTALL_FAILED_USER_RESTRICTED`, it needs "Install via USB", which needs a Xiaomi account). We built the APK and installed it by copying it to the phone.
- After a clean clone, Unity opens on the Windows platform: the active platform lives in `Library`, which is not in git. Build Profiles > Android > Switch Profile first.

- After a clean clone, EDM4U asks "Run auto-resolution now?" in a small window that can hide behind the build progress bar, and the build waits for it forever. Run Assets > External Dependency Manager > Android Resolver > Force Resolve, and answer that window, before the first build.

## Clean pull check

Our team has one member and one laptop, so the "second laptop" check was done on the same laptop, in a new folder, from a fresh `git clone` of `main` (commit `1ad9ecd`):
`C:\Projects\color-jar-clean-check` > opened in Unity 6000.6.9f1 > Switch Profile to Android > Build.
Result: Succeeded: Android release build in 830 s (13 min 50 s), APK 51.3 MB, no errors. The first try hung for 44 minutes in BuildPreProcess: EDM4U opened an "Android Auto-Resolution" dialog ("Android Resolver has detected dependency changes. Run auto-resolution now?") behind the build window, and it could not be clicked while the build waited for it. We stopped the build, answered Resolve, and built again.

## One thing a tutorial or an AI tool gets wrong

- **Wrong:** older tutorials and AI answers load a rewarded ad with the old API: `rewardedAd = new RewardedAd(adUnitId);` then `rewardedAd.LoadAd(request);`, and give the reward in an `OnUserEarnedReward` event. With 11.8.0 this does not compile: `RewardedAd` has no public constructor and no `LoadAd`.
- **The doc line that fixed it:** the rewarded ads page loads with the static method `RewardedAd.Load(adUnitId, adRequest, (RewardedAd ad, LoadAdError error) => { ... })`, and pays in the callback of `rewardedAd.Show((Reward reward) => { ... })`. It also says ad events can arrive off Unity's main thread, so our service queues every callback and runs it in `Update`.

