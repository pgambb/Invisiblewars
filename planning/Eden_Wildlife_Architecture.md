# Eden ambient wildlife foundations

Peter's initial foundation requirement, 23 December 2026. Later the same day Peter explicitly authorized removing the old sheep/birds and beginning ambient life. The initial wildlife implementation is now authorized; gameplay rules remain unchanged.

## Map data

Expose Grassland, Forest, Tree canopy, River, Pond, Riverbank, Rocky terrain, Flower beds, Open sky, Roads, Buildings and Restricted terrain. Classifications can overlap. Author habitat polygons, movement boundaries, perching locations, grazing areas and water access points separately from board spaces.

`AdventureMapDefinition` owns terrain regions, habitats, ambient anchors and independent cubic flight curves. `AdventureHabitatData` defines their serializable types. Genesis includes ground, bank, water and aerial habitats, tree perches, grazing and water-access anchors. These are initial authoring data, not proof that every future species fits them.

`AdventureEnvironment` supplies terrain classification, footprint-aware occupancy and segment traversal checks. Roads are classified as terrain only; wildlife must never use the player's board graph or movement lines as navigation. Species must respect buildings, trunks, cliffs, water and habitat boundaries. Body radius and flight elevation are explicit inputs/data. Future navigation must validate whole curved paths, not just destinations.

## Depth and concealment

`AdventureDepthSort` supports independent ground, water and air depth. Ground position controls depth separately from perched/flying visual elevation. Preserve internal sprite ordering and contact shadows. Animals must support passing behind trees, beneath canopies and in front of objects.

For the new Eden visibility prototype, `AdventureEnvironment.CanActivate` requires an active map and camera intersection, but does not require explored terrain. Legacy maps still require full projected visual bounds to be discovered. Missing map visibility fails closed. Shadows, trails, particles, audio cues and indicators must follow the same policy. Wildlife must never reveal terrain, hidden paths, encounters or landmarks. Recheck eligibility while moving and when the camera/map changes.

## Future behavior contract

Use lightweight habitat-specific autonomous behavior, independent animation timers and curved flights. Activate eligible on-camera actors, stagger updates, and stop timers when inactive or paused. Do not consume turns, alter encounters or use gameplay randomness. `CreateAmbientRandom` supplies a separate deterministic habitat generator; future agents need distinct instance seeds. The original foundation milestone excluded autonomous updates; the subsequently authorized first pass is described below.

Traversal currently samples at 0.1 world units with exact inflated-circle checks for scenery. This is a placement foundation, not a full navigation mesh or a guarantee for arbitrarily thin future obstacles. Species-specific navigation tests remain necessary.

## Verification

`GenesisMapQA.Run` checks scenery clearance, habitat boundaries, obstacle rejection, anchor references, ambient random isolation, depth and fail-closed activation alongside existing road, discovery and movement-cost checks. Preserve player saves, generation rules, gameplay graph and unrelated chapters.

## First ambient-life pass - 23 December 2026

The old `LivingBoard.BuildValley` / `ValleyWildlife` calls are retired. They used fixed horizontal paths and sorting order -2, underneath the road surface. Shared atlas art and other chapter scenery remain intact.

`EdenWildlife` replaces that Genesis pass with up to six grazing sheep and three doves (placement skips an animal if there is no safe space). Original articulated renders come from `art/blender/eden_wildlife.py` and editable `EdenWildlife.blend`. Sheep have independent walking/grazing poses; birds have articulated wings. They use habitat-local random streams, validated cubic movement, independent clocks and conservative full-body/shadow concealment bounds. Sheep stay in grazing habitat and avoid roads, water, buildings and restricted terrain, with body clearance and separation from other sheep. Riverbank drinking is deferred because the painted water edge needs a more precise placement mask. Bird shadows sort at ground depth separately from the airborne body.

Animation and travel stop during pause, off-camera inactivity and reduced motion. Battle presentation hides all wildlife. No animal changes player movement, encounters, exploration, saves or gameplay RNG. They are decorative and silent. An actor not yet introduced may find a valid spawn inside suitable on-camera habitat (including unexplored Eden terrain) and fade in. Once introduced, its identity and location persist; this never uncovers terrain.

This is an initial flock/flight pass, not the complete future ecosystem. Perching, drinking, additional species, species-specific nocturnal behavior and environmental audio remain future work. The current authored bird flight guides/perch anchors remain available; local curved flights do not follow the board graph.

Verification entry point: graphics-enabled Unity `InvisibleWars.Editor.GenesisMapPlaybackReview.RunWildlife`. Review output: `work/eden-wildlife-review/`. Do not run the graphics map checks with `-nographics`.

## Queued visibility policy change

Peter subsequently requested the [terrain-preserving Eden visibility redesign](Eden_Visibility_Redesign.md) **for later**. When implemented, landscape and wildlife remain visible everywhere, while exploration markers and encounters use separate policies. The older full-discovery wildlife requirement describes current behavior only; do not carry it forward into the new visibility phase.

## Local verification results

Unity 6000.3.30f1 graphics review passed in `work/eden-wildlife-final.log`: nine actors in the fixture; 240 movement/terrain and pair-separation checks; paused/reduced-motion positions; off-camera and missing-concealment hiding; battle hide; isolated RNG; existing map playback, scenery visibility and depth regressions. Only two actors moved in the focused camera during the recording; inactive actors correctly stayed still. This is a presentation/behavior fixture, not a campaign balance test.

All 36 256-square frames passed transparent-border checks (`work/eden-wildlife-assets.log`); matching Unity metadata is retained. Frame PNGs occupy approximately 1.82 MB on disk. Front/side/three-quarter model proofs are in `work/eden-wildlife-models/`. The silent 12-second, 1280x720 review is `work/eden-wildlife-review/EdenWildlife.mp4`; day and bird close-ups sit beside it. Local source changes are not yet packaged or committed.

23 December post-release-79 priority update: Peter promoted the terrain-preserving visibility prototype to the next development item. All campaign maps must then reach Eden's standard before broad class-growth work. See [current priorities](Delivery_Priorities_2026-12-23.md) and [Sinai pursuit recommendations](Sinai_Map_Update_Recommendations.md). Existing implementation is unchanged until that work lands.
