# Skills under review

The current playtest includes the level 2 and level 4 skill choices, patrol traps, eight class skills, and all nine level 5 gifts. Level 15 remains a progression target. The current playable cap is level 5 at 42,000 score.

## Unlock timing and balance goal

Give each class two new damage skills to preview from level 1. At level 2, the hero chooses either skill to learn. At level 4, the hero learns the other. Each skill starts at its own base activation chance when learned and gains percentage points from later hero levels. Preview both descriptions, the base chance, and the main tradeoff before the level 2 choice. Existing class abilities and the later Gift of the Spirit unlock keep their current schedules.

| Class | New skills |
| --- | --- |
| Future Warrior (Knight) | Riposte and Driving Strike |
| Bible Scholar | Scan Weakness and Cross-Reference |
| Archaeologist | Fault Line and Improvised Weapon |
| Minister | Deliverance and Offering |

These skills are intended to help players finish tougher encounters on later boards by planning their answers and Faith spending. For the Future Warrior (Knight), use Jacob and Esau's board as the first balance check. Compare correct hits and total questions per regular fight, Faith spent on shields, and how often a block converts into Riposte damage. Also check that level 2 heroes do not clear Genesis encounters too quickly. Start with the small damage bonuses below and adjust after comparing those results. [Shared enemy counters](Normal_Enemy_Specials.md#planned-shared-enemy-counters)

## Patrol traps

Some patrollers can leave a trap on a blank board space. Each eligible patroller can set one trap. Once the trap is set, remove that patroller from the board and leave the trap in place. The map may show a trap marker. The marker shows its location, while detection determines whether the hero can make it safer.

| Patroller level | Chance to set a trap |
| --- | ---: |
| 1 | 10% |
| 2 | 18% |
| 3 | 36% |
| 4 | 48% |

### Landing and detection

1. Resolve the trap when the hero lands on the trapped space. Passing through that space during movement leaves the trap in place.
2. Randomly choose a trivia difficulty. The player answers at the resulting difficulty and has no difficulty selection.
3. Roll for trap detection using the hero's class and level. On successful detection, lower the chosen difficulty by one tier. If the original roll was Easy, disarm the trap and report that the hero found and disarmed it without asking a question.
4. If the trap still requires trivia, tell the player they stepped on a trap. A correct answer avoids damage. A wrong answer or a timeout triggers the trap.
5. Roll a visible d4 for a triggered trap and show the incoming damage before resolving protection. Eligible shields and protection abilities still apply at their normal Faith costs.

| Hero | Level 1 detection | Increase per level after level 1 |
| --- | ---: | ---: |
| Archaeologist | 20% | +4 percentage points |
| Bible Scholar | 15% | +4 percentage points |
| Future Warrior (Knight) | 0% | None |
| Minister | 0% | None |

### First playtest decisions

- **Damage basis.** Use the damage value of the question actually presented, plus 1d4 HP. Easy would deal 2–5 HP, Medium 3–6 HP, Hard 4–7 HP, and Very Hard 5–8 HP before defenses. For example, detecting a Very Hard trap drops it to Hard and lowers its damage basis by 1 HP.
- **Placement check.** Roll once per eligible patrol move when a Bowman, Future Thug, Rope Cutter, Pitch Bearer, False Guide, Ravine Ambusher, Possessed Scout, or Shepherd Ambusher can leave a trap on a blank, unoccupied space. Eligible replacement patrols follow the same rule.
- **Trap cleanup.** Use each trap once. Remove its marker when the hero disarms it, answers correctly, or takes the hit.
- **Trivia and rewards.** Draw from the board's unused questions. If the rolled tier is empty, try the nearest lower tier. Disarm the trap if none are available. Correct answers earn trivia score. The patroller can count toward avoidance if never fought.

## Fireball and stun

**Fireball** refers to the Scholar's **Call Fire Down**. It blocks enemy Fear activation for 1d4 turns after a correct answer. The Sower of Strife can spend 8 Fear on a successful stun special to lock either items or Faith abilities for 1d4 upcoming questions. False Messengers and Shepherd Ambushers have a 3-Fear, one-question version. [Boss Abilities](Boss_Abilities.md#future-fear-proposal-stun)

