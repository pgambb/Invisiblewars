# Balance findings and next checks - 23 December 2026

Keep current combat costs and stats for now. The useful signals are boss pacing, armor attrition, and missing telemetry; the existing sample does not justify a blanket class buff or enemy nerf.

Evidence: [full read-only report](Save_Balance_2026-12-23.md), [anonymous encounter summaries](Save_Balance_2026-12-23.json), and `tools/analyze_saved_balance.py`. Five current saves; 6,886 historical combat rows; all 2,044 answer rows paired and parsed. The primary recent sample contains 94 completed fights from the current saves, all wins; that is a selected single-player sample, not a population success rate. No exact builds are recorded and all observations predate build 76. Nine orphan defeat/reset entries were excluded. Player save hashes were unchanged.

## 1. Recheck Abraham boss pacing after the question expansion

The Future Warrior's False Witness fight (F315) took 31 questions over 17 reported rounds. Accuracy was 20/31 (65%). Difficulty mix was 1 Hard, 27 Very Hard and 3 Medium. Earlier telemetry confirmed Hard-question exhaustion on this board. Build 76 supplies fresh questions, so repeat observation with the restored difficulty choice before changing boss health, damage or Fear costs.

Armor was already 0 at boss entry. Eight preceding formation contacts ended at 13, 13, 10, 6, 11, 8, 5 and 0 armor HP; between the fourth and fifth contacts the starting value returned to 16. The log cannot determine whether that increase was repair, equipment or another effect. The hero entered the boss at 30 HP, used a Hearth Cake restoring 10 HP, and finished at 6 HP. Those conditions explain why raw HP loss alone cannot establish that the boss is overtuned.

Next comparison: same loadout, level and answer profile with usable armor versus worn-out armor; keep question availability fixed. This isolates armor contribution from trivia scarcity. Do not modify the player's save to run it.

## 2. Recheck Archaeologist boss pacing with the current Spear

The Genesis boss fight F272 took 35 questions over 19 reported rounds despite 31/35 correct (89%). Most successful attacks late in the fight dealt only 1 HP. There were two recorded Piercing Spear uses; around the first use, recorded Faith went from 11 to 1, consistent with the previously reported old Spear/Faith behavior. This is evidence about that historical run, not a current-rework benchmark.

The later Noah boss was much shorter: 13 questions over 7 rounds, all correct. The hero leveled during that fight, so 23 -> 26 HP is not proof that it dealt no damage.

Next comparison: current one-use Spear, normal whip, Fault Line and delayed Log against the same boss/loadout, recording damage and Faith explicitly. A new class damage buff based solely on F272 could compensate twice for an already-fixed issue.

## 3. Improve telemetry before tuning Fear, stun or automatic attacks

Existing logs capture answer results but omit many automatic actions. The live formation code clears the solo TableMove field, so it cannot identify formation Fear activation frequency. Delayed Log release and companion strikes also lack consistent independent records. Substring counts for "stun", "guard" or "resisted" would produce misleading rates. There is no defensible observed stun/taunt proc percentage from these files.

Add local structured records for build/commit and encounter ID; per-actor action and target; attack/defense rolls; damage before and after protection; status attempts, resistance and duration; cleansing; Faith cost/recovery source; Trap release; companion actions. Preserve existing saves and existing logs. Separate generated review fixtures from player runs. This is the recommended next implementation task, before changing balance constants.

## 4. Keep class comparisons descriptive

Recent Genesis formation medians were 7 questions for Archaeologist (11 fights), 4 for Scholar (35), and 4 for Prodigal Son (13). Accuracy was 97%, 95% and 96%, respectively. These are different loadouts, levels, opponents and repeated runs; they do not isolate class power. Scholar's recent Genesis boss took 9 questions with 100% accuracy, while Prodigal's took 11 at 73%. One boss observation per class is too little to rank them reliably.

Minister has no recent combat cohort under this cutoff. Earlier current-save boss records are retained separately: Genesis 15 questions, Noah 9, Abraham 29. The current Minister Jacob checkpoint has 4 HP and 15 Faith; this is a readiness concern worth noticing before continuing, not evidence of a class defect.

## Delivery and follow-up

Build 76 is already committed, pushed and packaged. This analysis does not require a new player build because it changes no gameplay. Keep the new question supply in the next live runs; add the structured telemetry above, then use the new records for targeted balance comparisons. Continue monitoring Jacob demand and later-board question reserves. The remaining nighttime creature roster follows these measurement tasks.

## Player follow-up: melee mob bonus visibility

Peter reports that the Future Knight frequently faced four enemies without seeing a melee mob bonus. Read-only inspection found that the current rule is contact-based, not a flat bonus from the number of living enemies. TacticalActions.IncomingHit calculates Pressure(target), adds it to EnemyStrike, then records a new distinct melee contact only if damage remains after block/dodge/interception and before temporary HP/armor. Fully blocked attacks do not build pressure. Ranged attacks and support actions do not contribute. Contacts reset per resolved action; the cap is +3.

The current-save recent Knight sample has 76 formation defense answers; 10 result reports include Outnumbered +1 or +2, including some final zero-HP-loss strikes where armor absorbed damage. Thus the bonus did occur in logged fights, but four enemies alone did not guarantee it. TacticalCommands displays it inside transient attack text; there is no persistent mob indicator established by this inspection. This is a rule/feedback mismatch to resolve before drawing conclusions about the Knight's balance, not proof of a missing arithmetic addition.

Player clarification: each additional distinct melee attacker must gain +1 accuracy even if the earlier attack was fully blocked. Implemented in IncomingHit, preserving the per-target/per-action scope and +3 cap. Repeated swings exclude their own attacker from the count. CompanionQA passed four fully blocked attacks (bonuses 0/1/2/3), mixed ranged/melee, repeated-attacker and separate-target cases. This is a correction to the intended rule, not a blanket defense nerf. Historical figures above describe the pre-fix build.
