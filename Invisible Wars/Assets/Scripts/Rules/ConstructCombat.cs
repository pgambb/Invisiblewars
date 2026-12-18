#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
using System;

namespace InvisibleWars
{
    internal enum ConstructResource { HeroHealth, HeroFaith, EnemyHealth, EnemyFear, WorldFear }

    public sealed partial class TriviaBattle
    {
        internal bool UnlimitedHeroHp, UnlimitedFaith, UnlimitedEnemyHp, UnlimitedEnemyFear;
        internal System.Collections.Generic.IEnumerable<FearSpecial> ConstructMoves()
        {
            if (assignedFear != null) { foreach (var move in assignedFear) yield return move; yield break; }
            yield return special;
            foreach (var move in remainingSpecials) yield return move;
        }

        internal bool ConstructTwisted => binaryQuestion;
        internal int ConstructEnemyFear => localFear;

        internal void EditConstructResource(BoardRun run, ConstructResource resource, int delta, bool toggle)
        {
            if (IsFinished) return;
            switch (resource)
            {
                case ConstructResource.HeroHealth:
                    if (toggle) UnlimitedHeroHp = !UnlimitedHeroHp;
                    else WarriorHealth = Math.Clamp(WarriorHealth + delta, 0, HeroMaxHealth);
                    break;
                case ConstructResource.HeroFaith:
                    if (toggle)
                    {
                        UnlimitedFaith = !UnlimitedFaith;
                        if (!UnlimitedFaith) Faith = Math.Min(Faith, Math.Max(0, MaxFaith));
                    }
                    else Faith = Math.Clamp(Faith + delta, 0, Math.Max(0, MaxFaith));
                    break;
                case ConstructResource.EnemyHealth:
                    if (toggle) UnlimitedEnemyHp = !UnlimitedEnemyHp;
                    else EnemyHealth = Math.Clamp(EnemyHealth + delta, 0, EnemyMaxHealth);
                    break;
                case ConstructResource.EnemyFear:
                    if (toggle) UnlimitedEnemyFear = !UnlimitedEnemyFear;
                    else localFear = Math.Clamp(localFear + delta, 0, 99);
                    break;
                case ConstructResource.WorldFear:
                    if (toggle) run.UnlimitedWorldFear = !run.UnlimitedWorldFear;
                    else run.AdjustConstructWorldFear(delta);
                    break;
            }
            if (WarriorHealth == 0 || EnemyHealth == 0 || Turn == BattleTurn.ChooseAction ||
                resource == ConstructResource.HeroFaith && Turn == BattleTurn.AttackQuestion &&
                action == 0 && committedAdvanced == AdvancedSkill.None && !Defending && immediateFaithSpent == 0)
                Turn = NextTurn();
        }

        internal bool ForceConstructFear(BoardRun run, FearSpecial move, out string message)
        {
            message = "Choose a combat turn first.";
            if (Tabletop) return QueueTableWeapon(move, out message);
            if (move == FearSpecial.VeilOfConfusion) { message = "Requires a chapter boss in Tabletop Playtest."; return false; }
            if (IsAngelTrial || Turn is not (BattleTurn.AttackQuestion or BattleTurn.ChooseAction) || move == FearSpecial.None)
                return false;
            if (IsField(move) && !CanRaiseField(move)) { message = "Environment already active or dispelled."; return false; }
            string target = null;
            if (move == FearSpecial.ChainSnare)
            {
                target = ChainTarget();
                for (int slot = 1; target == null && slot <= HeroOccupations.ActionCount(Occupation, heroLevel); slot++)
                    if (HeroOccupations.ActionDamageBonus(Occupation, slot, heroLevel) > 0)
                        target = HeroOccupations.Action(Occupation, slot, heroLevel).Name;
                target ??= HeroOccupations.Action(Occupation, 1, heroLevel).Name;
            }
            int cost = GiftFearCost(move);
            int extraFear = Math.Max(0, cost - AvailableFear(run));
            localFear += extraFear;
            armed = false;
            armedFaithTarget = null;
            sharedCounter = FearSpecial.None;
            sharedCounter = move;
            bool applied = ArmFearMove(run, move, target);
            message = applied ? FearSpecials.Name(move) + (ArmedSpecial == move ? " queued." : " activated.") :
                "Unable to activate " + FearSpecials.Name(move) + ".";
            if (extraFear > 0) message += $" Added {extraFear} enemy Fear for this test.";
            return applied;
        }
    }
}
#endif
