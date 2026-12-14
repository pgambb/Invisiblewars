# Item Drop Rates and Loot Balance

> **Current planning status.** Vouchers, silver, board-clear payouts and many named artifacts are already implemented. Open decisions include the four additional single-use items, optional merchant gear pricing, and testing the combined economy. [Outstanding work](README.md)

A drop is an item offer. The hero may pass, and a full pouch can require replacing an entire stack. All sources respect the three-item-type pouch and individual stack limits.

## Class bases

| Class | Combat loot base | Field search base |
| --- | ---: | ---: |
| Future Warrior (Knight) | 15% | 5% |
| Archaeologist | 20% | 11% |
| Bible Scholar | 18% | 9% |
| Minister | 17% | 7% |

## Combat vouchers and score

Each victory adds its voucher in percentage points before the game rolls for an item. A miss carries those points to the next victory. A successful roll offers one weighted enemy item and resets the combat chance to the hero's class base, including when the player passes on the item. Chance caps at 100%. Silver and score are independent of the roll. Safe Passage grants no victory reward.

| Victory | Voucher increase | Bonus score | Silver |
| --- | ---: | ---: | ---: |
| Level 1 | +5 | 50 | 1 |
| Level 2 | +9 | 100 | 1 |
| Level 3 | +14 | 175 | 2 |
| Level 4 | +23 | 250 | 2 |
| Boss | +30 | Existing chapter reward | 4 |

For example, a Future Warrior rolls at 20% after a level 1 victory. If the roll misses, a level 2 victory rolls at 29%. A successful roll resets the chance to 15%. A gear upgrade has an independent 25% chance after an eligible regular victory.

Against only level 1 enemies, the expected time to the next offer is about 3.4 wins for the Future Warrior and 3.0 for the Archaeologist. Against only level 4 enemies, the Future Warrior averages about 1.9 wins. These estimates assume a fresh meter and count offers regardless of whether the player keeps the item.

## Chests, searches and Summon Treasure

- Opening a treasure chest or cache guarantees one random item from the chest or cache column. An eligible hero can also get a gear upgrade on a separate 30% roll.
- Searching an empty space costs 4 Faith and retains the existing one-search-per-space and world Fear rules. Each eligible attempt adds 1d8 percentage points to the separate search chance, then rolls once using that new chance. A miss carries forward. A successful roll offers a weighted search item and resets search to the hero's class base, including if the offer is declined. Chance caps at 100%.
- A successful Summon Treasure uses the chest or cache table.
- Combat and search voucher balances carry to the next board and are stored at board-start checkpoints with silver. Chest, cache and Summon Treasure draws do not change either voucher balance.

## Waystation merchant and silver economy

**Current playtest.** Silver is awarded automatically on victory, regardless of the item roll. Level 1–2 enemies award 1 silver, level 3–4 enemies award 2, and bosses award 4. Silver carries between boards through board-start checkpoints.

Select **Visit Merchant** at the Waystation after defeating the Cinder Herald and finishing Noah's closing story, before traveling to Abraham. The merchant is scheduled after every even-numbered board with a following chapter. Jacob currently ends the campaign, so the second visit will become available when board 5 is added.

Each visit stocks 1–2 distinct treasures from Safe Passage, Traveler's Cloak and Camping Gear, plus 4–6 distinct consumables from the other items below. Browsing, selling or reopening the shop does not reroll stock. Buying removes that listing for the visit. Purchases require room in the pouch or the item's stack. Sales are per copy and pay half the buy price, rounded down.

| Items | Buy per copy | Sell per copy |
| --- | ---: | ---: |
| Bronze Serpent Token, Jordan Memorial Stone, Manna Jar, David's Smooth Stone, Hedge of Protection, Lamp Oil, Camouflage, Scribe's Bookmark | 3 | 1 |
| Samaritan's Oil and Wine, Scroll of Healing, Cake and Cruse of Water | 4 | 2 |
| Traveler's Cloak, Camping Gear | 8 | 4 |
| Safe Passage | 9 | 4 |

Weapon and armor upgrades currently come from eligible victories and caches. They apply directly to the hero's equipment and cannot be bought or sold at the merchant.

### Equipment pricing proposal for review

