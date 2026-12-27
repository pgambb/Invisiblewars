# Second Wind · final discovery review

27 December 2026 · Release 100 · a13f3475 · Offline design evidence

[Authoritative Watchman specification](../Watchman.md) · [Results by encounter](Tables.md) · [Two opening misses](Opening.md) · [Cell totals](cells.csv) · [Paired outcomes](pairs.csv)

## Decision

**Keep the approved six-Faith version, the three-HP release minimum and the two-deposit rule for the first playable test.** It is a situational way to trade damage for survival in a long fight. To give the family scene a predictable audience, offer a replay through the existing ability preview system when that work is approved. Keep the real release earned. Preserve the level 13 unlock as more boards are added. The seven-board route cannot predict visibility across the full campaign.

**Scope.** The following results are staged tests on existing encounters. Current route estimates and projected future encounters are separated below. The [shared scope](../../Campaign_Growth_to_Level_15.md) applies to the whole roster.

## Why the old result was 1%

I previously called 1% an activation rate. That was incorrect. **All 576 wounded solo-boss starts reserved eight Faith on the first legal offensive decision. Six released a heal.** All six were ready and used it. The original comparison reproduces across all 18 boss cells by level and accuracy.

| Step at regular accuracy, levels 13–15 | Previous 8 | Current rules at 8 | Approved 6 |
|---|---:|---:|---:|
| Missing health at some decision | 576 | 576 | 576 |
| Affordable and reserved on first choice | 576 | 576 | 576 |
| At least 1 whole HP stored | 456 | 456 | 455 |
| At least 2 whole HP stored | 88 | 85 | 85 |
| At least 3 whole HP stored | 6 | 4 | 4 |
| Manual release | 6 | 4 | 4 |
| Average incoming direct damage while reserved | 12.66 | 12.67 | 12.66 |
| Average actively prevented before the allowance | 2.39 | 2.39 | 2.39 |
| Average damaging phases while reserved | 2.99 | 2.99 | 2.99 |

**The six-point prevention requirement is the bottleneck.** In about three threatening phases the boss presented enough raw force, yet ordinary correct melee Block caught only one point per hit. Passive reductions and armor correctly contributed nothing. A 50% conversion of 2.39 gives about 1.20 HP before rounding. Many fights ended before a third point could be earned. Only seven current starts encountered an exhausted allowance. Earlier activation was impossible in the original group. HP was missing, yet every no-reservation control also won. Players had little survival reason to invest.

Two diagnostic changes isolate the issue. Holding offense choices constant and preferring a legal Dodge increased the six-Faith release rate from 0.7% to **34.7%**. Lowering the floor alone to 2 made 85 hearts ready and allowed 65 releases, **11.3%**, averaging exactly 2 HP. It did not improve survival. Neither diagnostic changes the specification. Favoring Dodge changes incoming damage and subsequent opportunities too. This is a case for showing forecasted prevention on both defenses.

## Is it worth six Faith?

Wounded, Hard, regular accuracy. Each row has 576 matched starts across levels 13–15. Affordable and activation rates are both 100% for every enabled row. HP per start includes zero-use fights. No row reached maximum recovery. Δ damage estimates the extra primary enemy HP Drubles could have removed while charging using the same landed attacks. Q is the mean across all starts. Win Q uses victories only.

| Enemies | Rules | Released | HP mean / median per release | HP per start | Δ damage forgone | Won | Q | Win Q |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| Lone boss | Off | — | — | 0 | — | 100% | 9.54 | 9.54 |
| Lone boss | Previous 8 | 1.0% | 3.33 / 3 | 0.03 | 0.70 | 100% | 9.73 | 9.73 |
| Lone boss | Current 8 | 0.7% | 3.50 / 3.5 | 0.02 | 0.70 | 100% | 9.73 | 9.73 |
| Lone boss | Approved 6 | 0.7% | 3.50 / 3.5 | 0.02 | 0.70 | 100% | 9.71 | 9.71 |
| Boss with support | Off | — | — | 0 | — | 38.7% | 19.57 | 20.29 |
| Boss with support | Previous 8 | 77.6% | 3.48 / 3 | 2.70 | 1.68 | 40.5% | 21.19 | 22.36 |
| Boss with support | Current 8 | 76.9% | 3.46 / 3 | 2.66 | 1.72 | 40.5% | 21.17 | 22.39 |
| Boss with support | Approved 6 | 74.1% | 3.52 / 3 | 2.61 | 1.70 | 41.3% | 21.22 | 22.15 |

The supported-boss version at six saved 52 previously lost fights and lost 37 previously won fights. That is 15 net wins in 576 starts. 466 reached the threshold, 427 got a chance to release. The missing 39 illustrate the risk of waiting for the next decision. The controller can end a fight before then. Small differences between prices should not be treated as definitive rankings.

