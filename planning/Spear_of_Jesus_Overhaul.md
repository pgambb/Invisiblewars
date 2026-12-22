# Spear of Jesus - Heaven's Judgment - local implementation

Implementation authorized after the shared combat UI and traveling roll review. Local core work and verification are documented in [Legendary Ability Review](Legendary_Ability_Review.md); final presentation polish remains open.

## Latest direct requirements (take precedence over the pasted preservation wording)

- Convert the treasure to a **one-use consumable**.
- Grant **+2 to the hero's next attack**, together with its protection-bypass effect. Do not silently turn this into a per-hit or per-target damage multiplier.
- Make activation and impact feel legendary. Peter reported that using it as the Archaeologist against the boss temporarily removed 10 Faith and appeared to do little. Reproduce and explain that current Faith reservation/return behavior before replacing it; the supplied brief calls for no additional Faith charge or extra trivia question.
- Support all five heroes, chapter bosses and formation encounters, multi-hit/area interactions, failed answers, save/reload and unexpected combat termination. Specify consumption and charge expiry once, with no duplicated damage or rewards.
- The pasted brief's instruction to preserve existing consumption timing is superseded by the explicit one-use request. Its instruction against additional multipliers remains; the explicit +2 next-attack bonus is the requested exception to unchanged attack values.

Cinematic direction: a historically grounded Roman spear appears above the hero, layered storm clouds and darkened battlefield (readable UI), three distinct branching lightning strikes, a subtle quarter-second cross silhouette in the final strike, persistent charged spear during attack selection and trivia, physical launch through the target and offscreen, spectral protection shattering, and complete weather/music restoration. Respect reduced effects, avoid graphic injury and rapid flashing. See the full timing, audio and MP4 verification matrix below.

## Full user brief

I'd call the animation The Spear of Jesus — Heaven's Judgment.

The inspiration comes from John 19:34 (KJV).
But one of the soldiers with a spear pierced his side, and forthwith came there out blood and water.

I'd incorporate a subtle reference to the darkness surrounding the crucifixion into the environmental effects.
Cinematic sequence
Scene 1 — The Summoning
0.00–0.80 seconds
- The hero extends an open hand toward Heaven.
- Golden particles begin rising from beneath the hero.
- A magnificent ancient Roman spear materializes horizontally above their head.
- The spear slowly rotates, revealing its intricate details.
- The battlefield music fades into an ominous silence.
- A deep, distant thunderclap sounds.
Scene 2 — Darkness Falls
0.80–1.80 seconds
- The sunlight rapidly diminishes.
- Massive charcoal storm clouds roll across the sky.
- The battlefield becomes bathed in dark blue and purple atmospheric lighting.
- Strong winds whip through the hero's clothing.
- Dust and debris begin spiraling upward.
- The spear becomes the brightest object on the battlefield.
Scene 3 — The Charging
1.80–3.00 seconds

Three enormous lightning bolts strike the suspended spear.

First strike: The spear begins glowing white.

Second strike: Electrical arcs crawl along the shaft and spearhead.

Third strike: A brilliant golden-white shockwave erupts outward.

The surrounding clouds illuminate with each strike. The spear vibrates violently as it accumulates supernatural energy.
Scene 4 — The Release
3.00–3.35 seconds

Everything suddenly becomes silent.

The spear stops rotating.

It slowly pivots toward the selected enemy.

A thin beam of golden light establishes the trajectory.

The hero thrusts their hand forward.
Scene 5 — Divine Penetration
3.35–3.75 seconds

The spear launches with tremendous velocity.
- A brilliant white and gold beam follows its trajectory.
- Electrical arcs spiral around the projectile.
- A circular pressure wave erupts from its point of departure.
- Enemy magical barriers visibly fracture.
- A spectral representation of the enemy's armor shatters.
- The spear passes completely through the enemy.
- It continues beyond the battlefield, disappearing offscreen.
For a fraction of a second, the enemy becomes a dark silhouette against the brilliant light.
Scene 6 — Aftermath
3.75–4.75 seconds
- A delayed thunderous explosion sounds.
- The enemy staggers.
- Golden particles drift downward.
- The storm clouds separate.
- Shafts of sunlight return to the battlefield.
- Normal environmental lighting and music resume.
The words ALL DEFENSES PIERCED briefly appear above the enemy.
Codex Prompt — Spear of Jesus Cinematic Overhaul
Implement a cinematic treasure activation and attack animation for the existing Spear of Jesus item in Invisible Wars.

This is a legendary biblical relic that allows the hero's next qualifying attack to bypass all armor and protections.

The cinematic should communicate overwhelming supernatural authority, combining atmospheric transformation, divine lightning, electrical energy and a devastating piercing projectile.