Keep silver and the fixed victory payouts for the next playtest. If recovery supplies and scarce stock leave players with enough spare silver, test a **16-silver +1 weapon or armor upgrade** as an optional merchant service. It would use the same odd-level eligibility and allowance as a found upgrade. Keep applied bonuses permanent and give them no resale value. If separately equippable gear is introduced later, price and resale can be set for those individual items.

## Item weights

These weights apply after a source awards an item. An item with a 10% enemy weight has a 3.8% chance of being offered on a Future Warrior's first level 4 victory after a reset (38% × 10%). Reusable and specialized items can be more common at a cache.


| Item | Rarity | Enemy item | Chest or cache item | Search item |
| --- | --- | ---: | ---: | ---: |
| Bronze Serpent Token | Uncommon, poison cure | 0% | 8% | 5% |
| Jordan Memorial Stone | Uncommon, deception cure | 0% | 8% | 5% |
| Samaritan's Oil and Wine | Common, immediate recovery | 10% | 9% | 13% |
| Manna Jar | Common, Faith recovery | 10% | 8% | 11% |
| David's Smooth Stone | Uncommon, attack bonus | 8% | 7% | 8% |
| Scroll of Healing | Common, trivia recovery | 16% | 8% | 13% |
| Hedge of Protection | Common, defense | 14% | 8% | 11% |
| Safe Passage | Rare, skips a fight | 4% | 6% | 3% |
| Lamp Oil | Common, timer aid | 8% | 8% | 7% |
| Traveler's Cloak | Uncommon, reusable cure | 4% | 8% | 3% |
| Camping Gear | Uncommon, reusable recovery | 0% | 9% | 4% |
| Camouflage | Common, field consumable | 12% | 4% | 6% |
| Cake and Cruse of Water | Common, HP and Faith recovery | 8% | 5% | 6% |
| Scribe's Bookmark | Uncommon, answer aid | 6% | 4% | 5% |
| **Total** | | **100%** | **100%** | **100%** |

## New consumable effects

- **Cake and Cruse of Water** restores 1d4 HP and 2 Faith before rolling on the board, up to both caps. The provisions are inspired by Elijah's journey. [1 Kings 19:5–8](https://www.biblegateway.com/passage/?search=1%20Kings%2019%3A5-8&version=KJV)
- **Scribe's Bookmark** arms an effect that removes one wrong answer from the next battle question. At least two answers remain visible.

## Additional single-use items for review

| Proposed item | Rarity | Effect |
| --- | --- | --- |

| **Damp Cloth** | Uncommon | Extinguish **Burning** immediately, without spending Faith. Make it available when Burning is present. |
| **Bundle of Incense** | Uncommon | Use on the board before a roll to reduce **world Fear by 2**, down to zero. It does not drain a particular enemy's local Fear. |
| **Reinforced Shield Strap** | Rare | Absorb up to **2 HP from the next damaging hit**. Available to every occupation as a consumable. Decide how it combines with Hedge of Protection before adding it. |
| **Traveler's Token** | Rare | Offer one reroll of a movement result before committing it. The second result stands. Advance patrols and add world Fear once, when the final roll is committed. |

## Playtest checks

Compare item offers and accepts, the length of dry streaks by class and enemy level, supplies used before bosses, and the scores earned on short and long routes. The initial voucher values and weights are subject to playtest tuning.

## Board-clear rewards for avoiding combat

