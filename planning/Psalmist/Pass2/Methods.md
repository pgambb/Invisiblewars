# Trial protocol · Second pass

[Review](Review.md) · [Input brief](Brief.txt) · [Feedback](Feedback.txt) · [Trial viewer](Trials.html) · [Results](results.csv) · [Initiative detail](by_initiative.csv)

## Reproduce

From the repository root with Python 3, Git and .NET 9, using Release 98 encounter and ability JSON resources. Use a fresh output folder for a clean run. The scratch directory is work/psalmist-pass2. Regenerating results replaces only the study's derived files.

```powershell
python -B planning/Psalmist/Pass2/build.py
dotnet build work/psalmist-pass2/Test.csproj -c Release
dotnet work/psalmist-pass2/bin/Release/net9.0/Test.dll 128 work/psalmist-pass2/trials.csv
python -B planning/Psalmist/Pass2/summarize.py
python -B planning/Psalmist/Pass2/viewer.py
```

The harness reads C# rules at commit c0674b7b into a disposable .NET build. It uses local encounter and ability JSON through a small offline resource adapter. No Unity project files, saved games, settings or question banks are written. Correctness comes from synthetic random draws. The proxy occupies an unnamed numeric value only inside the experiment. Its campaign menu is bypassed because HeroOccupations.Action has no sixth entry.

`build.py` instruments only scratch copies. `Sim.cs` supplies the experiment. It reuses Release 98's tactical planner, roles, HP scaling, damage budgets, attacker limits, answering and initiative, skill legality for the five heroes, weapon rolls, Guard, Soak, armor, targeting, ward and hit logic. It adds an offline spell branch, Resonance bonuses, a pre-armor protection pool, a few counters and phase-end effects. Cold data caches are primed before parallel runs. The first eight seeds of each condition were repeated. All 49,368 corresponding rows matched. Rule checks cover healing, caps, one shared pool, refresh exclusion and missing-source behavior.

## Matchups

Each level × scene × accuracy × applicable policy uses 128 seeded starts. The same encounter and answer streams are reused across policies. Different actions can consume different combat rolls. Initiative starts naturally in either order, then follows the existing reroll rules with answers recorded at half-time. Each matchup contained both orders. The two initiative subgroups have different seeds.

| Hero level | Ordinary roster | Route example | Weapon / armor | Base Faith for study |
| --- | --- | --- | --- | ---: |
| 1 | Genesis | Genesis pair | +0 / +0 | 6 |
| 3 | Noah | Genesis trio | +1 / +1 | 8 |
| 5 | Abraham | Noah group | +1 / +2 | 10 |
| 7 | Jacob | Abraham group | +2 / +2 | 12 |
| 10 | Joseph | Joseph group | +3 / +3 | 15 |
| 12 | Joseph | Captor pair fixture | +4 / +4 | 17 |
| 15 | Joseph | Captor pair fixture | +4 / +4 | 20 |

The equipment ranks are plausible snapshots, not guaranteed drops. Each starts intact with standard traits unless marked. Use existing 10/15/20/26/32 durability and weapon upgrade formulas. Default World Fear 23. Base Faith follows the proposed fresh-start curve for comparison. This does not specify replenishment between fights. Every fight starts independently.

- One through Four use ordinary encounter rosters, level draws and lower-level supports. Sizes outside the live level cap are controlled stress tests. Mixed combines a lieutenant, mender and guardian. Lt and Sub isolate rank 1 and 2. Route uses the usual group limit or two 14-HP level 8 captor stand-ins without bespoke coordination. The level 1 single/pair comparison uses the One and Two scenarios only.
- Boss uses a solitary invoker with chapter HP. Host uses BossFormation with two supports, seed-based Lion/Spirit substitutions and 80% leader HP. Level 10 and later use the Wilderness boss. Earlier bosses use the ordinary chapter in the table. The encounter tests use the tactical rank and role planner, including preparations, powers, shields, healing, curse and drain when legal. The complete campaign battle book, chapter scripting, wave transitions, saved conditions, special ranks and scripted support behavior are absent. Level 1 boss tests are intentionally outside progression.
- Level and scenario combinations have equal weight in pools. They are not weighted by campaign encounter frequency. Each independent 128-start proportion has sampling uncertainty of up to about nine percentage points at a conventional 95% interval near 50%. The same seeds are reused. Do not treat the total as independent player observations.

## Answer and action policy

| Profile | Easy | Medium | Hard | Very Hard |
| --- | ---: | ---: | ---: | ---: |
| Learning | 80% | 69% | 55% | 40% |
| Regular | 95% | 88% | 80% | 65% |
| Expert | 99% | 97% | 93% | 86% |

