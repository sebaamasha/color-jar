# Permissions

Every permission in the final merged manifest of the Android release build (29.12.2026), who added it, and why.

Checked in:
- Final manifest: `Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/intermediates/merged_manifest/release/processReleaseMainManifest/AndroidManifest.xml`
- Who added each line: `Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/intermediates/manifest_merge_blame_file/release/processReleaseMainManifest/manifest-merger-blame-release-report.txt`

| Permission | Kind | Added by | Why |
|---|---|---|---|
| `android.permission.VIBRATE` | Install-time | Our game: `Assets/Plugins/Android/AndroidManifest.xml` (custom main manifest, merged through `:unityLibrary`) | `AndroidHaptics` calls `Vibrator.vibrate(VibrationEffect)` through JNI. Without it the call throws `SecurityException`. |
| `android.permission.INTERNET` | Install-time | Unity (`:unityLibrary`), because the game uses the network | Unity Gaming Services: anonymous sign-in, Cloud Save, Remote Config, Analytics. |
| `android.permission.POST_NOTIFICATIONS` | Runtime (Android 13+) | Mobile Notifications package (`:unityLibrary:mobilenotifications.androidlib`) | The return reminder. On Android 13+ the player is asked after our own "Want a reminder?" question, never at launch. |
| `com.sebaamasha.colorjar.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION` | Signature (only our own app) | AndroidX Core 1.9.0 (`androidx.core:core`), a dependency of Mobile Notifications | Lets the app register broadcast receivers that other apps can't call (needed on Android 13+). It is not shown to the player. |

## Not in the manifest, on purpose

- `SCHEDULE_EXACT_ALARM`: "Schedule at exact time" is left at Nothing. A reminder for tomorrow does not need an exact time.
- `RECEIVE_BOOT_COMPLETED`: "Reschedule on Device Restart" is off. If the phone restarts, the reminder is lost, and the player gets a new one the next time they leave the game.
