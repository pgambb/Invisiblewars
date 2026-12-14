using System;
using System.Collections.Generic;

namespace InvisibleWars
{
    public enum BasicEnemy { Warrior, Bowman, FalseProphet, FutureThug, Firebrand, Hewer, RopeCutter, PitchBearer, ScaffoldWrecker, Overseer,
        FalseGuide, CampInfiltrator, RavineAmbusher, PossessedScout, FalseMessenger, ShepherdAmbusher, ArmedInfiltrator }

    public sealed class BoardEncounter
    {
        public BoardSpace Space { get; private set; }
        public BoardSpace Origin { get; }
        public BasicEnemy Enemy { get; }
        public int Level { get; }
        public FearSpecial Special { get; }
        public bool IsPatrol { get; private set; }
        public bool Defeated { get; private set; }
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

    public sealed class BoardEncounters
    {
        private static readonly BoardSpace[] Camps =
        {
            BoardSpace.UpperRoute, BoardSpace.FernBend, BoardSpace.CreekBank, BoardSpace.HighTrail,
            BoardSpace.LowerRoute, BoardSpace.DryCreek, BoardSpace.BramblePass, BoardSpace.Ravine,
            BoardSpace.RavineEnd, BoardSpace.RidgePath, BoardSpace.StandingStone
        };

        private static readonly BasicEnemy[] GenesisRoster = { BasicEnemy.Warrior, BasicEnemy.Bowman, BasicEnemy.FalseProphet, BasicEnemy.FutureThug };
        private static readonly BasicEnemy[] NoahRoster = { BasicEnemy.Firebrand, BasicEnemy.Hewer, BasicEnemy.RopeCutter,
            BasicEnemy.PitchBearer, BasicEnemy.ScaffoldWrecker, BasicEnemy.Overseer };
        private static readonly BasicEnemy[] AbrahamRoster = { BasicEnemy.FalseGuide, BasicEnemy.CampInfiltrator, BasicEnemy.RavineAmbusher };
        private static readonly BasicEnemy[] JacobRoster = { BasicEnemy.PossessedScout, BasicEnemy.FalseMessenger,
            BasicEnemy.ShepherdAmbusher, BasicEnemy.ArmedInfiltrator };
        private readonly int spaceCount;
        private int startingPatrolCount;
        private readonly BoardChapter chapter;
        private readonly List<BoardEncounter> encounters = new List<BoardEncounter>();
        private readonly HashSet<BoardSpace> traps = new();
        private readonly Random random;
        public IReadOnlyList<BoardEncounter> All => encounters;
        internal IEnumerable<BoardSpace> Traps => traps;
        internal Dictionary<BoardEncounter, List<BoardSpace>> ChariotMoves { get; } = new();
        private const int AltarSearchChance = 15;

        internal void MoveChariots(BoardSpace hero) => MoveChariotsOnLoop(hero, null);

        internal void MoveChariotsOnLoop(BoardSpace hero, BoardSpace? altar)
        {
            ChariotMoves.Clear();
            if (ExodusRoute.Protected(hero)) return;
            FillPatrolVacancies(hero, Array.Empty<BoardSpace>());
            var loop = ExodusRoute.Loop;
            var distances = ExodusRoute.DistancesFrom(hero);
            bool seekAltar = altar.HasValue && random.Next(100) < AltarSearchChance;
            foreach (var patrol in encounters)
            {
                if (patrol.Defeated || !patrol.IsPatrol) continue;
                int at = Array.IndexOf(loop, patrol.Space);
                if (at < 0 || patrol.Space == hero) continue;
                int Index(int index) => (index + loop.Length) % loop.Length;
                int forward = distances[(int)loop[Index(at + 1)]];
                int back = distances[(int)loop[Index(at - 1)]];
                int direction = distances[(int)patrol.Space] <= 8 && forward != back
                    ? (forward < back ? 1 : -1) : (random.Next(2) == 0 ? 1 : -1);
                var route = new List<BoardSpace>();
                int steps = random.Next(2, 6);
                if (seekAltar && distances[(int)patrol.Space] > 8)
                {
                    for (int reach = 1; reach <= steps; reach++)
                    {
                        if (loop[Index(at + reach)] == altar) { direction = 1; break; }
                        if (loop[Index(at - reach)] == altar) { direction = -1; break; }
                    }
                }
                for (int step = 1; step <= steps; step++)
                {
                    var next = loop[Index(at + step * direction)];
                    var occupant = At(next);
                    if (occupant != null) break;
                    route.Add(next);
                    if (next == hero || seekAltar && next == altar) break;
                }
                if (route.Count == 0) continue;
                patrol.MoveTo(route[^1]);
                ChariotMoves.Add(patrol, route);
                if (patrol.Space == hero) break;
            }
        }
        internal bool TryRemoveTrap(BoardSpace space) => traps.Remove(space);
        internal static int TrapChance(int level) => level switch { 1 => 10, 2 => 18, 3 => 36, _ => 48 };

