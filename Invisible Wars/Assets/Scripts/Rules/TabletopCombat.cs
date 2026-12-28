using System;
using System.Linq;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal bool Tabletop { get; private set; }
        internal bool EarnCombatFaith { get; private set; }
        internal int LastDecoyLoss;
        internal bool LastDecoyCritical;
        private bool incomingCritical;
        internal int RoundNumber, EnemyStrike, IncomingWeapon;
        internal readonly InitiativeOrder Order = new();
        internal Func<bool> HasLightweightArmor;

        // Only a round opener can spend these rewards. A weaker counter cannot
        // erase a stronger one, and several counters cannot stack beyond +2.
        internal sealed class InitiativeOrder
        {
            const int Duration = 4;
            internal int NextRoll { get; private set; } = 1;
            internal int HeroRoll { get; private set; }
            internal int EnemyRoll { get; private set; }
            internal int Parry { get; private set; }
            internal bool Lightweight { get; set; }
            internal bool Quickened { get; private set; }
            internal bool Haste { get; private set; }
            internal int Score { get; private set; }
            internal int Answers { get; private set; }
            int correctAnswers;
            double elapsedTotal;
            internal double Accuracy => Answers==0 ? 0 : (double)correctAnswers/Answers;
            internal double MeanElapsed => Answers==0 ? 0 : elapsedTotal/Answers;
            internal int Net => Math.Clamp(Parry + Math.Sign(Score) + (Quickened?1:0) + (Lightweight?1:0) - (Haste?1:0),-2,2);
            internal bool LogBanked { get; private set; }
            internal bool LogWon { get; private set; }
            internal bool HeroFirst => LogWon || HeroRoll > EnemyRoll;

            internal void BankParry(int tier) => Parry = Math.Max(Parry, tier - 2);
            internal void BankLog() => LogBanked = true;

            internal void BankHaste() => Haste = true;

            // The running timer already excludes pauses and applies clock acceleration.
            // Both values are in timer seconds, including any extra time purchased.
            internal void RecordAnswer(TriviaAttempt answer)
            {
                if(answer.IsFinished)RecordAnswer(answer.IsCorrect,answer.HasTimedOut,answer.SecondsAtAnswer,answer.Allowance);
            }

            internal void RecordAnswer(bool correct,bool timeout,double remaining,double allowance)
            {
                if(allowance<=0)return;
                double elapsed=timeout?1:Math.Clamp(1-remaining/allowance,0,1);
                Answers++;
                elapsedTotal+=elapsed;
                if(correct&&!timeout)correctAnswers++;
                Score+=timeout?-2:!correct?-1:elapsed<=.4+1e-9?2:elapsed<=.7+1e-9?1:0;
            }

            internal void BeginRound(int round, Func<int> d6, bool quickened=false)
            {
                if (round < NextRoll) return;
                NextRoll = round + Duration;
                Quickened=quickened;
                int edge=Net;
                do { HeroRoll = d6() + Math.Max(0,edge); EnemyRoll = d6() + Math.Max(0,-edge); } while (HeroRoll == EnemyRoll);
                Score=Answers=correctAnswers=0;
                elapsedTotal=0;
                Haste=false;
                LogWon = LogBanked;
                LogBanked = false;
                Parry = 0;
            }
        }
        internal bool EnemyAction, TableDodge, LastTableDefense, LastTableAvoided, LastTableDodged;
        internal FearSpecial TableMove, LastTableMove;
        private int actionsLeft;
        private FearSpecial nextTableMove;
        private BoardChapter? enemyChapter;
        private int nextVeilRound = 1, ordinaryEnemyStrike, ordinaryWeaponDamage;
        private bool ChapterTrial => Playtest && IsBoss && fearRank == FearRank.ChapterBoss;
        internal bool VeiledDefense => EnemyAction && !CounterCommitted && TableMove == FearSpecial.VeilOfConfusion;
        private static bool IsTableWeapon(FearSpecial move) =>
            move != FearSpecial.DreadBlade && move != FearSpecial.CounterStrike &&
            (FearSpecials.StrikeAmount(move) > 0 || move == FearSpecial.VenomArrow);
        internal bool QueueTableWeapon(FearSpecial move, out string message)
        {
            if (move == FearSpecial.VeilOfConfusion && (!ChapterTrial ||
                RoundNumber + (EnemyAction || actionsLeft == 1 ? 1 : 0) < nextVeilRound))
            {
                message = "Veil requires a playtest chapter boss with its cooldown ready.";
                return false;
            }
            if (move != FearSpecial.VeilOfConfusion && !IsTableWeapon(move))
            {
                message = "This move uses legacy timing. Choose a direct weapon strike.";
                return false;
            }
            nextTableMove = move;
            message = $"{FearSpecials.Name(move)} queued for the next enemy action.";
            return true;
        }
        // Chapter order follows the one-level-per-board progression target.
        private int IntendedHeroLevel => 1 + (int)enemyChapter.Value;
        internal static int VeilCastChance(int enemyLevel, int intendedLevel, int actualHeroLevel)
        {
            int baseChance = Math.Clamp(30 + 5 * (enemyLevel - 5), 15, 75);
            int gap = intendedLevel - actualHeroLevel;
            return Math.Clamp(baseChance + gap * (gap > 0 ? 45 : 5), 15, 95);
        }

        internal int TableGuard => IsPickpocket ? PilfererEvasion : Frogs != null ? 1 : ChapterTrial && enemyChapter.HasValue
            ? (enemyChapter == BoardChapter.Noah ? 3 : 4) - Math.Clamp(heroLevel - IntendedHeroLevel, 0, 2)
            : Math.Min(4, 1 + (int)(fearRank ?? FearRank.Minion) + (ArmoredTier ? 1 : 0) + VeteranGuard);
        // Match the hero's training milestones. Keep early minions and boss scripts unchanged.
        private bool Veteran => Playtest && TableMinion && level >= 9 && opponentType.HasValue;
        private int VeteranGuard => Veteran && level >= 13 && ResistanceToParry(opponentType) >= 10 ? 1 : 0;
        private int VeteranAim => Veteran && ResistanceToParry(opponentType) is >= 0 and < 10 ? 1 : 0;
        private int VeteranSpecial => Veteran && ResistanceToParry(opponentType) < 0 ? 5 : 0;
        // Stagger the level-eight damage increase and armor. Hero attack training starts at nine.
        private bool ArmoredTier => level >= (TableMinion ? 9 : 8);
        internal int EnemySoak => !IsPickpocket && !unarmoredFixture && (IsBoss || ArmoredTier) ? 1 : 0;
        private bool unarmoredFixture;
        internal bool Playtest { get; private set; }
        internal int TableStrikeBonus => AttackTrainingBonus;
        internal int HeroCriticalMultiplier { get; set; } = 2;
        internal bool LastTableCritical { get; private set; }
        private int secondStrikeBaseDamage;
        internal bool TableDoubleStrikePrimed => DoubleStrikeActive || interpretation == 3;
        private bool MinisterRebuke => Occupation == HeroOccupation.Minister && action == 2;
        private bool TableRebukeStrike => MinisterRebuke || CommittedTechnique == CombatTechnique.ScripturalRebuke;
        internal string RebukeBaseDamagePreview(QuestionDifficulty tier)
        {
            if ((action != 0 && !TableRebukeStrike && CommittedTeamSize == 0) ||
                committedAdvanced != AdvancedSkill.None || capturedMove != FearSpecial.None) return "";
            return $"\n{TableBaseDamage(tier)} base damage after soak";
        }

        // Base forecast excludes conditional follow-ups, equipment procs and target wards.
        internal int TableBaseDamage(QuestionDifficulty tier, int techniqueMultiplier = 1)
        {
            int flat = TableRebukeStrike || CommittedTeamSize > 0 ? committedDamageBonus : 0;
            int weapon = (2 + RawDamage(tier) - QuestionDamage(tier) - flat) * techniqueMultiplier
                + AttackTrainingBonus + (BlessedAttacks ? 1 : 0);
            int critical = PredictTableCritical(tier) ? HeroCriticalMultiplier : 1;
            return Math.Max(0, weapon * critical + flat + StrikePower(tier) - StrikeSoak);
        }
        internal bool PredictTableCritical(QuestionDifficulty tier) => Tabletop && (!EnemyAction || CounterCommitted) &&
            (action == 0 || TableRebukeStrike || CommittedTeamSize > 0) && committedAdvanced == AdvancedSkill.None && capturedMove == FearSpecial.None &&
            riposte == 0 && (int)tier + 1 + TableStrikeBonus + SpearStrikeBonus >= 2 * TableGuard;
