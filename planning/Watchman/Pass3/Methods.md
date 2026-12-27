# Reproducing the Watchman discovery study

[Design review](../Watchman.md) · [Comparison tables](Comparisons.md) · [Delay tests](Delays.md) · [Cells](cells.csv) · [Paired outcomes](paired.csv) · [Delay totals](guard.csv)

## Scope and repeatability

The main run used 192 seeds in each of 11,052 cells, giving 2,121,984 starts. 417 reached the 200-phase cutoff. An independent rebuild and rerun produced identical rows in every cell when grouped by configuration. A supplement used 414,720 starts and no timeouts. A [Greater Altar Call comparison](Call.md) added 23,040 starts with no timeouts. Together these runs total 2,559,744 simulations, including repeated baseline conditions and matched alternatives. The repeat for verification is excluded from that count.

From the repository root, use Git, Python 3.13 and the .NET 9 SDK. Run the commands in order, stopping on error. No game or Unity build, player files, artwork, services or question content are involved. The working directory is dedicated to this experiment. Rerunning regenerates study files there and the reports in Pass3.

~~~powershell
python -B planning/Watchman/Pass3/prepare.py
Push-Location work/watchman-pass3
dotnet build Study.csproj -c Release
dotnet bin/Release/net9.0/Study.dll 192 trials.csv
foreach ($limit in 0,1,2) {
    dotnet bin/Release/net9.0/Study.dll 192 "check$limit.csv" $limit
}
dotnet bin/Release/net9.0/Study.dll 192 call.csv 3
Pop-Location
python -B planning/Watchman/Pass3/summarize.py 192
python -B planning/Watchman/Pass3/tables.py
python -B planning/Watchman/Pass3/stall.py
python -B planning/Watchman/Pass3/call.py
~~~

[prepare.py](prepare.py) invokes the [second study builder](../Pass2/prepare.py) and [first builder](../Pass1/prepare.py) against a13f3475. It redirects generated source into work/watchman-pass3 and layers [Channel.cs](Channel.cs) and [Cases.txt](Cases.txt) onto the extracted snapshot. The lab uses the Psalmist offline shim. Keep both earlier directories. [summarize.py](summarize.py) validates seed coverage, matching probe states and identical Stand Firm cap outcomes. [tables.py](tables.py) and [stall.py](stall.py) write sorted summaries. Raw job order varies with thread scheduling. To compare repeats, group rows by the 13 columns before seed and compare each group's rows in seed order.

## Common assumptions

Use [the first study fixtures](../Pass1/Methods.md) for chapter, gear, enemy cards, attack training, initiative, seeds, profiles and the scripted peers. Use [the solo revision](../Pass2/Methods.md) for the offensive formulas, boss loadouts, statuses, summons belonging to other classes, Gates and Spirit unless superseded here. Read [the current rules](../Watchman.md) for the complete changes. The earlier paid Burden, old emergency healing and alternate maximum Faith are disabled.

- Level, scene and offset identify a start. Seed = 100000 × level + 1000 × scene index + 19 + offset 0–191. One through Four reuse index zero. Lt, Sub, Boss, Host, Route and Siege use 4 through 9. The answer streams add 31000 and 32000 for offense and defense. New status rolls add 54000. Hard accuracy is 55%, 80% or 93%, with the same half-time answer timing. Tier tests use the original profile table. Trials never sample real questions.
- The native tactical resolver owns targeting eligibility, initiative changes, order, enemy budgets, pressure, armor wear and shared answers. Primary selection usually favors low HP and obeys enforced targets. The Watchman is one actor with provisional stats. A difficulty-dependent printed attack replaces base weapon damage. Apply a potential upgrade on the primary only. Apply Burden after normal damage multipliers, Guard, evasion and Soak, before cover and wards. Discharge when the primary loses HP. Charged amounts are gross bonus committed, including overkill and subsequent reductions. No critical amplification or second target release.
- Fresh has full HP, ordinary gear and level + 4 Faith. Wounded has half HP rounded up. Damaged has three quarters of armor durability worn. Zero starts at zero Faith, Worn combines all three disadvantages, Full fills current Faith. Equal uses one Faith at level 1 and level + 2 thereafter. Seven stops are levels 3, 4, 6, 7, 8, 9 and 10. Levels 11–15 repeat Wilderness fixtures. Host has the scaled chapter boss and two supports. Boss isolates the boss. Route at 10+ uses Twin Captors. High-level Siege is a Jacob replay. Four is a stress formation. Formation size never overrides attack budgets.
- Active credit is the actual reduction through BasicBlockLoss on each positive incoming enemy hit at the hero, including legal Dodge, plus the distinct residual actually caught by a correctly answered Unshakeable pool. Take the former before treasure, shelter and armor. Warning can affect the check itself. Its separate reduction pool earns nothing. Spirit's passive reduction, Conviction protection, armor, environmental ticks, automatic phases and the gate earn nothing. For a swarm, measure the redirected or hero-facing aggregate once. Add unredirected altar harm only to the threat for the perfect check. No per-attacker counter in Siege. This assumption needs a dedicated production trace.
- Phase totals post once. Use exact hundredths, with 33% modeled as 0.33. Fractional offensive residue survives a discharge. Heart release forfeits any remainder and surplus. A reservation mirrors current and maximum deductions, notifies no live UI and goes through the study's Faith accounting. A decision precedes an asked offensive action, never a defense. Automatic battle cleanup frees capacity without current recovery. The lab models affordability directly. It does not exercise every live UI lock, blessing, commitment, travel reservation, inventory or cleanup path. Status tags, interruption and physical classifications require integration checks later.
- The main tests keep the requested 3 HP threshold, 50% chain conversion and full Stand Firm participation except when varying them explicitly. At levels 6+ the proposed return cap is 5 before the existing +1. Upgrade code 4 keeps the old cap, 5 is proposed, 6 is an experimental +1 when the chosen attack was fully blocked with a safety cap of 6 before the link bonus. No tested hit approached the upper cap. The Unshakeable spend occurs before sampling four-link protection and suppresses link changes as in the previous design.

