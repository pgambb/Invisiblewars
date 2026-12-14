# Dice handling and Fear counters

Approved for the Unity playtest. The implementation uses the rules below, including reactive guards.

## Hold and release the movement dice

- Hold **Roll Die** to shake the die in place while the game repeatedly samples a hidden, uniform d6 result. Release to lock the latest sample and send the die across the board. A quick tap still rolls normally. Support the same hold and release through the keyboard.
- A release commits one movement action, including its normal patrol and World Fear processing. The hidden samples do not advance the turn. If Menu opens or the game window loses focus while held, clear the held input without committing a roll. Keep the outcome hidden until release.
- When a movement penalty calls for the lower of two dice, shake and throw two dice together with independent d6 results. Use distinct colors such as ivory and muted violet. Show both results after they settle and mark the lower die with a border or label. On a tie, show that either die yields the same movement.
- Preserve Slowed's current 30% chance and the order of movement modifiers. Both dice belong to the same movement action. Existing item, treasure, and reward rolls keep their separate controls. With reduced motion, use a static held pose and a brief result reveal.
- Check tap, long hold, keyboard release, interrupted holds, two different results, and ties.

## Steal Faith

- A telegraphed offensive Fear special can remove current uncommitted Faith instead of dealing the normal HP hit when the hero misses or times out. Committed Faith and maximum Faith are outside the drain. Show the potential drain and its counter tier up front, then report the amount actually lost.
- **Shakedown.** The existing enemy roster can spend **2 Fear** to drain up to **2 Faith**, with a **Medium** full interrupt. Spend Fear only if Faith is actually drained. The stolen amount leaves the hero's balance without adding to the enemy's Fear.
- Skip the move if the hero has no current Faith. If the hero spends their last Faith after the telegraph, a miss or timeout falls back to the normal HP hit with no Fear spent on the drain. If 1 Faith remains, drain that 1 Faith in place of the hit. Independent Poison or Burning damage can still resolve.

## Minimum counter tier

- Require at least **Medium** to fully interrupt any telegraphed Fear special with a trivia counter. Announce the required tier and highlight qualifying choices. A correct answer still deals the hero's normal damage. A miss or timeout lets the move attempt its full effect.
- **Cost floor.** Use **Medium for 1–2 base Fear**, **Hard for 3–5**, and **Very Hard for 6 or more**. Keep authored tiers that are already higher. Use the base cost for the tier so a boss's doubled payment under the Faith gift leaves its counter tier predictable.
- **Partial effects.** Keep the lower-tier reduction for numeric damage and healing, and apply it to Faith drain. A correct Easy answer against Medium Shakedown still hits the enemy and reduces the drain from 2 Faith to 1. Preserve a minimum of 1 point when a lower-tier answer would otherwise erase a numeric special. For timers, scrambles, and locks, a lower-tier correct answer lets the full effect through.
- **Guards.** Reactive guards keep their existing trigger and spend Fear only when they absorb damage. For **Read the Rhythm**, an alternate correct tier must be at least Medium for its shortcut to fully interrupt.
- Only announce moves when a qualifying question can actually be selected, accounting for available chapter and fallback questions and active difficulty locks. A fully interrupted move spends no Fear.

## Patrol traps

Patrol trap questions have a fixed **10-second** timer. A wrong answer or timeout still resolves through the existing trap damage and defense rules.
