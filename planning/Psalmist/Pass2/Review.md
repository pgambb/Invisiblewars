# Selah Bennett · Second balance review

> **[Campaign scope](../../Campaign_Growth_to_Level_15.md).** This review covers the content and rules available at its review date. The seven developed boards reach Mount Nebo. High-level fixtures are staged tests. Later boards are planned and full-campaign usage remains unknown. Preserve unlocks through level 15.

**Design only, Release 98.** [Open the trial viewer](Trials.html) · [Methods and limitations](Methods.md) · [All results](results.csv) · [By initiative](by_initiative.csv) · [Review feedback](Feedback.txt) · [Second brief](Brief.txt)

## Recommendation

**Keep the two-song opening from level 1.** Judgment saves time against a pair. Refuge keeps Selah alive when she arrives hurt. At five notes, the player has a good reason to hold through the dangerous part of a fight and spend when Finale can take an enemy off the board. I would put the expected damage and loss of four-note protection in Finale’s preview before changing any values.

The main concern is **how safe the opening already is**. A fully equipped Selah seldom died early, even with a weak opening. Her vulnerability usually appeared later as armor wore down. A wounded Selah had a much harder time, especially when enemies acted first. Test actual chapter-entry health and armor before changing her HP.

## Design baseline for this pass

These are the decisions in the second brief. The three Restoration options remain under review. The original briefs and first pass stay available as history.

| Level | Unlock |
| --- | --- |
| 1 | Resonance, Refuge, Judgment, Crescendo and five-note Grand Finale |
| 2 | Psalm of Restoration |
| 3 | Echo |
| 4 | Rock Band |
| 5 | Midnight Praise and Gifts of the Spirit |
| 6 | The Walls of Jericho |
| 7 | Greater Judgment, adding 1 damage at three or more notes |
| 8 | David’s Melody |
| 9 | Perfect Harmony |
| 10 | Heavenly Chorus |
| 11 | Greater Resonance |
| 12 | Song of Moses |
| 13 | Unbroken Praise |
| 14 | Greater Rock Band |
| 15 | Let Everything That Hath Breath |

- Begin with 11 HP, 6/12 Faith and 10/10 armor. Gain 2 HP and 3 maximum Faith per level. No automatic Lightweight bonus. Carry Faith between encounters and on load.
- Judgment costs 5 and deals 1 to each eligible foe per round. Only Greater Judgment raises that to 2. One sustained song, three rounds including casting, one-round extension on a correct offense up to three. Refuge and the four-note bonus share one pool for all incoming attacks in a phase.
- The choir's casting question cannot trigger an offensive pulse. Later correct offense, including Finale, can trigger one. A later correct defense in the casting round can already heal 2. Summoning counts toward three rounds.
- Echo requires Resonance and a different legal target. Finale costs no Faith, uses an action, consumes all five notes on success, deals 3 to all plus 3 to the primary, and restores 2 Faith.
- Rock Band keeps all three stones, the 95% chance ceiling, a three-round cooldown and no release from incapacitation. A fresh application is required. No repeats on extension or refresh. Preserve a song only while time remains.
- The ultimate costs 12 Faith, requires three notes, is available once per battle and keeps 7 damage, 30% healing, cleansing, five-note refill and an active-song refresh. No opening cast. In the regular level 15 trials it became available in 100% of supported boss fights and 98.4% of four-minion fights. The ultimate policy won 96.1% of supported boss fights.

## How to read the results

789,888 scripted starts across seven hero levels, three accuracy profiles, ten encounter types and multiple policies. Both initiative orders occurred. Every specific matchup has 128 seeds, so a few percentage points in one matchup deserve caution. This is a design simulation using a copy of the tactical rules with limited player choices. It cannot establish live campaign win rates.

Unless specified, the following boss comparisons pool levels **3, 5, 7, 10, 12 and 15** equally, 768 starts per strategy at 80% Hard accuracy with intact standard armor. A supported boss has two allies. Rounds and questions average victories. HP, Faith, healing and direct damage prevented average all starts. The 814 unresolved starts in the entire study occurred only in deliberately underleveled level 1 boss trials. They were included in denominators, never counted as deaths.

