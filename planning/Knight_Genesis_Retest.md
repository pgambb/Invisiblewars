# Future Knight Genesis retest

Sword of Truth now costs 3 Faith. Basic Block absorbs up to 3 and retains the +1 bonus. Cleave still costs 4 Faith and targets the selected enemy plus at most one living neighbor. No HP changes.

## Route outcomes

Eight recorded contact sequences with 40 seeds each per setting. The middle case subtracts 20 percentage points from the player's recorded answer rates. The policy allows up to two ordinary rests between fights, then an inn visit and repairs before the boss if affordable. See [original test conditions](Genesis_Route_Review.md) for limitations.

| Sword cost | Block cap | Reached boss | Won at boss | Route clears |
|---:|---:|---:|---:|---:|
| 2 | 4 | 283 | 269/283 | 84.1% |
| 3 | 4 | 283 | 258/283 | 80.6% |
| 2 | 3 | 272 | 248/272 | 77.5% |
| 3 | 3 | 272 | 220/272 | 68.8% |

| Accuracy | Old clears | New clears |
|---|---:|---:|
| Recorded | 320/320 | 320/320 |
| -15 points | 314/320 | 304/320 |
| -20 points | 269/320 | 220/320 |
| -25 points | 159/320 | 107/320 |

The Knight prioritizes Cleave in regular encounters and uses Sword of Truth against the Fallen Angel. For each Block cap, the matching seeds reached the boss with identical HP, Faith, level, cakes, armor and silver across Sword prices. These comparisons measure the Sword price change at the boss only. The new middle case averaged 18.7 questions at the boss, up from 16.2.

The 2,560 new trials are in KnightCostTrials.tsv. Run InvisibleWars.TriviaBattle.KnightCostTrials in the Unity editor. The original 2 Faith comparisons use the prior GenesisRouteTrials.tsv and KnightBlockTrials.tsv snapshots from before the price change.
