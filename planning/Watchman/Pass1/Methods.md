# Reproducing the Watchman study

[Design review](Review.md) · [Comparison tables](Comparisons.md) · [Counts](cells.csv) · [Threshold tests](misses.csv)

## Scope and isolation

This is a numerical design study. No playable package, Unity session, live player profile, question content, artwork or voice rendering is required. Use the Invisible Wars repository root with Git, Python 3 and .NET SDK 9. The run used Python 3.13.17 and SDK 9.0.321. The only outputs are under planning/Watchman/Pass1 and work/watchman-pass1. The latter is dedicated scratch space. A repeat overwrites its study outputs and the generated tables. No installation or network feed is needed.

```powershell
python -B planning/Watchman/Pass1/prepare.py
Push-Location work/watchman-pass1
dotnet build Study.csproj -c Release
dotnet bin/Release/net9.0/Study.dll 192 reviewed.csv
dotnet bin/Release/net9.0/Study.dll 512 solo.csv solo
Pop-Location
python -B planning/Watchman/Pass1/summarize.py 192
python -B planning/Watchman/Pass1/tables.py
python -B planning/Watchman/Pass1/solo.py
```

Stop on any error. For a smaller main check change both 192s together and leave the 512-seed supplement unchanged. The checked-in source snapshot is a13f3475. [prepare.py](prepare.py) extracts Rules, Content, encounter JSON, selected ability settings, the boss constructor branches and Selah's Pass 2 Offline.cs engine shim from Git. Only the extracted files are instrumented. [Study.cs](Study.cs) receives the boss loadouts during extraction. [Effects.cs](Effects.cs) contains the experimental rules. All combatant names, figures and results are local to the experiment. No use of the old numerical Selah proxy.

Each job writes one contiguous cell. Worker completion order may change raw row order. [summarize.py](summarize.py) checks seeds, accounts, paired decision states and denominators, then sorts the resulting tables. [tables.py](tables.py) pools integer counts and question histograms before taking medians and nearest-rank 90th percentiles. Compare sorted cells, not raw file hashes. Read-only enemy health and poison caches are warmed serially, including the Fallen Angel.

## What a row means

- **cells.csv** starts with level, encounter, accuracy profile, entry, strategy, difficulty tier, hero and number of starts. Remaining numeric values are **sums**. Divide by n for per-start figures, by win for win-prefixed totals. winHistogram gives question count and frequency for wins only. win, limit and n − win − limit are victories, unfinished starts and defeats. Limit is 200 resolver phases, including automatic ones. There is no victory credit for a destroyed altar. The total question count q includes all attempts. winQ, winFirst, winHP, winFaith and winWear use victories only. First down counts the question total at the first original foe's defeat.
- def counts asked defensive questions. direct counts direct actions queued at defense entry, which can still be canceled. peak and peakLinks sum per-start maxima. fromDef, fromCall, fromCarry and fromWind count actual credits after caps. lost counts links removed by wrong defenses, six counts sixth-link discharges. readyU and anyU are starts with a usable opportunity and an activation respectively. savedU and returnU are actual mitigation and resulting HP damage. A successful answer can still return zero.
- startF excludes the opening altar blessing. earn is credited recovery including defF, extra (Going Live) and refund (Wind plus Greater Call). bless is separate. For Drubles, end Faith equals startF + earn + bless − spend − drain. drain is the reconciled residual after other effects. HP and Faith columns in the readable tables are winner averages. Hero-specific recovery and sacrifice accounting differs for the six comparators. Compare their ending resources rather than treating their residual as an independent drain measure.
- Capitalized ability names count commitments including misses. legal columns count affordable qualifying offense decisions even if another move was chosen. firstPillarClear counts a full clear on the first offensive question. pillarHit counts correct casts, including resisted hits. canSpirit is joint eligibility on a hero action. hasFive and hasFaith may occur on different turns. Cast round uses activations only, fullSpirit counts starts using all three offensive actions. clean means no HP damage during the trial, even if healed later.
- **misses.csv** pairs one forced wrong defensive answer with a forced correct answer, advancing the original answer stream in both. At levels 13–15, start three HP above floor(maximum / 4) in broken armor. Take the first defense with a direct attacker while within six HP above the boundary, using Hook and Block otherwise. Try Route, Four and Host at all three profiles. Check the probe round and HP match. Measure immediate HP, Faith and links after the entire shared answer and separately compare eventual victories and exit resources. The same seeds recur across alternatives. This deliberately exposes a local incentive and does not measure how frequently people encounter it.

