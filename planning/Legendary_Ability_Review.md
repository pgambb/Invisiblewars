# Legendary ability implementation review - 22 December 2026

## Spear rules

The old treasure reserved 10 current/max Faith and bypassed Fear guards. It did not provide the broad armor/ward bypass its name suggested. The replacement consumes one inventory copy on activation, reserves no Faith, costs no offensive action, and stays ready through selection and trivia.

The next qualifying hero attack receives +2 **Strike**, not +2 damage per hit. It bypasses Guard, soak, interception, dodge and magical wards; existing critical thresholds, damage calculations, immunities and ability target sets remain. A correct answer is still required. A wrong answer consumes the charge. Healing Prayer, Fieldcraft, Fault Line, trap setup, defensive questions and automatic log releases do not consume it. Wards/equipment are bypassed, not destroyed. Companions do not inherit the bypass. Charge ends with the encounter.

Campaign saves remain board-start checkpoints: loading restarts that board attempt with its checkpoint inventory. Active combat charges are not separately serialized. No player save migration or modification is involved.

## Log balance comparison

Keep the approved 6-Faith setup, one question, next-offensive-phase automatic d6 + 2 release, 3/4/5/6 damage to every eligible enemy, and 10/20/30/40% base stun before existing level/rank/resistance adjustments. The new artwork does not change these rules.

At hero level 6 against four ordinary enemies with 1 soak each, before dodges and magical wards:

| Difficulty | Current log total on hit | Proposed diminishing log total on hit | Call Fire Down total |
| --- | ---: | ---: | ---: |
| Easy | 8 | 4 | 20 |
| Medium | 12 | 7 | 24 |
| Hard | 16 | 11 | 28 |
| Very Hard | 20 | 15 | 32 |

Call Fire Down ignores physical soak, costs 8 Faith and acts immediately. The log requires preparation, can roll a natural-one miss, can be dodged, and supplies stun/control. The proposed table increases the first collision by one damage but substantially lowers group damage and later stun chances. Retain the explicitly approved playtest values until that control-versus-damage tradeoff is reviewed in actual runs. Forced test fixtures do not establish live encounter frequency or balance.

## Verification and remaining review

Unity 6000.3.30f1 rule checks: five hero classes, no Faith reservation, one inventory consumption, charge through question, wrong answers, formation guard/soak/ward bypass, unaffected unrelated targets; existing campaign escort, guardian, status, taunt, block and progression suites. Final extended checks also passed for Prayer/Trap/Fault Line charge preservation, Flurry and Call Fire Down target counts, and the player-facing tooltip (`work/legendary-final-rules.log`).

Graphics-enabled recordings:

- `work/balance-v2/visual-review/SwingingLog.mp4`: one, two and four eligible enemies, real successful stun plus a Stun-immune target, preserved hero action. `work/log-overhaul-stun-reviewed.log` passed.
- `work/balance-v2/visual-review/SpearOfJesus.mp4`: day/night four-enemy encounters, persistent charge, protected target, failed answer and chapter boss. Pause, reduced effects and victory restoration passed in `work/spear-final-review.log`; the shared tabletop boss dock passed in `work/spear-shared-dock-review.log`. The final pass (`work/spear-audio-final.log`) passed the same graphics matrix after reducing overlapping Spear effects and adding reduced-effects-aware impact shake. Both MP4s contain captured 48 kHz audio. The log capture peaks at 0.585; the complete Spear fixture still reaches full scale, so audio listening/headroom review remains open rather than being declared complete.

First Spear pass showed nameplate overlap and stale Guard forecasts; both corrected. Current shared stun library has 50 equipment/actor sources; unmatched rigs retain their correct idle model with the same status stars rather than substituting another model.

Remaining polish before closing the parent todos: authored hand-up summoning gestures for each hero, dedicated slumped/recovery clips for the remaining specialized rigs (including companions), a full trivia-overlay capture, and gameplay listening. Existing specialized models and other dodge clips are preserved. The current clips are concrete local review artifacts, not a claim that every item in the art briefs has passed. Dedicated timber/spear Blender sources, log-brace clips, shared stun clips and original sound effects remain with their Unity metadata. No release package created by this work.

Peter approved the demonstrated visuals and requested check-in/push on 22 December 2026. The remaining specialized animation and listening tasks above stay open; this approval does not claim those tasks are complete.
