# Jacob and Esau solo trials — 25 December 2026

The recorded level 6 Future Knight entered an encounter at 25 HP, 15 Faith, World Fear 3, weapon +1 and armor +2 with **0/16 durability**. The chapter save also held a 16/16 spare of the same rank. Combat logging stopped at formation, so the actual damage, skills used and cause of defeat are unknown. Coverage recorded 125 correct answers in 161 enemy questions across the chapter, plus one correct board event.

## Release 94 initiative modifiers, 26 December 2026

The level 8 Future Knight has a +2 sword, fresh +2 armor, 46 HP, 17 Faith and World Fear 52. Reuse the release 92 Sower fight and mixed policy. Each row covers 256 identical starting seeds per attack tier. Sample correct answers at 85% for Medium attacks, 55% for Hard attacks and 60% for Very Hard defenses. Hold elapsed time fixed at the indicated fraction on both sides. The comparison rows omit timing points entirely. The trials do not model human timing, difficulty choice, timeouts or equipment changes.

| Time used | Wins before Haste, Medium / Hard | Wins with Haste, Medium / Hard | Hard questions to first defeat / victory | Hard Haste plans |
| --- | --- | --- | --- | --- |
| No timing points | 181 / 115 | 182 / 115 | 14.2 / 38.8 | 17 |
| 30% | 181 / 118 | 182 / 119 | 14.1 / 39.2 | 19 |
| 55% | 182 / 115 | 183 / 116 | 14.1 / 39.6 | 18 |
| 90% | 178 / 107 | 179 / 107 | 14.3 / 38.3 | 19 |

The last two columns include Haste. First defeat means an enemy fell. Victory averages include only wins. Haste counts plans, including resisted and interrupted attempts. In the Medium mixed runs it was planned just 1–2 times per 256 starts. Healing and existing attacks take precedence. Check other formations before changing frequency. The count of planned direct attacks was checked before and after planning Haste on every ordinary tactical round.

With tied opposed d6 rolls rerolled, net +1 wins 21/31, +2 wins 26/32, +3 wins 30/33 and +4 wins 33/34. The trial caps the net modifier at two in either direction after combining answers, Parry, Quickened and Haste. Swinging Log still guarantees the next roll. Lightweight armor is pending. Keep an eye on incentives to choose Easy, how forgiving late correct answers feel and whether players can identify a Haste caster. An answer after 70% earns zero. Only mistakes and timeouts subtract points.

Run `InvisibleWars.TriviaBattle.InitiativeQA`. See `work/v94-pace-01.log` for the first comparison and `work/v94-rules-03.log` for the integrated results. Check weapon rank, affordability, unused skills, first enemy down, total questions and victory separately for bosses and ordinary groups in opted-in playtests. The new initiative log rows include accuracy and mean elapsed fraction within the current four-round block.

## Sower of Strife and skill usage, 26 December 2026

In the logged Jacob run, the first 19 victories used 149 combat questions. The Sower group survived all 37 subsequent questions. The Knight entered at level 8 with 46 HP, 17 Faith, a +2 sword, fresh +2 armor and World Fear 52. Of 18 attacks, 10 were correct. Of 19 Blocks, 10 were correct. The False Prophet restored 17 enemy HP over six turns. The player selected no Medium attacks in this boss fight. The Medium problem was confirmed independently against Guard 3 in the combat rules.

| Knight choice | Whole run, uses | Correct | Boss uses | Boss correct |
|---|---:|---:|---:|---:|
| Attack | 46 | 37 | 8 | 2 |
| Cleave | 41 | 37 | 3 | 3 |
| Sword of Truth | 6 | 5 | 5 | 4 |
| Sword of Truth II | 4 | 2 | 1 | 1 |
| Driving Strike | 1 | 0 | 1 | 0 |
| Block | 87 | 61 | 19 | 10 |
| Brace | 1 | 1 | 0 | 0 |

Two correct Easy Sword of Truth answers spent 6 Faith for zero damage. Both correct uses of Sword of Truth II in the run dealt 9 damage each, but it cost 7 Faith even on a miss. Cleave and Attack accounted for 87 of 98 offensive choices. Brace, Driving Strike, Counter, Parry and Dodge deserve a closer look. Old logs cannot say when they were affordable or selectable. In other recent formation logs the Minister used Shield of Faith for 22 of 24 Noah defenses. The Archaeologist used Trap on 4 of 41 Genesis attacks and the Scholar used White Serpent on 20 of 99 Genesis attacks. These are mixed releases, chapters and levels. Do not infer a weak skill from raw counts alone.

### Release 92 initiative trial, 26 December 2026

The Sower group acts twice in succession about a quarter as often under four-round initiative. The peak remains four strikes between hero actions. Mixed wins and mean questions barely changed. A player still needs a way to handle a dangerous boundary.

