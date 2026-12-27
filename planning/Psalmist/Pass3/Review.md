# The Psalmist | Third design review

> **[Campaign scope](../../Campaign_Growth_to_Level_15.md).** This review covers the content and rules available at its review date. The seven developed boards reach Mount Nebo. High-level fixtures are staged tests. Later boards are planned and full-campaign usage remains unknown. Preserve unlocks through level 15.

**Decision for Peter** — I recommend a separate, once-per-fight emergency opportunity when an enemy hit first takes Selah below 25% HP and she survives. Keep the existing chance and shared cooldown. Leave this as a proposal until approved. Give players a way to see the three stones at unlock even if they never take that much damage.

[Enemy and effect inventory](Eligibility.md) · [All ability rows](eligibility.csv) · [Methods and reproduction](Methods.md) · [Accepted baseline](../Pass2/Review.md) · [Review brief](Brief.txt)

## Why the stones need another opportunity

Release 98 has **zero current qualifying enemy effects** under the new rule. The Night Pilferer can prevent *paid* choices for one offense. Selah can still pluck the lyre for free, and an existing song keeps playing. Stun effects on companions do not stun their hero. This supersedes the earlier suggestion to treat a Faith lock as silence.

The present design therefore predicts **0 activations per campaign**, even with a guaranteed first roll. No natural Greater Rock Band before or at level 15. No amount of extra Fear changes what an effect does. Keep enemy frequencies, attacker limits and initiative intact.

### What happens below 25% HP

I tested the extra trigger against identical fights without it. Each pooled row uses 6,144 starts per version across levels 4–15, including deliberate late-game stress tests. The regular player answers 80% of Hard questions correctly. “Worn” means half health rounded up and about a quarter of armor remaining. Damage is actual enemy HP lost to the stones. Absorbed is actual barrier use. Both are means per fight including zeroes.

| Encounter and start | Song | Survived crossing | Stones appeared | Damage | Absorbed | Win without → with |
|---|---|---:|---:|---:|---:|---:|
| Route, full | Judgment | 1.14% | 0.76% | 0.05 | <0.01 | 99.85% → 99.97% |
| Route, full | Refuge | 0.20% | 0.10% | 0.01 | <0.01 | 99.98% → 99.98% |
| Boss with support, full | Judgment | 42.04% | 35.38% | 2.37 | 0.34 | 82.00% → 87.83% |
| Boss with support, full | Refuge | 4.39% | 3.65% | 0.24 | 0.02 | 98.83% → 99.06% |
| Route, worn | Judgment | 30.06% | 24.43% | 2.19 | 0.19 | 88.85% → 95.10% |
| Boss with support, worn | Judgment | 95.46% | 82.93% | 8.97 | 1.33 | 19.24% → 32.37% |
| Boss with support, worn | Refuge | 63.79% | 54.80% | 5.19 | 0.50 | 68.23% → 75.16% |

The regular full-health boss test with Judgment produced **373 additional wins and 15 reversals**. Killing a foe earlier can change the next target, answer sequence or combat rolls. Six opening-to-lethal crossings left no opportunity, versus 88 worn. A hit can kill Selah. The stones cannot resurrect her. The largest balance risk is repeat exposure across fights while traveling wounded. On learning-profile worn routes, Judgment rose from 54.59% to 75.83% wins. Keep the threshold at 25% for the prototype test and track consecutive wounded entries.

### Will players see it?

Illustrative first attempts, starting healthy, regular accuracy. Each boss has two supports. Each cell is the percentage of encounters where the emergency animation would play, including failed encounters. The original hostile-effect trigger is zero in every cell.

| Board | Hero level | Route, Judgment | Boss, Judgment | Boss, Refuge |
|---|---:|---:|---:|---:|
| Noah | 4 | 0.0% | 35.7% | 6.4% |
| Abraham | 6 | 2.1% | 49.8% | 5.5% |
| Jacob | 7 | 1.4% | 49.4% | 10.0% |
| Joseph | 8 | 3.5% | 46.5% | 7.4% |
| Moses | 9 | 0.0% | 19.3% | 0.6% |
| Wilderness | 10 | 0.0% | 35.4% | 3.3% |

Take one route fight and one supported boss at each level above, independently reset health and equipment, and assume all twelve are attempted. That gives a **visibility example**, with no weighting for real route length, failures, attrition or replays.

| Style | Expected appearances in twelve | Chance of seeing none | Chance of no surviving threshold crossing |
|---|---:|---:|---:|
| Regular, Judgment | 2.43 | 4.2% | 1.2% |
| Regular, Refuge then Judgment | 2.20 | 6.1% | 2.1% |
| Regular, Refuge | 0.34 | 70.2% | 64.2% |
| Expert, Judgment | 0.97 | 34.2% | 22.5% |
| Expert, Refuge | 0.01 | 99.0% | 99.0% |

Even a first-roll guarantee cannot help players who never cross. **Offer a replayable ability preview at level 4 and an upgraded preview at 14.** For example, let the player inspect three stones rising around Selah as the lyre falls silent. A preview grants no damage or protection and consumes no cooldown or campaign flag. No art or animation work has begun.

At simulated level 14 and 15 Nebo, the emergency trigger fired in 29.1% and 30.5% of regular Judgment boss starts versus 1.2% and 0.8% for Refuge. It never fired on those full-health paired Captor samples. The latest local contacts reached level 10. These are conditional forecasts if those fights occur at 14–15. They cannot establish how often the campaign gets there.

