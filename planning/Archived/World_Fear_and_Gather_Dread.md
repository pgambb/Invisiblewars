# World Fear, prayer, altar defense and Gather Dread

Design review only. The requested direction, trial numbers and open choices are separated below. No change to game rules or builds. The attached Demonic Convergence brief is preserved in full at the end.

## Existing behavior to account for

- FieldActions.cs gives up to 2 Faith for Prayer Time. The action advances time and can be interrupted by patrols. BoardRun.cs adds World Fear as hours pass. Its damage and other event gains have separate paths.
- BoardEffects.cs grants up to 4 Faith per square while an altar stands, without subtracting World Fear. Several World Fear effects are suppressed. Suppressing effects and preventing accumulation are separate rules.
- BoardRun.cs targets unoccupied standing altars during patrol movement. Check Eden wandering, ordinary patrols and Moses chariots separately. Keep the current build stages and interruption rules unless deliberately changed.
- The existing GatherDread identifier and charging guard behavior in TriviaBattle, EnemySpecialResolution and BoardPrototypeController are not a turn-consuming tabletop transfer. Avoid double charging, passive regeneration or free guard from the old effect.
- In the observed Eden defeat, the Fallen Angel used Splintering Blow three times and Hail of Stones twice. Those attacks cost 12 Fear in total. At 34–41 World Fear during the logged turns, direct borrowing covered them while personal Fear stayed at 16. Even without borrowing, the opening pool alone could have paid for all five.

## Requested direction

- [ ] Prayer prevents Fear growth for that turn. Deduct the actual Faith regained from World Fear. Church Prayer doubles the ordinary Faith return. Keep church prayer distinct from the four-question rest quiz.
- [ ] On completion, the altar takes up to 4 World Fear and gives it to the hero as Faith. Continue converting while standing, including when Fear starts rising again after reaching zero. Patrols actively hunt the altar.
- [ ] Once only the boss remains, the boss moves toward the altar to attack it unless the hero engages the boss first.
- [ ] Replace free access to World Fear with a deliberate, zero-Fear boss action. The boss spends its attack turn gathering, deals no damage and cannot gather at full personal Fear. The lower its reserves, the more likely it is to try. Ordinary enemies rely on personal reserves and earned recovery.
- [ ] Give all compatible bosses the reusable animation below. The defining visual is many small dark-purple balls drawn into the body. Never form one large floating sphere.

## Recommended first rules to test

**Prayer.** Keep the one-hour action and patrol movement. Award up to 2 Faith in the field or 4 at church, capped by usable capacity. Subtract exactly the amount restored from World Fear, stopping at zero. Still restore Faith if the pool is empty. For example, 1 missing Faith means only 1 Fear removed. At full Faith allow prayer to prevent growth for one turn, with no direct subtraction. End protection before any encounter triggered by the patrol. An interruption cancels the recovery and subtraction. Test whether a time-only action at full Faith encourages stalling. Never extend the effect to ordinary rest or fasting.

**Altar.** Replace the free per-square award. Test a single budget of 4 on completion and up to 4 per subsequent board turn, independent of movement distance. Drain existing Fear first and intercept newly generated Fear with any remaining budget. Consume that budget once across all gains, even after the pool crosses zero. At full Faith still remove Fear, discard excess Faith and never bank it. Example: with 1 World Fear, 2 missing Faith and 3 Fear generated this turn, end with zero World Fear and 2 Faith restored. Apply prayer prevention before the altar so prevented Fear creates no Faith. Track actual amounts separately. Initially retain existing suppression of World Fear effects. Compare removing blanket suppression if the combined benefits make the altar compulsory. Pause board ticks in battle and stop transfers immediately on destruction.

**Boss pursuit.** Only start with a reachable standing altar, no live non-boss hostiles anywhere on the board and no active encounter. Count stationary enemies as well as patrols. Show an intent cue, route and turns to arrival. Move one legal edge per enemy movement phase. Give the player one response turn before destruction. Interception or initiating combat takes priority over the strike. Lock the boss to the encounter and pause pursuit. On destruction restore normal boss routing. Preserve one boss identity, victory trigger and chapter exit even away from its original space. Test blocked paths, occupied altars, new spawns, failed engagements, save/reload, rebuilds and bosses tied to scripted scenes. Never allow walking past an absent boss to skip the chapter.

**Gather Dread.** Transfer only what the boss actually receives. Require at least one offensive turn between attempts, including after denial. Never draw from an empty world pool or charge a full boss. No attack, damage, on-hit status, free guard or second automatic transfer during the action. Award ordinary tier Faith on correct resistance as a trial. An interruption or successful Scriptural Rebuke cancels the transfer. Keep zero transfer distinct from spending Fear on an attack.

