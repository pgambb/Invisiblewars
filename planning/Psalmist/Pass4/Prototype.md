# Prototype boundary | Selah Bennett

[Final review](Review.md) · [Earlier progression and skills](../Pass2/Review.md) · [Enemy audit](../Pass3/Eligibility.md)

## Approved design

Keep the accepted progression, combat timings, percentage Restoration and existing Refuge protection. Preserve all three stones. The first damages the group. The second sustains only an existing song's remaining time during incapacitation. The third grants a temporary barrier. The stones neither grant a free action nor cleanse incapacitation. They occupy no companion slots. No introductory guarantee, flat Restoration bonus or new enemy disable.

**Both future incapacitation and emergency damage are approved.** This supersedes the earlier rule requiring an injured entrant to heal above the threshold. No current hostile effect in the release audit independently stops Selah's music. Retain the consequence test for future abilities.

1. At combat entry store whether 4 × current HP < actual maximum HP. Begin with the emergency opportunity unused and no inherited combat cooldown. Persist the encounter flags and cooldown if a live fight is ever saved.
2. Attribute hostile damage to its responsible enemy. Resolve all mitigation, protective barriers, armor and actual HP loss first. Compare pre-hit and post-hit HP against the same current maximum. Ignore self-damage, voluntary costs, zero HP loss, maximum changes alone and lethal hits. For an HP maximum change during an action, use the actual damage component alone.
3. Require positive surviving HP with 4 × post-hit HP < current maximum HP. Also require 4 × pre-hit HP ≥ current maximum, or an entry below the threshold. Thus with 23 maximum HP, going from 6 to 5 qualifies. Entering at 5 and losing 1 qualifies. An absorbed hit leaves the opportunity untouched. With 24 maximum HP, ending at 6 does not qualify.
4. Consume the one emergency opportunity on the first qualifying hit, even on a failed roll. Healing never resets the flag. Carry forward the Pass 3 interpretation that a crossing during cooldown spends the opportunity without queuing a roll.
5. Keep the independent trigger for a newly inflicted incapacitation, actual forced offensive loss, explicit suppression or hostile interruption of a live song. No refresh, extension, overlapping inability, resisted or blocked application, voluntary cancellation, depleted Faith or death. Use one hostile action identifier across all its hits and effects. If several causes coincide, mark any qualifying emergency spent, preserve the status consequence and make at most one roll. Never reroll after a miss within the same action.
6. From level 4, roll min(95%, 60% + 3% × level). Success in round R makes the next possible activation R+4. A failed roll starts no cooldown. Damage is immediate. The barrier applies after the qualifying hit through the next enemy phase. It never retroactively saves a lethal hit.

| Level | Damage per eligible enemy | Additional damage to responsible enemy | Barrier |
|---|---:|---:|---:|
| 4–7 | 3 | 0 | 2 |
| 8–11 | 4 | 0 | 2 |
| 12–13 | 5 | 0 | 2 |
| 14–15 | 5 | 2 | 4 |

At 14–15 bind the bonus to the actual source by identity. If it has gone, is dead or is no longer eligible, keep 5 on other eligible enemies. Never redirect the bonus to the selected target. The existing enemy roster, attacker budgets and initiative remain unchanged.

## Replayable ability preview | approved for future implementation

Expose **Preview** on the unlocked Rock Band ability at level 4. Offer the Greater demonstration when its upgrade unlocks at 14. Discovery follows the ability screen's unlock rules. Once launched, playback needs no campaign or live battle. Replays do not check health, resources, availability or whether the move has happened before.

- Use one shared preview host keyed by hero, ability and rank. Each ability supplies a small immutable demonstration definition with sample actors, staging, timed cues and localized explanations. Keep the six-hero registry independent of Selah-specific mechanics. Absence of a registered demonstration should leave existing abilities unchanged.
- For Rock Band, start with a sample lyre performance. Illustrate an emergency hit and the three stones' distinct roles with fixed example values. Show the source bonus in the Greater example. If demonstrating interruption, use a clearly labeled illustrative status, outside the enemy roster. Show the retained timer and barrier separately.
- Playback uses a private clock, scratch actors, its own random stream if needed and presentation-only cues. No live combat resolver, inventory, save reference, progression, answer bank, turn queue, scoring, rewards, cooldowns, game random draws or play-log events. Do not copy the player's current run into the preview. Replay restores the demonstration's initial state. Closing stops all effects, releases actors and returns focus to the same ability.
- Reuse the project's illuminated ability surface and shared Arrange UI sizing. Preserve controller focus, mouse and keyboard access, reduced motion, audio settings and readable labels. Replay, pause, skip and close should work at all supported panel sizes. Use the existing character model standard before producing any animation or model.
- Future acceptance checks should compare campaign and combat snapshots and random sequence before and after repeated preview, immediate exit, resize, pause, rank change and re-entry. Test from a depleted campaign and without an attached run. No stat, item, quest, save, usage counter, combat log or initiative changes.

## Pending, excluded from the approved baseline

**Divine Reprisal** is recommended for review. **Interrupted Praise** is recommended for exclusion. Both exist only as offline experiments. No playable implementation, interface change, animation generation or build was started.