## Bible Scholar — Scan Weakness

Scan Weakness gives the Bible Scholar one attempt per encounter to identify a weakness. Show the current success percentage and Faith requirement on the skill button before the player commits. The attempt uses up the skill for that encounter whether it succeeds or fails. While a successful scan is active, each correct-answer attack gains bonus damage equal to half the Scholar's current level, rounded up. That gives +1 damage at levels 1–2, +2 at levels 3–4, and up to +5 at levels 9–10.

### Success chance

The Scholar's base starts at **20% when learned**, with **+4 percentage points for each hero level gained afterward**. Before attempting the scan, consecutive correct answers add to its odds. A wrong answer or timeout clears the streak bonus and restores the starting odds for that encounter. The final chance uses the hero-level caps below and **never exceeds 55%**, including the starting odds, opponent modifier, and streak bonus.

| Opponent | Modifier to starting odds | Proposed attempt fee | Faith needed to attempt with four turns prepaid |
| --- | ---: | ---: | ---: |
| Level 1 regular enemy | +8 percentage points | 3 | 7 |
| Level 2 regular enemy | +6 percentage points | 4 | 8 |
| Level 3 regular enemy | +4 percentage points | 5 | 9 |
| Level 4 regular enemy | +2 percentage points | 6 | 10 |
| Boss | +1 percentage point | 7 | 11 |

| Correct answer | Added to the streak bonus |
| --- | ---: |
| Easy | +0 percentage points |
| Medium | +2 percentage points |
| Hard | +4 percentage points |
| Very Hard | +6 percentage points |

The first playtest applies the opponent modifier once at encounter start. A level 4 Scholar who learned Scan Weakness at level 2 has a base of 28%, so they start at 32% against a level 3 enemy. Correct Medium and Hard answers bring it to 38%. A miss returns it to 32%. A Scholar who just learned Scan Weakness at level 4 starts that matchup at 24% and reaches 30% with the same streak.

### Approved Faith upkeep and toggle

- Require enough Faith for the attempt fee plus **4 Faith**. Spend the attempt fee when the player rolls. On a failure, leave the extra 4 Faith available. On a success, put the extra 4 Faith toward upkeep so the next four questions are covered.
- Charge **1 Faith per completed question** from the prepaid upkeep first. Correct answers, misses, and timeouts each count as one turn. Starting with the fifth question, use 1 available Faith per question. End the effect before the next question if the Scholar cannot pay.
- Suspend Faith gains from all sources while Scan Weakness is active. The Scholar can toggle it off before selecting a question to resume gaining Faith on that question. The last covered question follows the active rules, so Faith gain resumes on the following question if the effect expires.
- Turning it off ends the effect for that encounter. The original one-attempt limit still applies. Unused prepaid Faith expires when the skill ends. Show the remaining prepaid turns and the **Faith gain suspended** status while active.

### Balance proposals

- The totals above make the higher tiers a progression unlock through Faith capacity. With the Scholar's starting cap of 8 Faith, the first two enemy levels are affordable. A boss attempt requires a cap of at least 11. Test whether this leaves enough Faith for other skills in boss fights.
- Establish the bonus when the scan succeeds. Add it after attack multipliers such as Call Fire Down and before enemy guard. This keeps the bonus predictable as the Scholar levels up. The Archaeologist's Expose Weakness keeps its immediate bonus and guard bypass.
- Use the following proposed hero-level caps for the next balance pass. The overall ceiling stays at 55%.

| Scholar level | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Maximum scan chance | Locked | 35% | 40% | 45% | 48% | 50% | 52% | 53% | 54% | 55% |

A level 2 Scholar who chooses Scan Weakness starts at 28% against a level 1 enemy. One correct Medium answer raises the odds to 30%, while one correct Very Hard answer raises them to 34%. At that level, a successful scan adds 1 HP of damage per correct hit and requires 7 Faith to attempt. Revisit base growth only if late-game streaks lose their value because the starting chance is already capped.

## Additional damage skill ideas

These are separate playtest proposals. Start with one new skill and watch how many questions it saves in an average encounter.

