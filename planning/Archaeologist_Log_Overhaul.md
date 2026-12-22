# Swinging Log presentation overhaul - local implementation

Implementation authorized after the shared combat UI and traveling roll review. Local core work and verification are documented in [Legendary Ability Review](Legendary_Ability_Review.md); final presentation polish remains open.

Retain the previously approved setup question, 6-Faith setup cost, one-use d6 + 2 log, automatic release on the next hero offensive phase, normal soak, dodge-only avoidance and all-stunned initiative award unless separately revised. The attached per-impact damage/stun tables below are a new proposed balance pass, not values already implemented. Compare them with Call Fire Down in the Construct before adopting them.

Scope: dedicated suspended Blender timber and ropes; a single accelerating/decelerating pendulum sweep entirely offscreen at both ends; whip release and hat-protecting crouch; sequential impacts tied to the resolved events; reusable persistent stunned pose and orbiting golden stars shared by every Stun source. Preserve immunity/resistance and process damage once. Demonstrate 1, 2 and 4 enemies, including resisted Stun.

## Full user brief

Codex Prompt — Archaeologist Swinging Log Trap Overhaul
Completely rework the visual presentation and animation of the Archaeologist's Swinging Log Trap in Invisible Wars.

The intended effect is a massive, suspended timber swinging horizontally from left to right across the battlefield, striking enemies sequentially before continuing completely offscreen.

The animation should communicate tremendous physical weight, momentum and impact.
1. Log model
Create a dedicated low-poly Blender model containing:
- A massive, heavy tree trunk.
- Thick, uneven bark with visible geometric detail.
- Exposed tree rings at both ends.
- Broken branch stubs.
- Thick rope bindings around both ends.
- Two long suspension ropes extending beyond the upper screen boundary.
- Small pieces of loose bark and trailing debris.
Proportions
- Length approximately 3–4 standing character heights.
- Diameter approximately 60–75% of a standard character's height.
- Suspended horizontally with its long axis oriented across battlefield depth, presenting a broad striking surface as it travels toward the enemies.
- Slight perspective rotation so the player can appreciate its length and see one cut end.
The timber should resemble a heavy ancient mechanical trap.
2. Activation animation
Duration approximately 0.6 seconds

The Archaeologist:
1. Reaches toward his belt.
2. Draws his whip.
3. Cracks it toward an unseen release mechanism above and behind himself.
4. Produces a loud snapping rope sound.
5. Immediately drops into a protective crouch, holding his hat against his head.
A deep wooden creaking sound signals the approaching trap.
3. Pendulum trajectory
This is the most important requirement.

The log must enter from beyond the upper-left screen boundary, swing downward across the battlefield, pass through the enemy formation and rise toward the upper-right screen boundary.

The suspension ropes must visibly support the log throughout its movement.
Animation progress	Log position
0%	Completely offscreen, upper left
15%	Enters from the upper left, descending
30%	Swings over the crouching Archaeologist
45%	Reaches maximum velocity
55%	Strikes the nearest enemy
65%	Continues through the middle enemies
75%	Strikes the farthest enemy
90%	Begins rising toward the upper right
100%	Completely disappears beyond the right boundary
Implement a curved pendulum trajectory with acceleration during descent and deceleration during ascent.

The lowest portion of the arc should intersect the enemy formation around chest height.

Use an overhead virtual pivot and sufficiently long ropes to produce a broad, shallow striking arc.

Do not:
- Drop the log vertically onto enemies.
- Spawn separate logs above individual targets.
- Translate the log horizontally at constant speed.
- Roll the log along the ground.
- Stop the log upon hitting the first enemy.
- Allow the log to reverse direction and strike enemies a second time.
- Despawn it while any portion remains visible.
4. Enemy collision choreography
Every enemy positioned along the sweep should visibly react when the log reaches its location.

Synchronize each impact with the log's actual position.
Individual enemy reactions
- Torso snaps backward.
- Arms and weapons are thrown outward.
- Feet briefly leave the ground where appropriate.
- Enemy is knocked backward approximately half a character height.
- Enemy lands, stumbles or falls.
- Dust erupts beneath its feet.
- Enemy recovers or enters its stunned animation.
Larger enemies and bosses should resist displacement according to their size while still visibly reacting to the impact.

