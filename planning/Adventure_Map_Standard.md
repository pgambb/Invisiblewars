# Adventure map standard

Recorded 23 December 2026 from Peter's [complete architecture brief](Adventure_Map_Architecture_Brief.md) and accompanying concept image. Read both before future map design, generation, migration or tooling work.

## Status and sequence

Peter accepted Cleave, checked in release 77 as a recovery point, and explicitly authorized starting the Genesis update on 23 December 2026. The architecture assessment is complete. Implementation is now authorized, beginning with shared visual road geometry, traversal, discovery cover and editor authoring. Preserve the current rules, saves and other chapters while migrating Genesis incrementally.

## Standing design requirements

- Include the [Eden wildlife architecture requirements](Eden_Wildlife_Architecture.md): terrain masks, habitat boundaries, perch/grazing/water anchors, independent depth and concealed camera activation. Keep ambient navigation and timers separate from the gameplay graph; the foundations are established and Peter has now authorized the first ambient wildlife implementation.

- Design the adventure layout before its environmental artwork: start, destination, story objectives, roads, branches, optional routes, crossings, settlements and encounter locations. Preserve the illustrated style, camera perspective and visual quality.
- Preserve the logical movement graph and dice economy. Visual positions and curved traversal are independent: an ordinary connection still costs one movement point. Characters follow the visible road. Preserve selection, undo, confirmation, end-turn behavior and all existing story mechanics.
- Roads must avoid obstacles, use valid bridges/fords and settlement entrances, and retain character clearance. Validate footprints, anchors, visual bounds, entrances, sorting depth, terrain compatibility and scale. Subtle ground markers and temporary route highlights replace visual clutter without hiding legal choices.
- Investigate separate terrain, geography, roads, structures, decoration, interactive objects, characters, atmosphere, exploration concealment and UI layers. Support passing behind trees and through gates/archways. Preserve HUD and Arrange UI.
- Exploration concealment is a gameplay rule, independent of weather or decorative fog. Preserve discovery distances, previously discovered territory and saved exploration. Conceal all relevant layers, routes, objects and indicators. Camera motion, zoom, previews and tooltips must not reveal undiscovered information. No new visibility bonuses or class rules.
- Retain procedural replayability and deterministic seeds where appropriate. Separate stable geography from randomized encounters/rewards. Preserve each board's historical/geographical identity and scripted events; Genesis starts with untamed wilderness, primitive settlements, rivers, agricultural clearings and natural trails.
- Establish reusable environmental art standards for perspective, lighting, palette, scale, ground contact and shadows. Investigate transparent assets and a hybrid terrain-image approach before replacing existing pipelines. Do not introduce modern or unrelated medieval/fantasy architecture.
- Investigate a visual Unity map editor with node/curve editing, asset placement, terrain restrictions, encounters/patrols/story objectives, exploration and day/night previews, movement simulation, validation, save/load, undo/redo and editor-only diagnostics.
- Validate connectivity, objective reachability, crossings, overlaps, object/spawn accessibility, unintended shortcuts, visibility leaks, story progression and route distances over multiple seeds. Evaluate performance, memory and package-size costs.

## Keep move pads clear of the bottom HUD

On 26 December 2026 Peter reported that the Abraham health and action bar covered move pads. He had to zoom in to select them. Use Abraham as the regression case for future boards and camera work.

- Reserve the actual screen area occupied by the health bar, controls and projecting buttons. At route selection, keep the hero and the full clickable area of every legal, visible next step clear of those controls. Repeat after each planned step, branch change and undo. A player should never have to zoom to click a visible route.
- Test with the real HUD enabled at the initial and widest views, along the southern edge and corners, in 4:3, 16:9 and ultrawide layouts. Check larger UI settings. Project pad bounds to screen space and verify actual pointer selection. Keep HUD clicks from selecting the map underneath.
- In `EdenMap.UpdateEdenMap`, the current 18% clearance is based on the hero. `UpdateEdenPlanner` ignores pointer input over UI. Check the full set of selectable pads against the rendered HUD when framing the map. Preserve painted bounds, exploration visibility, saved zoom preferences, route costs and logical connections.

## Deferred investigation and prototype

The complete brief preserves all 17 architectural assessment questions. Identify the actual source files, classes, methods and art-generation pipelines before asserting how the existing map system works; the brief's description of nine images is an observation to verify. Compare Unity splines, custom curves and alternatives with explicit tradeoffs and migration phases.

After the assessment, propose an independent Adventure Map Sandbox with 20-30 spaces, a shepherd camp, winding road, at least three branches, village, merchant, river/stone bridge, mountain pass, forest, hidden treasure, optional encounter, roaming enemy and final destination. Use existing movement, exploration and camera rules. Keep campaign boards and player saves intact.

Visual reference: Peter's concept image attached on 23 December 2026, showing an illustrated elevated landscape with a shepherd camp, understated gold road markers, a winding branching road, gated settlement, river and stone bridge, and cloud-like concealed edges. It is a quality/composition reference, not a mandate to transplant that settlement into Genesis unchanged.

## Queued visibility policy change

