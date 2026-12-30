# Permissions

Every permission in the final merged manifest of the Android release build (30.12.2026, with Google Mobile Ads 11.8.0), who added it, and why.

Checked in:
- Final manifest: `Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/intermediates/merged_manifest/release/processReleaseMainManifest/AndroidManifest.xml`
- Who added each line: `Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/intermediates/manifest_merge_blame_file/release/processReleaseMainManifest/manifest-merger-blame-release-report.txt`

## Permissions

| Permission | Kind | Added by | Why |
|---|---|---|---|
| `android.permission.VIBRATE` | Install-time | Our game: `Assets/Plugins/Android/AndroidManifest.xml` (custom main manifest, merged through `:unityLibrary`) | `AndroidHaptics` calls `Vibrator.vibrate(VibrationEffect)` through JNI. Without it the call throws `SecurityException`. |
| `android.permission.INTERNET` | Install-time | Unity (`:unityLibrary`), because the game uses the network | Unity Gaming Services (sign-in, Cloud Save, Remote Config, Analytics) and loading ads. |
| `android.permission.ACCESS_NETWORK_STATE` | Install-time | `:unityLibrary`, new since Google Mobile Ads was installed (not in the build before it) | The ad SDK checks if there is a connection before it asks for an ad. |
| `android.permission.POST_NOTIFICATIONS` | Runtime (Android 13+) | Mobile Notifications package (`:unityLibrary:mobilenotifications.androidlib`) | The return reminder. Asked after our own "Want a reminder?" question, never at launch. |
| `com.google.android.gms.permission.AD_ID` | Install-time | Ad SDK: `com.google.android.gms:play-services-ads-api:25.6.0` | Reads the phone's advertising ID, to pick and count ads. Google Play's Data safety form asks about it. |
| `android.permission.ACCESS_ADSERVICES_AD_ID` | Install-time | Ad SDK: `play-services-ads-api:25.6.0` | Android's Privacy Sandbox version of the advertising ID. |
| `android.permission.ACCESS_ADSERVICES_ATTRIBUTION` | Install-time | Ad SDK: `play-services-ads-api:25.6.0` | Privacy Sandbox: measuring which ad led to an install or a click. |
| `android.permission.ACCESS_ADSERVICES_TOPICS` | Install-time | Ad SDK: `play-services-ads-api:25.6.0` | Privacy Sandbox: interest topics the phone keeps, used to choose ads. |
| `android.permission.WAKE_LOCK` | Install-time | Ad SDK dependency: `com.google.android.gms:play-services-measurement-sdk-api:20.1.2` | Keeps the CPU awake for a moment while the SDK sends its measurement data. |
| `android.permission.FOREGROUND_SERVICE` | Install-time | Ad SDK dependency: `androidx.work:work-runtime:2.7.0` | WorkManager, which the SDK uses to run small background jobs. |
| `com.sebaamasha.colorjar.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION` | Signature (only our own app) | AndroidX Core 1.10.1 (`androidx.core:core`), used by Mobile Notifications and the ad SDK | Lets the app register broadcast receivers that other apps can't call (Android 13+). Not shown to the player. |

## Other entries the ad SDK added

| Entry | What it is |
|---|---|
| `<activity android:name="com.google.android.gms.ads.AdActivity">` | The screen the SDK uses to show the full-screen rewarded ad. |
| `<meta-data android:name="com.google.android.gms.ads.APPLICATION_ID">` | The app ID from Google Mobile Ads Settings. Ours is Google's sample ID `ca-app-pub-3940256099942544~3347511713`. Without it the app closes at launch. |

## Not in the manifest, on purpose

- `SCHEDULE_EXACT_ALARM`: "Schedule at exact time" is left at Nothing. A reminder for tomorrow does not need an exact time.
- `RECEIVE_BOOT_COMPLETED`: "Reschedule on Device Restart" is off. If the phone restarts, the reminder is lost, and the player gets a new one the next time they leave the game.
