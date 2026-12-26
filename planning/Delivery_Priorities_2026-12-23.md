# Delivery priorities - 23 December 2026

Current working order requested by Peter after the first Eden wildlife pass. This supersedes the historical queue in Delivery_Priorities_2026-12-22.md; completed releases and their detailed records remain there.

## Release checkpoint before new development

Commit and push the verified tactical boss/companion fixes, original Eden wildlife, and planning updates. Build Main Campaign once from that commit and package using the embedded Git-derived release version/hash. Preserve all player saves, settings, unrelated work and Unity metadata. Do not build a second campaign flavor or reset/clean the workspace.

Included: tactical chapter bosses with either one lieutenant plus one minion or two lieutenants, initial 80% boss HP, boss Flurry access, lethal Flurry-cover cleanup, companion Miss feedback and AOE stun-contact timing. Eden replaces fixed-path sheep/bird shadows with original habitat-aware animated sheep/doves. The visibility redesign is recorded only, not implemented in this checkpoint.

## Prioritized development

Peter revised this order after release 79: visibility first; every campaign map must reach Eden's standard before item 5. Sinai needs a chase-preserving design, and tactical battles must carry through the migrations.

1. **Eden terrain-preserving visibility prototype.** Implement Eden_Visibility_Redesign.md first: landscape/wildlife remain visible, three feathered exploration treatments, separate graph-based encounter detection, fade transitions, configurable discovered-chest persistence and input/effect leak prevention. This is promoted from the earlier deferred position. Local prototype implemented; graphics/rules/handoff checks pass, pending player evaluation and release. No new class abilities.
2. **Original Unclean Spirit and Roaring Lion.** Complete the next contained darkness-creature milestone with original anatomy, editable sources, map/combat clips and encounter integration. Follow the character standard and Powers of Darkness proposal; preserve the approved Pilferer and review new designs before wider rollout.
3. **Bring ALL campaign maps up to Eden's standard.** Migrate Noah, Abraham, Jacob/Esau, Joseph, the Red Sea and Sinai/Wilderness/Nebo, with layered terrain/scenery, curved traversal, proper depth, habitat foundations, common visibility and consistent tactical combat. Preserve each board's movement economy, generation, story, saves and special mechanics. Follow [Sinai recommendations](Sinai_Map_Update_Recommendations.md): rebuild Sinai top-down, keep roads out of summit smoke/lightning, and preserve the chase. Include chapter handoff and old-save checks. No board may remain an unreviewed legacy exception when item 5 begins.
4. **Remaining darkness roster and environmental life.** Continue Locust, Infirmity/Divination/Lying Spirit, Deceiver, Fallen Angel integration and nighttime formations in approved stages. Add appropriate perching, drinking, night behaviors and ambient audio as map art/masks support them. Original models, not reskinned placeholders. Abaddon remains an isolated concept/prototype.
5. **Class growth and broad balance follow-ups - BLOCKED on all-map readiness.** Revisit Future Knight progression and other choices only after every campaign board completes item 3 and its tactical/visibility/handoff checks. Continue read-only telemetry and defect fixes meanwhile; avoid arbitrary cost/stat changes bundled with visual migration.

6. **Workspace artifact cleanup (todo only).** Peter requested this during the release checkpoint. Inventory obsolete QA/build logs, superseded PNG/MP4 captures, duplicate review exports and temporary files; distinguish disposable output from editable sources and current evidence before removing anything. Keep all play logs, player saves, settings, original art/model/audio sources, Unity assets and metadata, and representative current verification evidence. Preserve release/version records and avoid breaking documentation links. This entry authorizes recording/planning only: do not delete files as part of this commit/build.

## Parallel playtest track - starts with this release

### Minister — Cast Out eligibility

