# Invisible Wars · Phase 2 economy design

**Planning only.** This package starts from Release 102 (`9b4fe604`), the separately pending equipment work, and the completed [inventory and silver audit](../../work/EquipmentEconomyAudit/Inventory_Equipment_and_Silver_Audit.md). Mount Nebo is board seven. The campaign ends immediately before the Crucifixion, with the intended level-15 milestone one or two boards before that finale. The total board count remains open.

## Release 113 status

- The regular settlement shop sells the basic supplies, repairs selected armor, lets players swap and sell gear, and limits stock. Water Cruse enters regular stock at Abraham. Lentil Pottage and Pilgrim’s Salve enter at Jacob. Medium Camping Gear enters at Moses. Small and Medium Backpacks have shop gates. Large Backpacks are rare drops across the developed campaign. The Genesis armor pilot remains the only gear purchase offer, priced at 12 silver for the Future Warrior.
- The relic resale pass shipped. Aaron’s Budding Rod has a valuation of 24 silver and a resale payout of 16. The regular stock policy keeps named relics in discoveries.
- The local Church of Beginnings pass brings the shared settlement services to all six between-board transitions. The service and handoff checks passed. It is awaiting a playtest package.
- The full rank and class equipment catalogue, later region stock and paid inn affordance remain open. The inn should keep its service screen visible when the player has fewer than 4 silver and offer Fish Coin when eligible. The current retirement of the Vault and individual gear ranks remain in place.
- A refreshed local log review found 31 wallet segments, of which six reconciled through the recorded exit and 25 were partial. Three segments recorded supply purchases, six recorded repairs and none recorded a gear purchase. This supports testing the current offers in real play before finalizing prices. [Observed wallet segments](../../work/CinematicReview/Economy/observed_wallets.csv)

## Approved direction and test scope

1. Use the existing Inn/Sanctuary stop as the settlement menu. Passing keeps remaining moves. Choosing a service ends the roll, and leaving offers a fresh roll. Keep rest and encounter priority. Offer services that fit each board.
2. Trial dependable biblical bread, water and other ordinary supplies. Keep Manna in special rewards or encounters and named relics in thematic discoveries. Preserve the existing Scribe’s Bookmark and Lamp Oil question aids.
3. Enable settlement equipment swapping before offering limited purchases. Quote and fully repair one selected armor piece in a single transaction. Biblical physical merchandise and services on modern class gear have separate eligibility.
4. Keep existing pouch and stack limits, with backpacks providing expansion. Trial one active tent with progression-gated availability and all owned tents preserved. The Vault stays retired.
5. Armor wear is addressed. Keep the current wear baseline for repair tests. Verify companion interception separately where chapter-boss resolution can debit armor before ally protection.
6. Keep current silver payouts and gather actual transaction and resource data. The 44.76-silver typical Nebo balance remains a planning estimate from the draft basket. Future prices and stock remain configurable as boards are added.

## Deliverables

