# Sanctuary, items and Genesis balance

| Flow | Code | Verification |
| --- | --- | --- |
| Inn visit, rest, merchant, vault, repair | EdenMap, WaystationMerchant | Revisit without resting, preserve path and timed stock |
| Items and equipment | PouchWindow, CharacterWindow, HeroGear | Compare, drag, click, controller, no combat swaps |
| Drops, purchase, vault, checkpoint | TreasureInventory, CampaignLoot, CampaignPolish, BoardClearRewards | Five per ordinary type, unique treasure across storage, silver only |
| Attack cost and exceptions | TriviaBattle, TabletopCombat, BoardEffects | Heal, cure, cancel, timers, forced defense |
| Campaign logs and Construct | GenesisCombatLog, ConstructProcReplay | Compare depleted and prepared heroes at levels 3 and 4 |

- [x] Implement inventory and battle rules
- [x] Connect sanctuary and character navigation
- [x] Record combat context and run isolated Construct checks
- [ ] Review in player with mouse and controller

Temporary soak items remain a future design option.

- [x] Remove Minister Light Shield cost and loss predictions from reaction tiers and help. Actual payment still resolves at impact.
- [x] Diagnose the Minister shortage, expand Genesis, label same-tier fallback and validate exhausted pools across reloads and Noah.

## Playtest settings

- Shopping, vault access and repairs are separate from resting. Leave continues the interrupted path. Stock refreshes 1,440 board minutes after stocking. The inn stocks three Oil and Wine at four silver each, Lamp Oil, Healing Herbs, a repair kit, Cake and Water and a rotating treasure if unowned. Vault transfers retain the two-silver board rental.
- Normal items can occupy up to five units per type. Existing slot limits and starting charges remain. The sling has up to five shots in a single artifact. Held or vaulted treasure rolls pay sell value without a reveal. Loading a legacy checkpoint normalizes excess stock and credits silver in memory.
- Items opens the pouch with character and equipment access. The carried parcel swaps with the matching equipped slot on a click or drop outside combat. Weapons have no durability. Each point absorbed costs one armor HP. The shop repairs two for one silver.
- In tabletop battles use combat supplies before committing to an attack. After a successful use the enemy acts next unless stunned. Lamp Oil, Elijah's Girdle and Scribe's Bookmark are question aids. Automatic saves from lethal hits and reactions retain their own triggers.
- CampaignCombat logs in PlaytestLogs include remaining ordinary enemies, armor HP, battle state, choices, HP change and aid. Toggle logging in the menu.

## Construct comparison

Run Unity with `-executeMethod InvisibleWars.Editor.SanctuaryQA.Run` for the isolated UI, combat and simulation checks. The Construct picker includes Oil and Wine stacks of two through five by cycling backward from None. [Raw results](Construct_Sanctuary.tsv) cover 1,000 matched seeds per row.

| Prodigal Son versus Fallen Angel | No supplies | Three Oil and Wine |
| --- | ---: | ---: |
| Level 3 prepared, saved answer profile | 9.2% | 32.2% |
| Level 4 prepared, saved answer profile | 19.2% | 40.6% |
| Level 3 prepared, Hard correct | 0.4% | 7.1% |
| Level 4 prepared, Hard correct | 1.0% | 10.7% |
| Half health, 1 Faith, broken armor, either level and policy | 0% | 0% |

Prepared means full HP, full base Faith and eight armor HP. Both use starting gear, World Fear 3, a level 5 boss, ordinary attacks, Shield Bearer when possible, attack aid accepted and healing at half HP or less. The simulation samples attack and defense separately from [the saved profile](Construct_Answer_Profile.tsv), or answers Hard correctly with a legal fallback when locked. It does not exhaust question decks, model movement, or replay a specific player's choices. Different tier distributions and critical hits matter. No enemy or class stat tuning was applied.

The isolated editor suite exercises shop stock, vault filtering, duplicate silver, slot compatibility, drag and click, combat locking, paid repair, legacy stacks, item timing, timer aid and existing tabletop and layout checks. Live mouse and gamepad review remains.

## Minister question shortage

The December 19 Minister run showed 82 distinct prompts. Combat had used all 13 Hard and 51 Very Hard regular Genesis cards. The remaining True/False cards require special mechanics. Four inn questions were separate.

Added 48 four-choice cards on [Genesis 1 through 5, KJV](https://www.biblegateway.com/passage/?search=Genesis+1-5&version=KJV). The Genesis bank now holds 144 cards, including four special True/False questions. Regular combat has 18 Easy, 18 Medium, 37 Hard and 67 Very Hard before history filtering.

The player approved Bible-wide fallback on December 19. The combat picker selects current board, then earlier boards, then Bible-wide Fallback Questions at the chosen tier. A fresh local verse takes priority over an outside multiple-choice question. Item, inn, Veil, crossing and trial pools keep their existing eligibility rules. Fallback shows a Bible-wide heading and appears separately in the coverage report. Exhaustion never recycles a used prompt.

Unity check `InvisibleWars.QuestionHistoryQA.CheckBattleReserve` uses an optional ID-only fixture at `work/sanctuary-tier-ids.txt` and otherwise simulates the exhausted previous Genesis bank. With the Minister's 82 recorded IDs, 24 Hard and 16 Very Hard local questions remained followed by 57 and 83 Bible-wide cards respectively. Noah drew its own 37 Hard and 14 Very Hard before either earlier or fallback cards. The test recreates decks every ten draws and checks for zero at exhaustion. [Bank audit](Question_Bank_Audit.md) and isolated history persistence checks passed.
