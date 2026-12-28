# Equipment purchases and merchant stock

## Equipment and class fit

The [biblical equipment catalogue](F_Biblical_Equipment_Catalogue.csv) gives all seven heroes both slots, all five ranks, source passages, material limitations, animation dependencies and price hypotheses. The default weapon and armor mechanic remains `GearPiece`. Slot, rank, existing trait and condition determine combat. Narrative names, armor visual and weapon variants follow the existing occupation mapping. Shields stay class abilities or visuals. No new equipment slot or random-affix table is proposed.

| Rank | Weapon level | Armor level | Draft weapon price | Draft armor price | Offer timing |
|---|---:|---:|---:|---:|---|
| +0 | 1 | 1 | Starter | Starter | Existing fallback |
| +1 | 1 | 1 | 10 | 12 | First eligible equipment service |
| +2 | 5 | 3 | 18 | 20 | Middle current or future early stages |
| +3 | 10 | 6 | 28 | 30 | Selected post-Nebo or established equipment hub |
| +4 | 15 | 10 | 40 | 42 | Select future late hub after rank access |

These are current rank ceilings confirmed in `CampaignPolish.TryOfferUpgrade`. Vendor timing is a separate story progression cap. A character can loot a qualifying rank before a reliable vendor offer. Gear loot keeps its independent 25% eligible ordinary roll and 30% eligible cache roll with random rank within the current ceiling. Limiting a merchant to one standard class-compatible offer per epoch protects the appeal of a trait drop. An optional curated trait can be evaluated later. Make it fixed and explicit when offered. The current Future Warrior shield and related variants are outside stock.

