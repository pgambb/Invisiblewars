# Enemy Fear skills

## Party attacks and companion stuns

Raining Arrows, Hail of Stones, Falling Debris, Lightning Storm I and II, Storm Field, Frost Gale, Water Wave and Cinder Wave reach active companions. Existing enemy loadouts, Fear costs and the hero’s legal reactions still apply. Spirits, decoys and objectives do not make companion saves.

One question covers the volley. A correct answer adds 0/1/2/3 to each independent companion d4 on Easy through Very Hard. Incorrect answers give no bonus. Resolve against the incoming strike with the existing defense curve, then apply companion protection. When Shamar successfully intercepts for Daniel they share Shamar’s roll and Daniel takes no second hit. Azriel still rolls separately. Elior cannot intercept an area hit.

Initial tuning for review — lightning stuns on a natural 1 or 2, falling stones on a natural 1. Only a surviving companion who actually lost HP can be stunned. Stun prevents interception and orders until the companion misses its next attack opportunity. Additional stuns before that opportunity do not stack. Stun clears between encounters.

Run `InvisibleWars.TriviaBattle.CampaignEscortQA` for regression checks and `InvisibleWars.Editor.CombatVisualReview.WaveDemo` for the staged Construct recording. The recording forces attack types for visual inspection independently of campaign loadouts.

> **Current planning status.** The final approval sections govern upcoming changes. Earlier rows mix current moves and design suggestions. The False Prophet now has Shaken, Words of Doubt text recoil and the revised False Truce guard. The Future Thug’s two-second Cheap Shot swap is available in a separate Windows pilot. Ranked interruption and pricing are implemented. Additional animation families remain open. [Outstanding work](README.md)

The combat rules define **61 named Fear moves**. The Construct can queue each one. Campaign enemies draw from their assigned moves and eligible shared counters. Fallen Blade and Veil of Doubt remain legacy entries.

## Ranked Fear in combat

| Enemy level | Rank | Minimum correct answer to interrupt | Fear price |
|---|---|---|---|
| 1-5 | I | Medium | Authored cost |
| 6-10 | II | Hard | Authored cost + 1 |
| 11-15 | III | Very Hard | Authored cost + 2 |

A correct answer below the threshold can still damage the enemy. A surviving enemy resolves its readied ability. Defend plus the required answer stops a direct strike such as Chain Snare or Water Wave. Range, immunity and armor still apply. Enemy role determines its pool and recharge cadence.

Guards, walls and Gather Dread can be interrupted before they take effect. Cheap Shot and Twisted Words telegraph on one question and affect the following question if their warning goes unanswered. Cheap Shot needs an unanswered multiple-choice card. Twisted Words needs an available True/False card. These rules supersede older interruption examples below.

## Environmental Fear and stacking Cold

The Cinder Herald can ignite Fiery Furnace. Every 12 seconds spent answering costs 1 HP, with at most one pulse per question. Time carries forward between questions. Burn-resistant chest armor absorbs the pulse. The Grief Bearer can raise Deep Freeze, adding 10 Cold per completed question. A connecting Frost Gale adds 25 instead. At 50, 75 or 100 Cold, the next question timer runs 10%, 20% or 30% faster.

The Pitch Bearer throws sticky pitch. It speeds up the next two question timers by 20%, independently of Cold. When both apply, use the faster rate. A normal cleanse clears personal exposure and suppresses an active field for two questions. A dispelling treasure prevents the current field from returning during that fight. Fields cost 5/6/7 Fear by rank and can be interrupted before activation.

**Sticky Pitch (Pitch Toss).** The jar lands after difficulty selection and before the timer starts. The hero wears black tar for two questions, beginning with the selected question. Both timers run 20% faster. A correct answer still earns its normal rewards. Cleansing removes the tar. If Cold also speeds the timer, use the stronger modifier.

| Level 8 ability | Protection |
|---|---|
| Scholar — Adapt | 4 Faith for four protected environmental pulses or buildup events. |
| Prodigal Son — Endure | 3 Faith for a three-point buffer. |
| Future Warrior — Quench | 4 Faith for a four-point shield bubble. |
| Minister — I Believe | Reserve 8 Faith for protection while active. Release restores capacity. |
| Archaeologist — Prayer Shawl | 3 Faith for a three-point buffer. |

The Construct checks cover all five protections, interruption, heat timing, Burn resistance, cleansing, Cold and Pitch. Check readability and pacing with players on longer verse questions.

## How enemies get their moves

