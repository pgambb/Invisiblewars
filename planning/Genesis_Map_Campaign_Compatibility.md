# Genesis campaign and checkpoint compatibility

23 December 2026. Local map rebuild acceptance checks using Unity 6000.3.30f1.

## Checkpoints

`GenesisCampaignCompatibilityQA.Run` copied five existing campaign JSON files from the production save directory into a unique directory under `work/genesis-save-compatibility`. All five copies passed the current checkpoint reader and conversion into campaign entry data. Original files were read only and verified byte-for-byte unchanged afterward. No original save was migrated, rewritten or deleted.

Fifty additional fixtures cover checkpoint versions 1 through 10 for every hero. They pass validation, filesystem round-trip, and entry conversion while preserving health, Faith, score, hero and encounter seed. These fixtures use empty question history; the test does not review or alter trivia content.

`GenesisMapPlaybackReview.RunLegacyResume` additionally prepares a version 9 Future Warrior checkpoint in the workspace and resumes it through the campaign's actual entry path. It asserts restored hero, HP, Faith, encounter seed, Genesis starting position and all 38 scenery objects, then runs the normal visual/playback checks. This exercises scene restoration rather than only JSON deserialization.

## Board scenarios

Across 32 Genesis seeds, the fixture performs 696 legal movement steps, opens 32 chests exactly once, reaches the inn and final encounter site, and follows 768 traveling-idol road steps before shattering each idol. The existing stationary altar regression also passes for Genesis, Noah and Abraham: rolling without moving preserves the fourth-stone action, actual departure clears incomplete construction, and ending movement cannot refill spent actions.

These movement scenarios suppress normal encounters to isolate map actions. They do not claim combat victories, a completed story playthrough, or campaign balance coverage. The separate route suite exercises live patrol rules across 256 seeds.

## Grove handoff

The graphical fixture stages an active idol, runs the actual Grove summoning coroutine, starts the Grove battle, and verifies map scenery is hidden. It then deliberately invokes the Grove completion handler. The handler clears Grove/idol state, runs the return coroutine and starts the final boss. Assertions verify the boss state and visible battle background. This is a forced handoff regression, not a simulated player victory. The review capture includes the battle UI by temporarily rendering overlay canvases through the camera, then restoring their render settings.

## Evidence

- `work/genesis-campaign-compatibility.log`: copied saves, synthetic versions, altar and board scenarios.
- `work/genesis-save-compatibility/`: isolated copies, fixtures and timestamped result summaries.
- `work/genesis-legacy-resume-playback.log`: rendered legacy-checkpoint resume and campaign playback.
- `work/genesis-grove-transition-verified.log`: Grove summon, forced completion, final-boss handoff and active layered battlefield. The earlier assertion checked the deliberately disabled legacy backdrop; it was corrected to check the four active field layers.
- `work/balance-v2/visual-review/GenesisGrove-boss-handoff.png`: final-boss review capture.

The player checkpoint schema remains version 10. No new build, commit or push is implied by these checks.

Final results: checkpoint/scenario, legacy resume, and corrected Grove handoff runs all passed. The final-boss capture was inspected and shows the battlefield and actors without map scenery. It is a transition diagnostic with the controller's normal Update loop suspended; it does not certify the player-facing command UI layout or tabletop-mode settings.