Peter clarified that **all normal enemies are possessed**, including Egyptians. Use `Tactical.HostFor` for Cast Out eligibility and tactical spirit-release presentation. The former five-enemy purple list and older missing Egyptian liberation art are obsolete. Unclean spirits enter swine directly. Fallen angels and the angel trial are immune. The Egyptian commander is a human boss. Rebuke Darkness has separate targeting rules.

The Minister can use Cast Out for 6 Faith and one question. It checks the focused foe and one adjacent eligible slot, preferring the next slot. Each target rolls separately. Correct answers give 90/70/45/20 percent by rank, plus 0/5/10/15 by difficulty and 2 points per level difference, capped at 95%. Reaching twice Guard grants a third enemy offensive phase instead of two. Eligible bosses always return after one phase. The four-round cooldown starts on every attempt. No immediate damage. The pig shares HP and Soak with its host, loses Guard and Dodge and cannot act or receive a cleanse. Damage does not break confinement. The pig moves toward the edge but cannot escape prematurely.

Run `InvisibleWars.TriviaBattle.CastOutQA` for isolated rules checks and `InvisibleWars.Editor.CombatVisualReview.CastOutDemo` with graphics for the staged Jacob and Egypt demonstration. Art and sound sources are in `art/blender/cast_out*`. Review live four-enemy fights before further tuning. The earlier Jacob balance trials predate Cast Out.

### First solo progression check — Jacob and Esau, 25 December

Peter reported getting stuck with the Future Knight once four-enemy groups became common. Prioritize the Knight, Minister and Archaeologist. Measure consecutive fights between recovery opportunities as well as isolated wins. Compare armor wear, incoming melee pressure, remaining HP and Faith, useful area targets, and access to repair or rest. Keep combat logging opt-in.

Run `InvisibleWars.TriviaBattle.JacobSoloQA` in the Unity editor to compare basic attacks with Cleave, Rebuke Darkness or Trap against the recorded group. See [Jacob solo trials](Jacob_Solo_Trials.md) for limitations. Check a real route with logging enabled before tuning. Compare class-specific crowd control with temporary allies if the current tools fall short. Preserve the distinct class signatures in [the character standard](Character_Model_Standard.md).

Test the new Eden boss formation with Prodigal Son and Future Knight: boss-first vs support-first tactics, companion misses/stun timing, Flurry cleanup, and successful chapter transition with surviving supports. Compare real HP/Faith/armor attrition and actual Fear/stun frequency before tuning the provisional boss HP or support strength. Existing forced-volley and staged-low-HP tests prove rules/transitions, not live difficulty.

Continue read-only campaign telemetry and Jacob question-demand monitoring. If a real question shortage recurs, it takes priority over cosmetic work; follow the full KJV standard and SQL review workflow before any trivia changes. Player-reported regressions likewise interrupt this queue.

## Release verification evidence

- Wildlife and existing Genesis playback: work/eden-wildlife-final.log.
- Map/habitat invariants: work/eden-wildlife-map-regression.log.
- All 36 original wildlife frames, transparency and framing: work/eden-wildlife-assets.log.
- Boss/companion/support checks: planning/Tactical_Boss_Integration.md; final combined release run in work/release79-boss-verification.log.
- Release build/package verification is performed after the commit so the binary and ZIP identify that exact revision.

## Answer review UI

- [x] Fixed the answer review heading in release 89. Verified by BookOrderDemo and ScriptureDemo, including the reported Jacob card. Confirmed in the Minister's review at 76/76. The red **Incorrect** heading repeated the correct KJV book order shown below, hiding the player's submitted order.
  - Show the player's actual submission after green **Correct** or red **Incorrect**. Preserve numbered blanks and the final drag-and-drop order at submission.
  - For book ordering, keep the correct KJV positions below for comparison. For Scripture questions, keep the full KJV passage with the correct words highlighted in gold and the reference shown once.
  - Test by swapping two books, submitting, then paging away and back. The heading must retain the swap while the reference list stays in canonical order. Check correct and incorrect multi-blank answers as well.