| | Planning artifact |
|---|---|
| A | [Biblical item review](A_Biblical_Item_Review.csv) and [treasure acquisition decisions](A_Biblical_Treasure_Acquisition.csv) |
| B | [Proposed item catalogue](B_Proposed_Item_Catalogue.csv) |
| C | [Consumable progression matrix](C_Consumable_Progression.csv) and [scaling notes](C_D_Recovery_and_Armor.md) |
| D | [Armor repair comparisons](D_Armor_Repair_Comparisons.csv) and [repair proposal](C_D_Recovery_and_Armor.md#d--armor-maintenance) |
| E | [Settlement services and board movement](E_Settlement_Services.md) |
| F | [Biblical equipment catalogue](F_Biblical_Equipment_Catalogue.csv) and [equipment purchase design](F_G_Equipment_and_Stock.md) |
| G | [Merchant stock progression](G_Merchant_Stock_Progression.csv) and [stock policy](F_G_Equipment_and_Stock.md#merchant-stock) |
| H | [Silver economy proposal](H_Silver_Economy.md) and [route comparisons](H_Route_Purchasing_Power.csv) |
| I | [Economy model improvement plan](I_J_Model_and_Implementation.md#i--economy-model) |
| J | [Implementation roadmap](I_J_Model_and_Implementation.md#j--implementation-roadmap) |
| K | [Recorded decisions and remaining conditions](K_Decision_Register.md) |

## Reading the biblical review

The item review contains one line per current identifier, including 60 Release 102 items and three pending pack identifiers. The second catalogue adds five concepts for discussion. Passages were looked up against the 31,102-verse KJV text in [the project](../../Invisible%20Wars/Assets/Resources/KJV.txt), with passage-specific Bible Gateway KJV links for independent reading. A physical object can be explicit, component-supported, the physical form of a biblical idea, or fictional and unsupported as an exact object. Where Scripture establishes an object or historical narrative, the catalogue still treats the numeric recovery, timing, protection and inventory mechanics as fictional. [KJV edition information](https://www.biblegateway.com/versions/King-James-Version-KJV-Bible) · [Public-domain KJV reference edition](https://www.gutenberg.org/ebooks/30)

| Acquisition category | Source |
|---|---|
| Ordinary provisions | Appropriate settlement vendors. Bread, oil, wine and other documented supplies. |
| Equipment | Settlement purchases and treasure when class, setting and rank fit. |
| Supernatural provisions | Special rewards and encounters. Manna belongs here. |
| Named biblical relics | Discoveries tied to the story or a related optional challenge. |

Examples of decisions that matter more than a name change:

- **Pot of Manna** and **Lump of Figs** have stronger KJV anchors than their current labels. Keep the Pot a discovery because the story sets manna aside as a memorial. Add the Lump of Figs to a corresponding era’s medicines for an optional sale. [Exodus 16:32–34](https://www.biblegateway.com/passage/?search=Exodus+16%3A32-34&version=KJV) · [2 Kings 20:7](https://www.biblegateway.com/passage/?search=2+Kings+20%3A7&version=KJV)
- **Scribe’s Bookmark** has no exact support in the cited writing passages. Preserve it as a legacy discovery. A late **Writing Table** is directly attested and can be evaluated as a distinct consumable question aid. The parchment reference in 2 Timothy is after the new finale. [Luke 1:63](https://www.biblegateway.com/passage/?search=Luke+1%3A63&version=KJV) · [2 Timothy 4:13](https://www.biblegateway.com/passage/?search=2+Timothy+4%3A13&version=KJV)
- **Hedge of Protection** and **Safe Passage** remain the existing consumables. Balance changes can be evaluated through their current action and trigger systems. [Job 1:10](https://www.biblegateway.com/passage/?search=Job+1%3A10&version=KJV) · [Judges 11:19](https://www.biblegateway.com/passage/?search=Judges+11%3A19&version=KJV)
- **Paul’s relics, the Seamless Coat and the Crucifixion spear** keep their existing functionality for current owners. Review ordinary future acquisition separately from legacy availability. Historical offers and chapter rewards stop before the events that identify those relics. [Acts 19:11–12](https://www.biblegateway.com/passage/?search=Acts+19%3A11-12&version=KJV) · [John 19:23–24,34](https://www.biblegateway.com/passage/?search=John+19%3A23-24%2C34&version=KJV)
- **Small Scrip** fits the small carry upgrade. **Provision Sack** uses the grain-sack passages for the larger forms. Preserve the Scholar’s approved free small upgrade at level 1 and class-specific treasure slot. [1 Samuel 17:40](https://www.biblegateway.com/passage/?search=1+Samuel+17%3A40&version=KJV) · [Genesis 42:25–27](https://www.biblegateway.com/passage/?search=Genesis+42%3A25-27&version=KJV)

The comparisons are arithmetic and use candidate values. They contain no new battle simulations or claims of observed purchases. Sol High is sufficient for this planning phase. No gameplay files, saves, builds or original audit files were changed.
