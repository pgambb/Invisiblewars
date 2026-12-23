# Shared combat UI - 22 December 2026

The normal encounter screenshot is the presentation authority. Both screenshots already used the same flyout widget, but different adapters supplied its entries and separate dock builders could drift in layout and opacity. The boss screenshot had only 1 Faith, so disabled 2-6 Faith skills were expected.

Both formation and chapter encounters now use `BuildCombatDock` for party/target rows, bars, colors, frame and spacing. The same flyout renderer applies deterministic skill ordering and shared Archaeologist icons. Both use the existing ActionDock Arrange UI settings. Formation controls now also refresh their placement when the canvas size changes, matching chapter behavior.

Chapter phases, boss Fear rules, immunities and special encounters remain in their rules adapters. They do not justify a different-looking menu. Existing unsupported formation abilities remain disabled with explicit reasons; learned Fault Line is visible with its chapter/boss restriction rather than disappearing. Swinging Log is not a chapter-controller ability yet; this UI work does not invent that implementation or change combat calculations.

Graphics fixture: `InvisibleWars.Editor.CombatVisualReview.CombatDockDemo`. Evidence: `work/shared-combat-dock-final.log`, `work/balance-v2/visual-review/shared-dock-formation-1280.png`, and `shared-dock-chapter-1280.png`. The common fixture uses the same hero level and full Faith to separate presentation differences from legitimate affordability restrictions.

Local source changes only; no new package, commit or push was requested in this pass.


## Night Pilferer overflow follow-up

Peter supplied the recurring screenshot after build 75. The chapter adapter was already using the shared dock, but its reused difficulty buttons still had native layout groups and minimum heights. Non-boss encounters selected the old 176-unit minimum, while the dock row only had 38% of a 174-unit panel available. The smaller scaled row did not constrain those children, so buttons extended below the panel and screen.

The compact chapter adapter now explicitly owns the tier rectangles, uses the normal formation cell proportions and 23-point maximum label size, and disables native row/button layout groups while compact. It restores native layout ownership when leaving the dock. Lock overlays and explanations remain within each cell; Arrange UI size and position settings are preserved.

Chapter and formation skill lists now share the explicit Warrior mappings: Cleave, Double Strike, Driving Strike and both Sword of Truth ranks use the existing weapon icon; Lay on Hands uses the existing healing icon. No costs, availability, probabilities or combat calculations change.

Regression entry: `InvisibleWars.Editor.CombatVisualReview.NightThiefDemo`. The fixture covers natural/unnatural darkness on Genesis, Noah and Abraham, 1280?720/1920?1080/2560?1440 captures, locked Easy/Medium tiers, Arrange UI sizes -4/0/+10 and restored layout ownership. It uses isolated questions/saves and does not change the player's settings. This correction is local and not included in build 75.

Final graphics regression passed in `work/night-thief-dock-verified.log` using Unity 6000.3.30f1. All six chapter/darkness combinations passed; controls stayed inside the normal dock at all three capture resolutions and Arrange size extremes. Corrected examples: `work/balance-v2/visual-review/thief-Noah-night-skills-1280.png` and `thief-Abraham-locked-commands-1280.png`. Locked headings show the tier name while retaining the full forecast text for restoration; the chains and reason retain their own space.

### Abraham boss overflow and legacy sizing audit ? 22 December 2026

The False Witness screenshot also showed horizontal difficulty overflow. Audited all NativeButton call sites, nativeTiers/nativeCommands ownership, RefreshCommandSizing, and Arrange frame refreshes. Chapter attacks and reactions share ChapterDock; the legacy 176-unit tiers and boss-only height overrides must not drive the compact cells. The local PlaceChapterTiers correction already covers this boss, rather than adding an enemy-specific patch. Other NativeButton consumers are question tools, aid confirmations, outcome actions, and the full native fallback for special trials/quiz; they retain their content-fitting layouts.

Extended NightThiefCheck with a level-7 Future Warrior Abraham boss, low HP/Faith, disabled tiers, skills and Arrange sizes -4/0/+10. Added exact difficulty width checks alongside height and containment checks. Unity 6000.3.30f1 graphics verification passed at 1280x720, 1920x1080 and 2560x1440: work/abraham-boss-dock-verified.log. Inspected thief-Abraham-boss-size-0-2560.png: all four difficulty buttons are visible and equally sized. This is local work, not included in build 75.
`nRemaining native layout verification passed: work/legacy-layout-audit-final.log (16:9, 4:3 and ultrawide; dense reaction controls, long labels, HUD containment and button overlap). Updated NativeBattleLayoutQA to stop referencing the removed tabletopDiscernment field. No save data was accessed by this isolated fixture.