Minions carry four moves, lieutenants five or six, sub-bosses seven or eight and chapter bosses nine to twelve. Authored signatures and follow-ups get first choice, then the encounter seed fills available slots from a thematic pool. Every assigned move must fit the local Fear capacity. Shared counters require assignment. The Construct distinguishes assigned moves from manual overrides.

Ordinary board generation draws a primary from the enemy type's pool using the board encounter seed. Each type also has authored follow-ups. This means two bowmen can open differently, while two enemies with the same primary and type receive the same follow-up list. Wilderness runners override the normal primary draw.

| Ordinary enemy | Primary | Follow-up |
|---|---|---|
| Warrior | Shield Parry, Counter Strike, Ferocious Taunt, or Dirty Tricks | Counter Strike, or Shield Parry if Counter Strike was drawn |
| Bowman | Ranging Shot, Pinning Shot, Shield Pin, Critical Shot, or Venom Arrow | Pinning Shot, or Ranging Shot if Pinning Shot was drawn |
| False Prophet | False Counsel, Counterfeit Reward, Loaded Choice, False Truce, or Words of Doubt | Shaken, then False Counsel or Counterfeit Reward if False Counsel was drawn |
| Future Thug | Intimidation, Cheap Shot, Shakedown, or Ambush | Intimidation, or Cheap Shot if Intimidation was drawn |
| Firebrand / Pitch Bearer | Firebrand Charge / Pitch Mark respectively | Pitch Wall (tier II at enemy level 6), then Intimidation |
| Hewer / Scaffold Wrecker / Ravine Ambusher | Splintering Blow / Falling Debris / Accusing Voice respectively | Counter Strike |
| Rope Cutter | Cut the Seconds | Ambush |
| Overseer | Rally Saboteurs | Shakedown, then Pressure |
| False Guide | False Testimony or Confusion | The other of the pair |
| Camp Infiltrator | Urgency | Dirty Tricks, then Pressure |
| Possessed Scout | Urgency | Ranging Shot |
| False Messenger | Confusion | Ferocious Taunt, then Stun Faith Skills |
| Shepherd Ambusher | Ambush | Counter Strike, then Stun Items |
| Armed Infiltrator | Shield Parry | Splintering Blow |

### Bosses and Wilderness encounters

| Encounter | Authored moves |
|---|---|
| Genesis fallen angel | Earth Rampart, Dread Blade, Dark Guard, Renewal, Dread Cry. The rampart has one point of strength per Fear spent (normally 2), persists across questions, and shatters when exhausted. Excess attack damage hits the angel. |
| Joseph boss, Moses commander, Accuser of Nebo | Dread Blade, Dark Guard, Renewal, Dread Cry |
| Noah's Cinder Herald | Ember Brand, Cinder Wave, Ash Mantle, Choking Smoke |
| Abraham's False Witness | Accusing Voice, False Testimony, Borrowed Face, Pressure |
| Jacob's Sower of Strife | Dread Blade, Dark Guard, Urgency, Counterfeit Reward, Stun Faith Skills, Stun Items |
| Twin Captors | Pincer Strike and Covering Guard share one enemy Fear pool |
| Wilderness runners | Tablet Keeper, Serpent Lookout and Sandal Runner start with Intimidation. Spring Runner, Grape Porter and Striped Shield start with Counter Strike. Each uses the follow-ups of its underlying enemy type. |

### When a move fires

Before difficulty selection, combat checks eligibility, available Fear and an activation roll. Ordinary enemies get a separate chance for strike counters. Enemy level, Faith committed or spent that turn, and board Fear bonuses affect those odds. Bosses become more likely to arm a move as they lose HP. Activation chances cap at 85%. An unaffordable move can be skipped in favor of an eligible move in the queue.

A readied move can still be interrupted by a correct answer at its required difficulty. Guards have their own resolution. When a move is paid for, local enemy Fear is used first, then World Fear covers the balance. Ordinary enemies generally spend each assigned move once. Boss moves and the Twin Captors' pair cycle back into the queue. Bosses cannot immediately spend the same move twice in succession.

Read the Rhythm, Cover the Weak Spot and Break Concentration are conditional shared responses, each spendable once per encounter. Twisted Words has its own question-draw check, including a 20% roll when an eligible true-or-false card exists. It is outside the ordinary primary and follow-up lists.

## Move reference

Costs below are base Fear costs. Damage figures give the move's base strength before interruption, equipment and defenses. Most strike values replace ordinary incoming damage. Pincer Strike explicitly adds to it.

