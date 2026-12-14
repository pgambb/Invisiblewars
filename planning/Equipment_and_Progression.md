# Equipment, Enemy Health, and Levels 5–10

> **Current planning status.** The hero cap is now 6. Open work includes gear traits, higher-level unlocks, trivia capacity testing, and reconciling the proposed +2 equipment ceiling with existing saves that can contain +3. [Outstanding work](README.md)

Planning for the boards after Jacob and Esau. The agreed direction keeps the numeric weapon and armor cap at **+2** and adds distinct equipment perks at **levels 5, 7 and 9**. All tuning and example perks below are proposals.

## Current build

The playable level cap is 4. Normal enemies get their authored health plus 2 HP per level above 1. Later boards use different enemy definitions. Bosses have independently authored health. The Fallen Angel defaults to 24 HP. The Cinder Herald, False Witness and Sower of Strife start from 26, 34 and 36 HP respectively, each with a seeded 1d6 bonus.

Gear currently triggers at 5 percentage points per hero level plus 3 per stored Faith, up to 100%. Attack multipliers also multiply the weapon bonus. Both interactions can magnify gear as levels and Faith grow.

## Encounter length and health

Author HP by role and target the expected number of correct answers. Keep lightly armored scouts on later boards alongside tougher enemies. Add readable Fear patterns or boss phases before increasing max HP. A phase can introduce new abilities without refilling the health bar.

| Encounter | Proposed target in correct answers | Illustrative HP at 3 effective damage per hit |
| --- | ---: | ---: |
| Light enemy or scout | 2–3 | 6–9 |
| Standard enemy | 3–5 | 9–15 |
| Optional elite | 5–7 | 15–21 |
| Boss | 8–12 | 24–36 |

Use these examples as final-health targets after enemy-level modifiers, with effective damage accounting for defenses and abilities. Existing bosses can exceed these bands and should be tested before adjusting them. Six correct answers at 75% accuracy takes about eight questions on average, before enemy healing or special effects extend the fight. Track total questions as well as successful hits.

## Hero levels and equipment progression

| Level | Proposed milestone |
| --- | --- |
| 5 | First gear perk choice and a separate Gift of the Spirit choice. Target the transition out of Jacob for a typical successful run, subject to score testing. |
| 6 | Smaller HP and Faith growth than the early promotions. |
| 7 | Second gear perk choice. |
| 8 | Smaller HP and Faith growth. |
| 9 | Third gear perk choice. |
| 10 | Cap for the post-Jacob arc. Decide on a capstone reward once the number of boards is known. |

Set score thresholds after comparing fast, mixed and combat-heavy routes with the new board-clear score included. Test HP and Faith gains by occupation. A higher Faith capacity should help each class afford its skills without making gear triggers nearly automatic.

At levels 5, 7 and 9, let the hero unlock or improve a weapon or armor perk. Start with one active perk per slot and allow switching outside combat. Perks preserve the +2 numeric cap. Keep upgrade prices and merchant access for separate review.

| Slot | Proposed perk | Limit |
| --- | --- | --- |
| Weapon | The first correct Hard or Very Hard answer chips through 1 point of ordinary guard. | Once per fight |
| Weapon | The third correct answer deals 1 additional damage after attack multipliers. | Once per fight |
| Armor | Reduce the first Fear-based damaging hit by 1. | Once per fight |
| Armor | Ignore the first timer reduction from an enemy special. | Once per fight |

For the later boards, test a **65% numeric gear trigger ceiling** and apply numeric weapon bonuses after attack multipliers. Compare with capping the Faith contribution alone. Test each occupation at both low and high Faith before adopting either change.

Give some enemies visible gear. For example, a reinforced shield absorbs 1 HP from the first correct hit while letting at least 1 damage through. A sharpened weapon adds 1 damage on the first miss or timeout. Start with a single perk per regular enemy. Show it on the encounter screen and test it without stacking its bonus damage with a Fear special on the same answer.

### Passive equipment traits for review

Weapon and armor traits are separate from the numeric +2 bonus. Each slot can have one active trait. The starting percentages below are fixed for the playtest, independent of level and stored Faith. Traits spend no Faith. Roll only when an effect can apply and show a short combat or encounter message when it does.

| Trait | Weapon effect | Armor effect |
| --- | --- | --- |
| Blessed | **15%** on a correct answer to deal a **2× critical hit**. Double the question's base damage and apply flat bonuses once. When a skill already multiplies damage, use the higher multiplier and do not spend a Blessed trigger. | **20%** to halve damage from a qualifying enemy attack or counter, **rounding the damage taken up**. A hit for 3 becomes 2 and a hit for 1 stays 1. Ignore ongoing damage such as poison and burning. |
| Cloaked | **25%** to parry **1 HP** of a telegraphed damaging counter that still hits after trivia resolution. A sufficiently difficult correct answer already cancels that counter. On an easier correct answer or a miss, apply the possible parry only to the counter's remaining damage. | **15%** when a regular enemy encounter would open to offer the option to slip past. Only roll once per enemy per board, with at most one accepted skip per board. Exclude bosses and mandatory encounters. |

#### Trait ranks through level 10

Blessed and Cloaked can each have a base rank, **+1**, and **+2**. A trait rank improves its passive effect. The weapon's damage upgrade and armor's mitigation upgrade keep their separate **+2** caps. Show damage or armor rank and trait rank separately in the Character window and equipment rewards.

At levels **5, 7 and 9**, use each perk choice to unlock a different base trait or raise one previously unlocked trait in its slot by one rank. A specialist can choose the same trait three times to reach +2 at level 9 and carry it through level 10. A player who spreads their choices gets more loadout options. This is the proposed unlock schedule.

