# Selah Bennett | Final prototype review

> **[Campaign scope](../../Campaign_Growth_to_Level_15.md).** This review covers the content and rules available at its review date. The seven developed boards reach Mount Nebo. High-level fixtures are staged tests. Later boards are planned and full-campaign usage remains unknown. Preserve unlocks through level 15.

**Recommendation for Peter** — Test **Divine Reprisal alone** in the playable prototype, subject to approval. Leave Interrupted Praise out. Reprisal trims the longest fights and preserves the reason to choose Judgment. Interrupted Praise makes the stones more visible, but sometimes gives a player a reason to miss a question on purpose.

[Approved rules and preview design](Prototype.md) · [Test method](Methods.md) · [All encounter outcomes](outcomes.csv) · [Campaign estimates](campaign.csv) · [Deliberate misses](misplays.csv) · [Defense controls](defense.csv)

The approved baseline includes the emergency opportunity, including Selah entering below 25% HP. Both new enhancements remain experiments. All results come from isolated numerical trials against the Release 98 rules. Nothing here changes a playable character.

## Jacob's boss | Level 7, regular accuracy

512 matched starts per row against the Sower of Strife with two supports. Each victory counts all resolved offensive and defensive questions. HP and Faith are averages among winners.

| Song and variant | Wins | Median | 90th percentile | HP | Faith | Stone activations per start |
|---|---:|---:|---:|---:|---:|---:|
| Refuge, approved | 500/512 | 54 | 69 | 12.79 | 29.86 | 0.100 |
| Refuge + Interrupted Praise | 498/512 | 53 | 67 | 12.99 | 29.88 | 0.340 |
| **Refuge + Divine Reprisal** | **502/512** | **47** | **59** | **13.71** | **29.87** | **0.064** |
| Refuge + both | 506/512 | 47 | 59 | 13.73 | 29.84 | 0.301 |
| Judgment, approved or Reprisal | 385/512 | 22 | 26 | 6.67 | 24.97 | 0.494 |
| Judgment + Praise or both | 389/512 | 22 | 26 | 6.83 | 24.91 | 0.643 |

**Reprisal saves seven questions at the median and ten at the 90th percentile.** Among pairs that won both ways it saved 6.96 questions on average. It converted five defeats and lost three earlier wins. That small difference gives little reason to claim a survival improvement here. The extra damage averaged 8.48 HP across 4.32 successful releases per start.

I counted Refuge protection first within its shared pool with Crescendo. Spending Crescendo protection first instead gave **47 / 60** questions and the same 502 wins. The pacing result held under both interpretations. On Jacob even the faster Refuge still runs longer than Prodigal Son's 43-question median. Its 59-question upper tail is now close to his 60.

## Campaign comparison

The six supported bosses are Noah at 4, Abraham at 6, Jacob at 7, Joseph at 8, Moses at 9 and Nebo at 10. The table uses 3,072 starts per song and variant for each encounter type at regular accuracy, with full starting HP and armor. The first campaign board comes before unlock in this schedule. The level 11–15 stress tests are separate.

| Policy | Route win | Route median / p90 | Route HP / Faith | Boss win | Boss median / p90 | Boss HP / Faith |
|---|---:|---:|---:|---:|---:|---:|
| Refuge, approved | 99.97% | 13 / 21 | 20.67 / 19.60 | 98.40% | 36 / 55 | 15.37 / 30.30 |
| Refuge + Praise | 99.97% | 13 / 21 | 20.71 / 19.44 | 98.40% | 36 / 54 | 15.52 / 30.25 |
| Refuge + Reprisal | 99.97% | 12 / 20 | 20.75 / 18.79 | 98.57% | 34 / 49 | 15.79 / 29.98 |
| Refuge + both | 99.97% | 12 / 19 | 20.77 / 18.69 | 98.83% | 33 / 48 | 15.88 / 29.91 |
| Judgment, approved | 99.97% | 9 / 13 | 18.00 / 12.45 | 82.32% | 20 / 26 | 8.42 / 23.03 |
| Judgment + Praise | 99.97% | 9 / 13 | 18.03 / 12.44 | 82.98% | 20 / 26 | 8.60 / 22.94 |
| Judgment + Reprisal | 99.97% | 9 / 13 | 18.00 / 12.45 | 82.32% | 20 / 26 | 8.42 / 23.03 |
| Judgment + both | 99.97% | 9 / 13 | 18.03 / 12.44 | 82.98% | 20 / 26 | 8.60 / 22.94 |

**Does Refuge overtake Judgment?** No. At every one of 120 comparable level, encounter, accuracy and starting-condition combinations from level 6 onward, Refuge with Reprisal had both a higher median and a higher p90 than Judgment. All 120 comparisons also held with Praise enabled on both sides. Reprisal does nothing for a Judgment-only strategy. Shorter victories can yield slightly less ending Faith because there are fewer chances to earn it.

