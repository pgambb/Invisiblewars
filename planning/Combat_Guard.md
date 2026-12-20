# Planted combat stances

## The Construct prototype

Select Prodigal Son and Warrior in The Construct. Choose Tabletop Playtest and real questions to see both guards while thinking. Incoming warnings, active abilities and hits have pose priority. Reduced motion retains the existing still pose. No battle RNG draws, additional turn delays or changes to damage and contact events.

The project uses Blender-rendered textures on Unity RawImages. The editable rigs in [Guard](../art/blender/Guard/) use articulated objects with a fixed root, a pelvis and a separate chest. Solve the knees against stationary foot targets and the elbows against animated glove targets. The rear foot rocks about its toe. The original action clips remain authoritative. Five extra poses beyond each cyclic range ease the transition from action-ready shoulders to guard.

| Actor | Loop | Style |
| --- | --- | --- |
| Prodigal Son | 1.2 s | Springy boxer, high guard, heel lift and delayed cloth |
| Warrior | 1.6 s | Forward shield, measured breathing, changing sword angle |

## Reproduction

1. Run Blender 4.2 in background mode with `-P art/blender/planted_guard.py`. The script starts with Cast sources, verifies the root, toe and seam, then bakes all four equipment sets and Faith masks. Cycles have 36 and 48 frames at 30 fps.
2. Run graphics-enabled Unity with `-batchmode -executeMethod InvisibleWars.Editor.CombatVisualReview.RunGuard`. It enters Play Mode, uses isolated test data, renders 300 frames, and checks playback and action recovery.
3. Run Blender with `-b -P art/blender/encode_guard.py` to encode and verify the [10-second recording](../art/blender/Guard/Construct-Guard.mp4).

## Later cast review

Use 2.0 s for Elias and his shield, 3.0 s for Màiri and her planted staff, 1.8 s for the Archaeologist's changing grip and 3.2 s for the Minister holding his Bible. Consider 1.4 s for crouching spirits and 3.5 s for angel wings. Keep flight separate from grounded animation. Review these two characters in The Construct before broader deployment.
