# Planted combat stances

## Campaign and Construct playback

Select Prodigal Son and Warrior in The Construct. Choose Tabletop Playtest and real questions to see both guards while thinking. Incoming warnings, active abilities and hits have pose priority. Reduced motion retains the existing still pose. No battle RNG draws, additional turn delays or changes to damage and contact events.

The project uses Blender-rendered textures on Unity RawImages. The editable rigs in [Guard](../art/blender/Guard/) use articulated objects with a fixed root, a pelvis and a separate chest. Solve the knees against stationary foot targets and the elbows against animated glove targets. The rear foot rocks about its toe. The original action clips remain authoritative. Five extra poses beyond each cyclic range ease the transition from action-ready shoulders to guard.

| Actor | Loop | Style |
| --- | --- | --- |
| Prodigal Son | 1.5 s | Rear load, leg drive, forward catch and recovery. Planted front foot, rear toe pivot and delayed high guard. |
| Warrior | 2.2 s | Heavier transfer, advancing shield, articulated elbow and sword hand with a separate hilt, trailing scarf |

## Reproduction

1. Run Blender 4.2 in background mode with `-P art/blender/planted_guard.py`. The script starts with Cast sources, verifies the root, toe and seam, then bakes all four equipment sets and Faith masks. Cycles have 45 and 66 frames at 30 fps.
2. Run graphics-enabled Unity with `-batchmode -executeMethod InvisibleWars.Editor.CombatVisualReview.RunGuard`. It enters Play Mode, uses isolated test data, renders 300 frames, and checks playback and action recovery.
3. Run Blender with `-b -P art/blender/encode_guard.py` to encode and verify the [10-second recording](../art/blender/Guard/Construct-Guard-Pacing.mp4).

## Cast rollout

Use the [Construct review film](../art/blender/Guard/Combat-Stances.mp4) for the full camera view. Grounded guards have 44 samples over 2.2 seconds. The approved boxer and Warrior retain their 30 fps poses. The Scholar reaches a stationary staff, the Minister keeps his Bible close, the Archaeologist shifts his whip grip, and Elias transfers weight behind his shield. The three altar spirits use 28 crouch poses over 1.4 seconds. Flight is separate, with 35 wing poses over 3.5 seconds. Authored attack, charge, warning and victory poses retain priority.

From the repository root, use Blender in background mode with `-P art/blender/<script>.py -- <arguments>`. Run each step once per listed argument.

1. Run `guard_sources` with `all` to capture equipment. Run `cast_guards` with `heroes`, `foes` and `elite`. The original two guards must exist before running `special_guards` with `special`.
2. Run `elias` with `guard`, `altar_siege` with `--guard`, then `celestial` with `0,1,2,3,4,5,6 guard`.
3. Use Unity graphics mode with `-executeMethod InvisibleWars.Editor.CombatVisualReview.RunCast`. Run `encode_cast` to create the review movie.

## Minister's Bible

The hand socket retains its original path. The binding and both hinged leaves turn together 180 degrees around the current front cover normal. As the pages open, the binding rests on top of the stationary grip. For a targeted regeneration use `cast_upgrade` with `bible` and `bibleZones`, then `guard_sources` and `cast_guards` with `bible`. The geometric comparison in `verify_bible` uses a copy of the original MinisterEquipment.blend at `work/BeforeBible.blend`. It checks the faces, assembly transforms and both arms before rendering the back view.