| Move | Base Fear | Effect |
|---|---:|---|
| Shield Parry | 1 | Blocks 1 incoming damage. |
| Counter Strike | 2 | 3-damage counterstrike. |
| Ferocious Taunt | 3 | Raises the selected difficulty one available tier, with a 25% roll for two tiers when available. |
| Dirty Tricks | 2 | Locks Easy. |  (animation - the enemy tosses a smoke bomb and puts a smokey cloud over the players face till the answer resolves.) decision: must be dodged not blocked
| Dirty Tricks 2 | 4 | Locks Easy and Medium. | see animation above decision: must be dodged not blocked
| Dirty Tricks 3 | 4 | Locks Easy, Medium and Hard Questions. | see animation above decision: must be dodged not blocked
| Ranging Shot | 1 | 3-damage ranged strike. |  (animation should be a target with a quick arrow strike following) decision: must be blocked. To fast to dodge
| Ranging Shot 2 | 2 | 4-damage ranged strike. | decision : must answer hard question or higher to disrupt  decisiion: must be blocked. To fast to dodge
| Ranging Shot 3 | 4 | 6-damage ranged strike. | decision : must answer hard question or higher to disrupt, but even then 2 damage is dealt decision: must be blocked,too fast to doge
| Pinning Shot | 1 | Removes 2 seconds from the question timer. | (animation should be an arrow shot that his the character model in the foot pinning him with a spider like webbing.)  decision: must be dodged not blocked
| Pinning Shot 2 | 3 | Removes 4 seconds from the question timer. | (animation should be an arrow shot that his the character model in the foot pinning him with a spider like webbing.) decision: must be dodged not blocked
| Rapid Fire Shot | 8 | Removes question difficulty + 1 damage immediately on a wrong answer, then a -1 hp for the following 3 turns. Status is Bleeding.  (animation should be archer fires arrow in air and then arrows rain down on the character model.)  each time bleed damage procs the player model should have a blood drop drip down off them  decision: must be blocked
| Shield Pin | 2 | Disables the Future Warrior's shield defense on the affected miss. |  
| Critical Shot | 3 | 4-damage strike. |  (animation should be a brilliant streak of yellow light with tracer from the enemy to the player model ending ind a bright flash once it hits the player model) decision: must be blocked, can't be dodged
| Critical Shot 2 | 6 | 6-damage strike. |  (animation should be a brilliant streak of yellow light with tracer from the enemy to the player model ending ind a bright flash once it hits the player model) decision: must be blocked, can't be dodged
| Critical Shot 3 | 9 | 8-damage strike. |  (animation should be a brilliant streak of yellow light with tracer from the enemy to the player model ending ind a bright flash once it hits the player model) decision: must be blocked, can't be dodged
| Venom Arrow | 2 | Poisons the hero. Poison increases incoming damage on misses by 1 and can carry onto the board. | (animation should be the same as bleed damage but a purple drip instead of red) decisicion: must be blocked
| False Counsel | 1 | Shuffles the visible answers midway through the question. | (animation: create smokey explosions over the answers before you shuffle and only shuffle while the smoke hides the shuffle, then let the smoke fade away.)  decision: this should be moved to possible enemy skill. Level 15 percentage max 52% needs to be modified by player level to reduce that percent number, need to formulate starting number. If it procs it would be before question difficulty selector
| False Counsel 2 | 3 | Shuffles the visible answers midway through the question. | (animation: create smokey explosions over the answers before you shuffle and only shuffle while the smoke hides the shuffle, then let the smoke fade away.) decision: this should be moved to possible enemy skill. Level 15 percentage max 62% needs to be modified by player level to reduce that percent number, need to formulate starting number. If it procs it would be before question difficulty selector
| False Counsel 3 | 5 | Shuffles the visible answers midway through the question. | (animation: create smokey explosions over the answers before you shuffle and only shuffle while the smoke hides the shuffle, then let the smoke fade away.) decision: this should be moved to possible enemy skill. Level 15 percentage max 72% needs to be modified by player level to reduce that percent number, need to formulate starting number. If it procs it would be before question difficulty selector
| Counterfeit Reward | 2 | Reduces the Faith earned on a correct answer by 1, to a minimum of zero. | (animation: show a blue light swirling towards the player but then part of the light breaks off, turns purple and races toward the enemy model.) decision: this should be moved to possible enemy skill. Level 15 percentage max 62% needs to be modified by player level to reduce that percent number, need to formulate starting number. If it procs it would be before question difficulty selector
| Loaded Choice | 2 | Locks the highest available difficulty. |  decision: this should be moved to possible enemy skill. Level 15 percentage max 80% needs to be modified by player level to reduce that percent number, need to formulate starting number. If it procs it would be before question difficulty selector
| False Truce | 3 | Guards up to 2 damage. When a correct attack meets the guard and the enemy survives, roll once to retaliate for 2 before defenses. Chance starts at 20% at enemy level 1, adds four percentage points per level and caps at 75%. | Wave the white flag before the guard resolves. |
| Words of Doubt | 2 | Locks Easy and Medium. Answer lettering recoils for three seconds on hover or focus. Reduced motion uses stationary italic lettering. | (every 5 seconds scramble the answers around. Lock selection while they are moving around) decision: this should be moved to possible enemy skill. Level 15 percentage max 64% needs to be modified by player level to reduce that percent number, need to formulate starting number. If it procs it would be before question difficulty selector
| Intimidation | 1 | Removes 2 seconds from the question timer. | (animation: some sort of taunt animation / taunted animation) decision: this should be moved to possible enemy skill. Level 15 percentage max 40% needs to be modified by player level to reduce that percent number, need to formulate starting number. If it procs it would be before question difficulty selector
 Intimidation 2 | 3 | Removes 5 seconds from the question timer. | (animation: some sort of taunt animation / taunted animation) decision: this should be moved to possible enemy skill. Level 15 percentage max 52% needs to be modified by player level to reduce that percent number, need to formulate starting number. If it procs it would be before question difficulty selector
