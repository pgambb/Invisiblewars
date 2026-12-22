# Archaeologist cinematic dodge overhaul

Requested 22 December 2026. Implemented locally; graphics review and packaging status are recorded below.

Given the Archaeologist's adventurous personality, I'd give him a very different defensive animation from the other classes.

He should look like someone who has spent his life escaping collapsing ruins, dodging traps, outrunning danger and narrowly avoiding death.

His dodge should have personality, physical weight and a little cinematic humor.
Four dodge animations
Animation	Trigger	Description
Sidestep	Ordinary melee attack	Quickly pivots and slips past the weapon
Combat Roll	Heavy melee attack	Dives diagonally beneath the attack and rolls back onto his feet
Backward Lean	Ranged attack	Bends backward as the projectile narrowly passes his face
Desperate Escape	Exceptional dodge	Performs a dramatic diving roll, nearly losing his hat
I'd have Codex implement all four and select the appropriate animation based on the incoming attack and existing defense outcome.
Codex Prompt — Archaeologist Cinematic Dodge Overhaul
Redesign the Archaeologist's existing dodge animations in Invisible Wars.

The Archaeologist is a resourceful, experienced adventurer who survives dangerous situations through agility, quick reflexes and instinct.

His defensive animations should reflect the physical comedy and athleticism of a classic archaeological adventure film.

Preserve the existing character model, equipment, skeleton where suitable, combat calculations and defensive mechanics.
1. Mandatory animation requirements
- Animate the actual character's articulated body.
- Bend the knees, hips, shoulders, elbows and spine.
- Maintain believable weight transfer.
- Plant and pivot the feet appropriately.
- Synchronize movement with incoming enemy attacks.
- Account for equipment, whip, satchel and hat movement.
- Return naturally to the existing combat stance.
Do not simulate dodging by sliding, rotating, shrinking or translating the entire rigid character model across the battlefield.
2. Standard Dodge — The Sidestep
Duration approximately 0.8 seconds.

The Archaeologist narrowly avoids an incoming melee strike.
Time	Movement
0.00–0.12s	Recognizes the attack and shifts his weight
0.12–0.25s	Bends his knees and lowers his center of gravity
0.25–0.40s	Steps diagonally backward while rotating his torso
0.40–0.50s	Enemy weapon passes through his previous position
0.50–0.80s	Pushes off his rear foot and returns to fighting stance
His head should continue tracking the attacker throughout the movement.
3. Heavy Attack Dodge — Combat Roll
Duration approximately 1.3 seconds.

This should be his signature defensive animation.

The Archaeologist recognizes a powerful incoming attack and performs a forward diagonal shoulder roll.
- Crouches rapidly.
- Pushes off his rear foot.
- Reaches toward the ground with one hand.
- Tucks his chin.
- Rolls across his shoulder and upper back.
- Draws his knees toward his chest.
- Plants his boots beneath him.
- Rises into a defensive crouch.
- Quickly returns to his assigned battlefield position.
Produce a small dust cloud where his shoulder contacts the ground.

The satchel should swing naturally throughout the maneuver. His hat should remain attached during ordinary rolls.

The character's physical rotation must follow the actual rolling motion. Avoid rotating an upright, rigid model like a wheel.
4. Ranged Dodge — The Near Miss
Duration approximately 1 second.

When avoiding arrows, thrown weapons or eligible magical projectiles:
- The Archaeologist spots the incoming projectile.
- His eyes and head follow its approach.
- He plants his feet and bends his knees.
- His upper body arches backward.
- His arms spread slightly for balance.
- The projectile narrowly passes above his face.
- His hat lifts slightly from the passing projectile.
- He recovers his balance and returns to his stance.
Synchronize the projectile's closest approach with the deepest point of his backward lean.

For projectiles aimed lower, substitute a quick lateral duck or sidestep.
5. Exceptional Dodge — Save the Hat
Duration approximately 1.6–1.9 seconds.

This is a special cosmetic variation that occasionally triggers on exceptionally successful dodges.

The Archaeologist dives away from the incoming attack and performs a shoulder roll.

During the maneuver:
1. His hat flies off.
2. The hat lands near his original position.
3. The enemy's attack narrowly misses.
4. The Archaeologist lands in a crouch.
5. He notices his missing hat.
6. Quickly reaches back and retrieves it.
7. Places it firmly on his head.
8. Returns to his combat stance.
Give the hat independent movement, gravity, rotation and ground contact.

The humor should come from how seriously he treats recovering his hat despite the danger surrounding him.

Use this variation sparingly, approximately 10–15% of eligible successful dodges.
6. Partial dodge
When a correct defensive answer reduces damage without completely avoiding it:
- Begin the appropriate dodge animation.
- Have the enemy's attack graze his shoulder, arm or side.
- Twist his torso from the impact.
- Stumble slightly.
- Recover his balance.
- Display the actual damage received.
7. Failed dodge
When the player fails the defensive question:
- The Archaeologist attempts to move too late.
- The enemy connects with the attack.
- His attempted escape transitions naturally into a hit reaction.
- He staggers backward before recovering.
Avoid playing a successful-looking dodge when damage is fully received.
8. Multiple incoming attackers
Account for the existing shared defense system.

