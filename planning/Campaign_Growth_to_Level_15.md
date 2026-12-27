# Hero and enemy growth through level 15

## Campaign scope for every playable character · 27 December 2026

**The story continues beyond Mount Nebo.** Seven biblical boards are developed today. More adventures and boards will follow. Around level 10 describes one modeled route through the available content. The current level progression extends through 15. Preserve the entire ladder, score thresholds, unlock levels, gear and save compatibility. A shortfall in existing content alone never justifies moving a late ability earlier.

This applies to Future Warrior, Prodigal Son, Archaeologist, Minister, Psalmist, the Watchman and every future class. Drubles is the seventh and last class planned for now. The six existing heroes remain playable. Drubles joins the main campaign in Release 101. Preserve the [approved specification](Watchman/Watchman.md), including Second Wind at 13, Greater Altar Call at 14 and The Spirit of the Lord at 15.

### Reporting requirements

| Evidence | Record separately |
|---|---|
| Current campaign measurements | Name the release, board, route, actual hero level and entry state. Separate observed play from scripted replays and modeled route estimates. Describe Nebo as the endpoint of currently developed content. |
| Staged tests on existing encounters | Identify the forced level, encounter, strategy and loadout. They answer how a hero would perform if present at that level. They cannot establish when a player unlocks an ability. |
| Projected future encounters | Declare assumptions for stronger ordinary enemies, lieutenants, sub-bosses, supported bosses and extended fights. Label sample size, accuracy, equipment, activation conditions, survival and questions. Do not pool these with current results or assume a count of future boards. |

Report opportunity, affordability, activation, release or completion and realized benefit separately. Revisit actual unlock timing and cinematic visibility when later boards exist. A review can flag an unknown. Do not tune solely to increase cinematic appearances. Preserve the Bowman and Twin Captors deliberate-miss checks for hands-on testing.

**Developer starts.** Provide levels 1–15 independently of campaign progress for every enabled hero, with level-appropriate equipment, HP, Faith, abilities and isolated state. See [developer commands, test presets and future projections](CharacterTrials/README.md). Keep the interactive option inside The Construct. The tactical selector now includes all seven heroes. Keep all developer overrides out of live saves and shipping controls.

## Earlier planning and historical values

The following tables reflect the earlier design date. For current base stats use the [production occupation rules](../Invisible%20Wars/Assets/Scripts/Rules/HeroOccupation.cs), the separate Watchman specification and [tested start values](CharacterTrials/Starts.csv).

> **December 20, 2026.** Campaign score now unlocks all 15 hero levels. [Open the interactive balance report](Combat_Balance.html) for live stats, proposed class skills and enemy specialties. Brace, class-specific Parry and the initiative reward are design proposals. [Minion rules](Minion_Fear_and_Progression.md) supersede the early enemy budget notes below.

For combat balance tests, open **Invisible Wars > The Construct > Play in Editor**. Compare attacks, defenses and Fear at the same hero and enemy levels before testing the affected campaign encounter. Use the campaign to verify board entry, rewards and save progression. Both Windows players build from the same Unity project under **Invisible Wars > Build Windows**.

Levels 1 through 6 retain their score thresholds. Levels 7 through 15 start at 75,000, 97,000, 122,000, 150,000, 181,000, 215,000, 252,000, 292,000 and 335,000. The existing score determines level on every board and when a checkpoint loads. Loading an older high-score checkpoint preserves stored current HP and Faith while raising the caps. Normal in-game promotion adds the HP increase once. Attack training activates at 9 and 13. Score earnings remain unchanged. The available boards may end before a player reaches 335,000.

Unity verified all thresholds, all 75 hero and level save combinations, repeated promotions and five older high-score saves using isolated storage. Windows campaign build and test ZIP passed. Human campaign pacing review remains open.

| Class | Current level 6 HP / Faith | Level 15 HP / Faith | Possible late-game specialty |
| --- | --- | --- | --- |
| Future Warrior | 32 / 13 | 68 / 22 | Choose whether a successful guard sets up a counter or protects the next turn. |
| Archaeologist | 27 / 18 | 54 / 36 | Carry an exposed weakness into the next hit, giving another reason to time the skill. |
| Bible Scholar | 20 / 23 | 38 / 50 | Choose a clue or extra reading time before a difficult question. |
| Minister | 16 / 28 | 25 / 64 | Let a well-timed heal turn excess healing into a small ward. |
| Prodigal Son | 22 / 16 | 40 / 43 | After a successful team attack, choose an offensive or defensive order for the next turn. |

The table extends current per-level gains. The Prodigal Son's three victory milestones bring his Faith caps to 19 and 46. Other blessings and gear are excluded. Equipment ranks come from individual drops. Use the milestone table below for class refinements. Playtest ceilings on automatic dodge, proc and resurrection chances, and on high-Faith equipment triggers, before enabling higher levels. Preserve existing player unlocks.