After defeating the boss, award **40, 80, 140, or 200 score** for each untouched regular enemy at levels 1–4. Process the boss reward first, then eligible enemies in a stable board order. Add the usual combat voucher before each roll, reset to the class base each time an item is offered, and carry the final balance forward. Search vouchers are independent. A successful drop from a stronger regular enemy has better item rarity odds relative to that board. This applies to combat and board-clear offers. [Score and loot by enemy level](Enemy_Spawns.md#proposed-score-and-loot-by-enemy-level)

Count each original NPC once, including those that become patrols. Passing a stationary enemy leaves it untouched. Exclude enemies already fought or defeated. Count every untouched regular enemy on the board, including those on unvisited branches. An enemy bypassed by Safe Passage, the Fishing Net, Running Shoes, or Cloaked Armor qualifies if never fought. Enemies removed by Moses’ Rod or David’s Sling are rewarded immediately and excluded from the board-clear payout. For the first pass, keep silver, gear rolls and level-based victory points for actual wins.

Show a board-clear summary with total score and all item offers. Combine duplicate offers up to stack limits. If capacity is exceeded, show held and newly found items together so players can choose what to keep. Confirm the whole award once before entering the next board. Save the resulting points, inventory, and voucher progress at the next board-start checkpoint.

An untouched enemy pays 80% of its victory bonus. Fights can also award trivia score, silver, and gear chances. Compare fast, mixed, and combat-heavy routes during playtesting.

## Separate treasure capacity

The hero starts with **three unique normal item types plus two distinct treasures**. The Provision Basket can permanently raise the normal-item limit to five once per campaign. Treasures have their own slots. Class weapon and armor upgrades keep their existing gear slots. Show both counts in the pouch and group both types in the board-clear reward picker. Leave duplicate treasures behind by default unless a treasure explicitly supports extra charges.

Classify items independently of rarity and source. Finding an item in a chest does not make it a treasure. Decide which existing items move into treasure slots and whether those treasures can be sold. Assign weights after reviewing the new effects and limits.

## Board Fear playtest tuning

The 39 new treasure designs use a separate weighted-table entry for testing.
After an item is awarded, use the new pool on 20% of cache draws and 13%
of enemy or search draws. The individual new entries have equal weight
within this pool for the initial playtest. The existing weights govern the
other draws. Combat and search voucher success odds are unchanged. The Waystation still offers its
existing pool while prices and rarity for the new items are evaluated.

## Treasures in the Board Fear playtest

The Scripture column records the source or inspiration. The item rules and weights are being tested. Review notes identify tuning decisions such as reuse limits and merchant availability.


### Weapons and powerful artifacts

| Treasure | Scripture connection | Proposed effect | Faith cost | Use and limits |
| --- | --- | --- | --- | --- |
| Moses’ Rod | Used when striking the rock for water; raised over the sea — Exodus 17:5–6; 14:16 | Make a Way washes away regular enemies within the hero's rolled walking distance. | 8 | Use on the board. Removed enemies grant item voucher rolls and no removal score. Route selection, reuse and interaction with the board-clear payout need confirmation. |
| Aaron’s Serpent Rod | Aaron’s rod became a serpent and swallowed the magicians’ rods — Exodus 7:10–12 | Weaken the encounter enemy before battle for 1d6 plus hero level damage. | 6 | Offer on landing on an enemy space, before combat. Whether this can defeat the enemy outright is open. |
| Aaron’s Budding Rod | Produced buds, blossoms, and almonds — Numbers 17:8 | While toggled on, restore 1 HP per four spaces traveled on the board. | 4 | Reduce maximum Faith by 4 while active. Track forward steps across committed rolls. Uses the shared board effect slot for the proposed implementation. |
| The Brass Serpent | Those bitten who looked upon it lived — Numbers 21:8–9 | Remove one random active harmful status. | 4 | Offer when the player has at least 4 Faith and an eligible status. Decide whether this overlaps with the existing Bronze Serpent Token or becomes its reusable variant. |
| Samson’s Jawbone | Samson struck down a thousand men with a donkey’s jawbone — Judges 15:14–16 | Arm before rolling. Stop at the first eligible enemy and add 4 damage to the hero's first attack in that encounter. | 8 | Spend Faith only when an enemy is encountered. First-attack timing on a missed question is for review. |
| David’s Sling | David defeated Goliath with a sling and stone — 1 Samuel 17:40–50 | Select and defeat one regular enemy on the board, awarding 100 score and its usual item voucher roll. | 14 | Five uses, then remove the Sling. Cannot target bosses. Award once per NPC. |
| Goliath’s Sword | David used it after bringing Goliath down — 1 Samuel 17:51 | Cause the enemy to bleed for 1 unblockable HP after each of the next four questions, regardless of the answer. | 10 | Use in combat. Timing and whether repeated uses stack or refresh are for review. |
| Gideon’s Trumpet and Pitcher | Trumpets, broken pitchers, and concealed lights accompanied the rout — Judges 7:16–22 | Roll 1d6 plus hero level to reduce World Fear and restore the same amount of Faith. | 14 | Reusable. Activate on the board for 14 Faith and play a trumpet call. Convert only the World Fear actually removed, up to maximum Faith. Noah’s Olive Leaf has the same conversion and is consumed on use. |
| Jericho Ram’s Horn | Priests sounded ram’s-horn trumpets before the walls fell — Joshua 6 | Move 1d6 plus hero level spaces and heal 1 HP for each enemy passed. | 10 | Use on the board. Treat this as a special movement roll, with normal route choices and mandatory stops. Eligible pass events and reuse limits are for review. |
| The Spear That Pierced Jesus | A soldier pierced Jesus’ side after His death — John 19:33–34 | While toggled on, bypass enemy Fear abilities that block damage in the current encounter. | 10 | Reduce maximum Faith by 10 while active. Turn off when combat ends. The combat power is fictional. |

#### Artifact decisions before implementation

- **Avoidance and removal.** an enemy removed by Moses’s Rod or David’s Sling pays its specified reward immediately and is excluded from the post-boss payout. An NPC merely bypassed using Safe Passage, Peter’s Net, Elijah’s Running Shoes or Cloaked Armor remains eligible if it was never fought or removed for a reward. Mandatory and boss encounters cannot be skipped or removed by these items.
- **Gideon’s Trumpet and Pitcher.** The 14-Faith Trumpet is reusable and plays a trumpet call. The 0-Faith Olive Leaf is single-use. Both convert actual World Fear removed into Faith and leave already-active Environmental Fear banes in place.
- **Suggested first-pass artifact safeguards.** Aaron’s Serpent Rod leaves at least 1 HP so the pre-battle effect weakens rather than resolves the encounter. Samson’s bonus applies to the first correct answer against the intercepted enemy. The bleed from Goliath’s Sword stays with the current enemy and does not stack. The Ram’s Horn counts as one committed movement roll for Fear and patrols and still respects mandatory stops.
- Aaron’s Budding Rod, the Brass Serpent, Samson’s Jawbone and Jericho’s trumpets have distinct visual identities for treasure cards.

### Clothing and equipment

| Treasure | Scripture connection | Proposed effect | Faith cost | Use and limits |
| --- | --- | --- | --- | --- |
| Prayer Cloth | Inspired by the handkerchiefs and aprons in Acts 19:11–12 | Remove one harmful status chosen by the player. | 4 | Use on the board or in battle while an eligible status is active. |
| Traveler’s Prayer Cloth | Fictional equipment inspired by the same account | Passively restore 1 HP for every 8 forward spaces moved, up to twice per board. | 0 | Equip as a treasure. Count forward spaces actually traveled on committed dice rolls, including partial rolls. Healing stays within max HP. |
| Elijah’s Mantle | Elijah and later Elisha struck the Jordan with it, and the waters divided — 2 Kings 2:8, 13–14 | Counter a map-specific world Fear effect before it applies. | 8 | Use on the board. Design the map Fear events first, including whether a condition carries into movement or the next encounter. |
| Elijah’s Running Shoes — inspired item | The Lord’s hand was upon Elijah; he girded his loins and ran before Ahab to Jezreel — 1 Kings 18:46 | Escape an offered encounter before it begins and move to the next empty space. | 8 | Offer from the board before entering battle. The footwear is fictional. Eligible encounters, route rules and recharge are for review. |
| Elijah’s Girdle | Elijah girded his loins before running — 1 Kings 18:46 | Add 10 seconds to a question timer. | 14 | Use in combat. Activation window and reuse limit are for review. |
| Joseph’s Coat of Many Colours | Jacob’s special gift to Joseph — Genesis 37:3 | Absorb the full HP damage from the next individual damage event, including a direct hit, Burning or Poisoned. The hero gains no Faith while the coat is active. | 14 | Toggle on to arm. The first positive damage event spends the ward and restores Faith gain. Later events resolve separately, even on the same answer. Manual cancellation and use limits are for review. |
| Jonathan’s Robe | Jonathan gave David his robe and equipment in their covenant — 1 Samuel 18:3–4 | While active, prevent harmful statuses from being applied. Reserve 6 maximum Faith while active. | 6 | Stays active on the board and across encounters until manually toggled off. Reserve 6 maximum Faith for the entire active period. Status coverage and treatment of existing conditions are for review. |
| The Seamless Coat | Jesus’ coat was woven without a seam — John 19:23–24 | Gain 10 temporary HP. | 14 | Timing, expiry, stacking and repeat use are for review. |
| Paul’s Handkerchief | God worked miracles associated with handkerchiefs and aprons brought from Paul — Acts 19:11–12 | Remove up to two harmful statuses and restore 1d6 HP, up to max HP. | 6 | Requires at least one active harmful status. With one, remove it and still heal. With none, the item cannot be used and spends no Faith. Who selects the statuses is for review. |
| Paul’s Work Apron | Also named in the same account — Acts 19:11–12 | React to a harmful status that is about to apply and prevent it. | 6 | Offer the reaction when the player holds the apron and has at least 6 Faith. Pay only if the player accepts. Review whether it works on the board and on multi-effect attacks. |
| The Hem of His Garment — inspired token | A woman touched Jesus’ garment and was healed — Mark 5:25–34 | Fully restore HP and Faith. | 0 | Consume the symbolic token on use. Activation timing is for review. |

#### Clothing balance decisions for review

- **Status tools.** Prayer Cloth is targeted cleanup at 4 Faith. The Handkerchief adds recovery, and the Work Apron reacts before a status applies. Keep the Apron focused on the harmful status. If an attack also deals direct damage, that damage would still resolve. A map Fear curse, falling fire or painful boils would be a separate fictional event design. For the Mantle, start with a warning and a chance to prevent the pending event for 8 Faith.
- **Jonathan’s Robe.** Start with immunity to newly applied harmful statuses while toggled on. Existing conditions still need a cure. The initial 6 Faith payment and 6-point reduction in maximum Faith should be displayed separately. The toggle and Faith reservation carry from board movement into and out of encounters until switched off. Decide which map Fear statuses it prevents. Broad immunity could crowd out the Cloth and Apron.
- **Joseph’s Coat and the Seamless Coat.** Keep them distinct. Joseph’s Coat absorbs one damaging event and suspends Faith gain while waiting. The Seamless Coat provides an HP buffer across multiple hits. Start both as combat effects, clear remaining temporary HP or an unused ward at fight end, and test one activation per fight with no refunds. Resolve each damage event in order. If Burning spends the ward, a separate poison tick or direct hit on that answer still applies normally. Decide whether temporary HP should stack with the Minister’s Blessed ability or the angel trial.
- **Running Shoes.** Propose once per board and ordinary encounters only. Follow the chosen legal route to the next reachable empty space. Preserve any rolled movement left after the interception and offer no skip when the route has no valid exit. Decide whether the bypass counts toward the untouched-enemy award and whether any movement to the exit is extra.
- **Girdle and inspired token.** Test adding 10 seconds to the next question before its timer starts, once per fight. Start the full HP and Faith token as a manual, one-use recovery on the board. Keep it rare enough that it stays an emergency resource.
- **Faith and item capacity.** Check the 14-Faith pieces against each occupation’s attainable Faith and sustained reservations before pricing or assigning drop weights. The current level-4 caps before any trial blessing are 11 for the Future Warrior, 14 for the Archaeologist, 17 for the Bible Scholar and 20 for the Minister. Treat these clothes and tokens as candidates for the two treasure slots. Reuse and equipment requirements stay open where the table calls them out.

### Recovery treasures and consumables

| Treasure | Scripture connection | Proposed effect | Faith cost | Use and limits |
| --- | --- | --- | --- | --- |
| Elijah’s Hearth Cake | The angel provided a cake baked on coals — 1 Kings 19:5–8 | Restore 1d4 HP per use. | 0 | Four uses. Roll separately on each use. Healing stays within maximum HP. |
| Elijah’s Cruse of Water | Water accompanied the cake — 1 Kings 19:6 | Restore 1d4 Faith per use. | 0 | Four uses. Roll separately on each use. Recovery stays within maximum Faith. |
| Bread from the Ravens | Ravens brought Elijah bread and meat — 1 Kings 17:4–6 | Restore 1d6 HP. | 0 | Single use. |
| The Widow’s Cruse of Oil | Her oil did not fail during the famine — 1 Kings 17:12–16 | Restore 1 Faith per space traveled for the rest of the current board. | 10 | Activate on the board. Remove the item when the hero moves to the next board. |
| The Widow’s Barrel of Meal | Her meal did not run out — 1 Kings 17:12–16 | Restore 1 HP per space traveled for the rest of the current board. | 10 | Activate on the board. Remove the item when the hero moves to the next board. |
| Elisha’s Pot of Oil | A widow’s oil filled borrowed vessels — 2 Kings 4:1–7 | Restore Faith to its current maximum. | 0 | Single use. Uses the game's Faith resource. |
| Manna | God provided food in the wilderness — Exodus 16 | Restore 1 HP per space traveled for the rest of the current board. Show manna falling like snow on the map while active. | 10 | Activate on the board. Remove the item on boss victory. |
| Five Loaves and Two Fishes | Jesus fed the multitude — John 6:5–13 | Restore 1 HP and 1 Faith per use. | 0 | Five uses. Apply each recovery within its own cap. |
| Waterpot of Cana | Jesus turned water into wine — John 2:1–11 | Restore Faith equal to half the hero's maximum Faith, up to the current cap. | 0 | Single use. Rounding and whether reserved Faith lowers the amount restored are for review. |
| Hezekiah’s Fig Poultice | A lump of figs was applied to his boil during his recovery — 2 Kings 20:7 | Restore 1 HP after each of the next four questions, regardless of correctness. | 0 | Single use. Heal after each resolved question, including misses and timeouts. If the fight ends before all four heals, give the surviving hero the remaining HP immediately, up to maximum HP. No effect carries into the next fight. |

#### Recovery balance decisions for review

- **Movement recovery.** The Widow’s Barrel of Meal and Manna both heal 1 HP per space. Only one board boon or bane can be active at a time. If the hero tries to activate a boon while an effect is active, name the current boon or bane and ask for confirmation that activating the boon will cancel it. On confirmation, pay the new cost and replace the current effect. Declining leaves the existing effect and Faith intact. An incoming board Fear effect that successfully applies automatically cancels the active boon and replaces it. A blocked Fear effect leaves the boon active. An ended boon does not resume when Fear expires. See [Environmental Fear](Invisible_Wars_Plan.md#environmental-fear-future-proposal). Manna keeps its falling-manna animation. Count only forward spaces actually traversed on committed dice rolls, including the portion before a patrol stops movement. Exclude resting, unused movement and forced setbacks.
- **Drop and charge balance.** Hearth Cake and Cruse of Water provide up to 16 points each across four uses, averaging 10 before caps. The 10-Faith movement effects can be stronger when used early, so keep them candidates for rare treasure drops. Bread, the charged supplies and the poultice are candidates for normal item slots. Resolve overlap with the existing combined Cake and Cruse of Water and Manna Jar before assigning weights.
- **Usage and timing.** For the first pass, offer instant supplies from the board before rolling. For the Poultice, let the hero's survival be resolved before healing. Apply the final question's heal and any remaining heals once at fight end. For example, if the hero survives and wins after two questions while the Poultice is active, the two unused heals immediately restore up to 2 more HP. For the Waterpot, use half of the effective maximum Faith rounded up as the proposed calculation. Full or partial restoration respects active Faith reservations.

### Unusual utility treasures

| Treasure | Scripture connection | Proposed effect | Faith cost | Use and limits |
| --- | --- | --- | --- | --- |
| The Floating Axe Head | Elisha caused a lost iron axe head to float — 2 Kings 6:1–7 | Recover the last consumed treasure into the slot the Axe Head occupied. | 8 | Single use. Keep the proposed once-per-board limit. Spend the Axe Head and Faith only when an eligible treasure can be returned. |
| Rahab’s Scarlet Cord | Marked the household to be spared — Joshua 2:18–21; 6:22–25 | When an attack would reduce the hero to 0 HP, restore the hero to 1 HP and keep them in the fight. | 6 | Single use. Lethal-hit reaction. Check that the hero can pay the cost when the attack resolves. |
| Gideon’s Fleece | Used in the signs Gideon requested — Judges 6:36–40 | Prevent patrols from moving on the next committed dice roll. | 4 | Reusable. Spend 4 Faith on the board before each roll you want to protect. The effect covers one committed roll. |
| The Fish’s Coin | Jesus instructed Peter to find money in a fish’s mouth — Matthew 17:24–27 | Pay for an inn stay and bypass its trivia questions. Restore up to 4 HP and 4 Faith, within their current caps. | 0 | Single use. Offer it at the inn before the quiz. Waystation eligibility is for review. |
| The Alabaster Box | Held precious ointment used to anoint Jesus — Mark 14:3–9 | Remove all active harmful statuses and any active Environmental Fear bane. Restore 1d6 HP for each effect actually removed. | 0 | Single use. Count a cleared bane once. Roll separately for each effect and cap healing at missing HP. |
| Peter’s Fishing Net | Associated with the miraculous catch — Luke 5:4–7 | Avoid an offered battle and move to the next empty space. | 0 | Single use. Offer before combat. Route and movement rules should match Elijah’s Running Shoes. |
| The Boy’s Provision Basket — inspired item | Inspired by the feeding miracle; the boy supplied the loaves and fish — John 6:9 | Add two unique normal-item slots, raising the limit from three to five. | 0 | Single use. Permanent for the rest of the campaign, once per campaign. Save the capacity increase at the next board-start checkpoint. The two treasure slots are separate. |
| Noah’s Olive Leaf | The dove returned with an olive leaf — Genesis 8:11 | Roll 1d6 and add the hero’s level. Remove up to that much World Fear and gain Faith from the conversion. | 0 | Single use. Use on the board. Proposal is to restore one Faith for each point of Fear actually removed, up to current maximum Faith. |

#### Utility balance decisions for review

- **The Floating Axe Head.** Do not recover an Axe Head or a capacity-granting Basket. Consider returning only one use of a depleted multi-charge treasure so a recovered copy cannot refill an entire stack. Do not consume the Axe Head when there is no eligible record.
- **Rahab’s Scarlet Cord.** Test a prompt after existing defenses resolve and the hit is still lethal. Decide whether lethal ongoing damage qualifies. Keep its order consistent with the Minister’s Divine Intervention so one hit cannot consume both.
- **Gideon’s Fleece and Peter’s Fishing Net.** The Fleece freezes patrol movement for one roll. It does not remove enemies already occupying spaces. For the Net, keep bosses and mandatory encounters ineligible and follow the chosen legal route to an empty space. Preserve the item if there is no eligible destination. Decide which skips count toward the untouched-enemy reward and whether travel to the empty space uses existing movement.
- **The Fish’s Coin.** Restore up to 4 HP and 4 Faith, capped independently. The Faith comes from the paid stay. Skipped questions give no answer score or other question rewards. Separately decide whether it works at Waystations and how any special rest reward applies there.
- **The Alabaster Box and Noah’s Olive Leaf.** The Box removes ordinary harmful statuses and can clear the active board bane. Count each effect once for healing. Clearing a bane leaves the board’s post-activation 5% base in place, and any canceled boon stays ended. The Olive Leaf changes the World Fear pool. Reducing that pool leaves a bane that already took hold active under the current Environmental Fear rules.
- **The Boy’s Provision Basket.** Apply the permanent increase once per campaign and reflect it in the pouch, reward picker, merchant and board-start checkpoint.

### Overlap to resolve before pricing

- Compare Prayer Cloth and Paul’s Handkerchief as one active design or give them separate effects. The active Prayer Cloth and the equipped travel version are separate treasures approved for design. Cap travel healing per board and exclude forced setbacks, unused movement and resting.
- The Brass Serpent overlaps Bronze Serpent Token. Elijah’s cake and water already appear as a combined item, and Manna Jar already restores Faith. Consider shared identities or distinct variants before adding drops.
- Give Samson’s Jawbone a proposed single-target effect for the current combat format before pricing it.
- Start with a small batch of new normal items and treasures. Review fatal-hit prevention, recovered consumables, free purchases and extra capacity together because they interact with existing costs and limits.

See [Equipment, Enemy Health, and Levels 5–10](Equipment_and_Progression.md) for encounter length and gear proposals.

## Future review of map item animations

Review each item the player can use on the board. Decide whether an animation would help the player recognize the item or understand its effect. Record which items warrant a distinct animation, which could share one, and which already give enough feedback.

For **Bread from the Ravens**, ravens could fly in and drop bread into the hero's hands as the HP recovery appears.