The largest practical risk is survival on difficult starts. Learning-profile boss wins rose from 25.00% to 30.37% with Reprisal. Regular worn starts rose from 66.34% to 71.19%. Starting just below 25% with fresh armor, regular boss wins rose from 34.15% to 37.27%. The approved emergency alone activated 0.769 times per Refuge boss and 0.709 times per Judgment boss in those low-entry tests. Mitigation, lethal hits and failed rolls still matter.

### Five existing classes on the same six boards

| Hero | Route win | Route median / p90 | Boss win | Boss median / p90 | Boss HP / Faith |
|---|---:|---:|---:|---:|---:|
| Future Warrior | 100% | 8 / 13 | 98.11% | 27 / 43 | 27.26 / 2.99 |
| Bible Scholar | 100% | 4 / 9 | 99.97% | 13 / 21 | 19.23 / 5.68 |
| Archaeologist | 99.93% | 11 / 16 | 47.98% | 29 / 37 | 8.95 / 15.97 |
| Minister | 99.80% | 9 / 14 | 86.82% | 25 / 42 | 10.31 / 7.87 |
| Prodigal Son | 100% | 7 / 10 | 96.88% | 31 / 45 | 23.05 / 9.40 |

Refuge with Reprisal remains the slowest of these scripted boss strategies and survives about as often as Future Warrior. The Warrior finishes with much more HP. These are simple action policies. The Archaeologist's low rate in particular should not be used to rebalance existing heroes. No advanced builds or human players were tested.

## How often the stones appear

These are **expected activations**, including failed battles. For the central estimate I assumed five ordinary contacts and one supported boss on each of six boards after unlock. The outer columns show how much the result depends on route length. Each attempt resets resources. The last column estimates repeated independent attempts until victory on the five-contact schedule. Actual campaign frequency depends on attrition, route and retries.

| Policy | Per boss | 1 route fight per board | 5 per board | 10 per board | 5 with retries |
|---|---:|---:|---:|---:|---:|
| Refuge, approved | 0.055 | 0.34 | 0.38 | 0.43 | 0.39 |
| Refuge + Praise | 0.296 | 2.61 | 5.93 | 10.08 | 5.96 |
| Refuge + Reprisal | 0.048 | 0.29 | 0.32 | 0.35 | 0.32 |
| Refuge + both | 0.286 | 2.48 | 5.52 | 9.31 | 5.54 |
| Judgment, approved | 0.394 | 2.43 | 2.71 | 3.06 | 3.34 |
| Judgment + Praise | 0.546 | 3.74 | 5.60 | 7.92 | 6.39 |
| Judgment + Reprisal | 0.394 | 2.43 | 2.71 | 3.06 | 3.34 |
| Judgment + both | 0.546 | 3.74 | 5.60 | 7.92 | 6.39 |

Praise gets the animation on screen more often. There is a tradeoff. During regular Judgment boss trials, emergency activations fell from 0.394 to 0.360 per start as Praise added 0.186. An earlier activation can occupy the shared cooldown or change the damage Selah takes. The approved replayable preview gives every player access even with perfect answers.

## Can a wrong answer become the better move?

**There is no general winning strategy based on misses. There is a specific incentive to miss when defending near the end of combat.**

Across all levels, each of four deliberate-miss policies was compared with answering normally and with forcing the same decision correct. No policy produced more total victories than the matched correct choice in any pooled song, profile, encounter and enhancement group. A few individual level cells gained a win. That is insufficient evidence for a reliable advantage.

- In 5,304 regular Judgment boss starts reaching the offensive test with Praise, a deliberate miss converted 132 losses to wins but cost 441 wins. Winning both ways took 1.94 more questions on average. With Refuge, missing on offense added 4.13 questions on shared wins.
- On defense, the tradeoff can reverse. A separate control waited for active Refuge, five unprotected notes, and every remaining enemy within the half-strength pulse's damage range without a ward. In **607 of 12,288** regular route starts this decision occurred. All 607 won either way. Missing with Praise finished 171 faster and four slower. Without Praise a miss finished zero faster and four slower. Missing with Praise cost 1.47 ending Faith on average.
- With otherwise perfect answers, the same boss situation arose 787 times. Both choices won every time. **199 misses finished faster and none slower** with Praise. The control without Praise had zero faster wins. The player still sacrifices notes and potentially Faith and HP. This is a speed incentive even though the wrong answer does not dominate every outcome.

**Final recommendation** — Keep the approved emergency and the replayable preview. Seek approval for Reprisal alone, using Refuge-first accounting. Focus human testing on Jacob and on wounded arrivals. Keep Praise out because it rewards a deliberate mistake in a recognizable situation. No broader redesign or enemy changes are needed for these tests.

**Validation** — 2,357,248 main starts and 589,824 targeted defense starts. Zero unresolved at the 160-step limit. These are repeated matched runs, not independent players. [The protocol](Methods.md) explains the assumptions and limitations.
