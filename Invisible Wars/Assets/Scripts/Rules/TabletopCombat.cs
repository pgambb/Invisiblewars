using System;
using System.Linq;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal bool Tabletop { get; private set; }
        internal bool EarnCombatFaith { get; private set; }
        internal int RoundNumber, HeroInitiative, EnemyInitiative, EnemyStrike, IncomingWeapon;
        internal bool EnemyAction, TableDodge, LastTableDefense, LastTableAvoided, LastTableDodged;
        internal FearSpecial TableMove, LastTableMove;
        private int actionsLeft;
        private FearSpecial nextTableMove;
        private BoardChapter? enemyChapter;
        private int nextVeilRound = 1, ordinaryEnemyStrike;
        private bool defenseDiscernment;
        private bool ChapterTrial => Playtest && IsBoss && fearRank == FearRank.ChapterBoss;
        internal bool VeiledDefense => EnemyAction && !CounterCommitted && TableMove == FearSpecial.VeilOfConfusion;
        internal bool CanReadDefense => Playtest && EnemyAction && !CounterCommitted && !classReaction &&
            Occupation == HeroOccupation.BibleScholar && Turn == BattleTurn.AttackQuestion && !defenseDiscernment && CanAffordAction(1);
        internal bool TryReadDefense()
        {
            if (!CanReadDefense) return false;
            PayFaith(HeroOccupations.Action(Occupation, 1, heroLevel).Cost);
            defenseDiscernment = true;
            return true;
        }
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

        internal int TableGuard => ChapterTrial && enemyChapter.HasValue
            ? (enemyChapter == BoardChapter.Noah ? 3 : 4) - Math.Clamp(heroLevel - IntendedHeroLevel, 0, 2)
            : Math.Min(4, 1 + (int)(fearRank ?? FearRank.Minion) + (level >= 8 ? 1 : 0));
        internal int EnemySoak => !unarmoredFixture && (IsBoss || level >= 8) ? 1 : 0;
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
            return Math.Max(0, weapon * critical + flat - EnemySoak);
        }
        internal bool PredictTableCritical(QuestionDifficulty tier) => Tabletop && (!EnemyAction || CounterCommitted) &&
            (action == 0 || TableRebukeStrike || CommittedTeamSize > 0) && committedAdvanced == AdvancedSkill.None && capturedMove == FearSpecial.None &&
            riposte == 0 && (int)tier + 1 + TableStrikeBonus >= 2 * TableGuard;
        internal int ParryBonus => Occupation == HeroOccupation.FutureWarrior ? 1 : 0;
        internal int DodgeBonus => Occupation == HeroOccupation.BibleScholar ? 1 : 0;
        internal bool CanTableBlock => !FearSpecials.IsOverhead(TableMove) ||
            Occupation == HeroOccupation.FutureWarrior || Occupation == HeroOccupation.ProdigalSon;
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
        private void BeginTableRound(BoardRun run)
        {
            RoundNumber++;
            do { HeroInitiative = RollDie(6); EnemyInitiative = RollDie(6); } while (HeroInitiative == EnemyInitiative);
            actionsLeft = 2;
            EnemyAction = EnemyInitiative > HeroInitiative;
            PrepareTableAction(run);
        }
        private void PrepareTableAction(BoardRun run)
        {
            Turn = EnemyAction ? BattleTurn.AttackQuestion : BattleTurn.ChooseAction;
            TableMove = FearSpecial.None;
            classReaction = false;
            defenseDiscernment = false;
            CounterCommitted = false;
            rebukedMove = FearSpecial.None;
            resistedRebuke = false;
            if (!EnemyAction) return;
            if (EnemyStunTurns > 0)
            {
                EnemyStunTurns--;
                if (--actionsLeft == 0) BeginTableRound(run);
                else { EnemyAction = false; PrepareTableAction(run); }
                return;
            }
            EnemyStrike = RollDie(4) + Math.Min(2, level / 6);
            IncomingWeapon = 2 + level / 4 + (RollEnemyCritical() ? 1 : 0);
            if (ChapterTrial && enemyChapter is BoardChapter.Genesis or BoardChapter.Noah)
                EnemyStrike = Math.Min(3, EnemyStrike);
            ordinaryEnemyStrike = EnemyStrike;
            var candidates = assignedFear;
            if (ChapterTrial && enemyChapter == BoardChapter.Noah)
                candidates = (candidates ?? Array.Empty<FearSpecial>()).Concat(new[] { FearSpecial.FirebrandCharge, FearSpecial.CinderWave }).Distinct().ToArray();
            var eligible = candidates?.Where(m => IsTableWeapon(m) && GiftFearCost(m) <= AvailableFear(run)).ToArray();
            if (ChapterTrial && enemyChapter.HasValue && RoundNumber >= nextVeilRound &&
                GiftFearCost(FearSpecial.VeilOfConfusion) <= AvailableFear(run) &&
                RollDie(100) <= VeilCastChance(level, IntendedHeroLevel, heroLevel))
                eligible = new[] { FearSpecial.VeilOfConfusion };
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
                    IncomingWeapon += FearSpecials.StrikeAmount(move);
                }
            }
            if (Playtest && LeadershipCombat) PrepareReadiness();
            TableDodge = !CanTableBlock || Occupation is HeroOccupation.BibleScholar or HeroOccupation.ProdigalSon;
            bearerCommitted = rescueAccepted = rescueChecked = false;
        }
        private bool classReaction, resistedRebuke;
        private FearSpecial rebukedMove;
        private int shieldBudget;
        internal bool OrdinaryStormBlock => Playtest && !classReaction && !TableDodge && !CounterCommitted &&
            !RejectStatus && TableMove is (FearSpecial.LightningStorm or FearSpecial.LightningStormII);
        internal bool ClassReactionCommitted => classReaction;
        internal bool LastTableBearer { get; private set; }
        internal string ReactionName => Occupation == HeroOccupation.BibleScholar ? "Scriptural Rebuke" : DefenseName;
        private int RebukeCost => HeroOccupations.Action(Occupation, 2, heroLevel).Cost;
        internal bool CanTableClassReaction => Playtest && EnemyAction && Turn == BattleTurn.AttackQuestion && !classReaction && !CounterCommitted && !defenseDiscernment &&
            (Occupation switch {
                HeroOccupation.Minister => Faith >= 1 && !IsFaithAbilityLocked("Light Shield"),
                HeroOccupation.ProdigalSon => false,
                HeroOccupation.BibleScholar => FearSpecials.CanInterrupt(TableMove) && !RebukeAttempted && CanAffordAction(2),
                _ => false
            });
        internal string ClassReactionOffer => Occupation switch {
            HeroOccupation.Minister => $"Light Shield · on correct: half tier (round up) + up to {DefenseBudget(Faith)} Faith",
            HeroOccupation.ProdigalSon => $"Shield Bearer · 1 Faith now · absorb up to {AllyShield} HP",
            HeroOccupation.BibleScholar => $"Scriptural Rebuke · {RebukeCost} Faith now · {RebukeChance}% interrupt",
            _ => string.Empty
        };
        internal string ReactionStatus => !classReaction ? "" : resistedRebuke ? "Rebuke resisted · dodge" :
            rebukedMove != FearSpecial.None ? $"{FearSpecials.Name(rebukedMove)} interrupted · dodge basic strike" : ReactionName;
        internal bool TryTableClassReaction()
        {
            if (!CanTableClassReaction) return false;
            if (Occupation == HeroOccupation.Minister) shieldBudget = DefenseBudget(Faith);
            else if (Occupation == HeroOccupation.ProdigalSon)
            {
                if (!TryCallAid()) return false;
                Turn = BattleTurn.AttackQuestion;
                Readied = aidCalled = false; // This call is spent on the announced strike.
            }
            else
            {
                PayFaith(RebukeCost);
                resistedRebuke = !RebukeSucceeds();
                if (!resistedRebuke)
                {
                    rebukedMove = TableMove;
                    IncomingWeapon -= FearSpecials.StrikeAmount(TableMove);
                    EnemyStrike = ordinaryEnemyStrike;
                    TableMove = FearSpecial.None;
                }
            }
            classReaction = true;
            TableDodge = Occupation == HeroOccupation.BibleScholar;
            return true;
        }
        private int TableLoss(int tier, bool correct, bool dodge, out int paid, out int protectedHp, bool previewLightShield = false)
        {
            int defense = tier + (dodge ? DodgeBonus : ParryBonus);
            int damage = DefenseLoss(EnemyStrike, IncomingWeapon, defense, correct, dodge, 0);
            paid = protectedHp = 0;
            if ((classReaction || previewLightShield) && Occupation == HeroOccupation.Minister && correct)
            {
                protectedHp = Math.Min(damage, DefenseBase(tier));
                paid = Math.Min(damage - protectedHp, Math.Min(Faith, previewLightShield && !classReaction ? DefenseBudget(Faith) : shieldBudget));
                protectedHp += paid;
            }
            if (Occupation == HeroOccupation.ProdigalSon && ((correct && !dodge && !CounterCommitted) || rescueAccepted))
                protectedHp = Math.Min(damage, AllyShield);
            return Math.Max(0, damage - protectedHp - ArmorUpgrade);
        }
        internal int PreviewTableLoss(int tier, bool dodge) => TableLoss(tier, true, dodge, out _, out _);
        internal string LightShieldOffer
        {
            get
            {
                var losses = new int[4];
                for (int i = 0; i < losses.Length; i++)
                    losses[i] = TableLoss(i + 1, true, false, out _, out _, true);
                return $"Easy through Very Hard: {string.Join(" / ", losses)} HP on correct. Faith pays for extra protection at impact only.";
            }
        }

        internal int LightShieldPayment(int tier)
        {
            TableLoss(tier, true, false, out int paid, out _, true);
            return paid;
        }

        internal string ClassDefensePreview(int tier)
        {
            int loss = TableLoss(tier, true, TableDodge, out int paid, out int protection);
            return $"{loss} HP loss · {protection} shield · {paid} Faith at impact";
        }

        private bool bearerCommitted, rescueAccepted, rescueOffered, rescueChecked, attackAidPending;
        private BoardRun aidRun;
        internal bool CanChooseBearer => LeadershipCombat && Faith >= 1 && !IsFaithAbilityLocked("Call for Aid");
        internal bool CommitTableDefense()
        {
            if (!EnemyAction || CounterCommitted || Occupation != HeroOccupation.ProdigalSon || TableDodge) return true;
            if (bearerCommitted) return false;
            if (!CanChooseBearer) return false;
            PayFaith(1);
            bearerCommitted = true;
            return true;
        }
        internal bool OfferAidRescue(bool correct)
        {
            if (rescueChecked) return false;
            rescueChecked = true;
            rescueOffered = false;
            if (!Tabletop || !LeadershipCombat || !EnemyAction || CounterCommitted || !TableDodge ||
                correct || bearerCommitted || !CanChooseBearer || CounterHpAtRisk == 0) return false;
            rescueOffered = RollDie(100) <= CallChance;
            return rescueOffered;
        }
        internal bool AcceptAidRescue()
        {
            if (!rescueOffered || !CanChooseBearer) return false;
            rescueOffered = false;
            PayFaith(1);
            rescueAccepted = true;
            return true;
        }
        internal bool AttackAidPending => attackAidPending;
        internal int AttackAidDamage => Math.Min(EnemyHealth, SpiritResists ? (AllyDamage + 1) / 2 : AllyDamage);
        internal string ResolveAttackAid(bool accept)
        {
            if (!attackAidPending) return "";
            attackAidPending = false;
            string result = "";
            if (accept && Faith >= 1 && EnemyHealth > 0)
            {
                PayFaith(1);
                LastAllyDamage = Math.Min(EnemyHealth, ThroughRampart(AttackAidDamage));
                EnemyHealth -= LastAllyDamage;
                LastEnemyHitDamage += LastAllyDamage;
                AllyFollowedUp = true;
                result = $" Call for Aid: {LastAllyDamage} HP; spent 1 Faith.";
            }
            AdvanceTableAction(aidRun);
            aidRun = null;
            return result;
        }

        internal bool CounterCommitted { get; private set; }
        internal bool CanCounter => Playtest && EnemyAction && Turn == BattleTurn.AttackQuestion &&
            !classReaction && !defenseDiscernment && !CounterCommitted && !IsFinished;
        internal int UnopposedLoss => Math.Max(0, IncomingWeapon - ArmorUpgrade);
        internal int CounterHpAtRisk => josephWard || miracleActive ? 0 :
            Math.Clamp(UnopposedLoss - TemporaryHealth - (hedgeReady ? 1 : 0), 0,
                Math.Max(0, WarriorHealth - (InterventionActive ? 1 : 0)));
        internal string ClassReactionCaption => Occupation switch {
            HeroOccupation.BibleScholar => $"Scriptural Rebuke\n<size=72%>{RebukeCost} Faith \u00b7 {RebukeChance}%</size>",
            HeroOccupation.ProdigalSon => "Shield Bearer\n<size=72%>1 Faith</size>",
            _ => ReactionName
        };
        internal bool HarmlessStrike => UnopposedLoss == 0 && !VeiledDefense && (RejectStatus || TableMove is not
            (FearSpecial.LightningStorm or FearSpecial.LightningStormII or FearSpecial.VenomArrow or FearSpecial.Undertow or FearSpecial.ChainSnare));

        internal bool TakeStrikeToCounter(out string impact)
        {
            impact = string.Empty;
            if (!CanCounter) return false;
            CounterCommitted = true;
            impact = ResolveTableImpact(0, false);
            if (WarriorHealth == 0) Turn = BattleTurn.Defeat;
            return true;
        }

        private string ResolveTableImpact(int value, bool correct)
        {
            LastDefended = true;
            int defense = value + (TableDodge ? DodgeBonus : ParryBonus);
            LastTableAvoided = correct && defense >= EnemyStrike;
            int loss = TableLoss(value, correct, TableDodge, out int paid, out int protection);
            if (paid > 0) PayFaith(paid);
            int before = WarriorHealth;
            int absorbed = Math.Min(loss, TemporaryHealth);
            TemporaryHealth -= absorbed;
            if (loss > absorbed && hedgeReady) { loss--; hedgeReady = false; }
            LastHeroHitDamage = 0;
            if (!LastTableAvoided && !RejectStatus && TableMove is (FearSpecial.LightningStorm or FearSpecial.LightningStormII))
                pendingShock = TableMove == FearSpecial.LightningStormII ? 2 : 1;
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
            string message = $"{(LastTableAvoided ? (TableDodge ? "Dodged" : "Blocked") : correct && !TableDodge ? "Partial parry" : "Hit")}. Lost {before - WarriorHealth} HP.";
            if (ShockRank > 0 && TableMove is (FearSpecial.LightningStorm or FearSpecial.LightningStormII))
                message += " " + SkyCondition + ".";
            if (classReaction)
                message = ReactionStatus + ". " + message + (Occupation == HeroOccupation.BibleScholar ? "" :
                    $" Absorbed {protection} HP; spent {(LastTableBearer ? 1 : paid)} Faith.");
            if (bearerCommitted || rescueAccepted) message += $" Shield Bearer absorbed {protection} HP; spent 1 Faith.";
            return message;
        }

        internal string ResolveTabletop(bool correct, QuestionDifficulty tier, BoardRun run)
        {
            if (IsFinished) return "Encounter finished.";
            int value = (int)tier + 1;
            LastTableBearer = EnemyAction && !CounterCommitted && Occupation == HeroOccupation.ProdigalSon && ((bearerCommitted && correct) || rescueAccepted);
            LastTableDefense = EnemyAction && !CounterCommitted;
            LastTableMove = CounterCommitted ? FearSpecial.None : TableMove;
            LastTableDodged = LastTableDefense && TableDodge;
            LastTableAvoided = false;
            LastTableCritical = false;
            if (Playtest) ShockRank = 0; // The restriction applied to the question just answered.
            LastAllyBlock = 0;
            attackAidPending = false;
            string message;
            if (LastTableDefense)
            {
                message = ResolveTableImpact(value, correct);
            }
            else if (!correct || !TableHits(value, TableStrikeBonus, TableGuard))
            {
                LastDefended = false;
                LastEnemyHitDamage = 0;
                LastTableAvoided = true;
                TryResolveQuestion(false, tier, run);
                message = correct ? "Correct answer ? stopped by guard." : "Miss. The enemy gains no extra action.";
            }
            else
            {
                int before = EnemyHealth, previousFaith = Faith;
                LastTableCritical = PredictTableCritical(tier);
                TryResolveQuestion(true, tier, run, RollDie(100)-1, RollDie(100)-1, RollDie(100)-1, RollDie(4), RollDie(100)-1);
                message = $"{(LastTableCritical ? "Critical Hit" : "Strike hits")} for {before - EnemyHealth} HP. Faith {Faith - previousFaith:+0;-0;0}.";
            }
            attackAidPending = LeadershipCombat && !LastTableDefense && correct && !LastTableAvoided &&
                !CounterCommitted && LastTeamSize == 0 && LastEnemyHitDamage > 0 && EnemyHealth > 0 && WarriorHealth > 0 &&
                Faith >= 1 && !IsFaithAbilityLocked("Call for Aid") && RollDie(100) <= CallChance;
            if (attackAidPending) aidRun = run;
            else AdvanceTableAction(run);
            return message;
        }
        private void AdvanceTableAction(BoardRun run)
        {
            if (EnemyHealth <= 0 || WarriorHealth <= 0) Turn = NextTurn();
            else if (--actionsLeft == 0) BeginTableRound(run);
            else { EnemyAction = !EnemyAction; PrepareTableAction(run); }
        }
    }
}
