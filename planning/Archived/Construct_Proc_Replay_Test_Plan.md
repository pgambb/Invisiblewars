# Construct test plan and personalized replay results

## Answer profile

Eleven local Genesis playtest logs contributed 305 matched question/answer pairs. Each match required the same tier and question ID. Unanswered prompts were excluded. The observations came from Bible Scholar (250) and Minister (55). The same player profile is projected onto the three other classes. The profile file retains only the action, tier and outcome.

| Action | Easy | Medium | Hard | Very Hard |
|---|---:|---:|---:|---:|
| attack | / | 3/3 | 13/14 | 116/144 |
| defense | 46/48 | 45/50 | 28/30 | 10/14 |
| counterattack | / | / | / | 2/2 |

Cells are correct/attempted. No observed Easy attacks. The two Very Hard counter answers enter the attack pool. Each simulated question samples a legal (tier, outcome) pair with replacement from the matching action pool. Attack, defense and combat use separate random streams. This preserves observed difficulty preference and accuracy in expectation; it does not reproduce individual question order, learning, hesitation or the decision to counter.

## Repeatable plan

1. Validate telemetry and freeze the anonymous answer profile. Keep difficulty and correctness paired. Do not invent successes for an unobserved tier.
2. In the standalone Construct, run seeds 1?100 for each class at levels 1, 2, 3, 6 and 15 against each of four fixtures. Use the ordinary Tabletop Faith recovery and Playtest rules. Record every result and fail the suite if a fight exceeds 250 questions.
3. Hold equipment at +0, initial World Fear at 20 and HP at the class maximum. Give 3 starting Faith, or 1 for Prodigal Son. Compare a 16-HP level-1 Warrior, a 24-HP level-5 Eden boss, and a 26-HP level-6 Cinder with and without his authored resistance. Fixed HP and selected loadout inputs isolate these encounters. These are controlled trials rather than board-route forecasts.
4. Use ordinary hero attacks and take a legal paid class reaction whenever offered. Otherwise use ordinary block, or dodge for the Scholar or when block is unavailable. Keep natural enemy announcements enabled. Measure wins, question counts, Faith, actual interruptions, criticals and Veil casts. Match seeds and answer pools across variants. After an interrupt changes an encounter, later decisions may diverge.
5. Separately force every percentile from 0 through 99 at all five hero levels. Verify exact boundaries, immunity, level gates, current vs original boss resistance, cost and effect timing. Run existing Unity Tabletop regressions as well. A forced roll covers the rule; naturally observed frequencies measure play impact.

## Full-fight results

Each cell is wins out of 500 across five classes, followed by median attack plus defense questions across wins and losses. Fewer questions can also mean earlier defeat.

| Hero level | Genesis Warrior | Eden boss | Cinder | Cinder without resistance |
|---:|---:|---:|---:|---:|
| 1 | 413/500 / 8 Q | 0/500 / 12 Q | 2/500 / 11 Q | 2/500 / 11 Q |
| 2 | 464/500 / 9 Q | 10/500 / 15 Q | 14/500 / 12 Q | 14/500 / 13 Q |
| 3 | 485/500 / 9 Q | 189/500 / 16 Q | 116/500 / 15 Q | 118/500 / 15 Q |
| 6 | 499/500 / 9 Q | 341/500 / 19 Q | 272/500 / 19 Q | 277/500 / 19 Q |
| 15 | 500/500 / 4 Q | 500/500 / 9 Q | 500/500 / 9 Q | 500/500 / 9 Q |

### Cinder vs. the Scholar

| Hero level | Rebukes landed/attempted | Control | Wins/100 | Control wins/100 |
|---:|---:|---:|---:|---:|
| 1 | 221/452 | 253/458 | 0 | 0 |
| 2 | 282/511 | 325/533 | 0 | 0 |
| 3 | 336/583 | 382/599 | 13 | 15 |
| 6 | 481/685 | 527/691 | 49 | 54 |
| 15 | 311/337 | 322/337 | 100 | 100 |

### Cinder by class at intended level 2

| Class | Wins/100 | Median questions | Class reactions used |
|---|---:|---:|---:|
| FutureWarrior | 0 | 16 | 0 |
| BibleScholar | 0 | 11 | 511 |
| Archaeologist | 0 | 9.5 | 0 |
| Minister | 14 | 25 | 1550 |
| ProdigalSon | 0 | 10 | 151 |

## Coverage and remaining playtests

- Standalone boundary checks exercise Rebuke, ordinary enemy criticals, both Pitch Walls, Ember Mantle contact and ranged safety, extinguishing, Steal and Escape, level-six readiness, ally readiness, captured Shield Pin, Scan and Scan immunity, and lethal Minister resurrection. The sweep also resolves passive and active Fieldcraft, backpack dodge, Double Strike, Call Fire Down and Ferocious Taunt. It checks generic boss activation and the question twist threshold. The sweep also checks advanced proc chance accessors, hard/easy shield odds, storm shock and False Truce odds, and world activation/secondary/trap defense odds.
- The existing Unity suite covers Veil windows and cooldown, interrupt payment and cancellation, knock-on reactions, protected vs exposed shock, initiative, counters, criticals and chapter Guard.
- Rule-level tests can exercise world formulas inside the Construct. On a real board still verify Slowed preview vs movement, enemy interception, Unnatural Night eligibility, trap resolution, and the displayed percentages. For Legacy, verify ward openings, idle retries, False Truce retaliation after a guarded hit, and the binary-question twist through the real UI. For all modes, visuals, audio, pointer input and perceived fairness require a human pass.
- The level-2 Scholar lost every Cinder trial in both variants. Removing five points of resistance improved interruption frequency without producing a level-2 victory in this policy. Test full starting Faith, stage gear, selective reactions and paid offense before using these wins to change boss HP. The sample has only 14 Very Hard defense answers and no independent Knight, Archaeologist or Prodigal telemetry.

## Reproduce

From the workspace, run the locally built Construct with the two paths below. The command uses an isolated simulator and writes one row per fight.

~~~powershell
& "Invisible Wars/Builds/The Construct/The Construct.exe" -batchmode -nographics -procReplay "E:/InvisibleWars/planning/Construct_Answer_Profile.tsv" "E:/InvisibleWars/work/proc-replay-results.tsv" -logFile "E:/InvisibleWars/work/proc-replay-player.log"
~~~

[Anonymous replay profile](../Construct_Answer_Profile.tsv) / [Per-fight results](../Construct_Proc_Replay_Results.tsv)