Ordinary minions start with 2 personal Fear. Their capacity and the chance of spending Fear depend on level. See the linked minion rules for chapter ranges, spending and enemy HP exceptions.

## Encounter pacing and HP budgets

Peter's original game took about five correct answers for a minion, seven to nine for a lieutenant, and ten to fifteen for a boss. Keep HP, so question difficulty, weapons, and a decisive Faith skill can all change the finishing blow. For tuning, count **landed ordinary attacks** under familiar conditions. Also record total questions, elapsed time, misses, defensive turns and unused Faith. A player choosing Easy or taking a turn to defend will see a different pace. At 75% accuracy, five landed attacks take about seven questions on average before defensive turns.

| Encounter | Target landed ordinary attacks | Level 7-8 HP at ~3.3 damage per hit | Level 9-12 HP at ~4.5 per hit | Level 13-15 HP at ~5.6 per hit |
| --- | --- | ---: | ---: | ---: |
| Minion | About 5 | 16 | 22 | 28 |
| Lieutenant | 7-9 | 23-29 | 32-40 | 39-50 |
| Sub-boss | 9-11 (proposed) | 30-36 | 41-49 | 50-61 |
| Chapter boss | 10-15 | 33-49 | 45-67 | 56-84 |

These are **final encounter HP** for upcoming content. Do not add the existing per-level HP bonus on top. The overlap at the top is deliberate. A two-creature sub-boss can make nine hits tense with a shared HP bar and a coordinated guard. A chapter boss can justify twelve with a phase change and a clearly signaled opening. If a wall normally absorbs four damage, include those four points in the fight's effective HP budget. Keep repeated patrol fights near the low end, with occasional lighter scouts where the board needs them. Use the chapter and enemy role to author the challenge; returning with a stronger character should still feel faster.

**Where the damage growth comes from.** Attack training adds +1 to the ordinary attack at level 9 and +2 total at 13. Apply it once per attack action, including a team attack. Leave item throws, status ticks and defensive questions on their own rules. This gives every hero a reliable improvement even if no weapon drops. The table assumes Hard's base 3 damage, the proposed training bonus, and roughly 0.3-0.6 expected weapon damage. These are benchmark loads, not gear requirements. Recalculate HP from observed mixed-tier damage before expanding a band.

### Implemented attack training and encounter HP

All five classes gain +1 attack damage at hero level 9 and +2 total at level 13. Apply training after the attack multiplier and before guard and resistance. Coordinated attacks receive the bonus once. Item-only throws, ongoing damage, defensive questions and board quizzes keep their existing calculations. The attack preview includes training.

Ordinary minion HP is capped at 22 for levels 8 through 12 and 28 from level 13. Guard and soak rise at level 9. Authored lower values remain in place. Lieutenants, sub-bosses and bosses keep their separate HP budgets.

**Verification on the implemented rules.** The Construct checked 28 level/role combinations and 196 attack preview and resolution cases, including both Prodigal team attacks. A separate run played 288 three-fight sequences at levels 10 and 15 (Rope Cutter, Idol Bearer, Cinder Herald) with HP, Faith and World Fear carried forward. All sequences cleared under the simulated 85% accuracy policy. Saving the offensive skill until the boss versus spending whenever affordable produced median boss lengths of 7 versus 7 questions for the Future Warrior, 7 versus 7.5 for the Minister, and 7.5 versus 9 for the Prodigal Son. The Prodigal Son entered the boss with median Faith of 35.5 versus 10. These figures pool both levels and measure this specific three-fight route.

### Construct pacing benchmark, December 15, 2026

The baseline was commit `02abf46`. The comparison added the proposed training bonus to each ordinary attack action, once, before guard and resistance. A level 9 hero gained +1 and a level 13 hero gained +2 total. This comparison ran in the verification copy.

**Median questions to victory with correct Hard answers and ordinary attacks.** Each cell shows baseline / with training.

| Opponent and combat role | Level 6 | Level 10 | Level 15 | Target |
|---|---:|---:|---:|---:|
| Rope Cutter, minion | 5 / 5 | 8 / 6 | 10 / 7 | About 5 |
| Idol Bearer, lieutenant | 8 / 8 | 10 / 8 | 13 / 8 | 7?9 |
| Twin Captors, sub-boss | 10 / 10 | 10 / 8 | 13 / 8 | 9?11 |
| Cinder Herald, chapter boss | 9 / 9 | 11 / 9 | 16 / 10 | 10?15 |

**Mixed questions at 85% simulated accuracy.** Each cell shows median total questions with ordinary attacks / with Sword of Truth whenever affordable.

