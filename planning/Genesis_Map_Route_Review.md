# Genesis route and placement review

23 December 2026. Local Eden rebuild, following release 77. No gameplay rules, player saves or encounter generation were changed for this review.

## Coverage

`InvisibleWars.GenesisRoutePlacementQA.Run` uses the actual Genesis scene, its presentation curves and the existing encounter generator. It checks all 36 locations for reachability and scenery clearance, then exercises 256 seeds for 64 patrol phases each. Hero positions follow legal graph edges. Fixtures alternate day/night activation and interception permission and supply an altar target to exercise altar-seeking patrols.

The first run passed 16,384 patrol phases, 51,326 patrol route segments and 14,778 night-enemy movements. Patrols exercised 74 directed roads. The separate geometry suite checks all 76 travel directions, including endpoints, reversal and movement cost. Every sampled patrol position clears authored scenery footprints. No scenery relocation was needed for these routes.

All 36 locations are structurally reachable from Start. The boss's shortest graph route is 14 movement points; this is not a playthrough duration estimate. Rest, treasure and story locations retain their existing graph connections and movement costs.

Each seed also runs a control encounter generator without map queries or ambient random draws. Encounter positions, patrol state, defeated state and traps match after every phase. This establishes that these presentation calls do not perturb the current seeded rule sequence; it is not a comparison against a separate historical executable.

## Validation improvement

Road validation now checks full-width corridors plus character clearance against authored Buildings and Restricted terrain polygons. Segment intersection catches even thin forbidden areas between curve samples. Regression cases cover a thin wall, a near miss that is inside the road's width, and a genuinely clear path. Malformed terrain vertices and non-finite scenery footprints/pivots are rejected.

## Evidence and limits

- Initial log: `work/genesis-route-placement-qa.log`.
- Final validation log: `work/genesis-route-placement-final.log`.
- Per-seed counts: `work/genesis-route-placement-seeds.tsv`.
- Shortest location distances: `work/genesis-route-distances.tsv`.

This is a structural route and deterministic-generation check, not a full combat/story-completion simulation. It does not certify encounter difficulty, event reward balance, every camera transition or manual editor usability. Earlier campaign playback covers actual walking, pause, endpoint placement, board hiding/restoring, scenery discovery and day/night appearance. Full scenario playthrough review and final artistic polish remain separate tasks.