| Cheap Shot | 2 | Pilot build swaps an unanswered multiple-choice card after two seconds. The comparison build retains the original 3-damage strike. | (if possible and 2 seconds after the timeer starts, change the question and answers completely.) (animation: a smokey clownlike face appears, smiles..laughs with a laughing sound, then vanishes) decision: this should be moved to possible enemy skill. Level 15 percentage max 52% needs to be modified by player level to reduce that percent number, need to formulate starting number. If it procs it would be before question difficulty selector
| Shakedown | 2 | Steals up to 2 current Faith once. It should credit the stolen Faith to enemy Fear. |
| Ambush | 3 | 3-damage strike. Also listed as a 3-second timer penalty if set as a question effect; its normal strike resolution uses the damage effect. | decision:  this skill always work in that the timer is always affected, its an ambush.  The attack only needs to land to do damage.
| Dark Guard | 1 | Blocks 2 incoming damage. | decision: always works unless fear is revoked.
| Dread Cry | 3 | Removes 5 seconds from the question timer. | decision: always works.  Enemy Aura activates prior to question selection. Fear can be revoked. otherwise after difficulty selection create a ghosly transparent purple screaming face and have a screaming sound play
| Fallen Blade | 2 | Unassigned legacy entry. Its resolution branch applies no special effect. | - decision: +2 attack. visualally this should look like a ghostly reaper style blade that is animated as a cut through of the player when it hits. Can be randomly assigned to appropriate bladed enemies or a boss.  IF a boss make it 3 fear cost with a +4 hp damage  decision: characters with shields can block.  characters who dodge can but lose 5 seconds off the timer if they choose dodge
| Veil of Doubt | 3 | Unassigned legacy entry. Its question effect combines answer shuffling with 1 less Faith earned on a hit. | decision: for false prophets or teachers.  When the timer is 1/4 of the way through, we need a cloud animation that covers up all possible answers, shuffles the answers and then the cloud vanishes. it always hits unless fear revoked. Enemy should get an aura before difficulty selection as a warning.
| Firebrand Charge | 2 | 3-damage fire strike. Pitch Mark adds 1 and is consumed. If the player is piched, the player must dodge the attack or catch fire. Only the ministers shield of faith can block.  Everyone else must use a dodge. |
| Pitch Wall | 2 | Toss and ignite pitch before the attack. For 2 questions, crossing the flames in melee has a 40% chance to inflict Burning. |
| Pitch Wall II | 4 | Available at enemy level 6. The wall lasts 3 questions and has a 55% chance per melee crossing. Both tiers roll once per attacking turn. Defend, whip and ranged attacks avoid the roll. Burning deals 1 HP per tick under the existing dousing and chest resistance rules. |
| Splintering Blow | 2 | 4-damage strike. Can also pin the Future Warrior's defense.  |
| Cut the Seconds | 1 | Removes 2 seconds from the question timer.  the animation for this should be a clock forming in front of the enemy at question selection and it cuts the clock. It always affects the timer |
| Cut the Seconds | 2 | Removes 4 seconds from the question timer. the animation for this should be a clock forming in front of the enemy at question selection and it cuts the clock. It always affects the timer|
| Cut the Seconds | 3 | Removes 6 seconds from the question timer. the animation for this should be a clock forming in front of the enemy at question selection and it cuts the clock. It always affects the timer|
| Pitch Mark | 1 | Marks the hero for 1 extra damage from the next qualifying fire strike.  decision: character must dodge or get hit.  Only the ministers shield of faith can block pitch mark|
| Falling Debris | 2 | 4-damage strike.  decision:  damage can be blocked, but if blocked instead of dodged, reduce the timer by 5 seconds|
| Rally Saboteurs | 0 | Adds 4 World Fear.  animation: confetti rains down for 3 seconds (play a resounding trumpet sound)|
| Choking Smoke | 2 | Removes 3 seconds from the question timer.  decision: animation:  entire battlefield covered in smoke till the question resolves.  also locks out easy and medium questions this turn. no save|
| Cinder Wave | 4 | 3-damage fire strike. Pitch Mark adds 1 and is consumed. |
| Confusion | 2 | Shuffles the visible answers midway through the question. |
| Urgency | 2 | Removes 3 seconds from the question timer. | (remove, its a duplicate effect.  other abilities do this)
| Accusing Voice | 4 | 4-damage strike. |
| Borrowed Face | 3 | Blocks 2 incoming damage. |
| False Testimony | 4 | Ordinary enemy expands the question to six choices. A boss targets an available Faith ability and can lock it. decision: aura prompts this prior to difficulty selection and can be revoked otherwise it always lands|
| Pressure | 8 | Locks Easy and Medium. decision:  always lands|
| Dread Blade | 4 | Announced before the hero commits. Attack and the surviving enemy counters for 4 damage, even on a correct answer. Defend and answer the indicated tier or higher correctly to stop the strike. A lower correct defense uses the normal direct-strike mitigation. decision:  should this attack ignore player soak?|
| Renewal | 4 | Heals the enemy for up to 4 HP, capped at its maximum. Ineligible at full health. decision: if the enemy survives the attack, they heal on question resolution|
| Ember Brand | 5 | Applies Burning. Subsequent questions can deal burn damage until the effect is extinguished. |
| Ash Mantle | 3 | Blocks 2 incoming damage. |
| Read the Rhythm | 2 | Shared 3-damage counter after repeated difficulty choices. Switching to a different tier of at least Medium can interrupt it otherwise resolve damage to player on question resolution.  Play attack animation with words counter attack appearing on the screen for a few seconds |
| Cover the Weak Spot | 2 | Shared guard against an active Scan Weakness. Cancels the scan's bonus damage. |
| Break Concentration | 2 | Shared response to a prepaid scan. Removes one prepaid scan charge. |
| Stun Faith Skills | 8 | Locks Faith skills for 1 question from an ordinary enemy, or 1-4 from a boss. |
| Stun Items | 8 | Locks items for 1 question from an ordinary enemy, or 1-4 from a boss. |
| Twisted Words | 2 | Draws a true-or-false question. Base cost 2 plus the Scholar's committed Faith on applicable choice-reduction actions. Requires an eligible card. |
| Pincer Strike | 2 | Twin Captors add 2 damage to the normal hit on a miss. Any correct answer avoids the pincer. |
| Covering Guard | 2 | Twin Captors absorb up to 2 damage from a hit, leaving at least 1 damage through. |

