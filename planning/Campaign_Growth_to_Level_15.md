# Hero and enemy growth through level 15

> **Current planning status.** Levels 1-6 are playable. Levels 7-15, their score thresholds, class milestones, enemy budgets and save compatibility are proposals for future implementation. [Outstanding work](README.md)

Keep today's level 1–6 thresholds. A first candidate for the total score needed at levels 7–15 is 75k, 97k, 122k, 150k, 181k, 215k, 252k, 292k and 335k. The playable cap today is 6 at 56k. Count stored campaign score on load. Offer crossed milestone choices once, in order. Verify thresholds against scores from ordinary clears, low-scoring clears and repeat play before adopting them. A hero can cross a score threshold on any board, including Moses.

| Class | Current level 6 HP / Faith | Projected level 15 HP / Faith | Possible late-game specialty |
| --- | --- | --- | --- |
| Future Warrior | 32 / 13 | 68 / 22 | Choose whether a successful guard sets up a counter or protects the next turn. |
| Archaeologist | 27 / 18 | 54 / 36 | Carry an exposed weakness into the next hit, giving another reason to time the skill. |
| Bible Scholar | 20 / 23 | 38 / 50 | Choose a clue or extra reading time before a difficult question. |
| Minister | 16 / 28 | 25 / 64 | Let a well-timed heal turn excess healing into a small ward. |
| Prodigal Son | 22 / 16 | 40 / 43 | After a successful team attack, choose an offensive or defensive order for the next turn. |

The table extends current per-level gains. The Prodigal Son's three victory milestones bring his Faith caps to 19 and 46. Other blessings and gear are excluded. Equipment ranks come from individual drops. Use the milestone table below for class refinements. Playtest ceilings on automatic dodge, proc and resurrection chances, and on high-Faith equipment triggers, before enabling higher levels. Preserve existing player unlocks.

Current ordinary enemy HP is authored base plus 2 per enemy level above 1. Ordinary local Fear starts at enemy level minus 1. Boss HP is separately authored, and bosses at level 5+ currently start with their level in local Fear. Keep existing boards' authored progression. For new boards, assign enemy levels by chapter and role so an underleveled player can choose a lighter route and an earned level still feels valuable.

| Enemy level | Scout HP | Regular HP | Elite HP | Regular starting local Fear | Boss starting local Fear |
| --- | ---: | ---: | ---: | ---: | ---: |
| 7–9 | 8–12 | 14–20 | 22–28 | 5 | 7 |
| 10–12 | 10–14 | 16–24 | 25–34 | 6 | 8 |
| 13–15 | 12–16 | 20–28 | 30–40 | 7 | 9 |

Use these as final HP ranges, with enemy level choosing the lower, middle or upper end within its band. Bosses get authored HP based on 8–12 successful answers at the expected party damage. At 4 effective damage, a 20 HP regular takes 5 hits, and a 40 HP boss takes 10. Budget one telegraphed Fear move at a time, with one plain question between disruptive moves in ordinary encounters. These are starting local budgets; World Fear remains a separate campaign pressure and must be included in high-Fear tests.

## Agreed development order

Map the five classes through level 15 on one page. For each milestone, show the existing skill it replaces, the new effect, its Faith cost and the enemy behavior it answers. Build and playtest levels 7-9 first. Use 2-3 correct answers for minions, 3-5 for regulars and 5-7 for lieutenants as initial pacing targets. Track accuracy separately from correct answers needed to win. Compare ordinary armor, matching resistance, and healing or cleansing in the same encounter before expanding the gear catalog. The current individual-piece design supersedes the older slot-perk and +2 ceiling proposals below. [Equipment plan](Equipment_and_Progression.md)

Defer durability until after that comparison. Candidate test values are 12 resistance uses and four ordinary victories' silver for a full inn repair. Spend one use each time the garment prevents matching status damage. At zero, suspend its resistance and keep its ordinary armor rank. Measure encounters between repairs and access to inns before changing silver drops.

## Class milestones through level 15

Design targets for the first balance pass. Levels 1-6 retain their playable skills. Levels 7, 9, 11, 13 and 14 advance HP and Faith using the projections above. Level 8 replaces the listed skill in its existing slot. At 10 choose one branch for that skill. Levels 12 and 15 refine the chosen branch. Each activation pays the listed Faith cost once. Branch effects expire with the encounter. All costs and effects after level 6 are proposed.

