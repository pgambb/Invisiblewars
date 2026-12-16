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
        private static bool IsTableWeapon(FearSpecial move) =>
            move != FearSpecial.DreadBlade && move != FearSpecial.CounterStrike &&
            (FearSpecials.StrikeAmount(move) > 0 || move == FearSpecial.VenomArrow);
        internal bool QueueTableWeapon(FearSpecial move, out string message)
        {
            if (!IsTableWeapon(move))
            {
                message = "This move uses legacy timing. Choose a direct weapon strike.";
                return false;
            }
            nextTableMove = move;
            message = $"{FearSpecials.Name(move)} queued for the next enemy action.";
            return true;
        }
        internal int TableGuard => Math.Min(4, 1 + (int)(fearRank ?? FearRank.Minion) + (level >= 8 ? 1 : 0));
        internal int EnemySoak => (IsBoss || level >= 8) ? 1 : 0;
        internal int TableStrikeBonus => AttackTrainingBonus;
        internal int HeroCriticalMultiplier { get; set; } = 2;
        internal bool LastTableCritical { get; private set; }
        private int secondStrikeBaseDamage;
        internal bool TableDoubleStrikePrimed => DoubleStrikeActive || interpretation == 3;
        internal bool PredictTableCritical(QuestionDifficulty tier) => Tabletop && !EnemyAction &&
            action == 0 && committedAdvanced == AdvancedSkill.None && capturedMove == FearSpecial.None &&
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
        internal void StartTabletop(bool earnFaith, BoardRun run)
        {
            Tabletop = true;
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
            var eligible = assignedFear?.Where(m => IsTableWeapon(m) && GiftFearCost(m) <= AvailableFear(run)).ToArray();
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
                    IncomingWeapon += FearSpecials.StrikeAmount(move);
                }
            }
            TableDodge = !CanTableBlock || Occupation == HeroOccupation.BibleScholar;
        }
        internal int PreviewTableLoss(int tier, bool dodge) => DefenseLoss(EnemyStrike, IncomingWeapon,
            tier + (dodge ? DodgeBonus : ParryBonus), true, dodge, ArmorUpgrade);

        internal string ResolveTabletop(bool correct, QuestionDifficulty tier, BoardRun run)
        {
            int value = (int)tier + 1;
            LastTableDefense = EnemyAction;
            LastTableMove = TableMove;
            LastTableDodged = EnemyAction && TableDodge;
            LastTableAvoided = false;
            LastTableCritical = false;
            string message;
            if (EnemyAction)
            {
                LastDefended = true;
                int defense = value + (TableDodge ? DodgeBonus : ParryBonus);
                LastTableAvoided = correct && defense >= EnemyStrike;
                int loss = DefenseLoss(EnemyStrike, IncomingWeapon, defense, correct, TableDodge, ArmorUpgrade);
                int before = WarriorHealth;
                int absorbed = Math.Min(loss, TemporaryHealth);
                TemporaryHealth -= absorbed;
                if (loss > absorbed && hedgeReady) { loss--; hedgeReady = false; }
                LastHeroHitDamage = 0;
                if (!LastTableAvoided && !RejectStatus && TableMove is (FearSpecial.LightningStorm or FearSpecial.LightningStormII))
                    pendingShock = TableMove == FearSpecial.LightningStormII ? 2 : 1;
                TakeDamage(loss - absorbed);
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
                message = $"{(LastTableAvoided ? (TableDodge ? "Dodged" : "Blocked") : correct && !TableDodge ? "Partial parry" : "Hit")}. Lost {before - WarriorHealth} HP.";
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
            if (EnemyHealth <= 0 || WarriorHealth <= 0) Turn = NextTurn();
            else if (--actionsLeft == 0) BeginTableRound(run);
            else { EnemyAction = !EnemyAction; PrepareTableAction(run); }
            return message;
        }
    }
}
