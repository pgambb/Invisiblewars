# Flurry of Blows presentation — 22 December 2026

Requested seven-hit overhaul for Daniel, using the existing articulated production brawler and four equipped variants. Combat rules, Faith cost, questions, armor calculations, critical checks and target damage allocations remain owned by the existing rules.

## Choreography

- Single: left jab, right cross, left body hook, right body blow, left uppercut, right knee, deliberate windup and overhand finisher; 3.20 seconds of authored motion plus local contact pauses.
- Split: jab/cross/uppercut against A (with a head turn before the uppercut), transition, backfist/body hook/knee/finisher against B; 3.50 seconds of authored motion plus local contact pauses. Keep each target's original resolved damage.
- Miss/timeout: abbreviated approach, evade, overextension and recovery. No contact damage or additional rewards.
- The final hit takes approximately 40% of each recipient's displayed damage after integer rounding. Hide zero-value damage labels. Presentation reads resolved events and updates UI only.

## Sources and verification

Author with `art/blender/flurry.py` in Blender 4.2. The source is `art/blender/Cast/ProdigalBrawler.blend`; generated editable takes are `FlurrySingle.blend` and `FlurrySplit.blend`. All new rendered frames and contact events are under `Invisible Wars/Assets/Resources/Flurry`, accompanied by Unity metadata. The existing production model is not overwritten.

Audio source: `art/generate_flurry_audio.py`. Existing punch audio is retained; the finisher and rising cue are separate assets.

Unity 6000.3.30f1: `InvisibleWars.Editor.CombatVisualReview.FlurryDemo` with graphics records `work/balance-v2/visual-review/Flurry.mp4`, including normal and half-speed examples. The isolated fixture covers all four slots, split attacks, miss, a defeated first recipient, zero damage, cover, reduced motion, unchanged HP/Faith/questions, and active traveling angels. `InvisibleWars.TriviaBattle.CampaignEscortQA` covers the underlying combat regressions.

Difficulty-specific finishers and a choreographed angel-assisted Triple Attack are follow-up ideas, not part of this change. The current Windows player is unchanged until the next ordinary single-build package.