| Opponent | Baseline level 6 | Baseline level 10 | Baseline level 15 | Training level 6 | Training level 10 | Training level 15 |
|---|---:|---:|---:|---:|---:|---:|
| Rope Cutter | 6 / 3 | 9 / 4.5 | 12.5 / 6.5 | 6 / 3 | 7 / 4 | 8 / 5 |
| Idol Bearer | 9 / 5 | 12 / 7 | 15 / 8.5 | 9 / 5 | 9 / 6 | 9.5 / 6.5 |
| Twin Captors | 12.5 / 6.5 | 12 / 6.5 | 15 / 7 | 12.5 / 6.5 | 9 / 5.5 | 9 / 5.5 |
| Cinder Herald | 10.5 / 5.5 | 13 / 7 | 19 / 9 | 10.5 / 5.5 | 10 / 6 | 11.5 / 7 |

The Construct supplied the opponent, HP, level, Fear role and hero setup. Each version ran 24 seeds for each of four opponents, three levels and three attack policies (864 fights per version). The Future Warrior entered at the enemy's level with full HP and Faith, +1 weapon and armor, and zero World Fear. Mixed rolls selected 25% Medium, 60% Hard and 15% Very Hard, using the closest available tier when locked. The same seeds drove both versions. The runner resolved combat questions directly, permitted eligible enemy Fear rolls and used no items or defensive actions. These counts measure combat resolution. They exclude reading time, question-format difficulty and board attrition. The Warrior won every simulated fight. This is a pacing comparison, not a campaign survival estimate.

**Balance decision.** Advance the training bonus to cross-class testing. At level 15 it brought the lieutenant from 13 ordinary answers to 8. For higher-level minions, test the proposed final HP budgets of 22 and 28 at levels 10 and 15; the Rope Cutter reached 25 and 35. Preserve a payoff for arriving at a boss with Faith. Run the Captors and Herald again with ranged and low-Faith heroes before adjusting boss HP or Fear recovery. The Captors stayed at 34 HP across all three levels, so they give a useful comparison for how much guards change fight length.

### Ranged and low-Faith follow-up

The Construct ran 4,608 paired simulations using the Future Warrior and Minister at levels 10 and 15, entering each fight with either full or zero Faith. Each combination used 24 seeds. Three configurations compared the current game, attack training alone, and attack training plus a Rope Cutter HP ceiling (22 at level 10 and 28 at level 15). Another 384 fights tested the Twin Captors at 40 HP with training. All changes in this pass were experimental.

| Opponent in the candidate setup | Median correct Hard answers at level 10 | Median correct Hard answers at level 15 |
|---|---:|---:|
| Rope Cutter (22 / 28 HP) | 5 | 6 |
| Idol Bearer | 8 | 9 |
| Twin Captors (40 HP) | 9 | 9 |
| Cinder Herald | 9 | 10 |

These medians are for ordinary attacks with zero entry Faith and matched for both heroes. At level 15 the original Rope Cutter took 11 answers, training alone took 7, and the 28-HP candidate took 6. Moving the Captors from 34 to 40 HP raised the trained ordinary-attack median from 8 to 9 at both levels.

The second policy used the earlier mixed difficulty distribution and 85% simulated accuracy. It spent Faith on Sword of Truth or Rebuke Darkness whenever affordable. With training, the level-15 Cinder Herald took the Warrior 7 questions from full Faith and 8 from zero. The Minister took 7.5 and 9 respectively. Across both experiments nine losses occurred, all on the same Minister answer seed. The tests used full starting HP, +1 gear, zero starting World Fear and no healing, items or defensive actions. These results measure fight length; they give limited evidence about survival or the lasting cost of spending Faith across a board.

**Recommendation.** Carry the attack training values, the 22/28 HP minion benchmarks and the 40 HP high-level Captors variant into the level 7?15 prototype. Preserve the existing campaign encounters while evaluating the other three classes. Check multi-hit and ally attacks for double-counted training, and repeat a short sequence of fights with HP and Faith carried forward before tuning boss Fear income.

### Level 8 environmental defenses