## Fixtures

Use 100000 × level + 1000 × scene index + 19 + seed offset 0–191. One through Four reuse index zero and share roster prefixes. Other indices in order are 4 lieutenant, 5 sub-boss, 6 lone boss, 7 supported boss, 8 route and 9 siege. Offense and defense have independent answer streams at offsets 31000 and 32000. New status rolls use offset 54000. The native tactical generator, initiative, attacker budgets, target rules, Outnumbered, cover, armor and enemy planning are retained. Actions change future random consumption and enemy behavior. Results are matched synthetic starts, not independent players.

| Profile | Easy | Medium | Hard | Very Hard |
|---|---:|---:|---:|---:|
| 0 Low | 80% | 69% | 55% | 40% |
| 1 Regular | 95% | 88% | 80% | 65% |
| 2 Experienced | 99% | 97% | 93% | 86% |

Use the Psalmist accuracy assumptions. Each asked answer consumes 50% of the permitted time and enters the production initiative calculation before resolution. No timeouts or question selection. Hard is the main comparison. Additional tiers cover selected offensive policies. Fixed accuracy cannot measure a human benefit from hints, time extensions, learning or difficulty switching.

| Levels | Board | Weapon / armor | Route |
|---|---|---|---|
| 1–2 | Genesis | +0 / +0 | Two |
| 3 | Genesis | +1 / +1 | Three |
| 4 | Noah | +1 / +1 | Three |
| 5–6 | Abraham | +2 / +1 | Four |
| 7 | Jacob | +1 / +2 | Four |
| 8 | Joseph | +2 / +2 | Four |
| 9 | Moses | +2 / +3 | One 26 HP chariot |
| 10 | Wilderness | +3 / +4 | Twin Captors |
| 11–15 | Wilderness repeated | +4 / +4 | Twin Captors |

Route follows Selah's trial schedule. The pair uses the study's 28 total HP split evenly and the live pair controller. Formation sizes outside the normal level limit are controlled experiments. A four-enemy late Wilderness test uses the roster fallback and ordinary scaling. It is not a claim that such a patrol exists on that board. One through Four draw minions from RosterFor and LevelForRoll, additional foes one level lower with a floor of one. Lt and Sub boost one random roster enemy's rank. They are rank tests, not every named encounter.

Host uses BossFormation and the campaign darkness substitutions for a guardian and mender beside a rank-three invoker. Chapter HP starts at 24, 26, 34, 36, 37, 18 and 54, with a d6 addition on Noah through Joseph. Host applies the 80% leader multiplier. Boss removes both supports and restores full HP as a control. Equipment, enemy ranks and chapter assignment follow the test schedule rather than a continuous run. World Fear starts at 23 in ordinary tactical trials. The seven pooled stops use each chapter once. Level 1 bosses are deliberate stress cases.

Siege runs a fresh in-memory Jacob BoardRun, RaiseAltar, StartSiege, StartTabletop, Connect and the live combined swarm resolver with three 4 HP spirits. Apply protection to remaining hero damage before armor, then to altar harm with the same remaining pools. Protect uses the built-in redirection whenever possible. Other policies accept the default allocation unless Carry is active. Carry uses the existing redirect and credits at most one interception only on a mixed redirect. These are legacy controls for the supplied draft. **There is no traveling ally.** The solo alternatives add neither a simulated ally nor an interception link source. Siege lacks a natural per-attacker Block ledger, so the study uses Block there without Stand Firm or Unshakeable. No inference about per-source counters in siege follows from it.

Fresh uses full HP, intact untraited armor and level + 4 Faith. Damaged spends floor(75% durability), Wounded uses ceiling(half HP), Zero starts without Faith, Worn combines all three, Bare uses a +0 weapon and Fragile sets the altar to 3/12. Equal starts all seven heroes with 1 Faith at level 1 and level + 2 thereafter. These independent starts do not refill actual campaigns. No supplies, shops, Gift optimization, progression during battle, sustained reservations, player saves or carryover. Outside siege, the harness uses the tactical controller and campaign boss cards without a live campaign Book, as in Selah's trials. This excludes Book-specific actions, status locks, story scripting and optional follow-ups. The ordinary tactical status and resistance checks remain active. Iron Grip has no new enemies or invented triggers in these data.

