# Combat balance review

## Next build - Genesis provisions missing on existing saves

- [ ] Reproduce on an isolated copy of a pre-v0.0.0.32 Genesis checkpoint. The current Windows player matches release 311de07. The most recently updated Prodigal checkpoint predates the release, has 12 HP, 1 Faith and no inventory. This is an empty inventory, not just a count of unique slots.
- [ ] The starter grant runs in SelectOccupation, which loading a checkpoint bypasses. Add a one-time, persisted upgrade for eligible older Genesis starts. Deliver three Elijah's Hearth Cakes and three Elijah's Cruses of Water. Preserve existing items, question history and progress. Handle full slots without losing supplies. Never infer eligibility from an empty pouch alone.
- [ ] Verify all five fresh starts, skipped and completed prologues, older saves, the first checkpoint, load and board retry. Confirm two stacks of three, then consume an item and verify no duplicate grant. Check pre-release HP and Faith separately without silently healing an injured character.

## Implemented for Windows testing

[Interactive comparison](../Combat_Balance.html) / [Construct findings](Combat_Balance_Trials.md) / [Grouped results](../Combat_Balance_Trials.tsv)

The user authorized implementing the approved direction and balancing enemies. The choices below are the settings in the isolated Windows test builds. They supersede earlier alternatives for this test. The original decision record and design drafts are preserved below.

- [x] Campaign starting HP/Faith is Knight 18/10, Prodigal 16/1, Archaeologist 14/8, Minister 12/14 and Scholar 10/12. The Prodigal starts at 16 HP and 1 Faith, gains 4 HP and 3 capacity at level 2, then 3 HP and 1 capacity per level. Level 15 gives 59 HP and 17 base Faith before bonuses. Legacy balances above the revised Faith cap remain spendable. New Genesis heroes start full with three cakes and three waters. Inn quizzes recover 25% per correct answer, once per resource rounded halves up. Church and scroll behavior stays separate.
- [x] Melee Parry leaves at least one point before temporary HP. Counter chances start at 40, 30 and 10 percent for Prodigal, Knight and Scholar. Disarm starts at 20. Caps are 40 points above each start. Correct answers unlock the single roll. Successful counters earn +1 or +2 next initiative on Hard or Very Hard. Disarm is melee-only. The Minister can take a hit at zero Faith. Paid defenses commit before the answer.
- [x] Branch using existing first ally order, with both paths available at 10. Add powered actions and defensive reactions for all five heroes. Keep critical qualification independent of the paid accuracy bonus. Charge on a failed attempt. Roll 1d4 for 15%, 20%, 25% or 30% of maximum HP or Faith for cake and water on the board and in combat and spend an attack in combat.
- [x] Apply enemy-specific resistance, trained Strike or special chance at level 9 and extra Guard for armored specialists at 13. Keep the original early-game Fear constraints. Check all 17 profiles and 45 warning configurations.
- [x] Run matched full and half-resource Construct comparisons, isolated progression and save validation, power pricing and recovery checks, and Unity visual review. Build campaign and Construct in the separate Balance Review folder.

### Still outstanding before release

- [ ] Playtest actual chapter bosses and the Fallen Angel. Synthetic boss stress fixtures produced very long low-level fights. Their win rates are unsuitable for release tuning.
- [ ] Test sustained board routes with one shared pouch and spent armor. Review the Minister with empty Faith and wounded Scholar. Gather Easy-answer observations and model real Brace timeout effects.
- [ ] Decide on scaled Faith earnings and final class and enemy tuning after playtest. Percentage items and the requested starting values are active in the campaign.
- [ ] Check new-character creation, checkpoint reload, board retry and inns end to end in the campaign player before release. Keep the previous release ZIP untouched.

---

## Earlier design record
### Original approval split and implementation plan

This was the approval split before implementation. The detailed notes below retain alternatives for comparison. An unchecked task means work remains. Approval of a design direction does not finalize its tuning or authorize applying report-only values to existing saves.

### Completed

