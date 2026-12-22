# Enemy Fear skills - implementation checklist

Source: [Enemy_Fear_Skills.md](../Enemy_Fear_Skills.md). Inspected December 19, 2026 on `feature/tabletop-strike-parry-dodge`, HEAD `da4dc15`, with existing uncommitted changes preserved.

This is a source-code review and change checklist, not a completed gameplay/visual playtest. The annotated source remains unchanged. Check an implementation item only after its behavior and presentation work in the shipped campaign, not merely in a legacy Construct mode.

## Ordinary tabletop minions, December 19

The [minion progression and Fear replay](../Minion_Fear_and_Progression.md) supersedes the earlier ordinary enemy level and direct World Fear spending notes for tabletop combat.

## Review completed

- [x] Read the annotated designs and final approval sections.
- [x] Trace current campaign activation, question presentation, resolution, skill costs, and reusable visual/audio hooks.
- [x] Extract differences and identify unresolved design decisions.
- [x] Record the December 19 answers below; separate confirmed changes from the provisional parry/balance design.

## Decisions requested

| ID | Decision | Current evidence / proposed interpretation | Status |
|---|---|---|---|
| Q1 | Final authored costs; no automatic enemy-level surcharge. | Apply to the revised Fear-cost policy; distinguish unrelated explicitly authored cost modifiers from the removed level surcharge. Dirty Tricks III remains 6. | Confirmed |
| Q2 | Ranging Shot II/III occurs on the hero's defense phase. | Block is required unless choosing the existing committed counterattack. Ranged attacks cannot be dodged or melee-parried. Hard/Extra Hard threshold and III's 2 residual damage before defenses remain. Every class gets a viable Block; a staff absorbs less than a shield. Develop skills for weaker blockers. Monitor armor need using Peter's measured baseline before adding armor boons. | Confirmed; class skills/capacities to prototype |
| Q3 | Bleeding ticks bypass armor and shields. Any self-healing skill or item removes Bleeding; animate every damaging tick. | Retain three subsequent resolved-question ticks, no stacking, cleanse removal and combat-only duration from the accepted proposal. Temporary HP absorption remains the proposed default. Heal/clear must precede the next eligible tick; decide zero-HP-restored healing explicitly during implementation. | Confirmed; tick ordering to specify |
| Q4 | Veil of Doubt keeps its -1 Faith reward penalty. | Smoke/shuffle at 25% elapsed remains part of the change. | Confirmed |
| Q5 | Keep strike/parry/dodge and adapt Fear skills into it. | User proposes an opposed-d4 melee-parry riposte after question resolution. This is a rough design to evaluate, not an approved final algorithm. See the linked design brief below. | Integration confirmed; parry provisional |
| Q6 | Balance for meaningful attack/parry/dodge/block choices and readable enemy behavior. | User delegates a recommendation on damage totals versus additive bonuses; no numeric policy finalized. Replace prescriptive safe-question button hints with learnable stance/aura cues without concealing basic rules. | Recommendation and baseline experiments required |

Already explicit in the approval sections: Words of Doubt moves lettering, not clickable buttons; Cheap Shot uses a fresh same-tier multiple-choice card and a full adjusted replacement timer; Shaken's formula is a total over four questions, larger ticks last; Ranging Shot III's residual damage is before defenses. Do not reopen those decisions unless the user changes them.

## Priority 0 - current combat compatibility

