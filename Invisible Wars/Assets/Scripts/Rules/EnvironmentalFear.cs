using System;
using System.Collections.Generic;

namespace InvisibleWars
{
    public enum BoardBane { None, Fear, PoisonCloud, Doubt, Slowed, Ashfall, TangledTrails }
    public enum BoardBoon { None, Manna, WidowOil, WidowMeal, BuddingRod }

    public sealed class EnvironmentalFear
    {
        private bool activated;
        private int steps;
        public BoardBane Bane { get; private set; }
        public BoardBoon Boon { get; private set; }
        public int Chance(int fear) => Bane != BoardBane.None ? 0 :
            Math.Min(100, (activated ? 5 : 25) + 2 * Math.Max(0, fear - 14));

        public static int Cost(BoardBane bane) => bane switch
        {
            BoardBane.Fear => 14,
            BoardBane.PoisonCloud => 12,
            BoardBane.Ashfall => 11,
            BoardBane.None => 0,
            _ => 10
        };

        public IReadOnlyList<BoardBane> Candidates(BoardChapter chapter, int fear)
        {
            var result = new List<BoardBane>(6);
            if (Bane != BoardBane.None)
                return result;
            for (int i = 1; i <= (int)BoardBane.TangledTrails; i++)
            {
                var bane = (BoardBane)i;
                if (fear >= Cost(bane) && (bane != BoardBane.Ashfall || chapter == BoardChapter.Noah))
                    result.Add(bane);
            }
            return result;
        }

        public void Apply(BoardBane bane)
        {
            Bane = bane;
            Boon = BoardBoon.None;
            activated = true;
            steps = 0;
        }

        public void ReplaceWith(BoardBoon boon)
        {
            Bane = BoardBane.None;
            Boon = boon;
            steps = 0;
        }

        public bool ClearBane()
        {
            if (Bane == BoardBane.None)
                return false;
            Bane = BoardBane.None;
            steps = 0;
            return true;
        }

        public bool Advance()
        {
            steps++;
            int interval = Bane is BoardBane.PoisonCloud or BoardBane.Doubt ? 6 :
                Boon == BoardBoon.BuddingRod ? 4 : 1;
            return steps % interval == 0;
        }
    }
}