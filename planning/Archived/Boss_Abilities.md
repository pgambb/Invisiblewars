# Boss Abilities

## Shared rules

See the [dice and Fear rules](Dice_and_Fear_Proposals.md) for the shared interrupt floor, cost scaling, and reactive guards.

See the [combat status and Fear visuals plan](../Combat_Status_and_Fear_Visuals.md) for the planned aura colors, mixed-effect orbs, and hero status bar.

Bosses spend Fear on their own moves in much the same way that heroes spend Faith. Each boss has a short list of offensive and defensive moves with different costs. Keep the current local-Fear-first payment and draw the rest from the shared map pool. Show the cost when a boss readies a move so the player can decide how much risk to take. The current playtest adds 3 percentage points to activation odds per point of shared world Fear.

- **Offense.** A boss may ready one offensive move for the question. A wrong answer or timeout lets the special resolve at full strength. A correct answer at the required tier interrupts an offensive special. A lower-tier correct answer reduces numeric effects. Timers, scrambles, and locks still resolve at full strength. Track actual HP lost for shared Fear.
- **Defense.** A boss may instead ready one defensive move. It reduces an incoming hit from a correct answer and spends Fear only if it actually blocks damage. A miss or timeout clears the guard for free. The boss still deals its normal miss damage.
- **Cadence.** For the first playtest, cap the boss at one special per question. Allow signature moves to recur if the boss can pay again, with one completed question between uses of the same move. Keep the existing boss activation odds for the first pass so we can judge the new timing separately.
- **Telegraph.** Use the effect colors in the visuals plan. Damage is red, healing is green, guarding is blue, timer changes are black with a pale edge, and difficulty or ability disruption is violet. Give mixed effects an orb per category. Show the move name and effective Fear cost, with **Guard ready** for a defense. On resolution, show which move triggered, which points were spent, and any damage blocked. No special spends Fear simply for appearing.

## Future Fear proposal: Stun

- **Current playtest.** The Sower of Strife can spend 8 Fear to lock either items or Faith abilities for 1d4 upcoming questions. False Messengers and Shepherd Ambushers have the one-question version at 3 Fear. The shorter version follows the same interruption rules.
- **Boss stun (8 Fear).** Telegraph the special before the question. A miss or timeout lets the boss spend 8 Fear, roll 1d4, and lock either item use or Faith ability activation for that many upcoming turns. Each move should announce which category it locks. A correct Very Hard answer interrupts it without spending Fear.
- **Weaker disruption.** Lock one category for one turn. False Testimony already locks one named Faith ability for one turn and remains a separate move.
- The hero can still answer questions and gain Faith while locked. Whether already active effects keep running, whether a lock can refresh, and how the player can clear a lock are open decisions.

## Boss level, starting Fear, and HP proposal

The previous prototype started bosses with 1 local Fear and authored HP. The Jacob playtest uses **boss level = board number + 4** and give the boss that many local Fear points when the encounter opens. Board 1 starts with 5 local Fear, board 2 with 6, and board 3 with 7. The boss also has access to the existing shared world pool and spends local Fear first. Treat this level as a starting-Fear rule. Keep the existing activation formula and 85% cap for the first test so the added budget can be evaluated separately.

| Board | Boss level | Starting local Fear | HP for the proposed test |
| --- | ---: | ---: | --- |
| 1 | 5 | 5 | Authored HP only. The Fallen Angel currently has 24 HP. |
| 2 | 6 | 6 | Authored HP plus 1d6. The Cinder Herald would have 27-32 HP. |
| 3 | 7 | 7 | Authored HP plus 1d6. The False Witness would have 35-40 HP. |
| 4 | 8 | 8 | Authored HP plus 1d6. Establish the Jacob boss's authored base first. |
| 5 | 9 | 9 | Authored HP plus 1d6. |

Roll once per board after board 1. Derive the **noncumulative d6 roll** from the board-start encounter seed so a retry or reload uses the same boss HP. Add the roll to both starting and maximum HP. Playtest boss length and the supply of unused questions before adjusting the authored HP.

When the level 5 **Faith** gift is active, use twice the base cost for every boss move, including guards and healing. A 4-Fear special costs 8 and Pressure costs 16. Use that effective cost to check whether the boss can ready the move, to display the telegraph, and to pay on resolution. Watch how often low-Fear runs leave a boss unable to afford its signature move under the gift. [Gifts of the Spirit](Gifts_of_the_Spirit.md)