| Class and working name | Proposed mechanic | Starting limits |
| --- | --- | --- |
| **Future Warrior — Riposte** | After an active shield reaction blocks at least 1 HP, store the amount blocked. The next correct attack adds the stored damage as a countercut. The player trades Faith on defense for a chance to recover momentum. | Store up to 2 HP. One countercut per encounter. Later blocks can improve the stored amount up to the cap. |
| **Future Warrior — Driving Strike** | Commit to an aggressive attack before a Hard or Very Hard question. A correct answer can add 3 HP of damage. On a miss or timeout, the enemy deals 1 extra HP before defenses. | One committed attempt per encounter. The choice shows the success odds and added miss risk. |
| **Bible Scholar — Cross-Reference** | Answer three different difficulty tiers correctly in a row to build an argument. The third answer adds a finishing hit. The player varies difficulty to build the combo. | +2 HP on the third hit. A repeated tier starts a new sequence from that answer. A miss or timeout clears the sequence. Once per encounter. |
| **Archaeologist — Fault Line** | At the start of a regular encounter, spend Faith to expose a weak point in the terrain. If the hero answers correctly on a turn with a readied damaging Fear move, the hero's whip pulls the enemy into the hazard. | Proposed 3 Faith. The successful attack adds 2 HP and consumes the setup. Normal Fear interrupt and damage rules still apply. Once per encounter. |
| **Archaeologist — Improvised Weapon** | Use an eligible normal consumable as raw material for an attack. A correct answer can turn it into a +3 HP hit. | One attempt per encounter. Consume one selected item only when the bonus lands. Treasures and equipment are ineligible. |
| **Minister — Deliverance** | When the Minister clears a harmful status in combat, store a charge. The next correct Hard or Very Hard answer releases it as a lightning hit. The player turns a well-timed cure into offense. | +2 HP. One charge per encounter. Requires an actual cure. |
| **Minister — Offering** | Before choosing a question, opt to turn up to 2 Faith that the answer would actually award into bonus lightning damage, 1 HP per point. | Roll once on the committed correct answer. On a successful roll, exchange only the Faith the Minister could have gained. One attempt per encounter. |

Treat these bonuses as flat damage after attack multipliers and before guard. For the first playtest, keep the added damage modest and track whether the skill rewards a decision the player already understands.

### Proposed activation rates

Roll only when a learned skill's trigger occurs. Each skill can pay out once per encounter. Start growth at the level the hero learns the skill. For example, Riposte starts at 14% whether learned at level 2 or level 4. At hero level 4 it is 18% if learned first and 14% if learned second.

| Skill | At unlock | Growth per level gained after unlock | After 2 levels | After 5 levels | After 8 levels |
| --- | ---: | ---: | ---: | ---: | ---: |
| Riposte | 14% | +2 percentage points | 18% | 24% | 30% |
| Driving Strike | 22% | +2 percentage points | 26% | 32% | 38% |
| Cross-Reference | 22% | +2 percentage points | 26% | 32% | 38% |
| Fault Line | 17% | +2 percentage points | 21% | 27% | 33% |
| Improvised Weapon | 20% | +2 percentage points | 24% | 30% | 36% |
| Deliverance | 20% | +2 percentage points | 24% | 30% | 36% |
| Offering | 22% | +2 percentage points | 26% | 32% | 38% |

Riposte checks when the Warrior actually blocks damage with the shield. Cross-Reference checks on the third distinct correct tier. Fault Line and Deliverance keep their setup on a failed activation roll, so an earlier Faith spend or cure can still pay off on a later eligible turn. Show the activation chance in the skill description.

For the first test, apply at most one of these new class damage bonuses to a single attack. If two are eligible, resolve the one the hero explicitly committed for the question first. Test whether the level 2 choice still feels meaningful at Jacob, especially for the Knight. Level 4 still brings existing class upgrades such as Call Fire Down, so record whether gaining the second skill on the same level makes that promotion too large.

### Proposed boss matchups

Assign matchups per boss and per skill. Leave unspecified matchups neutral. Use the following values for Scan Weakness in the first test.