- [x] Set the [comparison report](../Combat_Balance.html) starting HP and Faith and verify all five progression views. HP/Faith pairs are Knight 18/10, Prodigal 16/1, Archaeologist 14/8, Minister 12/14 and Scholar 10/12. These starts were subsequently approved for campaign play.
- [x] Record the Guard, critical, Faith spending, recovery and progression findings. The results are linked above.

### Approved direction for design and testing

| Area | Decision |
| --- | --- |
| Faith and difficulty | All five classes should have meaningful ways to spend Faith for reliability. A correct Easy answer with a powerful ability can overcome strong Guard or protect against a heavy hit. Very Hard should offer the greatest potential damage and recovery. Measure misses, overkill and actual Faith returned. |
| Progression | Keep the Prodigal physically ahead of the Archaeologist with slower Faith growth. Keep the Minister's large Faith pool and give him worthwhile expensive actions. Preserve skill affordability at unlock. |
| Parry | Melee only. Reduce incoming damage while retaining risk. Prodigal leads with an 80% cap. Other eligible classes progress at the same rate with lower caps. Weapons and upgraded wraps improve protection. Enemy type and level affect odds. Include Hard and Very Hard initiative rewards. |
| Class defenses | Prodigal specializes in defense and counters or offense and Fear disruption. Archaeologist replaces Parry with Disarm against powered melee attacks. Minister uses Dodge or a 1-Faith shield instead of Parry and Ward Block. Verify Scholar survival and Steady Mind. |
| Supplies and rest | Start new Genesis heroes at full Faith with three cakes and three waters each. Restore both resources at inns based on correct answers, rounded to whole points. Compare percentage-based consumables and scaled Faith rewards. |

### Outstanding decisions

| Decision | What will settle it |
| --- | --- |
| Campaign stats and progression | Compare live values, report starts and proposed growth at every level. Check Team Up at 2 and Triple Team Up at 4. Decide how existing saves retain earned progress. |
| Defense rules | Compare opposed dice with one percentage roll. Finalize class caps, enemy modifiers, minimum damage and wrap upgrades. Resolve powered bow Disarm, zero-Faith Minister versus arrows and the Scholar's actual mitigation. |
| Skill design and pricing | Compare flat, replacement and tiered Prayer damage, accuracy versus Guard, stronger shields, failure costs, criticals and stacking. Choose branch unlocks and costs for each class. Names and numbers below are trials. |
| Recovery | Choose reward scaling, item ranges, inn percentages, rounding ties and church behavior. Check whether small abilities pay for themselves indefinitely. |

### Implementation sequence

1. [ ] **Report first.** Preserve the current report view. Add separate live and trial comparisons for levels 1-15. Start with the Minister against Guard 4 and an incoming 6-point strike. Show all four difficulties, ordinary and powered actions, conditional hit results, expected HP change, overkill and net Faith. Label assumptions and keep simulated data separate from live values.
2. [ ] **Expand the comparison.** Add the other four heroes, equipment, all 17 enemy profiles and move eligibility. Verify that the Prodigal keeps his lead, arrows cannot be parried and every unlocked action is affordable at full Faith.
3. [ ] **Run isolated Construct trials.** Use matched encounters and campaign answer history. Vary one rule at a time before testing combinations. Record survival, turns, effective damage, mitigation, misses, wasted damage and net resource use. Report sparse samples and avoid claiming a winning strategy without evidence.
4. [ ] **Review and choose.** Present the results and unresolved choices together. Confirm campaign values and save behavior before changing live play.
5. [ ] **Roll out and verify.** Check the Git checkpoint before campaign work. Apply agreed rules in shared combat logic, then connect menus, logs and effects. Test new Genesis, old saves, retries, inn rest and item use on isolated saves. Verify report and Construct parity before a test build.

## Findings

The report assumes a correct answer. Its HP costs are expected losses for that hit. Live successful Parry cancels the hit and rolls separately for a counter. The report proposal gives everyone two points of protection and caps the counter roll at 100%, allowing ties. Enemy style does not enter the calculation.

