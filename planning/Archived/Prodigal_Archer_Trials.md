# Prodigal Son against a Genesis Bowman

December 19, 2026 ? Standalone Construct ? 1,000 matched seeds per row

The four main-campaign logs contained 218 unique combat answers after excluding four inn answers. The replay samples recorded difficulty, format and outcome together with replacement for both turns. Easy was 19/19, Medium 23/23, Hard 19/20 and Very Hard 154/156. There is no reliable action split. These are strategy comparisons, not a prediction of player win rates.

Each fight starts with full Faith, no upgrades, world Fear 2, standard attacks and no healing. All strategies accept ordinary attack aid. Before uses Braced Block alone. Rescue accepts the 1 Faith offer on correct partial Blocks. Prepay selects Shield Bearer whenever affordable. No advanced orders were used. Starting at 6 HP tests a wounded hero. The independent rescue stream avoids shifting the combat dice. Mean ending HP includes losses.

| Hero level | Bowman level | Start HP | Policy | Wins | Mean end HP | Offers per fight | Mean shield Faith |
|---:|---:|---:|---|---:|---:|---:|---:|
| 1 | 2 | 12 | before | 73.4% | 3.13 | 0.00 | 0.00 |
| 1 | 2 | 12 | rescue | 85.2% | 4.50 | 0.83 | 0.83 |
| 1 | 2 | 12 | prepay | 97.6% | 6.15 | 0.00 | 1.83 |
| 1 | 2 | 6 | before | 7.0% | 0.07 | 0.00 | 0.00 |
| 1 | 2 | 6 | rescue | 26.3% | 0.53 | 0.69 | 0.69 |
| 1 | 2 | 6 | prepay | 48.7% | 1.06 | 0.00 | 1.71 |
| 1 | 4 | 12 | before | 15.9% | 0.30 | 0.00 | 0.00 |
| 1 | 4 | 12 | rescue | 37.8% | 1.22 | 1.01 | 1.01 |
| 1 | 4 | 12 | prepay | 64.2% | 2.40 | 0.00 | 2.37 |
| 4 | 4 | 18 | before | 82.2% | 3.90 | 0.00 | 0.00 |
| 4 | 4 | 18 | rescue | 94.3% | 6.93 | 1.58 | 1.58 |
| 4 | 4 | 18 | prepay | 100.0% | 10.88 | 0.00 | 3.62 |
| 4 | 6 | 18 | before | 41.3% | 0.96 | 0.00 | 0.00 |
| 4 | 6 | 18 | rescue | 75.2% | 3.92 | 1.97 | 1.97 |
| 4 | 6 | 18 | prepay | 99.6% | 8.40 | 0.00 | 4.62 |

The passive helps most when the hero can survive a missed offer. A wounded level 1 hero remains vulnerable. Keep the guaranteed paid option and measure actual Faith use before increasing the chance again.

To rerun from the repository root in PowerShell, use the local profile and choose a new output filename. The profile columns are tier, format and outcome, tab-separated with a header.

    & ".\Invisible Wars\Builds\The Construct\The Construct.exe" -batchmode -nographics -archerReplay "$PWD\work\archer-profile.tsv" "$PWD\work\archer-repeat.tsv" -logFile "$PWD\work\archer-repeat.log"
