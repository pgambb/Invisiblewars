# Tactical Encounters | Construct review

> **Construct reference.** The early test profile and results below predate campaign integration. See [campaign coverage](Tactical_Ability_Compatibility.md) for current routing.

This is a single-player test profile. The campaign, saves, bank, equipment records and other Construct profiles keep their original combat paths. Local checkpoint `checkpoint/pre-tactical-9e3ffe56` precedes this experiment.

## Play

In The Construct cycle Rules to **Tabletop — Tactical Encounters**. Choose hero, gear, gift, level, chapter and real or simulated questions. Press **Start mock battle** to open the formation planner. Select a field to cycle it. The planner owns the seed and enemy settings. Roll formation uses chapter and budget. Editing individual fields is an authored test override. The danger tier sets the ceiling on incoming damage and reward even for a manual override. Use Genesis to load any of the six example formations. The Desecrators use resource sabotage until objective targeting has a converted encounter.

Click a model or nameplate to select it. Hover its plate for attributes and intent. Teal marks focus, gold outlines indicate additional targets. Attack and shared defense have their own actions and one review each. A support-only phase needs no answer. In simulated mode select the outcome. Real questions use reviewed multiple choice, the normal timer and an isolated deck. Misses grant no extra retaliation. Arrange UI controls the command, question and result frames. Nameplates follow the fighters with limited offset from the saved hero and enemy positions.

For the recorded fight select Genesis, Prodigal Son level 6, default gear, full resources, Elite budget, seed 1, start ready. Use a level 9 Warrior Brute, Bowman Archer, False Prophet Commander and Future Thug Brute. It is a deliberately tough synthetic example with scripted answers. It is excluded from the empirical replay.

## Companions

Call for Aid in the campaign is passive. The old attack offer calls a staff fighter for one hit. Shield Bearer can be selected directly for 1 Faith or offered after a leaking Block or a failed Dodge. Press the Attack and Hold the Line enhance their corresponding calls for 2 Faith total. The original Team Up unlocks at 2 for 4 Faith (+2 damage), Triple Team Up at 4 for 6 (+4 damage). There is no separate Double Up or Triple Attack button.

The test turns readiness into one stored offer. A successful damaging hit against a survivor, failed Dodge with damage or partial Block can open it. The base chance grows from 15% to 35%, with Steadfast and the existing Block tier bonus. The supplemental summon uses 1 Faith and consumes readiness. Enhanced calls add one point to the initial attack or protection budget. One summon per round, no replacement on death. The new sword art uses the finished Man of Valour rig and a modeled sword. The Shield Bearer uses the existing shield frames. The fourth friendly slot remains unoccupied.

Click Sword to cycle follow, mark the selected target and hold. Click Shield to cycle hero, living sword and self. Orders persist. The sword uses the attack answer and its own Strike. Interception spends one shared budget after active defense and before armor. Team Up and Triple use the original prices with experimental combination mechanics. Team Up grants +1 Strike and a 25% combined bonus on two hits. Triple uses bash, blade and punch with a temporary Guard reduction after a successful bash. It forfeits the next enemy phase of interception even if the enemy already acted. The level 15 Faithful Servants trial leaves 1 HP, retaliates and dismisses both living helpers once per encounter (Psalm 91:11). A new encounter resets everything.

## Boundaries

* Reuse candidates are standard chapter patrols on exploration boards. The generator uses BoardEncounters.RosterFor and excludes random bosses. Only a Genesis boss fixture is available. The Fallen Host uses an authored 24 HP boss and two minions. Prototype rank factors for Lieutenant and Sub-boss need sign-off.
* Preserve Jabbok's trial state, Moses' crossing clocks and volleys, Mount Nebo's race and carriers, the altar's protection and three independent frog attacks, scripted boss phases, and map Fear events. All remain on their existing paths. The Gather Dread test uses one world pool, an attack opening and DrawLimit. Scripted phases and environmental events require dedicated adapters.
* Brutes, Archers and Skirmishers reuse roster attacks. Protection, Mend, preparation, curse, rally, sabotage and reinforcement are role test actions. Mend has a personal Fear cost and cooldown. Cover intercepts at most two without chaining. Only an explicit Summoner may add one reinforcement. Summoning never increases the other units' maximum HP or victory rewards.
* Strike uses training, Guard and twice-Guard criticals. One answer applies to the group independently. Direct attackers rotate and secondary damage is scaled before announced budgets. Fallen targets cancel queued moves. Shared defenses use the per-foe tabletop eligibility rules, with basic fallback on nonselected threats. The Minister can take the hit for free or use Light Shield. A shield pool is paid once. Working of Miracles redirects a selected hit. The test auto-spends Divine Intervention on lethal damage before a single resurrection roll.
* Prototype actions include adjacent Cleave, Call Fire Down, Rebuke Darkness, multi-target Trap and Flurry. Mark a second foe for Flurry. Fire resistance and darkness eligibility are test mappings. This is a subset of campaign actions. Chapter-specific attack riders, full gift and item menus, treasure rescue hooks, all immunities and objective interactions still need parity review. Prepared attacks, per-round support and direct damage are intentionally simplified.
* Score uses VictoryPoints on the budget. Silver equals the budget and loot is one placeholder roll. All are previews. No XP, inventory, blessings, healing, economic drops or campaign World Fear changes are written. Review these once per encounter before adoption.

