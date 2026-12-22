# Parry, threat cues and Peter baseline

December 19, 2026. Companion to [Fear implementation checklist](Enemy_Fear_Skills_Implementation.md). The first implementation is recorded below; no measured Construct balance simulation is claimed.

## Implemented first pass — melee Parry and reaction legality

- Player Parry is a separate zero-Faith reaction for direct melee attacks. A correct answer must reach incoming Strike using question tier plus hero training and the existing Knight +1 proficiency. Successful deflection prevents the hit; an incorrect or insufficient answer gets no partial Block mitigation. Free class Block remains the forgiving partial-protection alternative.
- Only successful deflection rolls a fresh d4 for each side. Defender bonus is hero attack training plus the Knight proficiency; attacker bonus is the normal enemy accuracy progression `min(2, level / 6)`. Positive margin uses `5 * margin + 5 * defenderLevel - 2 * attackerLevel`, clamped **0–100%**, with a 0–99 roll strictly below the chance. Ties/losses never counter. The earlier proposed 75% tuning cap was not adopted.
- A successful counter uses **2 + permanent WeaponUpgrade** damage. It bypasses normal Guard, enemy armor/soak and charging soak, without skill damage, training damage, critical multipliers, aid procs or recursion. Spirit resistance and temporary Earth Rampart HP still apply. Results explain opposed totals, margin, chance, percentile and actual damage.
- Counter playback follows the incoming parry animation. A counter that kills the enemy ends in hero victory, not the defender's defeat animation. The older voluntary Counterattack still accepts the hit before attempting an attack.
- Normal bows and projectile Fear moves reject Dodge and Parry at both selection and resolution. Stale/forced illegal selections fall back to free Block. Rebuke does not grant a dodge against a remaining projectile. An explicit attack-category label supports the existing warning art. Non-projectile area hazards retain Dodge and reject melee Parry. Question-only disruption such as Veil of Confusion retains the underlying weapon category.
- The ordinary weapon category comes from the encounter loadout and is reconciled with the live animation's bow metadata. Explicit arrow, thrown chain, falling-object and thrown-pitch moves are projectiles. This pass does not activate previously unsupported Fear moves.
- No invisible enemy parry AI was added. Enemy parry stances remain future Fear integration; the chance formula is reusable when a visible enemy stance is implemented.
- Deterministic validation covers all d4 pairs across level samples, chance boundaries, wrong/insufficient answers, projectile and stale-selection restrictions, weapon upgrades, boss/charging-soak bypass, preserved rampart HP, lethal counters, and Rebuke interactions. Existing combat and native-menu tests also pass. These are rules/UI fixtures, not Peter-policy balance results. Log: `work/parry-aid-qa.log`.

Current choices above make the implementation concrete. Numeric tuning, rendered campaign review, enemy stance/aura replacement of safe-tier hints, and a release build remain outstanding.

## Confirmed direction

- Final authored Fear prices, without automatic enemy-level surcharges.
- Keep current strike/parry/dodge combat and integrate older Fear skills into it.
- Ranged attacks occur on enemy actions: Block or the existing committed Counterattack; no projectile Dodge or melee Parry. Every class must have an appropriate baseline Block. A staff must not absorb as much damage as a shield; develop supplemental skills for weaker blockers.
- Bleeding bypasses armor/shield. Self-healing through skills/items stops it; animate each actual damage tick. Three subsequent question-end ticks, no stacking, combat-only duration, and general cleansing remain the accepted starting rules. Temporary HP absorption is the proposed default.
- Veil of Doubt retains its -1 Faith reward penalty.
- Threat should be learnable from enemy presentation, not buttons announcing safe difficulties. Use Peter's actual play style and answer outcomes for tuning; do not add armor boons until measurements justify them.

## Pre-overhaul combat baseline, for reference

Source: `TabletopCombat.cs`, `TriviaBattle.cs` and `SpiritGifts.cs` under the Unity project's `Assets/Scripts/Rules`.

