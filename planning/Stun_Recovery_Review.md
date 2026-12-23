# Stun and recovery presentation — 22 December 2026

Local follow-up to the Swinging Log and shared status presentation. Not included in Main Campaign 0.0.0.74.

## Behavior

Stunned actors retain their own equipment and model, with a subdued head/body or wing pose and the existing status stars. Clearing the status plays an eight-frame recovery at 12 fps, then returns control to the existing guard animation. Azriel, Shamar and Elior now participate in both tactical formations and chapter encounters. Shamar retains his shield and back-mounted stave.

Recovery yields to action playback, death, hidden actors and identity changes. A cleanse during another actor's action cannot leave a stale stunned texture behind. Pause freezes status playback; reduced motion uses a still pose and skips recovery. Combat RNG, damage, durations, costs and formation assignments are unchanged.

## Assets

The manifest contains 81 identities/equipment variants: 49 existing generic stun loops with new recovery clips and 32 specialized identities with both clips. There are 1,296 color frames and matching masks across the complete manifest. Editable sources are in `art/blender/StunRecovery`; regenerate using `art/blender/stun_recovery.py -- all`. Existing Unity GUIDs are preserved.

Specialized coverage includes companions, Grove Spirit, the wrestling angel, Night Pilferer, paired captors, three toads, eight Warrior equipment variants, seven celestial source identities and six legacy spirit fallbacks. This does not enable any new enemy or encounter. The legacy winged fallback sources had cropped wings; their new status clips use a wider fixed camera with the same ground center. Current chapter celestial models retain the live Watch camera.

## Verification

- `art/blender/verify_stun_recovery.py`: all 81 sources, 1,296 color frames, matching masks and Unity metadata; 384×384 color textures, nonempty alpha and clear borders. Result: `work/stun-recovery-art-verification.json`.
- Final graphics log: `work/stun-recovery-final.log` (passed). Graphics-enabled Unity 6000.3.30f1 entry: `InvisibleWars.Editor.CombatVisualReview.StunDemo`.
- Runtime checks cover five heroes, chapter and formation companions, fixed formation positions, pause, reduced motion, recovery completion, action priority, cleansing during another action and death priority. Specialized chapter enemies are previewed in alternating day/night fields.
- Existing Archaeologist, escort, guardian, taunt and related rules suites run in the same isolated fixture. Player saves are not loaded.
- Review recording: `work/balance-v2/visual-review/StunRecovery.mp4`; screenshots share that directory. Audio contains the existing CompanionStun cue. This is a presentation fixture, not evidence of live stun frequency or subjective sound quality.

Remaining parent-task checks: full Spear trivia-overlay capture, live gameplay timing/frequency and human listening. No new build, commit or push is part of this follow-up.
