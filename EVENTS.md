# Event plan

Every event below is a custom event, defined in Event Manager in the `development` environment, and sent only through `Services.Analytics` (`IAnalyticsService` → `UgsAnalytics`). Screens never call the Analytics SDK.

| Event | When it's sent | Parameters (type) | Question it answers |
|---|---|---|---|
| `level_started` | the Level screen opens (`LevelResult.Start`) | `level_index` (int) | How many players try each level? |
| `level_completed` | the player wins or loses a level | `level_index` (int), `result` (string: "won" / "lost"), `coins_earned` (int), `time_sec` (int) | Which level is too hard? How long does a level take? Do coins come in as fast as the economy sheet says? |
| `upgrade_bought` | an Extra Jar upgrade is bought in Home | `upgrade_level` (int), `price` (int), `coins_left` (int) | Does anyone use the shop? How soon after starting? |
| `account_created` | the player saves a username and password | none | Do players care enough about their progress to make an account? |
| `sound_changed` | the player turns sound on or off in Settings | `sound_on` (bool) | Do players turn the sound off? Is the sound annoying? |
| `config_assigned` | after the Remote Config fetch in Bootstrap | `assignment_id` (string), `coins_per_level` (int) | Which Game Override group is the player in (50 or 80 coins)? |

Standard events sent by Unity for free and used here: `gameStarted`, `gameRunning`.

## Funnel
From opening the game to the first purchase:

`gameStarted` → `level_started` → `level_completed` (result = "won") → `upgrade_bought`

The biggest drop in this funnel is the next thing to fix.