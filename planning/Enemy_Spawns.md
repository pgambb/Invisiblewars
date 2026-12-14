# Regular enemy spawn progression

> **Current planning status.** Current code awards 80% victory score for an untouched enemy and supports board-relative drop rarity. Focus the next pass on later-map encounter mix, higher-level rewards, and playtest pacing. [Outstanding work](README.md)

## Goal

Let the first board teach movement, trivia, and basic defenses with shorter encounters. Shift the typical enemy level upward on each board while keeping a mix of easier encounters and occasional tougher ones. The additional damage skills are intended to help heroes handle the higher-HP enemies on later boards. Judge early-board pacing against the starting class abilities. [Skills under review](Archived/Skills.md)

## Current implementation

The playtest uses the board-specific weights below for regular enemies and patrols. Genesis also chooses one veteran on each branch and gives those enemies a minimum of level 2. Each board has its own enemy roster and placements. Regular enemy HP is the enemy type's authored base HP plus 2 per level above level 1. Boss HP is authored separately.

## Proposed level weights per regular spawn

These are starting playtest weights for regular enemies and patrols. The fifth board remains a proposal. Boss level and HP follow the boss plan.

| Board | Level 1 | Level 2 | Level 3 | Level 4 | Intended encounter mix |
| --- | ---: | ---: | ---: | ---: | --- |
| 1 · Genesis | 72% | 26% | 2% | 0% | Mostly level 1, with some level 2s and a rare level 3. |
| 2 · Noah | 10% | 63% | 25% | 2% | Level 2 is the median and most common. Level 3 is more likely than level 1. Level 4 is rare. |
| 3 · Abraham | 5% | 35% | 50% | 10% | Level 3 becomes typical, with level 2 enemies still common. |
| 4 · Jacob | 3% | 22% | 55% | 20% | Level 3 is common and level 4 appears more often. |
| 5 · Future board | 0% | 15% | 50% | 35% | Level 3 remains the median, with a greater share of level 4 encounters. |

The weights apply per eligible enemy. A 2% roll can still show up on roughly one in five full Genesis boards if there are twelve independent spawns. For the first playtest, keep the existing two minimum-level-2 branch veterans and account for them when reviewing actual spawn counts.

## Proposed score and loot by enemy level

After the boss fight, replace the flat 100 score for each untouched regular enemy with a level-based award. Start at 80% of the existing victory bonus. The skipped enemy still contributes toward progression, while fighting it can earn the full victory bonus, trivia score, and other combat rewards.

| Enemy level | Current score per victory | Proposed score per untouched enemy |
| --- | ---: | ---: |
| 1 | 50 | 40 |
| 2 | 100 | 80 |
| 3 | 175 | 140 |
| 4 | 250 | 200 |

Use two steps for both combat drops and the untouched-enemy payout. First roll to see if there is a drop using the existing combat vouchers, which already increase by enemy level. On a success, pick the item's rarity based on the enemy's level **relative to that board's most common level**. Pass both the board and the individual enemy level into the item draw. For example, a level 2 enemy is above the usual level in Genesis, typical on Noah, and below the usual level on Abraham and Jacob.

| Enemy level relative to the board's most common level | Proposed common | Proposed uncommon | Proposed rare |
| --- | ---: | ---: | ---: |
| Below typical | 80% | 18% | 2% |
| Typical | 70% | 25% | 5% |
| One level above typical | 60% | 31% | 9% |
| Two or more levels above typical | 50% | 36% | 14% |

These percentages apply only after a successful drop roll. Pick from the board's eligible pool at the rolled rarity. Finish assigning individual items to rarity tiers before implementation. Boss loot, chest loot, and search loot retain their own rules. For untouched enemies, use the same reward order and eligibility as the existing payout. Show the level-based score breakdown on the reward screen and compare the total score and rare items on fast routes and combat-heavy routes. Early boards have more level 1 enemies under the proposed spawn weights, so check promotion timing when replacing the old flat award. [Loot and board-clear rewards](Item_Drop_Rates.md#board-clear-rewards-for-avoiding-combat)

## Checks before implementation

