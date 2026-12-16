# Combat status and Fear visuals

> **Current planning status.** The combat Faith meter, skill cost and balance previews, and status callouts are implemented. Playtest readability with a new player. The False Prophet’s Shaken siphon and the archer reticle, pinning web, Critical Shot tracer and clock deduction are in the Wilderness trial build. Check whether a player can identify the Faith loss and enemy Fear gain with sound muted. Other shared Fear effects remain open. [Outstanding work](README.md)

This plan describes the enemy's telegraph and the hero's active status display. Use the existing battle layout, portraits, and sprite art. Color, icons, and labels should agree so the player can read the effect during a timed question.

## Enemy Fear telegraphs

| Effect readied | Aura | Matching cue |
| --- | --- | --- |
| Deals extra or ongoing HP damage on a miss | Red | Blade or flame icon and the damage or status label. Includes poison and burn applications. |
| Heals the enemy | Green | Healing-cross icon and the HP it can recover. |
| Shields the enemy or blocks part of a hit | Blue | Shield icon and the maximum HP it can block. |
| Changes time | Black with a pale edge | Clock icon with a signed value. Use **+** for added time and **-** for a timer cut. The edge keeps the effect visible against dark artwork. |
| Disrupts questions, answers, or abilities | Violet | Use the matching icon and label for difficulty locks or shifts, shuffled choices, extra distractors, and Faith skill locks. |
| Changes Faith or world Fear | Amber | Use the relevant resource icon and amount for Faith loss, reduced Faith rewards, or added world Fear. |
| Sets up damage without dealing it immediately | Red with an oil-drop icon for Pitch Mark | Label it **Pitch Mark** and show that it increases a later fire hit. The hero's existing pitch status has its own darker oil visual. |

Use an aura and a distinct label for a single effect category. A move with multiple categories uses a blended aura and one orbiting orb for each distinct category. For example, a move that shields and deals damage has a **purple aura**, with one blue orb and one red orb circling the enemy. Each orb should look roughly softball-sized relative to the model. Multiple effects in one category use a single orb and list their effects in the telegraph. Keep orbiting effects behind the trivia interface and clear them when the move resolves, is interrupted, is captured, or the battle ends. Keep the existing ready sound. For reduced motion, hold the orbs at fixed points around the enemy.

## Hero status bar

Place a compact status row next to the hero's HP and Faith in combat. Show each active effect as an icon with a readable label. Show multiple statuses together and pin ongoing harmful effects first. Show active one-question penalties for as long as their rules apply. Repeat a board-persistent status such as Pitch Mark on the board HUD while it is active. The existing Burning douse hint moves into the row so it remains visible during a question.

| Active status | Status row | Hero model cue |
| --- | --- | --- |
| Burning | Flame, **Burning**, and the minimum correct-answer tier needed to douse it | Small orange flames and embers near the hero's feet or shoulders. Dousing ends the fire with a short steam cue. |
| Poisoned | Green droplet, **Poisoned**, and **+1 HP on a miss** | Faint green cloud drifting around the lower body. |
| Pitch Marked | Dark oil drop, **Pitch Marked**, and **next fire hit +1 HP** | Dark sheen with occasional oil drips. Keep the sprite readable and clear the drips when the mark is consumed or removed. |
| Faith ability locked or shield pinned | Lock and the affected skill name, or **Shield pinned** | Brief violet seal on application. Keep the persistent indicator on the relevant button or status row. |
| Difficulty or answer disruption | Lock or shuffled-choice icon and the active rule | Use a brief violet pulse at application. Keep the continuing cue beside the affected question controls. |
| Shortened timer | Clock and the seconds removed | Show the reduced timer value on the question screen. The model needs only a brief cue when the effect lands. |
| Protection active | Blue shield and the effect name, such as **Hedge ready** | Brief blue ward on activation and a flash when it absorbs a hit. Display sustained protection while active. |

Show a quiet model cue for ongoing effects and a short cue for application or removal. If Burning, Poisoned, and Pitch Marked overlap, all three labels stay visible and their particles use different areas around the sprite. Keep movement subtle during reading and use fixed icons and tint when reduced motion is enabled. Status icons update when a status applies, expires, is prevented, is cured, or clears at the end of a battle or board. These visuals follow the existing game rules for duration and removal.

## Board boons and banes

Every board effect has a visible cue when it starts, a readable icon and label while it matters, and a short cue when it ends or is replaced. Keep effects around the hero, the affected tile, or the relevant path. Leave route names, enemies, the die and controls readable. Existing map hazards and board-persistent combat statuses can use the same presentation. Reduced motion uses static tints, symbols and labels in place of moving particles or flashes.