## Tuning and reproduction

`TacticalBalance.json` beside the executable is read when opening the planner. The version in planning supplies the build default. Budget and damage rows follow Minor, Normal, Challenging, Dangerous, Elite, Boss, Finale. Rank rows follow Minion, Lieutenant, Sub-boss, Boss. The 16 HP percentages are four consecutive ranks with columns 1–4 starting enemies. Interception has five three-level bands. Reload the planner after edits. Keep a separate copy of custom tuning across builds.

Use Unity's executeMethod `InvisibleWars.TriviaBattle.TacticalQA` for the tabletop regression and tactical suite, `InvisibleWars.Editor.CombatVisualReview.TacticalSmoke` for the real question, and `InvisibleWars.Editor.CombatVisualReview.Tactical` for screenshots and video. Run the media checks with graphics. Recreate the sword frames with Blender 4.2 in background mode using art/blender/tactical_sword.py. Build with `InvisibleWars.Editor.WindowsPlayers.BuildConstruct`. The extra frames are copied only to The Construct.

## Matched trials

The Unity run used 64 seeds per cell across 655 cells, 41,920 fights total including 1,600 live solo controls. Heroes start at full HP and Faith with +0 equipment. Test levels are 1, 3, 5, 10 and 15. Enemy level follows hero level through 8, then stays at 8. Forced population sizes test scaling even beyond ordinary generation limits. Each side samples intact difficulty and outcome pairs from Construct_Answer_Profile.tsv with independent, matched random streams for attack and defense. No invented accuracy or time samples. Results assume simulated timing. The live controls use the existing tabletop resolver. TacticalTrials.tsv has every result by level, class, scenario and policy.

The 64-fight cells report counts and totals except for percentages, medians, P90, worst damage, damage per round and score ratios. A zero median means no observed fight of that outcome. Survival counts mean summoned and still alive before dismissal. Policy labels describe permissions. Readiness and Faith can still prevent a call. The tactical basic policy attacks the lowest-HP foe and blocks. Skills choose the first affordable eligible specialty in the order in TacticalQA.cs. Sword, shield and both use basic attacks with calls enabled. Combo enables the full skill policy plus calls. The live solo comparison tracks win, length and incoming damage only. Other zero counters for that control are uninstrumented.

| Hero | Basic wins | Skills wins | Incoming per round, basic | With skills |
|---|---:|---:|---:|---:|
| Future Knight |97.36%|100%|0.73|0.35|
| Scholar |65.24%|92.85%|1.72|0.54|
| Archaeologist |85.42%|97.50%|1.33|0.32|
| Minister |47.78%|98.85%|2.54|0.44|
| Prodigal Son without calls |80.38%|95.14%|1.76|0.71|

These averages weight the nine tactical scenarios equally. Basic Minister takes hits without his paid shield. The large gap reflects the policy as well as the class.

| Prodigal Son | Solo boss | Groups of 2–4 including Covenant and Finale |
|---|---:|---:|
| No calls, basic |74.4%|91.1%|
| Sword allowed |80.0%|97.4%|
| Shield allowed |80.0%|99.1%|
| Both allowed |84.7%|99.6%|
| Both plus skill policy |89.4%|99.8%|

Both companions make groups very forgiving. Shield alone explains much of the improvement. Compare a one-point reduction in the last two interception bands and a cooldown after interception before changing enemy HP. The last row changes other actions too, so it cannot isolate the combo bonus.

| Encounter | Basic wins | Mean of nonempty successful cell medians, questions | Target |
|---|---:|---:|---:|
| Live solo |96.69%|9.72|4–8|
| Tactical solo |99.56%|9.80|4–8|
| Two |91.44%|14.67|6–10|
| Three |85.56%|14.79|8–12|
| Four |72.62%|17.79|10–16|
| Lieutenant |74.81%|15.43|8–14|
| Sub-boss |26.88%|38.27|14–22|
| Boss |66.88%|17.05|18–30|
| Finale |65.31%|25.41|24–36|

No stalls. 1,766 fights ran beyond 40 questions. Only 11 of the 25 basic sub-boss cells had any wins. Do not infer short fights from the zero-win cells. Review Guard and rank HP for sub-bosses first, then compare time per target on pairs. The seed suite measures a profile and fixed policies, not a forecast of an individual player's success rate. Repeat with varied arrival health and player-selected reactions. Keep the campaign unchanged until the long tails, protective loops, companion advantage and special interactions are reviewed.

The editor passed the live tabletop regression suite, 1,366,431 tactical assertions including per-phase checks and the real Genesis Hard question through answer review. The complete 86.3-second film uses 22 simulated questions, one Triple Team Up, four intercepted HP and 18 resolved enemy actions. Reproduce the media with seed 1.