Unity ran the level 8 Knight setup and policies below on the same 256 starting seeds per policy, with +2 weapon and fresh +2 armor. Columns compare release 91 with release 92. All fights ended in victory or defeat. First-down averages include fights with a takedown. Victory averages include wins only. Fewer initiative rolls shift later random draws, so an individual seed does not replay the same attacks. These are synthetic boss fights. No new player observations or ordinary-group win rates are included.

| Attack policy | Wins of 256 | Questions to first down | Questions on victory | Consecutive enemy phases |
| --- | --- | --- | --- | --- |
| Medium Attack | 99 → 110 | 12.1 → 12.0 | 45.0 → 44.9 | 1,481 → 361 |
| Medium Cleave | 162 → 174 | 12.2 → 12.2 | 38.1 → 38.9 | 1,373 → 325 |
| Medium Sword I | 210 → 211 | 7.4 → 7.7 | 37.4 → 37.4 | 1,359 → 307 |
| Medium Sword II | 217 → 213 | 6.9 → 7.0 | 36.9 → 36.6 | 1,334 → 298 |
| Medium mixed | 178 → 181 | 11.5 → 11.5 | 36.4 → 36.5 | 1,304 → 321 |
| Medium mender first | 213 → 207 | 6.1 → 6.4 | 38.2 → 38.0 | 1,348 → 315 |
| Hard mixed | 117 → 115 | 13.8 → 14.2 | 39.2 → 38.7 | 1,356 → 327 |

Across the Medium mixed runs, consecutive hero phases fell from 1,300 to 303. Direct strikes went from 5,399 to 5,438, damaging strikes from 3,283 to 3,390, wear on correct defenses from 2,004 to 1,963 and wear on wrong defenses from 1,783 to 1,841. Special casts went from 3,118 to 3,101 and Faith spent from 11,078 to 11,037. Changing order alone gives little evidence of shorter fights or lower total pressure. These policies always Block. Check actual opportunities for Parry, Counter and Dodge in future opt-in sessions before judging usage. Compare weapon ranks separately.

See `work/v92-before.log` and `work/v92-rules-03.log`. Reproduce the current rules checks and Sower trials with `InvisibleWars.TriviaBattle.InitiativeQA`.

### Release 90 combat trial

- Preserve a valid selection across turns, including shared defense. Select a specific incoming attacker manually for targeted reactions. Taunt temporarily takes offensive priority. Return to the previous eligible foe when it clears. Defeated or unreachable targets still require a fallback.
- On Medium or higher, +2 or better weapons let basic Attack and Cleave overcome one point of Guard against armored foes. Non-critical hits against those foes add 1 damage on Medium or 2 on Hard and Very Hard, alongside the usual weapon roll. No extra critical bonus. The basic Attack rule applies to all classes. At level 8 versus Guard 3 and Soak 1 the +2 sword deals 2 or 4 on Medium and 3 or 5 on Hard, before other effects. Easy basic attacks can still miss.
- Sword of Truth bypasses Guard and evasion. Sword of Truth II also ignores Soak, Cover and Dark Shield. Both need correct answers. Keep costs at 3 and 7 Faith. Cleave still costs 4 and can hit a neighbor. No new gear ranks, enemy stat changes, question edits or altered scoring.

### Combat questions per fight

Unity batch method `InvisibleWars.TriviaBattle.SowerBalanceQA` uses the level 8 Knight, the above starting resources and the live boss formation generator, including both mender ranks. Each policy gets the same 256 seeds. The model selects the rear living target unless taunted, blocks on Very Hard at 60% accuracy, answers Medium attacks at 85% or Hard attacks at 55%, and declines follow-ups. No items or midfight promotions. These are synthetic assumptions. A skill policy falls back to Attack when unavailable. Cleave requires a pair. Mixed prioritizes Cleave, then II, then I. Mender prioritizes II then I against the healer, then Cleave with a pair or I against one. The trials exercise live rules, not the player's exact decisions.

| Medium policy | Earlier wins | New wins | Mean questions to first enemy down | Mean questions on wins | Offense on wins | Defense on wins |
|---|---:|---:|---:|---:|---:|---:|
| Attack | 0 | 99 | 12.1 | 45.0 | 26.5 | 18.5 |
| Cleave | 0 | 162 | 12.2 | 38.1 | 22.6 | 15.5 |
| Truth | 0 | 210 | 7.4 | 37.4 | 22.1 | 15.3 |
| Truth II | 20 | 217 | 6.9 | 36.9 | 21.5 | 15.4 |
| Mixed | 0 | 178 | 11.5 | 36.4 | 21.4 | 15.0 |
| Mender | untested | 213 | 6.1 | 38.2 | 22.3 | 15.9 |

