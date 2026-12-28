# Consumable progression and armor maintenance

## C · Recovery and activation

The current working `HeroOccupations.MaxHealth` and `MaxFaith` match the Phase 1 audit. Base maximums at levels 1→15 are Future Warrior 18→74 HP and 10→24 Faith, Prodigal 16→59 and 1→17, Archaeologist 14→56 and 8→36, Minister 12→26 and 14→70, Scholar 10→38 and 12→54, Psalmist 11→39 and 12→54, and Watchman 17→59 and 8→30. Leadership and reservation cases appear separately in the [matrix](C_Consumable_Progression.csv). Watchman’s approved Second Wind reserve brings his level-15 available capacity to 24 while active. Use actual missing available Faith when applying recovery.

| Supply | Trial formula | Purpose |
|---|---|---|
| Bread | 1 + 10% max HP, rounded | Affordable regular recovery and predictable value in every hero pool. Sell individually at 2. |
| Samaritan’s Oil and Wine | 2 + 15% max HP, rounded | Better health per offensive action and per slot. Sell individually at 4. Early generic description may say Oil and Wine while preserving the identifier and artwork. |
| Cluster of Raisins | 2 + 20% max HP, rounded | A distinct later provision. Sell for 6 if better turn efficiency is worth more than basic bread. |
| Cruse of Water | 1 + 15% available Faith, capped at 8 in total | A predictable ordinary Faith supplement. Sell individually at 3. |
| Elijah’s named Hearth Cake/Cruse | Keep current 15/20/25/30% d4 outcome, nearest whole with one-point floor | Preserve Genesis starter supplies and the named discovery. Four per loot finding and three at the start are acquisition rules, not a merchant serving price. |
| Pot of Manna | 1 + 10% available Faith, capped at 5 in total | Mild portable Faith replenishment. Discovery remains meaningful with story framing and distinct small-pool effectiveness. |
| Lump of Figs | 2 + 12% max HP, total | Immediate map heal. In combat, divide deterministically over four question ticks and award only the remaining permitted portion on victory. Small totals can use fewer effective ticks. |
| Lentil Pottage | 2 + 10% max HP, plus 1 Faith | Map-only meal. Compare one stack and a map action against carrying Bread and Water separately. |
| Bread from the Ravens | d6 + 8% max HP | Optional dual-context named find. Maintain the variable dice effect. |
| Cake and Cruse of Water | d4 + 10% HP, and 2 + 5% available Faith | Higher-cost combined supply that saves a combat action. Do not compare HP or Faith columns as two purchases. |
| Five Loaves | 1 + 6% HP, and 1 + 6% available Faith | Small dual-serving miracle find. Keep the five-serving loot identity and prohibit arbitrage through ordinary bundles. |
| Status cures, wards, specialist goods | Fixed event or duration | Balm clears a condition from a physical whitelist. Lamp Oil grants time. The existing Hedge remains a single-use consumable. Its +2 barrier trial keeps the attack cost and existing map trigger. Test enablement versus additional power separately. |

Percent terms round individually half-up, then clamp to missing resource on use. The combined entries intentionally have two resource rows. Current values and draft alternatives are separated in the numerical matrix. A full stack is potential recovery across uses with sufficient deficit. The 25%, 50% and 75% depletion cases show actual capped recovery and waste. The first offered quantity is a shelf decision, separate from the maximum carried count. Current-price blanks indicate no current shelf for that item in the audit. Candidate-price blanks indicate discovery or an unpriced option.

For a level-15 Future Warrior, current Oil and Wine heals **3 of 74**. The candidates give **8** for Bread, **13** for Oil and Wine and **17** for Cluster of Raisins. At five servings, those are 40, 65 and 85 potential HP. They yield 4, 3.25 and roughly 2.83 HP per silver before waste. This preserves Bread as the economical between-fight choice and lets stronger food improve the combat action and storage trade. At level 1 the same Future Warrior receives 3 from Bread and 5 from hybrid Oil and Wine. A level-15 Minister with 70 Faith would receive 11.5 from an uncapped 15% hybrid before rounding to a whole point. The proposed generic Cruse caps at 8, while his existing named percentage Cruse averages 16. The cap protects early pricing without taking away rare percentage recovery.

### Item context and formation work

- **Cross-context direct pools:** Samaritan’s Oil and Wine and Manna Jar need map recovery. Raven’s Bread, Five Loaves and Cake and Cruse require new formation entries, eligibility, effect application and end-of-action synchronization. Bread, ordinary Cruse and premium foods can reuse the resulting policy.
- **Delayed effects:** Keep Poultice’s pending healing tied to actual success and remaining charges. Timing extensions are free modifiers to a compatible active question and cannot stack with another aid modifying the same feature. Existing question banks, answer difficulty and style remain the comparison baseline.
- **Choices and cleaners:** Allow Balm on a short physical-condition whitelist unless design review expands it. Avoid collapsing Poisoned, status immunities, exposure, a Fear special and question time into a generic ailment token. Writing Table requires source-aware eligibility before or during a compatible multiple-choice question and should never reintroduce previously eliminated answers.
- **Scroll:** Shortening from four questions to one is worth comparing. Keep it as a legacy quest/find adaptation. Limit the reward to one authored existing map question under that trial. Its recovery matrix row assumes an answer correct and must be multiplied by actual answer accuracy when estimating realized benefit.
- **Formation action rule:** Direct HP/Faith use consumes the player’s offensive opportunity. Free aid modifies an existing question without adding a turn or resource reward. An ability that is disabled, already active, has no legal target or would accomplish nothing is rejected before consuming an item. Read the entire existing formation action path, including `FormationSupply`, `CostsAttack`, `SyncFormation` and protection resolution.

