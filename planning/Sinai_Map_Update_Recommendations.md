# Sinai pursuit map update - recommendations

Requested by Peter on 23 December 2026 after release 79. This is a design recommendation and migration checklist, not a change to chase rules. All campaign maps must reach the rebuilt Eden presentation/visibility standard before the class-growth/broad-balance pass. Implement the terrain-preserving visibility system first.

## Preserve the chapter's identity

The actual implementation is `WildernessRace`, `WildernessBoard`, `WildernessView` and `WildernessMap`. The chapter has a 40-space outer pursuit circuit, four shortcuts, opposing runner traffic, four map pieces, Moses's rescue and the later Nebo route. `ExitOpen` requires Moses and all four pieces. `WildernessBoard` interrupts movement for encounters and resumes the pending sequence; that contract must survive the map rebuild.

Keep the turn-based chase: choices at forks, contact and head-on interception, one forced encounter per board turn, existing segment bonuses, carrier slowdown, hazards, rescue and escort. Reading trivia, menus and tactical combat must never let runners advance on a real-time clock. No longer travel distances, new timers or stat tuning merely to fit prettier artwork.

## Recommended presentation

- Build a recognizable mountain circuit with four distinct landmark sectors around Sinai and a visually separate route toward Nebo. Use curved roads and layered cliffs, vegetation and structures while preserving the existing graph and one-edge movement economy.
- Keep the whole terrain visible. Use the new subtle exploration treatment; reserve storm cloud/lightning effects for the summit silhouette so they do not cover roads, actors or decisions. Preserve reduced-motion behavior.
- Frame both choices at each fork before selection. Look slightly ahead during travel and settle the camera during choices. Clear runner silhouettes, heading and map-piece symbols should convey pursuit at normal board zoom.
- Preserve the four landmark mechanics and their telegraphs: calf contact, struck-rock recovery, snake landing hazards and grapes. Distinct terrain/landmarks make the pursuit readable without relying on opaque clouds.
- Preserve a clear Moses mission indicator and rescue/escort state. The current global compass is an explicit objective exception, not permission to expose every concealed encounter. Review its presentation separately from ordinary enemy detection.

## Visibility compatibility to review

Current Sinai code shows runner models within four graph spaces; its route map also uses four. The view exposes anonymous dust at five/six spaces. The new Eden prototype proposes three-space detection and prohibits associated effects revealing concealed encounters. Centralize these policies before migrating Sinai: remove unapproved dust/minimap/tooltip leaks, and evaluate three-space detection against the current four-space chase readability. A chapter-specific configured radius is preferable to silently changing pursuit difficulty. Do not claim that this choice is already implemented or approved.

The objective compass and pre-roll hazard telegraphs need explicit, documented treatment. They are existing mission/mechanic information; preserve their functional purpose while preventing incidental revelation of hidden enemies or loot.

## Tactical battle integration

Use the shared tactical combat presentation and command UI for runner interceptions, captors and the final boss. The final Wilderness boss already uses the tactical path in release 79; ordinary race encounters still take a dedicated path because the standard formation gate excludes an active race. Audit and adapt that handoff deliberately.

One map contact must remain one encounter. Supporting combatants must not consume unrelated runner tokens. Preserve queued NPC movement, stop it during battle/questions, resolve victory/defeat once, then resume correctly. Maintain ordinary-runner replacement, one-time map-piece rewards and Moses rescue/escort flags.

The Twin Captors currently share HP and a Fear pool. Preserve that identity through a tactical adapter/presentation; do not casually split them into independent normal enemies or grant duplicate turns/rewards. No new boss/support balance changes as a side effect of the map migration.

## Suggested migration and acceptance

1. Complete the Eden visibility prototype and common terrain/encounter/input visibility policy.
2. Bring Noah, Abraham, Jacob/Esau, Joseph and the Red Sea board up to the same layered/curved-road standard, preserving their special events.
3. Prototype one Sinai fork, a curved interception and the captor carry group before rebuilding all four sectors. Review a full chase lap, rescue and Nebo handoff.
4. Verify same-edge/head-on contact, separated branches, remaining movement after battle, one encounter per turn, map-piece rewards, carrier slowdown, ordinary replacement, rescue/escort, final-boss supports and old-save continuation. Test every zoom, menus, reduced motion and visibility transitions without information leaks.

Do not begin broad class-growth tuning until every campaign board has completed its migration and campaign handoff checks. Continue defect fixes and read-only playtest collection throughout.

## Required camera/layout correction

Peter explicitly requested a top-down Sinai map, replacing the current side-facing composition. Current paths overlap the painted summit smoke/lightning, which is unacceptable. Author the route layout and terrain masks from above first; place Sinai's summit inside a protected non-traversable footprint and confine smoke/lightning there. Roads must circle or pass through valid mountain terrain without crossing the summit effect image. Preserve chase topology and rules; this is a perspective/layout migration, not permission to change pursuit pacing. Prototype a top-down fork, interception and summit-effect clearance before full art production.

Protect landing/arrival zones in the top-down layout: no tree canopy, cliff decoration, building or summit effect may hide the stop marker or arriving hero. Include projected overlap and all-zoom readability in the fork/interception prototype.