Future Warrior’s Sword and Scholar’s Wooden Staff can retain their silhouettes. Prodigal’s Linen Hand Wraps and cloak use existing materials and art variants, while the Archaeologist’s Whip and Field Coat retain reach and functions. Psalmist retains her lyre, Minister the held Bible, and Watchman the articulated construction hook and jacket. For a modern or specialized prop, use paid outfitting only if the player approves purchase of an upgrade to the same record. Give that proposal a storefront category of Work, separate from sale of ancient physical objects. Do not represent Temple hooks as a biblical account of Drubles’ construction equipment. Likewise the text from a biblical roll is not a compiled modern Bible in a settlement shop. [1 Samuel 17:38–40](https://www.biblegateway.com/passage/?search=1+Samuel+17%3A38-40&version=KJV) · [Exodus 26:32](https://www.biblegateway.com/passage/?search=Exodus+26%3A32&version=KJV) · [Luke 4:16–20](https://www.biblegateway.com/passage/?search=Luke+4%3A16-20&version=KJV)

### Transaction policy

1. Preview slot, rank, trait, health/condition, comparison with equipped piece, sell range, shelf quantity and price. A repaired item remains the same item under the same selection.
2. For a replacement, let the buyer choose Buy and Carry or Buy and Equip only when the capacity and disposition of the worn item permit it. Reuse the Equipment screen swap function so the old armor takes the vacated carry slot whenever possible. In a full shopping purchase with nowhere for the old piece, require explicit choice, as in the pending exploration gear flow. Never consume silver on a rejected swap or duplicative item.
3. Separate Equip from Sell. After equipping a carried piece, select the old equipped piece in the carried row so the player can sell it. Existing pending carry uses eight shared gear slots, with two spares of armor and older extras retained until within range. Preserve the fallback starter.
4. Check exact transaction identity, stock depletion, level gate, condition-specific prices and every source of sell credit. Duplicate offer rules should reject an identical equally good owned instance or communicate why a freshly conditioned piece is different. Avoid creating ownership restrictions that prevent equipping a legitimate older save.
5. Retain the current salvage formula as initial trial. A repaired kit should not let the player fabricate free silver by buying, repairing and reselling gear. Found gear resale remains a useful cash alternative. A fully scripted trade-in or banked credit is a later feature.

## Merchant stock

Start with **3 basic food servings, 2 Faith servings and 2 portable repair servings** in the applicable services. Optional one or two higher-tier servings and up to one tactical listing are enough for the first test. At Genesis several offerings can be intentionally absent, and after expanding the kit confirm that an early basic repair route still exists. Restock quantity is per service epoch, separate from maximum five items per carried stack. The original opening provisions and common drops make up the rest of a normal early loadout. A shop can fill multiple types without granting high-tier five-stacks in one visit.

- Essentials are dependable only at stops carrying the corresponding category. Stay with one basic recovery option and typically one alternative. Older and newer tiers coexist when the older one has clear silver efficiency, map-only or status utility. Replace a tier only if the successor covers its actual role. A later advanced entry uses both a relevant board availability gate and, for equipment only, the existing hero rank gate.
- Sell per serving and show how many uses a purchase provides. Preexisting loot packs can award multiple servings but that is not a reason to charge a single serving’s price for a five-pack. If any bundle is tested, verify its per-unit sale credit always totals less than its purchase price. Temporary charged buffs and artifact charges are distinct from stacks. Avoid buying unique relics back through an ordinary shelf loop.
- Use a stable run seed, settlement identity, stock category and epoch. Opening and closing should show identical quantities and prices. Keep the current time rhythm initially. For future persistence, save stock with the player transaction boundary or reset both on retry. Do not increment the seed when reopening the panel. Do not let a sold item instantly reappear as stock and create repeated arbitrage.
- Tools on the Scribe or Equipment shelves remain authorable stock under verified biblical anchors. Rotating candidates can be scarce without forcing the player to retry the dice for bread, water or repairs. Rare or unique treasures stay attached to adventures and optional discoveries. Book titles, relics or foods specific to the Crucifixion or later only survive under the documented legacy policy.

## Existing backpacks and camping

The separate pouch expansion proposal is closed. Pouch slots count distinct regular item types. Per-item limits count copies of a particular type, generally five. Small, Medium and Large backpacks add two, four and six regular-item stacks in the pending code, replacing the smaller pack on upgrade. The existing Provision Basket remains its own permanent pouch upgrade. Keep the pending backpack availability baseline: Small from Genesis, Medium stocked from Jacob and Large as a rare find from Moses onward. Later stock entries are settlement scenarios rather than approved changes to pack gates.

Keep the Scholar’s free level-1 small pack and extra treasure slot, the Archaeologist’s separate five stones, and current Minister Resurrection inventory contribution. Preserve Scholar-only sacrifices independently from pack purchase. Improve the value of five basic supplies through potency and tiers.

| Tier | Current recovery | Draft price | Reliable offer and rare access |
|---|---:|---:|---|
| Plain Tent | 25% HP and Faith | 8 | Available in suitable early camps. Keep existing Basic rare chance. |
| Goats’ Hair Tent | 50% | 13 | Reliable at a Moses-era or later fitting camp. Seeding a rare earlier Joseph find is optional. |
| Broad Tent | 85% | 22 | Future late optional/limited vendor. Rare find after the intended late progression stage; not guaranteed through Nebo. |

Pending code retains ordinary early tents and their current prices, so these gates are Phase 2 hypotheses. Keep current 25/50/85 percentages for first testing. Model one active camping equipment slot, and support legacy simultaneous ownership without wiping extras. If equipped and an eight-hour rest completes, a 74-HP hero obtains up to 19/37/63 HP with the three tiers, and Faith scales the same way. A Minister can restore up to 18/35/60 Faith from a 70 pool. A safe successful Large Tent therefore rivals a high-accuracy inn stay while also avoiding the 4-silver charge. The main balancing controls are the existing interruption/eligibility/landing limits, World Fear and journey time, later availability, and the cost of buying it. At 22 silver a Large Tent matches 5.5 paid inn stays before considering their actual recoveries. Compare future alternatives only if confirmed safe rest frequency makes tavern and supply spending drop materially. Preserve Camouflage as a limited rest modifier and the current protections for sacred story traversal.

Use [purchase comparisons](H_Silver_Economy.md) to keep prices and chapter gates tied to actual budget and relevance.
