# Genesis map update — first implementation pass

23 December 2026. Authorized after release 77 was checked in as a recovery point. Local development changes; no new player package or commit yet.

## Implemented

- Genesis presentation now loads `Assets/Resources/GenesisAdventureMap.asset`: 38 physical roads (76 travel directions), preserving all 36 existing spaces and their gameplay connections.
- `AdventureRoads` caches cubic curves and arc-length samples. Road surfaces, planned-route highlights, hero movement, patrol movement and exploration clearing use this shared geometry. Reverse traversal follows the same road.
- Genesis has smaller elliptical ground markers and soft-edged earth-colored roads. Other chapters retain their previous presentation.
- Undiscovered Genesis terrain uses opaque cloud cover. The day/night graph-distance discovery rules, remembered locations, dice economy and arrival effects remain unchanged.
- `AdventureMapEditor` supplies an editable ScriptableObject and selected-road scene handles with Unity Undo/Redo. Gameplay connections remain owned by BoardRun. Runtime validation rejects missing, duplicate, illegal or invalid geometry.
- The supplied brief and standing guidance now record the user's implementation authorization.

## Validation

Unity 6000.3.30f1, D3D11 graphics. `GenesisMapQA.Run` checks every travel direction, exact endpoints, reverse symmetry, steady sampled speed, visual RNG independence, initial discovery including the orchard spur, opaque undiscovered terrain, and one movement point per edge. `GenesisMapPlaybackReview` exercises actual campaign initialization and existing hero walking, pause, return, endpoint placement and board renderer hide/restore. Review fixtures redirect campaign telemetry/save paths; they do not write player saves.

Final combined entry point: `InvisibleWars.Editor.GenesisMapPlaybackReview.RunAll`.

Evidence is in `work/genesis-map-final.log` and `work/balance-v2/visual-review/GenesisCurvedRoads-*.png` / `GenesisRoads-*.png`. The isolated geometry overview omits the normal campaign UI; campaign playback captures use the real initialized presentation.

## Next implementation work

The first road-only pass retained the old painting. The subsequent scenery pass replaced it at runtime with separate ground and checked scenery footprints; the source painting remains preserved. Road curves and environmental composition remain editable.

Remaining: richer entrances and gate geometry where needed, the broader sandbox/editor features from the assessment, multiple-seed story/patrol coverage, and final artistic refinement before packaging. Do not replace unrelated chapters or alter gameplay connections while extending authoring tools.

Do not call the overall Genesis overhaul complete based on the curve tests. No new character art, new gameplay mechanics, changed save schema, trivia content or other-chapter redesign is included in this pass.

Final result: `work/genesis-map-final.log` contains both `GenesisMapQA PASS` (76 directed traversals) and `GenesisMapPlayback PASS`. The final campaign screenshot was visually inspected with discovery cover active. Road meshes now use the dedicated `Resources/AdventureRoad.shader`; the initial sprite-material road pass disappeared during discovery refresh and was corrected before delivery. All new scripts, the shader and the road definition have Unity metadata.

## Second local pass: scenery and habitat foundations

The new ground painting and 38 independently placed trees, shelters and thickets now replace the baked scenery at runtime. The original source image remains intact. Placement checks pass for road clearance, stream crossing, overlap and map bounds. Scenery receives ground-depth sorting, exploration visibility and the terrain's tint/material.

The wildlife addendum is recorded in [Eden Wildlife Architecture](Eden_Wildlife_Architecture.md), which is linked by the standing map standard. Terrain classifications, habitat polygons, perches, grazing/water anchors, independent cubic flight curves and camera/concealment queries are present. No autonomous wildlife behavior has been added.

Unity 6000.3.30f1: work/genesis-habitat-qa.log records GenesisMapQA PASS (76 directed traversals) and GenesisHabitatQA PASS. The latter covers placement, habitat boundaries, obstacle exclusion, anchor references, isolated ambient randomness, render depth and fail-closed activation. The broader visual composition and editor tooling remain work in progress; this is not a release package.

Campaign playback also passes in work/genesis-scenery-playback-fixed.log. It caught and corrected Unity fake-null handling when attaching SortingGroup components; playback now explicitly verifies the groups. The start-area capture was inspected with scenery and exploration cover active.

## Full-map review and authoring tools

The subsequent [multi-seed route review](Genesis_Map_Route_Review.md) covers 256 seeds, day/night patrol routes, structural reachability and seeded-rule isolation. It also closes the validation gap for roads intersecting restricted/building terrain polygons.

The review now captures the discovered road network by day and night, the stream crossing at close range, and the initial exploration state at overview zoom. The ford aligns with both approaches. Review exposed roads and markers retaining daytime brightness; they now inherit the terrain tint alongside scenery. Exploration cover is retained in these captures, including areas outside discovered road corridors.

