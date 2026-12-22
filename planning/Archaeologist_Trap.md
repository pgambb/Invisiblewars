# Trap - Ancient Mechanisms

Accepted 22 December 2026: the opening battlefield-wide log instructions supersede the later one/two-target damage proposal.

- 6 Faith paid once on the setup offensive question. Correct setup arms one log; failed setup spends the action without arming it. Ordinary correct-answer Faith recovery remains.
- The one-use log automatically releases at the start of the hero's next offensive phase. It has no HP, defense, independent turn, additional question or release cost. The hero retains the normal offensive action.
- Shared d6 + 2 attack. Natural 1 misses. Targets use a dodge threshold of 3 plus their existing evasive/Pilferer bonus; Guard and guard interception do not block the timber. No critical damage multiplier.
- Easy/Medium/Hard/Very Hard setup gives 3/4/5/6 base damage before normal soak and wards. Each damaged survivor receives a 10/20/30/40% base stun check, adjusted for level, rank, and configured Stun/Trap resistance.
- It sweeps all available enemies in the formation, including eligible higher-rank enemies; pit captives remain isolated. Defeated targets receive no future actions.
- If all surviving enemies are stunned by the sweep, the next round's initiative is automatically awarded to the Archaeologist.
- Two intervening rounds of cooldown after release. No stacking or refreshing a ready log.

The initial presentation uses suspended timber, a visible d6 result, separate enemy reactions, splinters and a ready indicator. Environment-specific beams/boulders/columns/rockslides are a later visual extension sharing these rules. Trap remains a formation ability; this change does not add formation abilities to standalone chapter bosses.

Verification: `InvisibleWars.TriviaBattle.SwingingLogQA` and graphics-enabled `InvisibleWars.Editor.CombatVisualReview.SwingingLogDemo`. The first 160-seed fixture produced 130 hits, 29 natural-one misses, and 18 all-stunned initiative awards (one seed deliberately fails setup). These are forced rule fixtures, not live balance or frequency estimates.

Final local regression adds configured stun immunity, evasive targets, and a last surviving pit captive. Automatic phase bookkeeping defers release during item transitions. `InvisibleWars.TriviaBattle.ArchaeologistRulesQA` runs the log, CampaignEscortQA and ProvokingRoarQA suites; all passed. These changes remain outside the existing release package.
