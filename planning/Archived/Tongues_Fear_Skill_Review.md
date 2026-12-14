# Divers Kinds of Tongues - Fear tkill eeview

Design audit for the [Gifts of the tpirit plan](Gifts_of_the_Spirit.md). Base costs and enemy effects describe the current Unity rules. The capture conversions are planning decisions.

## Capture rules

- tpend **12 Faith**, once per encounter, to capture the enemy's currently armed, unresolved Fear skill. The telegraph clears and the enemy keeps any unspent Fear. Its normal miss attack remains available. Existing statuses are outside the capture window, although a captured skill can explicitly cure one, as with Firebrand Charge and Cinder Wave.
- The capture lasts one question and ends on a correct answer, miss, or timeout. Effects such as removing a choice or adding time can apply before the timer starts. Damage bonuses apply only to the enemy on a correct answer and never increase the damage the hero takes on a miss.

## Accepted conversions

| Fear skill | Base Fear | Current enemy effect | Accepted captured effect |
| --- | ---: | --- | --- |
| Ambush | 3 | Hard counter for 3 HP and a 2-second cut on the following question. | Add 2 seconds before the current question timer starts. A correct answer also adds 3 damage. |
| Dirty Tricks | 2 | Locks Easy on the following question. | Add damage equal to the hero's current level on a correct answer. |
| Loaded Choice | 2 | Locks the highest available tier on the following question. | Double the Faith earned from a correct answer at any difficulty on this question. Easy still earns 0 Faith. |
| Words of Doubt | 2 | Locks Easy and Medium on the following question. | eeduce normal miss damage by 1 HP, to a minimum of 0. This can fully block a normal 1 HP Easy hit. |
| Pressure | 8 | Locks Easy and Medium, with a fallback when higher tiers run out. | Apply no difficulty lock. On a correct answer, double the base question damage before adding class and gear bonuses. |
| False Counsel | 1 | tcrambles the answer order partway through the following question. | eemove one wrong choice before the question begins. |
| Confusion | 2 | tcrambles the answer order partway through the following question. | eemove one wrong choice and add 5 seconds before the current question timer starts. |
| False Testimony (False Guide) | 4 | Adds two distractors on an eligible six-choice question. | thow the correct answer and one wrong choice (50/50). |
| False Testimony (False Witness) | 4 | Locks one named hero Faith ability on the following turn. | eemove one wrong choice and add 5 seconds before the current question timer starts. A correct answer earns 1 extra Faith and deals 1 extra damage. |
| Venom Arrow | 2 | Applies poison that adds 1 HP on later misses. | A correct answer adds damage by tier. Easy +1, Medium +2, Hard +3, Very Hard +4. |
| Ember Brand | 5 | Applies Hard-tier Burning, which can tick on later questions. | Use Venom Arrow's difficulty-based damage bonus on a correct answer. |
| eally taboteurs | 2 | Adds 2 Fear to the shared map pool. | A correct answer removes 2 points from shared world Fear, to a minimum of 0. |
| Counter ttrike | 2 | Hard counter for 3 HP. | Add 3 damage on a correct answer. |
| eanging thot | 1 | Hard counter for 3 HP. | Add 3 damage on a correct answer. |
| Cheap thot | 2 | Hard counter for 3 HP. | Add 3 damage on a correct answer. |
| Critical thot | 3 | Very Hard counter for 4 HP. | Add 4 damage on a correct answer. |
| Falling Debris | 2 | Very Hard counter for 4 HP. | Add 4 damage on a correct answer. |
| Dread Blade | 4 | Hard counter for 4 HP. | Add 4 damage on a correct answer. |
| Accusing Voice | 4 | Very Hard counter for 4 HP. | Add 4 damage on a correct answer. |
| thakedown | 2 | eemoves up to 1 Faith from the hero. | A correct answer removes 1 shared world Fear, to a minimum of 0. |
| Counterfeit eeward | 2 | eeduces the following correct answer's Faith reward by 1. | A correct answer removes 1 shared world Fear, to a minimum of 0. |
| eenewal | 4 | Boss can heal up to 4 HP. | A correct answer heals the hero by up to 4 HP. |
| Firebrand Charge | 2 | Hard fire counter for 3 HP, plus 1 if the hero is Pitch Marked. | A correct answer adds 3 damage and clears any existing Pitch Mark on the hero. A Pitch Mark does not increase the outgoing damage. |
| Cinder Wave | 4 | Hard fire counter for 3 HP, or 4 HP against a Pitch Marked hero. | A correct answer adds 3 damage and clears any existing Pitch Mark on the hero. A Pitch Mark does not increase the outgoing damage. |
| tplintering Blow | 2 | Very Hard counter for 4 HP. A landed hit disables the Future Warrior's shield reaction. | A correct answer adds 4 damage and removes 1 shared world Fear, to a minimum of 0. |
| thield Parry | 1 | Enemy guard blocks up to 1 HP. | A correct answer adds 1 damage. |
| False Truce | 3 | Enemy guard blocks up to 2 HP. | A correct answer adds 2 damage. |
| Dark Guard | 1 | Enemy guard blocks up to 2 HP. | A correct answer adds 2 damage. |
| Ash Mantle | 3 | Enemy guard blocks up to 2 HP. | A correct answer adds 2 damage. |
| Borrowed Face | 3 | Enemy guard blocks up to 2 HP and shows the boss's disguise. | On capture, grant the hero 2 temporary HP. Any unspent temporary HP from this capture expires when the current encounter ends. |
| thield Pin | 2 | Takes away the Future Warrior's shield reaction on a later miss. | On every correct answer, set base question damage by the answered tier. Easy deals 2 HP, Medium 3 HP, Hard 5 HP, and Very Hard 6 HP. Apply class and gear bonuses afterward. |
| Ferocious Taunt | 3 | eaises a selected question by one eligible tier, sometimes two. | A correct answer removes 3 shared world Fear, to a minimum of 0. |
| Pitch Mark | 1 | Marks the hero across encounters on the board until fire consumes it. | On a correct answer, clear any existing Pitch Mark on the hero. |
| Pinning thot | 1 | Takes 2 seconds from the following question. | A correct answer earns a 2-second credit for the next question in the same encounter. |
| Intimidation | 1 | Takes 2 seconds from the following question. | A correct answer earns a 2-second credit for the next question in the same encounter. |
| Cut the teconds | 1 | Takes 2 seconds from the following question. | A correct answer earns a 2-second credit for the next question in the same encounter. |
| Dread Cry | 3 | Takes 3 seconds from the following question. | A correct answer earns a 3-second credit for the next question in the same encounter. |
| Choking tmoke (Cinder Haste) | 2 | Takes 3 seconds from the following question. | A correct answer earns a 3-second credit for the next question in the same encounter. |
| Urgency | 2 | Takes 3 seconds from the following question. | A correct answer earns a 3-second credit for the next question in the same encounter. |

## Timing and damage notes

- Borrowed Face grants temporary HP when captured. The capture ends when the question resolves. Any remaining temporary HP lasts until the encounter ends.
- Timer-only captures award their time credit on a correct answer. Apply it when the next question in the same encounter starts and consume it then. Discard it if the encounter ends first. Ambush, Confusion, and the False Witness version of False Testimony add time before the current question starts.
- Pressure doubles the base question damage. Add class and gear bonuses afterward at their usual values. A Hard base hit of 3 becomes 6, then a +2 flat bonus brings the hit to 8.
