# Decision log

Add an entry every time the team makes a real choice: a tool, a design, a trade-off.
About 1–2 entries a week. Newest at the top. Write the reasoning yourselves; AI may fix the wording.

## Template
```
## YYYY-MM-DD — [The decision, in a few words]
Options: [A] / [B] / [C]
Chose: [what] — [why]
AI: [what the AI suggested, and what you did with it — or "not used"]
Who: [name(s)]
```

## Example
```
## 2026-11-20 — Save progress locally first
Options: PlayerPrefs / JSON file / Cloud Save
Chose: JSON file now, Cloud Save later
Why: works offline, easy to move later
AI: suggested a SQLite database — rejected, too heavy for one save file
Who: Yuval
```

---

<!-- Your entries start here -->

## 2026-12-15 — Game Override: coins_per_level 50 vs 80
- **Key:** `coins_per_level` in Remote Config (`development`). The game already reads it in `Ugs.LoadConfigAsync`, with `EconomyConfig` as the default.
- **Values and for whom:** everyone keeps 50 (the Remote Config default). The override "Coins per level test" gives 80 to 50% of all players (targeting: JEXL `true`, rollout 50%), starting now, priority medium.
- **Hypothesis:** if coins per level go from 50 to 80, players win more levels per session, because the first Extra Jar upgrade comes sooner and feels reachable.
- **Why this key:** 50 was a guess from my economy sheet. With only 3 upgrades, more coins could also make the game too easy: players reach the max fast and have nothing left to play for. Only a test can tell which effect is bigger.
- **Goal number:** levels won per player per day (`level_completed` with result = "won"), split by `config_assigned.coins_per_level`.
- **Guard number:** the share of players who buy at least one upgrade (`upgrade_bought`) must not drop. If the 80 group stops buying, coins stopped meaning anything.
- **Length:** decided before the start: at least 14 days, no peeking and stopping early. A class game will not reach enough players to be sure; the point here is the flow.
- **What I saw while testing:** on my laptop every new anonymous player got 80; the group seems to stay with the device. My first run today, before the override existed, got 50.
- **AI:** Claude explained Game Overrides from the Lesson 7 slides and suggested the hypothesis and the numbers; I chose the key, and the goal and guard numbers after it explained why each one matters.
- **Who:** Seba Amasha

## 2026-12-09 — Save conflict rule: unsynced progress on the phone wins, otherwise the cloud
- **Options:** last write wins / keep the most progress / ask the player / unsynced phone progress wins, otherwise the cloud
- **Chose:** unsynced phone progress wins, otherwise the cloud. After signing in to an account, the cloud always wins.
- **How it works in my code:** every `SetInt` in `CloudSaveService` writes the phone first and sets a `save_dirty` flag. `PushAsync` clears the flag only when the push to Cloud Save worked. In `LoadAsync`: if the flag is set, the phone's save is pushed to the cloud; if not, the cloud's save replaces the phone's. `AccountScreen.SignIn` calls `LoadAsync(cloudWins: true)`.
- **Why:** the two cases I care about both work. Played offline on the bus: the phone has new progress the cloud never saw, so the phone wins and nothing is lost. Reinstalled: the phone is empty and not dirty, so the cloud wins and the progress comes back. My game has no levels saved yet, so "keep the most progress" has no single number to compare, and asking the player is one more screen for a case that is rare with one phone. The risk I accept: with two phones offline at the same time, the one that syncs last wins.
- **AI:** Claude wrote CloudSaveService with the dirty flag and explained the options from the Lesson 6 slides; I tested offline play, reinstall (clear PlayerPrefs) and sign-in, and chose this rule.
- **Who:** Seba Amasha

## 2026-12-03 — Frame rate: 30 fps
- **Options:** 30 fps / 60 fps / leave it to the device default
- **Chose:** `Application.targetFrameRate = 30`, set in Bootstrap
- **Why:** Color Jar is a calm puzzle: most of the time nothing moves, the player is thinking. 30 fps (33.3 ms a frame) is smooth enough for tapping a jar and a short pour, and it halves the work compared with 60, so the phone stays cooler and the battery lasts longer in a 1–3 minute session. If the pour animation looks choppy on a phone, I'll raise it to 60 only while pouring.
- **AI:** Claude explained the options from the Lesson 5 slides; I chose 30 because my game is a slow puzzle, not a runner.
- **Who:** Seba Amasha

