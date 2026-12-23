# Altar Siege

Test in The Construct by choosing Altar Siege as the opponent. The campaign uses this encounter on the connected exploration roads from Genesis through Joseph. Moses retains the chariot hunt. The wilderness race has no siege.

## Encounter

- A finished altar starts at 12 HP. Each three HP (rounded up) converts up to one World Fear into one Faith at completion and on board turns. Overflow is discarded. Repair on the altar space for one Faith and one Very Hard question, restoring three HP on success.
- The boss may send a swarm only after the two-turn grace period, once every regular enemy has fallen and no active grove remains. Waiting for the last enemy spends neither a wave nor boss Fear. It travels up to two road spaces per turn. It can be intercepted. If unattended it deals three damage per adjacent turn. Each summon costs two points of the boss's starting personal Fear, up to three summons per board. The cooldown is three turns.
- Each frog has four HP and starts at one of three Fear. One missed defensive answer adds one Fear to each surviving attacker. Each spirit independently targets the altar 60% of the time. At most one special per original target, with priority rotating by round.
- Select a living enemy by clicking its portrait or caption, or with left and right. A hit stays on that target. Defeated spirits remain visible through impact and follow-through, including assist and counter animations. Each target group rolls a d4 with +1 for each additional participant. Protect altar redirects both groups into a single hit. All-altar attacks select protection automatically. One defense question resolves the phase. The altar grants one Faith each round up to capacity. The fight pays no score, loot or silver.
- Dragon uses Crush for three physical damage. Beast uses Devour for two damage and consumes the next blessing on direct altar contact. False Prophet uses Deceive for one damage and shuffles multiple-choice answers at halfway. These tuning values are a first pass.

## Authoring and testing

Blender 4.2 runs art/blender/altar_siege.py in background mode. AltarSiege.blend contains model and pose collections. Unity uses five transparent Blender renders per actor, including the growing throat sac and animated flame. Run siege_chorus.py with NumPy for the original five-voice synthesized call. Reduced motion holds the charged pose.

AltarSiegeQA runs 500 seeds per class per accuracy, level one with starting health, zero initial Faith, Hard questions, free attacks and basic defense. Half redirect mixed attacks. No items or paid protection. These are stress tests, not measured player win rates.

| Class | Holds at 45% | Holds at 72% |
| --- | ---: | ---: |
| Future Knight | 471 | 500 |
| Scholar | 330 | 484 |
| Archaeologist | 425 | 499 |
| Minister | 303 | 469 |
| Prodigal Son | 438 | 500 |

## Related rules

Field prayer prevents the hourly increase and removes World Fear equal to Faith recovered. Church prayer is offered automatically on arrival between chapters. Tabletop enemies spend personal Fear. A chapter boss can give up a turn for Gather Dread. The hero gets a normal attack in that opening, even if they already acted this round. The attack question determines the transfer. The hero keeps their own initiative slot. Using an attack-cost item in the opening allows a full draw. Correct Easy, Medium, Hard and Very Hard answers limit transfer to 4, 2, 1 and 0 respectively. A wrong answer allows up to four. Missing capacity and available World Fear cap the actual transfer.

Legacy Genesis supplies only migrate on matching opening stats, zero score and sufficient inventory slots. Existing stacks are topped up to three and the checkpoint is marked. Full inventories remain unchanged. Review the sound in game and play the map approach before public release.


## Staying on the altar after rolling

Player report after build 75: accidentally rolling, then ending movement without leaving the altar space, hid the action needed for the final stone. `TryRoll` cleared the empty-ground eligibility flag despite no positional change. Rolling now preserves that flag and the existing field-action budget. Actual movement still updates landing eligibility and collapses an unfinished altar; rolling does not restore searches or rests already spent. Stone/Faith/question costs and patrol behavior are unchanged.

The focused regression reproduced the failure before the fix (`work/altar-stationary-reproduced.log`). Unity 6000.3.30f1 passed `InvisibleWars.TabletopCombatQA.Run` after the fix (`work/altar-stationary-fixed.log`), including Genesis, Noah and Abraham: three stones, roll without moving, end movement, place the fourth stone; leaving collapse; exhausted actions; and ineligible starting ground. No player saves or settings were changed. Local fix, not yet included in build 75.