**Pitch Wall.** The enemy pays Fear and raises the wall before difficulty selection. The Traveler's Cloak spends 4 Faith to douse the active wall first. This prevents its follow-up. A reached or ranged attack can clear the distance safely.

**Flamethrower.** A miss on the wall's second question lets the enemy spend 3 Fear to blow the flames across the battlefield for a single 3-damage hit. The wall expires on impact. Without the extra Fear the usual miss resolves.

**Fire's Curse.** Against a Minister or whip-wielding Archaeologist, a pitch enemy equips this two-question power-up in its wall slot. Base cost is 3 Fear, with normal rank modifiers. A miss adds 3 damage to the weapon strike. A correct first answer puts the enemy in a drawn-back stance. On question two, a successful attack against the surviving enemy draws an immediate weapon counter. A correct Defend extinguishes the +3 fire before class block and armor apply to the weapon hit. The primed smash rolls the same +1 physical critical on attack, defend, or miss (10% for ordinary foes, 15% for bosses).

## Shaken trial

The False Prophet can spend 3 Fear to apply Shaken. A correct Hard or Extra Hard answer interrupts the cast. Across the next four questions, total drain is 4 + floor(enemy level / 4), with larger ticks last. Each tick moves available Faith into the enemy’s encounter pool after the answer reward. An empty pool still consumes a tick. Cleanse items and status wards apply. Capturing Shaken with Tongues grants one additional Faith on a correct hit while the capture applies. The siphon has a stationary reduced-motion version. The combat summary displays both sides of each transfer.

