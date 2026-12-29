using System;
using System.Collections.Generic;
using System.Linq;

namespace InvisibleWars
{
    public enum BasicEnemy { Warrior, Bowman, FalseProphet, FutureThug, Firebrand, Hewer, RopeCutter, PitchBearer, ScaffoldWrecker, Overseer,
        FalseGuide, CampInfiltrator, RavineAmbusher, PossessedScout, FalseMessenger, ShepherdAmbusher, ArmedInfiltrator }

    public sealed class BoardEncounter
    {
        public BoardSpace Space { get; private set; }
        public BoardSpace Origin { get; }
        public BasicEnemy Enemy { get; }
        public int Level { get; private set; }
        private BoardChapter? pendingChapter;
        private int profileSeed, minimumLevel;
        private bool promoted;
        internal bool HasProfile => !pendingChapter.HasValue;
        internal int? ScoutedAtLevel;
        internal bool Scouted;
        internal void PromoteIdolBearer()
        {
            promoted = true;
            if (HasProfile) Level = Math.Max(3, Level + 1);
        }

        public FearSpecial Special { get; private set; }
        internal BoardEncounter(BoardSpace space, BasicEnemy enemy, bool patrol, BoardChapter chapter, int seed, int floor)
            : this(space, enemy, 0, FearSpecial.None, patrol)
        {
            pendingChapter = chapter;
            profileSeed = seed;
            minimumLevel = floor;
        }

        internal void RevealProfile()
        {
            if (!pendingChapter.HasValue) return;
            var chapter = pendingChapter.Value;
            var roll = new Random(profileSeed);
            Level = Math.Max(minimumLevel, BoardEncounters.LevelForRoll(chapter, roll.Next(100)));
            if (promoted) Level = Math.Max(3, Level + 1);
            Special = FearSpecials.Draw(Enemy, roll);
            if (chapter == BoardChapter.Genesis && Special == FearSpecial.VenomArrow) Special = FearSpecial.CriticalShot;
            pendingChapter = null;
        }
        public bool IsPatrol { get; private set; }
        public bool Defeated { get; private set; }
        internal string Darkness;
        internal int StartingAttackers { get; set; }
        public bool Fought { get; internal set; }
        public bool Rewarded { get; internal set; }
        public bool Untouched => !Fought && !Rewarded;

        internal BoardEncounter(BoardSpace space, BasicEnemy enemy, int level, FearSpecial special, bool isPatrol)
        {
            Origin = Space = space;
            Enemy = enemy;
            Level = level;
            Special = special;
            IsPatrol = isPatrol;
        }

        internal void MoveTo(BoardSpace space) => Space = space;

        internal void StartPatrolling() => IsPatrol = true;

        internal void Defeat() => Defeated = true;
    }

    public sealed partial class BoardEncounters
    {
        private static readonly BoardSpace[] Camps =
        {
            BoardSpace.UpperRoute, BoardSpace.FernBend, BoardSpace.CreekBank, BoardSpace.HighTrail,
            BoardSpace.LowerRoute, BoardSpace.DryCreek, BoardSpace.BramblePass, BoardSpace.Ravine,
            BoardSpace.RavineEnd, BoardSpace.RidgePath, BoardSpace.StandingStone
        };

        private static readonly BasicEnemy[] EgyptRoster = { BasicEnemy.Warrior, BasicEnemy.Bowman };

        internal static string EgyptEncounterId(BasicEnemy enemy, bool patrol) =>
            patrol ? "MosesChariot" : enemy == BasicEnemy.Bowman ? "MosesArcher" : "MosesGuard";