- Correct question tier contributes 1/2/3/4 to attack or defense. A correct attack must still reach enemy Guard. Training adds +1 at hero level 9 and +2 at 13. Current ordinary tabletop weapon damage starts at 2, plus applicable gear/class/skill bonuses; higher difficulty primarily improves hit/critical eligibility rather than simply adding its tier to base weapon damage.
- Enemy strike score starts at d4 + min(2, floor(enemy level/6)), with some chapter-fixture overrides.
- Enemy incoming damage starts at 2 + floor(enemy level/4), plus a possible +1 critical. A selected Fear strike currently adds its strike amount to this weapon damage.
- Example: a level-1 enemy with base Ranging Shot adds 3 to its ordinary 2, threatening 5 before criticals and defenses. The document's '3-damage strike' can therefore be misleading.
- Correct defense reaching the strike score avoids the hit. A lower correct Block/Parry partially reduces damage; a lower Dodge does not get that same partial protection. Existing class defenses and armor also apply. Current code groups ordinary Block/Parry together.
- `ArmorUpgrade` already supplies flat damage reduction in tabletop defense. New armor boons would extend an existing mitigation system rather than introduce soak for the first time.
- Existing voluntary Counterattack first accepts the incoming strike, then attempts a hero attack. Keep it distinct from a new automatic parry riposte.

## Provisional parry interpretation

User confirmed that 'remaining damage number' means defender roll total minus attacker roll total. It is not HP damage after armor. The roll-margin equation is confirmed; the eligibility gates, proficiency mapping, cap and counter-damage details below remain proposed refinements.

1. Resolve the trivia defense normally. Only a correct, successful **melee Parry** is eligible for a riposte. Do not reroll whether the already-earned defense succeeded.
2. Roll a fresh d4 for each combatant and add explicitly defined offensive/parry proficiency bonuses. Do not accidentally count armor, soak or damage bonuses as accuracy. The exact mapping of existing class/training/enemy bonuses is still to be agreed.
3. Let `margin = defender total - attacker total`. At zero or below, no riposte.
4. Otherwise `chance% = 5 * margin + 5 * defender level - 2 * attacker level`. Treat those as percentage points, clamp to a legal range, and roll 0-99 with success when the roll is below the chance. A 75% upper cap is a proposed tuning candidate, not an approved rule.
5. Riposte once with unbuffed equipped-weapon damage, bypassing soak. No skill multiplier, critical escalation or further riposte chain. Whether 'base weapon' includes permanent weapon upgrades should be pinned down before coding. Temporary HP and hard immunity should not be bypassed merely because soak is ignored.
6. An enemy may use the same rule only when visibly in a parry stance; do not give all enemy Guard an invisible counterattack. Clearly label a riposte in the combat log.

Equal level-5 combatants, margin 2: 10 + 25 - 10 = **25%**, after winning the opposed roll. This is not a 25% chance on every parry.

Exact enumeration of all 16 d4 pairs, with equal bonuses and equal levels (before any initial parry success rate):

| Both levels | Chance of winning opposed roll | Overall riposte chance per already-eligible parry |
|---|---:|---:|
| 1 | 37.5% | 4.25% |
| 5 | 37.5% | 8.75% |
| 10 | 37.5% | 14.375% |
| 15 | 37.5% | 20% |

This exposes a significant built-in level progression: equal-level ripostes become nearly five times as common from level 1 to 15 even without proficiency changes. That can be desirable, but must be measured together with weapon growth and soak bypass. These are exact arithmetic results, **not Construct fight simulations**. Evidence: `work/parry-design-evidence.json`.

Block must have an advantage over Parry. If their mitigation is identical and Parry adds a free counter, Parry dominates melee defense. Recommended trial: Block gives the most forgiving partial mitigation; Parry earns a riposte opportunity only on a successful deflection and has weaker partial protection; Dodge avoids telegraphed melee attacks but remains less forgiving on failure. Tune this without adding a new resource meter first.

## Fair enemy cues - proposed contract

| Readable behavior | Meaning taught to player | Decision it supports |
|---|---|---|
| Bow drawn and held, arrow aligned, bowstring sound | Projectile release; no Dodge or melee Parry | Block, class protection, or accept risk with committed Counterattack |
| Blade forward, compact wind-up, clean weapon glint | Direct melee strike with a parry opening | Parry for a possible riposte, or safer Block |
| Large raised weapon, planted feet, broad attack arc | Heavy melee hit with poor partial protection | Consider Dodge; avoid guessing from aura color alone |
| Weapon held across body / defensive footwork | Enemy is prepared to parry a melee attack | Ranged/class attack, defensive play, or knowingly accept riposte risk |
| Gathering smoke or recognizable spell sigil | A named upcoming disruption/status, not a generic danger glow | Plan protection, cleanse, question choice or interruption |

