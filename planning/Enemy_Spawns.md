# Regular enemy spawn progression

> **Current planning status.** Current code awards 80% victory score for an untouched enemy and supports board-relative drop rarity. Focus the next pass on later-map encounter mix, higher-level rewards, and playtest pacing. [Outstanding work](README.md)

## Goal

Let the first board teach movement, trivia, and basic defenses with shorter encounters. Shift the typical enemy level upward on each board while keeping a mix of easier encounters and occasional tougher ones. The additional damage skills are intended to help heroes handle the higher-HP enemies on later boards. Judge early-board pacing against the starting class abilities. [Skills under review](Archived/Skills.md)

## Current implementation

The playtest uses the board-specific weights below for regular enemies and patrols. Genesis also chooses one veteran on each branch and gives those enemies a minimum of level 2. Each board has its own enemy roster and placements. Regular enemy HP is the enemy type's authored base HP plus 2 per level above level 1. Boss HP is authored separately. Genesis level 1 base HP is 8 for the Future Thug and False Prophet, 10 for the Bowman, and 12 for the Warrior. The Thug should survive a level 1 Knight opening with Sword of Truth and a +1 weapon proc on Very Hard.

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

## Traveling idol on Abraham’s board

The chapter seed gives Abraham one 15% chance. When World Fear reaches 4, an eligible patrol ahead of the hero stays in place and spends 1 World Fear on each of four active patrol turns. The builder must have at least five living allies reachable by road. Frozen patrol turns and a lack of Fear pause construction. Defeating the builder ends the attempt for that board.

When the idol is raised, the bronze ram appears at the center of the board with a toll. The normal hymn gives way to *Bearer’s Lament*, and the landscape turns cold and hazy. A small translucent ram shows the bearer’s next square. It can follow roads in either direction and seeks the nearest unvisited ally. Each distinct ally it reaches grants 1 World Fear. An encounter with the hero stops movement. Defeating the bearer restores the usual board atmosphere and ends further gains. An altar continues to protect against environmental Fear independently.

The proposed later-board odds rise five percentage points per chapter to a ceiling of 30%. Only Abraham is enabled for this playtest.

### Grove encounter on Abraham’s board

The board marker depicts an open-air limestone high place with a hewn wooden pole and a low rough-stone altar. The spirit is a fictional wingless guardian with a bronze mask, violet eyes and hooked claws. Its editable Blender model and dedicated swing, hit and fall poses are in [GroveSpirit.blend](../art/blender/GroveSpirit.blend).

1. When construction finishes, promote the patroller who built the idol to lieutenant and show them marching with the bronze idol. The fallen angel takes flight and vanishes into the sky as the grove rises out of the boss pad. Mark that hex as the forward destination.
2. When the hero reaches the grove, stop movement and show the idol on the bearer, even if the camera must briefly cut away. A bolt travels from the idol into the sky. A second bolt descends into the grove, and the idol reappears beside the hero. Switch from the bearer’s march to boss encounter music as the demonic lieutenant appears. For reduced motion, use a steady glow and dissolve.
3. Grove victory destroys the idol and grove and ends further idol Fear gains. Refill the hero’s Faith bar, visibly and once. The fallen angel flies down, circles the clearing, lands on the occupied boss pad and starts the real boss fight automatically. Only the real boss awards chapter completion.

| Attacker | Damage against the grove spirit |
| --- | --- |
| Ordinary melee | Half damage, rounded up. A 5-damage strike deals 3. |
| Minister | Attacks using the Word of God deal full damage. |
| Knight | Sword of Truth deals full damage. Ordinary sword attacks follow the melee rule. |
| Scholar | An active Scan Weakness restores full damage for as long as the scan lasts. |
| Archaeologist | Either rank of active Fieldcraft restores full damage. The Improvised Weapon throw deals 3 Blessed damage. Apply ordinary melee resistance separately to the follow-up unless Fieldcraft or Blessed attacks is active. |
| Prodigal Son | Full damage requires a blessing. Include his allies and team attacks in the same rule. A possible Chosen Warrior skill is deferred. |

Fieldcraft uses improvised cover. When a block triggers, the Archaeologist glances down, catches the edge of a loose slab with his whip, and pulls it upright as he crouches. Pivot the slab around its buried edge in battlefield space. Time the incoming hit to strike its exposed face, throwing a few chips toward the attacker. Let it fall flat before the Archaeologist steps forward. Improved Fieldcraft levers up a broader slab with visible layers of stone. If the block roll fails, show his late duck and the usual hit reaction. While Fieldcraft remains armed, keep its skill icon lit. In Reduced Motion, show the crouched pose, planted slab and a single impact mark.

#### Blessed attacks and Holy Oil

