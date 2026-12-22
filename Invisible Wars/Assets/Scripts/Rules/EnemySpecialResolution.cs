using System;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        private FearSpecial lastSpentSpecial;
        private string armedFaithTarget;
        private string queuedFaithLock;
        private bool queuedChainSnare, chainSnareLock;
        internal bool ChainSnared => chainSnareLock && LockedFaithAbility != null && !IsFinished;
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
            localFear = TableMinion ? Math.Min(fearCapacity, localFear + LastShakenTransfer) : localFear + LastShakenTransfer;
            ShakenQuestions--;
        }

        internal ChestResistance Resistance { get; set; }
        internal int BurnStrength { get; set; } = 1;
        private int activeBurnDamage = 1;
        internal bool HasEmberMantle { get; set; }
        private int mantleQuestions;
        private bool mantleCool;
        internal int WallIgnitionChance => EnemyChance(FearSpecials.WallBurnChance(ActivePitchWall));
        internal int MantleRemaining => mantleQuestions;
        internal bool MantleHot => HasEmberMantle && !mantleCool;
        internal bool LastMantleIgnited { get; private set; }

        private void ResolveEmberMantle(bool contact, bool alreadyBurning)
        {
            LastMantleIgnited = false;
            if (!HasEmberMantle) return;
            if (MantleHot && contact && EnemyHealth > 0 && WarriorHealth > 0 && !alreadyBurning &&
                !Burning && !RejectStatus && RandomIndex?.Invoke(100) < EnemyChance(25))
            {
                Burning = LastMantleIgnited = true;
                BurningTier = QuestionDifficulty.Hard;
                activeBurnDamage = 1;
            }
            if (mantleQuestions == 0)
                mantleQuestions = RollMantleDuration();
            if (--mantleQuestions == 0)
            {
                mantleCool = !mantleCool;
                mantleQuestions = RollMantleDuration();
            }
        }
        private int RollMantleDuration()
        {
            int sides = heroLevel >= 5 ? 6 : 4;
            return 1 + Math.Clamp(RandomIndex?.Invoke(sides) ?? 0, 0, sides - 1);
        }

        internal int RampartHealth { get; private set; }
        internal int LastRampartBlock { get; private set; }

        private int ThroughRampart(int incoming,bool heroStrike=false)
        {
            if(spearAttack&&heroStrike)return incoming; // Bypass this impact without destroying the protection.
            if (ChargingQuestions > 0 && !BypassesGuard && !piercingSpear)
            {
                int block = Math.Min(incoming,Math.Max(0,2-LastChargeBlock));
                LastChargeBlock += block;
                incoming -= block;
            }
            int absorbed = Math.Min(incoming, RampartHealth);
            RampartHealth -= absorbed;
            LastRampartBlock += absorbed;
            return incoming - absorbed;
        }

        internal FearSpecial ActivePitchWall { get; private set; }
        internal int PitchWallTurns { get; private set; }
        internal bool LastPitchIgnited { get; private set; }

        private void ResolvePitchCrossing(bool crossed, bool alreadyBurning)
        {
            LastPitchIgnited = false;
            if (PitchWallTurns <= 0) return;
            PitchWallTurns--;
            if (crossed && EnemyHealth > 0 && WarriorHealth > 0 && !alreadyBurning && !Burning &&
                !RejectStatus && RandomIndex?.Invoke(100) < WallIgnitionChance)
            {
                Burning = LastPitchIgnited = true;
                BurningTier = QuestionDifficulty.Hard;
                activeBurnDamage = 1;
            }
        }
        private int poisonStrength = 1;
        internal int PoisonDamage => Poisoned ? poisonStrength - (AbsorbArmor == null && Resistance == ChestResistance.Poison ? 1 : 0) : 0;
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
            (!FearSpecials.IsDirect(ArmedSpecial) || Defending) &&
            answered >= FearCounterTier;

        public int RemainingArmedEffect(QuestionDifficulty answered, BoardRun run)
        {
            if (FearSpecials.IsDirect(ArmedSpecial)) return CanInterruptArmedSpecial(answered) ? 0 : FearSpecials.StrikeAmount(ArmedSpecial);
            int amount = ArmedEffectAmount(run);
            return amount == 0 || CanInterruptArmedSpecial(answered) ? 0 : Math.Max(1, amount - QuestionDamage(answered));
        }

        private bool FitsFearRoll(FearSpecial move, bool counterOnly, int available,
            Func<QuestionDifficulty, bool> hasTierAtLeast, Func<bool> hasExpandedQuestion)
        {
            if (ShockRank > 0 && (move is FearSpecial.LightningStorm or FearSpecial.LightningStormII ||
                FearSpecials.CanInterrupt(move) && !CanChooseAdvancedTier(FearCounterTier))) return false;
            if (FearSpecials.IsDirect(move) && (fearQuestions < nextDirectQuestion || action != 0 || Defending ||
                committedAdvanced != AdvancedSkill.None || immediateFaithSpent != 0 || move == FearSpecial.ChainSnare && ChainTarget() == null)) return false;
            if (IsField(move) && !CanRaiseField(move) || move == FearSpecial.PitchToss && PitchQuestions > 0) return false;
            if ((FearSpecials.IsPitchWall(move) && PitchWallTurns > 0) || (move == FearSpecial.FireCurse && CurseTurns > 0)) return false;
            if (move == FearSpecial.GatherDread && localFear > fearCapacity-3) return false;
            bool strike = FearSpecials.StrikeAmount(move) > 0;
            if (move == FearSpecial.EarthRampart && RampartHealth > 0 || move == blockedMove || faithGiftActive && !IsBoss && !IsGuard(move) ||
                (move is FearSpecial.PlayerStunFaith or FearSpecial.PlayerStunItems) && (FaithSkillsDisabled || ItemsDisabled) ||
                GiftFearCost(move) > available || (IsBoss && move == lastSpentSpecial) ||
                (!fearRank.HasValue && !IsBoss && strike != counterOnly) || (move == FearSpecial.EmberBrand && Burning) ||
                (move == FearSpecial.Shaken && ShakenQuestions > 0) || (move == FearSpecial.Shakedown && Faith == 0))
                return false;
            if (FearSpecials.CanInterrupt(move) && hasTierAtLeast != null &&
                !hasTierAtLeast(FearCounterTier))
                return false;
            if (move == FearSpecial.Renewal && EnemyHealth == EnemyMaxHealth)
                return false;
            return move != FearSpecial.FalseTestimony || (IsBoss
                ? FindFaithTarget() != null : hasExpandedQuestion?.Invoke() != false);
        }

        private string ChainTarget()
        {
            for (int slot=1;slot<=HeroOccupations.ActionCount(Occupation,heroLevel);slot++)
                if (CanAffordAction(slot) && (HeroOccupations.ActionDamageBonus(Occupation,slot,heroLevel)>0 ||
                    HeroOccupations.ActionTechnique(Occupation,slot)==CombatTechnique.CallFireDown))
                    return HeroOccupations.Action(Occupation,slot,heroLevel).Name;
            return null;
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

        internal bool CanSwapQuestion(BoardRun run) => QuestionEffect == FearSpecial.CheapShot && Turn == BattleTurn.AttackQuestion;

        internal bool SpendCheapShot(BoardRun run)
        {
            if (!CanSwapQuestion(run)) return false;
            QuestionEffect = FearSpecial.None;
            return true;
        }

        internal int CurseTurns { get; private set; }
        internal bool CursePrimed { get; private set; }
        internal bool WallFollowUpReady => PitchWallTurns > 0 && PitchWallTurns == FearSpecials.WallTurns(ActivePitchWall) - 1;

        internal bool ThrowStickyPitch(BoardRun run)
        {
            if (ArmedSpecial != FearSpecial.PitchToss || !PayForSpecial(run)) return false;
            if (!RejectStatus) { Waterlogged = false; PitchQuestions = 2; }
            return true;
        }

        private bool PayForSpecial(BoardRun run)
        {
            if (run == null)
                return false;
            var move = ArmedSpecial;
            int cost = GiftFearCost(move);
            if (!TrySpendEnemyFear(run, cost)) return false;
            LastSpecialUsed = move;
            LastFearCost = cost;
            if (sharedCounter != FearSpecial.None)
                sharedSpent.Add(sharedCounter);
            AdvanceSpecial(reschedule: assignedFear != null || fearRank >= FearRank.Lieutenant || IsBoss || move is FearSpecial.PincerStrike or FearSpecial.CoveringGuard);
            return true;
        }

        private bool TrySpendEnemyFear(BoardRun run, int cost)
        {
            if (run == null) return false;
            if (Tabletop)
            {
                if (cost < 0 || cost > localFear) return false;
                localFear -= cost;
                return true;
            }
            int worldContribution = Math.Min(cost, Math.Min(3, run.Fear / 10));
            int local = Math.Min(cost - worldContribution, localFear);
            if (!run.TrySpendFear(cost - local, cost))
                return false;
            localFear -= local;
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
            if (FearSpecials.IsDirect(move))
            {
                string skill = armedFaithTarget;
                if (!PayForSpecial(run)) return false;
                if (correct && Defending && (difficulty >= FearCounterTier || move is FearSpecial.ChillingRain or FearSpecial.ChillingRainII or FearSpecial.CargoNet or FearSpecial.AshShower))
                {
                    LastSpecialAvoided = move;
                    return true;
                }
                LastSpecialDamage = FearSpecials.StrikeAmount(move);
                if (!RejectStatus)
                {
                    if (move is FearSpecial.ChillingRain or FearSpecial.ChillingRainII) ChillRate = move == FearSpecial.ChillingRainII ? 30 : 20;
                    if (move == FearSpecial.CargoNet) Netted = true;
                    if (move == FearSpecial.AshShower) AshCovered = true;
                    if (move is FearSpecial.LightningStorm or FearSpecial.LightningStormII)
                        pendingShock = correct && Defending && Occupation != HeroOccupation.FutureWarrior ? 0 : move == FearSpecial.LightningStormII ? 2 : 1;
                }
                if (move == FearSpecial.Undertow && !RejectStatus) { Waterlogged = true; PitchQuestions = 1; }
                if (move == FearSpecial.ChainSnare && !RejectStatus)
                {
                    LastFaithLock = queuedFaithLock = skill;
                    queuedChainSnare = skill != null;
                }
                return true;
            }
            if (correct && move == FearSpecial.StormField && (RangedAttack || Defending)) return false;
            if (FearSpecials.GuardAmount(move) > 0 || move == FearSpecial.CoverWeakSpot) return false;
            if (move == FearSpecial.None || correct && CanInterruptArmedSpecial(difficulty) ||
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
                case FearSpecial.FieryFurnace:
                case FearSpecial.DeepFreeze:
                    if (CanRaiseField(move)) EnvironmentMove = move;
                    break;
                case FearSpecial.BrineMist: if (!RejectStatus) { Waterlogged = true; PitchQuestions = 2; } break;
                case FearSpecial.PitchToss: if (!RejectStatus) { Waterlogged = false; PitchQuestions = 2; } break;
                case FearSpecial.TwistedWords: PaidTwistedFear = LastFearCost; QuestionEffect = move; break;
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
                        BurningTier = FearCounterTier;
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
                case FearSpecial.PitchMark: if (!RejectStatus) { PitchSuppressed = false; run.PitchMarked = true; } break;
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
            bool extinguished = (correct && difficulty >= BurningTier) || burnRoll >= 0 && burnRoll < HeroChance("Extinguish", 25);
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
                LastBurnResisted = AbsorbArmor != null ? AbsorbArmor(activeBurnDamage, ChestResistance.Burn) : Resistance == ChestResistance.Burn ? 1 : 0;
                TakeDamage(activeBurnDamage - LastBurnResisted, ongoing: true);
                LastBurnDamage = healthBeforeBurn - WarriorHealth;
            }
            queuedBurnDamage = false;
            chainSnareLock = queuedChainSnare;
            queuedChainSnare = false;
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