Ward Block is a free basic block catching up to 2 damage on a correct answer. Light Shield adds protection and variable Faith spending. The Scholar description lists Steady Mind but the tabletop reaction offers Scriptural Rebuke. Check actual mitigation before buffing Steady Mind.

## Requested changes for review

- [x] Parry only actual melee strikes. Exclude arrows, fire and other nonphysical attacks. Reduce damage on correct defense even if the counter fails. Keep damage exposure. Separate success from zero damage for logs, animation and initiative. Retain earlier Hard and Very Hard initiative proposal on successful counters.
- [x] Prodigal leads with an 80% ceiling. Other classes advance at the same rate with lower ceilings. Weapons protect better than bare hands. Hand wrap upgrades improve protection. Shield Bearer should remain safer.
- [x] Assign resistance to every enemy. Knights resist, False Prophets are vulnerable when striking in melee. Higher enemy levels lower the chance.
- [x] Archaeologist replaces Parry with third-ranked Disarm. Downgrade a melee power move to a standard strike without special effects or counter damage. Hide for ordinary strikes. A Bowman only qualifies in melee unless a ranged exception is approved.
- [x] Minister loses Parry and Ward Block. Allow Dodge when legal or Shield of Faith for 1 Faith. Resolve zero Faith against arrows before removing Ward Block. Review Scholar survival.
- [x] Every new Genesis hero starts with full Faith, three Elijah’s Hearth Cakes (15-30% maximum HP each) and three Elijah’s Cruses of Water (15-30% maximum Faith each). Grant once on creation, never on reload or board retry. Preserve current saves.
- [x] Inn rest restores a percentage of both HP and Faith rounded to whole points. Allow full HP with missing Faith. Current InnStay awards one missing HP per correct answer across four questions.

## Suggested Construct trial, pending approval

Compare the opposed dice with a single percentage roll after a correct eligible answer so displayed odds match actual conditional odds. Retain weapon damage on counter.

| Reaction | Level 1 vs neutral level 1 | Cap |
| --- | ---: | ---: |
| Prodigal Son Parry | 40% | 80% |
| Future Knight Parry | 30% | 70% |
| Archaeologist Disarm | 20% | 60% |
| Scholar Parry | 10% | 50% |

Add 3 percentage points per hero level after first, subtract 2 per enemy level after first. Add 15 for vulnerable or subtract 15 for resistant. Clamp last between zero and class cap. Level 3 Prodigal vs level 1 gets 61% against a melee False Prophet and 31% against a knight. At level 15 vs level 1 neutral the rates are 80%, 70%, 60% and 50%.

Try 2 protection barehanded and 3 armed, upgraded wraps closing the gap. Try a minimum 1 damage after ordinary armor on correct Parry of a positive hit before temporary HP. Check small hits. Test a free take-hit option with ordinary armor when Minister lacks Faith and cannot dodge.

Try 25% of each maximum per correct answer capped at missing points. Round once per resource with halves up. Two correct at 16 HP and 1 Faith restores up to 8 HP and 1 Faith. Decide separately about church rest.

## Verification before adoption

- [ ] Check all 17 enemy profiles by actual move. Show eligibility, expected damage, Faith cost and counter or downgrade odds separately.
- [ ] Run Construct with campaign answer rates at levels 1, 3, 5, 10 and 15. Compare survival, damage returned, follow-ups, item use and zero-Faith turns. Include archers and repeated specials.
- [ ] Check starter counts, reload, retry, all five inn scores, rounding and Faith-only rest.

## Progression and Faith economy follow-up

These are trial values for the next report comparison. Keep the earlier defense plan. No changes to the current report, saves or game.

### Progression

The report uses the proposed starts with the game's growth rates. The Prodigal gains 2 HP per level versus the Archaeologist's 3. They tie at 20 at level 3, then the Archaeologist leads at level 4. The live game starts both at 12 HP, so the crossover happens earlier.

