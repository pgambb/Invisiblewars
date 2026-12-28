# Settlement services

## How the board works today

- The hero rolls a d6 and chooses connected paths. `BoardRun.TryStep` advances one edge and tracks `LandedExactly`, `RemainingSteps`, arrival time, patrol stops and the relevant story locks.
- Genesis through Moses call the exploration arrival handler. `BoardPrototypeController.Walk` gives applicable siege, boss and encounter interrupts priority. On a clear Inn space the walk pauses on arrival even if dice movement remains. It stores the rest of the planned route. Before choosing a service, Pass through calls `EdenMap.PassEdenStop` and resumes the remaining route. Choosing Provisions, Equipment, Armor Repair or Rest ends the roll, even if the player leaves without a purchase. Exact landing has no remaining movement. Leaving after choosing a service offers a fresh roll.
- On explored on-board inns, the player may take the existing eligible paid rest. Starting a stay forfeits remaining movement, and a successful stay spends 4 silver, advances eight game hours, and begins a 24-hour check-in limit. The usual rest has up to four eligible questions. Fish Coin can use its existing alternative path. Watch for the Exodus volley deferral and question availability. Field camping has its own route/patrol/rest system and does not substitute for this menu.
- Between boards, the existing waystation merchant is available after boards 2, 4 and 6 when there is a next board. It uses a board-seeded in-memory offer list. The on-board Sanctuary also seeds stock and replaces it on the next opening after the 24-hour stock timer. Opening and closing in the same in-memory visit keeps the list. Board initialization clears the caches. The player’s silver and inventory are checkpointed, but exact in-progress stock and paused service route are not durable transactions. Validate retry behavior with both player and stock state considered together.
- Wilderness uses its pursuit and Nebo ascent flow. Do not introduce a service pause into the race, a mandatory last-camp story step, or the protected Red Sea sequence.

Source paths include [BoardRun](../../Invisible%20Wars/Assets/Scripts/Rules/BoardRun.cs), [walk and encounter order](../../Invisible%20Wars/Assets/Scripts/Presentation/BoardPrototypeController.cs), [rest and route resume](../../Invisible%20Wars/Assets/Scripts/Presentation/EdenMap.cs) and [merchant entry and stock](../../Invisible%20Wars/Assets/Scripts/Presentation/WaystationMerchant.cs).

## Access options

| Option | Effect | Recommendation |
|---|---|---|
| Exact landing only | Increases variance in reaching supplies. The player may need extra movement loops. Changes six boards that currently prompt on passage. | Useful sensitivity test in the model for availability only. Avoid imposing this requirement in Phase 2. |
| Optional stop during pass-through with a new rule | Could make a full rest or commercial detour consume a step, shorten the roll or require a confirmation. Changes risk and timing near patrols and story locks. | Defer any rule change. Compare just the selection UI with current pause/resume. |
| Current triggers, clearer services | At the existing stop, show one service menu. Pass through keeps the route. Selecting any service ends the roll. A pending Moses volley is resolved through its existing voluntary-stop handling before entering a service. | Implemented for 2A. Test exact landing, passing through and leaving after choosing service. |

## Services and chapter treatment