| Matchup | Effect on Scan Weakness |
| --- | --- |
| Weak | Add 8 percentage points before the hero-level cap. A successful scan adds 1 extra HP of bonus damage per correct hit. |
| Neutral | Use the usual scan odds and damage bonus. |
| Resistant | Subtract 8 percentage points before the hero-level cap. Reduce the successful scan's damage bonus by 1 HP, with a minimum bonus of +1 HP. |
| Immune | Hide the Scan Weakness command for the encounter. Show the immunity in the boss's encounter information. No attempt or Faith cost applies. |

The first playtest gives the Cinder Herald a weakness, the False Witness resistance, and the Sower of Strife immunity. The Fallen Angel remains neutral. Immunity applies to every source of Scan Weakness.

### Proposed Discerning Spirits interaction

Retain the gift's ability to reveal an enemy's Fear skills and block one. If a Bible Scholar chooses Discerning Spirits, add **12 percentage points** to Scan Weakness before applying the hero-level cap. The bonus applies while the gift is equipped and uses the scan's usual Faith costs. Boss immunity and the one-attempt limit still apply.

Other classes who choose Discerning Spirits gain a basic Scan Weakness. Start it at **25% at level 5** and add **1 percentage point per level thereafter**. The base is 30% at level 10 and 35% at the proposed maximum hero level of 15. Apply the same opponent and streak modifiers, then cap the final chance at **35%**. Use the same Faith upkeep and boss matchups. A successful scan gives +1 damage per hit, rising to +2 at level 8 before matchup adjustments. The Scholar's native scan uses its own progression and keeps its 55% overall ceiling. [Gifts of the Spirit](Gifts_of_the_Spirit.md)
 
## Proposed level 4 inventory and level 6 class progression

Level 6 unlocks at 56,000 score and continues each occupation's HP and Faith growth. Campaign saves retain inventory compartments and cumulative prayer progress. Existing advanced-skill activation rates already grow with levels gained after learning those skills. Each new level 6 effect below has its own timing and growth rule.

### Inventory for every class

At level 4, add one normal unique item slot. At level 6, add one treasure slot. Count distinct item types using the current inventory convention. Both bonuses stack with the existing pouch expansion. A level 6 hero carries four normal types and three treasure types, or six normal types and three treasure types with an expanded pouch. A level 6 Bible Scholar's backpack adds a further two normal types and one treasure type. Apply earned capacity when an older save loads and when the player selects board-clear rewards.

### Future Warrior (Knight) and Double Strike

At level 6, roll once before difficulty selection at the existing 35%, light Double Strike when ready, and offer the 8-Faith spend after the first hit if the enemy survives. Count Faith earned by that answer. Declining costs nothing. The second strike requires no second question, grants no second answer reward, and cannot trigger another Double Strike. Remove the existing advance Faith reservation for this level 6 version.

### Bible Scholar, backpack and dodge

At level 6, grant two marked backpack slots for normal item types and one marked backpack treasure slot. Allow moving items in either direction and swapping compatible occupied slots when both compartments are full. Preserve backpack location on save, load, and board clear. Move whole stacks, show backpack contents separately in the pouch, and allow rearrangement between encounters so a pending hit cannot be used to change what is at risk.

Peter proposed a passive dodge at 23% plus four percentage points per level, and the option to sacrifice a randomly selected backpack item or treasure to avoid that turn's incoming damage when a defensive skill is unavailable or unaffordable. Roll the dodge for free, starting at 23% at level 6 and 27% at level 7. If the dodge fails, offer Steady Mind whenever usable. Offer the sacrifice only when the Scholar has no usable defensive skill and the backpack contains an item. Declining an affordable defense does not qualify. Display the risk before confirmation, then choose uniformly among occupied backpack types and expend one copy or charge. A single-charge treasure can be lost. An empty backpack gives no sacrifice offer.

### Archaeologist, Improvised Weapon and Expose Weakness

Improvised Weapon should consume the item used as the weapon. The current skill consumes one selected normal consumable only when the correct answer and bonus roll both succeed. Consume one copy on attack commitment, state that cost before selection, and allow cancellation until commitment. A miss or failed bonus roll then costs the item. Playtest that cost against the existing once-per-encounter attempt and conditional +3 damage.

