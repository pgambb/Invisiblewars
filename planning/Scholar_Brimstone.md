# Màiri — Call Fire Down and Consuming Fire

[Watch the Construct recording](../work/balance-v2/visual-review/Brimstone.mp4) · [Elior review](Elior_and_celestial_effects.md) · [Balance settings](../Invisible%20Wars/Assets/Resources/Brimstone.json)

Call Fire Down unlocks at level 4. One question costs 8 Faith. The next two full rounds are unavailable even on an incorrect answer or timeout. The successful cinematic lasts 3.62 seconds and a failed invocation lasts 0.91 seconds. Each enemy receives one calculated hit. Elior can subsequently take his own staff action.

| Difficulty | Base damage | Level 12 ignition chance | Observed ignitions in 750 eligible rolls |
|---|---:|---:|---:|
| Easy | 3 | 10% | 75 |
| Medium | 4 | 20% | 154 |
| Hard | 5 | 35% | 259 |
| Very Hard | 6 | 50% | 384 |

Add one point per three levels before multiplying and rounding half up. Physical soak, evasion, cover and weapon criticals do not apply. Magical defenses such as Dark Shield and Rampart remain. Existing dark classifications, bosses and altar spirits take 1.5× damage. Firebrands and Pitch Bearers take half, with resistance taking precedence over vulnerability. No permanent immunity was assigned. QA temporarily assigned immunity to the Bowman.

Consuming Fire starts at level 12 as a playtest choice. Each surviving damaged enemy rolls independently. Ignition deals 1 damage at the beginning of each of the next two enemy actions. In formations the ticks resolve before the enemy moves in the shared defense resolution. In solo encounters they resolve when the enemy action is prepared. The effect cannot stack.

## Verification

- Unity entry point InvisibleWars.TriviaBattle.FireQA checks formations of one to four, independent modifiers and ignition rolls, wrong answers, cooldown, Faith, ally exclusion, elite ranks, solo bosses, altar spirits, lethal ticks and expiration. Timeouts use the incorrect answer path. The test supplies the result directly.
- InvisibleWars.Editor.CombatVisualReview.FireRain records a successful four-target invocation and a failed cast in The Construct with audio. Run in a graphics-enabled editor. The generated footage is local.
- InvisibleWars.TriviaBattle.GuardianQA covers Elior and runs Genesis routes. Those routes measure early survival and are not a level 12 balance test.
- Blender source lives in art/blender/Brimstone.blend and art/blender/brimstone.py. Unity uses pooled UI effects with the existing rendered equipment variants.