## 2026-11-26 — The first sink: an Extra Jar upgrade, base 80, growth 1.5, max 3
- **Options:** extra time per level / an extra jar / a bigger coin reward per level / new jar themes
- **Chose:** an Extra Jar upgrade. Each level of the upgrade gives one more Extra Jar use in every level. Base cost 80, growth 1.5, max level 3.
- **Why:** in the sort games I played, coins bought an extra jar or more time when I was stuck. Color Jar has no timer, so the extra jar fits the game as it is (it's already a helper in my pitch). Max 3 and a growing price answer the feedback on my pitch: helpers stay limited, so buying them doesn't make levels trivial. With 50 coins a level and about 2 levels a session, base 80 gives the first upgrade in the first session and the next ones every 1–2 sessions, so both checks in the economy sheet say Yes.
- **Later:** I'd rather the extra jar be bought inside a level only when I need it and gone after the level. For this milestone I kept a permanent upgrade, because the sink has to be remembered after closing the app. Timed levels are also an idea for the final game, and then extra time could be a second sink.
- **AI:** Claude suggested a few options and the first numbers; the ideas of extra jar or extra time came from games I played, and I chose the extra jar and the max of 3.
- **Who:** Seba Amasha

## 2026-11-19 — Save goes through an interface (ISaveService)
- **Options:** call PlayerPrefs directly from every screen / one ISaveService interface with a PlayerPrefs implementation behind it
- **Chose:** ISaveService, with PlayerPrefsSaveService today
- **Why:** screens only know the contract (GetInt / SetInt), not how saving works. Later in the course progress moves to cloud save: I write one new class and change one line in Bootstrap, and no screen changes. It also means only one class touches PlayerPrefs, so the settings service saves through the same interface instead of having its own way to save.
- **AI:** Claude explained the pattern from the Lesson 3 slides and wrote the code with me; I chose to keep it this way and checked that coins and the sound setting survive closing the game.
- **Who:** Seba Amasha


## 2026-11-03 — Game direction: a Water Sort puzzle ("Color Jar")
- **Options:** Water Sort / Tile Match / Stack / Block Blast / Parking Jam
- **Chose:** Water Sort
- **Why:** I'm working alone and this is my first game, so I wanted something challenging but realistic to finish. Water Sort has simple tap controls that fit one thumb, clear levels and goals, and the main work is in the logic and the data (pour rules, win check, level data, and maybe generating solvable levels), which fits a software engineering course.
- **AI:** Claude suggested several genres and ranked them by difficulty for a solo beginner; I compared them and chose Water Sort myself.
- **Who:** Seba Amasha
## 2026-12-29: When we ask for the notification permission, and the reminder rule

**Context:** On Android 13+ the system can ask for notifications only twice. A "Don't allow" at the first launch, before the player knows the game, loses the reminder for good.

**Decision: when we ask**
- Never at launch. Our own question "Want a reminder when your jars are waiting?" shows on Home only after the first level is won.
- "Yes" opens the system dialog. "Not now" uses no system ask, and we ask again after 3 more levels.
- If the system answer is "Don't allow", we don't ask again.

**Decision: the reminder rule**
- When: one reminder, scheduled when the player leaves the game (OnApplicationPause(true)), 24 hours later, moved into awake hours 09:00-22:00. Cancelled when the player comes back.
- Text: title "Your jars are waiting", text "Level N is ready to sort" (the level they are on, so it is true).
- How often: at most one a day. We cancel before we schedule, so reminders never stack. Inexact time, so no SCHEDULE_EXACT_ALARM.

**Trade-off:** fewer players see the system dialog, but the ones who do have already said yes once, so more of them allow it.

## 2026-12-30: Where the rewarded ad sits, and why

**Context:** Milestone 9 adds one rewarded ad. It must be a choice, not something that interrupts the puzzle.

**Decision:**
- A "Watch ad: +N coins" button on Home. N is the coins of one won level (`coins_per_level` from Remote Config, so 50 or 80 in the Game Override test).
- It shows only after the first level is won, so never at the first launch, and it sits between rounds, not inside a level.
- The button is off until an ad is loaded. Coins are paid only in the reward callback; closing early pays nothing. The next ad loads after the last one closes.

**Why:** coins buy the Extra Jar upgrade, so an ad is a shortcut to the next upgrade, not a way around playing. Paying the same as one level, not more, keeps playing the best way to earn.

**Trade-off:** a "double coins after a win" offer would be seen more often (it is shown at the moment of the win), but it needs a win screen we don't have yet. We may move it there in the final game.
