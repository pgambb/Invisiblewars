using System.Linq;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private bool fearCheckedForQuestion;

        private void PrepareEnemySpecial()
        {
            if (fearCheckedForQuestion)
                return;
            fearCheckedForQuestion = true;
            bool HasTierAtLeast(QuestionDifficulty required) =>
                Enumerable.Range(0, (int)QuestionDifficulty.VeryHard + 1)
                    .Select(tier => (QuestionDifficulty)tier).Where(TierAvailable)
                    .Any(tier => battle.PickDifficulty(tier, TierAvailable, 0) >= required ||
                        battle.PickDifficulty(tier, TierAvailable, 99) >= required);
            if (battle.TryReadyFear(run, Random.Range(0, 100), Random.Range(0, 100), HasTierAtLeast,
                () => questionDeck.HasExpandedQuestions || abrahamReviewDeck?.HasExpandedQuestions == true || boardFallbackDeck.HasExpandedQuestions || archiveDeck.HasExpandedQuestions))
                battleStage.ReadyFear(battle.ArmedSpecial);
        }

        private string EnemyTelegraph()
        {
            var move = battle.ArmedSpecial;
            string name = FearSpecials.Name(move);
            string label = $"{name} ready ({battle.GiftFearCost(move)} Fear)";
            if (move == FearSpecial.PincerStrike) return $"{label}  ?  A miss adds 2 damage to one incoming hit.";
            if (move == FearSpecial.CoveringGuard) return $"{label}  ?  Blocks up to 2 damage. A successful hit deals at least 1.";
            if (move == FearSpecial.CoverWeakSpot)
                return $"{label}: blocks the Scan Weakness bonus.";
            int guard = FearSpecials.GuardAmount(move);
            if (guard > 0)
                return $"{label}: blocks up to {guard} HP on a hit.";
            if (!FearSpecials.CanInterrupt(move))
                return label;

            string tier = DifficultyName(FearSpecials.RequiredTier(move));
            int amount = battle.ArmedEffectAmount(run);
            if (move == FearSpecial.ReadTheRhythm)
                return $"{label}: {amount} HP. Stop with {tier}+ or a different tier at Medium or higher.";
            string outcome = move switch
            {
                FearSpecial.Renewal => $"heal {amount} HP",
                FearSpecial.Shakedown => $"steal up to {Mathf.Min(amount, battle.Faith)} Faith instead of the normal HP hit",
                FearSpecial.BreakConcentration => "remove an extra prepaid scan turn",
                FearSpecial.PlayerStunFaith or FearSpecial.PlayerStunItems =>
                    $"lock {(move == FearSpecial.PlayerStunFaith ? "Faith abilities" : "items")} for {(battle.IsBoss ? "1d4 turns" : "1 turn")}",
                FearSpecial.EmberBrand => $"inflict {tier} Burning",
                FearSpecial.FalseTestimony when battle.ArmedFaithTarget != null => $"lock {battle.ArmedFaithTarget} next turn",
                _ => amount > 0 ? $"{amount} HP hit" : null
            };
            return $"{label}{(outcome == null ? "" : $": {outcome}")}.\nAnswer {tier} or higher to stop it.";
        }

        private string EnemyInterruptHint(QuestionDifficulty difficulty)
        {
            string hint = string.Empty;
            if(battle.ArmedSpecial==FearSpecial.PincerStrike) hint="\nCorrect: evade the pincer";
            else if (battle.CanInterruptArmedSpecial(difficulty))
                hint = "\nCorrect: interrupt";
            else if (FearSpecials.CanInterrupt(battle.ArmedSpecial))
            {
                int remaining = battle.RemainingArmedEffect(difficulty, run);
                hint = battle.ArmedSpecial switch
                {
                    FearSpecial.Renewal => $"\nCorrect: enemy heals {remaining} HP",
                    FearSpecial.Shakedown => $"\nCorrect: lose up to {Mathf.Min(remaining, battle.Faith)} Faith",
                    _ => remaining > 0 ? $"\nCorrect: take a {remaining} HP counter" : "\nCorrect: special still lands"
                };
            }
            if (battle.Burning && difficulty >= battle.BurningTier)
                hint += "\nCorrect: douse Burning";
            return hint;
        }


        private string EnemySpecialFeedback()
        {
            string text = battle.LastSpecialUsed == FearSpecial.None ? string.Empty
                : $"\n{FearSpecials.Name(battle.LastSpecialUsed)} used ({battle.LastFearCost} Fear).";
            if (battle.LastAdvancedEffect != null)
                text += "\n" + battle.LastAdvancedEffect;
            if (battle.LastMiracleDamage > 0)
                text += $"\nWorking of Miracles reflected {battle.LastMiracleDamage} HP.";
            if (battle.LastFaithStolen > 0)
                text += $"\n{battleEnemyName} stole {battle.LastFaithStolen} Faith.";
            if (battle.LastEnemyHealing > 0)
                text += $"\n{battleEnemyName} recovered {battle.LastEnemyHealing} HP.";
            if (battle.LastSpecialDamage > 0 && battle.LastIncomingDamage > 0)
                text += $"\nCounterattack: {battle.LastSpecialDamage} HP before defenses.";
            if (battle.LastFaithLock != null)
                text += $"\n{battle.LastFaithLock} locked for the next turn.";
            if (battle.LastEnemyStunRoll > 0)
                text += $"\nStun roll: {battle.LastEnemyStunRoll}. No enemy Fear for {battle.EnemyStunTurns} " +
                    (battle.EnemyStunTurns == 1 ? "turn." : "turns.");
            if (battle.LastSpecialUsed == FearSpecial.EmberBrand)
                text += $"\nBurning: a correct {DifficultyName(battle.BurningTier)} or higher answer puts it out.";
            if (battle.LastPassiveTechnique == CombatTechnique.DivineIntervention && battle.LastBurnDamage == 0 && battle.Burning &&
                battle.LastIncomingDamage == 0)
                text += "\nDivine Intervention protected you from the flame.";
            if (battle.LastBurnExtinguished)
                text += "\nThe flame goes out.";
            else if (battle.LastBurnDamage > 0)
                text += $"\nBurning dealt {battle.LastBurnDamage} HP.";
            if (battle.LastSpecialDamage > 0 && battle.PendingDamage > 0)
                text += "\nYou can choose a defense after continuing.";
            return text;
        }
    }
}