Peter subsequently requested the [terrain-preserving Eden visibility redesign](Eden_Visibility_Redesign.md) **for later**. When implemented, landscape and wildlife remain visible everywhere, while exploration markers and encounters use separate policies. The older full-discovery wildlife requirement describes current behavior only; do not carry it forward into the new visibility phase.

23 December post-release-79 priority update: Peter promoted the terrain-preserving visibility prototype to the next development item. All campaign maps must then reach Eden's standard before broad class-growth work. See [current priorities](Delivery_Priorities_2026-12-23.md) and [Sinai pursuit recommendations](Sinai_Map_Update_Recommendations.md). Existing implementation is unchanged until that work lands.

## Landing-zone readability

Peter explicitly required that trees and other scenery never hide landing zones. Protect arrival/stop markers and the arriving hero from trunks, canopies, buildings, smoke, lightning and decorative effects at every supported zoom. Validate projected visual overlap as well as ground footprints; ordinary depth occlusion must not make an actionable landing space unreadable. Apply this to Eden and every migration, including top-down Sinai.

## Visible walking and progressive terrain reveal

Use the Eden walking pace on every campaign board. Measure distance along the visible path, travel at 2.4 world units per second with at least 0.65 seconds per step, loop six gait poses at 10 fps and limit single-frame movement after a stall. Pausing holds position. Reduced motion retains physical travel with a still pose. Keep logical movement costs and arrival events unchanged.

Choose road shapes to suit the terrain. Straight streets, bridges, causeways and sea crossings are welcome. Bend a trail where the landscape or landing clearance calls for it. Keep the feet, preview and road surface aligned. On a continuous walk such as the Nebo ascent, intermediate waypoints guide the path without restarting the gait.

On exploration boards use fractional graph distance during travel. Blend terrain grading with walking progress and keep encounter detection independent of gameplay-node discovery. Preserve Sinai's four-space pursuit sight and synchronize runner movement with hero progress.

Run `InvisibleWars.Editor.GenesisMapPlaybackReview.RunCampaignWalking` in Unity for campaign scene checks. Inspect the walk at normal speed on the target hardware as well. Fixed-frame playback checks motion and mask uploads but cannot measure live frame pacing.

## Chapter art follow-up

The common walker can use the scene's existing anchors before a chapter receives authored scenery. Review the art separately before marking a board complete.

- Noah Valley uses a continuous painted floor, separate depth-sorted landmarks, a creek beneath the ford and grazing space east of the limestone ledge. The ruined spur ends beside the ledge. Run `InvisibleWars.Editor.GenesisMapPlaybackReview.RunNoahValley` to review the town approach, gate clearance, Ark and quarry. Check the chapter handoff and saved campaigns in playtesting.
- Abraham Wilderness uses a continuous desert floor, a restricted ridge and spring, and a grazing habitat east of camp. Keep the 51 original anchors and both misleading signposts. Run `InvisibleWars.Editor.GenesisMapPlaybackReview.RunAbrahamWilderness` to check the camp walk, spring, ravine and waystation. Check story clues and handoff in a campaign playthrough.
- Jacob and Esau retain 60 stops and 63 connections. The Jabbok follows the gap between the southern tracks. Its four timber crossings use the same road geometry as the hero. Keep the angel, ground marker and ladder under the same detection rule. Run `InvisibleWars.Editor.GenesisMapPlaybackReview.RunJacobValley` for the camp and nighttime ford replays. Test the angel encounter and chapter handoff during campaign play.
- Joseph keeps 60 stops and 63 roads across the harvested fields and dry washes. Leave the moving villagers a clear yard between the well and market. Run `InvisibleWars.Editor.GenesisMapPlaybackReview.RunJosephFields` for the market approach.
- Moses keeps 51 stops and 51 roads. Align the painted coast to the fixed shore and far bank. Keep the gameplay edges straight and hide the crossing markers and road until the spirits settle. Hide them again before the water returns.
- `ExodusSpectacle` directs the pillar, army, spirits and water cues. `RedSeaWater` samples both sides of the crossing through all six stops. Keep the sediment UVs fixed in world space. Animate the water profiles perpendicular to the route and collapse both walls inward on the story cue. Never scale the bed or reverse the opening sequence. Keep the coastal shader sampling in sync with the terrain tile seam in `EdenMap`.
- Run `InvisibleWars.Editor.GenesisMapPlaybackReview.RunExodusCoast` to capture the approach and staged Red Sea sequence. The replay holds a wide shot through six trial stops, the far bank, the successful ambush outcome and the return of the waters. Check the live camera, questions, spirit fights, rewards and waystation handoff separately in campaign play.
- Joseph and Moses use aerial wildlife. Author grazing and water boundaries before enabling ground wildlife.
- Sinai uses a top-down circuit with 40 perimeter stops, four cuts and two Nebo anchors. Keep the summit inside the restricted footprint, away from the camp and the northern cut. Frame the chase within the painted bounds and preserve the four-space detection rule. The mountain uses the Exodus pillar layers with a shorter projection and lightning above them.
- Run `InvisibleWars.Editor.GenesisMapPlaybackReview.RunSinai` to capture `Sinai-Chase.mp4`. This exercises a full lap with all four cuts, checks head-on and separate-branch contacts, then stages a completed map and rescued Moses for the climb. Check real battle interruptions, item rewards, rescue, the boss and campaign handoff separately in gameplay.