| Class and playable predecessor | Level 8 replacement | Level 10 choice | Level 12 improvement | Level 15 mastery | Encounter to test |
|---|---|---|---|---|---|
| Future Knight ? Shield of Faith, 3 Faith | After a successful shield block, absorb 1 from the next direct hit before the following answer resolves. 3 Faith. | Guard keeps the follow-up protection. Riposte replaces it with +1 on the next landed melee attack. 3 Faith. | Guard absorbs 2. Riposte adds 2. | Once per encounter Guard also covers a second direct hit, or Riposte pierces 2 ordinary guard on that attack. 3 Faith throughout. | A lieutenant with a two-hit attack, followed by a guarded boss. |
| Archaeologist ? Expose Weakness II, 5 Faith when ready | A successful exposure also marks the enemy through the next answer. The next correct hit adds 1. 5 Faith. | Breach lets the marked hit pierce 1 guard. Patience lets the mark survive one miss. 5 Faith. | Breach pierces 2 guard. Patience adds 2 on consuming the mark. | Once per fight Breach ignores all ordinary guard on the marked hit, or Patience carries the mark into one additional correct hit. 5 Faith. | A guarded enemy that alternates between guarding and attacking. |
| Bible Scholar ? Discernment, 3 Faith | Hide one wrong choice and add 2 seconds on an eligible question. 3 Faith. | Study adds 4 seconds instead. Insight keeps 2 seconds and refunds 1 Faith on a correct Hard or harder answer. 3 Faith up front. | Study adds 5 seconds. Insight refunds 2 once per fight, then 1. | Once per fight Study cancels one timer penalty, or Insight also reveals the next enemy Fear intent when one is scheduled. 3 Faith. | A timer-cutting enemy. Preserve current question-format restrictions. |
| Minister ? Healing Prayer, 6 Faith | Recover 3 HP on a correct answer. 6 Faith. | Shelter converts up to 1 excess healing into protection against the next direct hit. Relief reduces the next Burn or Poison damage by 1. 6 Faith. | Shelter can store 2. Relief covers two status damage events. | Once per fight Shelter can store 3, or Relief clears one active Burn or Poison after healing. 6 Faith. | A direct counter followed by attrition. Cap recovery at max HP and consume protection only when useful. |
| Prodigal Son ? Triple Team Up, 6 Faith | Keep the +4 hit. On success the shield bearer blocks 1 from the next direct hit through the next answer. 6 Faith. | Hold keeps that protection. Press trades it for +1 on the next landed attack through the next answer. 6 Faith. | Hold blocks 2. Press adds 2. | Once per encounter Hold covers a second direct hit, or Press lets its follow-up ignore ordinary guard. 6 Faith. | A boss with alternating contact risk. Keep Team Up available for 4 Faith and roll contact retaliation once per team action. |

Test levels 7-9 with the same class, encounter seed and gear before and after the level 8 refinement. Record questions to win, HP lost to misses and passives separately, Faith spent, and how often each refinement changed an outcome. Keep the current playable cap until the first band has been balanced.

## Playable enemy passive for Noah's Cinder Herald

Peter wants some enemies to threaten the hero after a successful attack. Test one visible passive, **Ember Mantle**. Before the player commits a skill or chooses difficulty, show when the mantle is glowing and what contact risks. Proposed first test: alternate glowing and cool questions. While glowing, roll once per landed melee action for a 25% chance of inflicting ordinary Burning. A combination gets one roll even if several hits land. An entirely ranged action avoids contact. A thrown weapon followed by a melee strike still makes contact.

Resolve and credit the correct answer and its full attack first. Skip retaliation on a killing blow or if the hero is already Burning. On a trigger, show the source and apply a 1 HP burn starting on the next question, using the usual extinguish and chest-resistance rules. The Herald's existing Ember Brand retains its separate 2 HP strength. Show the stronger warning when appropriate and test that the two sources cannot stack or downgrade an active burn.

Test with the Prodigal Son carrying ordinary gear as well as with a ranged hero and a Burn-resistant mantle. The melee hero should be able to take a calculated risk during the glow, save a burst for a cool turn, or extinguish the burn by answering well. Record retaliation damage separately from damage on misses and ask testers what they would do differently after seeing the passive once.

## Combat pacing and the Faith reserve

HP and damage can both grow for an epic RPG feel. Tune their ratio using actual answers per encounter for each class. Aim for roughly 3–5 correct answers in a typical regular fight with a mix of basic attacks and affordable skills. Count misses, guards and healing when measuring elapsed questions. For bosses, compare the same hero arriving full, half-full and nearly empty. The full-Faith hero should be able to spend a meaningful fraction of the meter and take a visible chunk off the boss. The nearly empty hero should still have a route to victory through strong answers, with meaningful exposure to boss Fear while rebuilding. Measure net Faith gained between bursts so routine regeneration cannot sustain repeated finishers indefinitely. Treat the HP and Fear bands above as provisional tuning examples.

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