        private static readonly BasicEnemy[] GenesisRoster = { BasicEnemy.Warrior, BasicEnemy.Bowman, BasicEnemy.FalseProphet, BasicEnemy.FutureThug };
        private static readonly BasicEnemy[] NoahRoster = { BasicEnemy.Firebrand, BasicEnemy.Hewer, BasicEnemy.RopeCutter,
            BasicEnemy.PitchBearer, BasicEnemy.ScaffoldWrecker, BasicEnemy.Overseer };
        private static readonly BasicEnemy[] AbrahamRoster = { BasicEnemy.FalseGuide, BasicEnemy.CampInfiltrator, BasicEnemy.RavineAmbusher };
        private static readonly BasicEnemy[] JacobRoster = { BasicEnemy.PossessedScout, BasicEnemy.FalseMessenger,
            BasicEnemy.ShepherdAmbusher, BasicEnemy.ArmedInfiltrator };
        private readonly int spaceCount;
        private int startingPatrolCount;
        private readonly Dictionary<BoardEncounter,BoardSpace> previousRoad = new();
        private readonly BoardChapter chapter;
        private readonly List<BoardEncounter> encounters = new List<BoardEncounter>();
        private readonly HashSet<BoardSpace> traps = new();
        private readonly Random random;
        public IReadOnlyList<BoardEncounter> All => encounters;
        internal IEnumerable<BoardSpace> Traps => traps;
        internal Dictionary<BoardEncounter, List<BoardSpace>> ChariotMoves { get; } = new();
        private const int AltarSearchChance = 15;

        internal void MoveChariots(BoardSpace hero) => MoveChariotsOnLoop(hero, null);

        private BoardEncounter altarHunter;
        private bool chariotSpottedAltar;
        internal bool TakeAltarWarning()
        {
            bool spotted = chariotSpottedAltar;
            chariotSpottedAltar = false;
            return spotted;
        }

        internal void MoveChariotsOnLoop(BoardSpace hero, BoardSpace? altar)
        {
            ChariotMoves.Clear();
            chariotSpottedAltar = false;
            if (ExodusRoute.Protected(hero)) return;
            FillPatrolVacancies(hero, Array.Empty<BoardSpace>());
            var loop = ExodusRoute.Loop;
            var distances = ExodusRoute.DistancesFrom(hero);
            if (!altar.HasValue || altarHunter?.Defeated == true || altarHunter == IdolBearer) altarHunter = null;
            if (altar.HasValue && !ExodusRoute.Protected(altar.Value) && altarHunter == null && random.Next(100) < AltarSearchChance)
            {
                var toAltar = ExodusRoute.DistancesFrom(altar.Value);
                foreach (var patrol in encounters)
                    if (patrol != IdolBearer && !patrol.Defeated && patrol.IsPatrol &&
                        (altarHunter == null || toAltar[(int)patrol.Space] < toAltar[(int)altarHunter.Space]))
                        altarHunter = patrol;
                chariotSpottedAltar = altarHunter != null;
            }
            foreach (var patrol in encounters)
            {
                if (patrol == IdolBearer || patrol.Defeated || !patrol.IsPatrol || patrol.Space == hero) continue;
                int at = Array.IndexOf(loop, patrol.Space);
                int steps = random.Next(2, 6);
                List<BoardSpace> route;
                if (patrol == altarHunter)
                    route = FollowChariotRoad(patrol.Space, altar.Value, hero, steps);
                else if (distances[(int)patrol.Space] <= 8)
                    route = FollowChariotRoad(patrol.Space, hero, hero, steps);
                else if (at < 0)
                {
                    var junction = Array.IndexOf(ExodusRoute.Approach, patrol.Space) >= 0 ? BoardSpace.Fork : BoardSpace.Rejoin;
                    route = FollowChariotRoad(patrol.Space, junction, hero, steps);
                }
                else
                {
                    route = new List<BoardSpace>();
                    int direction = random.Next(2) == 0 ? 1 : -1;
                    for (int i = 1; i <= steps; i++)
                    {
                        var next = loop[(at + i * direction + loop.Length) % loop.Length];
                        if (At(next) != null) break;
                        route.Add(next);
                        if (next == hero) break;
                    }
                }
                if (route.Count == 0) continue;
                patrol.MoveTo(route[^1]);
                ChariotMoves.Add(patrol, route);
                if (patrol.Space == hero) break;
            }
        }

        private List<BoardSpace> FollowChariotRoad(BoardSpace start, BoardSpace target, BoardSpace hero, int steps)
        {
            var route = new List<BoardSpace>();
            var distances = ExodusRoute.DistancesFrom(target);
            var current = start;
            for (int i = 0; i < steps && current != target; i++)
            {
                int previousCount = route.Count;
                foreach (var next in ExodusRoute.RoadNeighbors(current))
                {
                    if (ExodusRoute.Protected(next) || distances[(int)next] >= distances[(int)current] ||
                        At(next)?.IsPatrol == true) continue;
                    route.Add(next);
                    current = next;
                    break;
                }
                if (route.Count == previousCount || current == hero) break;
            }
            // Riders can pass their own foot soldiers, but each encounter needs its own landing space.
            while (route.Count > 0 && At(route[^1]) != null) route.RemoveAt(route.Count - 1);
            return route;
        }
        internal bool TryRemoveTrap(BoardSpace space) => traps.Remove(space);
        internal static int TrapChance(int level) => level switch { 1 => 10, 2 => 18, 3 => 36, _ => 48 };