Select `Assets/Resources/GenesisAdventureMap.asset` with the Genesis scene open. The Inspector offers a road index, scenery index, habitat index and terrain-region index. Selected scenery displays its physical footprint and required clearance. Position handles edit scenery or polygon vertices with Undo/Redo. The ambient overlay displays perch/grazing/water anchors and independent flight curves. Use **Validate current map placement** after editing, then **Save map asset**. These diagnostics are editor-only and do not change gameplay links. Invalid configurations are reported, not silently rearranged.

Art sources and prompts: [Genesis scenery provenance](Genesis_Scenery_Art.md). Wildlife requirements: [Eden wildlife foundations](Eden_Wildlife_Architecture.md).

## Visibility, depth and road surface review

The campaign fixture now distinguishes remembered terrain from current enemy sight. It verifies every enemy renderer, including child labels/markers, stays hidden when current sight is empty and becomes visible only for the revealed location. It restores the original sight afterward. `work/genesis-visibility-depth-review.log` records the passing checks.

Two isolated depth captures place the existing hero behind and in front of a tree and verify SortingGroup order. `GenesisDepth-behind-tree.png` and `GenesisDepth-front-tree.png` are diagnostic images: fog is temporarily suppressed only for those captures, without changing exploration data. Normal day/night and concealed captures retain fog.

Genesis roads now use a periodic, world-tiled procedural surface with finer grain and softer irregular edges instead of stretching one texture over the whole connection. Curve geometry, marker locations, movement costs and other chapters retain their behavior. The texture is generated in the existing renderer; no additional image asset or downloaded art is required.

The subsequent [campaign compatibility checks](Genesis_Map_Campaign_Compatibility.md) cover existing save copies, legacy-format fixtures, actual scene resume, isolated altar/chest/idol/inn/final-site scenarios, and the actual Grove summon/return coroutines with a forced final-boss handoff. Played combat victories and uninterrupted story playthroughs remain unverified. Final scenery composition, performance measurements and release packaging also remain pending.

Validation: `work/genesis-map-authoring-final.log` contains GenesisMapQA, GenesisHabitatQA, GenesisSceneryReview and GenesisMapPlayback PASS. Day/night overview and ford captures were inspected; nighttime road tint now matches the terrain. Linked perch positions move with scenery in the editor, within the same Undo operation. Diagnostics compile in the editor; interactive handle usability still merits hands-on review. Changes remain local and unbuilt.

Road surface result: `work/genesis-road-surface-final.log` records GenesisVisibilityDepth, GenesisSceneryReview and GenesisMapPlayback PASS. The revised ford and starting-area images were visually inspected. The initial compile caught a duplicate local variable name; it was corrected before this successful run. No player build, commit or push was performed.

## Startup feedback and editor performance pass

Fresh Genesis/title startup now displays the existing Threshold artwork, the game title and real initialization-stage text before handing off to New Game/Load Game. There are no fabricated percentages or minimum display delays. The title art loads asynchronously; existing content initialization remains synchronous, so the animated dots can pause during that stage. Chapter transitions and save resume skip this startup overlay. LateUpdate waits for initialization to finish.

Unity 6000.3.30f1 verification: `work/genesis-loading-final.log` records GenesisStartupLoading, GenesisVisibilityDepth, GenesisSceneryReview and GenesisMapPlayback PASS. The loading screen, menu handoff and map controls at close zoom were visually inspected. Review captures convert overlay canvases to camera canvases temporarily with explicit sorting above fog; production canvases remain overlays.

The content initialization stage measured 11.29 seconds in this editor run (earlier runs 11.15–14.23 seconds). This is not a packaged cold-start measurement or Unity splash duration. The screen provides feedback; it does not remove the blocking content load.

`work/genesis-editor-performance.tsv` records 90 explicit 1600x900 camera renders per zoom with the normal controller enabled. Median CPU submission times were 0.66–1.08 ms, with p95 0.90–1.94 ms and 18–19 reported draw calls. These camera-only editor measurements exclude overlay UI and do not establish GPU frame time or player FPS. Total engine allocations include the entire editor, not just the map. The four scenery textures report 41,362,576 bytes (39.45 MiB) through the editor runtime-memory API; this is not a package-size measurement.

Remaining release checks: packaged cold startup, actual rendered frame performance including UI, final hands-on map composition/editor usability review, and the existing versioned single-build packaging workflow. Changes remain local and unbuilt.
`work/genesis-loading-resume.log` also records GenesisLegacyResume PASS after staged startup: version 9 checkpoint hero, HP, Faith, encounter seed, board start and scenery were preserved, followed by passing visibility and playback checks. No player save writes.

## Release preparation

Peter authorized commit, push and the Main Campaign build. Release 0.0.0.78 includes the Genesis migration and startup feedback described above. Build and ZIP verification will be recorded in the release handoff; the editor measurements above remain distinct from packaged performance.
