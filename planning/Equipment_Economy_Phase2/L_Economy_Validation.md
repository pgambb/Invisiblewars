# Phase 2D economy validation

## What the game records

Campaign combat logging now records the silver balance at board entry, reward claim and departure. Each successful purchase, sale, repair, paid inn stay, repeatable runner reward, patrol or regular contact reward, duplicate conversion and chapter clear records the balance before and after. Companion damage and formation size do not create additional payouts. Patrol entries describe contacts flagged as patrols, which can include enemies promoted into patrol duty. Merchant openings record current stock, the restock deadline and available silver. Camp and inn entries record actual HP and Faith changes. Combat records armor durability spent.

The wallet review checks that each new transaction starts at the previous balance, that its stated delta matches the change, and that the end balance matches the recorded wallet. An incomplete run or logging interruption is counted as a partial record. Observed exports omit save IDs, question text and player names. The existing logging toggle applies to these events.

Payouts remain 1 silver for level 1–2, 2 for level 3+, and 4 for a board clear. The current settlement fee is 1 silver per 2 missing durability rounded up. The fee for a successful paid inn stay remains 4.

## Observed campaign evidence

The pre-instrumentation local combat logs contain 84 board starts, 380 post-victory events, 16 boss-defeated events, 8 inn-finish events and 17 recorded item uses. They provide historical activity counts. Their wallet records do not support reconciling actual spending across a board. The first local export has zero full real-play wallet records with the new events. Editor fixtures are kept out of that export. The Unity settlement fixture records four item purchases, one gear sale and one repair. The reviewer reconciles all six receipts from an opening balance of 30 to 14 silver, with zero discrepancies. The fixture also checks that the shelf stays empty until the restock boundary and that failed or stale transactions leave the wallet alone. [Unity receipt verification](../../work/EconomyPhase2D_Receipts.log).

[Historical log coverage](../../work/EconomyPhase2D/observed_log_coverage.csv) and [observed wallet records](../../work/EconomyPhase2D/observed_wallets.csv).

## Projected visit affordability

The projection uses the previous route contact counts and low-level contact estimates, current stock at seed 1, current prices and the current seven-board scope. It tests one hypothetical visit at 25% and at 75% of non-boss income for each route and hero. The boss reward is credited after the visit. These timing scenarios do not establish a real merchant location or exact encounter order. Wilderness has no modeled shop. Repeat contacts use the 2-silver band in this comparison. Recovery purchases use explicit hero profiles, and the previous repair-spend scenario is treated as one full-repair quote per visit. The optional baskets include the Genesis Future Warrior armor offer, backpacks and a Medium tent where available. These assumptions make visits comparable without estimating the player's actual inventory, resource consumption or silver earned from sales.

| Route | Early visit end balance across three heroes | Late visit end balance across three heroes |
|---|---:|---:|
| Direct | 94.62 | 94.62 |
| Typical | 68.76–82.76 | 62.76–76.76 |
| Completionist | 183.32–197.32 | 175.32–191.32 |

The Direct basket assumes little spending, including zero optional upgrades. In the Future Warrior's Typical Genesis scenario, the visit budget grows from 3.32 silver to 9.95. The early visit funds a 2-silver repair. The later visit funds repair, rest and bread, with the 12-silver armor offer still out of reach. Across the modeled routes, six of 54 early visits and two of 54 late visits have planned purchases that cash cannot cover. Preserve existing income while evaluating the timing and usefulness of services with live transaction data. Current campaign measurements and hypothetical future campaign expansion should remain separate.

[All 126 projected board rows](../../work/EconomyPhase2D/projected_visits.csv) and [runtime prices and stock](../../work/EconomyPhase2D/rules.tsv).

## Reproduce locally

Run `InvisibleWars.Editor.SanctuaryQA.EconomyValidation` in Unity batch mode to export the runtime inputs and check the shop, purchases, repair and restock. Then run `python -B tools/review_campaign_economy.py` from the workspace. The script reads local combat logs and writes the observed and projected CSVs to `work/EconomyPhase2D`. Pass `--logs` to read another play-log directory.
