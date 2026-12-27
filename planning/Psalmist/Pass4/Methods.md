# Pass 4 | Isolated comparisons

[Findings](Review.md) · [Approved prototype boundary](Prototype.md) · [Pass 3 encounter schedule](../Pass3/Methods.md)

## Reproduce

Use the repository root, Python 3, Git with commit c0674b7b, the Release 98 encounter resources and .NET 9. Keep Pass 2 and 3 source files available. Scratch C# and raw rows are generated under work/psalmist-pass4. No dependency on Unity editor sessions, player saves, historical logs or trivia content. All answers are synthetic outcomes.

```powershell
python -B planning/Psalmist/Pass4/prepare.py
dotnet build work/psalmist-pass4/Test.csproj -c Release
dotnet work/psalmist-pass4/bin/Release/net9.0/Test.dll 512 work/psalmist-pass4/trials.csv
python -B planning/Psalmist/Pass4/summarize.py
dotnet work/psalmist-pass4/bin/Release/net9.0/Test.dll 1024 work/psalmist-pass4/probe.csv probe
python -B planning/Psalmist/Pass4/probe.py
python -B planning/Psalmist/Pass4/verify.py
```

The scripts reuse the previous offline copy builder and replace the test policies and effects within that copy. Effects.cs and Trials.cs are fragments of the offline harness. The game project never imports them. The release rules resolve combat, with study-only hooks for the numerical Selah proxy, damage attribution and barriers.

## Read the results

- [outcomes.csv](outcomes.csv) includes level, policy, variant, encounter, profile and start. Host is a boss with two supports. Route uses the board's ordinary formation, Egyptian Chariot or paired Captors. Path pools levels 4, 6, 7, 8, 9 and 10. All pools 4 through 15 with equal starts per level. Above 10, repeated Wilderness fixtures are stress tests. Reverse gives Crescendo priority over Refuge on level 6+ only. Compare the same levels when reviewing it.
- [campaign.csv](campaign.csv) sums expected activations over the six Path boards. For each board, add the mean per boss and the mean per route fight multiplied by the assumed contact count. The retry sensitivity divides each term by its corresponding win rate before summing. This assumes independent fresh attempts until a win. All columns count both types of stone activations. Five contacts per board is a scenario assumption. No campaign length or live frequency is inferred from the pooled battles.
- [misplays.csv](misplays.csv) compares the ordinary stochastic policy, one forced miss and a forced correct answer at the same decision. The first two win rates use all starts. The matched right/wrong rates use only seeds that reached the decision. Positive question deltas mean the miss took longer among pairs with two wins.
- [defense.csv](defense.csv) narrows this to two defensive situations and includes a control with Praise disabled. HP and Faith changes are miss minus correct on shared wins. The no-Praise control is limited to the same reached seeds as Praise alone. Both has its own matched seeds because Reprisal changes the fight.

Median and nearest-rank 90th percentile questions are for victories. HP and Faith are absolute means on victories. Abilities per start include losses and no-trigger encounters. Gain and lost are paired outcome flips versus the same starting baseline, or correct answer for the miss experiments. Positive delta_q_both_won means the candidate took longer than baseline. The engine's Questions increment is checked at every step, including automatic phases. A ceiling of 160 steps identifies unresolved fights separately.

## Controls

Use the same battle seeds, gear, world Fear 23, class-specific full HP and identical starting Faith (level + 2) as the comparable Pass 3 cells. Selah's real level-one start remains 6/12 with 10/10 armor. All test levels are 4 or higher. Use Hard questions at 55%, 80%, 93% and 100% accuracy on offense and defense with separate seeded streams. The perfect profile is a stress control. Existing peers run on the first three profiles with the same simple Pass 3 priorities. Only the chosen sustained song, basic Resonance, selective finishing Finale, Echo, notes and relevant passives are exercised for Selah. These controlled policies leave room for build optimization. No restoration casts, consumables, advanced loadouts, carryover, human timing or new hostile disables are introduced.

Full uses intact armor. Worn uses half HP rounded up and approximately a quarter of armor. Low starts at floor((maximum HP − 1) / 4) with intact armor. Worn and Low use regular accuracy. Existing Pass 3 full and worn cells matched on baseline wins and activations. Peer wins, median and p90 matched the prior study. Armor, shields and barriers resolve before the positive hostile HP loss hook. The trial has no self-costs or maximum HP mutations. Future integration must explicitly classify those separately. The test fixtures have no natural incapacitations. The inherited isolated validation covers status refreshes and absent-source damage. Live multi-effect action deduplication remains a prototype acceptance test.

## Experimental interpretations

**Interrupted Praise** uses the first actual five-note loss due to an incorrect answer from level 4. The level 13 grace is applied before checking. A qualifying loss consumes the opportunity even if cooldown prevents a roll. An emergency attempt on that same resolution has priority even on failure. Normal incorrect-answer consequences resolve before a 25% independent roll. A dead hero or ended fight cannot retaliate. A success shares the R+4 readiness rule. The group pulse deals 1 at levels 4–7 and 2 at levels 8–15. A miss has no responsible enemy for the Greater primary bonus. Barrier is 2 or 4 at level 14+, expiring after the next enemy phase. No lost notes or Faith are restored. No song time is added.

**Divine Reprisal** counts actual absorption by Refuge first from level 6. Its phase protection remains 2 or 3. The separate one point for four notes, Rock Band barrier, armor and dodged damage contribute nothing. Charge caps at 4. A correct basic attack must remove primary HP. Apply a separate flat 2 to a surviving primary, then clear charge only if some bonus landed. A miss, completely absorbed hit or already lethal basic leaves it banked while the song lasts. The strike supplies the only note, Faith and Echo opportunity. Echo uses the original pre-bonus loss. No second critical roll. Expiry and replacement clear the bank. The alternate protection-order test changes attribution alone.

**Intentional misses** force one answer only once five notes, spent or unavailable Unbroken Praise, an unused opportunity and a ready cooldown coincide. The policies choose first offense, first defense, offense against three or more opponents, or defense without a direct strike. The extra tests require active Refuge and either all living enemies within the unwarded half-pulse range (Finish) or one surviving attacker with listed direct damage no greater than the combined shield (Shield). Listed damage alone cannot guarantee safety. Normal answer streams still advance on forced choices. Resulting enemy actions, targets and random draws can diverge. Pooled evidence can identify a local incentive. It cannot prove optimality over every possible fight.