- [ ] **F01: Route approved Fear effects through current combat.** All ordinary campaign battles call `StartTabletop`. Its enemy action selector accepts strike-valued skills and Venom Arrow (with a separate Veil of Confusion exception); it explicitly excludes Dread Blade and Counter Strike. `ChooseAttackDifficulty` returns through the tabletop branch before `PrepareEnemySpecial`; the normal turn UI also excludes tabletop from that activation call. Thus Cheap Shot, Shaken, tier locks, timer penalties, reward penalties, guards and other non-weapon effects existing in old code are not proof of live campaign functionality. Map each documented move to eligibility, warning, payment, interruption, application, expiry, and repeat/cooldown. Current tabletop integration is approved.
- [ ] **F02: Resolve damage and interruption semantics.** Implement Q2/Q6 consistently in forecasts, damage, parry/dodge, temporary HP, armor, counterattack, immunity and defeat resolution. Current tabletop defense uses strike-versus-defense comparison, not just the document's Medium/Hard/Extra Hard interruption rule. Do not accidentally apply both old and new damage paths.
- [ ] **F03: Resolve historical rule conflicts before changing balance.** The document says local Fear is spent first, activation caps at 85%, and ordinary assigned skills are generally spent once. Current payment reserves a World Fear contribution; legacy chance cap can reach 95% plus retry pressure; tabletop chooses an affordable weapon effect without that activation roll. Assigned loadouts can reschedule moves. Fields/walls also have interruption exclusions or immediate activation that conflict with blanket interrupt-before-effect wording. Document the chosen current policy rather than silently reverting these rules. Non-boss stun base price is currently 3, not the table's 8. Keep these as reconciliation decisions within F01, not automatic balance changes.

## Mechanics changes

| Done | ID | Deviation and required work | Dependency |
|---|---|---|---|
| [ ] | F04 | Add Dirty Tricks II (lock Easy/Medium) and III (lock Easy/Medium/Hard). Only activate if a legal unseen card remains after all other restrictions. The current enum and lock switch have only base Dirty Tricks. Use final authored costs: II 4, III 6; remove automatic level surcharge. | Q1, F01 |
| [ ] | F05 | Add Ranging Shot II/III: authored 4/6 damage, costs 2/4 subject to Q1, Hard threshold exception, and III's 2 residual damage before defenses. Base Ranging Shot exists; enemy-level rank currently changes cost/interrupt difficulty, not this damage progression. | Q1, Q2, Q6 |
| [ ] | F06 | Add Pinning Shot II (-4 seconds) and Intimidation II (-5 seconds), each at a final 3 Fear. Base versions both remove 2 seconds. Show the clock reduction before the affected timer starts. | Q1, F01 |
| [ ] | F07 | Add Rapid Fire Shot and hero Bleeding. It is not the existing Raining Arrows move and enemy sword-bleed support is not hero Bleeding. Reuse the arrow-shower presentation where possible; implement opening hit, tick count, cleanup, ward/cleanse rules and visible remaining duration. Clear on self-healing skills/items as well as general cleanse; bypass armor/shields and show each damaging tick. | Q3, F01/F02 |
| [ ] | F08 | Activate Fallen Blade for appropriate blade users and selected bosses: +2 ordinary / +4 boss, listed Fear cost 2/3 subject to rank policy. It currently has zero strike strength, an empty legacy resolution branch, and no authored pool assignment. Add a separate reaper-blade cue. | Q1, Q5/Q6 |
| [ ] | F09 | Assign Veil of Doubt to appropriate prophet/teacher-type enemies. Change its shuffle from current 50% elapsed to 25%, concealed by an answer-grid cloud. Retain the confirmed -1 Faith reward penalty. Keep distinct from current tabletop **Veil of Confusion**, which changes defensive question selection. | Q4, F01 |
| [ ] | F10 | Conceal False Counsel/Confusion shuffles at 50% elapsed with smoke. Current code visibly rotates choices once at halfway. Pause question clock and choice input only while concealed; preserve correct-answer identity, removed choices, focus and hotkeys. | F01 |
| [ ] | F11 | Integrate Cheap Shot into current campaign timing. The two-second swap, input-release protection, smoky procedural face and synthesized laugh already exist. Old 'pilot only' wording is stale, but normal tabletop activation still needs integration. Retain both questions in per-save history, preserve purchased time, and define no-replacement payment timing consistently with the approved no-charge fallback. | F01 |
| [ ] | F12 | Integrate/verify Shaken, Words of Doubt and False Truce in current combat. Reuse existing scaled drain, recoil, retaliation and flag code. Do not mark complete based solely on legacy branches. Verify drain-after-reward, actual transfer only, death/cleanse cleanup, stable hitboxes, and flag-before-retaliation. | F01 |

