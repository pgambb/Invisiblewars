# Combat interface direction, 26 December 2026

Peter's Minister battlefield mockup is the visual reference for expanding skills. Use an illuminated manuscript style, with midnight-blue ink, gold leaf, ivory type, painted strokes, vine ornaments and illustrated portraits. Keep the field readable while the player chooses. Metaphor and Expedition 33 are references for how menus can belong to a game's art direction. Make original Invisible Wars artwork. The sample names, prices and effects in the mockup are illustrative. Always read real costs, locks, targets and forecasts from combat rules.

## Approved Minister concept and first Unity pass

Peter approved the [battlefield concept](../art/manuscript/review/minister.png) and requested shared Unity integration. The [art package](../art/manuscript/README.md) includes the [cutscene comparison](../art/manuscript/review/heroes.png). Character identity comes from the five origin scenes for each hero and HeroBiographies.cs. Pastor Jonah Bell is 52, with short silver-streaked curls, a greying beard, clerical collar, ivory armor and gold stole. The dock uses HeroArt in CombatDockView.cs for all five portraits, class emblems and enamel colors. Match Elias to Bread3, Màiri to Mairi1, Mateo to Mateo4 and Daniel to ProdigalSonOrigin1. Keep the equipped combat sprites separate. Arrange UI refreshes the dock and list when the active hero changes and uses inert level-six examples outside battle.

The shared controls use ManuscriptButton.cs and the sprites under Assets/Resources/Manuscript. The old InkRibbon mesh has been retired. Keep the exported layer sources separate from labels, prices, live skill icons and hit testing. The Specials tab still uses the internal Skills key. Gifts and conditional Orders stay visible. Inspect toggles the focused combatant’s details. The current dock keeps tier forecasts and target information on screen while choosing. The typeface remains the campaign TMP font.

The dock, lists and turn order use their existing Arrange UI entries. In automatic placement, combat lists prefer the space between teams and prioritize visible foes if there is too little room. Users can pin a list, and Reset window restores automatic placement. Hover previews use the existing Affected calculation without committing a move. Gold marks the main focus and the dashed ring shows additional targets. Keep checking crowded formations, custom positions and skill hints on small screens.

For isolated Unity captures set IW_VISUAL_REVIEW_DIR to a fresh absolute output directory for each run. The default folder is unchanged. Use WindowLayoutDemo, TacticalHud, InitiativeDemo, NightThiefDemo and CampaignMigration on separate Unity processes, one at a time. Scan the logs for exceptions even when a check reports PASS.

## Chains of Judgment

[Chains of Judgment](Chains_of_Judgment.md) adds the level 6 Scholar Special and contextual Release Chains to the shared lists. The price comes from Judgment/Ability.json. The selection preview shows the four difficulty chances and maximum skips on each eligible nameplate. The timer and Elior's maintained count follow the Plates setting. Placement reserves room for odds, badges, the Taunt banner and pinned lists. The two mesh layers sit in the actor stage beneath the HUD. Use JudgmentLayoutDemo to compare night and altar encounters, escorts, summons and Taunt at three sizes and aspect ratios.

## Question and result pages

Use ManuscriptPage.cs for the sliced parchment, heading art and PageButton. NativeQuestionLayout keeps the adaptive campaign grid, verse blanks, book ordering and timer tools. The Construct and the Question sample share the fixed grid. Both grids use the same paint and input states. Keep answer selection, drag/drop, time adjustments, scoring and the submitted answer in their original controllers.

LearningReview.cs draws the scrollable reading and the Result sample. Keep the KJV source and highlight positions intact. RubricText changes the rendered highlight color on parchment. When the supplied explanation is the passage itself, show it once. Keep the reference, previous and next buttons, Continue and any follow-up choices outside the reading viewport. Tactical outcomes without a reading use the compact page. The old hidden result controls and duplicate page navigation have been removed.

Use ScriptureDemo for passages and history, BookOrderDemo for ordering and long prompts, WindowLayoutDemo for the two inert page previews at three sizes and three aspect ratios, and NightThiefDemo for timed openings. Use a new capture directory for each run.

## Manuscript transitions

ManuscriptMotion.cs paints a decorative layer beneath the text. List strokes take 170 ms with up to 60 ms of stagger. Focus lights take 150 ms, target lights 200 ms, parchment folds 220 ms, a correct answer 250 ms and an incorrect answer 200 ms. A new highlight can replace the opening stroke immediately. Keep buttons and labels in their final position from the first frame. Exclude decoration from raycasts and layout. Keep Arrange UI previews still.

The effects read the menu-aware clock. Opening the menu or enabling reduced motion settles them. Never wait for an effect before enabling a button, starting a question, registering an answer or showing the reading. Preserve the result label and color when effects are off.

Run CombatVisualReview.ManuscriptDemo with a fresh IW_VISUAL_REVIEW_DIR. It captures a seven-second silent Minister sequence at 1280 × 720 and six stills. The same reviewed question is staged twice to compare success and error. The check observes each cue in progress, checks selection and Faith, then verifies immediate states with reduced motion. Use NightThiefDemo separately to check timed campaign interactions.

## Resizing and consistency for every combat UI change

Peter wants every modified window connected to **Menu → Arrange UI**. Replace every instance of the same window type in the same pass, including older paths still reachable through special encounters. Keep one renderer and one layout setting for each type. Share visuals, sizing and interaction rules across heroes. Let each encounter supply its own legal actions, prices, locks and callbacks.