| Board effect | Animation and feedback |
| --- | --- |
| Manna | White flakes of manna fall like gentle snow. A few gather briefly around the hero after each qualifying step. Group the actual HP regained into one green recovery total when movement ends. |
| Widow’s Barrel of Meal | Soft gold motes rise from the hero's footsteps like flour stirred from the ground. A green HP cue confirms recovery. |
| Widow’s Cruse of Oil | An amber drop falls and leaves a small ring of light at the hero's feet. The Faith icon pulses as recovery is earned. |
| Traveler’s Prayer Cloth | A cloth icon sways gently and its stitch marks show progress. The cloth gives a brief warm glow when the step threshold grants HP. |
| Slowed | A shadow crosses the die. When the penalty triggers, show both dice and highlight the lower result. Keep a slowdown icon while the bane is active. See the [hold-and-release proposal](Archived/Dice_and_Fear_Proposals.md). |
| Fear | As a passed enemy intercepts the hero, pulse its tile in red-violet and briefly frame it with an encounter marker. |
| Poison Cloud | A low green cloud clings to the route around the hero. At each six-space trigger, puff outward and show the HP loss and Poisoned icon. |
| Doubt | Keep a faint violet ripple near the hero. At each six-space trigger, a small amber spark fades from the Faith icon and the HUD shows the loss. |
| Ashfall | Drift ash near the hero and apply a short grey-edged clock cue as the shortened first question starts. |
| Tangled Trails | Low brambles edge the search area. The search panel shows the smaller d4 and the actual voucher increase. |
| Falling fire or a lingering curse | For a future fire event, mark the affected tile with an ember ring before the flare. For a curse, pulse a violet symbol beside the hero and keep its label visible until it clears. |
| Pitch Mark from combat | Show a dark drip on the hero's map token and retain the oil-drop status icon. Use a short fade when the mark clears. |
| Elijah’s Mantle blocks board Fear | A brief sweep of cloth and light pushes back the incoming cue. The active boon and its animation stay in place. |