        internal static IReadOnlyList<BasicEnemy> RosterFor(BoardChapter chapter) => chapter switch
            {
                BoardChapter.Jacob or BoardChapter.Joseph => JacobRoster,
                BoardChapter.Abraham => AbrahamRoster,
                BoardChapter.Noah => NoahRoster,
                BoardChapter.Moses => EgyptRoster,
                _ => GenesisRoster
            };

        public BoardEncounters(int seed, BoardChapter chapter = BoardChapter.Genesis)
        {
            darknessSeed=seed;
            this.chapter = chapter;
            random = new Random(seed);
            spaceCount = BoardRun.SpaceCount(chapter);
            if (chapter == BoardChapter.Wilderness) return;
            Populate();
            PlaceStartingEncounters(new Random(seed ^ 0x513AF));
        }

        private void Populate()
        {
            var roster = RosterFor(chapter);
            BasicEnemy Draw() => roster[random.Next(roster.Count)];
            BoardEncounter Make(BoardSpace space, BasicEnemy enemy, bool isPatrol = false, int minimumLevel = 1)
            {
                return new BoardEncounter(space, enemy, isPatrol, chapter, random.Next(), minimumLevel);
            }

            if (chapter == BoardChapter.Moses)
            {
                foreach (var space in new[] { BoardSpace.Warrior, BoardSpace.SplitStone,
                    BoardSpace.FernBend, BoardSpace.CreekBridge, BoardSpace.Reeds, BoardSpace.StoneCistern,
                    BoardSpace.DeerTrail, BoardSpace.DryCreek, BoardSpace.HollowLog, BoardSpace.TravelersTent,
                    BoardSpace.RopeStacks, BoardSpace.TimberRuts })
                    encounters.Add(Make(space, Draw()));
                foreach (var space in new[] { BoardSpace.WadiShelf, BoardSpace.FoxTrail })
                    encounters.Add(Make(space, BasicEnemy.ArmedInfiltrator, isPatrol: true));
                startingPatrolCount = 2;
                return;
            }
            if (chapter == BoardChapter.Joseph)
            {
                foreach (var space in new[] { BoardSpace.TetherLines, BoardSpace.SawPit, BoardSpace.BurntCart,
                    BoardSpace.FernBend, BoardSpace.CreekBridge, BoardSpace.Reeds, BoardSpace.GoatTrack, BoardSpace.DeerTrail,
                    BoardSpace.DryCreek, BoardSpace.BramblePass, BoardSpace.HollowLog, BoardSpace.RavineEnd,
                    BoardSpace.TravelersTent, BoardSpace.BrokenCrossing, BoardSpace.RopeStacks, BoardSpace.ToolShed,
                    BoardSpace.FallenLintel, BoardSpace.BasinRim })
                    encounters.Add(Make(space, Draw()));
                AddPatrol(BoardSpace.WadiShelf, BoardSpace.HighTrail);
                AddPatrol(BoardSpace.PitchCover, BoardSpace.FoxTrail);
                AddPatrol(BoardSpace.TimberRuts, BoardSpace.StandingStone);
                AddPatrol(BoardSpace.NightWatch, BoardSpace.MessengerPost);
                foreach (var site in new[] { BoardSpace.JabbokBank, BoardSpace.SheepTrack, BoardSpace.MoonPool, BoardSpace.FalseStandard, BoardSpace.RavineWatch }.OrderBy(_ => random.Next()).Take(2))
                    traps.Add(site);
                return;
            }
            if (chapter == BoardChapter.Jacob)
            {
                foreach (var space in new[] { BoardSpace.Warrior, BoardSpace.WorkLane, BoardSpace.NightWatch,
                    BoardSpace.BurntCart, BoardSpace.FirstLie, BoardSpace.LowerRoute, BoardSpace.DryCreek,
                    BoardSpace.Ravine, BoardSpace.RavineWatch, BoardSpace.FoxTrail, BoardSpace.SheepTrack,
                    BoardSpace.Reeds, BoardSpace.StoneCistern, BoardSpace.RiverFord, BoardSpace.GoatTrack,
                    BoardSpace.SupportBeams, BoardSpace.WadiShelf, BoardSpace.FallenLintel, BoardSpace.FalseStandard,
                    BoardSpace.ToolShed, BoardSpace.FordGuard })
                    encounters.Add(Make(space, Draw()));
                AddPatrol(BoardSpace.TorchRise, BoardSpace.MessengerPost);
                AddPatrol(BoardSpace.MoonPool, BoardSpace.BrokenCrossing);
                AddPatrol(BoardSpace.BasinRim, BoardSpace.PitchCover);
                return;
            }
            if (chapter == BoardChapter.Abraham)
            {
                foreach (var space in new[] { BoardSpace.Warrior, BoardSpace.TetherLines, BoardSpace.SawPit, BoardSpace.UpperRoute,
                    BoardSpace.CreekBank, BoardSpace.Reeds, BoardSpace.WadiShelf, BoardSpace.StoneCistern, BoardSpace.DeerTrail,
                    BoardSpace.LowerRoute, BoardSpace.PitchCover, BoardSpace.Ravine, BoardSpace.HollowLog, BoardSpace.RavineEnd,
                    BoardSpace.TravelersTent, BoardSpace.SupportBeams, BoardSpace.TimberRuts, BoardSpace.LimestoneGate,
                    BoardSpace.FallenLintel, BoardSpace.BasinRim })
                    encounters.Add(Make(space, space == BoardSpace.Warrior ? BasicEnemy.CampInfiltrator : Draw()));
                AddPatrol(BoardSpace.WorkLane, BoardSpace.CampWatch);
                AddPatrol(BoardSpace.MossRock, BoardSpace.HighTrail);
                AddPatrol(BoardSpace.FoxTrail, BoardSpace.BramblePass);
                return;
            }
            if (chapter == BoardChapter.Noah)
            {
                foreach (var (space, enemy) in new[]
                {
                    (BoardSpace.Warrior, BasicEnemy.Hewer), (BoardSpace.SawPit, Draw()),
                    (BoardSpace.TimberRuts, BasicEnemy.Firebrand), (BoardSpace.LowerRoute, BasicEnemy.PitchBearer),
                    (BoardSpace.PitchCover, BasicEnemy.Firebrand), (BoardSpace.Ravine, BasicEnemy.Hewer),
                    (BoardSpace.BurntCart, BasicEnemy.PitchBearer), (BoardSpace.HollowLog, BasicEnemy.Firebrand),
                    (BoardSpace.CreekBank, BasicEnemy.RopeCutter), (BoardSpace.BrokenCrossing, BasicEnemy.RopeCutter),
                    (BoardSpace.MossRock, Draw()), (BoardSpace.SupportBeams, BasicEnemy.ScaffoldWrecker),
                    (BoardSpace.ToolShed, BasicEnemy.ScaffoldWrecker), (BoardSpace.StandingStone, BasicEnemy.Overseer)
                })
                    encounters.Add(Make(space, enemy));

                AddPatrol(BoardSpace.FernBend, BoardSpace.BramblePass);
                AddPatrol(BoardSpace.WorkLane, BoardSpace.RopeStacks);
                AddPatrol(BoardSpace.Shallows, BoardSpace.Reeds);
                AddPatrol(BoardSpace.FoxTrail, BoardSpace.RavineEnd);
                return;
            }

            encounters.Add(Make(BoardSpace.Warrior, BasicEnemy.Warrior));
            int pineVeteran = random.Next(0, 4);
            int ravineVeteran = random.Next(4, 9);
            for (int i = 0; i < Camps.Length; i++)
                encounters.Add(Make(Camps[i], Draw(), minimumLevel: i == pineVeteran || i == ravineVeteran ? 2 : 1));

            AddPatrol(BoardSpace.PineGrove, BoardSpace.DeerTrail);
            AddPatrol(BoardSpace.HollowLog, BoardSpace.FoxTrail);

            if (chapter == BoardChapter.Genesis)
            {
                AddPatrol(BoardSpace.TimberRuts, BoardSpace.PitchCover);
                AddPatrol(BoardSpace.BrokenCrossing, BoardSpace.SupportBeams);
            }

            void AddPatrol(BoardSpace first, BoardSpace second)
            {
                var start = random.Next(2) == 0 ? first : second;
                encounters.Add(Make(start, Draw(), isPatrol: true));
                startingPatrolCount++;
            }
        }

