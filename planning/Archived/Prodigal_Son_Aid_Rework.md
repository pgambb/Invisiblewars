# Prodigal Son: Call for Aid and defense rework

Status: tabletop passive Aid and contextual orders updated December 19, 2026. The December 18 behavior below is retained as history; the current implementation section supersedes its combined paid Block/Parry and skill-button descriptions. Human animation/playtest confirmation remains pending. Legacy non-tabletop Construct retains its existing manual Aid flow.

## Current implementation — passive offers and contextual orders

- Call for Aid is passive in tabletop combat. Its unusable skill-drawer button has been removed. Character information still explains the passive and its level-based chance; it is not an activation button.
- Offensive offers still require a landed ordinary attack and a surviving enemy. Failed-Dodge rescue remains the defensive trigger. Parry, a chosen paid shield, and voluntary Counterattack do not gain a second rescue opportunity.
- The ordinary prompt always retains **call for 1 Faith** and **decline** choices. When learned, unlocked and affordable, the matching order appears beside them:
  - **Press the Attack:** offensive aid only; +1 ally damage, **2 Faith total** (the existing 1-Faith call plus 1 for the order).
  - **Hold the Line:** failed-Dodge rescue only; +1 shield, **2 Faith total** (up to 3 shield before armor).
- The existing level-2 choice and level-4 second-order unlock are preserved. Neither order occupies an unusable tabletop skill-drawer button. The rules reject unlearned, locked, unaffordable and wrong-context upgrades, not just the UI. Acceptance charges atomically once; decline charges nothing; repeated callbacks cannot buy the same aid twice.
- Free **Braced Block** is distinct from explicitly selected **Shield Bearer**, which costs 1 Faith on selection and requires a correct answer. This supersedes the earlier combined paid Block described below. The new contextual Hold the Line upgrade belongs to passive rescue; it does not silently add to the separately purchased shield.
- Three-choice prompts use native layout groups, readable TMP bounds, and the existing confirmation/focus flow. Opening an ordinary confirmation clears the third choice and callback.
- Validation: actual prompt buttons and skill-drawer generation exercised in an isolated Unity preview scene, including base/upgrade/decline, repeat clicks, affordability, correct labels/total costs, layout bounds and resetting to ordinary confirmations. Rules tests cover all of the above plus skill unlocks and locks. Evidence: `work/parry-aid-qa.log`, `ParryAndAidQA`, `AidPromptQA` and the combined `BattleUILayoutFixerQA` entry point.

Changes remain in the working tree; no new release ZIP is claimed. No player saves or save schemas were changed. Visual/listening review and measured balance remain open.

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
