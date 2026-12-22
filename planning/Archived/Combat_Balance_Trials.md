# Combat balance trials

[Interactive report](../Combat_Balance.html) / [Grouped observations](../Combat_Balance_Trials.tsv) / [Decision record](Combat_Balance_Review.md)

## Starting stats and percentage recovery update

The Windows Construct ran 276,480 additional encounters with the approved starting values. The campaign uses percentage recovery for Elijah's Hearth Cake and Cruse of Water. Question rewards are unchanged. In the [new results](../Combat_Starting_Stats_Trials.tsv), percent is the campaign policy, items is the previous flat recovery comparison and both includes experimental scaled question rewards.

Each column covers 21,760 ordinary encounters. Half and full refer to starting HP and Faith. Each fight starts with three cakes and three waters. These rates describe single encounters with fresh supplies. They do not predict an entire board.

| Hero | Previous starts / d4 points / half | New starts / d4 points / half | Campaign / half | Campaign / full |
| --- | ---: | ---: | ---: | ---: |
| Archaeologist | 92.8% | 94.7% | 99.9% | 100.0% |
| Scholar | 77.3% | 78.1% | 89.8% | 99.1% |
| Future Knight | 99.8% | 100.0% | 100.0% | 100.0% |
| Minister | 95.9% | 97.6% | 99.6% | 100.0% |
| Prodigal Son | 96.7% | 98.7% | 100.0% | 100.0% |
| All heroes | 92.5% | 93.8% | 97.8% | 99.8% |

The new campaign policy won 22.8% of half-resource boss stress tests and 38.2% at full resources. The Knight and Prodigal results warrant a full-board test with a shared pouch. Figures below are historical and predate the new starting values.

## Archived recommendation

Keep fixed 1d4 provisions and standard Faith earnings in the campaign test build. Percentage items nearly erase ordinary attrition when every fight starts with three of each item. Water usage is too sparse to choose a new recovery formula. Test a sequence of fights sharing one pouch before revisiting recovery.

## Encounter wins

Each row includes 21,760 ordinary fights and 1,280 synthetic boss fights per entry condition. Full uses full HP and base Faith. Half rounds each up independently. Entries are independent encounters, not a journey through the map.

| Policy | Ordinary full | Ordinary half | Boss full | Boss half |
| --- | ---: | ---: | ---: | ---: |
| Previous rules | 99.6% | 81.3% | 22.0% | 7.0% |
| Revised basic | 99.5% | 79.8% | 22.1% | 6.5% |
| Use skills | 99.3% | 83.3% | 25.3% | 9.8% |
| Skills + scaled rewards | 99.4% | 83.7% | 25.5% | 11.3% |
| Skills + fixed items | 99.5% | 92.5% | 26.2% | 8.4% |
| Skills + percentage items | 99.8% | 97.2% | 33.0% | 20.2% |
| Skills + percentage items and scaled rewards | 99.8% | 97.3% | 33.7% | 21.3% |

## Ordinary fights at half resources

| Hero | Previous | Revised basic | Use skills | With fixed items | With percentage items |
| --- | ---: | ---: | ---: | ---: | ---: |
| Archaeologist | 83.0% | 80.8% | 85.3% | 92.8% | 98.8% |
| Scholar | 54.5% | 52.7% | 63.5% | 77.3% | 90.0% |
| Future Knight | 96.3% | 96.0% | 96.3% | 99.8% | 100.0% |
| Minister | 85.3% | 76.9% | 83.2% | 95.9% | 99.0% |
| Prodigal Son | 87.3% | 92.4% | 88.0% | 96.7% | 98.4% |

The Minister lost ground without provisions. Track zero-Faith projectile turns in playtests. The Scholar remains the most vulnerable when injured. The Prodigal performs better with the basic defense policy than the aggressive Parry policy at half resources. Shield Bearer and ordinary Block remain important.

## Enemy roles and ordinary fights at half resources

Positive resistance reduces counter and Disarm chance in percentage points. Veteran bonuses apply to ordinary minions. The early-game special roll, Fear cost, local cap, transfer limit and required ordinary attack between specials remain in place.

