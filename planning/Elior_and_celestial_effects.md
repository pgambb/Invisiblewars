# Elior and celestial effects

Elior travels with Màiri as a human carrying a staff. The living guard, attack, catch, prayer and damage poses have no visible wings. Wings appear during his incorporeal recovery. He cannot attack, intercept or be targeted until he reaches full health. A board turn recovers 4 HP. In battle Màiri can spend 10 Faith to call him after defeat. The Orders menu uses his own Faith for other abilities.

## Rendering

The combat renderer plays Blender frames on Unity graphics. Rebuild with Blender 4.2 from art/blender/elior.py, then art/blender/elior_masks.py. The editable file is art/blender/Guard/Elior.blend. The second pass encodes the visible surface category in red, absolute normal dot view in green and feathers in blue. Keep these textures in sRGB. The shader converts sampled linear values back to the encoded mask values. It composites the nearest visible surface once and computes rim lighting and a short halo in screen space.

AngelicSpirit defaults to 55% body, 80% face, 50% wings and 70% staff, with a four-second pulse. Legacy frames without surface maps use color and silhouette estimates. Holy companions are gold. The white-gold archangel preset is available for explicitly identified archangels. Fallen angels have violet edges, demonic spirits crimson and dark edges, possessed opponents intermittent purple. Active Fear warnings take priority. Clear the identity on rescue. Preserve the hero's separate Faith effects.

## Reproduce

- Unity editor method InvisibleWars.Editor.CombatVisualReview.Elior records the summon, recovery and companions in work/balance-v2/visual-review. The dark masonry is a generated contrast test, separate from campaign environments.
- InvisibleWars.TriviaBattle.GuardianQA runs guardian checks, existing tabletop checks and the Genesis replay. Raw results are in EliorTrials.tsv.

## Genesis replay

Eight recorded routes × 40 seeds per cell. Values are campaign wins out of 320. Penalties subtract percentage points from the recorded answer rates.

| Accuracy penalty | Baseline | Discernment policy | Elior | Both |
|---|---:|---:|---:|---:|
| 0 | 302 | 274 | 319 | 315 |
| 15 | 49 | 19 | 292 | 280 |
| 20 | 6 | 1 | 261 | 249 |
| 25 | 0 | 0 | 219 | 204 |

The model allows two rests per contact, assumes one travel tick between fights, and uses automatic protection and restoration. It estimates the benefit of eliminating answers from four-choice guesses. The hint policy spends Faith on eligible offensive questions and changes boss skill selection. This comparison cannot isolate how much a player learns from seeing fewer choices. The largest change comes from adding a second target and staff attacks. Review first-board survival in play before tuning.
