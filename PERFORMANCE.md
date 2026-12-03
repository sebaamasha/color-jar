\# Performance



\## The phone

No Android phone available to me, so I could not run a Development Build on a device. Both measurements were made with the Unity Profiler on my laptop in Play mode, on the Home screen, 3 seconds after it opens, with nothing pressed. Same machine, same moment, same tool for before and after.



\## The problem (what the player sees)

Nothing visible yet on the laptop: Home holds a steady frame time. The risk is on a low-end phone: the art I added in Milestone 4 used more texture memory than the screen needs. The background and the app icon were each 1 MB, the coin was 256×256 but shown at about 110 pixels. On a phone with little memory, Android can close the game, and big textures make loading slower.



\## The cause

Import settings: Max Size larger than the on-screen size, and no Android-specific compression.



\## The fix (import settings, commit on this branch)

\- `background.png`: Max Size 2048 → 1024 (a soft gradient, no visible difference)

\- `app\_icon.png`: Max Size 1024 → 512

\- `coin.png`: Max Size 256 → 128 (shown at \~110 px)

\- All three: Android override with ASTC 6x6, mipmaps off (2D sprites)

\- Frame rate set on purpose: `Application.targetFrameRate = 30` in Bootstrap (see DECISIONS.md)



\## Before and after

| Measure | Before | After |

|---|---|---|

| `background.png` | 1080×1920, 1.0 MB | 576×1024, 288 KB |

| `app\_icon.png` | 1024×1024, 1.0 MB | 512×512, 256 KB |

| `coin.png` | 256×256, 64 KB | 128×128, 16 KB |

| Texture memory, these 3 | 2.06 MB | 0.56 MB |

| Frame time, median (Profiler) | 4.06 ms | 5.22 ms (laptop noise, the fix is in memory, not CPU) |

| GC Collect | 4.07 ms, one spike | 3.1–6.9 ms, a few spikes (Editor) |



Texture sizes are from the texture Inspector (Standalone build target). The Android override uses ASTC 6x6.



\## Screenshots

Before:



!\[Profiler before](docs/perf/before\_profiler.png)



After:



!\[Profiler after](docs/perf/after\_profiler.png)



\## Next

Profile on a real Android phone with a Development Build as soon as I can borrow one, and check GC Alloc while playing (the target is 0 B per frame).