## Strategies

- **Mixed** focuses the weakest legal foe, respecting Taunt, with the next weakest secondary. Try the ultimate when ready, otherwise use Hook while transformed. Favor a qualifying interruption, then Pillars at three or more, Valor at two or more, Call before level 9 or at 14+ against Guard 4+, then Hook. Defend with Unshakeable at four or more queued damage, otherwise Stand Firm with two links and six Faith, otherwise Block. No assumption that this is optimal. **Hold** omits Unshakeable and the ultimate. **Save** keeps Mixed offense while using plain Block.
- **Basic** uses Hook and Block. Single-ability policies use their named action whenever legal with Basic as fallback. Live, Warning, Carry and Barricade wait for expiry. WallOnce makes one attempt. SmallWall has 5 HP. Stack prioritizes Warning, Wall and Carry and spends Unshakeable as soon as possible. Spend uses the same immediate defensive spending with only Hook. Protect is the free redirect control.
- **Shout**, **Brace** and **Both** change Mixed defense only. Shout follows Unshakeable priority, needs two direct attacks of at least 2 damage each and takes the place of Stand Firm or Block. Three Faith, next ready at R+3. On a correct answer test the strongest two at 85/65/45/25% by rank less explicit Frighten resistance. Remove one point of residual damage per frightened attacker before passive protection and armor. No effect on status rolls, attack count, stun, enemy Fear or World Fear. Brace adds one point caught on the selected successful Stand Firm against listed damage of at least four. Neither creates an extra link.
- **PillarOnly** uses printed damage. Lighter lowers secondary base by one before the normal critical multiplier. Soft replaces doubling with +1 on a critical across all targets. Narrow retains normal primary damage, secondary base max(1, tier − 1) and +1 on a critical. Soft and Narrow are explicit diagnostic exceptions to normal critical rules.
- **Bank** uses only Hook and Block until activation, then Hook. FourLinks changes that cost to four Conviction. Reserve uses Block and retains 12 Faith until activation while allowing Pillars against three and Valor against two when the price leaves the reserve. In the transformation it can use discounted Valor. Revised combines this policy with Lighter and the Rally version of Second Wind. Before 15 it uses the same offensive priorities without reserving Faith. Do not attribute a bundled change to one mechanic.
- **Probe** uses the supplied Second Wind. HealOnly removes Faith and links. Rally grants just the heal after the first surviving correct defense below 25% following hostile HP loss. NoWind disables it. No changes to unrelated characters.
- **Peer** uses the same offered, affordable skill priority for all five pre-Selah heroes. Fire, Cleave with neighbors or another foe, Darkness, Truth, Trap, Flurry, Triple, Team, Light, Dodge except Warrior, then Attack or Block. Daniel has his escort and the Scholar has Elior. Selah uses Breath when legal, Judgment when no song is playing, Finale when available, then Resonance, and Dodge when available. This tests one style per class. A weak result for one policy is insufficient evidence to rebalance a hero.

## Solo supplement

[solo.py](solo.py) checks the first 192 seeds against the main Mixed and Shout totals and writes [solo.csv](solo.csv). The 512 starts per cell include those seeds. Compare with the 512-start Mixed baseline, never add the two samples as independent evidence. All four policies run on Route, Four and Host with fresh resources on Hard at levels 3–15. Voice changes Shout to 2 Faith. VoicePlus also increases reduction to 2 per affected attack. Neither variant changes target eligibility, duration or rank odds. changedToWin and changedToLoss compare the same starts against Mixed. The dedicated raw data file lives in work, separate from the planning summary of the same name.

## Reading limits

A 192-start cell moves by roughly half a percentage point per changed outcome. Small differences need more evidence. Capped fights are never counted as wins. Longer victories surviving in one group can raise its winning mean. Enemy scripts, answer timing, gear and policy matter. Even a 100% row is a sample. Confirm shared-defense attribution, UI readability, saves, animation contacts and human pacing in later approved work.
