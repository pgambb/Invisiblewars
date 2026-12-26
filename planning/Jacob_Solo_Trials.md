# Jacob and Esau solo trials — 25 December 2026

The recorded level 6 Future Knight entered an encounter at 25 HP, 15 Faith, World Fear 3, weapon +1 and armor +2 with **0/16 durability**. The chapter save also held a 16/16 spare of the same rank. Combat logging stopped at formation, so the actual damage, skills used and cause of defeat are unknown. Coverage recorded 125 correct answers in 161 enemy questions across the chapter, plus one correct board event.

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