The board HUD should name any replaced boon and the newly applied Fear effect. Fade the boon as the Fear cue appears, then keep the incoming icon until the effect is resolved or removed. Tell the player when a ward prevents a Fear effect. For new board effects, include the animation, HUD cue and reduced-motion form in the same implementation pass. The [Environmental Fear playtest](Invisible_Wars_Plan.md#environmental-fear-future-proposal) uses first-pass particles and status labels. The table above also describes more specific cues to refine during playtesting.

## Playtest follow-up for the combat HUD

The playtester had trouble understanding how Faith pays for skills. Active status effects already appear beneath the character, but they are easy to miss.

Implemented and checked in Unity Play Mode:

- The hero card displays separate HP and Faith bars with current and maximum values. The Faith meter uses the battle's effective capacity, including reservations.
- Combat ability details show cost and current Faith before selection. A ready skill keeps its cost on the button. A signed change beside the hero's name shows the deduction or gain.
- A backed status panel names newly applied effects. Timed locks show their remaining questions. Clearing the last effect hides the panel.

For a future playtest, ask the player to identify their active status and predict how much Faith a skill will leave before selecting it.


## Overhead defense animations (planned)

Choose the defense pose by the incoming move's direction. Raining Arrows (Bowman) and Falling Debris (Scaffold Wrecker and the Genesis boss pool) already descend onto the hero in BattleStage.AnimateHazard. Use the poses when a defense plays against either move. Keep the existing damage, interruption and dodge rules. Ordinary bow shots travel toward the hero and use the forward defense. Egypt's arrow volley is a separate board encounter that can reuse this staging. Rock Rain is a future candidate if implemented as falling projectiles.

| Hero | Pose and impact |
| --- | --- |
| Future Knight | Drop to one knee and raise the shield horizontally over the helmet. The first arrow or rock should strike its upper face. |
| Scholar | Keep the current dodge. Let the projectiles land where the Scholar was standing. |
| Minister | Pray with visible mouth movement. Form the existing light kite shield overhead, face up, with space between the shield and the Minister. |
| Archaeologist | Raise a low hill on a canvas layer behind the hero at the same screen position. Start with the hero visible in front. Turn toward the hill, dive into cover, then mask the hero behind the crest. Draw impacts in front of the hill and reveal the hero when the barrage ends. |
| Prodigal Son | Bring the shield ally in behind the Son. The ally stands tall and holds his shield face up. Draw the Son in front as he ducks beneath it. Land impacts on the shield above both heads. |

Time the pose to reach cover before the first impact and hold it through the final projectile.


### Overhead Fear proposals for playtesting

These numbers are proposals. Reserve supernatural weather for thematically appropriate fallen angels. Show the incoming attack before the player commits to Attack or Defend.

**Lightning Storm.** Suggested cost 5 Fear. Several bolts strike the ground around the hero, resolving as one 3-damage attack with one stun roll. Resolve defenses, armor and temporary HP first. Roll only if this attack removed actual HP. Start at 25% at enemy level 1, add 3 percentage points per level, cap at 60%. A successful Prodigal Son shield assist, Scholar dodge, Minister light shield or Archaeologist dive into cover prevents stun even with damage spillover. The Future Knight can still roll for stun if damage penetrates his overhead block. Show blue-white arcs on the hero and the exact unavailable tier until cleansed or the next question resolves, including a timeout. Suggested lower rank locks Very Hard only. An elite version could lock Hard and Very Hard together. Preserve Easy and Medium, suppress immediate reapplication, and avoid queuing a Fear with an impossible difficulty counter while the lock is active.

**Chilling Rain.** Suggested cost 3 Fear. Deal zero damage. Apply a frosty aura and run the next question timer at 1.20 times normal speed. A successful Defend prevents application. A targeted cleanse before question selection restores normal speed. Apply the strongest timer-speed modifier only for the first test.

**Cleanse review.** The Prayer Cloth already opens a target picker for 4 Faith, and the Alabaster Box clears listed harmful statuses. The Brass Serpent prioritizes exposure, and Paul's Handkerchief clears up to two statuses. The Minister's direct Deliverance action currently targets environmental exposure. Proposed change for review: offer Shocked and Chilled as named choices for Deliverance and the Prayer Cloth before difficulty selection. Clear the visual and mechanical restriction together. Verify item eligibility as well as the status list when either new effect is the sole ailment.

**Other candidates.** Hail of Stones could chip away at temporary HP first and gives the Genesis angel an earth-themed attack. A falling Cargo Net at Noah's yard could prevent the hero's next close-range rush while leaving ranged actions and Defend available. An Ash Shower could suppress Faith earned on the next attack question, giving the Cinder Herald a reason to pressure a hero who stays at range. Successful overhead defense prevents each proposed secondary effect.


### Approved direction for overhead Fear and cures (pending implementation)

Build the five overhead attacks and class defense poses above. Add higher ranks where they change the player's response and charge extra Fear. Suggested first upgrades: Lightning Storm II at 7 Fear can lock both upper tiers; Chilling Rain II at 5 Fear accelerates the next timer by 30%. Keep Cargo Net and Ash Shower single-rank for the first tuning pass.

Give each cure an explicit Map or Encounter use context. Active world ailments should affect the hero on entering combat: Slowed accelerates the question timer and active poison carries into the fight. Distinguish the board source from its effect on the combatant. Proposed rule for approval: an encounter cleanse suppresses the carried effect through this fight; a map cleanse removes the world source. Do not double-apply the same ailment on battle entry or restore suppressed effects mid-fight. Audit cure availability, prices, drop rates, carrying capacity, and access before difficulty selection. If ordinary players cannot reliably carry a cure, stock affordable stackable single-target cures in the market, one for each context. Keep rare multi-status treasures valuable.


Returning to the map after a combat-only poison cure restores the hero's poisoned state immediately if the world poison source is still active. Resume the normal damage cadence; returning to the board should not itself cause an extra poison tick. A world cure used on the map removes the source.

### Enemy overhead attack cues

At difficulty selection, Raining Arrows shows the Bowman draw and release one arrow skyward at 45 degrees toward the hero, then resume idle. The later descending barrage resolves with the question. Both Bowman rigs have a dedicated Blender clip. Falling Debris uses the caster?s wind-up before the existing falling impact. Future overhead moves need a distinct caster cue when announced.


The December playtest includes Raining Arrows warning shots, overhead class defenses, Lightning Storm I/II, Chilling Rain I/II, Hail of Stones, Cargo Net and Ash Shower. Healing Herbs target one encounter condition for zero Faith. The Alabaster Box treats map conditions. World Slowed and Poison Cloud carry into fights. A battle cure leaves their map source active.

Pilgrim's Salve removes one map condition. The market stocks it and Healing Herbs for 3 silver each.