Append new enum values; do not renumber existing serialized Fear moves. Preserve existing save data and the question-history fixes. For random assignments, retain encounter-seed reproducibility and local Fear-capacity checks.

## Animation and sound work

| Done | ID | Existing reuse | Missing adaptation / creation |
|---|---|---|---|
| [ ] | V01 | Existing smoke particles and Cheap Shot cover/face. | Dirty Tricks throw + cloud at hero face through resolution; separate full choice-grid concealment for shuffles. Keep the question and Continue readable. Add a short smoke-pop/hiss if existing clips do not fit. |
| [ ] | V02 | `RenderArcherShot` already provides Ranging reticle/tracer and Critical Shot yellow impact; bow-shot / arrow-rush audio exists. `ShowPinningWeb` exists and has a legacy resolution call. | Verify these in tabletop; add an arrow traveling to the foot before the web, wire new ranks, and ensure timer loss and visual impact agree. No need to regenerate working bow animations. |
| [ ] | V03 | Raining Arrows has upward bow/volley assets and arrow-shower rendering. Purple poison-drop effect already exists and is called on actual poison damage. | Adapt volley for Rapid Fire; parameterize drop color for red hero Bleeding. Trigger only on actual loss, not blocked ticks. Reuse bow/arrow sounds; assess a restrained tick sound. |
| [ ] | V04 | Shaken's blue-to-purple transfer animation exists. | Counterfeit Reward needs an incoming blue reward that splits; its lost purple fragment should dissipate, not falsely indicate enemy Fear gain. Shakedown likewise must not imply a Fear credit. Add/reuse a short transfer tone. |
| [ ] | V05 | Existing enemy strikes, clock UI, generic Fear-charge audio. | Add/reuse a recognizable taunt + hero reaction for Intimidation and its new variant; share clock cues with Dread Cry, Urgency, Choking Smoke and Cut the Seconds. No voiced dialogue required by the notes. |
| [ ] | V06 | Shield Pin, False Truce white flag, guard effects and paired-captor animations exist. | Verify cue timing in current combat; preserve existing art. Add the translucent reaper-blade arc and a suitable blade whoosh for Fallen Blade. |
| [ ] | V07 | Cheap Shot already generates a face and 0.6-second synthetic chuckle. | Visually/listening-test whether this satisfies the requested smoky, smiling/laughing clownlike face; replace only if inadequate. Do not assume it needs new audio solely because the document says to create a laugh. |
| [ ] | V08 | Existing reduced-motion options, status labels, padlocks and World Fear counter. | Make each new cue support paused gameplay, stationary reduced-motion feedback and signed actual amounts. Rally Saboteurs must cue World Fear; permanent versus temporary locks must remain understandable. |

No new animations or sounds were created during this review. Asset availability and code hooks are verified by inspection only; final visual/audio quality remains a playtest item.

## Acceptance and documentation

- [ ] T01: Test each changed skill in **actual tabletop campaign mode** and the matching Construct mode: eligible, armed, interrupted, applied, ticked, cleansed, expired and defeated as applicable.
- [ ] T02: Cover correct/wrong/timeout, all difficulties, armor/shield/dodge/temporary HP, wards, all five heroes and rank boundaries. Check that forecast and final signed HP/Faith/Fear agree.
- [ ] T03: Cover empty unseen pools, locks that would remove the final legal tier, Cheap Shot replacement/no-replacement, save/load and explicit board restart. Never recycle asked questions to make a skill fire.
- [ ] T04: Review keyboard/controller/pointer behavior, pause/resume, readable choices, retained input focus, audio mix and reduced motion.
- [ ] D01: After decisions/implementation, reconcile the source document's old pilot sections, 48/61 counts (current enum has **75 named moves**, excluding None), costs, scheduling and damage descriptions. Keep the user's annotations intact until reconciled explicitly.
- [ ] T05: Run focused regressions, build/package and record evidence here. No rebuild was needed for this review-only pass.

