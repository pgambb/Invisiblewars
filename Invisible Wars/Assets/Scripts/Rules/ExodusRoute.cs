using System;
using System.Collections.Generic;
using System.Linq;

namespace InvisibleWars
{
    internal static class ExodusRoute
    {
        internal const BoardSpace LastCamp = BoardSpace.ToolShed;
        internal const BoardSpace Shore = BoardSpace.LimestoneGate;
        internal const int Stops = 6, QuestionsPerStop = 4, PassingAnswers = 17;
        internal static readonly BoardSpace[] Approach = { BoardSpace.Start, BoardSpace.CampWatch, BoardSpace.Warrior, BoardSpace.TetherLines, BoardSpace.BurntCart, BoardSpace.SplitStone, BoardSpace.Fork };
        internal static readonly BoardSpace[] Ridge = { BoardSpace.UpperRoute, BoardSpace.FernBend, BoardSpace.CreekBridge, BoardSpace.Shallows, BoardSpace.Reeds, BoardSpace.WadiShelf, BoardSpace.GoatTrack, BoardSpace.StoneCistern, BoardSpace.Inn, BoardSpace.PineGrove, BoardSpace.DeerTrail, BoardSpace.MossRock, BoardSpace.HighTrail };
        internal static readonly BoardSpace[] Reeds = { BoardSpace.LowerRoute, BoardSpace.DryCreek, BoardSpace.PitchCover, BoardSpace.BramblePass, BoardSpace.Ravine, BoardSpace.SecondLie, BoardSpace.HollowLog, BoardSpace.FoxTrail, BoardSpace.RavineEnd, BoardSpace.Treasure, BoardSpace.TravelersTent, BoardSpace.StreamCache, BoardSpace.BrokenCrossing, BoardSpace.CreekBank, BoardSpace.FirstLie };
        internal static readonly BoardSpace[] Finale = { BoardSpace.Rejoin, BoardSpace.SupportBeams, BoardSpace.RopeStacks, BoardSpace.TimberRuts, BoardSpace.ToolShed, BoardSpace.LimestoneGate, BoardSpace.WorkLane, BoardSpace.SawPit, BoardSpace.RidgePath, BoardSpace.FallenLintel, BoardSpace.StandingStone, BoardSpace.BasinRim, BoardSpace.Boss };
        internal static readonly BoardSpace[] Loop = new[] { BoardSpace.Fork }.Concat(Ridge)
            .Append(BoardSpace.Rejoin).Concat(Reeds.Reverse()).ToArray();

        internal static bool TrialStop(BoardSpace space) => Array.IndexOf(Finale, space) is >= 6 and < 12;
        internal static bool BeyondShore(BoardSpace space) => BoardSpace.Boss == space || TrialStop(space);
        internal static bool Protected(BoardSpace space) => space == LastCamp || space == Shore || BeyondShore(space);
        internal static int LightPhase(int turns) => (turns % 6) switch { 0 or 1 => 0, 2 => 1, 3 or 4 => 2, _ => 3 };
        internal static bool Passed(int correct) => correct >= PassingAnswers;

        internal static List<BoardSpace> Volley(BoardSpace start, int length, Random random)
        {
            var targets = new List<BoardSpace>();
            for (int i = 0; i < length; i++)
            {
                var exits = BoardRun.Exits(start, BoardChapter.Moses);
                if (exits.Count == 0) break;
                start = exits[random.Next(exits.Count)];
                if (Protected(start)) break;
                targets.Add(start);
            }
            return targets;
        }

        internal static int[] DistancesFrom(BoardSpace hero)
        {
            var distances = Enumerable.Repeat(int.MaxValue, BoardRun.SpaceCount(BoardChapter.Moses)).ToArray();
            var front = new Queue<BoardSpace>();
            front.Enqueue(hero);
            distances[(int)hero] = 0;
            while (front.Count > 0)
            {
                var next = front.Dequeue();
                for (int i = 0; i < distances.Length; i++)
                {
                    var candidate = (BoardSpace)i;
                    if (distances[i] != int.MaxValue ||
                        !(BoardRun.Exits(next, BoardChapter.Moses).Contains(candidate) ||
                          BoardRun.Exits(candidate, BoardChapter.Moses).Contains(next)))
                        continue;
                    distances[i] = distances[(int)next] + 1;
                    front.Enqueue(candidate);
                }
            }
            return distances;
        }
    }
}