Try +3 HP for both. Preserve the Archaeologist's durability and the Knight's lead. Give the Prodigal 1 Faith at level 1, 4 at level 2, then +1 per level. This protects Team Up (4 at level 2) and Triple Team Up (6 at level 4). Check whether spending 1 on Shield Bearer before a team attack makes the early budget too tight. Keep other growth unchanged for the first comparison.

| Level | Knight HP | Prodigal HP | Archaeologist HP | Prodigal Faith | Minister Faith |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1 | 18 | 16 | 14 | 1 | 14 |
| 2 | 22 | 19 | 17 | 4 | 18 |
| 4 | 30 | 25 | 23 | 6 | 26 |
| 10 | 54 | 43 | 41 | 12 | 50 |
| 15 | 74 | 58 | 56 | 17 | 70 |

### Prodigal Son branch trials

Use martial arts as inspiration. [Aikikai](https://aikikai.or.jp/eng/aikido/) describes directing force and taking balance. [Japan Karate Association](https://www.jka.or.jp/en/about-jka/techniques/) describes concentrating power into a decisive strike. Offer a choice at level 5 and an upgrade at 10 for testing. Preserve existing ally orders and check unlock conflicts.

- Defense, Redirect. Spend 2 Faith before a melee Parry for +1 protection and +10 percentage points to counter, within the 80% cap. Reduce counter damage by 1, minimum 1. At level 10 also reduce the next incoming hit by 1 after a counter, expiring at combat end. Never stack. Check for counters already dealing 1 and for bonuses wasted at cap.
- Offense, Disrupting Blow. Spend 2 Faith on an attack to remove up to 2 personal Fear on a hit. No World Fear loss, skipped turn or Parry damage boost. Check whether immediate borrowing undoes the effect. At level 10 test Breaking Strike for 8 Faith, normal weapon damage plus 5, ignoring physical mitigation once. No stacking with team attacks. Check which enemies actually mitigate damage.

### Minister burst

Keep growth. Try Prayers of the Righteous at level 10 for 12 Faith, adding 10 damage on a hit once per encounter. Do not multiply the bonus on criticals or combine it with Rebuke Darkness. Compare with a replacement version separately. If an ordinary hit deals X, replacing it with 10 adds only 10 minus X. Confirm the intended interpretation before implementation.

Four Rebuke Darkness hits cost 12 gross Faith and add 8 damage across four actions. Prayer adds 10 in one. Compare the same four attack opportunities with three ordinary follow-ups, identical answer outcomes and the same reward rules. Include misses, refunds, guard, overkill, and how much Faith remains for defense. A 70-point pool may warrant a second use in long boss fights only if tests show an excess.

### Recovery

Campaign tabletop attacks currently award 0/1/2/3 on qualifying hits. At 70 capacity even perfect Very Hard hits take 24 awards to refill from empty without spending. Other board sources exist. Audit map and battle separately.

- Trial A retains current rewards. Trial B adds floor(usable maximum Faith / 20) to Hard and Very Hard qualifying hits only. At 70 this gives 0/1/5/6 and 12 Very Hard hits to refill. Watch for self-funding Rebuke and healing loops. Try half this bonus if smaller skills become effectively free. Keep inn rest as the dependable full refill.
- Trial Elijah's cake and water with one equal roll among 15%, 20%, 25% and 30% of the current usable maximum. Round once, halves up, minimum 1 when missing, capped by missing points. At 70 the rolls give 11, 14, 18 or 21. A 1-point pool only restores 1. Compare with the existing 1d4. Keep item turn costs. Check board and battle previews, other recovery items, starter stock, shop prices and reserved Faith before extending the rule.

### Work order

1. [ ] Add baseline and proposal comparisons to the report with all 15 levels, skill affordability, recovery and damage per Faith. Include the earlier enemy resistance, Disarm and Parry work.
2. [ ] Prototype in isolated Construct trials using matched encounters and campaign answer rates. Compare growth alone, then branches, then rewards and items separately, then together. Include levels 1, 2, 4, 5, 10 and 15, ranged enemies, armored enemies and bosses.
3. [ ] Review survival, turns to win, effective damage per action and per Faith, time empty or capped, item waste, Fear specials prevented and branch usage. Reject inaccessible unlocks and check whether powerful skills crowd out ordinary attacks.
4. [ ] Review results before changing campaign rules. Include save compatibility, new Genesis supplies, inn recovery and the earlier class defense checks in rollout testing.

## Faith-powered choices across difficulties

Design goal. A player can spend scarce Faith to make a correct Easy answer decisive. Very Hard offers the greatest potential damage and Faith return without being the only way through a strong defense. No effect on an incorrect answer or timeout for these trial abilities.

### Why this needs a separate rule

In Rules/TabletopCombat.cs, ordinary attack accuracy is tier (1–4) plus training against Guard. A damage bonus alone cannot cross that threshold. Critical eligibility is a separate check. In Rules/TriviaBattle.cs, standard paid actions spend Faith on commitment, qualifying tabletop hits can earn Faith, and HP loss is capped by remaining enemy health after mitigation. Keep these events distinct in the report.

### Trial rules, pending review

- For selected expensive attacks only, try +3 to the hit check on a correct answer. Easy with no training can then meet Guard 4. Never add this bonus to the critical check. Keep ordinary soak, barriers and immunities unless the ability explicitly bypasses one. Do not let a skill trigger that bonus on a second strike.
- Try Prayers of the Righteous at 12 Faith once per encounter with +7/+8/+9/+10 flat damage across Easy through Very Hard instead of a flat +10 at all tiers. Apply the bonus once outside critical multiplication. Keep the flat version as a comparison. Test retaining the full cost on a wrong answer. Never charge a second time for the accuracy benefit.
- Try a Minister shield upgrade at 6 Faith total in place of the proposed 1-Faith shield. On a correct answer absorb up to 5/6/7/8 direct damage before armor for one hit. No extra basic shield charge, no stacking shields, no cleansing ongoing damage. Check low-Faith and projectile turns. Contrast with ordinary shield under the same incoming strike.
- Keep high-cost skills optional. Smaller attacks and defenses should remain economical against weak targets. Avoid automatic difficulty recommendations or predicted damage labels on combat buttons.

| Hero | Offensive trial | Defensive trial |
| --- | --- | --- |
| Minister | Prayer as above | Enhanced shield as above |
| Future Knight | A committed sword strike gains accuracy | Strengthen Brace for one hit, keep its next-question time penalty |
| Prodigal Son | Breaking Strike can reach Guard, bypasses physical soak once | Improve Redirect protection on melee hits without raising the Parry cap |
| Archaeologist | Improve Expose Weakness against armor, check existing guard bypass before adding accuracy | Disarm reduces a powered melee hit to an ordinary strike, higher tiers add protection |
| Scholar | Improve the reliability of a spell without multiplying its stun duration | Empower Steady Mind after verifying the active tabletop defense path |

### Construct comparison and acceptance checks

1. [ ] Use matched draws for each class and difficulty. Compare basic, low-cost and premium actions against Guard 1–4, armor, barriers, low HP, full HP and bosses. Include measured player accuracy and timeouts by tier. Separate conditional results on correct answers from all attempts.
2. [ ] Log incorrect answers, guard failures, mitigation, HP actually removed, overkill, damage prevented versus the cheaper defense, gross spend, actual Faith credited after caps and net spend. Compare equal action windows, including follow-ups saved by a kill. When net spend is zero or negative report the surplus separately.
3. [ ] Confirm a correct Easy premium attack can clear Guard 4 without buying a critical. A correct Easy enhanced shield should leave at most 1 of a 6-point direct hit before armor. Verify Very Hard retains the largest potential bonus. Check whether scaled rewards make premium skills repeatable indefinitely or whether Easy dominates every encounter.
4. [ ] Show the comparison in the planning report before changing campaign play. These are test values, not measured balance results.
