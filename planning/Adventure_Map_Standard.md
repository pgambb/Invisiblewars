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

Peter reported release 80 traversal looked like teleporting. The fixed 0.32-second duration was too short for long rebuilt roads. Eden walking now uses sampled road distance at 2.4 world units per second, loops six gait poses at 10 fps, and limits single-frame movement after a stall. Pausing holds position; reduced motion retains physical travel with a still pose. Logical movement costs and arrival events remain unchanged.

Detection uses fractional graph distance from the physical edge position while walking, rather than prematurely using the destination committed by TryStep. Terrain grading blends along travel progress; encounter detection and gameplay-node discovery remain independent. Other maps retain their existing traversal timing pending their individual migration.
