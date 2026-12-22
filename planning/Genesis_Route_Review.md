# Genesis route trials at 711eab75

Keep the Knight as the tank. Test a basic Block cap of 3 in The Construct before changing live balance. Compare damage output at the same time. Skipping Sword of Truth roughly doubles his exposure to boss questions. The other heroes frequently fall before reaching the boss, so a tougher boss would miss the main problem.

## Two rests per gap and a final service stop

All starting heroes use the same eight recorded enemy sequences and 40 seeds each. Accuracy is 20 percentage points below the recorded profile. Cakes and boss questions are averages among arrivals.

| Scenario | Reached boss | Won once there | Cleared route | Cakes at boss | Boss questions |
|---|---:|---:|---:|---:|---:|
| Future Knight | 283/320 | 95.1% | 84.1% | 0.99 | 16.2 |
| Prodigal Son | 107/320 | 33.6% | 11.2% | 0.21 | 21.6 |
| Archaeologist | 120/320 | 24.2% | 9.1% | 0.33 | 15.4 |
| Minister | 32/320 | 46.9% | 4.7% | 0.03 | 12.2 |
| Bible Scholar | 14/320 | 42.9% | 1.9% | 0.00 | 12.9 |

## Knight sensitivity tests

Each row changes one assumption. Starting wounded leaves maximum HP unchanged. Omitting an ability measures its contribution and does not predict the effect of increasing its price.

| Scenario | Reached boss | Won once there | Cleared route | Cakes at boss | Boss questions |
|---|---:|---:|---:|---:|---:|
| Current rules | 283/320 | 95.1% | 84.1% | 0.99 | 16.2 |
| Block cap 3 instead of 4 | 272/320 | 91.2% | 77.5% | 0.72 | 15.6 |
| Block cap 2 | 228/320 | 78.5% | 55.9% | 0.43 | 15.0 |
| Remove +1 Block bonus | 228/320 | 92.5% | 65.9% | 0.52 | 15.7 |
| Start 2 HP short | 283/320 | 94.7% | 83.8% | 0.95 | 16.0 |
| Skip Cleave | 181/320 | 95.0% | 53.8% | 0.15 | 14.3 |
| Skip Sword of Truth at boss | 283/320 | 64.7% | 57.2% | 0.99 | 33.2 |

## Route clear rates

| Hero | Recorded | -15 pts | -20 pts | -25 pts | No rests, -20 | Four rests, -20 |
|---|---:|---:|---:|---:|---:|---:|
| Future Knight | 100.0% | 98.1% | 84.1% | 49.7% | 29.1% | 94.7% |
| Prodigal Son | 99.1% | 37.2% | 11.2% | 1.9% | 1.2% | 33.1% |
| Archaeologist | 96.9% | 28.7% | 9.1% | 2.8% | 0.0% | 30.0% |
| Minister | 97.5% | 20.0% | 4.7% | 0.0% | 0.0% | 20.3% |
| Bible Scholar | 94.4% | 15.3% | 1.9% | 0.0% | 0.0% | 11.6% |

## What the replay covers

These are contact replays, not estimates of the player population. The eight runs all reached the boss historically. They contain 101 regular contacts including five routes from before tactical combat. Each replay uses the recorded leader, HP, level and World Fear, generates current formation partners and ends with the 24 HP Fallen Angel. No player saves are loaded.

The simulation carries HP, armor wear, Faith, starter provisions, fight silver and score between fights. It samples difficulty and accuracy by attack or defense from GenesisCombatProfile.tsv and assumes 12 seconds left per answer. It assumes fresh +1 armor at level 2 and a +1 weapon at level 3. The Knight prioritizes Cleave, the Archaeologist Trap and the Prodigal Flurry. The Minister and Scholar use basic formation offense with class defenses. This does not optimize each class.

Rest scenarios assume an empty landing and up to zero, two or four uninterrupted ordinary rests while injured between contacts. A final inn visit costs 4 silver if successful, then each silver repairs up to 2 armor HP. The field policy skips all services. Time, night patrols, revisiting the inn, random drops, chests, optional encounters, active map abilities, terrain effects and quiz exhaustion are omitted. These limitations particularly affect heroes who rely on recovery or abilities. Longer fights can also yield more levels. Compare scenarios before making any class changes.

Run tools/genesis_routes.py to refresh the anonymous inputs only when intentionally changing the route sample. Use Unity Editor methods InvisibleWars.TriviaBattle.GenesisRouteTrials and InvisibleWars.TriviaBattle.KnightBlockTrials, then run tools/genesis_route_report.py. The 320 control rows in the second run must match the first run exactly.