| Public label | Use | Period guidance |
|---|---|---|
| Rest / Camp Host | Existing 8-hour rest and quiz, Fish Coin, current free waystation behavior where appropriate | Genesis 18:4–5 supports hospitality and provision rather than a commercial inn sign in Eden. A formal inn can fit later context, as in Luke 10:34–35. |
| Provisions | Ordinary bread, water, regional food | Genesis 42:1–3 supports grain purchase. Stock generic or context-appropriate goods at camps. Leave Jacob and Esau's unique meal scene, Joseph's ration context and Elijah's narrative supplies distinct. |
| Medicines / Ointment Seller | Balm or verified topical remedy with one legal status target | Genesis 37:25 supports caravan balm. Exodus 30:25 names the art of the apothecary in making sacred oil. That supports the term historically without making sacred oil ordinary retail. |
| Equipment and Repairs / Smith | Show condition, quote and fully repair one piece, equip carried, sell or buy one matched gear offer | Genesis 4:22 attests iron/brass workmanship. 1 Samuel 13:19–22 describes a scarcity of smiths and arms. Place benches where the setting allows, and omit a fully stocked smith on early or restricted routes. |
| Writing Supplies / Scribe | Optional timed or choice assistance when the corresponding item and handler exist | Jeremiah 36:26 names a scribe. Luke 1:63 attests a writing table. Limit formal Scribe storefronts to fitting stops and later stages. |
| Tents and Carrying Goods | One relevant tent or pack tier and support for camp preparation | Genesis 4:20 and 12:8 support tents and tent dwellers. Acts 18:3 attests tentmaking terminology in a later setting outside the finale. A camp supplier role can use the earlier attested materials. |
| Inventory and Equipment | Access existing carried item and equipment screens where useful | Use current inventory and equipment management and support Arrange UI throughout the service interface. |
| Sanctuary / Existing Altar | Existing capabilities when the location actually has them | The player-built altar remains its own system. An existing sacred action can keep its existing entry. A generic settlement does not create a new altar action, prayer system or historical church. |
| Vault | Compatibility boundary only | Release 102 exposes paid storage. Pending work retires it at the user’s direction. Keep it out of the settlement pilot and keep legacy records readable. |

For direct KJV passages see [Genesis 18:4–5](https://www.biblegateway.com/passage/?search=Genesis+18%3A4-5&version=KJV), [Genesis 42:1–3](https://www.biblegateway.com/passage/?search=Genesis+42%3A1-3&version=KJV), [Genesis 37:25](https://www.biblegateway.com/passage/?search=Genesis+37%3A25&version=KJV), [Exodus 30:25](https://www.biblegateway.com/passage/?search=Exodus+30%3A25&version=KJV), [1 Samuel 13:19–22](https://www.biblegateway.com/passage/?search=1+Samuel+13%3A19-22&version=KJV), [Luke 1:63](https://www.biblegateway.com/passage/?search=Luke+1%3A63&version=KJV) and [Acts 18:3](https://www.biblegateway.com/passage/?search=Acts+18%3A3&version=KJV).

## Menu and art brief

Use one existing board node and one player-facing landmark icon. At first, use the existing Sanctuary layout as the settlement entry and present only enabled service buttons. In an equipment service use a single existing Merchant window structure for Buy, Sell and Repair. Offer Equip under carried-item detail where valid. In Repair, show a full quote and ask for one confirmation for the selected piece. Show selected object, silver, price, remaining stock, brief use effect, carrying space and evidence of any prerequisite. Show Pass through while moves remain and the player has not chosen a service. Show Leave once the roll has ended. Use the established parchment, ink heading and ribbon controls in the live panel and its Arrange UI preview.

Use the [stock progression sheet](G_Merchant_Stock_Progression.csv) for active roles. A rural shelter or small work camp is enough for Genesis and Noah. Abraham’s traveller shelter and Jacob’s caravan should read differently from later Egyptian provision/repair services. Keep the pre-crossing Moses camp distinct from the Red Sea. Jerusalem can eventually offer a town market when authored. A settlement art change is optional after the service pilot. Keep the illustrated adventure style, game camera, discovery state, readable landing markers, HUD, Arrange UI and the current connection lengths. Never move a node or add a new branch just to show a vendor. No new art is part of this planning output.

### Verification dependencies

Cover a clean pass-through with steps left, exact landing, closing during a planned branch, menu cancel, depleted stock on revisit, a reset with a single coherent stock/player checkpoint, leaving without pay, failed rest quiz, paused volley, unresolved story event, and an enemy or altar siege taking precedence over a service. Check mouse, keyboard/controller, reduced motion and Arrange UI in the existing layouts. A populated camp view can be authored later without changing the dice costs or the hidden encounter rules.
