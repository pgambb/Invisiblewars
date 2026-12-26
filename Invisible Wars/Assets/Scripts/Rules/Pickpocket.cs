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
        internal void MakePickpocket()
        {
            IsPickpocket=true;
            assignedFear=new[]{FearSpecial.CutTheSeconds,FearSpecial.PlayerStunFaith,FearSpecial.WordsOfDoubt};
            special=assignedFear[0];remainingSpecials.Clear();
            foreach(var move in assignedFear)if(move!=special)remainingSpecials.Enqueue(move);
        }
        internal FearSpecial PilfererEffect { get; private set; }
        internal bool PilfererPressureActive => IsPickpocket && !EnemyAction && PilfererEffect!=FearSpecial.None;
        internal int PilfererEvasion => IsPickpocket && EnemyStunTurns==0 ? Math.Min(4,2+level/6) : 0;
        internal string EnemyDefenseLabel => IsPickpocket ? "Dodge" : "Guard";
        internal bool LastPilfererDodge { get; private set; }
        internal string PilfererStatus => PilfererEffect switch {
            FearSpecial.CutTheSeconds=>"Rushed: next offensive timer +20%",
            FearSpecial.PlayerStunFaith=>"Faith skills locked: 1 offensive turn",
            FearSpecial.WordsOfDoubt=>"Easy/Medium locked: 1 offensive turn",
            _=>"" };
        private static bool PilfererDisruption(FearSpecial move)=>move is FearSpecial.CutTheSeconds or FearSpecial.PlayerStunFaith or FearSpecial.WordsOfDoubt;
        private bool CanPilfererDisrupt(FearSpecial move)=>IsPickpocket && PilfererDisruption(move) && !HasStolenItem &&
            PilfererEffect==FearSpecial.None && !Rushed && !faithGiftActive && move!=blockedMove;
        bool thiefBound;
        private void ApplyPilfererPressure()
        {
            if(IsPickpocket && PilfererDisruption(TableMove) && !LastTableAvoided && !RejectStatus && !HasStolenItem &&
                WarriorHealth>0 && EnemyHealth>0 && PilfererEffect==FearSpecial.None)PilfererEffect=TableMove;
        }

        // Called once after answering and applying hero damage. Escape gets first claim on Fear.
        internal void ResolveThiefRound(BoardRun run, bool correct, int roll, Func<bool> steal)
        {
            ThiefAction = ThiefMove.None;
            bool coolingDown = Rushed;
            Rushed = false;
            if (!IsPickpocket || thiefBound || EnemyHealth <= 0 || WarriorHealth <= 0) return;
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
            if (!Tabletop && !HasStolenItem && !coolingDown && !LastRebukeHeld && EnemyStunTurns == 0)
                Rushed = PayThiefFear(run);
        }

        private bool PayThiefFear(BoardRun run)
        {
            int own = Math.Min(2, localFear);
            if (!run.TrySpendFear(2 - own, 2)) return false;
            localFear -= own;
            return true;
        }

        internal int TacticalThiefFear=>localFear;

        internal void PrepareTacticalTheft(Tactical.Unit thief,int heroHealth)
        {
            localFear=thief.Fear;
            EnemyHealth=thief.HP;
            WarriorHealth=heroHealth;
            EnemyStunTurns=thief.Stun;thiefBound=thief.Bound||thief.Chained;
        }
    }
}
