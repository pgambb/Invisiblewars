# Combat status and Fear visuals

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
