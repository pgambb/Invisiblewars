# Shared combat UI - 22 December 2026

The normal encounter screenshot is the presentation authority. Both screenshots already used the same flyout widget, but different adapters supplied its entries and separate dock builders could drift in layout and opacity. The boss screenshot had only 1 Faith, so disabled 2-6 Faith skills were expected.

Both formation and chapter encounters now use `BuildCombatDock` for party/target rows, bars, colors, frame and spacing. The same flyout renderer applies deterministic skill ordering and shared Archaeologist icons. Both use the existing ActionDock Arrange UI settings. Formation controls now also refresh their placement when the canvas size changes, matching chapter behavior.

Chapter phases, boss Fear rules, immunities and special encounters remain in their rules adapters. They do not justify a different-looking menu. Existing unsupported formation abilities remain disabled with explicit reasons; learned Fault Line is visible with its chapter/boss restriction rather than disappearing. Swinging Log is not a chapter-controller ability yet; this UI work does not invent that implementation or change combat calculations.

Graphics fixture: `InvisibleWars.Editor.CombatVisualReview.CombatDockDemo`. Evidence: `work/shared-combat-dock-final.log`, `work/balance-v2/visual-review/shared-dock-formation-1280.png`, and `shared-dock-chapter-1280.png`. The common fixture uses the same hero level and full Faith to separate presentation differences from legitimate affordability restrictions.

Local source changes only; no new package, commit or push was requested in this pass.