## Code entry points

- Definitions, pools, costs: `Assets/Scripts/Rules/FearSpecial.cs`, `EnemyFearLoadout.cs`, `SpiritGifts.cs`.
- Current turn system: `Assets/Scripts/Rules/TabletopCombat.cs`; controller `StartBattle`, `ChooseAttackDifficulty`, `ShowBattleTurn` in `Assets/Scripts/Presentation/BoardPrototypeController.cs`.
- Legacy activation/status logic: `Assets/Scripts/Rules/TriviaBattle.cs`, `EnemySpecialResolution.cs`, `BattleTreasures.cs`.
- Presentation: `Assets/Scripts/Presentation/EnemySpecialControls.cs`, `EnemySpecialEffects.cs`, `BattleStage.cs`, `PrototypeAudio.cs`, and the controller's question clock/recoil routines.

All paths above are relative to the `Invisible Wars` Unity project.

## December 19 follow-up

See [Parry, threat cues and Peter baseline](Parry_Threat_And_Player_Baseline.md) for current damage rules, the proposed parry equation and exact d4 enumeration, telemetry provenance, remaining questions, and the Construct comparison plan.

- [x] F13: Remove automatic enemy-level Fear price surcharges; preserve authored prices and separately specified ability interactions. Implemented in `GiftFearCost`; Unity QA enumerates every Fear move, ordinary/boss cases and levels 1/5/6/10/11/15. Rank and interruption progression remain unchanged; explicit Twisted Words and boss Faith-gift interactions remain.
- [ ] F14: Separate Block from melee Parry in presentation/rules. Disable projectile Dodge and projectile Parry. Ensure every class retains a usable legal defensive response before enabling that restriction.
- [x] F14 implementation: distinct melee Parry and enforced projectile reaction restrictions now have deterministic rules and native-menu coverage. Release/visual acceptance remains open; see the [current parry implementation](Parry_Threat_And_Player_Baseline.md).
- [ ] F15: Prototype the agreed parry-riposte algorithm in the Construct first; no recursive ripostes. Do not replace the existing voluntary take-the-hit Counterattack silently.
- [ ] V09: Replace safe-tier guidance with consistent enemy stance, attack-path and intensity cues plus readable post-resolution explanation. Use shape/motion/sound together, not color alone.
- [ ] B01: Use all confirmed main-campaign sessions; derive tier/format answer ratios and capture missing action policies without mixing automated tests into the human baseline.
- [ ] B02: Compare current damage, authored-total Fear strikes and controlled additive strikes on paired Construct seeds; test soak changes only after measuring the need. No guessed 85% generic policy may be labeled Peter's baseline.

The original review was planning-only. Implementation has now begun after the pushed `34b076b` checkpoint: F13 is implemented and the first native battle-layout increment is validated. See [Battle UI improvements](Battle_UI_And_Asset_Improvements.md). No release package has been changed yet. The remaining rule, animation, sound and balance items are still open; removing the cost surcharge alone does not activate legacy Fear effects in tabletop combat.

- [x] B03: User confirmed roll-margin interpretation and all main-campaign sessions as answer baseline; 180/183 correct. Keep per-tier/format detail, not a universal 98.4% chance.
- [ ] F16: Prototype class-specific Block capacity and supplemental skill candidates from the companion brief. Guarantee a legal zero-Faith baseline Block, including Prodigal Son, before disabling projectile Dodge.
- [ ] V10: Audit and complete all shield-block sound cues, preserving the preferred Knight sound. Differentiate staff/cover/ward/guardian contacts, add a real staff-block cue instead of ScholarEvade, and test full/partial/volley blocks without duplicated or misleading impacts.

