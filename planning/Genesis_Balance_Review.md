# Genesis combat review

Keep the Fallen Angel at 24 HP. Treat level 3 as a recommended preparation point. Players can challenge the boss earlier. Leave the existing formation damage reductions, Trap at 6 Faith and Cleave at 4 Faith in place.

## Evidence

The local campaign logs yielded 1,075 Genesis combat answers. Hard was 674/736 correct (91.6%), Very Hard 102/190 (53.7%), Medium 134/146 and Easy 2/3. The Easy estimate is especially uncertain. The simulator samples the logged difficulty mix separately for attacks and defenses and subtracts 15, 20 or 25 percentage points from each success rate, flooring at zero. These are sensitivity tests based on one experienced player. No game difficulty is adjusted to a player's logs.

Each cell per hero uses 240 seeds. The same seeds are reused between scenarios. Five classes are weighted equally. Each encounter starts fresh with full HP and Faith, basic armor with 8 durability unless worn, and no accumulated map damage. The level 5 Genesis boss starts at World Fear 12. Prepared tactics use up to three Hearth Cakes at half health, class reactions and selected attacks. The defensive scenario also uses Scholar Dodge when legal, otherwise attempts a powered defense, and tries her second skill on offense.

## Fallen Angel win rates

| Weapon and armor | Level | Recorded | -15 pts | -20 pts | -25 pts |
|---|---:|---:|---:|---:|---:|
| +0 / fresh | 2 | 81.0% | 41.7% | 29.3% | 21.8% |
| +0 / fresh | 3 | 95.1% | 67.5% | 53.5% | 42.2% |
| +1 / fresh | 2 | 86.8% | 52.3% | 38.5% | 27.1% |
| +1 / fresh | 3 | 96.9% | 75.8% | 63.3% | 52.8% |
| +2 / fresh | 3 | 98.2% | 82.0% | 71.8% | 61.7% |

With the defensive strategy at -20 points and exhausted armor, level 2 (+1) wins 22.3% and level 3 (+2) wins 53.9%. Dividing logged accuracy by 1.20 gives 53.8% and 83.9% with fresh armor.

| Class at -20 pts | Level 2 +1 | Level 3 +1 | Level 3 +2 |
|---|---:|---:|---:|
| Archaeologist | 25.4% | 52.1% | 66.7% |
| Bible Scholar | 23.8% | 54.2% | 60.4% |
| Future Knight | 90.8% | 99.6% | 100.0% |
| Minister | 31.2% | 54.6% | 60.8% |
| Prodigal Son | 21.2% | 56.2% | 70.8% |

At fixed +1, reaching level 3 increases the estimated win rate by 24.8 percentage points at the middle adjustment. The Knight already wins 90.8% at level 2. Review his sustained offense and mitigation separately before increasing boss damage.

## Regular encounters

At 20 points below recorded accuracy, the level 1-3 two- and three-enemy formations averaged 94% wins with basic attack and Block, losing 5.49 HP. With selected skills and class defenses this rose to 99.3%, losing 3.07 HP. Only 19.5% of those runs ended at full HP. Bowman-led fights cost 3.50 HP and False Prophet-led fights 2.74. The Prodigal Son won 99.3% of the Bowman-led trials. A shield costs the caster its action, so adding protection does not automatically increase incoming pressure.

These are individual encounters. Route length, opportunities to repair and resupply, repeated fights, and the player's actual upgrade choices could change the outcome. Check full runs with the Knight and Scholar before changing shared enemy damage.

## Reproduction

Run tools/early_combat_profile.py against local campaign logs to refresh the anonymous aggregate in GenesisCombatProfile.tsv. Use Unity -executeMethod InvisibleWars.TriviaBattle.GenesisTrials to regenerate GenesisTrials.tsv. Adjustment 0 uses recorded rates, positive numbers subtract percentage points, and -20 divides by 1.20 as an alternative interpretation. Worn trials use exhausted armor. The untouched column means final HP equals initial HP and can include healing. The boss row uses basic offense without cakes. The prepared, defensive, baseWeapon and plusOne rows distinguish tactics and weapon rank. Other fights use a weapon rank of level minus one unless specified.

## Verification

158,400 simulated fights finished without stalls. Unity checks passed for Dark Shield tiers and expiry, Fieldcraft deployment through cooldown, Fault Line recovery, all five heroes' legal reactions, eight-unit HUD and Arrange UI, boss Trap immunity, campaign whip recovery, shadows, Mend, Cleanse, Empower and reinforcement. Visual checks used staged encounters. They do not establish full campaign completion or the balance of late-game caster groups.