Keep the cue visible before the player commits and while choosing a question. Use consistent shape, pose and rhythm with optional sound; never make color or audio the only channel. Reduced-motion mode gets a still pose/icon and text-equivalent attack category. New enemy looks may vary, but the cue meaning must stay consistent.

Buttons should identify actions and stable rules, not 'Hard is safe' or exact predicted HP loss. A short tutorial/inspectable move description may teach 'projectiles must be blocked' without choosing the answer for the player. After resolution, show rolls, modifiers, blocked damage and status ticks so the result is explainable. Difficulty still represents a calculated risk, not a promised safe outcome; do not secretly change the attack after the player commits.

## Observed answer evidence - approved main-campaign sessions

Read-only summary of the main campaign's two existing `TriviaCoverage-*.tsv` logs. Each resolved answer counted once by save/time/question. Save names were resolved from current checkpoints; the user confirmed all main-campaign sessions should be used, including the deleted save. These records supply 180 correct answers from 183 resolutions (98.4% observed accuracy), with tier/format detail retained in the evidence JSON.

| Save | Correct | Wrong | Timeout | Observed accuracy |
|---|---:|---:|---:|---:|
| Deleted/unnamed Minister save | 58 | 0 | 0 | 100.0% |
| Jonas | 56 | 3 | 0 | 94.9% |
| Severance | 66 | 0 | 0 | 100.0% |

Main-campaign coverage logs contain tier, format, question identity and answer outcome, but not enough action, enemy, gear or healing detail to reconstruct a full combat policy. Older Genesis logs contain some of that data but come from earlier builds and may contain experimental sessions. Do not pool them blindly. These short samples do not justify assuming perfect future accuracy even where no misses were recorded.

Confirmed: use all main-campaign sessions, use roll margin, and give every class a Block. The missing baseline component is the reaction/skill/healing policy, which these logs do not capture. No personalized Construct fight result is claimed; the arithmetic enumeration above does not simulate gameplay.

## Construct measurement plan

- [x] Confirm main-campaign sessions and extract answer outcomes by hero, tier and format. User approved all three main-campaign save histories. Exclude separate QA/Construct artifacts and older Genesis pilot logs from this baseline unless subsequently requested.
- [ ] Apply the observed tier/format distribution and distinct wrong/timeout rates in the simulation policy; do not replace them with the pooled 98.4% figure.
- [ ] Capture missing actions: enemy attack category, chosen reaction/counter, tier, correctness, level/gear, incoming damage, mitigation by source, resulting HP/Faith, healing/cleanse and outcome. Log presented cue as well, so missed readability can be distinguished from poor odds.
- [ ] Build a Peter-policy baseline from those observations. If reactions are unavailable, request his usual strategy; label any interim strategy as assumed, never measured.
- [ ] Run current rules first, then one change at a time on matched Construct seeds: final Fear prices; authored-total versus controlled additive Fear damage; proposed parry; current armor versus optional armor adjustments. Keep existing class protections in every variant.
- [ ] Include ranged pressure and melee, ordinary enemies and bosses, relevant level boundaries, and realistic arrival HP/Faith. A main study uses Peter's measured profile; uncertainty checks around sparse samples are labeled sensitivity studies, not substitutes for that baseline.
- [ ] Report wins/deaths, questions per fight, HP loss and its source, worst sustained burst, Faith/healing use, actual parry/riposte rates, and how often Block/Dodge/Parry/Counter is selected and useful. Use enough paired runs to show uncertainty, not isolated favorable seeds.
- [ ] Decide whether more soak is needed only after identifying whether deaths come from excessive base-plus-skill stacking, unclear cues, missing legal defenses, or genuine armor shortfall.

Initial balance recommendation: favor occasional clearly telegraphed high-threat actions over multiplying every hit. Compare authored total Fear damage against the current additive model before choosing numbers. Increasing damage everywhere can force one defensive policy and weaken the choice the design is trying to create.

## Class Block candidates - approved direction, provisional skills

Every class gets a usable baseline Block without requiring an optional Faith skill. Equipment/material determines protection; armor soak remains separate. A shield should protect more than a staff, wrap or improvised guard. Prototype block capacity and partial mitigation explicitly: today's shared success check can otherwise make a staff and shield identical on every sufficiently strong correct answer. Do not finalize capacities before Construct comparisons.