[All threshold results](threshold.csv) · [Twelve-fight scenarios](visibility.csv) · [Historical contacts](contacts.csv)

## Refuge buys survival at a substantial time cost

Regular profile, levels 4–15. Each entry uses 512 paired seeds per level. Questions are actual resolved questions on victories. Resources are **mean HP / Faith / remaining armor on victories**. Starting HP is full for each class. Shared starting Faith, gear, encounter and accuracy are identical within each pairing. Different class caps and different sets of victories affect the means.

| Hero or policy | Route win | Route median / p90 | Route resources | Boss win | Boss median / p90 | Boss resources |
|---|---:|---:|---:|---:|---:|---:|
| Future Warrior | 100% | 7 / 12 | 49.2 / 7.1 / 23.1 | 98.98% | 24 / 39 | 36.1 / 3.3 / 14.9 |
| Bible Scholar | 100% | 4 / 9 | 26.5 / 7.3 / 25.0 | 99.98% | 14 / 21 | 23.0 / 7.1 / 24.0 |
| Archaeologist | 99.92% | 11 / 16 | 32.6 / 12.5 / 20.9 | 57.36% | 30 / 38 | 11.1 / 19.0 / 16.2 |
| Minister | 99.82% | 9 / 14 | 17.6 / 11.9 / 23.2 | 91.50% | 22 / 37 | 13.0 / 9.0 / 20.1 |
| Prodigal Son | 100% | 7 / 10 | 39.2 / 10.6 / 23.2 | 97.80% | 29 / 41 | 29.0 / 11.6 / 19.4 |
| Selah, Judgment | 99.85% | 9 / 13 | 22.8 / 14.6 / 21.3 | 82.00% | 20 / 26 | 10.9 / 25.6 / 18.7 |
| Selah, Refuge | 99.98% | 12 / 20 | 25.4 / 21.0 / 22.6 | 98.83% | 33 / 49 | 19.1 / 34.2 / 17.7 |
| Selah, switch after three rounds | 99.80% | 12 / 17 | 24.2 / 13.6 / 21.5 | 84.46% | 24 / 30 | 11.4 / 25.2 / 17.6 |

**Keep Refuge unchanged.** On regular bosses, 13 more median questions buy 16.83 percentage points of survival over Judgment. The 49-question tail exceeds the slowest peer p90 by eight. On easy routes most of that extra time buys very little. The player has a reason to choose between the songs.

**Playtest Jacob first.** At level 7, Refuge wins 97.27% with 54 / 69 questions. Judgment wins 67.19% with 23 / 27. Switching after three rounds yields 73.83% with 27 / 31. Prodigal wins 97.07% with 43 / 60. Try displaying the expected damage and protection lost on a song change before considering a balance adjustment. A fixed switch can be dangerous.

Accuracy matters. On learning-profile supported bosses Refuge wins 31.25% with 44 / 60 questions versus Judgment 16.99% with 23 / 30. Expert Refuge wins 100% with 26 / 37 versus Judgment 97.40% with 18 / 22. No run reached the step ceiling. These scripts measure specific choices. Other builds and tactics may perform differently.

[All six heroes by level, start, profile and encounter](pacing.csv)

## Psalm of Restoration

Keep the revised baseline. Each cast sums actual HP removed across targets, rounds healing up once and applies any proposed flat bonus once, only on positive damage. Missing HP and floor(40% maximum HP) still cap recovery. Damage doubles against one target, scales by 1.5 rounded down against two, and stays at base against three or more.

| Tier | Base damage | Baseline | Test | Boss HP healed per start | Boss win | Route HP healed per start |
|---|---:|---:|---:|---:|---:|---:|
| Easy | 1 | 25% | Same | 2.87 | 83.58% | 1.21 |
| Medium | 2 | 35% | Same | 6.54 | 93.10% | 2.30 |
| Hard | 2 | 50% | +1 | 6.12 → 8.26 | 91.02% → 93.33% | 2.24 → 2.69 |
| Very Hard | 3 | 60% | +2 | 8.00 → 10.04 | 91.13% → 92.38% | 2.35 → 2.65 |

Regular accuracy, same pooled starts, cast when wounded and available, otherwise favor Judgment. No emergency trigger in this comparison. Easy and Medium matched exactly in every pair. The bonuses changed zero regular route outcomes. On supported bosses Hard gained 142 net wins and Very Hard gained 77 per 6,144. Both gain more health, yet Medium already wins 93.10%. Hard's bonus does resolve its lone-target rounding tie with Medium (3 versus 2 HP on four actual damage with room to heal). Revisit that tradeoff after human players choose tiers. Avoid bundling the bonus with the low-health rescue in a first prototype.

[All tiers, starts and profiles](restoration.csv)

## Proposed prototype boundary

Keep the accepted progression, 6/12 opening Faith, 10/10 starting armor, Judgment at 1 and Greater Judgment at 7, correct-offense extension, Crescendo, Finale, delayed Chorus, current Refuge, revised stone ranks and three-note ultimate requirement. Keep both the introductory guarantee and the extra Restoration healing out of the baseline. The **only new gameplay decision** I recommend for approval now is the emergency opportunity described in the [trigger rules](Eligibility.md). Next measure actual player exposure, repeat activations after wounded entries and the Jacob question tail before committing to final animation production.