Each enemy reaction must occur sequentially as the log passes.

The intended visual rhythm is:

WHACK! — WHACK! — WHACK! — WHACK!

Avoid having every enemy react simultaneously.
5. Impact effects
Each collision should generate:
- A stylized yellow-white impact burst.
- Flying wood splinters.
- Small pieces of bark.
- A localized dust cloud.
- A short directional motion streak.
- A heavy wooden impact sound.
- A slight camera impulse.
- Floating damage numbers synchronized with the resolved damage.
Maintain the log's momentum throughout the sequence.
6. Persistent stunned animation
Create a reusable Stunned animation and visual effect for all eligible combatants.

This should be available to every ability capable of inflicting Stun, including the Archaeologist's Trap and the Bible Scholar's White Serpent.
Character animation
While stunned:
- Knees remain slightly bent.
- Arms hang loosely.
- Weapons lower toward the ground.
- Shoulders slump.
- Head gently tilts from side to side.
- Torso sways irregularly as though struggling to maintain balance.
- Feet remain planted.
Suspend the ordinary combat-ready idle animation for the duration of Stun.
Circling stars
Create three to five bright golden, five-pointed stars that continuously orbit above the stunned character's head.
- Use an elliptical horizontal orbit.
- Tilt the orbit slightly toward the camera for readability.
- Vary star sizes.
- Add a soft golden glow.
- Include small sparkling particles.
- Complete one orbit approximately every 1.2 seconds.
- Maintain the effect for the entire duration of the actual Stun status.
Position the orbit between the character's head and nameplate without overlapping the HP bar.

Display STUNNED! briefly when the condition is successfully applied.

When the status expires, have the character shake its head, straighten its posture and return to its combat-ready stance while the stars shrink and disappear.

Only display this effect when Stun actually succeeds.
7. Archaeologist recovery
After the log completely clears the battlefield:
- The Archaeologist cautiously raises his head.
- Looks toward the enemies.
- Straightens his posture.
- Adjusts his hat.
- Recoils his whip.
- Returns to his fighting stance.
Give this sequence a small touch of adventurous humor.
8. Animation timing
Phase	Duration
Whip release	0.5 seconds
Protective crouch	0.3 seconds
Log approach	0.4 seconds
Enemy formation sweep	0.7 seconds
Log exits battlefield	0.4 seconds
Character recovery	0.6 seconds
Total	2.9 seconds
Allow stunned enemies to continue their stunned idle after the attack animation finishes.
9. Gameplay and verification
- Preserve the existing 6 Faith cost.
- Support between one and four enemies.
- Resolve the ability using one trivia question.
- Ensure individual Stun checks respect existing immunities and resistances.
- Separate animation collisions from gameplay damage calculations.
- Prevent duplicate damage.
- Preserve unrelated Archaeologist abilities.
- Provide MP4 demonstrations against one, two and four enemies, including successful and resisted Stun effects.
My updated balance recommendation
Since you want the log physically clobbering everyone, I'd actually reconsider our earlier two-target restriction. Let it hit everyone, but have the log lose destructive momentum with each collision.
Difficulty	First enemy	Second	Third	Fourth
Easy	4	2	1	1
Medium	5	3	2	1
Hard	6	4	3	2
Very Hard	7	5	4	3
I'd give each enemy an independent Stun opportunity, with diminishing chances.
Difficulty	Base Stun chance
Easy	10%
Medium	20%
Hard	30%
Very Hard	40%
Reduce the chance by five percentage points for each subsequent impact before applying enemy resistance.

These are preliminary playtest values. At Very Hard, that's 19 combined damage against four enemies, compared with the Scholar's proposed 24 from Call Fire Down. The additional Stun potential could still make the log exceptionally powerful, so I'd have the Construct compare both abilities.

The detail I particularly want to see is the Archaeologist crouching down and holding his hat while this enormous log swings just inches above his head. That would give the entire attack some wonderful personality.
