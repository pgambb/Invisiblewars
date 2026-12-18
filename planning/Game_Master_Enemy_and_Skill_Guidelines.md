# Enemy and skill design guide

## How encounter odds work

A percentage skill has an authored starting chance. Add mastery for each level since the skill was learned (usually two percentage points), then add three points per level the actor exceeds the opponent or subtract three per level behind. Clamp to the skill's floor (normally 5%) and ceiling (normally 95%). Finally subtract the target's named skill resistance, down to zero. The strongest matching entry applies once. A 100-point resistance gives immunity to that roll.

Ordinary opponents use their encounter level. A chapter boss uses its authored combat level for its own mastery, and its chapter's intended hero level for the opposed comparison in both directions.

Scriptural Rebuke starts at 60% mastery and gains 2.5 percentage points per Scholar level through 95% at level 15. Subtract one point per actual enemy level above one, then 0/5/10/15 points for minion/lieutenant/sub-boss/chapter boss and any named resistance. Round once, with halves up, and clamp to 0-95%. Cinder has five resistance points, giving a level 1/2/3 Scholar 35/38/40% against the level 6 boss. One quarter of False Prophet minions roll Hardened Resolve at generation, worth eight points against Rebuke. Overlapping resistance to the same skill uses the strongest value. Resistance only decides whether the announced Fear is interrupted. A landed offensive Rebuke still deals its staff damage and paid bonus.

Veil of Confusion has a deliberately steeper curve. Its base is 30% at boss level 5 and increases five points per boss level (base bounded to 15?75%). Each hero level behind the chapter target adds 45 points. Each level ahead subtracts five. Final odds stay between 15% and 95%. Check eligibility, cost and cooldown before rolling.

## Roll inventory

| Family | What actually rolls |
| --- | --- |
| Enemy Fear selection | Generic activation uses rank, Fear pressure and committed Faith. Legacy counter selection and the true/false question twist have their own gates. The existing retry bonus and guaranteed opening wards still apply. Tabletop direct moves are selected among legal affordable attacks. |
| Secondary enemy effects | Ember Mantle contact burn, Pitch Wall ignition (40% or 55% base), Ferocious Taunt's two-tier rise, False Truce retaliation, Lightning Storm shock and the enemy's bonus-damage critical. Check contact, HP damage, protection and other prerequisites before the associated roll. |
| Thieves | Steal starts at 30%, Escape at 35%. Failed attempts add 15 points to the next opportunity. Final ceilings are 75% and 80%. Rushed uses its existing payment and cooldown. |
| Hero reactions and techniques | Shield, Fieldcraft, backpack dodge, Call for Aid, Double Strike, Expose Weakness readiness, Call Fire Down's triple damage, captured Shield Pin, Scriptural Rebuke, Scan Weakness, advanced skill riders, Resurrection and the chance to extinguish Burning. Each retains its own requirements. Easy shield and the introductory ally call retain their guaranteed cases. |
| Map | Chapter threat supplies the opposing level for random world bane activation, the secondary effects of Fear and Slowed, Unnatural Night and trap defenses. Eye for Stone already grows with levels since learning and has no combat opponent. The campaign miracle uses its own earned, once-per-game rule. |
| Other randomness | A seeded loadout, loot, patrol route or trap placement, board setup, question draw, duration die, or selection among eligible attacks does not represent a skill overcoming an opponent. Damage percentages, cold buildup, damage reduction and Faith reservation are quantities. Ordinary hero criticals use the Strike margin. |

## Authoring resistances

Add an optional array to the encounter JSON. For example, Cinder Herald has `"skillResistances": [{"skill":"ScripturalRebuke","points":5}]`. An omitted array gives no extra resistance. Keys are case-insensitive. Advanced proc keys use their enum name. Other supported keys include `Shield`, `ScripturalRebuke`, `ScanWeakness`, `CallFireDown`, `CallToAid`, `ExposeWeakness`, `DoubleStrike`, `Fieldcraft`, `BackpackDodge`, `Resurrection`, `CapturedShieldPin` and `Extinguish`. Resistance affects that percentage check. Armor Soak handles damage separately.

## Reusable enemy creation prompt

> Act as the Game Master for Invisible Wars. Create an opponent for [board, rank, role, intended hero level]. Start with a decision the player will face. Explain what a player can see or hear before committing, what two different classes can do about it, and what happens if they ignore it. Identify the board's period and the creature's permitted abilities. Choose a signature move and a small, themed eligible pool. Specify Fear costs, timing, expected number of opportunities, and which outcomes are automatic. For each actual percentage roll give its base, mastery, level comparison, cap and any existing retry bonus. Propose a named resistance only if its theme and counterplay justify it. Compare under-level, intended-level and over-level heroes. Test the authored enemy through its normal entry point and in the Construct with normal and forced queueing.

## Reusable skill creation prompt

