using System;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        private FearSpecial lastSpentSpecial;
        private string armedFaithTarget;
        private string queuedFaithLock;
        private bool queuedBurnDamage;

        public int ShakenQuestions { get; private set; }
        public int ShakenBudget => 4 + level / 4;
        public int LastShakenTransfer { get; private set; } = -1;

        private void ResolveShakenTick(bool activeAtStart)
        {
            LastShakenTransfer = -1;
            if (!activeAtStart || ShakenQuestions == 0 || EnemyHealth == 0 || WarriorHealth == 0)
                return;
            int amount = ShakenBudget / 4;
            if (ShakenQuestions <= ShakenBudget % 4)
                amount++;
            LastShakenTransfer = Math.Min(amount, Faith);
            Faith -= LastShakenTransfer;
            localFear += LastShakenTransfer;
            ShakenQuestions--;
        }

        internal ChestResistance Resistance { get; set; }
        internal int BurnStrength { get; set; } = 1;
        private int activeBurnDamage = 1;
        internal bool HasEmberMantle { get; set; }
        private int mantleQuestions;
        internal bool MantleHot => HasEmberMantle && mantleQuestions % 2 == 0;
        internal bool LastMantleIgnited { get; private set; }

        private void ResolveEmberMantle(bool contact, bool alreadyBurning)
        {
            LastMantleIgnited = false;
            if (!HasEmberMantle) return;
            if (MantleHot && contact && EnemyHealth > 0 && WarriorHealth > 0 && !alreadyBurning &&
                !Burning && !RejectStatus && RandomIndex?.Invoke(100) < 25)
            {
                Burning = LastMantleIgnited = true;
                BurningTier = QuestionDifficulty.Hard;
                activeBurnDamage = 1;
            }
            mantleQuestions++;
        }
        private int poisonStrength = 1;
        internal int PoisonDamage => Poisoned ? poisonStrength - (Resistance == ChestResistance.Poison ? 1 : 0) : 0;
        internal int LastBurnResisted { get; private set; }
        internal int LastPoisonResisted { get; private set; }

        public bool Burning { get; private set; }
        public QuestionDifficulty BurningTier { get; private set; }
        public string LockedFaithAbility { get; private set; }
        public string ArmedFaithTarget => armed ? armedFaithTarget : null;
        public string LastFaithLock { get; private set; }
        public int LastSpecialDamage { get; private set; }
        public int LastEnemyHealing { get; private set; }
        public int LastFaithStolen { get; private set; }
        public int LastBurnDamage { get; private set; }
        public bool LastBurnExtinguished { get; private set; }
        public int EnemyStunTurns { get; private set; }
        public int LastEnemyStunRoll { get; private set; }

        public bool IsFaithAbilityLocked(string name) => FaithSkillsDisabled || name == LockedFaithAbility;

        public int ArmedEffectAmount(BoardRun run) => ArmedSpecial switch
        {
            FearSpecial.Renewal => FearSpecials.RenewalAmount,
            FearSpecial.Shakedown => FearSpecials.ShakedownAmount,
            _ => FearSpecials.StrikeAmount(ArmedSpecial) + PitchBonus(ArmedSpecial, run)
        };

        public bool CanInterruptArmedSpecial(QuestionDifficulty answered) => FearSpecials.CanInterrupt(ArmedSpecial) &&
            (answered >= FearSpecials.RequiredTier(ArmedSpecial) || ArmedSpecial == FearSpecial.ReadTheRhythm &&
                answered >= QuestionDifficulty.Medium && answered != lastTier);

        public int RemainingArmedEffect(QuestionDifficulty answered, BoardRun run)
        {
            int amount = ArmedEffectAmount(run);
            return amount == 0 || CanInterruptArmedSpecial(answered) ? 0 : Math.Max(1, amount - QuestionDamage(answered));
        }

        private bool FitsFearRoll(FearSpecial move, bool counterOnly, int available,
            Func<QuestionDifficulty, bool> hasTierAtLeast, Func<bool> hasExpandedQuestion)
        {
            bool strike = FearSpecials.StrikeAmount(move) > 0;
            if (move == blockedMove || faithGiftActive && !IsBoss && !IsGuard(move) ||
                (move is FearSpecial.PlayerStunFaith or FearSpecial.PlayerStunItems) && (FaithSkillsDisabled || ItemsDisabled) ||
                GiftFearCost(move) > available || (IsBoss && move == lastSpentSpecial) ||
                (!IsBoss && strike != counterOnly) || (move == FearSpecial.EmberBrand && Burning) ||
                (move == FearSpecial.Shaken && ShakenQuestions > 0) || (move == FearSpecial.Shakedown && Faith == 0))
                return false;
            if (move!=FearSpecial.PincerStrike && FearSpecials.CanInterrupt(move) && hasTierAtLeast != null &&
                !hasTierAtLeast(FearSpecials.RequiredTier(move)))
                return false;
            if (move == FearSpecial.Renewal && EnemyHealth == EnemyMaxHealth)
                return false;
            return move != FearSpecial.FalseTestimony || (IsBoss
                ? FindFaithTarget() != null : hasExpandedQuestion?.Invoke() != false);
        }

        private string FindFaithTarget()
        {
            if (CanCallAid) return "Call for Aid";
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

        internal bool CanSwapQuestion(BoardRun run) => ArmedSpecial == FearSpecial.CheapShot &&
            Turn == BattleTurn.AttackQuestion && AvailableFear(run) >= GiftFearCost(FearSpecial.CheapShot);

        internal bool SpendCheapShot(BoardRun run) => CanSwapQuestion(run) && PayForSpecial(run);

        private bool PayForSpecial(BoardRun run)
        {
            if (run == null)
                return false;
            var move = ArmedSpecial;
            int cost = GiftFearCost(move);
            int local = Math.Min(cost, localFear);
            if (!run.TrySpendFear(cost - local, cost))
                return false;
            localFear -= local;
            LastSpecialUsed = move;
            LastFearCost = cost;
            if (sharedCounter != FearSpecial.None)
                sharedSpent.Add(sharedCounter);
            AdvanceSpecial(reschedule: IsBoss || move is FearSpecial.PincerStrike or FearSpecial.CoveringGuard);
            return true;
        }

        private void ClearUnresolvedSpecial()
        {
            if (!armed)
                return;
            LastSpecialAvoided = ArmedSpecial;
            AdvanceSpecial(reschedule: true);
        }

        private bool ResolveArmedSpecial(BoardRun run, QuestionDifficulty difficulty, bool correct, int lockRoll, int faithAtAnswer)
        {
            var move = ArmedSpecial;
            if (correct && move==FearSpecial.PincerStrike) return false;
            if (!FearSpecials.CanInterrupt(move) || correct && CanInterruptArmedSpecial(difficulty) ||
                move == FearSpecial.BreakConcentration && !scanActive)
                return false;
            int amount = correct ? RemainingArmedEffect(difficulty, run) : ArmedEffectAmount(run);
            if (move == FearSpecial.Shakedown)
            {
                amount = Math.Min(amount, Math.Min(faithAtAnswer, Faith));
                if (amount == 0)
                    return false;
            }
            if (move == FearSpecial.Renewal && EnemyHealth == EnemyMaxHealth)
                return false;
            string faithTarget = armedFaithTarget;
            if (!PayForSpecial(run))
                return false;

            if (FearSpecials.StrikeAmount(move) > 0)
            {
                LastSpecialDamage = amount;
                if (IsFire(move))
                    run.PitchMarked = false;
                return true;
            }

            switch (move)
            {
                case FearSpecial.Renewal: HealEnemy(amount); break;
                case FearSpecial.FallenBlade: break;
                case FearSpecial.Shakedown:
                    Faith -= amount;
                    LastFaithStolen = amount;
                    break;
                case FearSpecial.BreakConcentration:
                    scanPrepaid = Math.Max(0, scanPrepaid - 1);
                    break;
                case FearSpecial.PlayerStunFaith:
                case FearSpecial.PlayerStunItems:
                    if (!RejectStatus) queuedGiftLock = IsBoss ? Math.Clamp(lockRoll, 1, 4) : 1;
                    break;
                case FearSpecial.Shaken:
                    if (!RejectStatus) ShakenQuestions = 4;
                    break;
                case FearSpecial.EmberBrand:
                    if (!RejectStatus)
                    {
                        Burning = true;
                        activeBurnDamage = BurnStrength;
                        BurningTier = FearSpecials.RequiredTier(move);
                    }
                    break;
                case FearSpecial.FalseTestimony when IsBoss:
                    if (!RejectStatus) queuedFaithLock = faithTarget;
                    LastFaithLock = queuedFaithLock;
                    break;
                case FearSpecial.VenomArrow:
                case FearSpecial.VenomThorns:
                    if (!RejectStatus)
                    {
                        Poisoned = true;
                        poisonStrength = move == FearSpecial.VenomThorns ? 2 : 1;
                    }
                    break;
                case FearSpecial.PitchMark: if (!RejectStatus) run.PitchMarked = true; break;
                case FearSpecial.RallySaboteurs: run.RallySaboteurs(); break;
                default: if (!RejectStatus) QuestionEffect = move; break;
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
            if (correct && difficulty >= BurningTier)
                NoteStatusCured();
            LastBurnExtinguished = extinguished;
            Burning = !extinguished;
            queuedBurnDamage = !extinguished;
        }

        private void FinishQuestionEffects()
        {
            CompletePlayerLocks();
            if (queuedBurnDamage && WarriorHealth > 0 && EnemyHealth > 0)
            {
                int healthBeforeBurn = WarriorHealth;
                LastBurnResisted = Resistance == ChestResistance.Burn ? 1 : 0;
                TakeDamage(activeBurnDamage - LastBurnResisted, ongoing: true);
                LastBurnDamage = healthBeforeBurn - WarriorHealth;
            }
            queuedBurnDamage = false;
            LockedFaithAbility = queuedFaithLock;
            queuedFaithLock = null;
            if (WarriorHealth == 0 || EnemyHealth == 0)
            {
                Burning = false;
                ShakenQuestions = 0;
            }
        }
    }
}
