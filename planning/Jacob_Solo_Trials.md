# Jacob and Esau solo trials — 25 December 2026

The recorded level 6 Future Knight entered an encounter at 25 HP, 15 Faith, World Fear 3, weapon +1 and armor +2 with **0/16 durability**. The chapter save also held a 16/16 spare of the same rank. Combat logging stopped at formation, so the actual damage, skills used and cause of defeat are unknown. Coverage recorded 125 correct answers in 161 enemy questions across the chapter, plus one correct board event.

## Reproduction

Run `InvisibleWars.TriviaBattle.JacobSoloQA` in Unity 6000.3.30f1 with `-batchmode -nographics -quit`. Search the editor log for `JacobSolo`. The editor-only trial reads no player files.

Each row uses 512 matched starting seeds. Repeat a level 4 Armed Infiltrator with two level 3 False Messengers and one level 3 Shepherd Ambusher, in the order Infiltrator, Messenger, Ambusher, Messenger. Use campaign formation scaling. Start each class with the Knight's resources capped at class maxima. Carry HP, Faith and armor wear across fights. Reset World Fear to 3 each fight. Sample the observed tier and result counts with replacement, combining attack and defense.

| Difficulty | Correct | Wrong |
|---|---:|---:|
| Easy | 4 | 0 |
| Medium | 73 | 10 |
| Hard | 21 | 11 |
| Very Hard | 27 | 15 |

Focus the lowest-HP available enemy, use the first affordable defense, and use the listed skill when affordable and offered against a group. Otherwise use a basic attack. The trial excludes items, repairs, healing stops, progression and advanced tactics. It measures sustained pressure in repeated encounters. It cannot estimate a player's odds of clearing Jacob.

## Surviving runs out of 512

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

## Next checks

1. Check how often players enter a board with depleted armor and an unused spare. Test a visible equipment reminder at chapter entry. Keep swapping a player choice.
2. Playtest the Minister changes below on a real route. Compare how often Shield of Faith and Healing Prayer are affordable when needed.
3. Test Archaeologist Fieldcraft and Fault Line alongside Trap. Check whether damage taken during setup explains losses.
4. Check the Knight's Cleave against formations with gaps. It hits one adjacent slot in addition to the focus, so check how often it costs 4 Faith for one hit. Compare better target previews with a new team-up before increasing damage.

## Minister follow-up

The initial Minister policy used Take hit. It understated what a player could do with Shield of Faith. Use `InvisibleWars.TriviaBattle.MinisterCrowdQA` to run a separate comparison with tactical abilities connected. Each row starts 256 four-fight runs in fresh armor. The shield policy selects Shield of Faith against direct attacks whenever affordable. The prayer policy tries Healing Prayer once per fight at half health or below if affordable. There are no stops between fights.

The level 5 change only applies with at least three active foes and no dark targets. Rebuke then hits the selected enemy and the lowest-HP other enemy for the usual 3 Faith and one question. Ties use formation order. It still strikes all eligible dark foes when present. Foes in pits and fallen foes do not count.

| Formation | Policy | Survived four before | Survived four after |
|---|---|---:|---:|
| Two False Messengers | Rebuke, shield and prayer | 150 | 150 |
| Three Shepherd Ambushers plus Armed Infiltrator | Rebuke alone | 1 | 29 |
| Same ordinary group | Rebuke and shield | 59 | 160 |
| Same ordinary group | Rebuke, shield and prayer | 59 | 161 |

The ordinary group replaces both Messengers with Ambushers. Compare changes within a row, since enemy roles also differ between groups. The two-Messenger results were identical across all four policies. Prayer was used only five times in the updated ordinary group with shield enabled. This gives little evidence about healing balance. No player data is changed by either test.