## Decisions simulated

**Mixed** selects a real interrupt when offered, then Pillars for three or more, Valor for pairs, Call before level 9 or at level 14+ against Guard 4+, otherwise Hook. Spirit takes priority when legal. On defense use Unshakeable at four or more projected direct damage if possible, then Stand Firm from two links and six current Faith when the primary threatens, otherwise Block. In Siege use ordinary Block. Supplemental actions preserve the same targeting, counts and timing.

**Basic** uses Hook and Block. **Stand** favors Stand Firm when legal. **LiveStand** also casts Going Live while inactive. **Spend** takes Unshakeable whenever possible. **Dodge** uses it when offered, otherwise Block. These use Hook otherwise. **Pillar** attempts Pillars whenever legal. **Save** uses Hook and Block to retain Faith and links for Spirit. **After** delays reservation until Spirit is used. **Peer** uses the inherited six policies.

A cost of zero disables Second Wind. Otherwise reserve at the first affordable decision and release at the first later choice with at least three whole HP and some missing health. **Late** waits for HP at or below three quarters. **Cycle** cancels twice when possible on later choices, then resumes normal play. **Wait**, **WaitDodge** and **WaitBlock** delay release until full charge, HP at or below one third, or six offensive questions. They use Mixed, Dodge and Basic respectively. None reads a future answer.

**AtkMiss / DefMiss** force exactly one incorrect offense or first defense facing a direct damaging threat while reserved, matched to forced correct answers in the Right sets. Both streams advance. Use Hook and Block. Match probe round and HP. Compare immediate HP and charge, then victories and exit resources. Better means strictly higher HP with at least equal Faith, no additional questions or armor wear, both victorious. Changes in enemy behavior, initiative and subsequent opportunities can still help a miss indirectly.

**Farm** forces wrong Hooks while reserved across up to the first six offensive decisions. **Stall** tries to refresh Warning during that window when affordable. Both then use Hook. Dodge suffix selects Dodge when available. They wait to release. The main paired file compares the Block variants with Basic's early release, and Dodge variants with WaitDodge. For the cleaner timing comparison use [Delays](Delays.md), which holds release policy fixed for both. Warning refresh is an intentional stress assumption. Healing limits 1 and 2 count successful deposit phases since a landed offensive hit, beginning with a full allowance. A new landed hit resets the count without stacking. A cancel never resets it. These limits affect healing only.

The third optional command argument of 3 selects the dedicated Greater Call comparison. It uses no deposit limit or reservation. In this run fullHit counts only full discharges on Greater Call, excluding Hook fallbacks. [call.py](call.py) checks distinct seed and policy keys, then pools wins and counts both events and fights where the variant would play.

## Reading the data

Each cells.csv row is a sum for n starts. bb and sf are chain conversion and the percentage credited on Stand Firm. cost, cap and rate are the Faith reservation, healing capacity percentage and recovery conversion. upgradeCap is the level 6 variant. Histograms are question count and frequency for wins. Pool before calculating medians. w-prefixed question, HP, Faith, wear and harm fields describe wins. End HP and Faith depend on who survived. Keep victories and timeouts alongside these figures.

charged, discharged, unused, overflow, rest, best and wasted use hundredths in the CSV. heal counts actual HP. starts counts activations including re-entry. fees is included in spend. earn includes ordinary defense, Live and eligible kill refunds. ready and filled count battles reaching 3 HP and the recovery ceiling. wind counts releases. fullChain is a battle flag and fullHit counts discharges at cap. Five awards means at least five, six means exactly six, measured from actual credited changes. Delta columns sum differences among common victories. The scripts check charge conservation, question counts, capacity, returns, link accounting, single actor, cleanup and reservation fees.

Results compare scripts under repeated synthetic conditions. No individual player inference or optimization claim is intended. The middle and late game particularly need real player decisions, including target choice, when to commit, whether to conserve and whether players understand a paused chain. No trial proves that every enemy, build combination, animation or save transition is safe.
