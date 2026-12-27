# How hard is Selah to add?

> Historical first pass. See the [second design review](Pass2/Review.md) and [interactive results](Pass2/Trials.html) for the current rules and recommendations.

[Design and balance review](Review.md) · [Supplied abilities](Character.txt) · [Eventual implementation scope](Scope.txt)

**Design only.** Egypt is on the backlog. The supplied implementation request defines the eventual scope. No edits to the playable project, assets, saves or version are part of this review.

## Effort and sequencing

The sixth class is feasible. The largest risks are how effects interact across turn boundaries and how many places expect one of five specific heroes. The five notes alone are a small feature. As a rough planning estimate for one developer familiar with this project, allow **3–5 focused days** for a disposable rules prototype. Allow **4–7 working weeks total** for a first polished campaign version including that prototype, assuming the existing Blender and Unity pipeline works for the lyre and the story is approved promptly. This estimate excludes new enemy AI systems, recorded voice work and extended balance iteration.

| Work | Effort | First acceptance check |
| --- | --- | --- |
| Rules prototype | 3–5 days | Run both initiative orders, no-question phases, one and four targets and a failed Finale. Compare opening survival with all five heroes. |
| Remaining skills, reactions, interrupts | 4–7 days | No duplicated effects, no extra questions, accurate previews and one payout even on a final song tick. |
| Class selection, gear, saves and HUD | 3–5 days | Old saves and new zero-Faith saves round-trip. All touched panels resize. |
| Character, equipment, animation, effects, portraits, title, origin and audio | 7–13 days | She plays from her position with visible strings, grounded feet and class-specific reactions. Muted and reduced-motion paths remain readable. |
| Campaign validation and tuning | 3–5 days | Solo campaign path and regression matrix pass before release review. |

## Combat contract for discussion

- One encounter-local state holds notes, first-note award, first-miss grace, song and remaining rounds, choir turns, cooldowns, Rock Band activation, shield pools and ultimate use. Put numbers in a tuning asset like `Brimstone`. Give every question and status application a unique resolution identity. Avoid global listeners.
- At selection, check costs, legal targets, notes and locks. Use existing payment on attempt. A wrong answer spends the normal cost, applies one miss and earns no offensive extension or choir effect. A failed replacement leaves the old song running. Do not award generic offensive Faith on top of a spell's explicit refund in the first trial. This differs from some existing spells and must be shown in previews.
- On a correct answer, award notes once, including the possible Harmony bonus. The first-note Faith award triggers on crossing one even when skipping directly to two. Basic damage uses notes at selection. Resolve active effects, then the eligible choir response. Finale zeroes notes after its own answer. A later defense can begin the next sequence. A successful ultimate ends at five. No other event awards notes.
- At the start of enemy resolution, snapshot Refuge and fourth-note reduction once for the entire phase. Keep an independent Rock Band barrier. Deduct prevented damage once before armor wear. Refrain costs 3, targets one legal attacker and reflects half the damage prevented by the reaction alone, rounded down and capped at 5. Exclude passive protection and armor. Use no extra roll or return reflection.
- At the close of a full round, apply Judgment to the current legal enemy set, then decrement timers once. Include the casting round. A correct offense extends a running song before the tick, capped at three. No extension from defense, choir, Echo or status effects. Skip the tick if Selah died. A lethal tick must complete the battle before the next plan or question. Verify both first and last attack order, siege and the angel trial separately.
- Use the current legal target set for every pulse. No friends, altars, dead targets or isolated foes. Honor taunt for the primary and route damage through existing protection and ward rules. Record actual lost HP per target. Build one action report covering all targets. Never treat a visual callback as a second hit.

## What to simplify

| Skill | Proposed first implementation |
| --- | --- |
| Resonance, Greater Resonance, Echo | Reuse normal Strike, Guard, critical and upgrade calculations. Apply the two flat bonuses once after the weapon multiplier. Always play ranged. |
| Refuge, Judgment, Chorus | Two mutually exclusive songs, plus one independent choir timer. No companion slots. Keep choir healing at 2 once per successful defensive question. |
| Midnight Praise | Start with a short list of existing removable effects. Permit escape from the modeled Faith lock if otherwise able to act. Clarify which Fear effects immunity blocks. Never erase World Fear or scripted restrictions. |
| Walls of Jericho | Use temporary −1 Soak for two rounds where Soak exists. The current tactical enemy has Guard and Soak. Adding a separate enemy durability system for this one skill would be disproportionately expensive. Restore modifiers without changing permanent boss stats. |
| David’s Melody | Keep the four rank chances, level differential, difficulty and bounds. Suppress eligible planned spiritual attacks and future casts for the duration. Use an ordinary strike only in an existing attack slot. Do not add an attack to a support-only phase. Respect scripted and uninterruptible powers. |
| Song of Moses | Keep the 4 damage. Start with one stun roll against the selected target, using existing resistance rules. Four independent stuns risk overshadowing the Scholar. The source does not specify the base chance. |
| Rock Band | Treat a newly applied qualifying Faith lock as the first silence equivalent. Stun of an enemy or companion does not qualify. Do not infer a new hero incapacitation system from their status flags. Define genuine hero stun before adding further triggers. Roll once per fresh application. Keep the singer disabled. Tentatively expire unused barrier after the next enemy phase. |
| Graceful Dodge, Discord, Harmonic Barrier, Refrain | Retain a free fallback defense even against attacks that forbid Dodge or Parry. Reuse melee-only Parry legality for Discord. Keep the 1-Faith enhanced block and implement reflection explicitly. No free generic counter in addition. |
| Perfect Harmony, Unbroken Praise, Gifts | Preserve the 25% bonus on Hard and Very Hard, one forgiven miss per battle, and the existing level 5 Gift choice. At level 14 Rock Band's chance is already capped. |

