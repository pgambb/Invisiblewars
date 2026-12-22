# Companion combat and shield defense

Implemented in the working tree. See [Construct and Genesis results](Companion_Simulation_Results.md). See [Genesis damage review](Scholar_Genesis_Damage_Review.md).

## Direction

- A correct offensive answer enables each eligible independent companion to roll a separate d4. Animate the actual rolled face beside the companion, then show modifiers and miss, hit or critical. Use the resolved roll in playback. Do not reroll for animation.
- Keep hero weapon and armor bonuses separate for now. Review inheritance later alongside independent companion progression.
- Faith-based Team Up and Triple Team Up use one hero critical outcome across the combination. Preserve their distinct strikes and effects. The current tactical implementation tests each component for critical damage separately.
- Apply Outnumbered to enemies too. When the hero lands a melee hit and a companion lands a melee follow-up on that same enemy, give the follow-up +1 accuracy. Ranged attacks neither build nor receive melee pressure.
- Give shielded enemy knights stronger protection against physical projectiles. Identify the actual shield bearer independently of the AI role.

## Verification

- Start independent rolls at d4 plus 0/1/2/3 by tier. A natural 1 misses. Compare hits at 4 and criticals at 6 against ordinary early minions.
- Track distinct melee attackers per target for one shared action. Count a hero and each companion once. Use accuracy alone on both sides. Each prior distinct melee contact against that recipient contributes one point up to three. Keep combinations, repeated hits, spells, poison ticks and the decoy outside this bonus.
- Start with +1 defense against physical projectiles while a shield is usable. Check thrown weapons separately because their damage currently bypasses the ordinary damage calculation. Do not automatically apply this to spells.
- Compare early, middle and late companion hit rates, damage, survivability and first-answer kills. Test a companion's own training milestones before adding gear inheritance. If needed, compare capped partial weapon or armor inheritance separately. Avoid sharing hero upgrade rolls or granting the same bonus twice.