| Correct difficulty | Share of maximum draw | Eden example with draw cap 4 |
| --- | ---: | ---: |
| Easy | 100% | 4 |
| Medium | 50% | 2 |
| Hard | 25% | 1 |
| Very Hard | 0% | 0 |
| Wrong or timeout, proposed | 100% | 4 |

Calculate the share of the draw cap first, round halves up, then limit by World Fear and missing personal capacity. Decide whether Easy needs an extra incentive if a correct answer and a miss have identical transfer and Faith rewards. Candidate: correct Easy prevents one point of transfer or earns 1 Faith. Keep the original table for the first comparison.

Trial values only. Draw caps 4/6/8/10/12 for levels 1–3/4–6/7–9/10–12/13–15. Try gathering at 0% above 75% reserves, 10% above half through 75%, 25% above a quarter through half, 50% above zero through a quarter, and 75% at empty. Roll once per eligible boss turn. For Eden compare 6 starting personal Fear, 8 capacity, 40% offensive special chance, one ordinary attack between specials, a two-turn same-move cooldown and +1 personal Fear on failed ordinary defense. Do not count losing a resistance question as a second recharge. Review Hail of Stones separately.

## Class ideas for later review only

| Hero | Candidate | Function and limit |
| --- | --- | --- |
| Minister | Intercession | A field prayer can remove up to 2 extra World Fear even at full Faith, once per day. |
| Minister | Consecrate | Spend Faith when building an altar to withstand its first destruction attempt. One extra turn, no permanent immunity. |
| Scholar | Discern the Signs | Reveal the boss’s remaining personal Fear, next eligible draw and projected amount. No change to the roll. |
| Scholar | Scriptural Rebuke | Let the existing interrupt break a gathering channel. Pay the normal cost and show fractured energy only on success. Avoid a second interrupt roll. |

Other future options include World Fear reductions from consecrating locations, completing optional objectives and consuming special treasures. Compare these with prayer before adding overlapping rewards.

## Construct and animation checklist

1. [ ] Inspect actual Blender files, rigs, Unity runtime representation, renderer, animation controller and reduced-motion settings. Verify whether the runtime uses baked frames and where anchors can attach. Do not assume live bones. Preserve the current art and equipment.
2. [ ] Build a selectable, repeatable visual-only Construct demo first. Follow the attached five phases and controls. Make the small dark-purple balls the principal moving elements, with tapered trails following each ball. Stagger launches and vary depth. Keep the hands, shoulders and chest readable. Use a sustained hold for untimed questions, pause with menus and track the real adjusted timer. Disable vibration and soften flashes in reduced motion.
3. [ ] Separate attack release from recharge. For Gather Dread, show only the transferred amount being absorbed, with rejected energy fading. Very Hard denial gives embers, a successful interrupt fractures the streams, and combat exit clears everything. Reserve the attack follow-through in the brief for actual attacks. A player must never take a surprise attack after a recharge.
4. [ ] Check day/night, every compatible boss, long holds, repeated resets, time extensions, interruptions and UI readability. Verify no changes to combat RNG, resources, question timers or saves from the visual demo.
5. [ ] In separate rules trials compare current behavior, no shared access, action-only recharge at current capacity and action-only recharge with reduced reserves and special limits. Include the observed Eden fight and actual chapter loadouts. Log turn-by-turn pool changes, prevented growth, altar losses, interrupted draws, attack streaks, survival, question count and time spent unable to act.

## Original animation brief


INVISIBLE WARS — DEMONIC CONVERGENCE ANIMATION

Create an original cinematic demonic power-gathering
animation for our existing enemy models using Blender
and Unity.

The visual concept is a supernatural gravitational
force drawing energy from the surrounding environment
into the enemy's body.

The effect should feel powerful, threatening and
increasingly unstable.

Do not create a large floating energy sphere.

Inspect our existing Blender assets, enemy rigs,
Unity rendering pipeline and animation controller
before implementing this effect.

PHASE 1 — INVOCATION

Duration: approximately 0.6 seconds.

- Enemy widens his stance slightly.
- Both arms rise outward and upward.
- Fingers spread as though drawing invisible power.
- Head tilts upward.
- Chest expands.
- Eyes begin glowing violet.
- The enemy assumes a sustained summoning pose.

Maintain the existing character's proportions,
equipment and visual identity.

PHASE 2 — CONTINUOUS ENERGY GATHERING

This animation must loop indefinitely while the
player is answering a trivia question.

Create multiple layers of supernatural energy.