## D · Armor maintenance

Release 102’s standard durability is 10/15/20/26/32. Current pending `GearPiece` values are 20/28/38/50/64. Reinforced uses 125% rounded and yields 25/35/48/63/80 pending. All classes start with the same ordinary durability rank even when their clothes differ. With the pending values the strongest Reinforced piece at any rank stays below the next standard rank. Pending code hosts the armor spare cap and version-12 migration. Those changes are not part of Release 102.

| Option | At pending +0, missing 10 | At pending +4, missing 32 | Tradeoff |
|---|---:|---:|---|
| Current +6 map kit at 4 | 2 uses, 8 silver | 6 uses, 24 silver | Easy to learn, many repetitions late |
| Current +2 service at 1 | 5 service units, 5 silver | 16 service units, 16 silver | Existing control price. Quote the total as one full repair. |
| Trial +3 service at 1 | One repair, 4 silver | One repair, 11 silver | Price in service units, then fully repair the selected piece in one transaction |
| Trial 20% map kit at 4 | 3 uses, 12 silver | 3 uses, 12 silver | Relative repair scales, similar late cost to shop |
| Trial 30% map kit at 6 | 2 uses, 12 silver | 2 uses, 12 silver | Effective late, may crowd out smaller field kits |
| Trial 40% map kit at 9 | 2 uses, 18 silver | 2 uses, 18 silver | Good per action, wasteful for partial maintenance |
| Fixed tier kits at 4/6/8 | 2 uses, 8 silver | 3 uses, 24 silver | Price and shelf load grow while preserving old curve gaps |
| Recommended hybrid kit at 5 | 2 uses, 10 silver | 4 uses, 20 silver | Early floor of 6, 10 at 64, cap 12. Reduced combat patch is half, rounded up. |

The full table includes standard and Reinforced armor at every rank, four depletion points, and combat versions with reduced values. Trial the hybrid field kit with improved shop service. Merchant durability is nominally 3 per silver while even a 12-point portable repair costs 5 silver, leaving the shop ahead on steady maintenance. End-point rounding can change individual costs. Field patching trades an offensive action for future absorption. At pending +4, it gives 5 durability and allows armor to help across multiple later contacts when absorption remains eligible. It should not restore a defeated hero or reopen an already-resolved hit.

### Local trial settings

The settlement uses the current two-durability-per-silver rate and the field kit uses the five-silver hybrid. The field kit keeps the existing item ID. Round 12% of maximum armor durability to the nearest integer, add 2 and bound the result to 6–12. Emergency use restores half rounded up and costs an offensive opportunity.

| Maximum durability | Fixed kit baseline | 20% kit comparison | Hybrid map trial | Hybrid encounter trial |
|---:|---:|---:|---:|---:|
| 20 | 6 | 4 | 6 | 3 |
| 38 | 6 | 8 | 7 | 4 |
| 64 | 6 | 13 | 10 | 5 |
| 80 | 6 | 16 | 12 | 6 |

These figures assume a sufficient durability deficit. The hybrid maintains early field coverage and scales more slowly than the percentage kit at the highest armor tiers. The settlement's preservation of the two-durability rate provides the control for future spending measurements.

### Settlement full repair transaction

Select one damaged worn or carried armor piece. Quote durability before and after, the full price and the remaining silver. With current pricing as the control, the quote is missing durability divided by 2 and rounded up. The +3-per-silver candidate divides by 3 and rounds up. One confirmation pays the total and restores the selected piece to its current maximum. Full armor has no payable action. If silver, ownership or condition changes before confirmation, revalidate and present the updated quote before taking payment. Record one transaction with actual durability restored and silver and condition before and after.

### Armor wear baseline and companion interception

Armor wear is addressed. Use the existing wear behavior with the pending maximum-durability curve when measuring actual deterioration. Collect damage presented to armor, durability spent, repair spend and how early a piece breaks across several boards. These measurements inform settlement and field repair values.

Companion interception is a separate resolution-order check. In ordinary formation combat a full intercept resolves before armor. The currently inspected chapter-boss path can call armor absorption before Elior or Bulwark. Verify that example before using it to tune repair costs. An intercepted portion should never spend the hero’s armor. Any residual hero hit continues through existing armor rules. Compare full and partial protection and verify companion HP, costs and defense outcomes. [Earlier technical audit](../../work/EquipmentEconomyAudit/Technical_Implementation_Audit.md#mitigation-ordering-and-the-quick-armor-check)