**At level 15 specifically**, 149 of 192 regular wounded supported starts released at six. Average 3.51 HP, median 3, 2.72 per start. That is about 6% of 59 HP per use. Wins rose from 78 to 85 versus off, and mean questions went from 20.39 to 22.26. Eight produced 88 wins. Six leaves 13/24 and preserves the option of Spirit at five links. I would reserve when a dangerous phase is coming and there is time to use what it earns. In a short duel I would keep the chain. A three-point heal matters most when it changes how many more attacks he can survive. Whether that feels rewarding needs a person playing him.

**When Faith and timing matter.** At zero entry Faith against supported bosses, current 8 was affordable in 75.3%, reserved in 75.3% and released in 1.6%. Current 6 reached 99.7%, 99.7% and 72.0%. The mixed strategy also buys skills. First reservation averaged offensive choice 14.65 at eight versus 6.37 at six among activations. With full HP and normal Faith at six, immediate reservation released in 94.3%. Waiting to fall to three quarters of HP or lower left 100% ever affordable, 94.3% activated and 45.7% released. Entry state and player priorities matter greatly outside the original wounded duel.

**Capacity.** None of the ordinary mixed groups filled the heart. Six of 222,912 main starts did so in other tactics, all favoring Dodge. Fifteen is a safety ceiling at level 15. The early-release policies generally spend before filling it. The simulations cannot tell us how often a player would choose to wait.

## Can wrong answers pay?

**Yes, in particular fights.** The two-deposit rule caps continued charging. It still permits two large deposits before a landed attack. Both can come from correctly blocking projectiles. The Dodge-first script uses Block against projectiles. No wrong answer created immediate recovery or charge in 8,640 offensive and 8,640 defensive pairs. The benefit comes from additional defensive opportunities afterward.

| Wounded, experienced, six reserved | Higher HP and Faith | Mean ΔHP | Mean ΔFaith | Extra questions | Extra armor wear |
|---|---:|---:|---:|---:|---:|
| Bowman, first two Hooks wrong versus correct | 96/141 | +2.06 | +2.10 | 4.39 | 0.91 |
| Bowman, same comparison with Wind off | 5/141 | −0.40 | +1.67 | 4.08 | 0.84 |
| Bowman, prolonged misses versus ordinary answers | 119/141 | +2.26 | +5.61 | 12.21 | 2.09 |
| Warrior, prolonged misses | 41/146 | −2.22 | +4.77 | 11.49 | 2.95 |
| Twin Captors, first attack wrong versus correct | 258/576 | +0.54 | +1.91 | 2.06 | 1.82 |
| Four enemies, prolonged misses | 102/562 | −4.72 | +5.26 | 10.35 | 8.08 |

Deltas compare victories common to both branches. In the two-miss Bowman test, 94 of 141 experienced and 83 of 141 regular starts had already released before the third attack resolved. At regular accuracy, 87/141 gained both resources, averaging +1.76 HP and +2.33 Faith. Some Faith gain remains with the ability disabled because additional correct shared defenses still earn the standard reward. These are exit differences relative to the other branch, not profit relative to battle entry. Refreshing Warning is also attractive in some matchups. Against the Twin Captors it averaged +6.10 HP, −1.54 Faith and +10.18 questions at experienced accuracy.

Across the single-miss probes, an incorrect attack cost 284 wins and rescued 66. Among 7,162 common wins, 911 ended with more of both resources and 17 did so without extra questions or wear. A wrong defense lost 240 and rescued 11. Three of 7,195 common wins ended with more of both, one without additional questions or armor wear. No universal free loop was demonstrated.

**Recommendation for the playable test.** Keep the approved rule. Try the Bowman as a deliberate test case. If players routinely delay on purpose, the smallest separate experiment I would consider is requiring a landed player attack during this reservation before cashing out. That could suppress useful emergency heals too. It has not been adopted or tested. Leave shared Faith awards, enemy accuracy and attack counts alone.

## Bypass checks

- In the offline controller the allowance lives for the encounter, outside the toggle. There were 4,658 cancellations, 3,627 subsequent activations and 3,083 reactivations while already at the two-deposit limit. A cancel erased healing, restored only maximum Faith, retained force and retained the spent allowance. The study asserted the new price and unchanged state on immediate re-entry. Across all main tactics 46,903 activations froze a positive offensive balance.
- 1,852 positive-prevention phases selected Stand Firm or Unshakeable while already at the limit. Defensive phases were checked for allowance changes beyond their single eligible deposit. Only landed physical offense resets it. Returns and passive damage use the terminal hit path. A later hit on an extra target cannot accumulate extra allowances. No tested bypass through countering, failed answers or cycling.
- [BoardSaves](../../../Invisible%20Wars/Assets/Scripts/Presentation/BoardSaves.cs) restores chapter entry and abandons the attempt. [CampaignSaveStore](../../../Invisible%20Wars/Assets/Scripts/Presentation/CampaignSaveStore.cs) stores campaign state. The [Joseph exception](../../../Invisible%20Wars/Assets/Scripts/Presentation/JosephDialogue.cs) is post-battle. There is no current path to preserve a live heart while refreshing its allowance. Reloading a prior checkpoint can replay an encounter with its original resources and lose subsequent gains. This was source inspection only. No user save was opened and no Watchman runtime exists. Require an isolated checkpoint/retry test before integration. Any future mid-battle resume must restore the complete state atomically.

