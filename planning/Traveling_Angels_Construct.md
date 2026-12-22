# Daniel and the traveling angels

The campaign now uses the traveling party for Daniel in tactical formations and eligible tabletop battles, including chapter bosses. The Construct keeps classic Call for Aid as a comparison. The approved story and voice directions identify a shield bearer and a staff-bearing guardian by role. The prototype names them Shamar and Azriel, keeping the existing sword fighter in combat. No story or narration edits.

## Try it

Choose Prodigal Son in tactical combat. Angels / Fresh starts with both allies. Angels / Continue carries HP, Faith and spirit recovery forward with one travel tick (+4 HP). Classic / Call for Aid gives the original comparison. These Construct choices are in-memory only. Campaign checkpoints store the two angels separately and default legacy saves to a full party. Each completed map turn restores 4 HP. Solo bosses keep their chapter attack targeting and Daniel's existing team skills. Scripted noncombat quizzes and angel trials remain separate. Use Orders to assign targets or select Hold the Line before the defense question. The Construct defaults to learning Hold the Line first if no path was chosen.

- Shamar starts at 12 HP and 4 Faith, gains 2 HP per level, has one extra armor and deals one less base damage than Azriel. Catching an attack costs his next bash.
- Azriel starts at 9 HP and 5 Faith and gains 1 HP per level. His guard is weaker. Both gain one Faith capacity every three levels and one protection at level 10. Independent attacks use their own dice. Team combinations retain their shared critical.
- Each correct answer gives 0/1/1/2 Faith. Fallen angels become untargetable spirits at zero Faith. Subsequent correct answers restore 5/10/15/20% of max HP rounded to nearest, minimum one. They return at full HP without a manual summon. Faithful Servants dismisses both for the rest of that encounter.
- Press the Attack and Hold the Line follow the existing advanced skill order at levels 2 and 4. Disrupting Strike unlocks at 4. Heavenly Judgment and once-per-encounter Heavenly Bulwark unlock at 5. Those unlocks are provisional.
- Enemy attacks check for a Daniel focus override 85% of the time. Otherwise use normal targeting, which can also pick Daniel.

## Shamar's guard

Roll separately per eligible direct strike against his assigned ally until one interception succeeds per volley. Counter commits Daniel to taking the hit. Hold the Line costs Daniel 2 Faith on activation, locks the protected ally and adds 15 percentage points for this volley. No guaranteed catch.

Chance in percentage points = 27 + 3 × (Daniel level − 1) − 2 × (enemy level − 1) − 2 × rank index − role penalty + Hold the Line bonus. Clamp to 5–80%. Penalties are 4 for archers and skirmishers, 6 for brutes and commanders, 8 for invokers and corruptors, 2 otherwise. A level 1 Guardian against level 1 Daniel gives 25% or 40% boosted.

## Genesis replay

Unity entry points are TriviaBattle.EscortQA, TriviaBattle.EscortTrials and Editor.CombatVisualReview.EscortDemo under InvisibleWars. See [raw data](EscortGenesis.tsv). Eight recorded routes × 40 seeds × four accuracy settings × five policies = 6,400 trials. Every variant uses the same level 5 rank 3 tactical Invoker finale with no item use during the finale. These are comparative estimates, not campaign boss win rates.

| Policy | Recorded | −15 points | −20 points | −25 points |
| --- | ---: | ---: | ---: | ---: |
| Classic shield first | 319 | 191 | 84 | 24 |
| Classic sword first | 319 | 185 | 86 | 12 |
| Pair without orders | 276 | 180 | 166 | 130 |
| Pair with Hold the Line | 299 | 237 | 215 | 187 |
| Pair with all available orders | 299 | 237 | 215 | 187 |

Wins per 320. The two order policies coincide at these early levels. With the 20-point reduction, 309 reached the finale with Hold the Line. Companion falls were rare. Test later chapters and attrition in campaign. Earlier guaranteed cover with split targeting produced 320/320 even at −25. The controlled 500-seed level 6 check got 201 normal catches and 276 boosted against a level 1 Guardian.

## Future consideration only — enemy Fear area attacks

Use one shared question. Allied minions roll defense independently, adding the hero's question bonus only on a correct answer. The sole exception is Shamar actively shielding Daniel during the area attack. They share one roll with the bonus applied once. His presence alone does not qualify. Azriel and other companions still roll separately.

Enemy stuns against a hero's minion can cause the affected minion to skip its next turn. The hero and other allies retain their turns. Review whether a stun also suppresses passive interception.

No such rule is active in this prototype.