        private void PlaceStartingEncounters(Random placement)
        {
            var distances = BoardRun.EdenDistances(BoardSpace.Start, chapter);
            var mobile = encounters.Where(e => !IsJosephWitness(e.Origin)).ToArray();
            var reserved = encounters.Except(mobile).Select(e => e.Space).ToHashSet();
            var sites = mobile.Select(e => e.Space).Concat(Camps).Distinct()
                .Where(s => (int)s < distances.Length && distances[(int)s] > 0 && distances[(int)s] < int.MaxValue &&
                    !reserved.Contains(s) && !traps.Contains(s) &&
                    !(chapter == BoardChapter.Moses && ExodusRoute.Protected(s)) &&
                    !(chapter == BoardChapter.Joseph && s == BoardSpace.RidgePath))
                .OrderBy(_ => placement.Next()).ToList();
            // Chariots can travel five roads. Other patrols can pass an occupied hex for a second step.
            foreach (var enemy in mobile.OrderByDescending(e => e.IsPatrol))
            {
                int index = sites.FindIndex(s => !enemy.IsPatrol || (chapter == BoardChapter.Moses
                    ? distances[(int)s] >= 6 && Array.IndexOf(ExodusRoute.Loop, s) >= 0
                    : distances[(int)s] >= 3));
                if (index < 0) throw new InvalidOperationException($"No eligible starting space in {chapter}.");
                enemy.MoveTo(sites[index]);
                sites.RemoveAt(index);
            }
        }

