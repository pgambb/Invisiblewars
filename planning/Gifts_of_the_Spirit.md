# Level 5 - Gifts of the Spirit

**Mechanics proposals for review** At level 5 the player chooses one gift for the hero. The names are drawn from Scripture, and the effects below are game mechanics. [1 Corinthians 12:7-11](https://www.biblegateway.com/passage/?search=1+Corinthians+12%3A7-11&version=KJV)

## Progression and balance

- Offer all nine gifts to every occupation through the map's **Choose a Gift** button after reaching level 5. In the first pass, the gift lasts for the campaign and is recorded by a stable ID at the next board-start checkpoint. A defeat retries from the saved score, level, and gift together. An older save with no chosen gift can select one after it qualifies. Keep the existing current and max HP gains and the class-specific Faith capacity growth.
- Test **42,000 points** as a level 5 threshold, aiming for late board 4 or early board 5 during a typical successful run. The existing 5,500, 14,500, and 28,500 thresholds stay in place for the first test. Check against runs that use different difficulties and routes before committing to the number.
- With existing per-level gains, projected level 5 Faith capacities are **12 Warrior, 16 Archaeologist, 20 Scholar, and 24 Minister** before passive reservations. A 12-Faith gift consumes the Warrior's full base pool and half the Minister's. Keep the requested costs for the first comparison. Measure both how often a Warrior can afford a gift and how often a Minister can reuse one. Consider per-encounter limits first where repeated casting dominates play.
- Keep gift effects scoped to combat for the first pass. Timeout remains a miss. Show cost, duration, and any reservation up front. Effects that count questions tick on a resolved battle question, including a miss or timeout, so opening a menu or replacing a card cannot extend the effect.

## Choosing a gift on the map

### Unlock and entry

When the hero reaches level 5, show a **Choose a Gift** button beside the hero controls the next time the player returns to the map and can act. If the promotion happens on the map, show the button when the map action finishes. Finish any movement, encounter results, loot decisions, or story transition first. If the player earns level 5 as a chapter ends, the button is available on the next playable map. Use a small gold-framed button near the hero's level without covering map spaces or crowding Roll Die and Items.

The button stays available while the hero is eligible and has no confirmed gift. The player can keep playing and open it later. Opening the picker dims the map and blocks map input until the window is closed.

### Picker window

Use the established `RpgUi` leather and deep-brown panels, thin antique-gold borders, warm ivory text, and the existing TextMeshPro font and button styles. Use muted text for timing notes and the established Faith color for costs. Keep the board illustration visible around the window. Give the selected gift a gold highlight and a distinct keyboard focus outline.

| Region | Content and behavior |
| --- | --- |
| Left column | List all nine gifts in the order below. Clicking a gift highlights it and updates the detail panel. Show **Word of Wisdom** on the first visit. Keep the last preview selected if the player closes and reopens the window on the same board. |
| Right panel | Show the gift name, Faith cost, what it does, when it can be used, how long it lasts, and any usage cap or Faith reservation. Show the four possible results for Interpretation of Tongues. For Divers Kinds of Tongues, explain the capture limit and show a few representative effects. Use player-facing descriptions from the gift rules. |
| Navigation | Put **Previous** and **Next** under the detail panel. Both change the selected gift and keep the left highlight in sync. Cycle from the last gift to the first and from the first to the last. |
| Footer | Put **Accept Gift** at the lower right and **Back** at the lower left. Support mouse and keyboard. Keep focus inside the open window. Escape closes the picker and returns focus to **Choose a Gift**. |

Use a consistent two-column layout. At smaller resolutions or larger text sizes, let the list and details scroll independently while navigation and confirmation remain visible. Long gift names and descriptions should wrap.

### Confirmation and activation

1. **Accept Gift** opens a confirmation inside the picker. Show the selected name, for example **Choose Word of Wisdom?**, and explain that the gift will be used for this campaign.
2. Offer **Keep Browsing** and **Confirm Gift**. Return to the same highlighted gift on **Keep Browsing** or Escape. Initially focus **Keep Browsing** so a repeated submit cannot confirm by accident.
3. **Confirm Gift** grants the skill immediately and only once. Close the picker, hide **Choose a Gift**, return focus to the map, and show a brief status message such as **Gift received: Word of Wisdom** in the existing map status area. The gift appears in the appropriate combat controls when its activation conditions are met. Confirming a gift spends 0 Faith. Its listed Faith cost applies when the skill is used.
4. Store the choice by stable gift ID in the current run. The next board-start checkpoint records the gift along with the hero's level and score. Retrying or loading an earlier checkpoint restores that checkpoint's level and gift. If the restored hero is level 5 with no gift, show the picker button again.

### Checks when implemented

Check promotion in combat, on the map, and at a chapter transition. Verify that all nine gifts can be previewed with either navigation method and that the list and detail panel stay in sync. Test closing, canceling, and double-pressing Confirm. Verify that one gift is granted, appears in combat, and survives a checkpoint reload. Review the layout at 1280?720, 1920?1080, and ultrawide with enlarged text.

## The nine proposals

| Gift | Faith | Requested effect | Implementation and first-pass recommendation |
| --- | ---: | --- | --- |
| **Word of Wisdom** | 10 | A button replaces the displayed question with an available one exactly one difficulty lower. Damage stays at the original difficulty. Add the hero's level in seconds to the remaining timer without restarting it. | **Medium.** Keep the drawn question's tier separate from the combat tier. Recommend preserving both hit and miss damage and any armed counter's tier check. Score and Faith rewards can use the easier card's tier, with the speed bonus based on the original elapsed time. Keep both seen card IDs used. Disable the button at Easy or if the lower tier has no eligible card. At most one replacement per question. |
| **Word of Knowledge** | 12 | Remove one wrong answer on each of the next four questions. | **Low.** Reuse the Scholar's distractor removal and keep the chosen correct answer intact if the display order changes. Recommend leaving at least two choices visible and refreshing duration without stacking the removals. Test interactions with effects that add choices. |
| **Faith** | 12 | For the rest of a boss fight, every Fear skill costs the boss twice its base Fear cost. | **Medium.** Use the doubled cost for availability, the telegraph, and payment, including guards and healing. The boss still uses its normal Fear rolls. Spend only when the move resolves under its usual rules, drawing local Fear first. For regular enemies, keep the original proposal of suppressing offensive Fear skills pending review. |
| **Gift of Healing** | 12 | For the next four questions, damage the hero deals also heals the hero by the same amount. | **Low to medium.** Use actual hero attack damage after guards and remaining enemy HP, cap healing at the hero's max HP, and allow a killing blow to heal. Recommend counting one healing result per question and excluding reflected damage. Track big hits and Double Strike in balance testing. |
| **Working of Miracles** | 12 | Arm a passive that redirects incoming enemy damage. It can trigger once per encounter. Reserve 12 max Faith until it triggers or is canceled. | **High.** Recommend triggering on the first direct enemy hit that would deal at least 1 HP after mitigation, then redirect that amount and take no damage from that hit. Set an explicit order with shield reactions, temporary HP, and Divine Intervention before implementation. Start with direct hits, keeping periodic burn and poison separate. Release the reservation on trigger, cancellation, or battle end. Cancellation returns capacity and leaves the spent Faith spent. Confirm whether a canceled cast can be armed again before it triggers. |
| **Prophecy** | 12 | On a wrong selection, put a crossed-out skull on that answer and allow another choice. | **Medium.** Recommend one retry on the next battle question. The clock keeps running. The first wrong click marks and disables the choice without dealing damage or triggering Fear. The second wrong click or a timeout resolves as the normal miss. Use a text or accessible label such as "Eliminated" alongside the skull. |
| **Discerning Spirits** | 12 | Reveal the enemy's Fear skills and let the player block one for the remainder of the fight. | **Medium.** Show the encounter's actual rolled skills and let the player review them before committing Faith. Recommend removing the selected skill from future rolls and clearing it if it is currently armed but unresolved. Other Fear skills and previously applied effects remain. |
| **Divers Kinds of Tongues** | 12 | Capture the enemy's currently armed Fear skill once per encounter. The capture expires when the pending question resolves, including a miss or timeout. | **High.** Captured damage bonuses apply on a correct answer. Timer-only captures earn a time credit for the next question in the same encounter on success. See the [accepted move-by-move conversions](Tongues_Fear_Skill_Review.md) for mixed effects and damage order. |
| **Interpretation of Tongues** | 10 | Randomly grant self-heal for the question tier's damage, 50/50 like Discernment II, Double Strike like the Future Warrior's, or Guided Survey like the Archaeologist's. | **Medium to high.** Recommend a single, revealed roll before difficulty selection. Heal on the next correct answer for its base tier damage, capped at max HP. Reuse Discernment II for 50/50 and Guided Survey's next eligible tier-lowering effect. For Double Strike, start with the Warrior's 35% correct-hit trigger and expiry on proc or battle end. The gift already costs 10, so decide whether it should also reserve 8 capacity like the class ability. Recommend one live Interpretation effect and no duplicate active class effect. |

## Review before implementation

1. Playtest the score-only promotion threshold and verify that the picker grants exactly one campaign gift after confirmation.
2. Test the doubled cost against each boss's local and shared Fear. A base cost of 4 becomes 8 and Pressure becomes 16. Confirm whether regular enemies retain their original suppression rule.
3. Decide which attack sources **Working of Miracles** reflects, when it resolves relative to other defenses, and whether canceling allows rearming.
4. Verify the [accepted Tongues conversions](Tongues_Fear_Skill_Review.md), including earning and consuming timer credits, clearing the capture, and preserving Borrowed Face's temporary HP for the encounter.
5. Test **Word of Wisdom** against an armed counter, an exhausted lower tier, and the scoring timer. Test **Prophecy** at the timer boundary so a retry cannot resolve after timeout.
6. Decide whether the **Interpretation** version of Double Strike reserves Faith capacity. Confirm four equal odds when all outcomes are eligible, with no outcome that silently wastes the cost.