### Genesis

| Level 1 strategy | Single enemy, winning rounds | Two enemies, winning rounds | Mean end HP across both |
| --- | ---: | ---: | ---: |
| Resonance only | 3.65 | 5.02 | 9.47 |
| Judgment first | 4.03 | 4.48 | 9.36 |
| Refuge first | 4.74 | 5.86 | 10.49 |

All three won every regular-profile start in this small opening sample. Judgment cleared **none** by round two. At 55% Hard accuracy, Judgment won 95.3%, basic attacks 94.1%, Refuge 94.9%. The frequent wins are present without Judgment. The choice is already meaningful against a pair.

### Survival and cost

| Supported boss policy | Won | Rounds | Questions | End HP | End Faith | Healed | Prevented |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Judgment, finish with Finale | 79.3% | 12.44 | 21.97 | 7.56 | 25.08 | 0 | 28.16 |
| Refuge, renew when possible | 98.4% | 21.64 | 38.11 | 17.34 | 33.20 | 0 | 70.86 |
| Refuge then switch to Judgment | 85.4% | 14.59 | 26.00 | 8.55 | 25.29 | 0 | 39.71 |
| Restoration when injured, otherwise Judgment | 92.1% | 13.00 | 23.26 | 12.48 | 12.04 | 6.51 | 31.01 |
| Judgment, hold five notes | 78.1% | 12.56 | 22.18 | 7.46 | 25.12 | 0 | 28.42 |
| Judgment, spend immediately | 66.3% | 12.27 | 21.65 | 5.16 | 25.29 | 0 | 25.36 |
| Enter empty, build Faith and use Judgment | 70.2% | 13.42 | 23.77 | 6.27 | 15.79 | 0 | 31.09 |
| Enter empty, basic attacks only | 53.8% | 16.93 | 29.14 | 4.20 | 27.40 | 0 | 36.20 |

**Refuge is valuable.** It costs roughly 16 additional questions per supported boss win compared with Judgment. With half HP and roughly one-quarter armor remaining, the difference grew to **66.4% versus 14.3%**. At level 1 against an intentionally overleveled supported boss, renewing Refuge timed out 73 times out of 128. Switching songs avoided those stalls. Show the player when the lyre cannot beat Guard.

**Solo bosses and zero Faith.** Judgment won 95.7% against solo bosses. Starting empty and rebuilding to Judgment won 95.4%, basic-only from empty won 96.0%. The substantially harder supported fights reward earning and spending Faith. Broken armor cut Judgment’s supported win rate to 37.5%. Half the proposed starting Faith gave 78.5% and full capacity gave 79.0%. Entering empty with injuries and worn armor won only 9.9%. Check long journeys before declaring solo campaign viability.

**Opening pressure.** Judgment won 323/386 (83.7%) hero-first and 286/382 (74.9%) enemy-first supported starts. No regular full-health Judgment deaths occurred before completing two offensive actions. Wounded Judgment had two such deaths in 768. Natural initiative splits are descriptive. They use different seeds.

### Song duration, Finale and Chorus

| Hard accuracy | Mean Judgment rounds per cast, supported boss | Opening Judgment lasted through combat | Win rate |
| --- | ---: | ---: | ---: |
| 55% | 4.30 | 8.1% | 11.6% |
| 80% | 6.46 | 38.2% | 79.3% |
| 93% | 8.85 | 83.9% | 97.5% |

A successful cast ends round one with two rounds remaining. A correct offense then holds the timer steady. The **second later missed offense** ends the song even when misses are separated by correct answers. With no interruption, replacement, ultimate or battle end, the expected duration is 1 + 2/(1 − accuracy), or 11 rounds at 80%. Perfect offense can sustain indefinitely. Short chapter examples ended with the opening Judgment still running 88.8% of the time at regular accuracy. I would keep that reward for consistency and watch long Refuge fights before adding upkeep.

**Finale is useful as a finisher.** The immediate policy successfully used it in 97.1% of supported fights versus 45.4% for selective use. Giving up the fourth-note shield and enhanced Judgment matters. Against four level 10 test minions, spending immediately averaged 4.12 rounds versus holding at 4.43. On supported bosses, selective use beat holding by only 1.2 percentage points, too little to call decisive. Preview the potential kill and post-spend note loss.

