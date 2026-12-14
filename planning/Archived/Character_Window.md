# Character Window - Menu Inspection Panel

**Implemented in the Character Window playtest.** Open **Menu > Character** on the board or during a fight. The four read-only tabs use the live state from exploration and combat. The window uses the existing menu pause and leaves the question timer frozen until play resumes.

## Entry and layout

- Keep the game visible behind a softly dimmed overlay. Use the existing `RpgUi` leather or charcoal panels, thin antique-gold borders, warm ivory text, resource colors, and TextMeshPro styles. Use compact spacing and a clear focus outline.
- Center the window. Target roughly **1,000-1,200 px wide by 650-800 px tall at 1920x1080**. Verify readability at 1280x720, keep the header and navigation visible, and scroll the content area rather than allowing the window to extend off screen.
- Put the hero's existing portrait at the left of the header and preserve its aspect ratio. Show the occupation and level. Show a character name only if the game supports one. The campaign save name has its own purpose.
- Show current and maximum HP and current and effective maximum Faith. Show base cap, permanent modifiers, and active reservation amounts when they explain a difference. For example, a hero with 24 max Faith and 12 reserved has an effective cap of 12. Use the actual active ability and cost.
- The current progression system uses **score**. Show score progress to the next implemented level alongside the hero summary, with a max-level state at the current cap. If the panel includes world Fear, show it in a separately labeled **Run Summary**.

## Tabs

| Tab | Content |
| --- | --- |
| **Stats** | Show HP, Faith, the current question-tier damage range, and how Faith, equipment, and occupation abilities affect results. Include the weapon and armor activation chance when equipment can use it. Show the base timer and actual relevant modifiers. Include base and effective values where meaningful, and distinguish chance-based defense from a guaranteed reduction. |
| **Abilities** | List actual normal actions, occupation abilities, relevant passives, and learned gifts. Each row can show an existing icon, active or passive designation, Faith cost, effect, duration or remaining uses, and availability with the reason when unavailable. Respect once-per-board and once-per-encounter limits. Show the level 5 gift unlock and locked notice only after that system is implemented. Ability entries inspect the action and never activate it. |
| **Equipment** | Show the hero's actual weapon, shield or armor, and any supported accessories with their current bonuses and effect descriptions. Use existing item icons where available. Item condition and durability appear only if the rules support them. Gear inspection leaves the existing upgrade and inventory actions in their established screens. |
| **Status Effects** | Show every active buff, harmful condition, and Faith reservation. Give the source, remaining time or questions or charges where known, mechanical effect, and whether the rules allow cancellation. Include examples such as Burning and its douse tier, Poisoned, Pitch Marked, active wards and sustained skills, and timer or Faith locks. Show **No active status effects** when the list is empty. Include gift effects only when implemented and active. |

## Runtime data

Read HP, Faith, resources and battle statuses from the active battle when present, and from the board controller and run during exploration. Reuse `HeroOccupations` and `HeroGear` for rules, names and bonuses, `BoardRun` for score and chapter status, and the existing status and timer rules for live effects. Include permanent map-earned modifiers, temporary HP, Faith reservations, and any combat-specific caps. Build display rows from these values and use a refresh on open and on relevant state changes. Avoid adding saves or duplicate progression and combat state for the window.

## Controls and pause

- From **Menu**, open **Character** as the topmost window. **Back** or Escape returns to that Menu with focus on the Character button. A second Escape closes Menu through its existing behavior. Only one layer handles each press. Provide mouse and keyboard access, visible focus, and a scrollable detail area that retains its selected tab, item, and scroll offset while viewing details.
- Keep the underlying pause menu state active while Character is open, even when its options panel is hidden. The current trivia clock uses a frozen timestamp while Menu is open and subtracts time spent in the overlay. Keep using that same pause transaction across both windows. Resume the deadline exactly once when the player leaves Menu.
- Audit movement and other unscaled coroutines that can run while the menu is open. Gate gameplay progress using the single-player pause policy, leaving UI navigation responsive. Keep that policy outside the Character window so future multiplayer can choose different behavior.
- Route input to the topmost window. Opening, inspecting, or returning to Menu must leave dice, answers, Faith, equipment, and abilities untouched. Register listeners once or clean them up when their UI is destroyed.

## Validation checklist

- Open from exploration and from combat, including during a timed question. Verify low HP and Faith, temporary HP, Faith reservations, board-persistent conditions, and an empty status list. Resolve or clear effects in play and confirm they disappear on the next inspection.
- Verify the full character ability list at different occupations and levels, long descriptions, tab navigation, scroll retention, mouse and keyboard focus, and repeated open and close cycles.
- Verify Escape returns to Menu before resuming gameplay. Hold the panel open and confirm the remaining question time and pending gameplay state resume from the same point.
- Check both target resolutions and existing Menu, battle, board, and story controls. Report changed files, checks performed, and any remaining Unity Editor checks alongside the implementation.
