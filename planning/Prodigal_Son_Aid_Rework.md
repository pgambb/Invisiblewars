# Prodigal Son: Call for Aid and defense rework

Status: implemented for Tabletop combat December 18, 2026; focused regression checks passed. Human animation/playtest confirmation pending. Legacy retains its existing manual Aid flow.

## Requested behavior

- Call for Aid is a passive opportunity, offered when it procs and the hero can afford its existing Faith cost. Ask before spending Faith.
- On attack, accepting summons the attacking ally.
- On defense, the passive offer can occur only after an incorrect answer. Accepting summons the shield bearer and provides up to 2 additional Soak against that incoming hit.
- Passive readiness starts around 15% and reaches 35% at level 15, using whole percentages.
- On the enemy turn, provide Block/Parry through the shield bearer, or Dodge through the hero.
- Deliberately choosing the shield bearer costs the same Faith as Call for Aid and grants the same 2 additional Soak.

## Recommendations for review

- Chance = 15 + floor(20 * (level - 1) / 14), clamped to levels 1-15. This gives exactly 15% at level 1 and 35% at level 15 without fractional displayed odds.
- Offensive passive: roll once after a correct, landed attack; offer the existing ally follow-up only if the enemy survives. Retain existing follow-up damage unless separately approved.
- Defensive passive: roll once after an incorrect defense answer, before damage is applied; offer only when HP damage remains and Faith is available. Freeze resolution while the player accepts or declines.
- Deliberate shield defense requires no passive proc. Selection previews the cost; charge once when difficulty is committed, preserving the ability to switch to Dodge before commitment.
- Resolve ordinary defense first, then the shield bearer's up-to-2 additional Soak, then remaining protection under existing damage rules. Clamp damage at zero. Avoid giving two shield bonuses or charging twice for the same incoming hit.
- If the shield bearer was already purchased for that defense, do not offer passive defensive Aid on a wrong answer. A failed Dodge can still offer the passive rescue.
- Keep the automatic rescue limited to defensive answers; do not quietly make Counter protected by it.
- Prefer the label Block for the ally's shield unless Parry has a genuinely different existing effect. Keep Dodge as the alternative.

## Confirmed clarification

The user confirmed offensive Aid follows a successful landed hit. Deliberately selecting Block uses the shield bearer and requires a correct defense answer to earn its shield protection; selecting Dodge likewise requires a correct answer for its successful defense. Guaranteed availability of paid Block does not mean guaranteed mitigation on a wrong answer. The earlier recommendation to grant the chosen shield bonus without this success condition is superseded.

A failed Dodge may trigger the passive emergency Aid offer, with consent and sufficient Faith, to reduce the resulting hit by up to 2 Soak. Chosen Block and passive shield rescue do not stack. Do not charge twice or provide a second shield opportunity for a strike already committed to the shield bearer. Passive rescue reduces damage rather than converting the failed answer into a correct defense.

## Reported bug: defense question timer starts before difficulty selection

User still observes the defense question counter running while selecting an action/difficulty. No question timer may start or advance until the player selects a difficulty and the question flow begins. An enemy attack announcement or enemy turn alone must not start it. Reaction inspection/selection, switching Block/Dodge/Counter, and pre-question passive or skill prompts must not consume question time. Preserve existing post-selection pause and timer modifiers.

Implemented a fresh visible-question elapsed-time accumulator; enemy announcements and difficulty selection do not advance it. Check stale timers from the previous question, enemy-turn initialization, counter/reaction transitions, and all timeout callbacks. Verify waiting longer than a full question duration on difficulty selection cannot expire a question or resolve an answer, and each new question receives its intended full timer.


## Implemented behavior

Tabletop defaults Prodigal defense to Dodge. Shield costs 1 Faith when committing a difficulty; correct answers grant up to 2 extra Soak. Wrong paid Shield answers do not grant protection or a second rescue offer. Failed Dodge can offer a once-per-strike passive rescue only if HP remains at risk. Acceptance spends 1 Faith exactly once. Offensive Aid offers the existing ally damage after a surviving enemy takes a landed ordinary attack; Team Up does not stack another offer. Combat waits for acceptance or decline before advancing.

Base readiness is 15 + floor(20 * (level - 1) / 14), capped at 35%; existing Steadfast encounter boosts remain within that cap. No new question-tier damage or Faith rewards were introduced.
