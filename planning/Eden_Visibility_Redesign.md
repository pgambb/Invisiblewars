# Eden visibility redesign - next development priority

Peter supplied this follow-up on 23 December 2026 while the first Eden wildlife pass was being verified. Originally requested for later while the wildlife pass finished. After release 79 Peter promoted this to the next development priority, ahead of other map migrations. The Eden prototype is now implemented locally and undergoing graphics and gameplay-handoff verification. Other chapters retain their existing policy pending evaluation.

This supersedes the earlier design requirement to hide all terrain and wildlife beneath opaque exploration clouds when this phase is implemented. Preserve combat, movement costs, encounter generation, saves and progression.

## Three independent systems

1. **Terrain presentation:** the entire landscape stays visible, including mountains, water, trees, buildings, settlements, bridges, natural road artwork, decorative wildlife and environmental animation. Remove opaque white clouds/smoke. No terrain-obscuring texture.
2. **Exploration state:** currently visible terrain uses 100% brightness/saturation; previously explored terrain approximately 90% brightness with slightly muted saturation; unexplored terrain approximately 78% brightness with moderate desaturation. Feather transitions without obvious circles, grid edges or hard boundaries. Keep gameplay node discovery and branching route permissions/previews separate from the visible landscape and natural trails.
3. **Encounter detection:** initial configurable range is three movement-graph edges, not screen pixels. Concealed enemies continue simulation. Gate their complete presentation and interactions independently of terrain.

## Encounter rules

Outside detection range hide enemy models, nameplates, health bars, indicators, shadows, particles and effects. Hide undiscovered treasure, traps, merchants, special/spiritual encounters and bosses. Inside range show eligible encounters; traps still require their detection rules. Enemies fade in/out over approximately 0.3 seconds when crossing the detection boundary.

Discovered treasure chests can remain marked until collected; make that persistence configurable. Keep enemy current detection distinct from remembered treasure and explored terrain. Do not allow terrain visibility to implicitly reveal a merchant or story encounter just because its building is visible.

## Information-leak checks

Concealed encounters must not appear through hover hit tests, tooltips, route highlights, movement previews, target selection, shadows, effects, directional audio, zoom, camera movement or any future minimap. Fade-out must revoke interaction immediately. Hidden encounter state must not stop underlying turn-based simulation or change generated encounters.

Wildlife remains visible in unexplored terrain under the new policy, but its paths, behavior, audio and placement must never indicate hidden enemy/treasure positions. Decouple ambient camera activation from encounter detection and the current full-discovery test. Keep independent habitat movement, render depth, timers and RNG.

## Extensibility without adding abilities now

Use centralized detection configuration with extension points for class, passives, equipment, treasure, day/night and status modifiers. Do not implement new class abilities or other balance changes in this phase.

Deferred concepts: Archaeologist Treasure Sense (+2 spaces for treasure); Scholar Discernment (extended demonic detection); Knight Battlefield Awareness (+1 hostile group detection); Minister Spiritual Awareness (hidden spiritual encounters); Prodigal Son Angelic Watch (occasional companion warnings). Nighttime detection reduction is a later tuning option, not automatically enabled with this record.

## Implementation and acceptance notes

Audit `EdenRoadFog`, `AdventureEnvironment.CanActivate`, `AdventureScenery`, `BoardActors`, chest/merchant/story markers, input hit tests and route preview code before implementation. Keep separate explored/current-detection sets and do not overload a single visibility flag. Preserve saved exploration and chest-collection data with backward-compatible loading.

Compare discovered/remembered/unexplored terrain in day/night and at every zoom. Verify graph-distance boundaries, moving enemies entering/leaving range, remembered chests, hidden bosses, all interaction leaks, paused/menu behavior and save round trips. Wildlife must no longer disappear solely because terrain is unexplored. Review the Eden prototype before extending it across the campaign.

## Local prototype, 23 December 2026

Eden now grades the visible landscape instead of drawing opaque clouds. A separate terrain-history set remembers areas previously in detection range without discovering gameplay nodes. Existing node/route permissions remain unchanged. Encounter detection uses three graph edges; hidden encounter presentation and Sling/Scout target eligibility use the same gate. Enemy presentation fades over 0.3 seconds. Chests are remembered within the current board run until collected, with a centralized configuration switch. Campaign checkpoint format and restart semantics are unchanged; this does not add mid-board exploration persistence.

Ambient wildlife can activate on camera in unexplored terrain, independently of encounter detection. Map hiding still disables wildlife and the terrain grade during combat. Three tree canopies were repositioned; all 36 landing zones passed projected clearance checks. Generation and validation now reject scenery that obscures a landing marker or standing character.

This remains an Eden-only evaluation. No class detection bonuses, nighttime range reduction, other-board migration, cleanup or release packaging is included.

### Verification evidence

Unity 6000.3.30f1 with graphics passed `work/eden-visibility-final.log`: 76 directed road traversals and existing movement/discovery invariants; habitat and landing clearance; GPU brightness at 78/90/100 percent; graph detection, independent terrain memory, chest-memory switch, hidden target eligibility and fade timing; nine wildlife actors with 240 habitat/road checks; pause, reduced motion, camera culling and battle hiding; day/night scenery and render depth. The staged Grove completion verified the final boss handoff; it did not simulate a combat victory or measure balance.

Preview artifacts are under `work/balance-v2/visual-review/EdenVisibility-*.png`. The changes are local, not yet included in a packaged release. Player saves/settings and unrelated artifacts are preserved.

The final run also covered all four supported zoom settings and on-camera ambient activation in unexplored terrain. Visual comparison exposed shared-material scenery texture substitution; explicit per-renderer texture bindings now preserve trees, shelters and thickets across zooms and lighting. Final day/overview captures were visually reviewed after this fix.
