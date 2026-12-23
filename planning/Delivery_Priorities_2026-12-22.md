# Authorized delivery order - 22 December 2026

Peter approved proceeding in the proposed order. Preserve saves, settings, unrelated local files and the single Main Campaign packaging workflow.

1. Scripture visibility and learning review - implemented; 951-card mapping and graphics checks passed.
2. Commit and package Scripture plus verified Elior corrections - delivered in 0.0.0.71 (f3cd4bb2). Version ZIP from Git count/hash.
3. Provoking Roar is included in release 72; rules and graphics/audio-asset checks passed (work/roar-rules-final.log, work/roar-visual-final.log). Live frequency and listening remain part of step 5. Two offensive turns, cost 5, cooldown 4 rounds, immunity 1 offensive turn. No elite variant initially.
4. World Idol gray tint and continuous idol music across formation and chapter battlefields are included in release 72; graphics and music-state verification passed in work/idol-atmosphere-final.log. Both fade back when the effect ends.
5. Daniel/Mari Genesis comparison using the existing Priority 1 answer profiles; verify the Grove blessed-attack restriction and inspect Grove pacing, companion hit rates, real Fear/stun frequency and gameplay audio before changing costs.
6. Night Pilferer first, following Powers_of_Darkness_Proposal.md. Deliver the original Blender creature and working demonstration for visual review before mass creature production.

The Abraham nighttime thief UI investigation is paused at Peter's request until it recurs with a screenshot. The proposal's remaining roster and bestiary follow the Night Pilferer review; do not activate Abaddon in the campaign.

Shamar follow-up: normal attack remains Shield Bash. Stave is now mounted diagonally across his back in all six AidShield and three AidOverhead frames. Existing Unity metadata and gameplay rules are preserved. Editable sources: art/blender/Cast/Shamar.blend and ShamarOverhead.blend; regenerate with art/blender/shamar_back_stave.py. Included in release 72.

Release 72 also includes the Scripture-centered review redesign and nighttime moon masks over painted suns. Remaining work is steps 5 and 6; the Abraham thief UI report stays paused pending a screenshot.

Step 5 progress: completed 5,120 current-rule Daniel/Mairi route simulations with the original profiles and 5,120 isolated blessed/unblessed Grove fights. See Genesis_Comparison_Release72.md. No combat tuning changed. The area-effect recording now has a verified audio track; human listening and actual player telemetry remain open. Natural Genesis minion Fear capacity prevents 5-Fear Provoking Roar, so select a suitable coordinated encounter before calling its availability tested. Night Pilferer remains the next implementation item.

Step 6 visual milestone: original Night Pilferer rig, 11 clips / 160 frames and graphics-enabled Unity demonstration ready for visual review. See Night_Pilferer_Visual_Review.md. Final playback and isolated theft/escape checks passed in work/night-pilferer-unity-final.log; transparent borders and Unity metadata verified for all frames. Campaign replacement and the wider roster remain gated on visual approval.

Step 6 update: Peter approved the creature visuals. Local campaign and map integration now uses zippy approach/grab/retreat and rear-facing escape. Graphics checks passed in work/pilferer-delivery.log, including pause, reduced motion, single-contact callbacks, terminal states and map chase facing. The dodge/timer/Faith/difficulty-pressure role is now implemented locally: zero soak, scaling dodge threshold, three announced Fear disruptions, one offensive turn, cleanse and full-defense/Rebuke counterplay. Theft and escape probabilities remain unchanged. Included in Main Campaign 0.0.0.74 (82995e89).


## Current follow-ups - 22 December

