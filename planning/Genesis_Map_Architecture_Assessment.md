# Genesis adventure-map architecture assessment

23 December 2026. Source baseline: `81b50e3c`, Main Campaign v0.0.0.77. Investigation only; no campaign scenes, map assets, gameplay rules or player files changed. Read with [the standard](Adventure_Map_Standard.md) and [the full supplied brief](Adventure_Map_Architecture_Brief.md).

## Recommendation

Build an illustrated, layered 2.5D board around an authored road layout. Retain Genesis's logical graph, stable space identifiers, dice movement, encounter rules and discovery rules. Give each existing edge a curved visual route shared by road drawing, movement, route previews and concealment. Use a quiet terrain painting beneath reusable trees, rocks, structures and interactive objects. Validate this in an isolated sandbox before migrating Genesis.

The biggest improvement is making roads, feet and environmental geography agree. More image tiles alone will not accomplish that. The concept image is a composition and quality target; its large fortified settlement should not automatically become Genesis architecture.

## 1. Existing board generation

`Assets/Editor/BoardPrototypeGenerator.cs` builds boards from authored coordinate arrays and chapter-specific methods. `EdenLayout()` starts with existing spaces scaled by three and assigns additional Genesis spur locations. `Generate()` selects the chapter layout, draws terrain, creates space transforms and draws connections. This is deterministic authored geography, not a newly generated landscape per campaign seed.

Genesis has 36 logical spaces (`BoardRun.SpaceCount`), including named orchard, meadow, gully and lookout locations. Do not reduce the campaign to the proposed sandbox's 20–30 spaces. Do not invoke the scene generator during investigation: it writes existing project assets.

## 2. Environmental images and their pipeline

Genesis uses `Assets/Scenes/GenesisWilderness.png`: measured 1672 × 941 pixels, 4,077,048 source-file bytes. `BoardPrototypeGenerator.DrawTerrain()` fits the illustration to the board. `Presentation/EdenMap.cs:InitializeEdenMap()` cuts the same source sprite into a 3 × 3 arrangement at runtime. These are nine views of one texture, not nine independently generated Genesis paintings. The original terrain renderer is then disabled.

For other exploration chapters that method can load separate `<chapter>Regions/Region0` through `Region8` textures. Do not assume the Genesis pipeline describes every chapter. The searched Python tooling did not identify a reproducible generator for the Genesis base painting; its original image-generation provenance remains unverified. Preserve the source image and metadata.

There is a reproducible separate detail pipeline: `art/living_board_art.py` constructs an SVG scenery atlas and renders it through Inkscape to `PrototypeArt/LivingBoardDetails.png`. `LivingBoard` loads this atlas and selects chapter-specific decoration builders. Extend this separation of background and animated details.

## 3. Nodes and connections

`Rules/BoardRun.cs:BuildConnections()` authors the graph in code; `BuildRoads()` makes bidirectional road adjacency used by exploration, patrols and distance calculations. `BoardSpace` enum values are shared identifiers across chapters and systems. Presentation positions come from generator-created transforms. `BoardPathTiles.Initialize()` connects those positions with straight visual strips and stone hex markers.

Keep graph identity and visual geometry separate. Proposed board data should bind each existing space ID to a position, and each legal edge to curve controls, width, crossing metadata and clearance. Curving an edge must neither add a legal shortcut nor increase its movement cost.

## 4. Character traversal

`BoardPrototypeController.Walk()` calls `run.TryStep`, then `BoardActors.MoveHero(destination)`, then advances exploration time and processes arrival/patrol consequences. `MoveHero()` flips horizontal facing, interpolates position with `Vector3.Lerp` over `StepSeconds`, plays walking frames, then restores idle. Patrol presentation also interpolates between destinations.

Replace only the visual interpolation with an edge route evaluator, supporting both directions. Precompute an arc-length lookup so feet travel steadily through bends. Drive walking cadence from distance and blend turns; retain pause handling and logical arrival sequencing. Keep one ordinary edge equal to one move and the current exploration hour increment. Physical road length must not create extra patrol ticks. Use bounded visual travel duration to avoid making long curves tedious.

## 5. Visibility and discovery

`BoardRun.RefreshEdenSight()` uses breadth-first graph distances: two edges by day, one at night. `EdenSeen` remembers discoveries within the run; `EdenInSight` tracks current sight. `EdenMap`, `BoardPathTiles`, `BoardActors` and `PrototypeArt` use these sets for selection, paths, enemies, landmarks and treasure. Preserve the difference between remembered terrain and a currently visible moving enemy.