| Opponent | Resistance | Veteran change | Previous | Use skills | With fixed items |
| --- | ---: | --- | ---: | ---: | ---: |
| Warrior | +15 | Guard +1 at 13 | 83.0% | 82.0% | 92.0% |
| Bowman | -10 | Special roll +5 points at 9 | 84.2% | 87.6% | 93.3% |
| FalseProphet | -15 | Special roll +5 points at 9 | 87.2% | 91.6% | 97.5% |
| FutureThug | +0 | Strike +1 at 9 | 82.2% | 84.5% | 93.4% |
| Firebrand | -5 | Special roll +5 points at 9 | 78.7% | 80.8% | 92.3% |
| Hewer | +10 | Guard +1 at 13 | 75.2% | 74.1% | 85.9% |
| RopeCutter | +5 | Strike +1 at 9 | 81.1% | 83.0% | 93.0% |
| PitchBearer | -5 | Special roll +5 points at 9 | 87.2% | 91.4% | 97.5% |
| ScaffoldWrecker | +5 | Strike +1 at 9 | 72.9% | 74.5% | 88.6% |
| Overseer | +10 | Guard +1 at 13 | 82.3% | 83.8% | 92.5% |
| FalseGuide | -10 | Special roll +5 points at 9 | 87.2% | 91.5% | 97.5% |
| CampInfiltrator | +0 | Strike +1 at 9 | 82.2% | 84.7% | 93.4% |
| RavineAmbusher | +5 | Strike +1 at 9 | 78.6% | 79.6% | 90.9% |
| PossessedScout | +10 | Guard +1 at 13 | 76.2% | 77.7% | 89.1% |
| FalseMessenger | -10 | Special roll +5 points at 9 | 87.2% | 91.5% | 97.5% |
| ShepherdAmbusher | +0 | Strike +1 at 9 | 81.8% | 83.0% | 93.0% |
| ArmedInfiltrator | +15 | Guard +1 at 13 | 74.8% | 74.1% | 84.9% |

## What the replay measured

- Five heroes at levels 1, 2, 3, 4, 5, 8, 10 and 15. Each faces 17 ordinary enemy types and a synthetic chapter boss, with 32 seeds per pairing. World Fear starts at 2 or 28. Gear uses no bonus below 4 and +1 weapon and armor thereafter. Half the seeds favor each Prodigal path.
- The previous snapshot ran through the same replay harness under .NET. Six revised policies ran through the built Windows Construct. The full and wounded outputs matched their .NET counterparts row for row. The 322,560 comparisons include 46,080 baseline and 276,480 revised fights. No consecutive ordinary-minion specials were observed.
- The recorded campaign profile contains 53 attack and 44 defense answers. Separate pools preserve the observed tier and correctness mix, including 20/20 Hard attacks and 16/28 Very Hard attacks. No Easy examples were available. Correct and incorrect Easy power outcomes were checked separately with deterministic Unity tests.
- Basic uses a class reaction when possible, otherwise Block or take the hit. Skills adds situational powered defenses, Prodigal Parry, Archaeologist Disarm, and powered attacks against targets with at least 6 HP. Follow-up aid is accepted. The replay does not reproduce every player choice, passive rescue prompt, skill combination or equipment proc. It does not model faster timeouts after Brace.
- Item policies start each fight with three cakes and three waters. They use cake at half HP or less and water only at zero Faith above three-quarter HP. Each use costs the attack. Percentage recovery rolls 15, 20, 25 or 30 percent. Scaled rewards add one per 20 maximum Faith on qualifying Hard and Very Hard hits. Both adjustments are experiments only.
- The TSV records grouped counts. Powers include paid attacks and special defensive powers. Misses include wrong attacks and Guard failures. Returned counts positive attack rewards, separately from water. Overkill is a base forecast beyond remaining HP before conditional effects. Lost is net HP change after healing.
- The boss fixture deliberately applies 20 + twice level HP and chapter Guard with a generic Warrior loadout. It is a stress test, not the authored Fallen Angel or a campaign difficulty estimate. The recorded strategy can waste turns against Guard 4. At level 4 the fully supplied percentage variant averaged over 126 questions for the full-health Knight in one fixture. No half-resource skills-only wins occurred through level 8 against this fixture. Validate actual bosses and a Guard-aware strategy separately before release.
- Repeat with The Construct using `-batchmode -nographics -balanceReplay <profile.tsv> <output.tsv>`, adding `-wounded` for half resources. The local de-identified profile is in `work/minion-balance/profile.tsv`. The command never loads player saves.


## Prodigal Son against Bowmen

The separate Windows Construct archer replay ran 1,000 seeds per cell, 15,000 additional fights in total. This fixture draws both sides from the same overall answer pool, starts at full Faith, uses World Fear 2 and does not use consumables. The three policies are ordinary Block, accepting offered rescue and selecting Shield Bearer when affordable.

| Hero level | Bowman level | Start HP | Block | Rescue | Shield Bearer |
| --- | --- | --- | --- | --- | --- |
| 1 | 2 | 12 | 94.8% | 97.5% | 97.8% |
| 1 | 2 | 6 | 47.4% | 60.5% | 71.2% |
| 1 | 4 | 12 | 31.2% | 50.2% | 66.1% |
| 4 | 4 | 22 | 94.4% | 97.9% | 99.9% |
| 4 | 6 | 22 | 76.4% | 89.1% | 98.6% |