- [x] Shared combat dock and Archaeologist traveling combat roll implemented locally and checked in Unity 6000.3.30f1. Other approved dodge assets and combat calculations preserved. Normal/half-speed and trajectory-debug recordings are ready; see Combat_UI_Consistency.md and Archaeologist_Cinematic_Dodge.md. Included in Main Campaign 0.0.0.74 (82995e89).
- [ ] [Swinging Log overhaul](Archaeologist_Log_Overhaul.md): dedicated timber/ropes, physical pendulum sweep, crouch/hat choreography, sequential impacts, and a reusable persistent stunned pose/star effect. Keep the current two-phase setup/release mechanic; the newly proposed diminishing damage/stun values need a Construct comparison before adoption.
- [ ] [Spear of Jesus - Heaven's Judgment](Spear_of_Jesus_Overhaul.md): one-use treasure, +2 on the next hero attack, clear protection bypass, persistent charged state and epic storm/lightning/penetration presentation. Reproduce the reported temporary 10-Faith reduction against the boss. No extra trivia question; no duplicated damage or rewards.

Both overhauls now have local rules/presentation implementations and review recordings. Keep the parent todos open for the remaining polish listed in [Legendary Ability Review](Legendary_Ability_Review.md); both are included in Main Campaign 0.0.0.74 (82995e89). The wider nighttime roster remains deferred; do not lose the outstanding gameplay listening and campaign balance checks above.

Current follow-up order: full-mix clipping correction verified locally (see Spear_Audio_Verification_2026-12-22.json); authored hero summoning/release gestures verified locally for all five heroes and 28 loadouts (see Spear_Hero_Gestures.md); specialized stun/recovery verified locally (see Stun_Recovery_Review.md); next full trivia-overlay/gameplay checks and human listening, then the next approved nighttime creature. Do not treat the staged recordings as live attack-frequency measurements.


Peter confirmed the Spear trivia/Scripture overlay was already checked during gameplay and looked good. The duplicate overlay review is closed on that player report. This does not turn staged tests into live-frequency measurements. The local gesture, stun/recovery and audio-coalescing follow-ups are being prepared for the next Git-versioned Main Campaign release; the next development item is the remaining nighttime roster.


Nighttime thief UI report reopened after Peter supplied the build-75 screenshot: oversized difficulty buttons and wrong Warrior skill icons. This repair takes priority over the Unclean Spirit. Root cause and local fix are documented in Combat_UI_Consistency.md.

Night Pilferer UI fix verified locally: six chapter/darkness combinations, three capture resolutions, locked tiers and Arrange scaling passed in work/night-thief-dock-verified.log. Not yet committed or packaged.

Altar action fix verified locally: rolling and ending movement without leaving the tile preserves field-action eligibility and altar progress. Existing spent-action limits remain. Focused reproduction and full tabletop QA passed; see Altar_Siege.md and work/altar-stationary-fixed.log. Include alongside the Night Pilferer UI corrections in the next release.


Priority escalation ? Future Warrior Abraham Hard-question exhaustion reported and confirmed from current playtest telemetry. The local bank has 18 Hard multiple-choice questions; the running campaign reached history-blocked=56/56 Hard multiple-choice and 21/21 Hard verse completions in the Bible-wide fallback. This is a content-capacity shortage, not the difficulty-button sizing bug. Expand Abraham Hard and shared Hard reserves through the mandatory KJV/SQL draft-review workflow before the next nighttime creature. Preserve question IDs, equivalence groups and player history; do not recycle questions or silently relabel another tier. Evidence: work/abraham-hard-exhaustion-2026-12-22.json. No questions, saves or settings changed by this investigation.

Trivia expansion now precedes save-based balance mining: see Trivia_Demand_2026-12-22.md and Abraham_Trivia_Expansion_2026-12-22.md. Completed: 249 new cards approved via SQL and published to Unity source, for 1,200 total. Working KJV API is bible.helloao.org, translation eng_kjv. Five-book canonical ordering is implemented and visually checked. Current Jacob save has 162 fresh Hard and 174 fresh Very Hard reachable without repeats. See KJV_Expansion_2026-12-22.md. Next: include trivia, the shared UI/icon fixes and stationary altar fix in the next versioned Main Campaign package; then read-only save-based balance mining and monitor Jacob demand before the next nighttime creature. Build 75 does not contain these local changes.


23 December update: Main Campaign v0.0.0.76 (22841aa4) is built, ZIP-verified and pushed, including trivia/book order, shared combat UI/icons and stationary altar actions. Read-only save-based balance mining is complete; see Balance_Findings_2026-12-23.md and Save_Balance_2026-12-23.md. No costs or combat stats changed. Next priority is structured build/encounter/action/status telemetry, followed by current-build boss/armor comparisons and Jacob question monitoring before the next nighttime creature.


Player-directed priority: correct melee pressure so fully blocked attacks still count distinct attackers, and replace the existing Cleave animation (not a new Divine Cleave ability). See Knight_Cleave_Review.md for local implementation and verification. Review Future Knight level growth separately; do not change class defense or skill costs as part of the visual fix.


- [ ] After Future Knight/Cleave refinement: revisit map construction, starting with Genesis. First perform the architectural investigation described in the [map standard](Adventure_Map_Standard.md) and [complete supplied brief](Adventure_Map_Architecture_Brief.md), then present the assessment and phased plan for review. Preserve movement economy, exploration concealment, story mechanics, saves and Arrange UI. Proposed sandbox/editor/layered rendering remain deferred; no map implementation now.

23 December release update: Cleave and blocked-melee pressure shipped in Main Campaign **v0.0.0.77 (81b50e3c)**; commit pushed to the existing feature branch. Unity build and 237-file ZIP verification passed.

Genesis investigation completed locally after that release: [architecture assessment and phased plan](Genesis_Map_Architecture_Assessment.md). All 17 requested assessment areas are covered. Next proposed step is an isolated Adventure Map Sandbox and one complete curved-road/bridge/occlusion/concealment slice, followed by Genesis migration only after validation. No campaign map implementation has started.

Genesis implementation authorized and started after release 77: see [first implementation pass](Genesis_Map_Update.md). Shared curved roads, traversal, previews, compact markers, discovery cover and road editor handles are implemented locally. Environment-aware layout, layered scenery/occlusion and placement validation remain next; the full overhaul is not complete.
