# Companion combat and promotion trials

## Rules under test

- Correct offensive answers let eligible autonomous companions roll d4 plus 0/1/2/3 for Easy through Very Hard, plus training and Outnumbered. Natural 1 misses. Hit at Guard + 3 and critical at Guard + 5. The animation uses the resolved value. Team Up and Triple Team Up use a single hero critical decision across the combination.
- Elior and the Sword companion gain damage at levels 4 and 13 and accuracy at 7 and 15. Protection improves at 10. They receive no hero gear bonuses. Keep partial equipment inheritance for future testing.
- Outnumbered adds accuracy for prior distinct melee attacks on the same target during one action, including fully blocked attacks, capped at +3. Projectiles, spells, decoy diversions, repeated hits from one attacker and team combinations do not accumulate it. Four attackers can act within the existing group damage budget. Support actions and damage limits still apply.
- Example 4 damage projectile at Strike 3, before armor, in ascending difficulty. Unassisted Prodigal takes 4/4/2/1. Staff or whip takes 4/3/0/0. Shield takes 2/1/0/0. The Minister must activate his Faith defense. Shielded enemy warriors add 1 projectile Guard, increasing to 2 for lieutenant or sub-boss warriors. Magical attacks bypass this specific adjustment.
- Minister Healing Prayer spends the attack and 5/8/11/14/17 Faith at levels 1/4/7/10/13. A correct answer restores 10% to 50% of maximum HP linearly across levels plus 10/20/30/40 percentage points by difficulty, rounded once. Wrong answers spend Faith. A pending cast keeps its quoted cost if the answer awards a level.
- On promotion the hero gains the HP and Faith capacity increases once. Active Elior gains his own increases. No automatic revival on level-up.

## Genesis

[Route data](CompanionGenesis.tsv) from TriviaBattle.CompanionTrials. Eight recorded routes, 40 seeds per route, eight policies, four accuracy assumptions. Each cell contains 320 complete campaign attempts through Genesis. Penalties subtract percentage points by question tier and attack/defense from the recorded answer profile. This is a sensitivity test using scripted decisions, fixed equipment milestones and up to two field rests. It does not measure actual players.

| Hero and policy | Recorded | Minus 15 | Minus 20 | Minus 25 | Reached boss at minus 20 | Clears before to after promotion change at minus 20 |
|---|---:|---:|---:|---:|---:|---:|
| Scholar, mixed spells | 99.7% | 94.1% | 89.4% | 78.8% | 314 | 285 to 286 |
| Scholar, basic with Elior | 99.7% | 94.1% | 90.0% | 75.6% | 311 | 290 to 288 |
| Future Knight | 100% | 90.9% | 67.2% | 27.2% | 255 | 207 to 215 |
| Minister, pray at half HP | 99.1% | 59.7% | 25.9% | 3.8% | 144 | 76 to 83 |
| Minister, no Healing Prayer | 96.9% | 13.8% | 3.8% | 0.3% | 29 | 11 to 12 |
| Prodigal, shield first | 99.7% | 45.0% | 16.6% | 3.4% | 97 | 47 to 53 |
| Prodigal, sword first | 99.7% | 44.1% | 14.7% | 1.2% | 96 | 42 to 47 |
| Archaeologist, Trap priority | 98.1% | 43.4% | 15.9% | 2.2% | 134 | 49 to 51 |

The before run already granted HP growth. Both runs used the new roll and projectile rules. The after run also grants Faith growth. Small differences of a handful of clears can reflect changed decision paths. At minus 20 in the mixed Scholar policy Elior rolled 10,114 times, including 2,700 misses and 3,599 criticals. The Prodigal's shield-first policy produced only 204 independent sword rolls.

## Construct checks

[Encounter data](CompanionTactical.tsv) from TriviaBattle.CompanionTactics. 41,920 scripted fights spanning levels 1, 3, 5, 10 and 15 with zero stalls. These isolated scenarios use the existing tactical policies. Use the Genesis replay for Elior and Healing Prayer comparisons. TriviaBattle.CompanionQA exercises thresholds, projectile defenses, promotions, prayer and a four-attacker pressure sequence.

## Next comparison

Keep enemy HP fixed. Measure the early ranged encounters separately and rerun with fieldcraft and proactive supply use. The current Archaeologist policy prioritizes Trap and does not deploy a decoy. Check how often the Prodigal can afford to summon his shield and how often it draws fire. The gap is visible before the boss, and the mixed Scholar and basic Scholar results are close.