Blessed attacks add +1 damage in combat and bypass the grove spirit’s melee resistance. Keep one visible status for the encounter. Suggested tuning applies the bonus once per resolved attack, including a combined Team Up. Guidance remains a possible level-5 prayer costing 10 Faith to grant this same status. The Minister’s existing Blessed skill grants temporary HP. Use “Blessed attacks” for the offensive status in the interface. The separate Blessed weapon equipment trait remains under review.

| Item or skill | Planned behavior |
| --- | --- |
| Holy Oil | Ordinary encounter consumable for all classes. One dose grants Blessed attacks for the current fight. Costs zero Faith and appears in the common enemy drop pool. Artwork is in [HolyOil.png](../Invisible%20Wars/Assets/Content/Resources/PrototypeArt/HolyOil.png). |
| Elisha’s Pot of Oil | Encounter only. A single use restores Faith to the current usable maximum and grants Blessed attacks for the rest of that encounter. Allow activation whenever either benefit applies. |
| Make Holy Water | Innate Minister passive from level 1. Show a separate Convert button beside the Widow’s Cruse of Oil and Waterpot of Cana in the pouch. The player chooses which ingredient to spend. Convert one into one Holy Oil. On the map spend 4 Faith and advance one normal board round, including normal patrol movement. In an encounter spend 8 Faith. Place the output in the pouch for explicit use. Check room for the result before charging Faith or taking the ingredient. Exclude a Cruse already sustaining a board effect. |

**Early interception.** Defeating the lieutenant bearer ends the idol threat immediately. Remove the idol and grove, stop further idol Fear gains and play the fallen angel’s return flight and landing at the boss pad. The player can continue forward to that pad. If the bearer remains out of reach, the grove route still summons the idol, and grove victory immediately starts the angel fight on the occupied pad. Retain World Fear already earned. Grove victory refills Faith after encounter cleanup. Early bearer victory preserves the hero’s current Faith. Combat conversion costs 8 Faith and leaves the attack opportunity available. Both routes have passed Unity play-mode verification.

**First balance test.** Test the early Abraham encounter with a Prodigal Son below level 5, ordinary equipment and no blessing. Tune the lieutenant so this is a viable fight with a few extra correct answers. Round damage once per combined attack so splitting a team animation into several small hits cannot bypass resistance. Show the outcome in combat feedback, for example “Spirit resisted · 5 → 3” or “Scan Weakness · full damage.”

**Required forward-only playtest.** Reproduce the reported case where the hero has already passed the bearer when the idol rises. From that position, following the ordinary forward route must lead to the grove on the boss hex. The spirit fight must open even if the hero never meets the bearer again. Arrival recalls the distant idol. Grove victory must refill Faith and start the returning boss fight on the same hex without another roll or button press. In the idol announcement, mark the grove and say “Confront the spirit at the grove ahead.” Offer interception only as an opportunity if the bearer crosses the hero’s path.


## Board nights and the Noah pilot

All seven chapters follow two daylight moves, dusk, two night moves and dawn. The Red Sea sequence stays at night. Each accepted nighttime board roll adds one extra World Fear, including Wilderness race turns. Searches and field days that ordinarily raise World Fear also grant one extra at night. Time spent answering, reading or paused adds no Fear.

Noah can turn up to two surviving ordinary enemies ahead into night roamers. They favor the next eight road spaces and use open exits. Existing patrols and the idol bearer keep their roles. Cleared spaces remain cleared. One roamer can start a pickpocket fight per night. He announces an ordinary pouch item. Its rarity sets the opening attack question (Easy/15s, Medium/13s or Hard/11s). Equipment, treasures, backpack contents and multi-charge provisions are protected. After the opening, use ordinary combat choices. The thief has 8–10 HP.

Steal rolls after each wrong answer or timeout. It starts at 30%, gains 15 percentage points per failed grab and caps at 75%. Rushed costs 2 Fear and makes the following timer 20% faster, with a one-question cooldown. Once he takes one copy, he gives the hero a full question before trying Escape. Escape costs 2 Fear, starts at 35%, rises by 15 points per failure and caps at 80%. The thief gains one local Fear per question and can draw on World Fear. Lethal hero damage prevents the attempt.

The thief reaches for the pouch on a grab and slips on a failed grab or escape. If he flees successfully, he runs through smoke and advances 1d4 road spaces toward the boss. After each subsequent completed move he runs again. Passing his marked space recovers the item. At the boss he vanishes in smoke. At dawn he jumps into the brush and disappears with the item. The Construct offers the Noah Night Pickpocket for combat testing.

Playtest the frequency of visible pass-bys on both branches and whether the additional nighttime Fear changes route or rest decisions before extending night enemies to other chapters.