- Compare actual level counts across board seeds, including each branch and the patrols. Check the odds that a player meets a high-level enemy early or runs into several in a row.
- Keep the board-start encounter seed as the source of spawn rolls. A retry or reload should reproduce the roster and levels for the same saved board start.
- Decide whether Genesis needs a guarantee that the first regular encounter is level 1 or a limit of one level 3 per board. Review patrols separately because they can force an encounter during a roll.
- Measure questions per encounter and unused questions at the boss, along with HP, Fear spending, score, and loot vouchers. Enemy level affects more than health, so retest those outcomes after changing the spawn weights.
- Review authored base HP by enemy role alongside the spawn distributions. Keep lighter enemies in later rosters so stronger skills help with tough fights and the board still has short encounters. Set the distributions for later boards from playtest results. [Enemy health and progression](Equipment_and_Progression.md)

## Later-board pacing for level 5 and 6 heroes

As players gain stronger blocks, armor and skills, tune the later maps for both travel pace and combat challenge. Keep these options open for playtesting:

- Use more lower-level roaming enemies where a stretch of board needs an occasional interruption. Check how much travel time those encounters consume, especially on a pursuit board.
- Mix quick minion fights with fewer, tougher lieutenants. Reserve higher Fear skill ranks for later encounters. Successful defenses and armor can still reduce incoming damage to zero.
- Try an encounter spread from one level below the hero through the hero's level to one level above. For a level 5 hero that means levels 4-6, and for a level 6 hero it means levels 5-7. These are candidate encounter bands. The choice between authored board levels and dynamic player-level scaling is still open.

Compare questions per minion and lieutenant, interruptions per lap, and the Faith players bring to the boss. Use those observations to choose the mix before setting spawn ratios.

## Wilderness runner trial

The Sandal Runner and Striped Shield each have 7 HP (previously 11). Both still respawn a quarter circuit behind the hero. At hero level 5 or above, the Tablet Keeper carries a segment as a level 5 lieutenant with 22 HP. The other three segment holders use their previous health curve. The captors and Nebo boss keep their existing stats.

A paired model ran 250 seeded chases per configuration through first contact with the captors. It used the 40-space circuit and four shortcuts, separate runner dice, segment movement, crossing collisions, the roaming calf and quarter-lap replacements. The hero chose a shortcut one-third of the time. Combat used 75% accuracy on Hard questions and Team Up on the opening question when Faith was at least 8. Heroes started with 10 Faith and had test capacities of 17 and 19. Terrain pickups, enemy specials, gear, hero death and player route strategy were excluded.

| Modeled measure | Previous | Trial |
|---|---:|---:|
| Questions per ordinary roamer | 4.38 | 3.03 |
| Questions per Tablet Keeper | 7.34 | 9.80 |
| Encounter stops per 40 road spaces before reaching the captors | 4.94 | 4.94 |
| Faith on reaching captors, capacity 17 | 16.98 | 16.97 |
| Faith on reaching captors, capacity 19 | 18.97 | 18.95 |

The trial saves about one question per ordinary interruption. The lieutenant costs about two to three more. This spending pattern almost always refilled Faith before the captors. A player run using heavier spending and enemy Fear skills is still needed to judge boss-entry Faith and whether the lieutenant feels worth its segment.

### Full chase in Unity Play Mode

A seeded level 6 Prodigal Son run freed Moses, collected all four segments and defeated the Nebo boss. It took 26 completed circuit rolls before the final ascent. The hero fought 20 encounters including the boss, answered four combat questions against the Tablet Keeper, reached the Twin Captors with 17 Faith and answered 11 questions against the final boss.

The automated driver chose shortcuts at about one fork in three and used Hard answers, missing every sixteenth combat question. It used Team Up on affordable openings and Triple Team Up against the lieutenant, captors and boss when it had at least 9 Faith. It used the live board movement, collisions and combat rules, skipped reward selection, and submitted combat outcomes directly. The longest gap between fights was 14 hero steps, from road space 34 through the Broken Tablets side to space 8 near the Struck Rock. That stretch is a candidate for an unaided player's visual review.
