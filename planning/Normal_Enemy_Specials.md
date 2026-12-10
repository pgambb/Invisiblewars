# Normal Enemy Specials

This reference describes the Unity playtest. Costs are in Fear, and damage is in HP. The [boss abilities](Boss_Abilities.md) describe the shared interrupts and the False Witness version of False Testimony.

## Current timing and animation

See the [combat status and Fear visuals plan](Combat_Status_and_Fear_Visuals.md) for the planned aura colors, mixed-effect orbs, and hero status bar.

Each regular enemy gets a primary special and one or more follow-ups from the lists below. A special can ready when the enemy has enough local and shared Fear. The current base chance is **10%, 13%, 16%, or 19%** for enemy levels 1 through 4, before map and Faith modifiers. Every point currently in the shared world Fear pool adds 3 percentage points, up to the overall 85% activation cap. A correct answer clears a readied ordinary special. Guards spend only when they block damage from a correct answer. Damaging counters use a separate base roll of 20%, 23%, 26%, or 29% for enemy levels 1 through 4, with the same modifiers and cap. A correct answer at the announced tier or higher cancels the counter, and an easier correct answer reduces the hit by the answered tier. Either correct answer still hits the enemy. Specials that successfully spend are removed from that enemy's list for the rest of the fight.

Every enemy has its own attack sprites. A rising sound and purple aura show a special is ready. The Bowman has a flying arrow on its attacks. Firebrand Charge, Pitch Mark, and Falling Debris have additional visuals specific to their effects. Guards and counters also have shared blue guard and violet strike effects. The suggestions below describe additional move-specific cues.

## Genesis Wilderness

| Enemy | Primary special | Follow-up |
| --- | --- | --- |
| Warrior | Shield Parry, Counter Strike, Ferocious Taunt, or Dirty Tricks | Counter Strike, or Shield Parry if Counter Strike is the primary |
| Bowman | Ranging Shot, Pinning Shot, Shield Pin, Critical Shot, or Venom Arrow | Pinning Shot, or Ranging Shot if Pinning Shot is the primary |
| False Prophet | False Counsel, Counterfeit Reward, Loaded Choice, False Truce, or Words of Doubt | False Counsel, or Counterfeit Reward if False Counsel is the primary |
| Future Thug | Intimidation, Cheap Shot, Shakedown, or Ambush | Intimidation, or Cheap Shot if Intimidation is the primary |

| Special | Fear | Current resolution | Animation suggestion |
| --- | ---: | --- | --- |
| Shield Parry | 1 | Blocks 1 HP of the hero's correct-answer hit and spends Fear only when it blocks. | Raise the shield when the guard sets, then show a metal spark where it absorbs the next hit. |
| Counter Strike | 2 | Hard counter with a full hit of 3 HP. | Show a short follow-through timed to the extra damage. |
| Ferocious Taunt | 3 | Raises the next question one tier when available, with a 25% chance to raise it two tiers when possible. | Show the taunt, then move the difficulty badge up a tier. |
| Dirty Tricks | 2 | Locks Easy on the next question while another tier has cards. | Show a quick feint and put a lock on Easy. |
| Ranging Shot | 1 | Hard counter with a full hit of 3 HP. | Give the arrow a straight tracer and a stronger impact. |
| Pinning Shot | 1 | Takes 2 seconds off the next question. | Pin the arrow into the hero card's border, then show the shortened timer. |
| Shield Pin | 2 | On the next question, a miss disables the Future Warrior's Shield of Faith reaction. | Lodge the arrow in the shield and dim the shield indicator for the affected question. |
| Critical Shot | 3 | Very Hard counter with a full hit of 4 HP. | Show a longer draw, a sharp release, and a brighter impact. |
| Venom Arrow | 2 | Applies Poisoned. The hero takes 1 extra HP on later misses while poisoned. | Add a green arrow trail and show the poison icon at impact. |
| False Counsel | 1 | Rearranges the next question's choices at the halfway mark if unanswered. | Show a hand gesture, then visibly move the answer rows when the timer reaches halfway. |
| Counterfeit Reward | 2 | Reduces the next correct answer's Faith reward by 1, down to zero. | Fade one lit Faith pip in the reward preview. |
| Loaded Choice | 2 | Locks the highest available tier on the next question while another tier has cards. | Mark the affected tier with a seal. |
| False Truce | 3 | Blocks up to 2 HP of the hero's correct-answer hit and spends Fear only when it blocks. | Show the enemy's raised hand becoming a ward, then break it on impact. |
| Words of Doubt | 2 | Locks Easy and Medium on the next question, with the existing fallback if needed. | Darken the affected tier buttons. |
| Intimidation | 1 | Takes 2 seconds off the next question. | Show a lunge and a brief tremor on the timer. |
| Cheap Shot | 2 | Hard counter with a full hit of 3 HP. | Use a quick low strike with a sharper flash for the larger hit. |
| Shakedown | 2 | Removes up to 1 Faith from the hero's current balance. | Show one Faith pip leave the hero's meter. |
| Ambush | 3 | Hard counter with a full hit of 3 HP. A miss or timeout also cuts 2 seconds off the following question. | Use a sidestep and sudden hit, then show the reduced timer. |