## Interrupting attacks and healing

Some specials announce a minimum question difficulty before the hero chooses a question. Show the move, its effect if it lands, and the minimum difficulty to stop it. For example, **Dread Blade incoming (4 HP) - Answer Hard or higher to stop it**.

- The hero can choose any available tier. A correct answer at the announced difficulty or higher stops the move without spending the enemy's Fear. Every correct answer still deals the hero's normal attack damage for the tier answered.
- A correct answer below the announced difficulty reduces the move's damage or healing by the answered tier's value. Easy reduces it by 1 HP, Medium by 2 HP, Hard by 3 HP, and Very Hard by 4 HP. The remaining effect resolves and spends its effective Fear cost. A lower-tier answer leaves at least one point of the effect.
- A wrong answer or timeout lets the move resolve and spend its Fear. A tiered strike deals its full displayed damage on a miss or timeout. The hero can still use any defenses that apply to the hit, including a hit weakened by a correct answer. A healing move restores its remaining HP up to the boss's maximum and takes the place of the boss's usual attack that turn.
- A boss can use this for a damaging special or a healing move. Defensive guards from the shared rules still react to correct answers.
- Only ready one of these moves when at least one eligible question remains. Show which choices stop the move and how much effect remains on a correct answer at a lower tier. Base the outcome on the tier of the question actually answered.

| Default announced attack damage | Minimum difficulty to stop it |
| --- | --- |
| 1 HP | Medium minimum |
| 2 HP | Medium |
| 3 HP | Hard |
| 4 HP | Very Hard (Extra Hard) |

For the first playtest, use this mechanic only for **Hard and Very Hard** moves, so it marks a serious threat. The table gives the default mapping. Dread Blade is a 4 HP strike that Hard can interrupt. Pitch Mark can raise a Hard fire strike from 3 HP to 4 HP. If Easy or Medium interrupts are added later, a higher-tier correct answer also stops them.

**Example healing move:** A boss begins **Renewal** for 4 HP. A correct Very Hard answer stops the heal. Correct Easy, Medium, or Hard answers reduce the healing to 3, 2, or 1 HP respectively. A miss or timeout leaves the full 4 HP heal in place. Every correct answer also deals its normal attack damage. Renewal costs 4 Fear when it heals.

### Regular-enemy counterattacks

Regular enemies can use this mechanic for offensive counterattacks only. Roll once when the enemy can ready an eligible Hard or Very Hard counterattack. A regular enemy's level sets the chance.

| Enemy level | Chance |
| --- | ---: |
| 1 | 20% |
| 2 | 23% |
| 3 | 26% |
| 4 | 29% |

Show the incoming hit and its minimum question tier before the player chooses. A correct answer at the required tier or higher cancels the counterattack. A correct answer below it reduces the incoming damage by the answered tier's value. Either correct answer still hits the enemy normally. A miss or timeout lets the full counterattack land. Regular enemies keep their usual behavior on turns without a counterattack.

## The Fallen Angel | Genesis Wilderness

| Move | Base cost | Effect | Readable cue |
| --- | ---: | --- | --- |
| Dread Blade | 4 Fear | Announces a 4 HP strike. A correct Hard or Very Hard answer cancels it. Easier correct answers reduce the hit. | A red edge forms on the blade. The impact plays a single heavy metallic strike. |
| Dark Guard | 1 Fear | On a correct answer, the angel folds its wings to absorb up to 2 HP of the hit. Armor-piercing attacks can bypass it without costing the boss Fear. | The wings close in front of the angel and briefly flash where the hero hits. |
| Renewal | 4 Fear | Restores up to 4 HP. A correct Very Hard answer cancels it and easier correct answers reduce it. | Green light rises around the Fallen Angel. |
| Dread Cry | 3 Fear | On a miss or timeout, the next question has 3 fewer seconds. Show the shortened duration before starting the timer. | A low roar and a black clock cue with a pale edge and a visible -3 s. |

## The Cinder Herald | Noah's Valley

