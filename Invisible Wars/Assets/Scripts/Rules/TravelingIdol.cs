using System.Collections.Generic;
using System.Linq;

namespace InvisibleWars
{
    internal sealed class TravelingIdol
    {
        private readonly int boardRoll;
        internal TravelingIdol(int boardRoll) => this.boardRoll = boardRoll;

        internal static int BaseChance(BoardChapter chapter) => chapter switch
        {
            BoardChapter.Genesis => 5,
            BoardChapter.Noah => 10,
            BoardChapter.Abraham => 15,
            BoardChapter.Jacob => 25,
            BoardChapter.Joseph => 30,
            BoardChapter.Moses => 40,
            _ => 0
        };

        internal static int Chance(BoardChapter chapter, int fear)
        {
            int basis = BaseChance(chapter);
            return basis == 0 || fear < 4 ? 0 : basis + System.Math.Min(25, (fear - 4) / 2);
        }

        private readonly HashSet<BoardEncounter> visited = new();
        internal BoardEncounter Bearer { get; private set; }
        internal int Days { get; private set; }
        internal bool Broken { get; private set; }
        internal void Shatter() { Broken = true; NextSpace = null; }
        internal bool Standing => !Broken && Days == 4 && Bearer != null && !Bearer.Defeated;
        internal int Visits => visited.Count;
        internal BoardSpace? NextSpace { get; private set; }

        // A breadth-first walk returns each reachable square and the first step to it.
        private static Dictionary<BoardSpace, BoardSpace> Routes(BoardChapter chapter, BoardSpace start, List<BoardSpace> nearest = null)
        {
            var first = new Dictionary<BoardSpace, BoardSpace> { [start] = start };
            var queue = new Queue<BoardSpace>();
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                var at = queue.Dequeue();
                nearest?.Add(at);
                void Add(BoardSpace next)
                {
                    if (next == BoardSpace.Boss || (chapter == BoardChapter.Moses && ExodusRoute.Protected(next)) || first.ContainsKey(next)) return;
                    first[next] = at == start ? next : first[at];
                    queue.Enqueue(next);
                }
                foreach (var next in BoardRun.Roads(chapter)[(int)at]) Add(next);
            }
            return first;
        }

        // Used only by explicitly marked, separate Genesis reproduction saves.
        internal bool RaiseForPlaytest(BoardRun run)
        {
            if(run.Chapter!=BoardChapter.Genesis)return false;
            if(Standing)return true;
            Bearer=run.Encounters.All.FirstOrDefault(e=>e.IsPatrol&&!e.Defeated);
            if(Bearer==null)return false;
            Bearer.MoveTo(BoardRun.Roads(run.Chapter)[(int)BoardSpace.Start][0]);
            Bearer.PromoteIdolBearer();
            Days=4;Broken=false;visited.Clear();
            run.Encounters.IdolBearer=Bearer;
            Travel(run,false);
            return true;
        }

        internal void BuildDay(BoardRun run)
        {
            if (Days == 4 || Bearer?.Defeated == true) return;
            if (Bearer == null)
            {
                if (boardRoll >= Chance(run.Chapter, run.Fear)) return;
                var ahead = Routes(run.Chapter, run.Position);
                foreach (var candidate in run.Encounters.All)
                {
                    if (candidate.Defeated || !candidate.IsPatrol || candidate.Space == run.Position ||
                        !ahead.ContainsKey(candidate.Space)) continue;
                    var roads = Routes(run.Chapter, candidate.Space);
                    if (run.Encounters.All.Count(e => e != candidate && !e.Defeated && roads.ContainsKey(e.Space)) < 5) continue;
                    Bearer = candidate;
                    break;
                }
            }
            if (Bearer != null && run.RemoveWorldFear(1) == 1 && ++Days == 4) Bearer.PromoteIdolBearer();
        }

        internal void Travel(BoardRun run, bool canMove)
        {
            if (!Standing) return;
            if (canMove && NextSpace.HasValue)
            {
                Bearer.MoveTo(NextSpace.Value);
                if (run.Chapter == BoardChapter.Moses)
                    run.Encounters.ChariotMoves[Bearer] = new List<BoardSpace> { Bearer.Space };
                foreach (var ally in run.Encounters.All)
                    if (ally != Bearer && !ally.Defeated && ally.Space == Bearer.Space && visited.Add(ally))
                        run.GainIdolFear();
            }
            var targets = new HashSet<BoardSpace>(run.Encounters.All
                .Where(e => e != Bearer && !e.Defeated && !visited.Contains(e)).Select(e => e.Space));
            var nearest = new List<BoardSpace>();
            var roads = Routes(run.Chapter, Bearer.Space, nearest);
            NextSpace = null;
            foreach (var square in nearest)
                if (square != Bearer.Space && targets.Contains(square))
                {
                    NextSpace = roads[square];
                    break;
                }
        }
    }
}