Preserve the established low-poly character designs, illustrated battlefield environments and 2.5D combat perspective.
1. Spear model
Create a dedicated, high-quality Blender model.
- Historically inspired Roman spear.
- Long, dark weathered wooden shaft.
- Large forged iron leaf-shaped spearhead.
- Leather grip wrapping.
- Weathered bronze fittings.
- Subtle metallic imperfections.
- Restrained golden illumination when activated.
- Approximately 1.4 times the height of a standard hero.
The inactive spear should appear ancient and historically grounded. Its supernatural appearance develops during activation.
2. Environmental transformation
Create a reusable cinematic weather controller compatible with the existing battlefield rendering architecture.

Support:
- Animated storm cloud overlays.
- Progressive battlefield darkening.
- Temporary directional lighting changes.
- Lightning illumination.
- Wind-driven dust and debris.
- Atmospheric color grading.
- Volumetric-looking shafts of light.
- Restoration of the original battlefield environment.
Because our battlefields use illustrated backgrounds, implement appropriately masked and layered atmospheric effects that preserve the illusion of environmental depth.

Do not simply place a translucent black rectangle over the entire screen.

Keep combat UI independent of environmental lighting.
3. Lightning implementation
Create procedurally branching lightning bolts originating from the storm clouds and terminating precisely at the spear.

Each strike must have a unique branching pattern.
Strike	Visual intensity	Result
First	Moderate	Illuminates spearhead
Second	Strong	Electrifies entire shaft
Third	Extreme	Fully charges relic
Include secondary electrical branches, residual arcs, localized illumination and synchronized thunder.

After the final strike, maintain electrical energy traveling continuously across the spear until released.

Avoid excessive rapid flashing and respect reduced-effects settings.
4. Activation and attack timing
The item enhances the next qualifying attack. Preserve that mechanic.
When the treasure is activated
- Summon the spear above the hero.
- Darken the battlefield.
- Introduce storm clouds.
- Execute the three lightning strikes.
- Establish a persistent charged state.
- Return control to the player.
While awaiting the next attack
- Keep the spear suspended above the hero.
- Maintain a restrained electrical aura.
- Slowly oscillate the spear vertically.
- Allow occasional electrical arcs.
- Maintain subdued storm lighting.
- Preserve question readability.
- Do not repeatedly replay the summoning sequence.
The spear must remain charged while the player selects an attack and answers the trivia question.
Upon successful attack resolution
- Align the spear with the selected enemy.
- Execute the release and penetration sequence.
- Synchronize the existing attack damage with impact.
- Restore the battlefield after resolution.
Upon an incorrect answer
Follow the existing item's consumption and failure rules. If the charge is consumed, have its electrical energy dissipate and the spear dissolve into fading golden particles. If retained, preserve its charged state.
5. Projectile and impact effects
Implement a high-velocity three-dimensional spear projectile with:
- White-hot central energy trail.
- Golden outer beam.
- Spiraling electrical arcs.
- Expanding pressure rings.
- Brief, controlled camera shake.
- Directional motion streaks.
- Synchronized impact sound.
- Brief impact hit stop.
The spear must travel physically from above the hero, through the target's center and continue beyond the visible battlefield.

Do not stop the projectile at the enemy or leave it embedded in the character.

Create a temporary spectral shield-shattering effect when penetrating defensive protections.

Avoid blood and graphic injury.
6. Gameplay preservation
- Preserve the existing treasure's damage and protection-bypass rules.
- Do not introduce additional damage multipliers.
- Do not permanently destroy equipment or defensive abilities.
- Do not consume additional Faith.
- Do not introduce additional trivia questions.
- Preserve existing treasure consumption timing.
- Ensure the visual projectile cannot accidentally damage unrelated enemies along its trajectory.
- Support all five hero classes.
- Respect existing multi-target and multi-hit ability interactions.
- Ensure damage, death, status resolution and rewards are processed exactly once.
7. Audio design
Layer the following sounds:
- Deep atmospheric rumbling.
- Rising supernatural wind.
- Distant thunder.
- Three distinct lightning impacts.
- Sustained electrical crackling.
- A restrained celestial choir during charging.
- A brief moment of silence immediately before launch.
- A powerful piercing sonic boom.
- Delayed rolling thunder.
- Gentle returning battlefield ambience.
8. Verification
Provide MP4 demonstrations of:
- Activation during daylight.
- Activation during nighttime.
- Persistent charging while answering a question.
- Successful penetration against an armored enemy.
- Penetration against an enemy protected by magical shields.
- Incorrect answer resolution.
- Activation during a four-enemy encounter.
- Environmental restoration following victory.
Ensure that temporary weather, lighting, audio, particles and camera effects are properly restored if combat ends unexpectedly.
One final artistic touch I'd absolutely include: During the third lightning strike, have the lightning briefly form the silhouette of a cross behind the suspended spear.

It should appear through the natural branching of the lightning for perhaps a quarter of a second. Subtle enough that players might wonder whether they actually saw it.

That would give this particular relic a very memorable identity.