- Trace creation, refresh and re-entry after questions, review, items, menus and changes in resolution. Check ordinary and solo formations, chapter bosses, the Night Pilferer, siege, special trials, the Construct and Arrange UI previews. Inspect duplicated labels, alternate builders, minimum sizes and screen-specific overrides.
- Reuse the live window in an inert Arrange UI preview. Support Smaller, Larger, drag and nudge while unlocked, Reset window, Done, persistence and migration. Append new layout entries so old positions keep their meaning. Preserve player settings during tests.
- Test all instances at minimum, default and maximum scale on 4:3, 16:9 and ultrawide screens. Check scrolling, hover explanations, long text, disabled actions, targeting and the Menu button. Remove superseded renderers, adapters and test shortcuts when replacing a window.

### Window inventory

| Window | Shared path | Arrange UI |
| --- | --- | --- |
| Turn order | `CreateRoundRibbon` in TacticalView | Turn order |
| Combat choices | `OpenList` and `BuildCombatList` in TacticalFlyout, with CombatIcon for live controls, nested choices and previews | Combat lists |
| Commands and difficulty | BuildCombatDock, DockCommand and DockTier | Combat command dock |
| Combatant labels | PlateArt and ArrangePlates | Combatant nameplates |
| Questions and review | CombatLayoutSettings and LearningReview | Question and Result |

Turn order and Combat lists resize independently in 5% steps from 80% to 150%. The list setting covers Skills, Reactions, Gifts, Items, Orders and their submenus. Hover hints scale with the list. Automatic placement follows the command when possible. Dragging or nudging pins the list. Reset window restores automatic placement and 100% size. Old layouts inherit the previous list scale from the command dock on migration. The separate inventory, status and reward windows keep their own existing settings.

### Release 93

Every campaign contact enters BeginFormation. The chapter overlay, command adapter and shortcuts that drew an obsolete boss for previews were removed. Keep isolated actor playback checks separate from campaign screenshots. The internal Construct simulator has its own rules controls. It shares the list renderer. Preserve saved layout indices when retiring a panel. Arrange UI opens on the live dock design.

Use CombatVisualReview.WindowLayoutDemo for layout migration, resizing, persistence and Minister skill art in formations and a real Genesis boss fight. Use NightThiefDemo for surprise openings, the return to commands, all six night conditions and the Abraham boss. Commands must withdraw during the opening question even when no difficulty button was clicked.

## Build the art package before replacing the dock

Prepare reusable transparent layers for the round ribbon, portrait frame, HP and Faith bars, durability shield, command tabs, skill rows, icons, scroll ends, tooltip, target ring, selection light and review parchment. Separate ink, ornaments and highlights from dynamic text. Provide idle, hover, selected, pressed and disabled states. Check stretched centers and intact ends at small and wide sizes. Review the Minister set in context before assembling the full interface. Gold borders on generic buttons would miss the painted silhouette and texture.

| Shared layout | Accent | Motif |
| --- | --- | --- |
| Future Knight | Teal, silver and gold | Shield and radiant sword |
| Minister | Midnight blue and gold | Open Bible and heavenly rays |
| Bible Scholar | Royal purple and gold | Scrolls and olive branches |
| Archaeologist | Bronze and sandstone | Ancient inscriptions |
| Prodigal Son | Burgundy and amber | Broken chains and returning light |

## Current controls and expansion checks

The current dock already shares targeting, skill lists, actual Faith prices, difficulty forecasts and disabled reasons. It puts command categories and four difficulty choices on screen together. Inspect toggles details without requiring hover. The scrollable list shows at most five rows and a separate hover hint. More skills will make scrolling, discovering restrictions and seeing the target harder. Check these issues before adding another permanent button.

1. Prototype Attack, Specials, Items and Inspect. Preserve access to Gifts, Orders, companion commands and hero-specific reactions. Make inspection discoverable without hovering. Keep the round, World Fear, current side, next side or undecided roll, next roll round and banked bonuses together.
2. Expand Specials over open ground. Show an icon, name, price and concise effect. Make selection visible in shape and text as well as gold. Test more than five entries, scrolling, long names, low Faith, disabled reasons and returning from a submenu.
3. Place an ornamental ring beneath the selected target. Distinguish secondary targets and gaps. Show which attacker a targeted defense will affect. Verify shared defense, Taunt and restoration of a prior valid selection with four foes.
4. Show Easy through Very Hard when choosing difficulty. Keep trivia and review uncluttered. Withdraw commands during attacks. Preserve the submitted answer, correct answer and Scripture evidence.
5. Trial 150–250 ms transitions for painting the list, lighting a choice, forming the ring, unfolding parchment, a gold sweep on success and darkening ink on error. Keep focus, input, accessibility and question time independent of transitions. Reduced motion should show the final state immediately.
6. Compare all five classes, ordinary groups and bosses, summons and escorts, darkness, Taunt and the altar siege. Test small, 4:3, widescreen and ultrawide layouts, custom dock positions and size extremes. Keep every command reachable and the intended target visible. Follow the character model standard before any character or animation work.

## Historical notes from before release 93

The chapter adapters and captures below are retired. Use the inventory and review methods above for future changes.

## Shared combat UI - 22 December 2026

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
