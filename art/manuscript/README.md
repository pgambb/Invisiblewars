# Invisible Wars · Combat art review

Open [the review gallery](index.html) or the [1920 × 1080 battlefield](review/minister.png). This folder contains static design studies outside the Unity project. The renderer here exports artwork only. All game values in the examples are fixtures. No save or combat controller is loaded.

## Story continuity

Use [When the Shepherd Must Leave](../../planning/Minister_When_the_Shepherd_Must_Leave.md), [the hero biographies](../../Invisible%20Wars/Assets/Scripts/Presentation/HeroBiographies.cs) and the [origin stills](../../Invisible%20Wars/Assets/Content/Resources/Story) for character identity. The attached concept guides composition and materials. Check [the portrait beside the cutscene](review/heroes.png).

| Hero | Story frames 1–5 | Visual cues to retain | Class emblem |
| --- | --- | --- | --- |
| Pastor Jonah Bell, Minister | MinisterOrigin | Age 52, short curls, silver temples and beard, clerical collar, ivory pauldrons, gold stole, dark tunic and diamond clasp. His open Bible and uplifted gaze recall his decision to go through the arch. | Open Bible and rays |
| Elias Vale, Future Warrior | Bread | Weathered face, dark hair, teal mantle, shield and sword. Retain his combat helmet when equipped. | Teal shield and silver sword |
| Màiri Fraser, Bible Scholar | Mairi | Age 58, silver hair under her violet hood, staff and book | Scroll and olive branch |
| Dr. Mateo Quispe, Archaeologist | Mateo | Dark hair, field hat, shoulder strap and field equipment | Inscribed stone and compass |
| Daniel Ríos, Prodigal Son | ProdigalSonOrigin | Age 24, swept hair, wrapped hands, amber cloak | Broken chains and light |

The [five portraits](review/heroes.png) use MinisterOrigin1, Bread3, Mairi1, Mateo4 and ProdigalSonOrigin1 for identity. Elias appears bareheaded in his portrait. The in-world actor keeps his equipped armor. The portrait, emblem and enamel are separate layers so the portraits can scale with the dock in combat and Arrange UI. The origin art and current low-poly battle actors remain separate. The original game resources supply the still poses. No character model was altered.

## What to review

- [Minister](review/minister.png) shows the campaign's five visible skills with the Warrior selected. The dashed ring identifies the eligible Bowman. Each can resist separately. Cast Out costs 6 Faith, has a four-round cooldown and can bind these foes for two enemy phases or three on a critical. The short hint applies to this encounter.
- [Genesis boss at 4:3](review/boss.png) demonstrates an immune Fallen Angel, a locked action and the reason. [Ultrawide](review/wide.png) shows a 150% skill list with a positive answer bonus before a roll. Layouts are examples, with relative spacing chosen for each composition.
- [Artwork](review/artwork.png) shows five states, the Haste warning, partial resources, scroll ends and target treatments. The low-Faith hint is a separate example. [Options](review/options.png) shows a scrolled list with Offering, the captured Attack forecast, companion controls and three ribbon scales. These panels represent separate moments. Gifts has a dedicated tab. Difficulty and detailed target stats appear in a separate step in this proposal.
- Compared with the release 94 captures initiative-skills-1280, window-campaign-boss-1280 and initiative-haste-warning-1280. Prices and mappings come from TacticalFlyout, TacticalChoices, HeroOccupation, TacticalActions, CastOut and MerchantWindow. The skill row uses the game’s Bible, swine, shield, scroll and book icons. The three numerical captures are examples only. Use live costs, intent, target validity, lock reasons and forecasts on integration.

## Artwork files

[Source sheets](source/) contain five transparent portraits and four shared artwork sheets. [Generation prompts](prompts.md) record the built-in imagegen workflow. [Layers](layers/) contains separate RGBA PNGs. [Index](layers/index.json) gives pixel sizes and fixed left and right cap widths where used. Preserve the outside tips of brush strokes and stretch the center. Scale the waved tab as one piece. Keep the frame, portrait, ornament, resource fills, icons, light, cursor and live text separate. Clip each full fill to its resource fraction. Selected actions use a gold face with dark lettering and a cursor or star. Hover brightens the ink, press moves and darkens it, disabled desaturates and adds a lock. The state recipes are in row and tab in [compose.js](compose.js).

Run `node art/manuscript/export.mjs` from the repository with Node 22 and Chrome or Edge. Set CHROME to a Chromium executable if needed. This recreates the layer PNGs, index and review PNGs with a temporary browser profile. The export checks for painted and transparent pixels. The examples use Georgia when available. Unity uses the campaign TMP font. Use `--portraits` to refresh the four additional portraits, medallion layers, index and story comparison alone.

## Unity integration

Follow [the shared UI guide](../../planning/Combat_UI_Consistency.md). Keep one live renderer per window, including inert Arrange UI previews. Reuse saved layout slots, preserve migration and check resize, drag, nudge, reset and persistence. Replace every reachable instance together and remove superseded code. Verify scrolling, targeting, low Faith, darkness, warnings, skipped phases, bonuses, reduced motion and visibility across all encounters and aspect ratios in Unity. The static studies do not exercise those interactions. CombatVisualReview.TacticalHud covers the five live class menus, selection and cancellation, the resized editor samples and list scrolling. Its captures use the `hud-<class>-<width>` and `hero-<class>-arrange-1280` filenames. Keep Offering, map clearance, mechanics and release packaging separate.