        public BoardEncounters(int seed, BoardChapter chapter = BoardChapter.Genesis)
        {
            this.chapter = chapter;
            random = new Random(seed);
            spaceCount = BoardRun.SpaceCount(chapter);
            if (chapter == BoardChapter.Wilderness) return;
            var roster = chapter switch
            {
                BoardChapter.Jacob or BoardChapter.Joseph => JacobRoster,
                BoardChapter.Abraham => AbrahamRoster,
                BoardChapter.Noah => NoahRoster,
                _ => GenesisRoster
            };
            BasicEnemy Draw() => roster[random.Next(roster.Length)];
            BoardEncounter Make(BoardSpace space, BasicEnemy enemy, bool isPatrol = false, int minimumLevel = 1)
            {
                int roll = random.Next(100);
                int level = LevelForRoll(chapter, roll);
                return new BoardEncounter(space, enemy, Math.Max(minimumLevel, level), FearSpecials.Draw(enemy, random), isPatrol);
            }

            if (chapter == BoardChapter.Moses)
            {
                foreach (var space in new[] { BoardSpace.Warrior, BoardSpace.SplitStone,
                    BoardSpace.FernBend, BoardSpace.CreekBridge, BoardSpace.Reeds, BoardSpace.StoneCistern,
                    BoardSpace.DeerTrail, BoardSpace.DryCreek, BoardSpace.HollowLog, BoardSpace.TravelersTent,
                    BoardSpace.RopeStacks, BoardSpace.TimberRuts })
                    encounters.Add(Make(space, random.Next(2) == 0 ? BasicEnemy.Warrior : BasicEnemy.Bowman));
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

            void AddPatrol(BoardSpace first, BoardSpace second)
            {
                var start = random.Next(2) == 0 ? first : second;
                encounters.Add(Make(start, Draw(), isPatrol: true));
                startingPatrolCount++;
            }
        }

        internal static int TypicalLevel(BoardChapter chapter) => chapter switch
        {
            BoardChapter.Genesis => 1,
            BoardChapter.Noah => 2,
            _ => 3
        };

        internal static int LevelForRoll(BoardChapter chapter, int roll)
        {
            var (low, middle, high) = chapter switch
            {
                BoardChapter.Genesis => (72, 98, 100),
                BoardChapter.Noah => (10, 73, 98),
                BoardChapter.Abraham => (5, 40, 90),
                BoardChapter.Jacob => (3, 25, 80),
                BoardChapter.Joseph => (0, 15, 65),
                BoardChapter.Moses => (0, 12, 62),
                _ => throw new ArgumentOutOfRangeException(nameof(chapter))
            };
            return roll < low ? 1 : roll < middle ? 2 : roll < high ? 3 : 4;
        }

        public BoardEncounter At(BoardSpace space) =>
            encounters.Find(encounter => !encounter.Defeated && encounter.Space == space);

        internal void AdvancePatrols(BoardSpace hero, IEnumerable<BoardSpace> trail, bool allowInterception = false, BoardSpace? altar = null)
        {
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

            // One search roll per patrol phase keeps large patrol groups from multiplying the bonus.
            bool seekAltar = altar.HasValue && available.Contains(altar.Value) && random.Next(100) < AltarSearchChance;
            foreach (var encounter in encounters)
            {
                if (!encounter.IsPatrol || encounter.Defeated)
                    continue;
                if (available.Count == 0)
                    break;

                int index = seekAltar ? available.IndexOf(altar.Value) : random.Next(available.Count);
                seekAltar = false;
                var target = available[index];
                if (target != altar && target != hero && CanSetTrap(encounter.Enemy, target) && random.Next(100) < TrapChance(encounter.Level))
                {
                    traps.Add(target);
                    encounter.Defeat();
                }
                else
                    encounter.MoveTo(target);
                available.RemoveAt(index);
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

            var candidates = encounters.FindAll(encounter => !encounter.Defeated && !encounter.IsPatrol && encounter.Space != hero &&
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