## Current seven-board route estimates through Nebo

The current [score ladder](../../../Invisible%20Wars/Assets/Scripts/Rules/HeroOccupation.cs) unlocks level 13 at 252,000. The [seven-board progression scenarios](../../Archived/Progression_Audit_8cf15c6.md) estimate 54,925 for a fast route, 172,475 for mixed and 288,049 for a sweep. The audit is historical. Its draft ladder matches the current thresholds used here. The [Psalmist schedule](../../Psalmist/Pass4/Review.md) also reaches Nebo at level 10. These are illustrative routes, not a distribution of players.

- **Expect zero Second Wind cinematics on the representative mixed run through Nebo.** A short route also has zero. The family photo still appears in the origin. Earlier numerical level 15 results are conditional on actually reaching that level.
- **Illustrative sweep at level 13.** Take a fresh Twin Captors fight and supported Nebo, 192 starts each, regular Hard. At six with early reservation, 10/192 and 183/192 released respectively. That is 1.005 expected release scenes if both are attempted. With independent starts, about 95.6% see at least one full scene and 5.0% see a subsequent shortened one. If reservation waits for HP at or below 75%, supported Nebo alone drops to 84/192, 43.8%. A sweep may include other contacts. Carryover, retries, skipping and personal choices can change these numbers.
- For reach, consider a voluntary, clearly marked rehearsal through the existing character ability viewer, available to owners of the special edition even below unlock. A replay should never set the real first-release flag. The origin already provides a natural emotional introduction. Keep the first genuine scene distinct. No numerical buff or new cutscene was produced.

## Future encounter projections

More boards will follow Mount Nebo. Lifetime appearances are unknown. Keep the six-Faith configuration at level 13 and the deliberate-miss tests above. [Future encounter scenarios](../../CharacterTrials/README.md) separately model stronger enemies, lieutenants, sub-bosses, solo and supported bosses and longer encounters. Their artificial starts do not predict how often these situations occur.

## Reproduction and limitations

Run from the repository root with Git, Python 3.13 and .NET 9. Stop on failure. [prepare.py](prepare.py) reuses [Pass 3](../Pass3/Methods.md), the Psalmist offline shim and the pinned combat snapshot. It creates a scratch study under work/watchman-pass4. No Unity session, live configuration, question content or player data. [tables.py](tables.py) checks seed coverage, release caps and the historical comparison. [opening.py](opening.py) checks the separate short-miss pairs.

~~~powershell
python -B planning/Watchman/Pass4/prepare.py
Push-Location work/watchman-pass4
dotnet build Study.csproj -c Release
dotnet bin/Release/net9.0/Study.dll 192 focused.csv
dotnet bin/Release/net9.0/Study.dll 192 opening.csv 4
Pop-Location
python -B planning/Watchman/Pass4/tables.py
python -B planning/Watchman/Pass4/opening.py
~~~

The 1,161 main groups of 192 and 13,824 opening starts total **236,736 focused trials**. All completed. No new peer sweep. Repeated seeds across policies are matched alternatives. All Hard, 55%, 80% and 93% accuracy as before. Wounded starts at half HP rounded up. Fresh starts at full HP, level + 4 Faith. Zero starts at full HP and no Faith. Levels 13–15 replay Wilderness fixtures. Host is a supported boss, Boss the same chapter isolated, Route the paired Captors. Identical starts can diverge in future attacks, rewards and random draws.

Use the previous Mixed policy. Reserve when first affordable, release on the first later decision with at least three HP and some missing health. Legacy restores the prior 8-Faith policy, no deposit limit and prior counter cap. Current 8 changes only cost relative to approved 6. Late waits for injury. Wait delays release as in the earlier study. DodgeMixed prefers legal Dodge with the same offensive priorities. Threshold tests two whole HP. Cycle and CounterCycle cancel and try to re-enter at the limit. Farm and Stall try wrong Hooks or Warning during up to six opening attack choices while charging. Compare to the same release timing and defense style. Atk and Def pairs force one answer in each direction. Opening tests force the first two attempted Hooks in each direction with prompt release. All other rules follow [the inherited fixture definitions](../Pass3/Methods.md).

Affordability counts any valid exposed decision meeting the price before use. Activation counts starts with at least one reservation. Incoming and prevented are means while reserved. Blocked counts starts with an exhausted allowance rejecting positive credit. The damage estimate carries a parallel offensive balance through eligible defenses and computes the primary HP difference on the same landed strikes including cover, wards and remaining HP. It can include a delayed pre-existing charge that is still available later. It excludes later retargeting, timing and altered upgrades. Chain spent instead records gross points consumed over the entire encounter. These measures must not be added together.

Cell columns are sums except identifiers and the two count histograms. rest, discharged and unspent are hundredths. firstReserve uses one-based offensive decisions. Paired HP, Faith, questions, wear and healing totals divide by common victories. Some grouped samples are small. These tests check rules and examples of incentives. They cannot determine actual usage, player enjoyment or shipping save compatibility.