## Class Block foundation — December 19 implementation increment

- [x] Add a free basic Block to all five classes, including at zero Faith and against overhead attacks. A wrong/expired answer provides no basic Block protection. A correct answer catches at least one point of a damaging strike, up to the equipment capacity and the existing tier/Strike comparison. Armor and temporary HP apply afterward.
- [x] Prototype capacities: Knight **4**, Archaeologist cover **2**, Minister ward **2**, Scholar staff **1**, Prodigal braced guard **1**. These values are provisional, not a completed balance recommendation or a simulation against Peter's profile.
- [x] Separate Prodigal's **Braced Block / 0 Faith** from **Shield Bearer / 1 Faith**. The guardian is an explicit class reaction, charges once on selection, and adds its protection only on a correct answer. A failed answer retains the paid cost and reports it accurately. Existing optional failed-Dodge rescue remains separate.
- [x] Rename the current combined Block/Parry action to the appropriate class Block name; distinguish its rules from the future opposed-roll Parry. No new Parry/riposte action or ranged-Dodge restriction is enabled in this increment. F14/F15 remain open.
- [x] Track actual Block absorption for contact feedback, including partial protection. Basic Scholar/Prodigal guards reuse stationary guard art without dodge travel or an unpaid guardian. Actual guardian protection keeps its existing art and sound. Corrected basic Prodigal strike targeting so attacks do not aim at an absent ally.
- [x] Preserve the Knight clip and ward/cover/guardian cues. Add deterministic `StaffBlock.wav` and `BracedGuard.wav`, generated by `tools/generate_basic_block_cues.py`, and route basic contact to them. The staff no longer uses ScholarEvade for this Block path. Wrong answers and clean Dodges do not produce basic-Block contact cues. **Listening review and the full volley/contact audit remain open under V10.**
- [x] Unity 6000.3.30f1 validation: `BasicBlockQA` exercises 160 class/correctness/tier/armor/temporary-HP combinations plus paid guardian, miss/payment reporting, counter/Dodge isolation, shield-vs-staff capacity, and audio-resource loading. Existing tabletop combat and native UI/editor Undo suites passed in the same run. Log: `work/basic-block-foundation-qa.log`; entry point: `InvisibleWars.Editor.BattleUILayoutFixerQA.Run`.
- [ ] Run rendered campaign/Construct review and measured balance comparisons before finalizing capacities. Supplemental skills remain proposals in the companion brief. F16 stays open for this acceptance work.

These changes are in the working tree alongside the preceding native-layout work. No player saves were accessed by these fixtures; no save schema was changed. No new release build/ZIP was produced in this increment.

## Parry and passive Aid follow-up

The next increment implements the player parry-counter formula, zero partial mitigation for an unsuccessful Parry, shared melee/projectile classification, explicit disabled-action reasons, enforcement at resolution, and a separate counter playback. It retains voluntary Counterattack and all free class Blocks. Enemy parry stances and balance simulations remain open. See [parry implementation](Parry_Threat_And_Player_Baseline.md).

Call for Aid was already passive in tabletop rules but still had an unusable skill button. Its two orders still depended on the legacy manual call. The tabletop button is removed and learned/affordable Press the Attack or Hold the Line now appears in the appropriate passive prompt, preserving the additional 1-Faith cost (2 total). Base aid and declining remain available. See [Prodigal Aid rework](Prodigal_Son_Aid_Rework.md).

Combined Unity validation is recorded in `work/parry-aid-qa.log`: editor dry-run/Undo, class Blocks, tabletop regressions, parry/aid edge cases, eight-command native layout, and actual aid-prompt button behavior. No campaign saves were loaded or modified by the preview fixtures. Source changes are not a new Windows release package.