> Act as the Game Master designing [skill] for [hero or enemy]. Describe the choice it creates and the signal that tells the player when to make it. Specify unlock, payment, legal targets, timing, damage or status, duration, animation and sound. Distinguish readiness, activation, contact and secondary effect. Use a single roll for each genuinely distinct uncertainty. Show the exact live odds at equal level and two levels either side, and against a resistant target. Explain what happens on a miss, dodge, interrupt, immunity, and an unaffordable attempt. Show the same chance in the tooltip that resolves the action. Check boundary rolls directly below and at the threshold. Verify costs, effects and animations each resolve once.

## Human playtest

Compare the same enemy and skill at three hero levels with identical gear. Use repeated seeds and record opportunities separately from successful procs. Record forced Construct moves separately from natural casts. In particular, watch whether Cinder's new resistance leaves the Scholar a meaningful choice between spending Faith on Rebuke and saving it for Call Fire Down.


### Exploration spawns and map Discernment

Generate ordinary enemy types and positions with the board seed. Keep the starting hex clear, place foot patrols at least three road steps away, and start Egyptian chariots on their loop at least six steps away. Joseph's two witnesses keep their story positions. The Wilderness race uses its own runner rules.

Ordinary enemies reveal their chapter-weighted level and signature move at first contact, including a successful scouting attempt or a damaging board artifact. The same enemy seed reproduces those results. Board trap-setting uses chapter threat so scouting cannot change a patrol's behavior.

A Bible Scholar can inspect a visible ordinary enemy for 3 Faith. Base scouting chance is 65% with standard hero skill growth and opposition based on the chapter's typical level. Use the named resistance key `MapDiscernment` to make an enemy harder to read. False Prophets have eight points of scouting resistance. A failed attempt can be retried after the Scholar levels up. A revealed target can be inspected again for free during the board run.

#### Open playtest issue — selecting a second Discernment target (2026-12-17)

A Scholar successfully read one minion and then could not read a different minion. Expected behavior is one independent roll per eligible target per Scholar level. A successful target can be inspected again for free.

Source inspection found that each target button captures its own BoardEncounter, which stores its own attempted level and successful reading. The Genesis playtest ledger (session 154737, lines 63–66) records two separate 3-Faith board expenditures after combat, taking Faith from 8 to 5 to 2. It records neither the map action name, target nor roll outcome. The second expenditure could be a resisted second attempt. The log cannot establish that or explain the reported UI behavior. The target list is built when the window opens, and its buttons keep their original labels after a reading until it reopens.

Pending reproduction: start with at least 6 Faith and two ordinary enemies simultaneously in sight. Read A, immediately select B in the same window, and capture the selected target, displayed result and Faith after each click. Reopen and compare both targets. Verify that a resisted B only locks B, and reopening A leaves Faith unchanged. Investigation only.

#### Open HUD issue - Discernment overlaps Choose a Skill (2026-12-17)

Confirmed in the Genesis screenshot at Dry Creek with a level-2 Bible Scholar and an unclaimed skill. Both controls share the board dock. Discernment spans 19-32% of its width and Choose a Skill spans 23-40.5%. Their vertical bounds also overlap. When both appear, Discernment covers the left portion of Choose a Skill. For the eventual layout fix, verify that both labels and their full click targets are accessible while the skill choice is pending.

Layout update: Map Discernment is now in Actions. Choose a Skill keeps its board shortcut.

### Reusable command UI prompt for new abilities

Use the three supplied Invisible Wars mockups as the visual reference: **World map**, **Combat - Attack**, and **Combat - Skills**. The last two share one command dock. Use the current Unity controls and their runtime handlers. Keep leather panels, antique-gold borders and ivory lettering consistent with the other commands.

1. Trace the ability from its rules through activation, payment, resolution and cancellation in each supported mode. Identify whether it belongs to map Actions, hero Skills, a live question, or a legal enemy reaction window. Document its unlock, cost, restrictions and targeting.
2. Register map commands with `RegisterMapAction`. Populate hero skills through `RefreshCombatBar` / `PutCombatAbility`. Supply the real eligibility check, callback and current odds. The drawer handles paging, selection and explicit use. Inspection must be free, including for unavailable learned skills. Passive or future unlocks belong in progression. A paid reaction uses its announced enemy roll and existing commitment window.
3. **Update the Character menu** with the same ability name, unlock, cost, effect and timing. Check the level-up description and the Construct loadout when applicable.
4. Test mouse and keyboard at 1280x720 and 1920x1080. Check opening, Back/Escape, focus, insufficient Faith, targeting cancellation, single payment, and return to difficulty selection. Verify the combatants remain visible throughout playback. Capture both dock states together with the map and enemy reaction views.

Unity captures for comparison when adding a command:

| Player resolution | Map | Attack | Skills | Reactions |
| --- | --- | --- | --- | --- |
| 1280x720 | [Map](References/CommandDock/1280x720-map.png) | [Attack](References/CommandDock/1280x720-attack.png) | [Skills](References/CommandDock/1280x720-skills.png) | [Reactions](References/CommandDock/1280x720-reactions.png) |
| 1920x1080 | [Map](References/CommandDock/1920x1080-map.png) | [Attack](References/CommandDock/1920x1080-attack.png) | [Skills](References/CommandDock/1920x1080-skills.png) | [Reactions](References/CommandDock/1920x1080-reactions.png) |
