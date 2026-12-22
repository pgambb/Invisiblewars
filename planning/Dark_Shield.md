# Dark Shield — implemented in tactical formations

A caster spends its action and personal Fear before difficulty selection to protect one living ally. Show a clear violet bubble and remaining rounds before the player commits. No stacking or refreshing.

| Tier | Fear | Reduction | Rounds |
|---|---:|---:|---:|
| I | 2 | 25% | 1 |
| II | 5 | 50% | 2 |
| III | 8 | 75% | 3 |

Shatter on the first damaging hit or expire after the listed duration. Misses leave it intact. Apply after armor and soak, round remaining damage half up, minimum 1 on a damaging hit. Resolve Cleave per target and multi-hit strikes individually. Flash, ripple and scatter violet fragments with a glassy sound.

## Casting and balance

Menders and Corruptors use a separate seeded 35% roll when a support action is available and healing or cleansing does not take priority. They protect an eligible teammate before difficulty selection, spend their action and use the shared support cooldown. The strongest affordable tier unlocks at levels 1, 6 and 11. Regular grouped support casters start with a personal pool of 5 at level 6 and 8 at level 11 so the higher tiers can actually fire. Solo bosses cannot shield themselves.

Guardian interception resolves before the recipient's shield. For example, a 6 damage strike with 2 intercepted leaves 4, so tier II lets 2 through. A tier I shield hit for 2 still breaks even though rounding leaves the full 2 damage. The tooltip and nameplate show the current tier's reduction and remaining rounds.

Run InvisibleWars.TriviaBattle.GenesisTrials for cost, eligibility, miss, damage, cover, minimum damage, shatter and expiry checks. InvisibleWars.Editor.CombatVisualReview.Ward records a scripted cast and hit. See [Genesis balance review](Genesis_Balance_Review.md) for scope.