### Original design discussion

**Player-facing rule.** For the next four combat questions, Shaken siphons 1 Faith from the hero after each answer resolves, correct or incorrect. Each point actually taken becomes 1 Fear for the enemy. Removing the status early stops the remaining drains. Shakedown is the closest existing move and drains Faith once. Shaken gives the player time to see the ongoing transfer and decide whether cleansing it is worth an action.

**Suggested first playtest.** Give Shaken to one named enemy type as a follow-up. Try 3 Fear to arm it, with a correct Hard or higher answer interrupting the initial cast under the existing cost rules. Start the four-question count on the following question so the player sees the warning before the first drain. Count a timeout as a resolved miss. Once applied, even a correct answer costs the tick. Settle the normal Faith reward first, then transfer up to 1 available Faith to the enemy's local pool. At zero Faith, show zero transferred and consume the tick. Forced loss should not count as Faith spent toward the campaign miracle.

**Duration and cleansing.** I suggest that Shaken expire after four ticks or when cleansed, whichever comes first. End it when combat ends, since the recipient of the transfer has left play. Prevent a second application while active. Include it in general harmful-status removal and status wards, and keep poison-specific cures specific to poison. Show the remaining count (for example, **Shaken (3 questions left)**). Leave higher-level scaling open until the four-tick version has been played.

**Animation.** At application, a small blue spiral gathers around the hero. On a drain, a strand of that energy leaves the hero, turns purple halfway across the gap, and flows into the enemy. Show **-1 Faith** at the hero and **+1 Fear** at the enemy together. At zero transfer, skip the siphon and show the counter advancing. For reduced motion, use a short blue pulse at the hero and purple pulse at the enemy with the same numbers.

**Balance question.** A 3-Fear cast can return up to 4 local Fear while denying 4 hero Faith. Put the transfer after answer resolution so the enemy can spend its gain only on a later question. Test against a low-Faith Prodigal Son as well as a high-Faith hero before adding Shaken to a common runner. The first playtest should answer whether the player can recognize the drain, choose to cleanse it, and still afford a meaningful ability. - decision: should siphon 4 faith + enemies current level / 4 round down for the next 4 rounds.  This should help with the cost vs reward

## Implementation references

[Move definitions, costs and enemy pools](../Invisible%20Wars/Assets/Scripts/Rules/FearSpecial.cs)

[Seeded encounter generation](../Invisible%20Wars/Assets/Scripts/Rules/BoardEncounters.cs)

[Activation and question rules](../Invisible%20Wars/Assets/Scripts/Rules/TriviaBattle.cs)

[Payment, interruption and status resolution](../Invisible%20Wars/Assets/Scripts/Rules/EnemySpecialResolution.cs)

[Boss loadouts](../Invisible%20Wars/Assets/Scripts/Presentation/BoardPrototypeController.cs)

[Wilderness runner assignments](../Invisible%20Wars/Assets/Scripts/Presentation/WildernessBoard.cs)

[Status removal and wards](../Invisible%20Wars/Assets/Scripts/Rules/BattleTreasures.cs)

## Review of the proposed changes

The rows with new ranks, new effects, or animation directions above are design notes. The count of 48 describes the current game. The observations below come from reading the combat and presentation code. An in-game visual review is still needed before calling a cue finished.

### Mechanics to playtest