When multiple enemies attack during the same defensive phase, create a connected sequence of evasive movements.

For example:
- Duck beneath an incoming arrow.
- Sidestep a sword attack.
- Roll beneath a heavy overhead strike.
- Recover into his fighting stance.
Avoid returning to a neutral idle pose between closely timed attacks.

Do not introduce additional questions, defense rolls or changes to damage calculations.
9. Animation polish
Include appropriate secondary effects.
- Small dust clouds.
- Brief movement trails.
- Cloth and satchel movement.
- Boot scuff sounds.
- Projectile whooshes.
- Clothing rustling.
- Subtle camera emphasis during exceptional dodges.
Keep ordinary dodges fast and responsive.
10. Verification
Provide an MP4 recording showing each dodge at normal speed and 50% playback speed.

Demonstrate melee, ranged, heavy, partial, failed and multiple-attacker defensive sequences.

Verify that the character remains grounded, avoids visual clipping and returns accurately to his assigned combat position.
One additional animation I'd love to see occasionally: An arrow actually knocks his hat off and leaves it pinned to the ground behind him. He glances down, pulls the arrow out, retrieves his hat, brushes it off and puts it back on.

Little moments like that would make players fall in love with the Archaeologist as a character.

## Implementation and reproduction

The four equipped Guard sources remain the model authority. `art/blender/archaeologist_dodge.py` authors articulated pelvis, spine, knees, elbows, planted boots and hat tracks. Run with `-- all`, then run `archaeologist_hat_arrow.py` and `archaeologist_dodge_masks.py`. All sampled textures retain the fixed source camera and root; Faith masks track the animated equipment. `art/generate_dodge_foley.py` reproduces the boot/cloth cues.

The tactical path selects sidestep, roll or near miss from the attack, and graze/failed clips from the resolved result. Every eighth successful evasion receives a hat variation (12.5%, without combat RNG); ranged avoidance uses a backward-lean pinned-hat variation. Reduced motion retains the still pose. Chapter defenses and passive survival use the same clips. Existing ranged-defense legality and damage remain authoritative.

Graphics review entry: `InvisibleWars.Editor.CombatVisualReview.ArchaeologistDodgeDemo`. Recording: `work/balance-v2/visual-review/ArchaeologistDodge.mp4`. Includes normal-speed daylight and half-speed nighttime scenarios. A visual fixture is not a completed campaign playthrough.

Final local validation: all 18 tactical scenarios (nine cases at normal and half speed), five chapter scenarios, pause checks and reduced motion passed in Unity 6000.3.30f1. Source audit covered 28 clips / 716 frames with a fixed root and transparent rendering; 1,432 animation and Faith-mask textures have Unity metadata. No new Windows package was produced.


## Traveling combat roll revision - 22 December

Only Roll was changed. The other approved dodge animation and Faith-mask files were hashed before this revision; all 3,072 protected files remained byte-identical. The source roll now has 40 samples at 20 fps spanning 1.95 seconds, including a planted recovery, pivot and articulated running return. All four equipment variants retain their models and metadata.

`CombatRollPath` owns presentation-only ground translation and perspective depth. The displayed path aims 35 degrees upward from screen-right, stays below the backdrop horizon, clears the approaching attacker's ground position, and curves back to the stored formation position. Runtime screen aspect is respected; graphics capture explicitly supplies its 16:9 output aspect. `Figure.Foot` is never reassigned. The shadow moves with the visual, and depth sorting includes the other combatants. The Warrior completes his swing, hesitates and looks over his shoulder during this maneuver. Dust and timed boot/cloth cues accompany contact and return. Chapter playback derives its origin from the actual hero ground point instead of assuming the formation coordinates.

Reproduce only the changed assets with `art/blender/archaeologist_travel_roll.py`, using the immutable approved sources in `art/blender/ArchaeologistRollSource`. Then run `art/blender/warrior_roll_look.py`. If regenerating all original dodge assets with the earlier pipeline, run these two scripts afterward; otherwise the original stationary roll would overwrite this revision. Preserve existing PNG metadata and create metadata for new frame indices.

Graphics entries: `InvisibleWars.Editor.CombatVisualReview.TravelRollDemo` and `TravelRollDebugDemo`. Deliverables: `work/balance-v2/visual-review/CombatRoll.mp4` and `CombatRollDebug.mp4`, each with normal and half-speed playback. The debug version marks origin, landing and outbound/return ground trajectories. Source verification: `work/travel-roll-source-verification.json`. Full dodge regressions retain pause, reduced motion, ranged, heavy, partial, failed and multiple-attacker cases.

Final verification for this revision: `work/travel-roll-delivery.log`, `work/travel-roll-debug-delivery.log`, `work/travel-roll-field-final.log` and `work/shared-combat-dock-final.log` passed. The full regression includes 18 tactical and five chapter cases, unchanged combat results/formation positions, pause and reduced motion. Chapter ground-travel bounds and exact return were checked on the illustrated battlefield. Both delivery MP4s contain video and audio tracks. No new Windows package was made.