**Delayed Chorus** plus Judgment cleared four-minion fixtures in 4.11, 4.05 and 3.90 rounds at levels 10, 12 and 15. Judgment alone took 4.28, 4.32 and 4.20. All won at this accuracy. At level 10 against supported bosses the choir increased wins from 85.2% to 91.4%, but reduced mean end Faith from 28.8 to 9.3. Its price matters across battles.

### Restoration

| Tier | Original damage / heal | First revision | Second proposal | Four healthy targets, proposed HP recovered |
| --- | --- | --- | --- | ---: |
| Easy | 1 / 50% | 1 / 50% | 1 / 25% | 1 |
| Medium | 2 / 50% | 2 / 50% | 2 / 35% | 3 |
| Hard | 3 / 50% | 2 / 50% | 2 / 50% | 4 |
| Very Hard | 4 / 50% | 3 / 50% | 3 / 60% | 8 |

Double damage to one eligible foe, ×1.5 to each of two. Sum actual removed HP after mitigation, multiply once, round up once, then cap by missing HP and floor(40% maximum HP). The example assumes enough missing HP and cap room.

| Restoration on cooldown, supported bosses | Original win / mean healed | First revision | Second proposal |
| --- | ---: | ---: | ---: |
| Easy | 57.9% / 4.49 | 57.9% / 4.49 | 54.6% / 3.48 |
| Medium | 83.7% / 8.27 | 83.7% / 8.27 | 83.6% / 8.11 |
| Hard | 89.2% / 9.96 | 78.8% / 7.56 | 78.8% / 7.56 |
| Very Hard | 88.2% / 10.00 | 81.0% / 8.45 | 84.2% / 10.38 |

**Keep the second proposal for testing.** It gives a reason to choose Hard when enough targets remain, but rounding erases that advantage against a lone target. Four actual damage heals 2 on both Medium and Hard. Medium's accuracy advantage can then make it preferable. In these tests, Hard Restoration on cooldown required 17.64 rounds per supported win versus Judgment’s 12.44. Using it when wounded alongside Judgment is strong. It does not dominate as a repeated offensive move.

### Rock Band

| Levels | Source | Other eligible foes | Barrier |
| --- | ---: | ---: | ---: |
| 4–7 | 3 | 3 | 2 |
| 8–11 | 4 | 4 | 2 |
| 12–13 | 5 | 5 | 2 |
| 14–15 | 7 | 5 | 4 |

**Keep the revised progression.** No replacement target receives the bonus when the original source disappears. The singer remains disabled. The stones deal damage, sustain the remaining song time and grant the barrier. Chance stays at min(95%, 60% + 3% per level).

On 640 supported starts per condition at levels 5–15, a single forced silence produced 77.2% wins without the stones and 89.4% with them. A single forced stun gave 69.8% and 83.6%. The stones activated in 86.4% of these forced tests. Repeated forced stuns raised the gap to 39.7% versus 82.3%. **Do not use these figures as campaign trigger frequencies.** The tactical harness has no natural qualifying hero stun/silence events. The next evidence needed is how often enemies should actually apply one.

### Five-hero reference

Regular profile, same supported fixtures and equipment at levels 3–15. These limited policies omit many hero-specific tools. They show the scale of the encounters and cannot rank the classes.

| Hero and policy | Wins | Rounds per win | Questions per win |
| --- | ---: | ---: | ---: |
| Future Warrior | 99.5% | 15.98 | 27.48 |
| Prodigal Son | 93.0% | 20.45 | 34.97 |
| Archaeologist | 49.6% | 19.06 | 32.51 |
| Minister | 91.1% | 13.76 | 24.59 |
| Bible Scholar | 100% | 10.22 | 17.56 |
| Selah, Judgment and situational Restoration | 92.1% | 13.00 | 23.26 |

**Next design decision.** Define which newly applied effects count as silence or stun. I would start with a fresh enemy-imposed Faith lock as silence, leave item locks and companion stuns out, and require a specific hero stun event for the second trigger. No numerical changes or implementation are implied by these results.