| Proposal | Feasibility and recommended first version |
|---|---|
| Dirty Tricks II and III | The existing difficulty locks can support both. Only arm a lock when at least one legal, unseen question will remain after other restrictions. II at 4 Fear already buys the same lock as 8-Fear Pressure. I would start III at 6 Fear, reserve it for stronger enemies, and show the remaining playable tier before the player commits. |
| Ranging Shot II and III | Both are feasible. Give these ranks an explicit Hard interrupt threshold. A generic 4-damage strike currently implies Very Hard. For III, label a correct Hard or Very Hard answer as reducing 6 damage to 2. Let ordinary damage defenses handle that remaining hit. |
| Pinning Shot II and Intimidation II | Straightforward timer variants. Show the seconds lost beside the clock as the arrow pins the foot or the taunt lands. Play the wind-up before the shortened timer starts. |
| Rapid Fire Shot and Bleeding | Feasible, with a new status on the hero. The current sword already makes the enemy bleed. On a miss, use one opening hit of normal difficulty damage plus 1, then 1 HP after each of the next three resolved combat questions. This is up to four extra HP beyond a normal miss. Start at the proposed 8 Fear with a strong archer. Let a general cleanse stop later ticks and prevent stacking. |
| False Truce | Use the level-based retaliation roll above at every attack difficulty. Bypassing the guard or defeating the enemy avoids the retaliation. |
| Words of Doubt | Moving clickable targets is feasible. Pointer detection alone gives keyboard and controller players a different game and can turn an intended correct click into a miss. Keep the existing tier lock. For the first three seconds, let the answer lettering recoil from hover or focus while its numbered button, hitbox and key binding stay put. Restore the lettering on selection or expiry. |
| Cheap Shot | Swapping a live question is the highest-risk change. It touches the unseen-question deck, shuffle, timer items, keyboard focus and answer grading. Pilot on multiple choice only, once per effect. At two seconds, if the question is still unanswered and a fresh same-tier replacement exists, briefly cover it, swap the entire card, and give the replacement its full adjusted time including any purchased bonus. Re-arm input after release so a click meant for the first card cannot answer the second. An earlier submitted answer stands. I would test the swap on its own before combining it with the 3-damage counter. |
| Fallen Blade | Feasible as a blade-user and selected boss move. Implement the proposed +2 normal or +4 boss damage as a bonus to the ordinary hit. The generic strike value usually replaces that hit. Show the two Fear prices, 2 and 3 respectively, in the preview. |
| Veil of Doubt and False Counsel | Both can use one answer-cloud effect. Veil should shuffle at 25% of elapsed time, False Counsel at 50%. Commit the shuffle once while covered, keep the prompt readable, and suspend the question clock and choice input only while the choices are concealed. Keep Veil's existing Faith-reward penalty unless intentionally revising it. |
| Shaken | Recommend treating 4 + floor(enemy level / 4) as the total across four questions. At levels 1, 4, 8 and 12 this gives totals of 4, 5, 6 and 7. At level 8, drain 1, 1, 2, 2 so an early cleanse matters. Interpreting the formula per question would attempt 24 Faith at level 8. Only transfer Faith actually taken. Keep the remaining duration visible. |

### Animation coverage

The current build has animated Fear orbs when a move is readied, shared strike and guard impacts, fire, pitch, smoke and debris effects, enemy healing, burn resolution, and paired captor actions. A readiness cue tells the player what might happen. Each successful effect should also animate at the moment its consequence becomes visible.

| Shared animation | Where and when to use it |
|---|---|
| Enemy throws smoke | Dirty Tricks ranks cloud the hero's face and mark the locked tiers until the affected answer resolves. False Counsel, Confusion and Veil put the cloud on the choice grid during the shuffle. |
| Archer draws and releases | Ranging Shot ranks use a reticle and a fast arrow. Pinning Shot ranks finish with a foot-level web. Shield Pin hits the shield. Critical Shot gets a yellow tracer and a brief impact flash. Rapid Fire arcs upward and ends in an arrow shower. |
| Status drip | At actual damage ticks, show one red drop for Bleeding or purple for Venom Arrow. Keep the status name and damage number visible. |
| Faith transfer | Shaken draws blue energy from the hero, turns it purple halfway, and credits the enemy. Counterfeit Reward splits the incoming blue reward. Use a dissipating purple fragment for Counterfeit Reward or Shakedown so the effect only shows a Fear gain when the rules award one. Rally Saboteurs should pulse the World Fear counter. |
| Taunt and clock | Intimidation ranks share the enemy taunt and hero reaction. Reuse the clock pulse for Dread Cry, Choking Smoke, Urgency and Cut the Seconds. Ferocious Taunt pulses the difficulty it raises. |
| Guard and riposte | Use the existing guard family for parries and mantles. False Truce adds a white flag that drops before the normal retaliatory attack. Preserve the paired guard for the Twin Captors. |
| Blade and impact | Reuse normal strikes and blocks for physical counters. Fallen Blade adds a translucent reaper-blade arc. Preserve the Twin Captors' paired pincer. |
| Question and ability disruption | Pulse the affected tier, ability, item or scan icon for locks and scan counters. Words of Doubt gets a short recoil, Cheap Shot gets the smoky laughing face, and Twisted Words reveals the two answer buttons together. Keep sounds supplementary. |

