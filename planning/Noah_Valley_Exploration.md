# Noah Valley exploration

Active design for the second campaign board. Eden is the playtested reference for travel. Noah’s Ark construction yard is the visual reference for this chapter.

## The first playable route

Keep the original NoahValley painting as the center of a continuous landscape. The ark, hut, scaffolds, and stream should be recognizable from the opening view. Lay out a three-by-three illustration as in Eden, with the original board scale available in each region. Review the center and two adjoining regions in the game camera before finishing the outer six. Match the stream banks, ground height, lighting and road endpoints across their seams.

| Route | What the player finds |
|---|---|
| Valley Approach → Timber Yard → Worksite Fork | Introduce the fork early enough to offer a genuine choice before the first compulsory fight. The ark gives the player a bearing. |
| Worksite Fork → Pitch Store → Scaffold Walk | A shorter, exposed approach. Place existing pitch and fire encounters here so the risk is readable from the setting. |
| Worksite Fork → Willow Bend → Stream Bank → Timber Crossing | A longer approach with a return loop to the worksite. A side road to Supply Shelter offers the inn. |
| Scaffold Walk → Ark Forecourt | Rejoin the routes for the Cinder Herald. Keep the chapter victory, story and onward travel wired to the existing boss. |
| Woodland and reed-bank spurs | Give each a visible landmark or discovery. Include a dead end where turning back is worthwhile. Treasure can also appear elsewhere. |

These connections are proposed. The current scene generator already names the landmarks. The first layout test should count actual traversable edges from Valley Approach to the boss. Starting at 13:00, a seven-edge trip reaches sunset’s end at 20:00. Aim for at least eight edges on the shortest legal route and twelve on the stream route. Check this with every shortcut open.

## Travel and encounters

- Start at maximum zoom out. Follow the hero, support zoom in and out, and cover undiscovered roads with cloud fog. Previewing or undoing a route spends nothing and reveals nothing.
- Keep the movement die. Click connected hexes in either direction, then press Proceed. At forks the player chooses the next leg. A partial move leaves the remaining steps available. End Turn or the last step engages an ordinary enemy on the final hex. A patrol interception ends movement immediately.
- Each step, search, prayer or fast costs one hour. Search a space once. Rest costs four hours, camping eight. Advance patrols through elapsed hours and award earned recovery, rounded down, if interrupted. Use Eden’s pre-roll patrol phase and avoid counting the first travel hour twice.
- Prompt to visit Supply Shelter for 4 silver or pass. Randomize the chest among legal empty spaces when the board is created, offer Search or Pass, and leave the opened chest visible and exhausted. Conceal bear traps until a turn ends there, then play the snap and clank.
- Sunrise runs 04:00–06:00, daylight 06:00–18:00, sunset 18:00–20:00, and night 20:00–04:00. Gain one World Fear per hour, two at night. Use one clock for lighting, sight distance, family routine and the pickpocket’s once-per-night attempt. A thief escaping with loot takes a legal road toward the boss at every fork.
- Retain Noah’s shadow, pickpocket, pitch enemies, defensive fire walls, and Cinder Herald. Only Noah and his family work on the ark. Place the existing beam event on the returning worksite road. Cue morning work, midday meal, afternoon work and the walk home at dusk from the chapter clock.
- Separate balance decision after the route playtest: whether Noah inherits Unnatural Night and what idol chance sits between Eden’s 5% and Abraham’s 15%. First measure ordinary night timing and enemy Fear use on these roads.

## Implementation order and acceptance

1. Build the reversible road graph from the existing Noah space IDs and the proposed additions. Share Eden’s path planning, sight and hourly travel where the behavior matches. Keep chapter landmarks, art placement and encounters in Noah’s own data. Check connectivity, reciprocal roads, boss distance, chest candidates and reachability of the hut area, inn and both approaches.
2. Generate NoahValley.unity and walk both routes using the campaign entrance from Eden. Inspect road seams and HUD at both zoom limits. Compare the central yard against the original scene at the same zoom. Test a fork, reversal and fog boundary before adding outer scenery.
3. Exercise a complete night including dusk during movement, midnight during camp, a stolen-item chase and dawn during recovery. Verify hidden traps, an opened chest on revisit, a stationary enemy passed with movement left, and an interception during rest.
4. Verify board restart and an existing campaign save entering Noah. Defeat the Cinder Herald, check rewards and onward travel, then rebuild the Windows campaign. Run one Eden regression trip before handing off the build.

Record the shortest-route arrival time, detour arrival time, number of forced fights and any point where the ark disappears as a useful landmark during the first playtest.
