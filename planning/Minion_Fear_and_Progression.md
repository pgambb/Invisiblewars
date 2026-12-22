# Minion progression and Fear

December 19, 2026. Campaign and Construct tabletop rules.

## Implemented

- [x] Roll ordinary levels from a board seed, independent of the hero. Genesis keeps the 72/26/2 distribution for levels 1?3 and the two existing veteran floors. Noah 2?4, Abraham 3?5, Jacob 4?6, Egypt 6?8 and ordinary Wilderness runners 7?9 use 50/35/15. The special Wilderness lieutenant and Twin Captors retain their encounter rules. Trap rates retain their earlier ceiling. Loot uses the new chapter floor for relative level.
- [x] Start a minion at 2 personal Fear. Capacity is 3 through level 5, 4 through level 10 and 5 thereafter. Spend personal Fear only. A wrong or timed-out defensive answer gives the minion 1 up to its cap. Correct answers, missed attacks and deliberate counters give none. No overflow into World Fear.
- [x] At round start, including round one, transfer at most 1 World Fear if there is room. At 0 the chance is 0%. At 1?9 it is 10%, increasing by 10 percentage points per ten World Fear up to 60% at 50+. Successful draws decrease the shared balance.
- [x] Roll once when an affordable special is available. Chances are 15/20/25% for levels 1/2/3, 30% at 4?5, 35% at 6?10, 40% at 11?14 and 45% at 15+. Require an ordinary attack after each special, including across initiative changes. Explicit Construct test queues can override this. Lieutenants and bosses retain their spending and activation rules.
- [x] Cap ordinary HP at 22 from level 8 through 12, then 28. Minions gain Guard and soak at 9 alongside the first hero training bonus. Level 8 already increases weapon damage. With the old level-8 defenses under the revised Fear system, the Scholar won 1/120 high-Fear level-8 trials. With this adjustment the Scholar won 103/120.
- [x] Show starting Fear in scouting and write personal Fear directly to combat logs. No shield changes or save schema changes. Seed-based profiles on existing saves can roll the new levels when regenerated.

## Isolated combat comparison

Unity TabletopCombatQA passed. Run The Construct with `-batchmode -nographics -minionReplay profile.tsv results.tsv`. Input is tab-separated with a header and three columns for tier, side (attack or defense) and outcome (correct or wrong). Output start=3 denotes full capacity even when capacity exceeds 3. The local profile used 97 campaign answers, including 23 misses. No player identifiers or question text are required.

Each row below aggregates 13,200 fights. The harness sampled attack and defense separately, with 120 seeds for each of 5 heroes, 11 matched hero/enemy levels (1?9, 11, 15) and two World Fear values (2 and 28). Baseline uses the pre-change combat source and full starting Fear. The Windows Construct results for the three variants matched the independent source replay.

| Starting Fear | Special attacks | All attacks | Consecutive specials |
|---|---:|---:|---:|
| Previous rules | 51,283 | 78,212 | 38,083 |
| 1 | 9,986 | 74,357 | 0 |
| 2 selected | 13,268 | 74,325 | 0 |
| Full | 16,363 | 72,768 | 0 |

At 28 World Fear the level 1?3 Prodigal Son faced 233 specials in 1,529 attacks versus 1,427 in 1,427 before. Average HP lost per fight fell from 8.26 to 2.12. Two starting points allow a low-cost opening attack while a three-point opener requires a successful draw.

These are isolated Warrior and Bowman benchmarks with full starting health and Faith, basic attacks, paid class reactions when available, Block otherwise, and fixed one-point armor. They do not model travel, equipment wear, tactical item use, cumulative attrition, or the full chapter rosters.

## Playtest follow-up

- [ ] Verify late-board pacing with an underleveled hero, especially the Scholar in Egypt and the Wilderness race.
- [ ] Review World Fear over a full campaign and confirm the visibility of special attack warnings.
