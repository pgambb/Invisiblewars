# World Idol UI reproduction save

The normal save format is a chapter-start checkpoint. Build 69 does not serialize live idol state, so editing its JSON cannot produce an already-active idol. The first preparation only backed up a save; it did not install an activated copy.

Build 70 adds an optional `idolPlaytest` boolean. It defaults to false, is carried through the shared checkpoint loader only for Genesis, and is not propagated into later chapters. A marked copy raises one existing patrol as the idol bearer, places it next to Start, initializes the ordinary gray map material and idol music, and keeps the regular encounter/UI paths for reproduction. No balance or UI fix is bundled with this setup.

Use the separately installed **Scholar - Idol UI Test** entry in Load Game with build 70 or later. The original Scholar checkpoint remains unchanged. The test entry preserves its health, Faith, equipment, inventory, score and question history. Each reload recreates the test at board start with the idol raised.

Expected immediately after loading: gray board, visible idol bearer near Start, idol music, and the `Idol bearer` map status. Inspect normal encounters while the idol is standing, and the Idol Bearer encounter itself. The Spirit of the Grove remains available through the normal boss approach while the idol stands.

Graphics verification: `InvisibleWars.Editor.CombatVisualReview.IdolSaveDemo` checks the staged JSON through the same checkpoint-to-entry conversion used by Load Game, active state, gray material, music activation, bearer encounter, repeated initialization, and isolation from normal saves and non-Genesis chapters. Screenshots are written under `work/balance-v2/visual-review/idol-save-*`. The fixture uses an isolated graphics harness and does not load or alter a player's original save.