        // The board seed, never the hero's level, determines ordinary opposition.
        internal static int TypicalLevel(BoardChapter chapter) => (int)chapter + 1;

        internal static int LevelForRoll(BoardChapter chapter, int roll)
        {
            if ((uint)chapter > (uint)BoardChapter.Wilderness || (uint)roll >= 100)
                throw new ArgumentOutOfRangeException();
            int offset = chapter == BoardChapter.Genesis ? (roll < 72 ? 0 : roll < 98 ? 1 : 2)
                : roll < 50 ? 0 : roll < 85 ? 1 : 2;
            return TypicalLevel(chapter) + offset;
        }

        private IReadOnlyList<BoardSpace> NightRoads(BoardSpace space) => BoardRun.UsesExploration(chapter) ? BoardRun.Roads(chapter)[(int)space] : BoardRun.Exits(space, chapter);

        internal BoardEncounter NightThief { get; private set; }
        internal BoardEncounter NightShadow => encounters.FirstOrDefault(e=>e.Darkness=="RoaringLion"&&!e.Defeated);
        private bool nightWatch;
        internal void SetNightWatch(bool night, BoardSpace hero)
        {
            if (nightWatch == night) return;
            nightWatch = night;
            NightThief = null;
            if (!night || !BoardRun.UsesExploration(chapter)) return;
            var ahead = new Dictionary<BoardSpace,int> { [hero] = 0 };
            var frontier = new Queue<BoardSpace>();
            frontier.Enqueue(hero);
            while (frontier.Count > 0)
                {
                var current = frontier.Dequeue();
                foreach (var next in NightRoads(current))
                    if (ahead.TryAdd(next, ahead[current] + 1)) frontier.Enqueue(next);
            }
            var options = encounters.Where(e => !IsJosephWitness(e.Origin) && ahead.ContainsKey(e.Space) && !e.Defeated && e != IdolBearer && e.Space != hero && !e.IsPatrol && e.Darkness==null)
                .OrderBy(e => ahead[e.Space] > 8).ThenBy(e => random.Next()).Take(2).ToArray();
            NightThief = options.FirstOrDefault();
            // Darkness creatures are independent encounters, never recolored residents.
        }

        internal BoardEncounter IdolBearer { get; set; }
        public BoardEncounter At(BoardSpace space) => IdolBearer != null && !IdolBearer.Defeated && IdolBearer.Space == space ? IdolBearer :
            encounters.Find(encounter => !encounter.Defeated && encounter.Space == space);

