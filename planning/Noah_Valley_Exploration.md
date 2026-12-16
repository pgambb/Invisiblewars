# Noah Valley exploration

Active design for the second campaign board. Eden is the playtested reference for travel. Noah’s Ark construction yard is the visual reference for this chapter.

## Scripture and setting

Genesis describes a world filled with violence and an ark built of wood, sealed with pitch inside and out. Its proportions are long and narrow, with three decks and a door in the side. Those details should guide the northeast artwork. Genesis also places city building, tent dwelling, livestock keeping and metalworking before the flood. These give the settlement a visual vocabulary. The valley, its roads and its crossings are invented geography for this chapter. [Genesis 6:11�22](https://www.biblegateway.com/passage/?search=Genesis%206%3A11-22&version=KJV) � [Genesis 4:17�22](https://www.biblegateway.com/passage/?search=Genesis%204%3A17-22&version=KJV)

## How the valley plays

The southwest entrance and northeast destination belong to Noah�s story specifically. Shape this chapter around a river bend. At Timber Crossing the player finds the near end of a timber span torn away. Through the gap in the reeds they see pole marks and wood chips on the opposite bank. Someone has been hauling timber there. Draw the break clearly and end the road hexes at the bank.

From here the upland road doubles back through the market and quarry to a narrow crossing on bedrock. It reaches the cutting yard, where deep drag marks lead east. The low road follows the water downstream to a shallow ford near Supply Shelter and comes back up the far bank through Willow Bend. Let a player who explored the ford earlier recognize that second approach. Both routes reach the family�s land. A bend in the ridge screens the ark until the approach opens onto the yard.

Give the detours different payoffs. The deserted quarry can hold treasure, with a hidden trap possible on a chest. A high bank above the ford offers a view of the crossing and the patrol on it when within sight. A player who doubles back from that overlook has learned something valuable even without loot. At playtest, ask the player to point out where they think the crossing is and what in the landscape gave them that idea.

## The nine-region journey

The hero enters at the southwest town gate. The first fork offers a crowded market street or a drainage lane leading out toward the reeds. Let the player see what wickedness has done here through a robbed supply cart, shuttered homes and armed men watching a crossing. Human settlements give way to open pasture, timber roads and finally the isolated construction site in the northeast. Only Noah and his family work there. The Cinder Herald waits at the Ark Forecourt, discovered through exploration.

Proposed region layout, with north at the top. The locations outside the existing worksite are game settings.

| | West | Center | East |
|---|---|---|---|
| North | **Quarry village.** A patrol guards the cart road. A spent quarry ends in an optional cache site. | **Timber country.** Logging tracks rejoin at the sawpit. A fork leads east along the scaffold supply road. | **Noah’s farm and ark.** Family hut, work yard, scaffold and Ark Forecourt. A second approach enters from the south. |
| Middle | **Market town.** Shuttered stalls and a guarded gate. Take the quarry road north or follow the carts east. | **Timber Crossing.** The broken span overlooks the far-bank timber trail. Approach that bank from the quarry crossing or the downstream ford. | **Willow Bend.** The country lane climbs to the farm. A reed-bank spur ends at a possible treasure site. |
| South | **Valley Approach.** Start at the town gate. Streets run north to market and east to the drainage lane. | **Kilns and Pitch Store.** Rope Cutters and Pitch Bearers patrol the yards. A track leads north to the ruined span at Timber Crossing. | **Stream Bank.** A longer waterside road reaches Supply Shelter and loops north toward Willow Bend. |

Paint nine distinct adjoining regions, each covering roughly one original board at comparable detail. Use the current Noah painting as a scale and style reference. Place or repaint the ark in the northeast at its original apparent size when viewed at the same zoom. Widen the landscape by authoring more terrain. Keep buildings, carts, trees and people at a consistent scale across tile boundaries. Lay out the road exits and stream crossings on a single contact sheet before producing the full-resolution panels.

The horizon, fog and landmarks should let the player discover the way out of town. Keep the ark, boss marker and final road concealed from the starting view at maximum zoom out. Give forks local clues: timber carts head toward the sawpit, and cut logs collect upstream of the crossing. Players can follow those clues, take a detour or retrace their steps.

## Travel and encounters

- Start at maximum zoom out. Follow the hero, support zoom in and out, and cover undiscovered roads with cloud fog. Previewing or undoing a route spends nothing and reveals nothing.
- Keep the movement die. Click connected hexes in either direction, then press Proceed. At forks the player chooses the next leg. A partial move leaves the remaining steps available. End Turn or the last step engages an ordinary enemy on the final hex. A patrol interception ends movement immediately.
- Each step, search, prayer or fast costs one hour. Search a space once. Rest costs four hours, camping eight. Advance patrols through elapsed hours and award earned recovery, rounded down, if interrupted. Use Eden’s pre-roll patrol phase and avoid counting the first travel hour twice.
- Prompt to visit Supply Shelter for 4 silver or pass. Randomize the chest among legal empty spaces when the board is created, offer Search or Pass, and leave the opened chest visible and exhausted. Conceal bear traps until a turn ends there, then play the snap and clank.
- Sunrise runs 04:00–06:00, daylight 06:00–18:00, sunset 18:00–20:00, and night 20:00–04:00. Gain one World Fear per hour, two at night. Use one clock for lighting, sight distance, family routine and the pickpocket’s once-per-night attempt. A thief escaping with loot takes a legal road toward the boss at every fork.
- Retain Noah’s shadow, pickpocket, pitch enemies, defensive fire walls, and Cinder Herald. Only Noah and his family work on the ark. Place the existing beam event on the returning worksite road. Cue morning work, midday meal, afternoon work and the walk home at dusk from the chapter clock.
- Separate balance decision after the route playtest: whether Noah inherits Unnatural Night and what idol chance sits between Eden’s 5% and Abraham’s 15%. First measure ordinary night timing and enemy Fear use on these roads.

## Implementation order and acceptance

1. Block out all nine regions and their connected roads. Trace two complete southwest-to-northeast routes that enter the farm from different sides. Include loops, optional dead ends, multiple chest sites, trapped-chest candidates and distinct patrol circuits. Record shortest-route hours and compare encounter density in town and country. Reserve room in the country for exploration between fights.
2. Review the nine-panel art contact sheet and a same-zoom comparison of the original ark and the proposed northeast ark. Check road and water seams and verify that the southwest opening view gives away neither the boss nor his route.
3. Build the Noah road graph and scene using Eden’s travel controls and visibility rules. Keep chapter-specific art, landmarks and encounters in Noah’s data. Stage patrols on town streets and trade roads. Playtest crossing a patrol circuit, backing out of a dead end, opening a chest and triggering a trapped chest independently of landing on a hidden bear trap.
4. Enter from Eden and walk both routes in the campaign. Test dusk during travel, midnight during camp, a stolen-item chase, dawn during recovery, the family routine and the beam event. Check that cleared fog persists on retracing a road and that planning or zooming cannot expose a hidden encounter.
5. Verify board restart and entry from an existing save, the Cinder Herald fight, rewards and onward travel. Compare the time and forced encounters on a direct run and a treasure-hunting run. Check Eden travel again before releasing the Windows build.

## Implemented campaign board and playtest status

Noah Valley has nine distinct painted regions, 36 road spaces and 38 connections. The shortest route from the southwest gate to the northeast boss takes 13 steps before encounters or other actions. Four patrols use the road network. Three separate empty spaces receive chests, including one trapped chest. The ark approach stays under cloud until discovered.

Unity play-mode checks covered arrival through Eden, connected roads and region alignment, planning and committing a partial roll, reversing direction, ending a turn, searching a trapped chest, night and dawn, board reset, the Cinder Herald victory reward and travel to Abraham. The victory check staged the hero at the boss. An uninterrupted playthrough of each route, the nighttime thief chase, the beam event and a return from an older save still need player verification.
