using System;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        private FearSpecial lastSpentSpecial;
        private string armedFaithTarget;
        private string queuedFaithLock;
        private bool queuedBurnDamage;

        public bool Burning { get; private set; }
        public QuestionDifficulty BurningTier { get; private set; }
        public string LockedFaithAbility { get; private set; }
        public string ArmedFaithTarget => armed ? armedFaithTarget : null;
        public string LastFaithLock { get; private set; }
        public int LastSpecialDamage { get; private set; }
        public int LastEnemyHealing { get; private set; }
        public int LastBurnDamage { get; private set; }
        public bool LastBurnExtinguished { get; private set; }

        public bool IsFaithAbilityLocked(string name) => name == LockedFaithAbility;

        public int ArmedEffectAmount(BoardRun run) => ArmedSpecial == FearSpecial.Renewal
            ? FearSpecials.RenewalAmount : FearSpecials.StrikeAmount(ArmedSpecial) + PitchBonus(ArmedSpecial, run);

        public int RemainingArmedEffect(QuestionDifficulty answered, BoardRun run)
        {
            int amount = ArmedEffectAmount(run);
            return answered >= FearSpecials.RequiredTier(ArmedSpecial) ? 0 : Math.Max(0, amount - QuestionDamage(answered));
        }

        private bool FitsFearRoll(FearSpecial move, bool counterOnly, int available,
            Func<QuestionDifficulty, bool> hasTierAtLeast, Func<bool> hasExpandedQuestion)
        {
            bool strike = FearSpecials.StrikeAmount(move) > 0;
            if (FearSpecials.Cost(move) > available || (IsBoss && move == lastSpentSpecial) ||
                (!IsBoss && strike != counterOnly) || (move == FearSpecial.EmberBrand && Burning))
                return false;
            if ((strike || move == FearSpecial.Renewal) && hasTierAtLeast != null &&
                !hasTierAtLeast(FearSpecials.RequiredTier(move)))
                return false;
            if (move == FearSpecial.Renewal && EnemyHealth == EnemyMaxHealth)
                return false;
            return move != FearSpecial.FalseTestimony || (IsBoss
                ? FindFaithTarget() != null : hasExpandedQuestion?.Invoke() != false);
        }

        private string FindFaithTarget()
        {
            for (int slot = 1; slot <= HeroOccupations.ActionCount(Occupation, heroLevel); slot++)
            {
                if (CanAffordAction(slot))
                    return HeroOccupations.Action(Occupation, slot, heroLevel).Name;
            }
            if (CanProtect(1))
                return HeroOccupations.Defense(Occupation, heroLevel).Name;
            foreach (var move in new[] { CombatTechnique.DoubleStrike, CombatTechnique.Fieldcraft,
                CombatTechnique.ImprovedFieldcraft, CombatTechnique.DivineIntervention })
            {
                if (CanActivateSustained(move))
                    return HeroOccupations.SustainedAbility(move).Name;
            }
            return null;
        }

        private bool PayForSpecial(BoardRun run)
        {
            if (run == null)
                return false;
            int cost = FearSpecials.Cost(special);
            int local = Math.Min(cost, localFear);
            if (!run.TrySpendFear(cost - local, cost))
                return false;
            localFear -= local;
            LastSpecialUsed = special;
            AdvanceSpecial(reschedule: IsBoss);
            return true;
        }

        private void ClearUnresolvedSpecial()
        {
            if (!armed)
                return;
            LastSpecialAvoided = special;
            AdvanceSpecial(reschedule: true);
        }

        private bool ResolveReducedSpecial(QuestionDifficulty difficulty, BoardRun run)
        {
            int amount = RemainingArmedEffect(difficulty, run);
            if (amount <= 0 || !PayForSpecial(run))
                return false;
            if (LastSpecialUsed == FearSpecial.Renewal)
                HealEnemy(amount);
            else
            {
                LastSpecialDamage = amount;
                if (IsFire(LastSpecialUsed))
                    run.PitchMarked = false;
            }
            return true;
        }

        private void HealEnemy(int amount)
        {
            LastEnemyHealing = Math.Min(EnemyMaxHealth - EnemyHealth, amount);
            EnemyHealth += LastEnemyHealing;
        }

        private void QueueBurn(bool burningAtStart, bool correct, QuestionDifficulty difficulty, int burnRoll)
        {
            if (EnemyHealth == 0)
            {
                Burning = false;
                return;
            }
            if (!burningAtStart)
                return;
            bool extinguished = (correct && difficulty >= BurningTier) || burnRoll is >= 0 and < 25;
            LastBurnExtinguished = extinguished;
            Burning = !extinguished;
            queuedBurnDamage = !extinguished;
        }

        private void FinishQuestionEffects()
        {
            if (queuedBurnDamage && WarriorHealth > 0 && EnemyHealth > 0)
            {
                int healthBeforeBurn = WarriorHealth;
                TakeDamage(1, ongoing: true);
                LastBurnDamage = healthBeforeBurn - WarriorHealth;
            }
            queuedBurnDamage = false;
            LockedFaithAbility = queuedFaithLock;
            queuedFaithLock = null;
            if (WarriorHealth == 0 || EnemyHealth == 0)
                Burning = false;
        }
    }
}