Keep Expose Weakness available for 3 Faith. On a correct hit it adds 2 damage and bypasses guard. At level 6, roll once before difficulty selection to offer Expose Weakness II at 5 Faith. The chance is 35% at level 6 and grows by three percentage points per subsequent level. Light the upgrade button on success. Preserve the same roll through menu changes. Rank II gives +4 damage and bypasses guard on a correct hit. The player chooses one rank per question.

### Minister and resurrection

At level 6, reaching 0 HP gives a 25% chance to rise at full health and zero Faith. Add ten percentage points per carried treasure type and two per carried normal item type. Count equipped inventory types once regardless of stack size. Having Gift of Healing adds 20 percentage points to the resurrection chance whenever the Minister rolls, including when the four-question healing effect is inactive. With the gift alone, the chance is 45%. Three treasures and four normal types give 63%, or 83% with the gift. Three treasures and six normal types give 67%, or 87% with the gift.

Roll once per encounter at the first eligible defeat. Calculate the chance from inventory before the roll. On success, restore full HP, set Faith to zero and consume every carried normal item and treasure, including all copies and charges. Retain the Gift of Healing and permanent progression, equipment upgrades and pouch capacity. A failed roll consumes the attempt and leaves the inventory available for the normal defeat resolution. The encounter limit applies even with an empty pouch.

Divine Intervention resolves first because it can leave the Minister at 1 HP. At actual zero, roll Resurrection before Scarlet Cord. A successful revival consumes the Cord with everything else. After a failed roll the Cord can still resolve under its usual conditions. An ordinary lethal arrow hit can trigger Minister Resurrection. The entire four-question volley shares one attempt. When Lucifer strikes Moses below 17 correct, the chapter proceeds directly to defeat and restart. Neither revival rolls or consumes anything for that story outcome.

### A once-per-campaign miracle for every occupation

Peter proposed a final chance for God to raise a fallen player on the board. His suggested unlock is 100 cumulative Faith spent across the campaign. After all ordinary survival effects have resolved, a player death that would otherwise end the attempt has a 5% chance at level 1, plus one percentage point for each level beyond 1. At level 6 the chance is 10%. A success restores 2d6 HP. The campaign can receive this miracle once. The death of Moses is always excluded.

Recommended for playtesting: count actual Faith payments across boards. Exclude temporary reservations and refunded costs. Persist progress toward 100, the outcome of each eligible defeat, and whether the miracle has been used. Retrying or loading a board-start save should neither duplicate credited spending nor reroll the same defeat. Treat the single use as one successful revival. A failed roll gives the normal defeat and leaves the chance available for a later, distinct defeat. Cap the healing roll at maximum HP. The Minister's inventory sacrifice belongs to the Minister's own Resurrection.

Return the camera to the board with the player lying on the hex where they fell. Hold briefly, let a shaft of light descend, then play the resurrection animation with the player's own character rising. After they stand, center Peter's line on screen and let the player advance it at their own pace. Use a steady beam and gentle fade for reduced motion.

> This is my child in whom I am well pleased.

Present the line as game dialogue. Resume on the board with the current movement ended. A surviving enemy keeps its space and gives no victory rewards. A mandatory encounter still requires victory before the route opens.

### Special ability animations

Show a distinct visual when an ability activates. Keep readiness and activation separate. A glowing button signals that the player may use the skill. The full animation plays when the player commits it or earns its triggered effect. A declined prompt or failed passive roll spends no animation time.

Double Strike already has a two-direction slash. Reuse it when the Knight accepts the proposed follow-up. Expose Weakness now has a contracting gold target with a fracture through its center. The Scholar dodge uses teal motion trails. A backpack sacrifice breaks a gold pouch outline into a widening protective ring. Those two Scholar clips are ready for the future defensive rules.

Give the Minister the longest celebration. After a successful resurrection roll, show the fallen Minister rising through a column of gold as feathered light unfolds, a halo forms, and sparks spread outward. Restore the standing pose as the light settles. Reduced motion uses the standing pose and a short fade through one illuminated frame. Play this sequence once on a successful revival. Divine Intervention and Scarlet Cord retain their own identities. Resurrection unlocks at level 6. [Animated Minister preview](../../Invisible%20Wars/Builds/Minister%20Resurrection.gif)
