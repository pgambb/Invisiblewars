# Cleave revision brief - 23 December 2026

Replaces the crescent presentation direction; existing Cleave gameplay is unchanged.

Rework the existing Future Knight Cleave animation and visual effects
in Invisible Wars.

The current animation produces a large translucent turquoise crescent
and a thin diagonal line. Remove both of these existing effects and
replace them with a cinematic, high-velocity sword strike that appears
to physically cut through the air.

Preserve all existing combat mechanics, damage calculations, Faith
costs, targeting rules and adjacent enemy selection.

This is a visual and animation overhaul only.

ARTISTIC DIRECTION

Cleave should communicate supernatural physical strength, tremendous
speed and divine power.

The Future Knight swings his illuminated sword with enough force
to leave a temporary rupture in the air that passes through both
affected enemies.

The entire attack must read as ONE devastating sword swing.

ANIMATION SEQUENCE

PHASE 1 — APPROACH
Duration 0.20 seconds

- The Knight lowers his center of gravity.
- Leans forward and explosively advances toward the primary enemy.
- His feet perform a brief running or lunging motion.
- His scarf trails behind him from the acceleration.
- Generate a subtle dust displacement at his starting position.
- Stop within appropriate melee striking distance.
- Avoid overlapping the enemy model.

PHASE 2 — ANTICIPATION
Duration 0.25 seconds

- Plant the forward foot firmly.
- Bend both knees.
- Rotate the hips, torso and shoulders backward.
- Draw the sword behind and slightly below his body.
- Bring the shield inward toward his chest.
- Increase the sword's emissive intensity.
- Small white and pale cyan particles gather along the blade.
- Slightly darken the battlefield by approximately 15-20 percent.

The player should clearly see that the Knight is preparing to
deliver an exceptionally powerful attack.

PHASE 3 — THE CLEAVE
Duration 0.08-0.12 seconds

- Explosively rotate the hips and shoulders.
- Transfer weight from the rear foot to the forward foot.
- Extend the sword arm through a wide, powerful diagonal swing.
- Follow through completely with the weapon.
- The shield arm counterbalances the rotation.
- The scarf reacts violently to the sudden movement.

Generate a brilliant white sword trail directly from the moving
blade using its actual base and tip positions.

The sword trail must follow the physical movement of the weapon.

PHASE 4 — SPATIAL RUPTURE

At the moment of maximum sword velocity, create a single brilliant
incision through the air.

The incision should extend from the sword's trajectory through
the torso centers of BOTH affected enemies and continue slightly
beyond the final target.

Calculate the effect dynamically using the actual battlefield
positions of the selected enemies.

The effect must adapt to different enemy formations, including
vertically and diagonally staggered enemies.

Visual appearance:

- Extremely bright white central core.
- Thin pale cyan inner glow.
- Soft golden-white outer bloom.
- Sharply tapered endpoints.
- Subtle irregularities along the edges.
- A narrow spatial distortion on either side of the incision.
- Small streaks of light escaping perpendicular to the cut.
- Brief localized refraction resembling the air separating.

The central incision should be approximately 4-8 pixels thick
at 1080p with a substantially wider soft glow.

It should resemble a razor-thin tear in reality.

Do not generate a large transparent crescent.
Do not generate a traveling projectile.
Do not generate a rotating energy disc.
Do not generate a simple untextured line renderer.
Do not generate multiple independent sword swings.

Use a custom tapered mesh, animated material, additive particles
and localized distortion where supported by the existing Unity
rendering pipeline.

PHASE 5 — IMPACT FREEZE
Duration 0.08-0.12 seconds

At the exact moment the incision crosses both targets:

- Briefly freeze the attacking Knight and affected enemies.
- Hold the Knight in his extended finishing pose.
- Maintain the brilliant incision across the battlefield.
- Generate a concentrated white impact flash on each target.
- Apply a short, subtle directional camera impulse.
- Keep the UI stable and readable.

Use an animation-local hit-stop system that does not interfere
with trivia timers, combat logic or existing game state.

PHASE 6 — DELAYED IMPACT
Duration 0.25-0.35 seconds

Release the impact freeze.

Both struck enemies should react nearly simultaneously.

- Their torsos snap backward.
- Their arms and weapons are displaced by the force.
- Their feet slide backward a short distance.
- Generate dust beneath their feet.
- Emit sharp white and gold impact particles.
- Display damage numbers synchronized with the reaction.
- Restore surviving enemies to their correct formation positions.

The spatial incision briefly expands outward, fractures into
small luminous fragments and dissolves into the surrounding air.

The residual glowing scar should remain visible slightly longer
than the initial impact.

Only enemies actually affected by Cleave should react or display
impact effects.

PHASE 7 — RECOVERY
Duration 0.40-0.50 seconds

- The Knight holds his extended finishing pose briefly.
- His sword gradually returns to its normal emissive intensity.
- His scarf settles naturally.
- Battlefield lighting returns to normal.
- He pushes backward into a short retreat to his original position.
- Restore his normal combat idle stance.

SOUND DESIGN

Layer the following sounds:

- Heavy armored foot plant.
- Brief rising metallic resonance during anticipation.
- Extremely fast, sharp sword whistle.
- Loud cracking sound resembling air being split.
- Deep, short bass impact.
- Fading crystalline resonance as the incision disappears.

TECHNICAL REQUIREMENTS

Inspect the existing character animation architecture before
implementing the changes.

If the character uses Blender-rendered sprite animations, create
the required body poses in Blender and regenerate the animation
frames. Implement the spatial rupture and impact effects
independently in Unity.

If the character uses a runtime skeletal rig, animate the actual
bones and weapon attachment points.

Do not attempt to simulate the entire attack by translating or
rotating a static character image.

Ensure all effects render correctly with the existing 2.5D
battlefield, depth sorting, different enemy formations and
supported screen resolutions.

Do not change the existing combat rules.

Target total animation duration of approximately 1.5-1.8 seconds.

Provide a test recording showing the completed Cleave against
two adjacent enemies in a four-enemy formation.