## Release 98 code map

Paths are relative to `Invisible Wars/Assets/Scripts`.

| Area | What to reuse or watch |
| --- | --- |
| Identity and growth | `Rules/HeroOccupation.cs` defines five IDs 0–4. Append Psalmist = 5. Preserve the name FutureWarrior in data. Handle all switches explicitly, including MasterAbility and the three-slot legacy action table. Avoid inheriting a sword, Summon Treasure or Scholar powers. |
| Campaign and saves | `Presentation/BoardPrototypeController.cs`, `FieldActions.cs` and `BoardCampaign.cs` select, reset and level the hero. `BoardSaves.cs` stores the enum name. `CampaignSaveStore.cs` validates named values. Keep existing five names and versions, carry resources and equipment, and initialize encounter state on a genuine new fight. |
| Gear and inventory | `Rules/HeroGear.cs` checks Supports and selects clips. Durability goes 10/15/20/26/32. `CharacterWindow.cs` and `EquipmentWindow.cs` require new labels, art, preview and drag/drop handling for both slots. Retain inventory, pouch, merchant and repair behavior. `TriviaBattle.UpgradeChance` uses min(50, 25 + level + current Faith) percent. |
| Resolution and AI | `Rules/TacticalActions.cs` owns Options, Cost, Affected, Hit, payment, defense and answers. `TacticalEncounter.cs` builds enemy plans, tracks phase order and starts rounds. `CampaignFormationRules.cs` syncs the encounter. `AltarSiege.cs` and angel trials have special turn paths. Use existing attacker limits and initiative. No special anti-Selah AI needed initially. |
| Status and reactions | Check `TabletopCombat.cs`, `TabletopParry.cs`, `TabletopPowers.cs`, `SpiritGifts.cs`, `TacticalAbilities.cs` and `SkillAndGiftControls.cs`. Existing Counter is not priced like Refrain. Faith locks, item locks, companion stun and incapacitation are distinct. |
| HUD | `TacticalDock.cs`, `CombatDockView.cs`, `TacticalFlyout.cs`, `CombatLayoutSettings.cs`. Five individually lit notes under the portrait, active song and duration, separate choir turns. Register Arrange UI placement and scaling, migrate old layouts and share preview drawing. Use scrollable Skills rows with next unlocks on the class page. Keep HP, Faith, armor, target and buttons visible. |
| Art and movement | `BoardActors.cs`, `PrototypeArt.cs`, `BattleStage.cs`, `TacticalView.cs` and `TacticalCommands.cs` select map clips and combat cues. Explicitly bypass melee travel for every lyre action, follow-up, parry and reflection. Maintain a ranged origin in reduced motion. Follow the character standard before producing any assets. |
| Story and sound | `OpeningCharacterStories.cs` has five explicit resources. `StartupLoadingView.cs` has five actor slots, echoes and shadows. Recompose title and selection. Approve her origin and lyre bestowal before illustration. `PrototypeAudio.cs` and `JudgmentAudio.cs` provide source and cue patterns. Use one clock for original layers, respect mute, and make effects independent of audio timing. |

## Next design gate

Prototype Resonance, notes, Refuge, Judgment, Chorus, Echo and Finale first. Include a forced Rock Band trigger for timing. Test level 1, 5, 10 and 15 at zero, proposed and full Faith. Compare all heroes at matched equipment, accuracy, seeds and initiative conditions. Record questions, rounds, elapsed time, actual damage dealt and taken, healing, remaining Faith, first casualty, survival through round two and final wins. Separate single minion, four minions, mixed, lieutenant with support, sub-boss, solo boss, altar and night trials. Mark forced formations outside normal level limits. Exercise wrong answers, cooldowns, replacement, expiry, lock and cleanse, capped healing, no extra triggers, armor wear and victory on a passive tick.

**Hold for review.** The current experiment isolates damage. It does not establish campaign viability or survival. No live code, models, soundtrack, playable build or footage are part of this phase.