All ordinary attacks and defenses use Hard. Restoration sweeps vary only that cast's tier. Difficulty profiles are assumptions. Separate random streams control offense, defense, Harmony, Echo and the stones. Selah uses free Dodge if legal, otherwise the generic one-point fallback Block. Harmonic Barrier, Discord, Refrain, Midnight Praise, Jericho, David's Melody, Song of Moses, items, Gifts and story helpers are excluded to isolate the requested choices. The study cannot measure her full toolkit.

- Judgment casts or renews the song when affordable, otherwise plays Resonance. At five notes it spends Finale only if the raw 6/3 damage projects a clear. It ignores mitigation for this estimate. Hold never spends. Spend prioritizes it immediately. Refuge uses the defensive song and selective Finale. Switch attempts Judgment three rounds after starting Refuge. Restore prioritizes Hard Restoration when wounded and otherwise follows Judgment. RushP casts Restoration on cooldown even when healthy, otherwise uses Resonance or selective Finale without a song.
- P0, P1 and P2 are the original, reduced and second Restoration formulas. T1–T4 specify the four tiers. Two-target compensation rounds damage down. Single-target compensation doubles it. Three full cooldown rounds follow an attempt. Resolve active damage through Hit without physical Soak or individual interception for area attacks. Retain ward mitigation. Sum actual HP removed by the cast only, then round healing up once. The 40% cap rounds down.
- Choir and Ultimate add the named ability to Judgment. The ultimate is attempted at the first eligible selection and consumes the opportunity even on failure. On success it rounds 30% HP to nearest, clears modeled Curse, refreshes a song and fills notes. The choir's six-round cooldown follows the attempt. Its casting action never pulses. It can heal on defense later that round.
- Basic and BasicZero use only Resonance with passive effects. Zero, Half and Full are Judgment with zero, half study Faith or full capacity. Broken starts without remaining armor. Hurt variants start at half HP rounded up, three-quarters armor wear rounded down. HurtZero also starts at zero Faith. HurtRestore at level 1 falls back to Judgment.
- OneSilence and OneStun inject one fresh status after the first eligible enemy phase from round 2 onward. Silence and Stun repeat on rounds 1, 5, 9 and so on if a source acts. On/Off toggles the stones. An explicit refresh is attempted each time to check deduplication. Prefer a curse, drain or preparing source, otherwise the first pending actor. Dead sources cannot transfer bonus damage. Activation is tested only after a surviving phase. Silence permits only Resonance for the next offense. Stun skips that action and its question. A disabled singer loses song benefits until that action ends unless the stones sustain them. Timer expiry continues. The barrier applies to the next enemy phase. These forced events do not project the game's natural status rates.
- The five peers receive the same study ranks, start Faith clipped to their own caps and answer profile. Each selects from legal affordable Fire, Cleave, Darkness, Truth, Trap, Flurry, Light and Dodge in order, skipping lone-target Cleave and Knight Dodge. Otherwise basic attack or block. Scholar has Elior. Prodigal attempts tactical calls. No campaign escort or other advanced optimization. These scripts are reference points, not optimal class play.
- Target the weakest available foe subject to taunt. One note per answered question, with one possible Harmony bonus. One first-note Faith award. Correct attacks extend active songs before the end tick. Finale clears notes on success before Judgment ticks. Damage over time cannot trigger Echo or grant questions or Faith. Echo floors half actual damage and picks the healthiest other target. Extra spell Faith comes only from stated refunds. All actions pay on attempt. Round closure and effects are modeled outside the campaign book. No audio or timing side effects.

## Reading the exported files

`results.csv` includes exact fixture rows plus pools. Filter **group = fixture** before combining exact rows. Never sum overlapping pools. `above1` pools boss fixtures above level 1, `genesis` combines the two ordinary level 1 sizes, `byScene` pools levels and `byOrder` appends H or E to the scene. Some abilities are available at fewer levels. `by_initiative.csv` contains only individual matchups split by initial order. The interactive file embeds its own data.

Win rate includes all starts. A timeout means the fight remained unresolved after 160 phases. WinRounds, winQuestions, winHP and winFaith cover victories only. Other averages include losses and timeouts. Prevented sums direct strike reduction in sampled defense, armor and the pooled protection counters. It excludes unattempted attacks. Healed is Selah's actual recovery. Spell-specific peer measures are omitted where unavailable. Early deaths precede two offensive attempts, including misses but excluding skipped turns. FirstSongHeldPct conditions on a successful round-one song and counts survival of that cast to the end of the fight including its final tick. RoundsPerCast measures completed rounds with a song on the clock divided by successful casts. A mid-round kill can omit a partial round. BandPct and FinalePct count fights with at least one successful activation. Ready measures availability at an offensive selection. Finite scripted trials cannot directly measure player reluctance or enjoyment.
