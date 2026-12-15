using System.Collections.Generic;
using System.Linq;

namespace InvisibleWars
{
    internal sealed class TravelingIdol
    {
        private readonly HashSet<BoardEncounter> visited = new();
        internal BoardEncounter Bearer { get; private set; }
        internal int Days { get; private set; }
        internal bool Broken { get; private set; }
        internal void Shatter() { Broken = true; NextSpace = null; }
        internal bool Standing => !Broken && Days == 4 && Bearer != null && !Bearer.Defeated;
        internal int Visits => visited.Count;
        internal BoardSpace? NextSpace { get; private set; }

        // A breadth-first walk returns each reachable square and the first step to it.
        private static Dictionary<BoardSpace, BoardSpace> Routes(BoardChapter chapter, BoardSpace start, bool forwardOnly, List<BoardSpace> nearest = null)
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
                    if (next == BoardSpace.Boss || first.ContainsKey(next)) return;
                    first[next] = at == start ? next : first[at];
                    queue.Enqueue(next);
                }
                if (chapter == BoardChapter.Genesis)
                {
                    foreach (var next in BoardRun.EdenRoads[(int)at]) Add(next);
                    continue;
                }
                foreach (var next in BoardRun.Exits(at, chapter)) Add(next);
                if (forwardOnly) continue;
                for (int n = 0; n < BoardRun.SpaceCount(chapter); n++)
                    if (BoardRun.Exits((BoardSpace)n, chapter)?.Contains(at) == true) Add((BoardSpace)n);
            }
            return first;
        }

        internal void BuildDay(BoardRun run)
        {
            if (Days == 4 || Bearer?.Defeated == true) return;
            if (Bearer == null)
            {
                if (run.Fear < 4) return;
                var ahead = Routes(run.Chapter, run.Position, true);
                foreach (var candidate in run.Encounters.All)
                {
                    if (candidate.Defeated || !candidate.IsPatrol || candidate.Space == run.Position ||
                        !ahead.ContainsKey(candidate.Space)) continue;
                    var roads = Routes(run.Chapter, candidate.Space, false);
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
                foreach (var ally in run.Encounters.All)
                    if (ally != Bearer && !ally.Defeated && ally.Space == Bearer.Space && visited.Add(ally))
                        run.GainIdolFear();
            }
            var targets = new HashSet<BoardSpace>(run.Encounters.All
                .Where(e => e != Bearer && !e.Defeated && !visited.Contains(e)).Select(e => e.Space));
            var nearest = new List<BoardSpace>();
            var roads = Routes(run.Chapter, Bearer.Space, false, nearest);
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
