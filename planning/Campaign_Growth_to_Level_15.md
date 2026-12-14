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

The table extends current per-level gains. The Prodigal Son's three victory milestones bring his Faith caps to 19 and 46. Other blessings and gear are excluded. Levels 7 and 9 can carry forward the planned equipment perks and the +2 numeric gear ceiling. Give level 8 a class refinement, level 10 a choice of specialization, level 12 an improvement to that choice and level 15 a signature mastery. Levels 11, 13 and 14 still grant HP and Faith. Playtest ceilings on automatic dodge, proc and resurrection chances, and on high-Faith equipment triggers, before enabling higher levels. Preserve existing player unlocks.

Current ordinary enemy HP is authored base plus 2 per enemy level above 1. Ordinary local Fear starts at enemy level minus 1. Boss HP is separately authored, and bosses at level 5+ currently start with their level in local Fear. Keep existing boards' authored progression. For new boards, assign enemy levels by chapter and role so an underleveled player can choose a lighter route and an earned level still feels valuable.

| Enemy level | Scout HP | Regular HP | Elite HP | Regular starting local Fear | Boss starting local Fear |
| --- | ---: | ---: | ---: | ---: | ---: |
| 7–9 | 8–12 | 14–20 | 22–28 | 5 | 7 |
| 10–12 | 10–14 | 16–24 | 25–34 | 6 | 8 |
| 13–15 | 12–16 | 20–28 | 30–40 | 7 | 9 |

Use these as final HP ranges, with enemy level choosing the lower, middle or upper end within its band. Bosses get authored HP based on 8–12 successful answers at the expected party damage. At 4 effective damage, a 20 HP regular takes 5 hits, and a 40 HP boss takes 10. Budget one telegraphed Fear move at a time, with one plain question between disruptive moves in ordinary encounters. These are starting local budgets; World Fear remains a separate campaign pressure and must be included in high-Fear tests.

## Combat pacing and the Faith reserve

HP and damage can both grow for an epic RPG feel. Tune their ratio using actual answers per encounter for each class. Aim for roughly 3–5 correct answers in a typical regular fight with a mix of basic attacks and affordable skills. Count misses, guards and healing when measuring elapsed questions. For bosses, compare the same hero arriving full, half-full and nearly empty. The full-Faith hero should be able to spend a meaningful fraction of the meter and take a visible chunk off the boss. The nearly empty hero should still have a route to victory through strong answers, with meaningful exposure to boss Fear while rebuilding. Measure net Faith gained between bursts so routine regeneration cannot sustain repeated finishers indefinitely. Treat the HP and Fear bands above as provisional tuning examples.