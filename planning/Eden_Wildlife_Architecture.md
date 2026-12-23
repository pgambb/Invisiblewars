# Eden ambient wildlife foundations

Peter's additional requirement, 23 December 2026. Establish data and integration points during the Eden rebuild; do not implement the complete wildlife system or change gameplay rules.

## Map data

Expose Grassland, Forest, Tree canopy, River, Pond, Riverbank, Rocky terrain, Flower beds, Open sky, Roads, Buildings and Restricted terrain. Classifications can overlap. Author habitat polygons, movement boundaries, perching locations, grazing areas and water access points separately from board spaces.

`AdventureMapDefinition` owns terrain regions, habitats, ambient anchors and independent cubic flight curves. `AdventureHabitatData` defines their serializable types. Genesis includes ground, bank, water and aerial habitats, tree perches, grazing and water-access anchors. These are initial authoring data, not proof that every future species fits them.

`AdventureEnvironment` supplies terrain classification, footprint-aware occupancy and segment traversal checks. Roads are classified as terrain only; wildlife must never use the player's board graph or movement lines as navigation. Species must respect buildings, trunks, cliffs, water and habitat boundaries. Body radius and flight elevation are explicit inputs/data. Future navigation must validate whole curved paths, not just destinations.

## Depth and concealment

`AdventureDepthSort` supports independent ground, water and air depth. Ground position controls depth separately from perched/flying visual elevation. Preserve internal sprite ordering and contact shadows. Animals must support passing behind trees, beneath canopies and in front of objects.

`AdventureEnvironment.CanActivate` requires full projected visual bounds to be discovered and intersect the active camera. Missing concealment fails closed. Shadows, trails, particles, audio cues and indicators must follow the same policy. Wildlife must never reveal terrain, hidden paths, encounters or landmarks. Recheck eligibility while moving and when the camera/map changes.

## Future behavior contract

Use lightweight habitat-specific autonomous behavior, independent animation timers and curved flights. Activate eligible on-camera actors, stagger updates, and stop timers when inactive or paused. Do not consume turns, alter encounters or use gameplay randomness. `CreateAmbientRandom` supplies a separate deterministic habitat generator; future agents need distinct instance seeds. No autonomous updates, new wildlife spawning or migration of existing decorative animals is included here.

Traversal currently samples at 0.1 world units with exact inflated-circle checks for scenery. This is a placement foundation, not a full navigation mesh or a guarantee for arbitrarily thin future obstacles. Species-specific navigation tests remain necessary.

## Verification

`GenesisMapQA.Run` checks scenery clearance, habitat boundaries, obstacle rejection, anchor references, ambient random isolation, depth and fail-closed activation alongside existing road, discovery and movement-cost checks. Preserve player saves, generation rules, gameplay graph and unrelated chapters.
