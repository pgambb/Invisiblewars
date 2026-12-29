# Silver economy proposal

## Current playtest rules

Each regular win awards 1 silver at encounter level 1 and 2 silver from level 2 onward. A fixed contact pays 1 extra silver when its initial formation contains at least three living attackers. Dedicated menders, reinforcements, patrols and race runners do not qualify for the bonus. Chapter clear pays 4 silver. The item roll has no effect on these awards.

Each randomly placed exploration chest has a 25% chance to award a stash of 2 or 3 silver in addition to the existing reward. Opening a trapped chest uses the same reward path after resolving its trap. Fixed caches, treasure-summoning abilities and chapter rewards use their existing rules. The playtest log records chest silver separately.

Merchant resale rounds two-thirds of an item's purchase value to the nearest silver. Treasure values account for how often an effect can be used, its resource cost and comparable ordinary supplies. Aaron's Budding Rod has a purchase value of 24 silver and sells for 16. It can restore up to 10 HP across 40 eligible steps when HP is missing. A Hearth Cake has a purchase value of 5 and sells for 3, with one use recovering 15–30% of maximum HP. The Rod, other named relics and special provisions remain discoveries. Automatic duplicate conversion and old save migration use the previous rates. Turn off an active Rod before selling it.

Compare first-merchant repair-kit affordability, formation rewards, stash income and resale proceeds using the wallet and encounter logs.

## Previous award and cost structure

The previous rule paid **per cleared campaign contact**, even when that contact generated a formation. Levels 1–2 pay 1 silver, level 3+ pays 2, and chapter clear pays 4 independently of the item draw. A lieutenant inside a formation is not a second payable contact. Cache/search items may convert to silver if a treasure duplicates one already owned. Repeatable patrols and ordinary Wilderness runners hit the same standard reward path. Detailed verified flows and merchant prices remain in the [Phase 1 audit](../../work/EquipmentEconomyAudit/Silver_and_Merchants.md).

A one- or four-foe encounter can therefore pay the same 2 silver while four pending enemies use up substantially more questions, expended Faith or armor. For standard armor, a shared defensive question can be followed by several wear events, one per damaging eligible attacker. Paying per defeated portrait would improve yield from hard formations, but would also reward easy support-heavy or repeatedly spawned groups and would complicate split/reinforcement kills and boss support. Evaluate effort as a one-time bonus on the contact. Use the on-entry legal attacker composition, major threat and rank plus the source of the fight. Do not change payouts through temporary summons, pre-fight weakening, later reinforcements, last-hit effect, or repeated contact with the same formation.

## Alternatives to test

| Option | Ordinary contact | Rank / formation | Boss | Repeatable or exploration |
|---|---|---|---|---|
| A. Prices and stock first | Keep 1 low / 2 other | Current rule. First supply and equipment redesign with a cleaner shop sink. | 4 | Baseline repeat rules and contextual drops. |
| B. Targeted risk premium | Same base | For a fixed optional or scripted regular contact only, +1 for highest lieutenant, +2 for sub-boss, or +1 for a four-foe threat. Apply only the highest qualifying bonus, maximum +2. Discount low-threat/support cases in authoring and inspect during calibration. | 6 only for clear. Supports use the boss award. | Repeatable contacts retain 1/2. Optional fixed exploration can add a one-time small future cash prize or an equivalent supply. The illustration excludes these extra exploration awards. |
| C. Additional band growth | Option B, plus +1 on eligible finite level 6+ contacts, with another +1 from level 11+ as a future parameter | Same capped risk bonus | 6 in this comparison | Repeat cash remains flat. Test later-board award only after route budgets and vendor stock exist. |

**Option A was the baseline before the current playtest.** Record transaction costs and resource use before revisiting income. Options B and C remain scenario comparisons for later review, especially as new boards change spending and progression. Give a finite challenge its worth through class-appropriate loot, a rare material or a deliberate fixed cash reward. Duplicate relic cash remains a fallback. It should not become the main reason to farm relic outcomes. Capture rank- and formation-related resource demand in structured logging before assigning a new risk premium.

## Proposed prices and what they buy

