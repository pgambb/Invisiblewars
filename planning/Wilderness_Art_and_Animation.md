# Wilderness pursuit art and animation brief

> **Current planning status.** The race, captor battle, storm, music, illustrated story and escort are playable. Use this brief to review remaining landmark or animation polish and race readability at board scale. The question of how to fill quiet stretches is still open. [Outstanding work](README.md)

Prebuild inventory for the board after the Red Sea. The current race design is in [Wilderness Pursuit](Archived/Wilderness_Pursuit_and_Level_15.md). Quantities below are proposed for a first playable version.

## Art direction

Give the whole board a recognizable silhouette: Sinai rises in the center, four landmarks sit on its flanks, and a road toward Nebo leaves the circuit. Treat Sinai and Nebo as visually distinct places. Paint the broad landscape in the campaign's illustrated style. Render moving pieces from Blender with the established campaign camera, materials, scale and foot shadows. Reserve the strongest contrast for the hero, visible runners and their identifiers. Keep cloud effects inside the summit silhouette and landmark effects low enough to see who is on a tile.

### Scrolling-world artwork

Compose four adjoining landscape sectors around Sinai at gameplay zoom. Allow overlap at the joins and paint enough beyond the outside bends for the follow camera at supported aspect ratios. Keep terrain, road markers and moving figures on separate layers. Test a gray-box camera move from one sector through a fork into the next before committing to the landscape resolution. Use that test to check distant landmark silhouettes, head-sign legibility, fork selection and camera comfort on a nine- or ten-step roll.

## Existing work to carry forward

| Candidate | What the inventory supports | What this chapter needs |
| --- | --- | --- |
| Moses | art/blender/Moses.blend and the Story/MosesRaised and MosesRest renders establish his appearance. | Pose that same Moses horizontally in the carry assembly; add recovery, supported stance and an escort stride. Check the source's pose controls before estimating retargeting. |
| Israelites | FalseGuide, Hewer and RavineAmbusher Blender sources have corresponding board walk, attack, hit, defeat and freed artwork in PrototypeArt. | Prototype with those actors. Adapt clothing and props, render a faster running stride and maintain costume continuity in the freed pose and close-up. |
| Hero, die and movement | BoardDie.blend, class walk art, BoardActors and BoardPathTiles are established assets and presentation references. | Reuse the hero and die; show the rolled face and segment modifier separately. Adapt route choices for mid-roll forks and runner badges for overlapping traffic. |
| Effects and encounter presentation | ExodusSpectacle and the Moses board provide references for warning, cover, timing and reduced motion. Existing battles show a defeated opponent becoming a freed person. | Author snake, spring, calf, dust and storm effects. The existing chariot pursuit distance controls enemy behavior; wilderness sight needs its own visual rules. |

## Production inventory

| Asset group | Models, illustrations and UI | Animation or state changes |
| --- | --- | --- |
| Board and exit | One illustrated circuit with four open shortcuts, clear shared entrances and rejoins, Sinai cloud layer, and a separate Nebo trail overlay. One summit battle backdrop. | Summit cloud banks drift; occasional local lightning and distant thunder. Trail revealed at the next junction when both requirements are met. Stable lit clouds in reduced motion. |
| Moses and his captors | Two demons with complementary silhouettes and the existing Moses in one synchronized Blender assembly. One ground pivot for the group. Staff badge above both. | Seize and lift for the opening; waiting/weight shift; synchronized running loop; labored stride as speed drops; interception, release and recovery. Keep hands visibly attached to wrists and ankles. Test mirrored and diagonal travel, bends and brief stops. Once freed, Moses keeps pace beside any hero, including through the remaining segment hunts. |
| Segment and ordinary runners | One shared human animation setup with four segment outfits (tablet keeper, water runner, serpent lookout, grape porter) and initially two ordinary outfits (sandal runner, striped-shield guard). Four marked pieces and two ordinary badges. Travel wraps, tied sandals, water skins, staffs or light shields identify them as people from the camp. | Ready, run, halt on encounter; close-up idle, attack, hit, defeat and freed state. Reuse fitting combat poses; re-render the matching outfit. Each freed segment bearer hands over their specific piece. NPCs with a larger die roll cover more ground using the same cycle. |
| North | Broken stone tablets and a golden calf with recognizable horns and bright molten seams. | Calf trots around both branches, banks at bends, briefly plants its hooves on contact. A few drips, smoke and a dull hoof sound sell hot metal. Player's remaining movement clears without a quiz. |
| East | Split rock, visible water source, spray arc and bright wet-tile marker. | Telegraph active spaces, burst, splash as hero passes, then pending recovery cue. Keep the tile readable in a still frame. |
| South | Fixed bronze serpent on a tall pole; separate live snake model instanced across the hazard spaces. | Emerge, coil and hold, brief strike on exact landing, withdraw before relocation. A coiled silhouette and hiss identify the hazard; neighboring road tiles remain readable. |
| West | Large bunch suspended between two supports by the camp and a distinct small grape pickup. | Light sway on the landmark; pickup disappears on hero contact and adds a pending recovery cue. Hand off to the same question and reward presentation as water. |
| Runner sight and HUD | Persistent road and landmarks; unique visible head signs; branch arrow; anonymous dust; four-piece map matching runner signs; Moses rescue indicator; next-roll bonus/penalty and recovery cue. | Refresh sight at each movement beat using connected-road distance. First test identifies within four spaces and hints at traffic five or six away. Fade badges and arrows with the runner. Give dust a silent equivalent, avoid revealing a distant runner's identity, and keep all essential signs readable in reduced motion. |
| Summit and handoff | One boss identity and battle silhouette to approve. Existing FallenAngel and specialist sources are possible starting points. A closing illustration can show Moses on Nebo and Joshua facing the Jordan. | Boss entrance, idle, attack, signature Fear tell, hit and defeat; escort arrival and closing transition. Joshua can appear in the closing illustration unless the story gives him a playable-board action. |

## First animation proof

Use one unpainted fork and rejoin, a hero marker, one marked Israelite, one ordinary runner and the carry group. Stage four moments at actual board scale: the group rounds a bend; a runner enters sight and reveals its badge; two actors cross on opposing routes; Moses touches down and takes his first steps beside the hero. Check small-window play, muted audio and reduced motion. The test succeeds if a player can identify Moses, pick the intended runner, tell which branch it took and recognize the rescue without opening the HUD. Then produce the other outfits and landmarks. Use the north sector first to test moving contact and the east sector first to test pass-through pickups.

Before final boss production, decide who guards Nebo and what single Fear action defines that fight. Before expanding the opening cinematic, decide whether interception frees Moses immediately or includes a separate carrier battle. Neither choice blocks a fork-and-carrier proof. This inventory is based on source files and existing render families; rig compatibility and finished visual quality require a Blender pose test.
## Broken Tablets fork trial

Two Israelites gather their rolled blankets off the outer road as the molten calf passes. At the route decision, the camera frames the fork and the route prompt identifies the calf's current branch and a nearby runner when present. Reduced motion shows the resting or gathered pose. Check whether a player can identify the safer branch unaided and whether this stretch feels more inhabited.