        internal readonly Dictionary<BoardEncounter,List<BoardSpace>> EdenMoves = new();

        private bool IsJosephWitness(BoardSpace space) => chapter == BoardChapter.Joseph &&
            space is (BoardSpace.SawPit or BoardSpace.TravelersTent);

        internal void WanderEden(BoardSpace hero, IReadOnlyList<BoardSpace> chests, BoardSpace? altar, bool night)
        {
            var eligible = encounters.Where(e => !e.Defeated && !e.IsPatrol && e.Darkness==null && e.Space != hero &&
                e.Origin != BoardSpace.Warrior && !IsJosephWitness(e.Origin) && e != NightShadow && e != NightThief && e != IdolBearer)
                .OrderBy(e => random.Next()).Take(night && random.Next(4) == 0 ? 2 : 1).ToArray();
            foreach (var enemy in eligible)
            {
                BoardSpace? previous = null;
                int distance = random.Next(1,5);
                for (int step = 0; step < distance; step++)
                {
                    var choices = BoardRun.Roads(chapter)[(int)enemy.Space].Where(n => n != hero && !chests.Contains(n) && n != altar &&
                        !(chapter == BoardChapter.Joseph && n is (BoardSpace.WorkLane or BoardSpace.CampWatch or BoardSpace.RidgePath or BoardSpace.SawPit or BoardSpace.TravelersTent)) &&
                        n is not (BoardSpace.Boss or BoardSpace.Start or BoardSpace.Inn) && !traps.Contains(n) && At(n) == null).ToList();
                    if (choices.Count == 0) break;
                    if (choices.Count > 1 && previous.HasValue) choices.Remove(previous.Value);
                    previous = enemy.Space;
                    var next = choices[random.Next(choices.Count)];
                    if (!EdenMoves.TryGetValue(enemy, out var route)) EdenMoves[enemy] = route = new();
                    route.Add(next);
                    enemy.MoveTo(next);
                }
            }
        }

        internal void AdvancePatrols(BoardSpace hero, IEnumerable<BoardSpace> trail, bool allowInterception = false, BoardSpace? altar = null)
        {
            EdenMoves.Clear();
            FillPatrolVacancies(hero, trail);
            var occupied = new HashSet<BoardSpace> { BoardSpace.Boss };
            if (!allowInterception)
                occupied.Add(hero);
            if (chapter == BoardChapter.Jacob)
                occupied.Add(BoardSpace.JabbokBank);
            if (chapter == BoardChapter.Joseph)
            {
                occupied.Add(BoardSpace.CampWatch);
                occupied.Add(BoardSpace.WorkLane);
                occupied.Add(BoardSpace.Inn);
                occupied.Add(BoardSpace.RidgePath);
            }
            foreach (var encounter in encounters)
            {
                if (!encounter.Defeated)
                    occupied.Add(encounter.Space);
            }

            var available = new List<BoardSpace>();
            for (int i = 0; i < spaceCount; i++)
            {
                var space = (BoardSpace)i;
                if (!occupied.Contains(space) && !traps.Contains(space))
                    available.Add(space);
            }

            // Night workers follow the road one space at a time.
            foreach (var walker in new[] { NightThief })
            {
                if (walker == null || walker.Defeated || walker.IsPatrol || walker == IdolBearer) continue;
                var exits = NightRoads(walker.Space).Where(available.Contains).ToArray();
                if (exits.Length == 0) continue;
                var destination = exits[random.Next(exits.Length)];
                walker.MoveTo(destination);
                available.Remove(destination);
            }
            // One search roll per patrol phase keeps large patrol groups from multiplying the bonus.
            bool seekAltar = altar.HasValue && available.Contains(altar.Value) && random.Next(100) < AltarSearchChance;
            var heroDistances = BoardRun.UsesExploration(chapter) ? BoardRun.EdenDistances(hero, chapter) : null;
            var altarDistances = heroDistances != null && seekAltar ? BoardRun.EdenDistances(altar.Value, chapter) : null;
            foreach (var encounter in encounters)
            {
                if (!encounter.IsPatrol || encounter.Defeated || encounter == IdolBearer)
                    continue;
                if (available.Count == 0)
                    break;

                BoardSpace target;
                if (heroDistances != null)
                {
                    var roads = BoardRun.Roads(chapter)[(int)encounter.Space].Where(n => available.Contains(n) ||
                        (At(n) != null && n != hero && BoardRun.Roads(chapter)[(int)n].Any(available.Contains))).ToList();
                    if (roads.Count == 0) continue;
                    var distances = heroDistances[(int)encounter.Space] <= 3 ? heroDistances : seekAltar && altarDistances[(int)encounter.Space] <= 3 ? altarDistances : null;
                    if (distances != null)
                    {
                        int closest = roads.Min(next => distances[(int)next]);
                        if (closest >= distances[(int)encounter.Space]) continue;
                        roads.RemoveAll(next => distances[(int)next] != closest);
                    }
                    else if (roads.Count > 1 && previousRoad.TryGetValue(encounter,out var last))
                        roads.Remove(last);
                    target = roads[random.Next(roads.Count)];
                    var path = new List<BoardSpace> { target };
                    if (!available.Contains(target))
                    {
                        var exits = BoardRun.Roads(chapter)[(int)target].Where(available.Contains).ToArray();
                        target = exits[random.Next(exits.Length)];
                        path.Add(target);
                    }
                    EdenMoves[encounter] = path;
                    previousRoad[encounter] = encounter.Space;
                }
                else target = seekAltar ? altar.Value : available[random.Next(available.Count)];
                seekAltar = false;
                if (target != altar && target != hero && CanSetTrap(encounter.Enemy, target) && random.Next(100) < TrapChance(Math.Min(3, TypicalLevel(chapter))))
                {
                    traps.Add(target);
                    encounter.Defeat();
                }
                else
                    encounter.MoveTo(target);
                available.Remove(target);
            }
        }