First-down means exclude attempts with no takedown (one Attack attempt). Defense means use the difference of rounded totals. The stronger trial gave Medium the Hard bonus and won 244/256 Mixed fights. Keep the intermediate rule for live testing. Recheck if 36–38 questions still feels long, whether Hard earns enough extra damage for its risk, and how often Cover absorbs the whole hit. See `work/sower-baseline-01.log`, `work/sower-pace-02.log`, `work/sower-pace-04.log` and `work/sower-ui-01.log`.

### Repeat after each balance playtest

Run `python -B tools/analyze_skill_usage.py <PlaytestLogs>` with a log directory or a specific CampaignCombat TSV. Filter with `--hero FutureWarrior --board Jacob` or `--bosses`. Add `--pace` for attack, defense, first takedown and total question counts per formation. Use `python -B tools/test_analyze_skill_usage.py` for parser checks.

With combat logging enabled, skill-choice records the current target, legal question actions, prices and Faith before committing. Availability is target-specific and does not promise a question in every tier. The selection percentage counts affordable offers, including unchosen skills. Uses count resolved answers or recorded utility activations. Skill-impact records net enemy HP lost during resolution, including companions and healing. Delayed effects and follow-ups can happen outside that interval. Some utilities are recorded separately and do not have offer counts. Older files cannot supply those denominators. A dash for the first takedown means none was observed. Older reports infer it from numbered enemies marked Fallen. Treat incomplete fights separately and keep all player data local.

## Defensive Faith playtest after release 86

The local campaign trial grants **1 Faith per correct shared defense question**, after costs, capped at the current maximum. A failed answer, timeout, automatic phase, skipped question or defeated hero earns zero. A curse, active Joseph's Coat at submission or disabled combat recovery also prevents this award. A paid defense still requires the full price. The altar's separate round blessing still applies.

### Four-fight results

All rows use 512 paired starts per armor condition. The arrows compare zero defense recovery with +1. The last three columns average resources among survivors of the fourth fight with +1 and fresh armor.

| Strategy | Broken armor | Fresh armor | HP | Faith | Armor left |
|---|---:|---:|---:|---:|---:|
| Knight, Cleave lowest HP | 180 → 252 | 441 → 473 | 13.04 | 6.92 | 3.51 |
| Knight, Cleave a pair only | 233 → 282 | 464 → 486 | 13.87 | 10.74 | 4.07 |
| Minister, Rebuke and Shield | 120 → 207 | 285 → 419 | 7.13 | 5.84 | 4.84 |
| Minister, Cast Out first, then Rebuke and Shield | 74 → 123 | 192 → 272 | 6.51 | 4.81 | 2.94 |
| Archaeologist, Trap | 77 → 109 | 299 → 346 | 11.47 | 12.45 | 1.52 |
| Archaeologist, Fieldcraft and Trap | 245 → 301 | 480 → 481 | 15.28 | 6.26 | 4.09 |
| Archaeologist, both plus Fault Line | 154 → 198 | 437 → 467 | 12.76 | 5.95 | 2.57 |

- **Knight.** With fresh armor and +1, lowest-HP targeting spent 4 Faith on a single target 1,741 times in 6,328 Cleaves. The alternative picks the lowest-HP legal focus with a neighbor, or attacks normally. The playtest shows the secondary target or a gap before committing and warns about broken armor. A spare remains a manual choice.
- **Archaeologist.** With fresh armor and +1, deploying Fieldcraft reduced pressured strikes per defense question from 0.92 to 0.43 versus Trap alone. Deaths while a log was armed fell from 40 to 7 across 512 starts, with different numbers of Traps attempted. Adding Fault Line whenever Trap was unavailable and a direct threat was pending cost survival in this group. Test saving Fault Line for dangerous attacks before changing its price. No guaranteed decoy interception was added.
- **Minister.** With fresh armor, 151 paired runs gained a fourth win and 17 lost one under ordinary Rebuke and Shield. Spending 6 Faith on Cast Out as soon as two adjacent hosts qualify performed worse here. This group has two dark targets for Rebuke. Test Cast Out timing on other groups before drawing conclusions about its cost.

### Reproduction and limits

Run `InvisibleWars.TriviaBattle.JacobDefenseQA` with the Unity flags above. Compare the `JacobColumns` header and `JacobDefense` rows with [per-fight totals](Jacob_Defense_Trials.tsv). HP, Faith and armor left sum survivors only. Action counts, spending, pressure and setup losses include defeats. Improved and worse count paired fourth-fight outcomes and repeat on each row for that comparison. The pre-integration prototype and the integrated rules produced identical results across all 112 rows in `work/jacob-defense-01.log` and `work/jacob-defense-03.log`.