| Category | Trial price and unit | Calibration |
|---|---|---|
| Basic HP | Bread 2 per serving | 2 low-level wins or 1 later basic win. A full five costs 10. A shelf of three replenishes basics across stops. |
| Basic Faith | Generic Cruse of Water 3 per serving | 3 low-level wins or 1.5 later. Cap high-Faith return to preserve named percentage resupplies. |
| Standard and advanced recovery | Oil and Wine 4, Lump of Figs 4, Lentil Pottage 3, dual Cake and Cruse 5, Cluster of Raisins 6, per serving | Better efficiency per action or backpack stack. Some are rarer, era-gated or map-only. A five-stack is 15–30 silver. Avoid stocking five and three alternative tiers at the same entry shop. |
| Status and tactical | Balm 4, Lamp Oil 3, Writing Table 4 per serving | Optional baseline. Generic status effects, repeatable artifacts and specialized scripts are not all on the market. Existing Hedge/Safe Passage can keep old stock only if intentionally grandfathered. This package recommends discovery-first. |
| Repair | 1 per 3 durability using geared bench service. 5 per map kit, output based on maximum condition. | Preview and charge one full-repair quote per selected piece. Compare the existing 2-durability-per-silver price with the 3-durability test value. Simple expected service burden is 2–5 silver on a board with a visit. Higher values should correspond to actual high-wear routes. |
| Rest | Keep 4 per successful paid inn stay | Early boss can buy one stay. Compare field alternatives and change price only with evidence. |
| Weapon/armor | Weapon prices 10/18/28/40. Armor 12/20/30/42. | Later 5–21 ordinary wins depending on rank. The next slot is a meaningful alternative to rest and supplies. Keep drops and one vendor slot per visit. |
| Carrying gear | 8/14/22 silver per nonstacking upgrade | 4/7/11 later ordinary wins. Medium and Large gates should determine access rather than keeping enough money from a single long optional loop. |
| Camping gear | 8/13/22 per tent tier | Test rest benefit before adjusting price. A Medium tent competes with armor, and a Large competes with a meaningful weapon upgrade. |
| Rare relics | No ordinary shelf price for artifacts in the proposed draft | Special exchange would need event, limits, and independent approval. Unique context is part of value. |

Suggested budget targets for later playtests are 20–35% of typical gross board income on recovery/stays under normal pressure, and 10–25% on repairs where a service is accessible. The ranges are diagnostics rather than quotas. On a difficult route, paying for HP, Faith and armor can legitimately exceed them. At a typical 18–28 gross board income, putting aside 6–10 after essentials lets the player save for a +2 item over roughly two approachable hubs, a Small Scrip over one board, and a Medium Sack over one or two. The frequent-care player may need more time or a gear drop. Aim to afford a meaningful recovery basket before an ordinary vendor visit, leave a few silver for a cure/repair, and offer one pre-finale decision among a ranked upgrade, camping and provisioning. Decide an eventual closing balance only when the final boards and sinks are known.

## Route comparisons through current Nebo

[Route Purchasing Power](H_Route_Purchasing_Power.csv) tracks each board and route with entry silver, split income, optional baskets, denied planned purchases and exit silver. The same route counts and finite/repeat split come from the Phase 1 assumptions. These are expectations, not reported shopping behavior. Rank/formation shares are placeholders documented below. All modeled expenses are funded from the board envelope. A location visited before the boss may have less cash than that envelope. Nebo purchases are excluded in the new cases because there is no shop in the pursuit/ascent. The prior audit’s spending is preserved in its own comparison column.

| Scenario | Direct exit | Typical exit | Completionist exit |
|---|---:|---:|---:|
| Original Phase 1 basket | 93.62 | 74.76 | 180.32 |
| A. Current income with proposed shopping basket | 90.62 | 44.76 | 126.32 |
| B. Targeted premium with that same basket | 126.05 | 92.89 | 205.74 |
| C. Targeted premium plus L6+ growth in current content | 141.05 | 115.39 | 235.74 |

Typical modeled optional spend under A is a Small Scrip at Abraham (8), +2 weapon at Joseph (18) and +1 armor at Moses (12). This sample funds the order without extra payouts. Completionist buys a Small Scrip, +1 armor, Provision Sack and Medium Tent. Direct buys fewer goods and holds more silver than Typical. That difference reflects buying assumptions, not a recommendation to optimize for high ending cash. The mix uses roughly 5–20% lieutenant contacts, 0–10% sub-bosses and 22–50% four-foe contacts across board assumptions, with mutually exclusive risk pricing so overlaps cannot pay twice. The level-6 growth example assumes half of Joseph's eligible contacts and all of Moses/Wilderness's eligible finite contacts meet that band. No new future board outcome is represented.

Coverage and affordability must be checked **on arrival**, not just at a board’s close. Seeded paths, World Fear, rest availability and old armor condition all matter. A direct path that passes one settlement can still obtain an essential cure before the next node if stores share dependable essentials. Establish a visit-based spend distribution before increasing base silver. A completionist who has already earned gear from exploration should rationally spend less on replacements. That effect is not predicted by these fixed planning baskets.

Use [the original anonymized checkpoint evidence](../../work/EquipmentEconomyAudit/Observed_Checkpoint_Balances.csv) separately. The seven snapshots contain 0–39 silver, including 32 on the observed Wilderness file. They do not establish closing cash on a complete Nebo route. The existing logs cannot attribute all shop spend, sale or repair events. Keep scenario labels on any data shared for campaign planning.
