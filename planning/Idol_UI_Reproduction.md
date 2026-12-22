# World Idol UI reproduction save

The normal save format is a chapter-start checkpoint. Build 69 does not serialize live idol state, so editing its JSON cannot produce an already-active idol. The first preparation only backed up a save; it did not install an activated copy.

Build 70 adds an optional `idolPlaytest` boolean. It defaults to false, is carried through the shared checkpoint loader only for Genesis, and is not propagated into later chapters. A marked copy raises one existing patrol as the idol bearer, places it next to Start, initializes the ordinary gray map material and idol music, and keeps the regular encounter/UI paths for reproduction. No balance or UI fix is bundled with this setup.

Use the separately installed **Scholar - Idol UI Test** entry in Load Game with build 70 or later. The original Scholar checkpoint remains unchanged. The test entry preserves its health, Faith, equipment, inventory, score and question history. Each reload recreates the test at board start with the idol raised.

Expected immediately after loading: gray board, visible idol bearer near Start, idol music, and the `Idol bearer` map status. Inspect normal encounters while the idol is standing, and the Idol Bearer encounter itself. The Spirit of the Grove remains available through the normal boss approach while the idol stands.

Graphics verification: `InvisibleWars.Editor.CombatVisualReview.IdolSaveDemo` checks the staged JSON through the same checkpoint-to-entry conversion used by Load Game, active state, gray material, music activation, bearer encounter, repeated initialization, and isolation from normal saves and non-Genesis chapters. Screenshots are written under `work/balance-v2/visual-review/idol-save-*`. The fixture uses an isolated graphics harness and does not load or alter a player's original save.

## Follow-up playtest findings (22 December)

The UI report was narrowed to a thief encounter on **Abraham's board while the idol was active**, during ordinary or unnatural darkness. The verified reproduction used Genesis. An attempted Abraham fixture could not initialize its larger board from the Genesis test scene; it does not establish an in-game fault. **Investigation paused at the user's request pending a screenshot if it recurs.** `CombatVisualReview.NightThiefDemo` follows the opening theft question into the real chapter controller and checks both night states in Genesis. Its initial run reached the current compact command dock in both cases; the reported UI fault remains unconfirmed. This fixture preserves the theft rules and does not change player saves.

The Scholar test log `CampaignCombat-20261222-170809-70003d5c04fd466eab8afbeb5296f545.tsv` records Elior's Idol Bearer strikes for 2, 4 and 2 HP; the final strike kills the bearer. Presentation was misleading: his stationary strike played after the target's defeat/transformation, and chapter victory lacked his departure. The source fix moves his roll/contact ahead of defeat, stages his resolved HP loss at contact, labels hit/block/miss separately, and uses the existing beam-out after the encounter. Dice thresholds and damage calculations remain unchanged.

`CombatVisualReview.GuardianIdolDemo` exercises staged hit, miss, blocked and lethal guardian presentations against the idol reproduction encounter. The fixture also checks that a resolved roll cannot replay and that the departed guardian remains hidden. `TriviaBattle.CampaignEscortQA` includes guardian hit/miss damage bookkeeping and no follow-up against an already defeated enemy.

Verification: Unity 6000.3.30f1 CampaignEscortQA passed (`work/guardian-escort-qa.log`). The guardian graphics checks passed with visible staff contact, hit/miss/block feedback, transformation ordering, persistent departure and no replay (`work/guardian-idol-final.log`). The isolated guardian run completed successfully after the unfinished Abraham fixture was removed. No new player build has been packaged for this fix.
