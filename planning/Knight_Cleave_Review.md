# Cleave presentation and melee pressure - 23 December 2026

## Scope

Peter clarified that "Divine Cleave" means fixing the existing Cleave. It is not a new ability or a rename. Existing Faith cost, two-adjacent-target selection, hit/critical calculations, damage, rewards and single trivia question remain authoritative. Future Knight level growth and other skills are unchanged.

## Presentation - revised physical cut

The [23 December revision brief](Knight_Cleave_Rupture_Brief.md) supersedes the detached crescent direction. The existing Cleave now uses a 1.65-second sequence: 0.20s approach, 0.25s planted anticipation, 0.10s single cut, 0.10s local hit-stop, delayed recoil, finishing hold and 0.49s retreat. No global time-scale change is used for the attack's hit-stop.

The approved Elias/Future Knight skeleton has stronger hip/shoulder rotation and wrist-controlled blade wind-up. Foot controls animate the soles with the leg motion rather than leaving them fixed under a translating body. Eight equipment variants retain 30 poses each and matching masks, using existing filenames and Unity GUIDs. `art/blender/cleave.py` exports actual blade base and tip positions for every pose.

The old transparent crescent and detached diagonal indicator are removed. A blade-attached mesh trail leads into a tapered white incision through the actual selected enemy torso centers, with pale cyan/gold bloom, localized backdrop refraction, target flashes and luminous fragments. It appears instantaneously; no projectile travels between targets. The selected enemies recoil together after the hold, with a short grounded displacement and dust, and survivors return to their original formation. Guarding allies and independent dodge/death outcomes retain their recorded results. Unselected enemies receive no impact effects.

Five original sound layers cover armored planting/metallic anticipation, a sharp blade whistle, air crack, short bass impact and crystalline decay. `tools/create_cleave_audio.py` reproduces their PCM assets. Reduced motion suppresses travel, trail and directional impulse while lowering effect intensity; menus/pause stop presentation. Damage, targeting, costs and question counts remain unchanged.

## Pressure correction

Previously, fully blocked incoming melee attacks did not establish pressure. Each additional distinct melee attacker now receives +1 accuracy against the same target during the action (0/+1/+2/+3 for four attackers), including when earlier attacks were fully blocked. Ranged attacks and existing decoy/escort/guardian diversions do not accumulate it. Repeated swings do not count their own attacker twice. Existing caps, action budgets and defense values remain.

## Verification

- Unity 6000.3.30f1: CompanionQA passed blocked four-attacker pressure, mixed ranged/melee, repeated attacker and target isolation checks (`work/cleave-compile.log`).
- Full TabletopCombatQA.Run passed (`work/cleave-regression.log`).
- Graphics fixture: `InvisibleWars.Editor.CombatVisualReview.CleaveDemo`. Checks all eight equipment variants and masks; normal and critical Cleave at normal and half speed; defeated targets, incorrect answer, reduced motion, independent dodge, guarding and pause; unchanged HP/Faith/question count and restored formation.
- Recording: Original crescent review: `work/balance-v2/visual-review/Cleave.mp4` / `work/cleave-visual-final.log`. Superseding 60 fps rupture recording: `work/balance-v2/visual-review/CleaveRupture.mp4`; revision QA evidence: `work/cleave-rupture-verified.log`. The delivery movie contains normal-speed normal/critical four-enemy examples; half-speed, reduced motion, independent dodge, cover, defeat, pause and staggered/night cases run as regression checks.

These changes are local and are not in build 76. Remaining balance work: structured current-build encounter/status telemetry, Future Knight growth/ability review, Jacob question-demand monitoring and the deferred nighttime roster. Staged animations do not measure live attack frequency.

Art verification: `work/cleave-rupture-art-verification.json` checks all eight variants for unclipped transparent framing, identical first/last idle poses, and 30 blade base/tip contact pairs each. Existing asset paths and metadata were retained. Resolution captures are generated at 1280x720, 1920x1080 and 1024x768; the shared nameplate layout is outside this animation-only change.

Audio capture correction: the manual graphics recorder skipped zero-length audio frames, which stalled Unity offline sample accumulation at 60 fps. It now calls AudioRenderer.Render for those frames too, following the [Unity API guidance](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/audiorenderer/getsamplecountforcaptureframe). Focused native-mixer probe passed at peak 0.2714518 (`work/cleave-audio-zero-frame.log`). No synthesized replacement mix is added to the movie; it uses the actual game audio sources.

Final revision passed all graphics scenarios in Unity 6000.3.30f1. Delivery recording has video and native game audio with matched durations; peak 0.3538517, below clipping. See `work/cleave-rupture-verification.json`. The old crescent movie is superseded by `CleaveRupture.mp4`. Changes remain local for Peter's visual review.

Peter accepted the revised animation and authorized commit/push on 23 December 2026. Include the approved Cleave and melee-pressure correction in the next Git-versioned Main Campaign build, using the existing single-build packaging workflow. Genesis architecture investigation follows this release.
