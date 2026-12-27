# Chains of Judgment

The Bible Scholar commands Elior to restrain her opponents. This is the level 6 Special requested on 26 December 2026, inspired by Revelation 20:1–3. Her other Specials, Gifts and Elior's Orders remain in their existing menus.

## In combat

Each foe takes 1 direct damage on a scheduled turn lost to Chains. Only a scheduled strike or a restrained altar phase consumes a link. The last link stops that attack before expiring. A free support may cleanse before the attack. A spent turn, overlapping stun, resisted cast or early release does not trigger the damage.

Open Specials on offense. Chains of Judgment requires 7 Faith and a fully manifested, available Elior. An order, restoration, interception commitment or stun can make him unavailable. Select the skill to see chances in Easy, Medium, Hard and Very Hard order under each eligible enemy. The second line gives its action limit. The difficulty row repeats the odds in formation order.

One answer resolves the entire cast. A wrong answer spends the cost and starts cooldown, just like Cast Out. A correct answer rolls against each target in formation order using the encounter RNG. The cast deals no damage and uses Elior's current attack even on a miss or full resistance. The next cast is available five rounds after activation, subject to the usual requirements.

| Rank | Base chance | Action limit |
| --- | --- | --- |
| Minion | 80% | 3 |
| Lieutenant | 65% | 2 |
| Sub-boss | 40% | 2 |
| Boss | 20% | 1 |

The [ability data](../Invisible%20Wars/Assets/Resources/Judgment/Ability.json) supplies chances and limits indexed by rank. Difficulty adds 0, 5, 10 or 15 percentage points. Extension starts at 10%, 25%, 40% or 60%. Both rolls add three percentage points per level of advantage and subtract three per level of disadvantage. Initial chances stay within 5–95% and extensions within 5–85%. Each success secures one missed action. Roll again for each additional action up to the limit, stopping on failure.

Màiri can keep acting. Damage leaves the chains intact. A slain or cleansed enemy loses its own chain. Elior's defeat, dismissal or incapacitation releases everyone. Release Chains is free and does not spend an action, request a question, reset cooldown or schedule a bonus attack. Orders and the next ordinary staff action become available according to their normal rules.

## Integration

- [ChainsOfJudgment.cs](../Invisible%20Wars/Assets/Scripts/Rules/ChainsOfJudgment.cs) and the tactical scheduler distinguish scheduled actions from actions that can execute. A prior stun or spent action cannot consume another skip. The altar uses its separate spirit schedule. The Angel Trial retains its forced basic attack.
- Guardians cannot cover while chained. Existing armor, passive protection and damage rules remain. An available healer can prioritize an existing cleanse. A legal attack on Elior gains weight from the value and duration of captured allies and his remaining health. A vulnerable Scholar or a pending cleanse reduces that weight.
- The existing Specials list, command dock, nameplates and Arrange UI samples share the visual state. A manually pinned list can cover artwork on a crowded field. Reset window restores automatic placement.
- [judgment.py](../art/blender/judgment.py) reads the approved Guard rigs without saving over them. Run Blender 4.2 in background mode with `-P art/blender/judgment.py -- all`. Use `proof` for isolated samples under work. The export includes 58 Elior poses, 13 invocation frames for each of eight Scholar loadouts, 16 struggle frames each for Warrior, Bowman, Future Thug and False Prophet, and the projected attachment tracks. Other actors keep their existing silhouettes and pose sets with procedurally fitted wraps.
- JudgmentStage, JudgmentPath and JudgmentMesh use mirrored hand sockets and arc-length spacing. The two combined canvas meshes draw the back and front halves separately with alternating tube orientations and baked metallic lighting. The stage reads the menu-aware clock. Reduced motion uses a static pose. JudgmentAudio supplies seven short effects through the existing effects source.

## Verification

Run these CombatVisualReview methods in graphics-enabled Unity with a fresh IW_VISUAL_REVIEW_DIR for each process.

- JudgmentRules runs the twelve requested outcomes with isolated fixtures plus checks on overlap, rank limits, rolls, eligibility, support, targeting and altar damage.
- JudgmentDemo finds a legal roll with four bindings across three durations. The film stages a correct answer and compresses intervening turns, advancing the real skip logic to show the releases. Its audio track uses the individual live effect clips at their trigger frames. The final reduced-motion and free release checks run outside the movie.
- JudgmentLayoutDemo checks summons, escorts, Taunt, darkness and siege with custom positions at 80%, 100% and 150% in 4:3, 16:9 and ultrawide. The night and siege fixtures run through campaign formation playback. TacticalHud checks all five heroes and saved layouts.