| Trait and slot | Base | Trait +1 | Trait +2 |
| --- | --- | --- | --- |
| Blessed weapon | 15% critical chance | 20% | 25% |
| Blessed armor | 20% chance to halve damage | 25% | 30% |
| Cloaked weapon | 25% chance to parry 1 HP | 30% chance to parry 1 HP | 30% chance to parry up to 2 HP |
| Cloaked armor | 15% chance to offer a skip | 20% | 25% |

Ranks leave the critical multiplier, damage rounding, encounter exclusions and activation limits in place. Cloaked weapon +2 only deflects damage remaining from the counter and wastes no trigger when the counter is already canceled. The table provides first-pass tuning values for playtest review.

For the first pass, cap Blessed Weapon, Blessed Armor and Cloaked Weapon at one successful effect per slot per fight. Blessed Armor itself always leaves at least 1 HP of incoming damage. An active shield can still resolve under its own rules. Cloaked Weapon can remove the final point of a counter. It does not cancel status effects or replace defenses against an ordinary missed-answer hit.

An accepted Cloaked Armor skip grants no immediate victory rewards. Give the player the choice to fight, and resume unused movement if a patrol interrupted the roll. Treat the skipped enemy as untouched for the board-clear reward if the hero never fights it later. This is a proposal for Cloaked Armor. Safe Passage item eligibility remains a separate decision in the loot plan.

| Additional trait idea | Weapon | Armor |
| --- | --- | --- |
| Steadfast | The first correct Hard or Very Hard answer pierces 1 point of ordinary guard. | Ignore the first timer reduction from a Fear ability. |
| Resolute | After two wrong answers or timeouts, the next correct answer deals +1 damage. | Shorten the first timed harmful status by one question. |

Test Blessed and Cloaked first. Steadfast and Resolute offer predictable alternatives to chance-based effects. Count how often each actually helps, how many questions it saves and how many hits it softens. Revisit the caps only after comparing different classes and routes.

## Trivia supply

- Count unique unused questions by difficulty across the unlocked board pool and approved reserves, accounting for prior chapters. Count six-choice questions separately for effects that need them. Share used IDs across combat, recovery quizzes, item trivia and trials so the campaign still avoids repeated questions.
- Size each difficulty pool against long-route tests. As a starting benchmark, stock 30% above the 95th-percentile draw count per difficulty. Include incorrect answers, timeouts, replacement questions, a player who favors Easy or Medium, and the required Very Hard trial. Track both ordinary and boss demand.
- Keep an unused reserve of the correct difficulty for bosses and mandatory trials. If a tier runs low, draw from a reviewed reserve before closing that choice. If an optional effect needs a depleted question tier, explain it and let the player back out without spending Faith or an item charge. A depleted tier that blocks a required encounter is a content issue to fix before release.
- Aim for fewer than 1 in 20 representative runs exhausting any tier before the boss. If long runs keep draining one tier, first check encounter lengths and then expand that tier's reviewed bank.

See [Item Drop Rates and Loot Balance](Item_Drop_Rates.md) for board-clear rewards, separate treasure slots and candidate items.

## Moses and Wilderness trivia supply audit

A seeded stress test drew from the registered Unity question banks, carrying used IDs from Moses through the Red Sea and into Wilderness. On each board and at each tier it requested 36 ordinary combat question draws, six fresh multiple-choice replacements, then 12 boss question draws. Each block of nine combat draws requested one six-choice card, one complete verse and one true/false card. Other draws used ordinary multiple choice. The deck drew 24 mandatory crossing questions between chapters using the game's crossing selection. This fixed demand tests supply independently of Fear activation odds or player accuracy.

Each cell below gives remaining **multiple choice / six-choice subset / verse / true-false** cards. Chapter formats draw before general formats. The six-choice column is included in the multiple-choice total. The matrix describes the updated build.

| Board and tier | Start | After ordinary combat | After replacements | After boss |
|---|---|---|---|---|
| Moses Hard | 147 / 29 / 10 / 8 | 119 / 25 / 6 / 4 | 113 / 25 / 6 / 4 | 103 / 23 / 5 / 3 |
| Moses Extra Hard | 166 / 29 / 14 / 12 | 138 / 25 / 10 / 8 | 132 / 25 / 10 / 8 | 122 / 23 / 9 / 7 |
| Wilderness Hard | 97 / 22 / 8 / 11 | 69 / 16 / 4 / 7 | 63 / 15 / 4 / 7 | 53 / 11 / 3 / 6 |
| Wilderness Extra Hard | 116 / 23 / 9 / 11 | 88 / 19 / 5 / 7 | 82 / 19 / 5 / 7 | 72 / 17 / 4 / 6 |

The original Wilderness Hard pool missed two true/false requests and finished with zero verse cards. Extra Hard finished with two true/false cards. Added eight Hard true/false, four Extra Hard true/false and three Hard verse excerpts to the Wilderness bank. All requested formats were available on the rerun. The crossing drew 24 of its 199 eligible cards. The test covered 240 draws across the two chapters. A longer run or heavier preference for one format can still exhaust that pool.

The new statements and excerpt wording were checked against the KJV. [Numbers 10](https://biblehub.com/kjv/numbers/10.htm), [Numbers 11](https://www.biblegateway.com/passage/?search=Numbers%2011&version=KJV), [Numbers 21](https://www.biblegateway.com/passage/?search=Numbers%2021&version=KJV), [Numbers 33](https://biblehub.com/kjv/numbers/33.htm), [Deuteronomy 31](https://biblehub.com/kjv/deuteronomy/31.htm)