Adapt, Endure, Quench, I Believe and Prayer Shawl unlock at level 8. Playtest environmental pressure against quick and slow readers on the Noah and Joseph boards before changing these costs. [Environmental Fear rules and class costs](Enemy_Fear_Skills.md#environmental-fear-and-stacking-cold)


## Enemy Fear growth and direct attacks

Proposed for the level 7-15 prototype. Current combat already combines local and World Fear, checks affordability and eligibility, and lets wounded bosses ready moves more often. Give each rank both a spending budget and a frequency target. A well-funded chapter boss should still feel dangerous when World Fear is zero. A high World Fear run should give that boss access to its more expensive moves.

| Rank | Starting local Fear at enemy levels 1-5 / 6-10 / 11-15 | Base chance to ready any eligible Fear move per question | Local Fear recovered during the fight | First playtest target |
| --- | --- | ---: | --- | --- |
| Minion | 3 / 4 / 5 | 25% | None | Usually 0-1 moves in five attack questions |
| Lieutenant | 6 / 8 / 10 | 40% | +1 per three resolved questions | About 2-3 moves over an ordinary fight |
| Sub-boss | 10 / 13 / 16 | 55% | +1 per two resolved questions | About 3-5 moves, including a signature attack |
| Chapter boss | 16 / 20 / 24 | 65% | +1 per resolved question | About 6-9 moves in twelve questions, mixing strikes, guards and pressure |

Use **one readiness roll per question** across ordinary specials, counters and direct attacks. The rank base replaces the old base chances for this prototype. Add the existing board Fear bonus and a proposed +1 percentage point per Faith spent this turn (maximum +5). For chapter bosses also add up to 15 percentage points in proportion to missing HP. Cap the final chance at 85%. A passive such as Ember Mantle continues on its own schedule. A question with a pending direct strike cannot also queue a second Fear attack. Roll once even if the player opens a menu, changes stance or presses a skill. Spend local Fear first and use World Fear for a shortfall under existing spending restrictions. Recovery tops out at the starting local budget and happens once per resolved question. Preserve authored exceptions such as the Twin Captors' opening combo when migrating a board.

A twelve-question boss with 16 starting Fear and eleven recovery opportunities before the final choice can spend up to 27 local Fear. That funds six 4-Fear moves even if the hero arrives with World Fear at zero. Keep big direct attacks interspersed with cheaper guards and pressure. Require at least one intervening question between direct attacks, and two after an ability lock. Show the player a clear opening to spend Faith offensively.

### How a telegraphed direct strike resolves

* Reveal the move **before the player commits Attack, Defend or an exclusive Faith action**. Show its incoming damage, any secondary effect and the defense condition. A direct strike rolled late, for example after a Faith commitment, must be held for the next decision. Keep the Scholar's existing pre-question Rebuke window for a pending Fear move. A successful interrupt ends the threat.
* **Attack** trades HP for tempo. A correct answer still lands the hero's attack. If the enemy survives, its readied strike lands even on a correct Very Hard answer. On a miss, use the greater of normal miss damage or the readied strike, once. Armor and applicable status resistance still work. Defeating the attacker cancels its unresolved strike.
* **Defend** trades the hero's attack for safety and the normal correct-answer Faith reward. For the pilot, every class that correctly answers the displayed tier or higher avoids the entire direct strike and its rider. An easier correct answer grants 2 extra block before the class's normal defense and armor handle the remainder. A wrong answer uses the move's ordinary damage and rider under the existing miss defenses. Keep Faith absorption tied to actual remaining damage. Preview the result before commitment.
* Use each class's own block animation. The Warrior braces, the Minister raises his light shield, the Scholar dodges, the Archaeologist takes cover, and the Prodigal Son's ally intercepts. If a threatened hero cannot ready their class defense (for example a Minister at zero Faith), offer a basic brace for this telegraph at zero cost with the same displayed question requirement. Keep Defend accessible during any ability lock.

| Candidate | Eligible enemy and tell | Fear and threat for first test | Successful defense |
| --- | --- | --- | --- |
| Water Wave | Water-themed fallen angel. Water draws back from the hero's feet before the crest rises. | 3 Fear, 3 direct damage. First introduction to the choice. | Medium or higher avoids the wave. |
| Rock Tornado | Earth-themed fallen angel. Loose stones orbit an empty center, then sweep across the lane. | 5 Fear, 5 physical damage in one hit. Candidate late earth boss move; retain Genesis's introductory tuning. | Hard or higher avoids the debris. |
| Flame Jet | Fire-themed fallen angel. A bright cone marks the lane before the sustained jet. | 4 Fear, 4 direct damage plus one application of existing Burning. Distinct from the Pitch Bearer's physical pitch wall and the Herald's existing Cinder Wave. | Hard or higher avoids both. Matching chest resistance protects against subsequent Burn ticks if caught. |
| Chain Snare | A lieutenant or sub-boss visibly equipped with a ball and chain. It swings the weight low and points at one active skill. | 3 Fear, 2 physical damage and lock the named skill for the next question. Select only an unlocked, usable offensive skill; skip this move if there is no target. | Medium or higher avoids damage and the lock. Show the skill returning after one resolved question. |

**Playable pilot.** Ranked combat now uses the table's local Fear budgets and recovery. The Accuser of Nebo can ready Water Wave; the Idol Bearer and designated wilderness runner lieutenant can ready Chain Snare when the hero has an eligible offensive skill. Gather Dread is queued on chapter bosses, the Twin Captors and those lieutenants. It spends 2 Fear and lasts two resolved questions. The enemy braces, draws in violet motes and blocks up to 2 damage per question while gaining 2 extra local Fear on each answer. It enters the stance only when at least 3 local Fear is missing, stays within its rank's capacity, and cannot ready another Fear move during the charge. Expose Weakness and a piercing spear bypass the charge guard. The Grove Spirit keeps its separate physical resistance. Rock Tornado and Flame Jet remain later candidates.

**First test.** Pair Chain Snare on one level 7 lieutenant with Water Wave on a prototype chapter boss. Use identical incoming attacks for all five classes at zero, half and full Faith, with ordinary gear and with matching resistance where relevant. Record Fear readied, paid, resisted, spent from the world pool and skipped for lack of funds; count actual attack opportunities, forced defensive turns, HP lost on correct attacks and questions to win. On the boss, compare a low-World-Fear run to an idol-heavy run. If repeat defense pushes a twelve-hit boss well past fifteen total questions for an accurate player, lower the share of direct attacks or effective HP before reducing its overall Fear activity. Tune the four new moves here before assigning them across the campaign.

## First playable band to prototype

Projected base stats, shown as HP / maximum Faith. These extend the current formulas. The Prodigal Son can earn up to three additional maximum Faith from his existing victory milestones. Permanent blessings and temporary reservations are separate.

| Class | Level 7 | Level 8 | Level 9 | Level 8 skill refinement to test |
| --- | --- | --- | --- | --- |
| Future Warrior | 36 / 14 | 40 / 15 | 44 / 16 | Shield of Faith can carry 1 protection into the next exchange. |
| Archaeologist | 30 / 20 | 33 / 22 | 36 / 24 | Expose Weakness II marks the enemy for +1 on the following hit. |
| Bible Scholar | 22 / 26 | 24 / 29 | 26 / 32 | Discernment also adds 2 seconds to an eligible question. |
| Minister | 17 / 32 | 18 / 36 | 19 / 40 | Healing Prayer recovers 3 HP on a correct answer. |
| Prodigal Son | 24 / 19 | 26 / 22 | 28 / 25 | Triple Team Up's shield bearer covers 1 damage on the next incoming hit. |

**Two worked fights.** A planning simulation used 2,000 paired seeds (0-1,999), level 7, correct Hard answers, and one +1 weapon. Each hit rolled for gear using the current chance after spending Faith, then rolled the skill. Correct Hard answers restored 2 Faith, capped by class. These estimates isolate outgoing damage; enemy actions, gear traits, status, defenses and misses need the in-game pass.

1. **A minion followed by an elemental lieutenant.** Evaluate a 16 HP minion and a 26 HP lieutenant separately so each class has the same starting conditions. With basic attacks and zero starting Faith, Warrior and Minister both had median lengths of 5 and 8 hits respectively. Without a weapon drop those became 6 and 9. Starting full and spending on every affordable attack, the Warrior's Sword of Truth brought the lieutenant to a median of 4 hits, the Minister's Rebuke Darkness to 5. Against a contact-fire lieutenant, keep the same 26 HP and compare the Warrior timing a shield during the hot phase with the Minister firing from range. Count defensive questions and HP lost separately; then repeat with a matching chest piece. The elemental comparison is a playtest, not a simulated result.
2. **A 40 HP chapter boss.** A level 7 Scholar using basic attacks from empty took a median of 12 correct Hard answers. Casting Call Fire Down as soon as 8 Faith was available brought that to 10 from empty or 8 from a full 26 Faith. With a starter weapon those medians were 14, 12 and 8. Keep that payoff visible. An eight-hit win after bringing a full bar is a successful use of Faith, even though twelve was the basic-attack target. In Unity, also measure how often the stun prevents a signature move and how frequently the Scholar sees the second phase.

**First balance issue to watch.** Sword of Truth costs 2 Faith for +3 damage and a correct Hard answer earns 2 back. A Warrior can sustain it against a lieutenant after a single opening Hard hit. Keep that as the first test's control. If testers always choose it and stop saving for bigger skills, trial a 3-Faith cost for its upgraded version against the same encounters before raising enemy HP. For every class, compare full, half and empty starts, an ordinary and starter weapon, mixed difficulty choices, and low/high World Fear. Track survival as well as speed, especially for the low-HP Minister. On a complete board, record how much Faith actually carries from the last minion into the boss room.

## Agreed development order

Map the five classes through level 15 on one page. For each milestone, show the existing skill it replaces, the new effect, its Faith cost and the enemy behavior it answers. Build and playtest levels 7-9 first. Use the four encounter targets above and compare basic attacks with deliberate Faith spending. Track accuracy separately from correct answers needed to win. Compare ordinary armor, matching resistance, and healing or cleansing in the same encounter before expanding the gear catalog. The current individual-piece design supersedes the older slot-perk and +2 ceiling proposals below. [Equipment plan](Equipment_and_Progression.md)

Defer durability until after that comparison. Candidate test values are 12 resistance uses and four ordinary victories' silver for a full inn repair. Spend one use each time the garment prevents matching status damage. At zero, suspend its resistance and keep its ordinary armor rank. Measure encounters between repairs and access to inns before changing silver drops.

## Class milestones through level 15

The [current specialty and level-choice proposal](Hero_Specialties_and_Level_Choices.md) expands all five classes and moves the first specialty refinement to level 7. The table below records the earlier single-path proposal for comparison.

Design targets for the first balance pass. Levels 1-6 retain their playable skills. HP and Faith grow each level. Levels 9 and 13 apply the ordinary attack training bonus above. Level 8 replaces the listed skill in its existing slot. At 10 choose one branch for that skill. Levels 12 and 15 refine the chosen branch. Each activation pays the listed Faith cost once. Branch effects expire with the encounter. All costs and effects after level 6 are proposed.

| Class and playable predecessor | Level 8 replacement | Level 10 choice | Level 12 improvement | Level 15 mastery | Encounter to test |
|---|---|---|---|---|---|
| Future Knight ? Shield of Faith, 3 Faith | After a successful shield block, absorb 1 from the next direct hit before the following answer resolves. 3 Faith. | Guard keeps the follow-up protection. Riposte replaces it with +1 on the next landed melee attack. 3 Faith. | Guard absorbs 2. Riposte adds 2. | Once per encounter Guard also covers a second direct hit, or Riposte pierces 2 ordinary guard on that attack. 3 Faith throughout. | A lieutenant with a two-hit attack, followed by a guarded boss. |
| Archaeologist ? Expose Weakness II, 5 Faith when ready | A successful exposure also marks the enemy through the next answer. The next correct hit adds 1. 5 Faith. | Breach lets the marked hit pierce 1 guard. Patience lets the mark survive one miss. 5 Faith. | Breach pierces 2 guard. Patience adds 2 on consuming the mark. | Once per fight Breach ignores all ordinary guard on the marked hit, or Patience carries the mark into one additional correct hit. 5 Faith. | A guarded enemy that alternates between guarding and attacking. |
| Bible Scholar ? Discernment, 3 Faith | Hide one wrong choice and add 2 seconds on an eligible question. 3 Faith. | Study adds 4 seconds instead. Insight keeps 2 seconds and refunds 1 Faith on a correct Hard or harder answer. 3 Faith up front. | Study adds 5 seconds. Insight refunds 2 once per fight, then 1. | Once per fight Study cancels one timer penalty, or Insight also reveals the next enemy Fear intent when one is scheduled. 3 Faith. | A timer-cutting enemy. Preserve current question-format restrictions. |
| Minister ? Healing Prayer, 6 Faith | Recover 3 HP on a correct answer. 6 Faith. | Shelter converts up to 1 excess healing into protection against the next direct hit. Relief reduces the next Burn or Poison damage by 1. 6 Faith. | Shelter can store 2. Relief covers two status damage events. | Once per fight Shelter can store 3, or Relief clears one active Burn or Poison after healing. 6 Faith. | A direct counter followed by attrition. Cap recovery at max HP and consume protection only when useful. |
| Prodigal Son ? Triple Team Up, 6 Faith | Keep the +4 hit. On success the shield bearer blocks 1 from the next direct hit through the next answer. 6 Faith. | Hold keeps that protection. Press trades it for +1 on the next landed attack through the next answer. 6 Faith. | Hold blocks 2. Press adds 2. | Once per encounter Hold covers a second direct hit, or Press lets its follow-up ignore ordinary guard. 6 Faith. | A boss with alternating contact risk. Keep Team Up available for 4 Faith and roll contact retaliation once per team action. |

Test levels 7-9 with the same class, encounter seed and gear before and after the level 8 refinement. Record questions to win, HP lost to misses and passives separately, Faith spent, and how often each refinement changed an outcome. Keep the current playable cap until the first band has been balanced.

## Playable enemy passive for Noah's Cinder Herald

Peter wants some enemies to threaten the hero after a successful attack. Test one visible passive, **Ember Mantle**. Before the player commits a skill or chooses difficulty, show when the mantle is glowing and what contact risks. Each hot or cool phase lasts a hidden 1d4 resolved questions at hero levels 1 through 4, or 1d6 at level 5 and above. The current phase stays visible. While glowing, roll once per landed melee action for a 25% chance of inflicting ordinary Burning. A combination gets one roll even if several hits land. An entirely ranged action avoids contact. The Archaeologist's whip has reach and stays outside the flames. The Minister's normal attack and the Scholar's Call Fire Down also stay clear. Improvised Weapon deals up to 3 Blessed damage on a correct answer. If the target survives, offer a whip follow-up or let the player stay back.

Each class can choose its defensive stance before difficulty selection. See the class defenses below for the protection and Faith budget. A miss gives the enemy one attack under the usual defensive rules. The hero stays out of contact. Existing ongoing effects still resolve.

For this playtest Joseph's Grief Bearer can ready Frost Gale, Jacob's Sower signals Venom Thorns with green mist, and the Accuser of Nebo can ready Storm Field. The field reaches a whip that connects. Staying back after the throw avoids the electrical counter. Hard or higher interrupts the field. The four effects use rising flames, pale frost, drifting mist and branching arcs. Reduced Motion holds the aura pattern steady.

Resolve and credit the correct answer and its full attack first. Skip retaliation on a killing blow or if the hero is already Burning. On a trigger, show the source and apply a 1 HP burn starting on the next question, using the usual extinguish and chest-resistance rules. The Herald's existing Ember Brand retains its separate 2 HP strength. Show the stronger warning when appropriate and test that the two sources cannot stack or downgrade an active burn.

Test with the Prodigal Son carrying ordinary gear as well as with a ranged hero and a Burn-resistant mantle. The melee hero should be able to take a calculated risk during the glow, save a burst for a cool turn, or extinguish the burn by answering well. Record retaliation damage separately from damage on misses and ask testers what they would do differently after seeing the passive once.

## Combat pacing and the Faith reserve

### Class defenses in the Windows playtest

- [x] Minister Light Shield spacing. During the brace, have the Minister step back far enough to leave a visible gap between his body and the shield. At impact, the enemy's weapon should meet the outer face of the shield while the Minister stays behind it. Check the contact frame against the Pitch Bearer on Noah's board.

All five classes have a distinct defense before difficulty selection. A defensive question uses the turn, deals no outgoing damage and keeps the hero out of contact. A miss gives the enemy its usual attack. On a correct answer, apply the class defense to one direct hit, then resolve remaining damage through existing armor and defenses. Burning and poison keep their own timing. Each class mechanic rolls or absorbs only once per hit, including when it also exists as a passive.

| Class | Protection on a correct answer | Animation at impact |
|---|---|---|
| Future Knight | Keep the free shield brace at 1 / 2 / 3 / 4 HP across Easy through Very Hard. Criticals can exceed the block. | Plant both feet, lift the equipped shield and recoil behind it. |
| Minister | Require at least 1 available Faith to form the shield. The answer blocks 1 / 1 / 2 / 2. Redirect remaining damage to Faith at 1:1, up to 25% of available Faith at commitment, rounded up, capped at 3 per hit. Spend only what absorbs damage. | Lift the open Bible and point. Light traces a kite shield from the fingertip. On contact, ripples travel down the shield and the Faith bar shows the amount spent. |
| Bible Scholar | Dodge 1 / 1 / 2 / 2. An active, successful Scan Weakness avoids another 2. Then spend up to 2 available Faith at 1:1 against remaining damage. Apply Scan before spending. Reserve the existing level-six passive dodge for ordinary incoming hits so the deliberate dodge never rolls twice. | Watch the weapon, turn a shoulder and sidestep its path. With Scan, pulse the red reticle over the enemy just before the sidestep. |
| Archaeologist | Take Cover uses Fieldcraft for this hit: 45% base plus 20 percentage points gives 65% on a correct Defend. Block 2 HP, or 3 with Improved Fieldcraft active. Allow ordinary cover for one turn even before learning sustained Fieldcraft. A miss grants no stance bonus; any already-active Fieldcraft gets its usual single roll. | The Archaeologist spots a loose slab, hooks its edge with his whip and pulls it upright as he drops behind it. Anchor the slab to its spot on the battlefield. On impact it chips and falls flat. Improved Fieldcraft uses a larger, layered slab. Show sustained readiness on the skill icon between blocks. |
| Prodigal Son | Call the shield bearer deliberately, including at zero Faith. Block 1 / 2 / 2 / 3 for free. This takes the entire attack turn. Use one shield interception even when Call for Aid is ready. | The bearer steps across the Son, braces and catches the blow while the Son ducks behind his shoulder. |

Use Faith available before the answer for both budgets, excluding reserved Faith. Award normal correct-answer Faith after absorption. Show Faith spent and earned separately. For example, against an ordinary 4-damage Very Hard hit, a Minister starting with 1 Faith blocks 2, spends 1 Faith and takes 1 HP before armor. At 5 starting Faith he can spend 2 and cover the hit. A Scholar with an active scan covers all 4 without spending. The Son covers 3 even at zero Faith. Test an ordinary hit and a critical for every class at empty, low and full Faith. In Reduced Motion, hold the defensive pose and show a single impact cue with the same result text.

HP and damage can both grow for an epic RPG feel. Tune their ratio using actual answers per encounter for each class. Use five landed basic attacks as the minion benchmark, then measure how much affordable skills shorten it. Count misses, guards and healing when measuring elapsed questions. For bosses, compare the same hero arriving full, half-full and nearly empty. The full-Faith hero should be able to spend a meaningful fraction of the meter and take a visible chunk off the boss. The nearly empty hero should still have a route to victory through strong answers, with meaningful exposure to boss Fear while rebuilding. Measure net Faith gained between bursts so routine regeneration cannot sustain repeated finishers indefinitely. Treat the HP and Fear bands above as provisional tuning examples.

## Shared map skills and altar construction

Prayer Time uses a map rest action to recover 2 Faith. Fasting uses a map rest action to exchange HP for Faith at 1:1, with the amount rolled on 1d4. Fasting preserves the hero's last HP and charges only for Faith the hero can receive. Both actions use the patrol and turn rules for ordinary field rests.

On an empty rest space, the hero can commit David's Smooth Stone to an altar. Starting requires the stone and at least 4 available Faith. Confirming spends the stone and the first day's 1 Faith. Each later building day costs 1 Faith when committed. Defending a completed stage costs no additional building fee. Each build or continue press grants Fear and spends a turn, including an attempt that ends in a wrong answer. Four correct answers complete the altar. The questions progress through Easy, Medium, Hard and Very Hard. Animate each stage and retain the percentage completed between turns. A wrong answer or voluntarily leaving before completion collapses the altar. Patrols can interrupt and attack on each of the four build turns. If a patrol attacks after a correct answer, the hero must defeat it on that square to keep the stage just earned. This includes defending the completed altar on the fourth turn.

**Approved altar reward and destruction.** While the completed altar stands, the hero recovers 4 Faith per square actually crossed, up to their Faith cap. A roll of five interrupted after two squares awards up to 8 Faith. Resolve recovery as the hero crosses each square. Once the hero leaves the altar, a patrol landing on its square knocks it over. The hero keeps Faith already earned, even if the patrol destroys the altar on the same roll. An undisturbed altar lasts for the remainder of the board. Only one altar may stand on a board at a time. After a patrol tears it down, the hero may build a replacement on that board with another David's Smooth Stone and the usual Faith cost.

**Approved World Fear protection.** Retain the accumulated World Fear total. While the completed altar stands, suspend active World Fear effects and prevent new ones from triggering. Enemies can still use their own combat Fear skills. When the altar falls, World Fear effects resume at the current total.

An unattended altar gives ordinary patrols one 15% search roll per active patrol phase. A successful search sends one patrol to the altar if its square is available. Ordinary patrol movement can also find it. Frozen patrols skip the search. Egyptian chariots can look along their existing loop while outside hero-pursuit range. They must reach the altar within their normal movement allowance.

## Eye for Stone and Improvised Weapon

The Archaeologist learns Eye for Stone with Improvised Weapon. Each completed board Search independently rolls for one Fieldstone. Start at 30% and add two percentage points per character level gained after learning the skill, capped at 50%. Keep the ordinary treasure roll and vouchers intact. Only the Archaeologist can find Fieldstones. Keep up to three in a dedicated stack outside pouch capacity, with the count visible in the pouch and Improvised Weapon picker. Fieldstones serve only as ammunition for this skill. Altar construction still requires David's Smooth Stone.

Commit one eligible item or Fieldstone per use. On a correct answer, show the toss landing for 3 Blessed damage. If the enemy survives, show the Archaeologist closing in for his normal melee strike. Apply grove resistance to the melee strike according to his own active effects. The toss carries its own blessing for that impact. A miss spends the committed item and follows the usual miss resolution.

## Discovery and advancement cue

Show a yellow exclamation mark above the active hero model for every class for discoveries and newly available skill or gift choices. Give it a slight glow, play a short recognizable chime on appearance, then fade the mark. Play the advancement chime once when the relevant choice button first becomes available on the board. Opening the picker clears the overhead mark. Confirming a choice is silent. Use the same cue for the Archaeologist finding a Fieldstone, ordinary board finds, cache discoveries, and newly awarded loot.

A Search that yields a Fieldstone and treasure plays one chime and names both finds in the reward feedback. When a choice is pending, briefly highlight the corresponding “Choose a Skill” or “Choose a Gift” button and leave a small yellow mark on that button until the choice is made. Returning from a menu or loading a save should restore pending indicators quietly. Use the existing effects-volume and mute settings, and a steady glow and fade for reduced motion.

## Enemy Fear progression

Enemy levels 1-5, 6-10 and 11-15 use ranks I, II and III. The minimum correct interruption answer advances from Medium to Hard to Very Hard. Add one Fear to the authored price per rank above I. Keep encounter frequency and reserves tied to minion, lieutenant, sub-boss or chapter boss. Use The Construct for combat checks and the campaign for board testing. See [Enemy Fear skills](Enemy_Fear_Skills.md).


## Scholar Scan Weakness revision

**Pending balance review.** Target a 65% chance for Scan Weakness to become ready at Scholar level 15. During tuning, decide how the chance grows at earlier levels and whether the 65% target applies before enemy resistance or against an equal-level enemy.

When the Scholar's Scan Weakness procs, the player can activate it at its existing Faith price. Spend current Faith once on activation and keep maximum Faith intact. A hit benefiting from Scan deals 1.5 times the total damage it would otherwise deal. For example, a 6-damage hit becomes 9. The scan covers four actions with no upkeep. Round half points up before enemy defenses. Other classes keep their gift-granted version.