| Class | Baseline Block concept | Skill candidate / existing ability to extend |
|---|---|---|
| Future Warrior / Knight | Physical shield; strongest ordinary absorption. | **Brace**: reinforce protection against a heavy blow or volley. Preserve Shield of Faith as a separate enhanced defense; avoid automatic extra damage. |
| Bible Scholar | Staff guard; modest protection through deflection, below a shield's absorption. | Adapt existing **Steady Mind** into a deliberate reinforced Block. Possible **Guided Deflection** upgrade helps against one projectile without granting projectile Parry/riposte. |
| Archaeologist | Braced field equipment or a slab of cover; lower ordinary protection, not a whip magically blocking arrows. | Extend **Fieldcraft** into **Prepared Cover**: establish stronger temporary protection for incoming projectiles. Keep its current chance-based protection distinct until intentionally reworked. |
| Minister | Small protective ward as baseline Block; weaker than the Knight's physical shield. | Extend existing **Light Shield** for stronger paid protection. A later **Sheltering Word** could briefly preserve the ward across a volley; avoid duplicating I Believe's environmental role. |
| Prodigal Son | Guarded stance with reinforced forearms/equipment; limited damage reduction, no bare-handed arrow catch. | Existing **Shield Bearer** remains the stronger paid defense. Add a baseline block path at zero Faith rather than leaving the hero unable to respond when projectile Dodge is removed. |

The supplemental skills above remain proposals. The December 19 foundation now implements free baseline Blocks with provisional capacities: Knight 4, cover/ward 2, staff/braced guard 1. Prodigal's paid Shield Bearer is a separate explicit reaction. These capacities have rules regression coverage but have not been balanced against Peter's measured profile. Prefer adapting the existing defensive abilities before expanding the action bar. Ensure a poorer block is still worth choosing over taking the unopposed hit to counterattack.

## Block audio requirement - confirmed

- Preserve the Knight shield-block sound the user likes. Current class cue is `KnightBrace`; generic impact code can also play the guard clip. Listen to both in context before replacing or remixing either.
- Audit every successful shield contact: full block, partial absorption, projectile block, class shield, guardian shield, upgraded shield and repeated volley impacts. Synchronize sound to contact/actual protection, not button selection.
- Existing `PlayDefense` maps Minister to `MinisterWard`, Archaeologist to `FieldSlab`, Scholar to `ScholarEvade`, Prodigal to `BearerGuard`, and Warrior to `KnightBrace`.
- Scholar needs a true staff-contact sound for Block: an evade sound should not communicate a staff stopping a hit. Reuse its evade cue only for Dodge. Distinguish physical shield clang/thud, staff crack/deflection, stone/cover impact, and magical ward resonance.
- Check `BattleStage` and controller call sites for missing and doubled block sounds. Keep repeated impacts restrained; do not overlap loud cues into the next question. Respect sound-effect volume/mute and keep visual contact cues for players without audio.
- Do not play a successful block impact on a clean dodge, whiff, unprotected hit, or counterattack that intentionally accepts the strike. A partial block may play both a restrained block sound and the remaining-damage cue.

## December 19 release candidate

The live campaign and Construct now use a held warning before an incoming tabletop action. The attack category comes from the rules. A blade marks direct melee, a broader weapon marks a heavy melee wind-up, one arrow marks a projectile, falling arrows mark overhead projectiles, and a radial burst marks area effects. Guard cues reflect existing guarded moves. These signals do not grant enemy parry or change damage. Reduced motion selects the held frame. The card stays readable during question selection. Switching reactions does not restart the draw.

Blender can regenerate the dedicated draw and weapon clips with `blender -b -P art/blender/campaign_attacks.py -- --warnings`. Other rigs use their own pre-contact frames. [Local motion review](../../work/Enemy-Warnings.html) shows sprite sequences without the Unity overlay. [Live archer capture](../../work/combat-visual-review/scholar-projectile-1280.png) includes the warning mark. Unity CombatVisualReview exercised 45 configurations. Human timing and readability approval are still pending.

[Prodigal Son archer trials](Prodigal_Archer_Trials.md) cover the new optional 1 Faith rescue on a correct partial Block. The bonus is 5, 10, 20 or 30 percentage points from Easy through Very Hard. Failed Dodge and attack aid retain the original odds. Prepayment excludes a second rescue. The final standalone Construct reproduced all 15000 rows exactly.