        private bool CanSetTrap(BasicEnemy enemy, BoardSpace space) =>
            enemy is (BasicEnemy.Bowman or BasicEnemy.FutureThug or BasicEnemy.RopeCutter or BasicEnemy.PitchBearer
                or BasicEnemy.FalseGuide or BasicEnemy.RavineAmbusher or BasicEnemy.PossessedScout or BasicEnemy.ShepherdAmbusher) &&
            space is not (BoardSpace.Start or BoardSpace.Inn or BoardSpace.Treasure or BoardSpace.StreamCache or
                BoardSpace.JabbokBank or BoardSpace.FirstLie or BoardSpace.SecondLie) && BoardRun.Exits(space, chapter).Count == 1;

        private void FillPatrolVacancies(BoardSpace hero, IEnumerable<BoardSpace> trail)
        {
            int vacancies = startingPatrolCount - encounters.FindAll(encounter => encounter.IsPatrol && !encounter.Defeated).Count;
            if (vacancies <= 0)
                return;

            var candidates = encounters.FindAll(encounter => !encounter.Defeated && !encounter.IsPatrol && encounter.Darkness==null && encounter != NightThief && encounter != NightShadow && encounter.Space != hero &&
                (chapter != BoardChapter.Moses || Array.IndexOf(ExodusRoute.Loop, encounter.Space) >= 0));
            var behind = new HashSet<BoardSpace>(trail);
            var ahead = new HashSet<BoardSpace>();
            var unexplored = new Stack<BoardSpace>();
            unexplored.Push(hero);
            while (unexplored.Count > 0)
            {
                foreach (var next in BoardRun.Exits(unexplored.Pop(), chapter))
                {
                    if (ahead.Add(next))
                        unexplored.Push(next);
                }
            }

            while (vacancies > 0 && candidates.Count > 0)
            {
                var preferred = candidates.FindAll(encounter => behind.Contains(encounter.Space));
                if (preferred.Count == 0)
                    preferred = candidates.FindAll(encounter => ahead.Contains(encounter.Space));
                if (preferred.Count == 0)
                    preferred = candidates;

                var recruit = preferred[random.Next(preferred.Count)];
                recruit.StartPatrolling();
                candidates.Remove(recruit);
                vacancies--;
            }
        }

#if NOAH_WEAPON_TRIAL
        internal BoardEncounter PlaceTrialOpponent(BoardSpace space, BasicEnemy enemy, int level)
        {
            var encounter = new BoardEncounter(space, enemy, level, FearSpecials.Draw(enemy, random), false);
            encounters.Add(encounter);
            return encounter;
        }
#endif

        internal void Defeat(BoardSpace space) => At(space)?.Defeat();
    }
}
