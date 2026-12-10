# Arcade attack timing

Each number is the hold time in milliseconds for the matching existing PNG frame, counted from _00. Impact is measured from the start of the attack, before the hit-stop. Unity presents these holds on the nearest rendered frame. The 70 ms real-time hit-stop is an additional hold at contact.

| Existing frame sequence | 00 | 01 | 02 | 03 | 04 | 05 | Impact |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| Swing (Future Warrior) | 55 | 105 | 55 | 28 | 52 | 65 | 215 ms, _03 |
| BoardScholarSwing | 55 | 105 | 40 | 90 | | | 160 ms, _02 |
| BoardArchaeologistSwing | 40 | 75 | 32 | 75 | | | 115 ms, _02 |
| BoardMinisterSwing | 65 | 145 | 50 | 95 | | | 210 ms, _02 |
| BoardBowmanAttack | 62 | 105 | 35 | 105 | 46 | 60 | Release 167 ms, _02. Impact 275 ms, during _03 |
| BoardCampInfiltratorAttack, BoardRopeCutterAttack, BoardThugAttack | 42 | 70 | 42 | 26 | 42 | 58 | 154 ms, _03 |
| BoardHewerAttack, BoardRavineAmbusherAttack, BoardScaffoldWreckerAttack, BoardWarriorAttack | 62 | 95 | 100 | 33 | 68 | 82 | 257 ms, _03 |
| BoardFalseGuideAttack, BoardFirebrandAttack, BoardOverseerAttack, BoardPitchBearerAttack, BoardProphetAttack | 60 | 90 | 68 | 36 | 58 | 68 | 218 ms, _03 |
| AngelSwing | 72 | 93 | 112 | 36 | 72 | 100 | 277 ms, _03 |
| CinderSwing | 70 | 100 | 125 | 38 | 74 | 96 | 295 ms, _03 |
| FalseWitnessSwing | 57 | 88 | 96 | 33 | 66 | 83 | 241 ms, _03 |
| BoardAbrahamDisguiseSwing | 50 | 84 | 38 | 76 | | | _02 begins at 134 ms. Used for the Borrowed Face guard. |

The combat cards use these holds directly. A slower hazard may hold the windup until 290 ms so its effect can arrive. Call Fire Down extends the Scholar's windup to a 650 ms impact, with the existing fire descent synchronized to contact. Double Strike uses two lunges, with the second windup starting 85 ms after the first contact in animation time. Both contacts freeze and emit sparks, and the resolved damage is applied at the second contact.

## Using an Animator clip

1. Put the PNGs on the Animator's sprite track using the cumulative times above. For example, the Warrior's keys start at 0, 55, 160, 215, 243, and 295 ms. End the clip at 360 ms. Use the highest convenient clip sample rate for faithful key placement.
2. Add ArcadeAttackJuice to the GameObject that receives Animator events. Assign the Animator, the transform to move, the target SpriteRenderer, and the battle camera. If the clip animates its own transform position, assign an unanimated parent as the transform to move. Enter the impact time as Windup Milliseconds.
3. Call PlayAttack. It sets the Attack trigger by default. For event-driven contact, enable Use Animator Impact Event and add OnAttackImpact at the impact on the sprite track. The On Impact UnityEvent is where gameplay damage or other callbacks can be attached.
4. The component uses unscaled time for the freeze and restores the previous time scale, Animator speed, fighter position, and material. Its white flash shader and pixel particles are separate from the source sprites.

The current combat-card presentation uses the same component and shakes the fighter-card layer so the movement is visible on the overlay. A SpriteRenderer setup shakes its assigned camera.