| Move | Base cost | Effect | Readable cue |
| --- | ---: | --- | --- |
| Ember Brand | 5 Fear | A miss inflicts **Hard-tier Burning** in place of a poison-style status. It starts ticking on the following question and never stacks. Do not offer Brand while the hero is already burning. | Glowing embers travel from the Herald to the hero. A small flame remains visible beside the hero's HP. |
| Cinder Wave | 4 Fear | Announces a 3 HP fire strike, or 4 HP with Pitch Mark. A correct Hard or Very Hard answer cancels it. Easier correct answers reduce the strike. | A wide sheet of flame crosses the stage once, with a deep rush of air. |
| Ash Mantle | 3 Fear | On a correct answer, a mantle of ash absorbs up to 2 HP. It drops immediately after that hit. | Ash spirals inward, then breaks apart at the point of impact. |
| Choking Smoke | 2 Fear | On a miss or timeout, the next question has 3 fewer seconds. | A black clock with a pale edge and a visible -3 s appears as smoke rolls in. |

### Burning

- After each subsequent question, check a 25% chance for the flame to go out by itself. If it stays lit, the hero takes 1 HP even on a correct answer. This is damage from an existing status. The boss applies the status only when the original question is missed or times out.
- Burning shows the source move's tier. A correct answer at that tier or higher puts out the flame before the burn check. Ember Brand is Hard, so Hard or Very Hard works. The hero still attacks normally.
- Under the approved cloak redesign below, a use can remove Burning if it is selected from the hero's active harmful statuses.
- Don't let a damage bonus from another Fear move multiply the 1 HP burn tick. Show burn damage separately. Extinguish the flame when combat ends, before any remaining tick on the winning question.
- For the dousing animation, show the hero smothering the orange flame under a blue wash, with a brief steam cloud and a soft hiss. An item can use a splash. A flame that expires on its own sputters down to smoke. Each cue should remove the flame icon at the moment it goes out.

## The False Witness | Abraham's Wilderness

| Move | Base cost | Effect | Readable cue |
| --- | ---: | --- | --- |
| Accusing Voice | 4 Fear | Announces a 4 HP strike. A correct Very Hard answer cancels it and easier correct answers reduce it. | The silhouette doubles briefly during the accusation, then snaps back at impact. |
| False Testimony | 4 Fear | On a miss or timeout, lock one unlocked Faith ability for the hero's next turn. See the targeting proposal below. | The boss points at the hero, and a violet seal appears on the affected ability's button until the turn ends. |
| Borrowed Face | 3 Fear | A correct answer still lands, but the disguise absorbs up to 2 HP of the hit and shatters. The disguise leaves the question and its answer choices intact. | The false face flickers into view, cracks on impact, and reveals the boss. |
| Pressure | 8 Fear | On a miss or timeout, lock Easy and Medium on the next question. If Hard and Very Hard are exhausted, offer the hardest remaining tier. | Violet locks mark the affected difficulty buttons. |

### False Testimony targeting

Choose one named Faith ability the hero could otherwise activate that turn and announce it when the move is readied before the player chooses a question difficulty. Disable only that ability, including its activation as a reaction if the move targets one. Existing sustained abilities keep running. The hero keeps their Faith and can use other available skills or answer a question normally. The lock ends after the next question and any reactions to it. Skip the special when there is no eligible ability to lock.

The False Witness uses this lock. The regular False Guide uses the six-choice version described in [Normal Enemy Specials](Normal_Enemy_Specials.md).

## Traveler's Cloak redesign

The reusable cloak costs **4 Faith per activation** and removes **one randomly selected active harmful status**. Burning, Poisoned, Pitch Marked, and active Fear penalties such as a difficulty or Faith-ability lock are eligible. Name the removed status in the status row and keep the cloak in inventory. Enable activation only when the hero has at least 4 Faith and at least one eligible status. The current playtest's preventive ward is superseded by this planned cure.

## Playtest checks

- Compare the larger local Fear budget on low- and high-world-Fear runs, both with and without the Faith gift. Confirm the telegraph and actual payment agree and canceled moves cost nothing.
- Check that a qualifying correct answer stops a tiered strike or heal and a lower-tier correct answer reduces it. Both correct answers still hit the boss normally. Check that a miss or timeout releases the full move, a guard charges only when it blocks, and each question can trigger at most one Fear move.
- Test a Hard-tier douse, natural extinguishing, and the cloak with one or several active harmful statuses. Each use spends 4 Faith, clears one eligible status, and updates its icon and model cue immediately. Verify the cloak stays in inventory and that a blocked activation spends no Faith.