`EdenRoadFog` paints a 648 × 366 RGBA32 cloud texture over straight road corridors and clears areas around discovered nodes and edges. Its cloud alpha is partly transparent and its coverage is corridor-based. Consequently it is not a complete guarantee that baked geography or every future layer is concealed. This is a source-level limitation, not a newly reproduced gameplay exploit.

Use a separate authoritative discovery mask and object visibility gate. Paint concealment over all relevant terrain, roads, props and effects; gate labels, selection, previews and tooltips too. Atmospheric mist remains decorative. Derive clear corridors from the same curves used for travel. Update on discovery/layout changes, not every frame. Keep the existing graph-distance rules and remembered territory; add no visibility bonuses.

**Save boundary:** `BoardSaves.WriteBoardCheckpoint()` currently writes board-start campaign checkpoints, including encounter seed and progression. It does not serialize `EdenSeen` or a mid-board position. Preserve those existing resume semantics. Any future persistence of mid-board exploration is a separate, versioned save feature, not something to silently introduce during the visual overhaul.

## 6. Interactive objects and enemies

`BoardRun` assigns treasure from eligible spaces using a dedicated seed-derived random stream. Altar construction records its chosen space. `BoardEncounters` uses seeded rosters, camps, starting placement and patrols; `PlaceStartingEncounters()` filters candidate locations using reachability and reservations. `BoardActors` and `PrototypeArt` display this state at node positions.

Keep these rules authoritative. Visual board data supplies a ground anchor and optional entrance for an existing location, not a second independent encounter generator. Separate decorative random streams from gameplay RNG. Save/reload with the same seed must not change enemies because a tree was added.

## 7–9. Preserve, modify and replace

| Treatment | Systems | Reason |
|---|---|---|
| Preserve | BoardRun graph, dice and actions; encounter/patrol logic; story progression; checkpoint identity; inventory/combat; discovery distances; HUD/Arrange UI | They already define gameplay and compatibility. |
| Modify through adapters | Hero/patrol travel; BoardPathTiles previews and selection; EdenMap bounds/camera; visibility gates; LivingBoard decoration placement | Share authored geometry without duplicating game state. |
| Replace for the new renderer | Straight-only road geometry, prominent permanent hex visuals, corridor-only concealment, fixed object sorting where it prevents occlusion | These constrain the requested appearance. Retain legacy rendering for unmigrated chapters. |

Use subtle ground markers at legal stops and clear temporary selection/route highlights. Maintain usable hit areas even when visible markers become smaller.

## 10. Layered 2.5D feasibility

Practical: the board already combines SpriteRenderers, an orthographic view, runtime paths, a fog overlay and independent scenery animation. Suggested order is terrain; geography and water; roads/crossings; ground decoration; depth-sorted structures/interactives/characters; weather; exploration concealment; screen-space HUD.

Use each object's ground-contact anchor for depth sorting, with explicit exceptions for bridge decks, gate lintels and tree canopies. Split such objects into back/front pieces where needed. Shadows travel with the actor on the ground plane. Scale and shadows must match the illustration; a screen-up path represents ground depth, not levitation. Existing fixed sorting orders need a coherent adapter, not isolated per-object patches.

## 11. Curves and alternatives

Recommend small serialized cubic Bézier edge data plus cached samples for the first prototype. One data source can feed movement, road mesh, previews, fog and validation. Costs: implement editor handles and robust sampling/clearance tests.

Unity's [Splines package](https://docs.unity3d.com/Packages/com.unity.splines@2.8/manual/index.html) provides curve authoring and path tooling; it is not a direct dependency in this project's manifest. It is a reasonable alternative if its authoring tools materially reduce editor work, but keep gameplay graph and persistence independent of it. Verify a compatible package version in an isolated prototype before adding it.

