# Scholar damage in Genesis · v0.0.0.66

December 22 playtest. Review only. No balance changes.

The first nine formations in the observed Scholar session included ten correct Hard offensive answers. Nine ended with an enemy falling. Four of five basic attacks, all four White Serpent uses and one Scriptural Rebuke finished a target. These include already wounded targets. The opening four victories left the level 1 Scholar at 10/10 HP. Even Medium finished targets on five of five correct basic attacks in this sample.

A full-health Bowman took 4 from the Scholar and 3 from Elior during the same Hard answer. A Warrior took 6 from White Serpent and 4 from Elior. When the primary target falls, Elior can hit the next enemy. Two attacks look like a single outcome because they share the question. The +1 weapon also produced a 6-point basic strike.

## Why it happens

- TacticalEncounter scales minion HP to 100/65/45/35 percent for one through four units. Level 1 Genesis Warriors start at 16 but the normal level 2 Warrior formula gives 14. Audit this inversion independently.
- TacticalActions doubles damage at twice Guard. Early Guard 1, Soak 0 makes Medium, Hard and Very Hard all critical. Standard damage is 2 on Easy and 4 otherwise.
- EliorCombat uses the same critical calculation for a ready companion in formations. Solo uses a flat 2 before soak. White Serpent does not crit, but Elior still can.

## Candidate comparisons

Arithmetic for one fresh level 1 minion in a pair. Correct standard Hard attacks, no upgrades, cover, wards or healing, Elior ready each time. Numbers count offensive answers required. These are breakpoints, not simulated win rates.

| Pair HP scale | Elior hit | Thug or False Prophet | Bowman | Warrior |
| --- | ---: | ---: | ---: | ---: |
| 65% live | 4 | 1 | 1 | 2 |
| 65% | 2 | 1 | 2 | 2 |
| 85% | 4 | 1 | 2 | 2 |
| 85% | 2 | 2 | 2 | 3 |

Test Elior at flat 2 first. Keep White Serpent's burst and boss stats. Compare the HP change separately with all five classes, especially at three and four enemies. Measure fresh-target kills per question, enemy actions before defeat, incoming HP loss, turns, Faith and level 2/3 boss arrival rates. If difficulty still feels flat, separately test a distinct Hard damage step between Medium and Very Hard. The earlier 2,700 overlevelled group trials measured pacing but all policies won every fight, so total wins alone miss this problem.
