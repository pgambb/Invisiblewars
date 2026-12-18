using System;

namespace InvisibleWars
{
    internal enum ThiefMove { None, Grab, MissedGrab, Fled, Stumbled }

    public sealed partial class TriviaBattle
    {
        internal bool IsPickpocket { get; private set; }
        internal bool Rushed { get; private set; }
        internal bool HasStolenItem { get; private set; }
        private int stealBonus;
        internal int StealChance => EnemyChance(30 + stealBonus, 75);
        private int escapeBonus;
        internal int EscapeChance => EnemyChance(35 + escapeBonus, 80);
        internal ThiefMove ThiefAction { get; private set; }
        internal void MakePickpocket() => IsPickpocket = true;

        // Called once after answering and applying hero damage. Escape gets first claim on Fear.
        internal void ResolveThiefRound(BoardRun run, bool correct, int roll, Func<bool> steal)
        {
            ThiefAction = ThiefMove.None;
            bool coolingDown = Rushed;
            Rushed = false;
            if (!IsPickpocket || EnemyHealth <= 0 || WarriorHealth <= 0) return;
            localFear = Math.Min(fearCapacity, localFear + 1);
            if (HasStolenItem)
            {
                if (!LastRebukeHeld && EnemyStunTurns == 0 && PayThiefFear(run))
                {
                    ThiefAction = roll < EscapeChance ? ThiefMove.Fled : ThiefMove.Stumbled;
                    if (ThiefAction == ThiefMove.Stumbled) escapeBonus += 15;
                }
                return;
            }
            if (!correct)
            {
                HasStolenItem = roll < StealChance && steal();
                ThiefAction = HasStolenItem ? ThiefMove.Grab : ThiefMove.MissedGrab;
                if (!HasStolenItem) stealBonus += 15;
            }
            if (!HasStolenItem && !coolingDown && !LastRebukeHeld && EnemyStunTurns == 0)
                Rushed = PayThiefFear(run);
        }

        private bool PayThiefFear(BoardRun run)
        {
            int own = Math.Min(2, localFear);
            if (!run.TrySpendFear(2 - own, 2)) return false;
            localFear -= own;
            return true;
        }
    }
}