Use the same level 6 starting resources, enemies, answer distribution and exclusions as the historical trial. This run connects the tactical abilities, takes the first advanced skill for each class, and restarts the answer stream for each fight at seed + 512 × fight index + 30000. A longer fight cannot shift the next fight's answers. Do not compare directly with the older table. These are simulated consecutive contacts, without stops, gear changes, progression, optional Double Strike or prayer. The Minister uses Shield of Faith when affordable against direct attacks. The other heroes Block. Fieldcraft deploys or rebuilds when available, without steel plate. Trap takes priority over Fault Line, which targets the largest pending direct damage. This is one encounter composition with scripted decisions, not a campaign completion estimate.

## Historical baseline

### Reproduction

Run `InvisibleWars.TriviaBattle.JacobSoloQA` in Unity 6000.3.30f1 with `-batchmode -nographics -quit`. Search the editor log for `JacobSolo`. The editor-only trial reads no player files.

Each row uses 512 matched starting seeds. Repeat a level 4 Armed Infiltrator with two level 3 False Messengers and one level 3 Shepherd Ambusher, in the order Infiltrator, Messenger, Ambusher, Messenger. Use campaign formation scaling. Start each class with the Knight's resources capped at class maxima. Carry HP, Faith and armor wear across fights. Reset World Fear to 3 each fight. Sample the observed tier and result counts with replacement, combining attack and defense.

| Difficulty | Correct | Wrong |
|---|---:|---:|
| Easy | 4 | 0 |
| Medium | 73 | 10 |
| Hard | 21 | 11 |
| Very Hard | 27 | 15 |

Focus the lowest-HP available enemy, use the first affordable defense, and use the listed skill when affordable and offered against a group. Otherwise use a basic attack. The trial excludes items, repairs, healing stops, progression and advanced tactics. It measures sustained pressure in repeated encounters. It cannot estimate a player's odds of clearing Jacob.

### Surviving runs out of 512

| Class | Opening armor | Attack policy | After 1 | After 2 | After 3 | After 4 |
|---|---:|---|---:|---:|---:|---:|
| Future Knight | 0 | Basic | 501 | 395 | 181 | 29 |
| Future Knight | 0 | Cleave | 508 | 467 | 333 | 169 |
| Future Knight | 16 | Basic | 512 | 506 | 448 | 315 |
| Future Knight | 16 | Cleave | 512 | 509 | 490 | 438 |
| Minister | 0 | Basic | 229 | 39 | 8 | 0 |
| Minister | 0 | Rebuke Darkness | 420 | 159 | 47 | 14 |
| Minister | 16 | Basic | 447 | 120 | 22 | 3 |
| Minister | 16 | Rebuke Darkness | 509 | 328 | 138 | 57 |
| Archaeologist | 0 | Basic | 492 | 285 | 42 | 0 |
| Archaeologist | 0 | Trap | 501 | 392 | 199 | 71 |
| Archaeologist | 16 | Basic | 511 | 497 | 344 | 110 |
| Archaeologist | 16 | Trap | 511 | 499 | 439 | 292 |

### Original follow-up questions

1. Check how often players enter a board with depleted armor and an unused spare. Test a visible equipment reminder at chapter entry. Keep swapping a player choice.
2. Playtest the Minister changes below on a real route. Compare how often Shield of Faith and Healing Prayer are affordable when needed.
3. Test Archaeologist Fieldcraft and Fault Line alongside Trap. Check whether damage taken during setup explains losses.
4. Check the Knight's Cleave against formations with gaps. It hits one adjacent slot in addition to the focus, so check how often it costs 4 Faith for one hit. Compare better target previews with a new team-up before increasing damage.

### Historical Minister follow-up

The initial Minister policy used Take hit. It understated what a player could do with Shield of Faith. Use `InvisibleWars.TriviaBattle.MinisterCrowdQA` to run a separate comparison with tactical abilities connected. Each row starts 256 four-fight runs in fresh armor. The shield policy selects Shield of Faith against direct attacks whenever affordable. The prayer policy tries Healing Prayer once per fight at half health or below if affordable. There are no stops between fights.

The level 5 change only applies with at least three active foes and no dark targets. Rebuke then hits the selected enemy and the lowest-HP other enemy for the usual 3 Faith and one question. Ties use formation order. It still strikes all eligible dark foes when present. Foes in pits and fallen foes do not count.

| Formation | Policy | Survived four before | Survived four after |
|---|---|---:|---:|
| Two False Messengers | Rebuke, shield and prayer | 150 | 150 |
| Three Shepherd Ambushers plus Armed Infiltrator | Rebuke alone | 1 | 29 |
| Same ordinary group | Rebuke and shield | 59 | 160 |
| Same ordinary group | Rebuke, shield and prayer | 59 | 161 |

The ordinary group replaces both Messengers with Ambushers. Compare changes within a row, since enemy roles also differ between groups. The two-Messenger results were identical across all four policies. Prayer was used only five times in the updated ordinary group with shield enabled. This gives little evidence about healing balance. No player data is changed by either test.