[SpriteShape](https://docs.unity3d.com/Packages/com.unity.2d.spriteshape@13.0/manual/index.html), already installed at 13.0.0, provides spline-based 2D shape construction. Trial it for river banks or road surfaces; do not make its mesh the authoritative movement graph. Tilemaps suit repeated terrain but can weaken this hand-painted composition. NavMesh and free walking would add complexity and risk changing the dice-based game without solving the principal problem.

## 12. Environmental asset production

First export a layout guide with nodes, road corridors, rivers, bridge approaches, entrances, camera bounds and reserved story footprints. Create terrain around that guide. Keep mandatory routes fixed while varying eligible decoration and encounter content deterministically.

Use a hybrid: a cohesive terrain painting for distant ground and geography, transparent reusable assets for occluding or interactive elements, and authored curves for roads/water. Avoid baking a visible road that contradicts the playable road. Asset records should include footprint, ground pivot, visual bounds, entrance, terrain tags, intended world size, sorting split, palette/light direction and source provenance. Store editable sources and Unity metadata together. Review contact shadows and transparency edges at gameplay zoom.

For Genesis, favor family agricultural clearings, grazing areas, natural trails, streams, wooded foothills and primitive shelters. Keep the example's medieval-looking fortifications out of the default kit. Environmental animation remains independent: water motion, grass, birds, smoke and story changes can extend LivingBoard with reduced-motion support.

## 13. Migration one chapter at a time

Introduce an optional presentation definition selected by chapter. With none assigned, use the existing renderer. Migrate Genesis first, retaining all 36 IDs and the same adjacency, encounters, objectives and checkpoints. Keep the old scene available for comparison until acceptance. Validate every existing gameplay anchor against its new position.

Do not rename shared enum entries to match pretty labels. Other chapters reuse IDs whose display names differ. Noah's worksite, Jacob's crossings, Joseph's story and Moses's route exceptions need their own reviews when migrated. An architecture that works for Genesis must not automatically overwrite those scripts or assets.

## 14. Performance, memory and package size

The measured Genesis image would occupy about 6.00 MiB as RGBA32 without mipmaps; actual imported/runtime format must be measured in Unity. The nine sprite slices share that texture and do not multiply it by nine. Import metadata disables mipmaps and caps size at 2048. Source PNG bytes are not a reliable prediction of player build size.

The current fog texture is about 0.90 MiB GPU RGBA32, plus CPU pixel/mask arrays. Nine distinct 2048-square RGBA32 terrain textures would be 144 MiB before mipmaps; one 4096-square texture would be 64 MiB. These are planning bounds, not measured player allocations. Prefer a small number of terrain textures and shared atlases, load only the active chapter, avoid a separate full-size texture for every time of day, and bake static geometry.

Profile draw calls, transparent overdraw, peak memory, frame time at maximum zoom, chapter transitions and incremental ZIP size in the sandbox. Cache curve samples and update fog only when necessary. Set budgets from the current player's measured baseline before choosing final atlas sizes; no performance claim is justified by this source inspection alone.

## 15. Adventure Map Editor

Use a versioned ScriptableObject board definition with stable node/edge IDs, curve controls, object instances, entrances, footprints, crossing tags and story anchors. Scene handles edit nodes and curves; an inspector selects reusable environmental definitions. Include Unity Undo/Redo, serialized save/reload, snapping and a validation panel before elaborate procedural painting tools.

Preview graph IDs, corridor widths, obstacle footprints, seed-specific objects, current/discovered/hidden visibility, day/night, camera bounds and walking routes. Editor-only overlays must be excluded from the player. Validate generated assets before replacing a definition; report invalid roads rather than silently changing graph connectivity.

## 16. Phases and acceptance gates

1. **Baseline and layout contract:** capture the current Genesis graph, anchors, known routes and seed behavior. Measure the current player. Establish stable data bindings without altering campaign rendering.
2. **Isolated Adventure Map Sandbox:** 20–30 spaces, shepherd camp, three branches, village/merchant, winding road, river/stone bridge, mountain pass, forest, hidden chest, optional encounter, roaming enemy and destination. Separate scene and state; no campaign save writes. Use existing dice, sight and camera rules through adapters.
3. **One complete traversal slice:** curve-following hero and patrol, bridge alignment, a tree/gate occlusion, route undo/confirmation, concealed treasure and day/night. Prove rules before commissioning an entire art kit.
4. **Editor and validation:** connectivity, objective reachability, legal crossings, corridor clearance against expanded footprints, accessible spawns/entrances, no accidental shortcuts, discovery leaks and seed repeatability. Compare graph route costs exactly with baseline. Include camera-edge and zoom tests, pause and reduced motion.
5. **Genesis art and migration:** author all existing routes and locations; fit the wilderness scenery around them. Test full story progression, Grove and final encounter access, altar/treasure/idol interactions, patrol interruptions and old board-start saves on copies. Preserve HUD/Arrange and single-build packaging.
6. **Acceptance and rollout:** normal-speed walking capture at bends/crossings, discovery before/after shots, baseline performance comparison and user review. Only then migrate another chapter.

## 17. Limits and alternative scope

A tightly art-directed hybrid is the strongest initial fit. Fully procedural geography creates considerably more clearance, composition and historical-coherence work, while a single flattened painting cannot provide reliable behind-tree/gate traversal. A lower-cost fallback is a new layout-aligned terrain painting plus curved roads and a few foreground occluders; it delivers much of the benefit with fewer reusable assets.

Open items for the prototype are actual player memory/frame-time measurements, the original base-painting source pipeline, mask edge quality at all zooms, and whether Unity spline tooling beats a small custom editor for this graph. This assessment does not claim those runtime experiments have been performed. No architecture implementation or map replacement has begun.
