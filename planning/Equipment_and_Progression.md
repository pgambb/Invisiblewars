# Equipment, Enemy Health, and Levels 5–10

> **26 December decision.** Follow the [approved armor trials](Invisible_Wars_Plan.md#3-armor-durability-and-traits). Test 10, 15, 20, 26 and 32 durability from starter through +4, followed by the seven traits. The release 90 baseline and existing rank eligibility remain unchanged during planning.

> **Current planning status.** Heroes can reach level 15. [Gear validation](../Invisible%20Wars/Assets/Scripts/Rules/HeroGear.cs) accepts ranks through +4. Earlier cap proposals below are historical. Review traits and future visual unlocks in the [active queue](README.md).

Planning for the boards after Jacob and Esau. The earlier proposal kept the numeric weapon and armor cap at **+2** and added distinct equipment perks at **levels 5, 7 and 9**. All tuning and example perks below are proposals.

## December 14 discussion: class equipment through level 15

Peter proposed extending weapon and armor ranks through +4. This is open for discussion and revisits the earlier +2 ceiling and ranked trait proposals below. The first visual review would be the Future Knight. The supplied fantasy weapon sheet illustrates how silhouette, guard and blade profile can distinguish weapons at game size.

| Class | Requested weapon progression | Possible armor details for review |
| --- | --- | --- |
| Future Knight | Keep the starter sword. Develop three distinct upgrade silhouettes. Candidates are a straight cruciform longsword, a forward-curved falchion and a broad leaf-shaped blade with swept quillons. | Quilted lining, mail collar, polished breastplate, then overlapping shoulder plates. |
| Prodigal Son | Bare knuckles, leather wraps, iron-reinforced wraps, then leather gauntlets. Keep the fists and kick silhouette readable. | Frayed hide, stitched harness, reinforced belt, then a fur-edged shoulder guard. |
| Bible Scholar | Start with a wooden walking stick. Explore carved wood, pale inlay and dark steel fittings, with small Christian symbols. | Woven mantle, embroidered edge, reinforced shoulder, then a clasped traveling mantle compatible with the backpack. |
| Minister | Plain Bible, then a Bible with a hanging chain and cross, then a hardbound Bible. Preserve the one-handed opening and pointing animation. | Stitched cuffs, stole, embroidered trim and a cross clasp. |
| Archaeologist | Start with the leather whip. Explore braided accessories and a green scale-textured lash with a bladed tip. | Canvas field vest, leather patches, reinforced shoulders and scaled trim. |

**Rank drops.** A numeric weapon proc could add 1, 2, 3 or 4 damage. Peter wants drops spaced through level 15 with +4 reserved for late play. One candidate for first eligibility is levels 1, 5, 10 and 15. Armor was suggested at levels 1–3, 3–6, 6–9 and 10–15. One interpretation unlocks the higher rank at each shared boundary: +1 at level 1, +2 at 3, +3 at 6 and +4 at 10. These are ceilings for possible drops. Older characters can hold +3 gear by level 5 under the existing rules; preserve earned gear if the new schedule is adopted. A rank may refine a prior model with a new guard, finish or fitting where fewer visual styles were requested.

**Weapon effects.** One permanent upgrade per weapon: Bleed, Poison, Fire or Blessed. Each has a fixed activation chance. Decide how the effect is awarded. It belongs to the individual weapon. Recommended first test: one independent roll per successful weapon attack, including a multi-hit combo, with no extra rolls from ongoing damage. Keep weapon rank, effect chance and cosmetic style distinct. Existing burning resolves at question boundaries; existing poison modifies qualifying incoming hits. Enemy-facing status rules and Bleed need explicit definitions. Blessed could deal immediate bonus damage on a proc, using the existing Blessed damage interaction for that hit. Review stacking with Holy Oil and the already-Blessed Improvised Weapon toss. This revisits the older proposed Blessed critical hit.

## Individual equipment drops and the inn vault

### Inn vault inspection and equipment changes

The vault uses the pouch layout settings. Select a stored or carried stack to inspect its effect, use context, quantity and Faith cost. A separate button deposits, withdraws or sells it. The Equipped view shows the worn weapon and chest piece. Swapping a stored piece returns the previous upgrade to the vault. Unequip to vault returns the hero to starter gear. Poison and burn armor retain their own wear when swapped.

Peter wants loot to award a particular weapon or piece of armor with its own rank and properties. A +2 sword replaces the equipped sword only if the player chooses it. Retire the reward that lets the player add +1 to either slot. Keep the existing character's earned weapon and armor bonuses on equivalent equipped pieces when converting a save.

The inn offers a silver-rented vault for spare gear and items. The player can return to the vault to change their loadout, or equip a fresh drop in the field. Fire-resistant and poison-resistant armor are examples of pieces worth keeping across chapters.

Suggestions for the first playtest, pending discussion:

* Give each hero one vault accessible from campaign inns. Rent covers one board and includes repeat visits. Renewal preserves all stored possessions. Set the price against actual silver earnings.
* Compare a drop with the equipped piece before accepting it. Show rank, damage or protection, and the exact effect. When swapping in the field, explicitly show the fate of the displaced piece. Consider one return slot that can carry it to the inn but cannot be used to change equipment on the road.
* Keep vault contents outside pouch and backpack capacity. Apply existing carry limits when withdrawing items. Give the player a clue about the next chapter's hazards at the last inn where they can act on it.

### Proposed equipment types for the first playable version

Equip one weapon and one protective garment. A new garment competes with the current one even when their names describe different body parts. This keeps the existing single armor roll and gives the player a reason to save another outfit at the inn.

| Type shown on the item | Examples | Equipped slot |
| --- | --- | --- |
| Class weapon | Knight's sword, Scholar's walking staff, Minister's Bible, Archaeologist's whip, Prodigal Son's hand wraps or gauntlets | Weapon |
| Cloak or mantle | Pilgrim's cloak, shepherd's mantle | Armor |
| Coat or vest | Padded coat, leather field vest | Armor |
| Robe or tunic | Scholar's tunic, Minister's traveling robe | Armor |
| Mail or breastplate | Mail shirt, Knight's breastplate | Armor |

Only the chest slot can roll a resistance when a piece drops. Mantles, cloaks, vests, robes and breastplates all occupy that slot. A piece may have one resistance alongside its ordinary armor rank. Start with Burn and Poison. Keep the Knight's shield tied to his existing defensive skill.

A mantle marked **Burn resistance +1** subtracts 1 HP from each Burning damage tick, to a minimum of zero. The initial fire hit lands under its usual rules. Burning can still be applied, lasts its normal duration and follows its usual clearing rules. The chance is in finding a resistant piece. Its listed reduction applies on every matching tick. Poison resistance reduces only the poison contribution when poison would deal damage under its existing rules. For example, a 3 HP strike with 1 added poison damage costs 3 HP with Poison resistance +1, before other defenses.

For a first difficulty test, introduce 1 HP effects, then have a clearly identified lieutenant inflict 2 HP ticks. Compare runs with matching resistance, ordinary gear plus healing or cleansing, and no preparation. Warn players while they still have access to an inn vault. Before making a particular resistance essential for a mandatory fight, give players a dependable way to obtain it.

## First playable equipment and boss pass

Found gear now has its own slot, rank and chest resistance. One parcel carries a spare piece to an inn. The gear vault holds six pieces and costs two silver per chapter. The first drops use existing class equipment art. Dedicated item appearances, general item storage and weapon infusions remain future work.

Noah's Cinder Herald can inflict Burning for 2 HP per surviving tick. Jacob's Sower of Strife can inflict Venom Thorns for 2 extra poison damage on qualifying hits during the encounter. Ordinary burning and poison use their existing rules. Chest resistance reduces the matching contribution by 1. Genesis excludes venom arrows and environmental Poison Cloud.

### Future boss art and encounters

Reserve conjured natural forces, including fireballs and lightning blasts, for fallen angels. Possessed people can wield physical tools and weapons. Give scriptural creatures abilities grounded in their own passages. Research seraphim, cherubim, giants, the Nephilim, dragons and Leviathan individually before choosing their role and silhouette. Scripture and the game's fictional dialogue should be clearly distinguishable.

For a Daniel vision, start with the sea, reveal the first beast's eagle wings, then show its lion form. Let a narrator read the corresponding verse as the beast appears. Give this encounter a distinctive movement pattern, such as a wingbeat before a physical pounce. [Daniel 7:3-4 (KJV)](https://www.biblegateway.com/passage/?search=Daniel%207%3A3-4&version=KJV)

## Proposed first balance test through level 15

Peter approved retuning the proof-of-concept percentages. These figures are candidates for comparison in playtests.

* Test individual equipment drops at 25% on eligible victory rewards and 30% on eligible caches for the first comparison. Track eligible rolls and how many heroes reach each new rank before the next one unlocks. Preserve ranks already earned.
* Test numeric weapon and armor activation at 25% plus one percentage point per hero level and one per current Faith, capped at 50%. A level 6 hero at 0 or 10 Faith gets 31% or 41%. Add the weapon bonus once after attack multipliers. Armor can still absorb all remaining damage.
* Test weapon ranks at levels 1, 5, 10 and 15 and armor ranks at 1, 3, 6 and 10. Level sets the highest rank a piece can drop with. Each eligible reward can offer an actual piece for comparison. The current odd-level-only rule can skip an entire upgrade opportunity on level-up and cannot reach both +4 slots under this schedule. Check that players have an opportunity to use a +4 weapon during the final chapter.
* Start permanent weapon effects at a fixed 20% for one roll per landed attack action. A team attack gets one roll. Ongoing damage never rolls again. Keep the effect on its original weapon when the player changes equipment. Blessed uses the existing damage interaction once on that hit, including when Holy Oil is active.
* Record questions to defeat each enemy role, armor damage prevented, actual damage from each effect before the target dies, and Faith spent on class abilities. Compare early, middle and final boards. Tune individual effect rates if Bleed, Poison, Fire or Blessed diverge in practice.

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
## Deferred combat character art polish

- [ ] Compare the level 1 Future Warrior and the opposing Level 3 Warrior side by side in combat. Their proportions and armor detailing look like different art styles. Bring them into the same visual style while keeping each fighter recognizable.
- [ ] Review the Level 1 Bowman alongside both warriors at gameplay size. Match their proportions, shading, and level of armor detail while keeping the Bowman's hood and bow easy to recognize.



## Market repairs and expanded inn vault (requested, pending implementation)

Track current and maximum durability per armor piece through equipping, storing, and save/load. Show Armor HP next to Gear % and on the character screen. At zero, retain the piece and allow full repair. Starting proposal: wear costs one durability when the chest piece actually prevents damage, at most once per resolved attack or status tick. At zero its defensive bonuses switch off until repaired. Initialize existing armor at full durability when upgrading saves.

Offer a repair service in the market and sell portable repair kits usable on the map. Proposed trial prices: 1 silver per 2 durability at the market (round the bill up), or 4 silver for a kit restoring up to 6 durability. Show the price and actual recovery before purchase and prevent wasting a kit on full armor.

Expand the six-slot gear vault to 20 slots. Support reusable treasures and camping gear alongside equipment, retaining quantities, remaining uses and durability. Proposed capacity: a gear piece or a stack of identical reusable items occupies one slot; keep items with different charge counts distinct. Preserve existing vault contents through migration. Clarify whether the requested paid option is to view/access contents or to sell stored items. Current rent is 2 silver per board.


### Armor damage order and vault clarification (design discussion)

A chosen defense resolves first. Armor handles the remaining hit before HP is lost. The requested direction is for Normal armor to absorb damage from any attack and for typed armor to absorb matching status damage first. Damage absorbed by the armor wears it down. The amount it may absorb from one hit and how typed armor treats unmatched damage are still open. This supersedes the earlier one-durability-per-event suggestion.

Suggested first playtest: treat durability as the pool and guard rating as a per-hit absorption limit. Spend one Armor HP per point actually prevented, limited by remaining durability. Normal has a small universal limit. Typed armor has a higher limit against its listed damage and a smaller allowance against ordinary physical hits. In a mixed hit, use one allowance, allocate it to matching damage first and do not count any point twice. An ailment with no HP damage consumes no Armor HP. Determine whether a status is applied separately using its own rule, such as Lightning Storm requiring actual HP loss.

The player confirmed that the 20-slot vault should support viewing, depositing and withdrawing owned items and treasures, and selling them under ordinary market rules. Preserve gear, reusable charges and stack counts on transfers. Keep browse, transfer and sell as separate actions.


December playtest settings: chest durability starts at 8 plus 4 per armor rank. Each point absorbed costs one Armor HP. Normal armor absorbs up to 1, and typed armor absorbs up to 2 matching damage or 1 physical. The merchant repairs 2 Armor HP for 1 silver and stocks map repair kits (6 HP for 4 silver). Inn vaults hold 20 pieces or supply stacks, including Camping Gear, with browsing free and transfers and sales under the existing 2-silver board rental.