## Noah's Valley

| Enemy | Primary special | Follow-ups |
| --- | --- | --- |
| Possessed Firebrand | Firebrand Charge | Intimidation |
| Possessed Hewer | Splintering Blow | Counter Strike |
| Rope Cutter | Cut the Seconds | Ambush |
| Pitch Bearer | Pitch Mark | Intimidation |
| Scaffold Wrecker | Falling Debris | Counter Strike |
| Possessed Overseer | Rally Saboteurs | Shakedown, then Pressure |

| Special | Fear | Current resolution | Animation coverage |
| --- | ---: | --- | --- |
| Firebrand Charge | 2 | Hard counter with a full hit of 3 HP, or 4 HP if Pitch Mark is active. A fire hit consumes the mark. | Fire particles already travel toward the hero. Keep the extra hit visible at impact. |
| Splintering Blow | 2 | Very Hard counter with a full hit of 4 HP. A landed counter disables Shield of Faith on that hit. | Proposed axe impact with chips and a cracking shield indicator. |
| Cut the Seconds | 1 | Takes 2 seconds off the next question. | Proposed rope slash followed by the shortened timer. |
| Pitch Mark | 1 | Marks the hero until a fire special consumes it or the board ends. The next fire special adds 1 HP. | A dark pitch effect already plays. Keep a visible mark until it is consumed. |
| Falling Debris | 2 | Very Hard counter with a full hit of 4 HP. | Falling debris already plays around the hero. |
| Rally Saboteurs | 2 | Adds 2 to the shared map Fear pool. | Proposed rally gesture with two pips moving to the Fear meter. |
| Pressure | 8 | Locks Easy and Medium on the next question. If Hard and Very Hard are exhausted, the game offers the hardest remaining tier. | Proposed violet pressure wave and locks on the affected tier buttons. |

## Abraham's Wilderness

| Enemy | Primary special | Follow-ups |
| --- | --- | --- |
| False Guide | False Testimony or Confusion | Whichever of those two was not the primary |
| Camp Infiltrator | Urgency | Dirty Tricks, then Pressure |
| Ravine Ambusher | Accusing Voice | Counter Strike |

| Special | Fear | Current resolution | Animation suggestion |
| --- | ---: | --- | --- |
| False Testimony | 4 | The next question prefers an unused six-choice card at the selected tier. When one is available, it shows two extra wrong answers. | Animate the two extra choices appearing when the question opens. The boss version locks one Faith ability. |
| Confusion | 2 | Rearranges the next question's choices at the halfway mark if unanswered. | Show the Guide's gesture and a visible slide of the answer rows. |
| Urgency | 2 | Takes 3 seconds off the next question. | Show a rapid advance and a clear change to the timer. |
| Accusing Voice | 2 | Very Hard counter with a full hit of 4 HP. | Show a shout and a short shockwave timed to the impact. |