Layer 1 — Gravitational energy streams

- Create 12–20 individual energy ribbons.
- Spawn them at randomized positions surrounding
  the enemy.
- Use curved paths that terminate inside the
  enemy's chest, shoulders and hands.
- Streams should originate at varying distances
  and elevations.
- Accelerate each stream as it approaches the body.
- Introduce subtle curling and turbulence.
- Taper the ribbons at their outer ends.
- Randomize lifetime, thickness and brightness.
- Continuously replenish streams throughout
  the charging phase.

The energy must visibly travel INWARD.

Layer 2 — Atmospheric particles

- Small glowing purple particles are drawn toward
  the enemy.
- Particles follow a combination of inward radial
  movement and spiral motion.
- Particles accelerate as they approach the enemy.
- Use short fading trails to communicate speed.

Layer 3 — Demonic aura

- Dark violet flames rise around the enemy.
- Black and purple smoke gathers around the feet.
- Intermittent purple electrical arcs travel
  between the hands, shoulders and torso.
- Apply a subtle pulsing violet rim light.

Layer 4 — Environmental disturbance

- Small stones and debris rise from the ground.
- Dust spirals inward.
- Use subtle gravitational distortion where
  supported by our existing rendering pipeline.

Keep the effect localized to the enemy's side
of the battlefield.

PHASE 3 — TIMER INTENSIFICATION

Drive the visual intensity using the actual
remaining question time.

100–66% remaining:
Slow energy streams and intermittent particles.

66–33% remaining:
Increase stream velocity, brightness and density.

33–10% remaining:
Increase lightning frequency, turbulence and
particle acceleration.

Final 10%:
Maximum intensity, rapid convergence and a
subtle camera vibration.

Support modified question timers, including
enemy abilities that shorten the timer and
treasure cards that extend it.

PHASE 4 — ENERGY CONVERGENCE

When the question resolves, immediately stop
creating new energy streams.

Over approximately 0.4 seconds:

- Existing energy ribbons stretch toward the enemy.
- All particles rapidly accelerate inward.
- The aura contracts against the enemy's body.
- Purple lightning converges on the chest.
- The enemy closes both fists.
- A brief violet-white flash occurs within
  the enemy's silhouette.

The visual should resemble a gravitational
collapse into the enemy.

PHASE 5 — RESOLUTION

Support separate resolution animations.

SUCCESSFUL ENEMY ATTACK:
The enemy channels the gathered energy into
the existing attack animation.

SUCCESSFUL PLAYER DEFENSE:
The gathered energy collapses inward and
dissipates into fading purple embers.

SUCCESSFUL INTERRUPTION OR SCRIPTURAL REBUKE:
The energy streams fracture, lose their connection
to the enemy and disperse in different directions.

ENEMY DEFEATED OR COMBAT CANCELED:
Immediately clean up all active effects and
restore the environment.

TECHNICAL IMPLEMENTATION

Use Blender for:

- Character skeletal animation.
- Invocation pose.
- Seamless channeling loop.
- Absorption and release movements.
- Reusable energy ribbon meshes where appropriate.

Use Unity for:

- Runtime particle systems.
- Dynamic energy ribbons.
- Emissive materials.
- Real-time timer synchronization.
- Lightning effects.
- Effect intensity.
- Question resolution transitions.

Do not depend on Blender particle simulations
surviving an FBX export.

Create reusable animation states:

DemonicCharge_Start
DemonicCharge_Loop
DemonicCharge_Absorb
DemonicCharge_Release
DemonicCharge_Interrupted

Create a reusable Unity effect controller that
can attach to multiple compatible enemy models.

Provide configurable parameters for:

- Energy color
- Stream count
- Gathering radius
- Stream velocity
- Turbulence
- Particle density
- Lightning frequency
- Maximum intensity
- Absorption duration

VISUAL PALETTE

Deep shadow:      #160820
Dark purple:      #370A59
Primary violet:   #7828CC
Bright energy:    #B45CFF
Energy core:      #E9C7FF

The aesthetic should complement our existing
stylized low-poly RPG characters.

The effects should remain readable against
both bright daytime and dark nighttime maps.

Ensure the charging effect remains visible while
the trivia question is displayed.

Keep the question text and answer buttons
unobstructed.

Implement this initially as a selectable,
repeatable demonstration in The Construct.

Provide controls to simulate:

- Start charging
- Hold indefinitely
- Adjust timer intensity
- Absorb energy
- Release attack
- Interrupt charge
- Reset demonstration

Preserve all existing combat calculations,
damage, Faith, Fear and question behavior.

This is a visual presentation enhancement.