#if UNITY_EDITOR
        // Per-instance overrides used only by isolated Genesis replay trials.
        private int? trialBlockBonus, trialBlockCapacity;
#endif
        internal int BlockBonus =>
#if UNITY_EDITOR
            trialBlockBonus ??
#endif
            (Occupation == HeroOccupation.FutureWarrior ? 1 : 0);
        internal static int DodgeFor(HeroOccupation hero) => hero == HeroOccupation.BibleScholar ? 1 : 0;
        internal int DodgeBonus => DodgeFor(Occupation);
        internal bool CanTableBlock => true;
        // Provisional equipment capacities, separate from armor and paid class protection.
        internal int BasicBlockCapacity =>
#if UNITY_EDITOR
            trialBlockCapacity ??
#endif
            Occupation switch {
            HeroOccupation.FutureWarrior => 3,
            HeroOccupation.Archaeologist => 2,
            HeroOccupation.Minister => 0,
            _ => 1
        };
        internal string BasicBlockName => Occupation switch {
            HeroOccupation.FutureWarrior => "Shield Block",
            HeroOccupation.BibleScholar => "Staff Block",
            HeroOccupation.Archaeologist => "Cover Block",
            HeroOccupation.Minister => "Take hit",
            _ => "Braced Block"
        };
        internal int LastTableBlockAbsorbed { get; private set; }
        private int BasicBlockLoss(int tier, bool correct, bool dodge)
        {
            if (dodge && !CanTableDodge) dodge = false;
            if (TableParry && !dodge && !CounterCommitted)
                return !correct || Disarming ? IncomingWeapon : Math.Max(Math.Min(1, IncomingWeapon), IncomingWeapon - ParryProtection);
            if (!dodge && Occupation == HeroOccupation.Minister) return IncomingWeapon;
            if(correct&&IncomingAttackKind==TableAttackKind.Projectile)
                return RangedLoss(Occupation,EnemyStrike,IncomingWeapon,tier,bearerCommitted||rescueAccepted);
            int damage = DefenseLoss(EnemyStrike, IncomingWeapon, tier + (dodge ? DodgeBonus : BlockBonus), correct, dodge, 0);
            if (dodge || !correct) return damage;
            // A correct basic Block always catches at least one point of a damaging strike.
            int caught = Math.Min(IncomingWeapon, Math.Min(BasicBlockCapacity, Math.Max(1, IncomingWeapon - damage)));
            return IncomingWeapon - caught;
        }
        internal static bool TableHits(int value, int bonus, int guard) => value + bonus >= guard;
        internal static int DefenseLoss(int strike, int damage, int defense, bool correct, bool dodge, int soak, int partialDivisor = 2)
        {
            int shortfall = strike - defense;
            if (correct && shortfall <= 0) return 0;
            if (correct && !dodge)
                damage = Math.Min(damage, (damage + partialDivisor - 1) / partialDivisor + Math.Max(0, shortfall - 1));
            return Math.Max(0, damage - soak);
        }
        private int RollDie(int faces) => 1 + (RandomIndex?.Invoke(faces) ?? UnityEngine.Random.Range(0, faces));
        internal void StartTabletop(bool earnFaith, BoardRun run, bool playtest = false, bool unarmored = false)
        {
            Tabletop = true;
            Playtest = playtest;
            unarmoredFixture = playtest && unarmored;
            EarnCombatFaith = earnFaith;
            BeginTableRound(run);
        }
        private bool minionRecovering;
        internal static int MinionSpecialChance(int enemyLevel) => enemyLevel switch
        {
            1 => 15, 2 => 20, 3 => 25, <= 5 => 30, <= 10 => 35, <= 14 => 40, _ => 45
        };
        private void BeginTableRound(BoardRun run)
        {
            RoundNumber++;
            FrogRound();
            Order.Lightweight = HasLightweightArmor?.Invoke() == true;
            Order.BeginRound(RoundNumber, () => RollDie(6), Occupation==HeroOccupation.ProdigalSon);
            actionsLeft = 2;
            EnemyAction = !Order.HeroFirst;
            PrepareTableAction(run);
        }
        private void PrepareTableAction(BoardRun run)
        {
            Turn = EnemyAction ? BattleTurn.AttackQuestion : BattleTurn.ChooseAction;
            TableMove = FearSpecial.None;
            TableParry = false;
            tableAidOrder = AdvancedSkill.None;
            poweredDefense = poweredAttack = disruptingBlow = false;
            classReaction = false;
            CounterCommitted = false;
            rebukedMove = FearSpecial.None;
            resistedRebuke = false;
            if (!EnemyAction) return;
            PoisonBeforeAction();
            BurnBeforeAction();
            if(EnemyHealth<=0){Turn=NextTurn();return;}
            if (EnemyStunTurns > 0)
            {
                EnemyStunTurns--;
                if (--actionsLeft == 0) BeginTableRound(run);
                else { EnemyAction = false; PrepareTableAction(run); }
                return;
            }
            if (Frogs != null) { FrogAttack(); return; }
            if (BeginGather(run)) return;
            EnemyStrike = RollDie(4) + Math.Min(2, level / 6) + VeteranAim;
            incomingCritical=RollEnemyCritical();
            IncomingWeapon = 2 + level / 4 + (incomingCritical ? 1 : 0);
            if (ChapterTrial && enemyChapter is BoardChapter.Genesis or BoardChapter.Noah)
                EnemyStrike = Math.Min(3, EnemyStrike);
            ordinaryEnemyStrike = EnemyStrike;
            ordinaryWeaponDamage = IncomingWeapon;
            var candidates = assignedFear;
            if (ChapterTrial && enemyChapter == BoardChapter.Noah)
                candidates = (candidates ?? Array.Empty<FearSpecial>()).Concat(new[] { FearSpecial.FirebrandCharge, FearSpecial.CinderWave }).Distinct().ToArray();
            var eligible = candidates?.Where(m => (IsPickpocket ? CanPilfererDisrupt(m) : IsTableWeapon(m)) && GiftFearCost(m) <= AvailableFear(run)).ToArray();
            if (ChapterTrial && enemyChapter.HasValue && RoundNumber >= nextVeilRound &&
                GiftFearCost(FearSpecial.VeilOfConfusion) <= AvailableFear(run) &&
                RollDie(100) <= VeilCastChance(level, IntendedHeroLevel, heroLevel))
                eligible = new[] { FearSpecial.VeilOfConfusion };
            // Construct test moves below can override the roll and recovery.
            if (TableMinion && eligible != null && eligible.Length > 0 &&
                (minionRecovering || RollDie(100) > MinionSpecialChance(level) + VeteranSpecial))
                eligible = null;
            if (nextTableMove != FearSpecial.None)
            {
                eligible = new[] { nextTableMove };
                localFear += Math.Max(0, GiftFearCost(nextTableMove) - AvailableFear(run));
                nextTableMove = FearSpecial.None;
            }
            if (eligible != null && eligible.Length > 0)
            {
                var move = eligible[RollDie(eligible.Length) - 1];
                if (TrySpendEnemyFear(run, GiftFearCost(move)))
                {
                    TableMove = move;
                    if (move == FearSpecial.VeilOfConfusion) nextVeilRound = RoundNumber + 4;
                    if (ChapterTrial && enemyChapter == BoardChapter.Genesis && move == FearSpecial.HailOfStones)
                        EnemyStrike = 4;
                    if (ChapterTrial && enemyChapter == BoardChapter.Noah)
                    {
                        if (move == FearSpecial.FirebrandCharge) EnemyStrike = 3;
                        if (move == FearSpecial.CinderWave) EnemyStrike = 4;
                    }
                    IncomingWeapon = ChapterTrial && enemyChapter == BoardChapter.Genesis && move == FearSpecial.FallingDebris
                        ? 4 : IncomingWeapon + FearSpecials.StrikeAmount(move);
                }
            }
            if (TableMinion) minionRecovering = TableMove != FearSpecial.None;
            if (Playtest && LeadershipCombat) PrepareReadiness();
            TableDodge = CanTableDodge && Occupation is (HeroOccupation.BibleScholar or HeroOccupation.ProdigalSon or HeroOccupation.Minister);
            bearerCommitted = rescueAccepted = rescueChecked = rescueOffered = false;
        }
        private bool classReaction, resistedRebuke;
        private FearSpecial rebukedMove;
        internal bool OrdinaryStormBlock => Playtest && !classReaction && !TableDodge && !CounterCommitted &&
            !RejectStatus && TableMove is (FearSpecial.LightningStorm or FearSpecial.LightningStormII);
        internal bool ClassReactionCommitted => classReaction;
        internal bool LastTableBearer { get; private set; }
        internal bool LastShieldCast { get; private set; }
        internal string ReactionName => poweredDefense ? PowerDefense.Name :
            Occupation == HeroOccupation.Minister ? "Shield of Faith" :
            Occupation == HeroOccupation.BibleScholar ? "Scriptural Rebuke" : DefenseName;
        private int RebukeCost => HeroOccupations.Action(Occupation, 2, heroLevel).Cost;
        internal bool CanTableClassReaction => (!Gathering || Occupation == HeroOccupation.BibleScholar) && Playtest && EnemyAction && Turn == BattleTurn.AttackQuestion && !classReaction && !CounterCommitted &&
            (Occupation switch {
                HeroOccupation.Minister => Faith >= 1 && !IsFaithAbilityLocked(DefenseName),
                HeroOccupation.ProdigalSon => CanChooseBearer,
                HeroOccupation.BibleScholar => FearSpecials.CanInterrupt(TableMove) && !RebukeAttempted && CanAffordAction(2),
                _ => false
            });
        internal string ClassReactionOffer => Occupation switch {
            HeroOccupation.Minister => LightShieldOffer,
            HeroOccupation.ProdigalSon => $"Shield Bearer · 1 Faith now · absorb up to {AllyShield} HP",
            HeroOccupation.BibleScholar => $"Scriptural Rebuke · {RebukeCost} Faith now · {RebukeChance}% interrupt",
            _ => string.Empty
        };
        internal string ReactionStatus => !classReaction ? "" : resistedRebuke ? "Rebuke resisted - " + (CanTableDodge ? "Dodge" : "Block") :
            rebukedMove != FearSpecial.None ? $"{FearSpecials.Name(rebukedMove)} interrupted - {(CanTableDodge ? "Dodge" : "Block")} remaining strike" : ReactionName;
        internal bool TryTableClassReaction()
        {
            if (!CanTableClassReaction) return false;
            if (Occupation == HeroOccupation.Minister) PayFaith(1);
            else if (Occupation == HeroOccupation.ProdigalSon)
            {
                PayFaith(1);
                bearerCommitted = true; // Paid guardian is an explicit choice, never charged for basic Block.
            }
            else
            {
                PayFaith(RebukeCost);
                resistedRebuke = !RebukeSucceeds();
                if (!resistedRebuke)
                {
                    rebukedMove = TableMove;
                    if (ChapterTrial && enemyChapter == BoardChapter.Genesis && TableMove == FearSpecial.FallingDebris)
                        IncomingWeapon = ordinaryWeaponDamage;
                    else IncomingWeapon -= FearSpecials.StrikeAmount(TableMove);
                    EnemyStrike = ordinaryEnemyStrike;
                    TableMove = FearSpecial.None;
                }
            }
            classReaction = true;
            TableParry = false;
            TableDodge = Occupation == HeroOccupation.BibleScholar && CanTableDodge;
            return true;
        }
        internal Func<int,int> PreviewArmor;
        private int PhysicalLoss(int damage) => Math.Max(0, damage - (PreviewArmor?.Invoke(damage) ?? ArmorUpgrade));
        private bool RiskyParry => TableParry && !Disarming && !CounterCommitted;

        private int TableProtection(int damage, int tier, bool correct, bool dodge)
        {
            int protectedHp = 0;
            if (poweredDefense && correct && (!TableParry || Disarming))
                protectedHp = Math.Min(damage, PowerProtection(tier));
            else if (classReaction && Occupation == HeroOccupation.Minister && correct)
                protectedHp = Math.Min(damage, 2 + DefenseBase(tier) + AttackTrainingBonus);
            if (Occupation == HeroOccupation.ProdigalSon && ((bearerCommitted && correct && !dodge && !CounterCommitted) || rescueAccepted))
                protectedHp = Math.Min(damage, rescueAccepted ? RescueShield : AllyShield);
            return protectedHp;
        }

        internal int PreviewTableLoss(int tier, bool dodge)
        {
            int damage = BasicBlockLoss(tier, true, dodge);
            int loss = PhysicalLoss(damage - TableProtection(damage, tier, true, dodge));
            return RiskyParry && IncomingWeapon > 0 ? Math.Max(1, loss) : loss;
        }
        internal string LightShieldOffer =>
            "Shield of Faith costs 1 Faith on activation. Answer correctly to absorb damage.";


        private bool bearerCommitted, rescueAccepted, rescueOffered, rescueChecked, attackAidPending;
        private BoardRun aidRun;
        internal bool CanChooseBearer => EscortFight==null && LeadershipCombat && Faith >= 1 && !IsFaithAbilityLocked("Call for Aid");
        internal bool CommitTableDefense()
        {
            // Opening a question never charges for the baseline defense. Paid reactions
            // commit once in TryTableClassReaction, before question selection.
            NormalizeTableReaction();
            return !IsFinished && (!EnemyAction || CounterCommitted || TableDodge || TableParry || CanTableBlock);
        }
        internal int BlockAidChance(QuestionDifficulty tier) => CallChance + (tier switch
        {
            QuestionDifficulty.Easy => 5,
            QuestionDifficulty.Medium => 10,
            QuestionDifficulty.Hard => 20,
            QuestionDifficulty.VeryHard => 30,
            _ => throw new ArgumentOutOfRangeException(nameof(tier))
        });

        internal bool OfferAidRescue(bool correct, QuestionDifficulty tier)
        {
            if (Gathering || !Tabletop || !LeadershipCombat || !EnemyAction || CounterCommitted || IsFinished || rescueChecked) return false;
            rescueChecked = true;
            if (bearerCommitted || TableParry || !CanChooseBearer) return false;
            if (TableDodge)
            {
                if (correct || !CanTableDodge || CounterHpAtRisk == 0) return false;
                rescueOffered = RollDie(100) <= CallChance;
            }
            else
            {
                // A successful free Block can still leak damage, particularly against arrows.
                if (!correct || josephWard || miracleActive || (InterventionActive && WarriorHealth <= 1)) return false;
                int loss = PreviewTableLoss((int)tier + 1, false);
                if (loss <= TemporaryHealth + (hedgeReady ? 1 : 0)) return false;
                rescueOffered = RollDie(100) <= BlockAidChance(tier);
            }
            return rescueOffered;
        }
        internal bool AcceptAidRescue(AdvancedSkill order = AdvancedSkill.None)
        {
            if (!rescueOffered || !CanChooseBearer || order != AdvancedSkill.None && !CanAddAidOrder(order, false)) return false;
            rescueOffered = false;
            LastAidFaithSpent = order == AdvancedSkill.None ? 1 : 2;
            LastAidOrder = tableAidOrder = order;
            PayFaith(LastAidFaithSpent);
            rescueAccepted = true;
            return true;
        }
        internal bool AttackAidPending => attackAidPending;
        internal int AttackAidDamage => AttackAidDamageFor(AdvancedSkill.None);
        internal string ResolveAttackAid(bool accept, AdvancedSkill order = AdvancedSkill.None)
        {
            if (!attackAidPending) return "";
            if (accept && (!CanChooseBearer || order != AdvancedSkill.None && !CanAddAidOrder(order, true))) return "";
            attackAidPending = false;
            LastAidFaithSpent = 0;
            LastAidOrder = AdvancedSkill.None;
            string result = "";
            if (accept && Faith >= 1 && EnemyHealth > 0)
            {
                LastAidFaithSpent = order == AdvancedSkill.None ? 1 : 2;
                LastAidOrder = order;
                PayFaith(LastAidFaithSpent);
                CompanionRoll=new AllyRoll(RollDie(4),aidTier,heroLevel,TableGuard,LastEnemyHitDamage>0&&!RangedAttack?1:0);
                int damage=CompanionRoll.Damage(AllyPower(heroLevel)-1,EnemySoak,order==AdvancedSkill.PressTheAttack?1:0);
                LastAllyDamage = Math.Min(EnemyHealth, ThroughRampart(SpiritResists?(damage+1)/2:damage));
                EnemyHealth -= LastAllyDamage;
                LastEnemyHitDamage += LastAllyDamage;
                AllyFollowedUp = true;
                result = $" Call for Aid: {CompanionRoll.Result} · {LastAllyDamage} HP; spent {LastAidFaithSpent} Faith." + (order == AdvancedSkill.None ? "" : $" {AdvancedSkills.Name(order)}.");
            }
            AdvanceTableAction(aidRun);
            aidRun = null;
            return result;
        }

        internal bool CounterCommitted { get; private set; }
        internal bool CanCounter => EscortFight?.Watch!=Tactical.Command.Line && !Gathering && Frogs == null && Playtest && EnemyAction && Turn == BattleTurn.AttackQuestion &&
            !classReaction && !CounterCommitted && !IsFinished;
        internal int UnopposedLoss => PhysicalLoss(IncomingWeapon);
        internal int CounterHpAtRisk => josephWard || miracleActive ? 0 :
            Math.Clamp(UnopposedLoss - TemporaryHealth - (hedgeReady ? 1 : 0), 0,
                Math.Max(0, WarriorHealth - (InterventionActive ? 1 : 0)));
        internal string ClassReactionCaption => Occupation switch {
            HeroOccupation.BibleScholar => $"Scriptural Rebuke\n{RebukeCost} Faith \u00b7 {RebukeChance}%",
            HeroOccupation.ProdigalSon => "Shield Bearer\n1 Faith",
            HeroOccupation.Minister => "Shield of Faith\n1 Faith",
            _ => ReactionName
        };
        internal bool HarmlessStrike => UnopposedLoss == 0 && !VeiledDefense && (RejectStatus ||
            !(IsPickpocket && PilfererDisruption(TableMove)) && TableMove is not
            (FearSpecial.LightningStorm or FearSpecial.LightningStormII or FearSpecial.VenomArrow or FearSpecial.Undertow or FearSpecial.ChainSnare));

        internal bool TakeStrikeToCounter(out string impact)
        {
            impact = string.Empty;
            if (!CanCounter) return false;
            ChapterWave=null;
            EscortFight?.StartChapterAnswer(this);
            CounterCommitted = true;
            impact = ResolveTableImpact(0, false);
            if (WarriorHealth == 0) Turn = BattleTurn.Defeat;
            return true;
        }

        private string ResolveTableImpact(int value, bool correct)
        {
            LastDefended = true;
            LastDecoyLoss=0;
            if(FieldcraftActive && FieldHealth>0 && !CounterCommitted && IncomingWeapon>0 &&
                RollDie(100)<=HeroChance("Fieldcraft",HeroOccupations.FieldcraftChance+(correct&&!TableDodge&&!TableParry?20:0)))
            {
                LastDecoyLoss=Math.Min(FieldHealth,DecoyLoss(IncomingWeapon,FieldcraftImproved));
                FieldHealth-=LastDecoyLoss;
                LastDecoyCritical=incomingCritical;
                LastArmorBlocked=LastHeroHitDamage=0;
                LastTableParryAttempt=LastTableDodged=false;
                if(FieldHealth==0){fieldcraftRank=0;brokenFieldRound=RoundNumber;}
                return $"Decoy lost {LastDecoyLoss} HP. "+(FieldHealth>0?$"{FieldHealth}/6 remaining.":"Destroyed.");
            }
            ResolveDisarm(correct);
            ChapterArea(value,correct);
            if(ChapterWave?.Shared==true||ChapterWave==null&&EscortFight?.CatchChapter(value,correct)==true){
                LastTableAvoided=true;LastHeroHitDamage=LastArmorBlocked=0;LastTableBlockAbsorbed=IncomingWeapon;
                LastTableParryAttempt=LastTableDodged=false;
                return "Shamar intercepted.";
            }
            int afterBlock = BasicBlockLoss(value, correct, TableDodge);
            int protection = TableProtection(afterBlock, value, correct, TableDodge);
            int loss = Math.Max(0, afterBlock - protection);
            bool armorTracksWear = PreviewArmor != null && AbsorbArmor != null;
            if (armorTracksWear && LabBody != null)
            {
                SwarmThreat = IncomingWeapon;
                SwarmPrevented = correct ? IncomingWeapon - afterBlock : 0;
                loss = LabBody(loss);
            }

            // Cover and interception happen before the hit reaches the hero's armor.
            // Lethal rescue still checks the damage left after armor.
            loss = EscortFight?.WardChapter(loss) ?? GuardianIntercept(loss, value, correct);
            LastArmorBlocked = 0;
            if (armorTracksWear)
            {
                int protectable = loss - (RiskyParry && correct ? 1 : 0);
                if (!josephWard && !miracleActive && protectable > 0)
                    LastArmorBlocked = AbsorbArmor(protectable, ChestResistance.None);
                loss -= LastArmorBlocked;
            }
            else if (loss > 0)
            {
                loss = PhysicalLoss(loss);
                if (RiskyParry && correct) loss = Math.Max(1, loss);
            }
            LastTableBlockAbsorbed = !TableDodge && !TableParry && correct && !CounterCommitted
                ? IncomingWeapon - afterBlock + protection : rescueAccepted ? protection : 0;
            LastTableAvoided = correct && afterBlock - protection <= 0;
            LastTableParried = LastTableParryAttempt && correct && !Disarming;
            if (EscortFight == null) loss = GuardianRescue(loss);
            int before = WarriorHealth;
            int absorbed = Math.Min(loss, TemporaryHealth);
            TemporaryHealth -= absorbed;
            if (loss > absorbed && hedgeReady) { loss--; hedgeReady = false; }
            LastHeroHitDamage = 0;
            if (!LastTableAvoided && !RejectStatus && TableMove is (FearSpecial.LightningStorm or FearSpecial.LightningStormII))
                pendingShock = TableMove == FearSpecial.LightningStormII ? 2 : 1;
            ApplyPilfererPressure();
            if (LastTableBearer) LastAllyBlock = protection;
            TakeDamage(loss - absorbed);
            // Contact with a charged weapon can shock through an ordinary block.
            // Hits that cost HP already rolled inside TakeDamage.
            bool contactShock = OrdinaryStormBlock && before == WarriorHealth && correct;
            if (contactShock && RollDie(100) <= ShockChance)
                ShockRank = TableMove == FearSpecial.LightningStormII ? 2 : 1;
            if (!LastTableAvoided && !RejectStatus)
            {
                switch (TableMove)
                {
                    case FearSpecial.VenomArrow: Poisoned = true; break;
                    case FearSpecial.Undertow: Waterlogged = true; PitchQuestions = 1; break;
                    case FearSpecial.ChainSnare:
                        LockedFaithAbility = ChainTarget();
                        chainSnareLock = LockedFaithAbility != null;
                        break;
                }
            }
            string message = $"{(LastTableParried ? "Parried" : LastTableAvoided ? (TableParry ? "Parried" : TableDodge ? "Dodged" : "Blocked") : correct && !TableDodge && !TableParry ? "Partial block" : "Hit")}. Lost {before - WarriorHealth} HP.";
            if (ShockRank > 0 && TableMove is (FearSpecial.LightningStorm or FearSpecial.LightningStormII))
                message += " " + SkyCondition + ".";
            if (classReaction)
                message = ReactionStatus + ". " + message + (Occupation == HeroOccupation.BibleScholar && !poweredDefense ? "" :
                    $" Absorbed {protection} HP; spent {(poweredDefense ? PowerDefense.Cost : bearerCommitted || Occupation == HeroOccupation.Minister ? 1 : 0)} Faith.");
            if (!classReaction && (bearerCommitted || rescueAccepted)) message += $" Shield Bearer absorbed {protection} HP; spent {(rescueAccepted ? LastAidFaithSpent : 1)} Faith.";
            if (rescueAccepted && tableAidOrder != AdvancedSkill.None) message += $" {AdvancedSkills.Name(tableAidOrder)}.";
            return message + ResolveParryCounter(value);
        }

        internal string ResolveTabletop(bool correct, QuestionDifficulty tier, BoardRun run)
        {
            if (IsFinished) return "Encounter finished.";
            if(!CounterCommitted)ChapterWave=null;
            GuardianEvent=null;GuardianStrikeDamage=0;GuardianCaught=false;CompanionRoll=null;PrayerAttempt=false;PrayerGain=0;aidTier=(int)tier+1;
            bool aided=WrongChoicesToRemove>0||HalvesChoices;
            NormalizeTableReaction();
            ResetParryResult();
            braceDelay = poweredDefense && Occupation == HeroOccupation.FutureWarrior ? 5 : 0;
            LastTableParryAttempt = EnemyAction && !CounterCommitted && TableParry;
            int value = (int)tier + 1;
            LastTableBearer = EnemyAction && !CounterCommitted && Occupation == HeroOccupation.ProdigalSon && ((bearerCommitted && correct) || rescueAccepted);
            LastDecoyLoss=0;
            LastTableDefense = EnemyAction && !CounterCommitted;
            LastShieldCast = classReaction && Occupation == HeroOccupation.Minister;
            LastTableMove = CounterCommitted ? FearSpecial.None : TableMove;
            LastTableDodged = LastTableDefense && TableDodge;
            LastTableAvoided = false;
            LastPilfererDodge=false;
            LastTableBlockAbsorbed = 0;
            FireAttempt=FireSucceeded=false;Serpent=null;Array.Clear(PoisonLoss,0,PoisonLoss.Length);
            turnBurn=0;
            LastTableCritical = false;
            if (Playtest) ShockRank = 0; // The restriction applied to the question just answered.
            LastAllyBlock = 0;
            attackAidPending = false;
            BeginSpearAttack(!LastTableDefense&&!PrayerReady,correct);
            string message;
            LastGather = Gathering;
            EscortFight?.StartChapterAnswer(this);
            bool combined=CommittedTeamSize>0;
            if (LastTableDefense)
            {
                // Timeouts arrive as wrong answers. A deliberate counter skips this branch.
                if (Frogs == null && fearRank.HasValue && !correct && localFear < fearCapacity) localFear++;
                message = Frogs == null ? ResolveTableImpact(value, correct) : ResolveSwarm(value, correct, run);
            }
            else if(PrayerReady){
                PrayerAttempt=true;
                LastTableAvoided=!correct;
                TryResolveQuestion(correct,tier,run);
                message=correct?$"Healing Prayer +{PrayerGain} HP":"Healing Prayer failed";
            }
            else if(CommittedTechnique==CombatTechnique.WhiteSerpent){
                LastTableAvoided=!correct;
                TryResolveQuestion(correct,tier,run);
                message=correct?$"White Serpent · {Serpent.Loss} damage"+(Serpent.Poisoned?" · Poisoned":"")+(Serpent.Stunned?" · Stunned":""):"White Serpent failed";
            }
            else if(CommittedTechnique==CombatTechnique.CallFireDown){
                LastTableAvoided=!correct;
                TryResolveQuestion(correct,tier,run);
                message=correct?$"Call Fire Down · {LastEnemyHitDamage} damage":"Invocation Failed";
            }
            else if (!correct || !spearAttack&&!TableHits(value, HitBonus, TableGuard) || !spearAttack&&ReadiedThrow.HasValue&&ThrowBlocked(value))
            {
                LastDefended = false;
                LastEnemyHitDamage = 0;
                LastTableAvoided = true;
                LastPilfererDodge=IsPickpocket && correct && !TableHits(value,HitBonus,TableGuard);
                TryResolveQuestion(false, tier, run);
                message = LastPilfererDodge ? "Correct answer - the Pilferer dodged. A stronger strike beats his dodge threshold." : correct ? "Correct answer ? stopped by guard." : "Miss. The enemy gains no extra action.";
            }
            else
            {
                int before = EnemyHealth, previousFaith = Faith;
                LastTableCritical = PredictTableCritical(tier);
                TryResolveQuestion(true, tier, run, RollDie(100)-1, RollDie(100)-1, RollDie(100)-1, RollDie(4), RollDie(100)-1);
                message = $"{(LastTableCritical ? "Critical Hit" : "Strike hits")} for {before - EnemyHealth} HP. Faith {Faith - previousFaith:+0;-0;0}.";
            }
            if (disruptingBlow && LastEnemyHitDamage > 0)
            {
                int drained = Math.Min(2, Frogs == null ? localFear : Frogs[Target].Fear);
                if (Frogs == null) localFear -= drained;
                else Frogs[Target].Fear -= drained;
                message += $" Drained {drained} Fear.";
            }
            EndSpearAttack();
            if(ChapterWave!=null)message+=" · "+ChapterWave.Summary;
            if(EscortFight!=null)message+=EscortFight.FinishChapter(this,correct,value,combined);
            GuardianFinish(correct,value,aided||Insight>0);Insight=0;
            if(GuardianEvent!=null)message+=" · Elior: "+GuardianEvent;
            if(!LastTableDefense)PilfererEffect=FearSpecial.None;
            else if(PilfererEffect!=FearSpecial.None)message+=" "+PilfererStatus+".";
            if (Gathering) message += " " + ResolveGather(run, correct, tier);
            attackAidPending = EscortFight==null && LeadershipCombat && !LastTableDefense && correct && !LastTableAvoided &&
                !CounterCommitted && (Frogs == null || Frogs[Target].Hp > 0) && LastTeamSize == 0 && LastEnemyHitDamage > 0 && EnemyHealth > 0 && WarriorHealth > 0 &&
                Faith >= 1 && !IsFaithAbilityLocked("Call for Aid") && RollDie(100) <= CallChance;
            if (attackAidPending) aidRun = run;
            else AdvanceTableAction(run);
            if(PoisonLoss.Sum()>0)message+=" · Poison −"+PoisonLoss.Sum();
            if(turnBurn>0)message+=" · Consuming Fire −"+turnBurn;
            return message;
        }
        private void AdvanceTableAction(BoardRun run)
        {
            if (Frogs != null && EnemyHealth > 0)
            {
                if (Frogs[Target].Hp == 0) Target = Array.FindIndex(Frogs, f => f.Hp > 0);
                PrepareChorus();
            }
            if (EnemyHealth <= 0 || WarriorHealth <= 0) Turn = NextTurn();
            else if (--actionsLeft == 0) BeginTableRound(run);
            else { EnemyAction = !LastGather && !EnemyAction; PrepareTableAction(run); }
            EndSustainedOnFinish();
        }
    }
}