Review each move in its actual game state: armed, interrupted, applied, periodic tick, and cleared wherever applicable. Only play a successful hit, transfer or timer loss when the rules resolve one. Keep effects clear of the question text, green/red answer feedback, and Continue button. In reduced motion, use a stationary icon, brief tint and signed number in place of travel, evasion or bright flashes.

## Approved for a future implementation pass

- **Animation direction.** Keep the current Fear animations. Fill the gaps where players need a visible cue for what changed. Similar effects can share an animation.
- **Words of Doubt.** For the first three seconds, answer text recoils when approached by the pointer or focused with a keyboard or controller. Each button stays in place and clickable throughout. The text returns to its normal position when the effect ends.
- **Cheap Shot.** Test the live swap on multiple-choice questions first. Two seconds into an unanswered question, the smoky laughing face covers the swap to a fresh question of the same difficulty. An answer submitted before the swap stands. The replacement receives its full timer, including any extra seconds the player bought.

## Approved Fear balance and progression

- Shaken drains a total of 4 + floor(enemy level / 4) Faith across the next four combat questions. Put the larger ticks last. At enemy level 1 the sequence is 1, 1, 1, 1. At level 8 it is 1, 1, 2, 2. Each tick grants the enemy only the Faith actually taken as local Fear.
- Dirty Tricks III costs 6 Fear and can force Extra Hard. Only arm it when a legal, unseen question will remain available.
- The earlier pilot used a difficulty cutoff for False Truce. Current tuning uses the enemy-level roll above.
- Reserve higher skill ranks for later campaign encounters. Any damage remaining after the trivia interrupt goes through the player's applicable defensive blocks and armor and can reach zero. In particular, the 2 damage left by a successful Hard or Extra Hard interrupt of Ranging Shot III is damage before defenses, with no guaranteed HP loss.

## Windows comparison builds

Both builds include the white flag, False Truce retaliation, and Words of Doubt recoil. The Wilderness Pursuit ZIP also enables the Cheap Shot live-swap pilot. The Words of Doubt and False Truce ZIP keeps Cheap Shot’s original attack for comparison.

In the pilot the Future Thug spends 2 Fear when a fresh same-tier multiple-choice card is available and the unanswered card has been on the running clock for two seconds. An early submission keeps its grade. An exhausted pool keeps the original card and costs no Fear. The smoky face and chuckle cover the swap. The new card receives the full adjusted timer, including purchased time, and maintains the answer-choice limit. The swap can occur once per activation. Ordinary miss damage still applies when the player answers the final card incorrectly. Tongues retains the existing captured Cheap Shot damage bonus.

## Shield, poison and lock feedback

When Shield Pin takes effect against a Future Warrior, the arrow lodges at the raised shield. Interrupted and warded casts skip the cue. A poison drop and the damage label identify the one poison HP included in a resolved miss. Temporary health, armor, shield rounding, dodges and fully blocked hits are accounted for before displaying that loss. The cue adds no damage. A newly locked difficulty or Faith ability briefly tints its padlock, then keeps the ordinary lock marker. Reduced motion uses stationary cues.

## Next playtest ideas

- Rock Rain could buy the Genesis angel a brief recovery. Test the wall first to measure how many extra questions its protection adds.
- Sand Toss could be a physical trick for ordinary enemies. Telegraph it before the attack decision, let Defend avoid it, and test a 1d4 + 2 second veil over the following question. Check timed, keyboard, and reduced-motion play before enabling it.
- Test enemy scaling against Noah arrivals at levels 2 and 3. Try a seeded adjustment of at most one level on first contact, preserve it on reload, and retain a visible threat cue on the board. Compare questions per fight before deciding whether to hide exact levels.

## Campaign playtest observations

- December 15, 2026 — Peter completed Genesis and saw no Fear ability activate during the boss fight. The boss had 23 Fear banked at the end.
- December 15, 2026 - Future Knight versus the Cinder Herald on Noah's board. Peter kept answering correctly and saw no noticeable Fear ability while attacking. No ending Fear total was reported. Reproduce with ordinary campaign rolls in the Construct and distinguish moves never readied from moves interrupted by an answer.
