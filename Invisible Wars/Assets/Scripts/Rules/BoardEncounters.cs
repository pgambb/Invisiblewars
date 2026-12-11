using System;
using System.Collections.Generic;

namespace InvisibleWars
{
    public enum BasicEnemy { Warrior, Bowman, FalseProphet, FutureThug, Firebrand, Hewer, RopeCutter, PitchBearer, ScaffoldWrecker, Overseer,
        FalseGuide, CampInfiltrator, RavineAmbusher, PossessedScout, FalseMessenger, ShepherdAmbusher, ArmedInfiltrator }

    public sealed class BoardEncounter
    {
        public BoardSpace Space { get; private set; }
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
            Space = space;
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
        private readonly Random random;
        public IReadOnlyList<BoardEncounter> All => encounters;

        public BoardEncounters(int seed, BoardChapter chapter = BoardChapter.Genesis)
        {
            this.chapter = chapter;
            random = new Random(seed);
            spaceCount = BoardRun.SpaceCount(chapter);
            var roster = chapter switch
            {
                BoardChapter.Jacob => JacobRoster,
                BoardChapter.Abraham => AbrahamRoster,
                BoardChapter.Noah => NoahRoster,
                _ => GenesisRoster
            };
            BasicEnemy Draw() => roster[random.Next(roster.Length)];
            BoardEncounter Make(BoardSpace space, BasicEnemy enemy, bool isPatrol = false, int minimumLevel = 1)
            {
                int roll = random.Next(100);
                int level = roll < 40 ? 1 : roll < 70 ? 2 : roll < 90 ? 3 : 4;
                return new BoardEncounter(space, enemy, Math.Max(minimumLevel, level), FearSpecials.Draw(enemy, random), isPatrol);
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

        public BoardEncounter At(BoardSpace space) =>
            encounters.Find(encounter => !encounter.Defeated && encounter.Space == space);

        internal void AdvancePatrols(BoardSpace hero, IEnumerable<BoardSpace> trail, bool allowInterception = false)
        {
            FillPatrolVacancies(hero, trail);
            var occupied = new HashSet<BoardSpace> { BoardSpace.Boss };
            if (!allowInterception)
                occupied.Add(hero);
            if (chapter == BoardChapter.Jacob)
                occupied.Add(BoardSpace.JabbokBank);
            foreach (var encounter in encounters)
            {
                if (!encounter.Defeated)
                    occupied.Add(encounter.Space);
            }

            var available = new List<BoardSpace>();
            for (int i = 0; i < spaceCount; i++)
            {
                var space = (BoardSpace)i;
                if (!occupied.Contains(space))
                    available.Add(space);
            }

            foreach (var encounter in encounters)
            {
                if (!encounter.IsPatrol || encounter.Defeated)
                    continue;
                if (available.Count == 0)
                    break;

                int index = random.Next(available.Count);
                encounter.MoveTo(available[index]);
                available.RemoveAt(index);
            }
        }

        private void FillPatrolVacancies(BoardSpace hero, IEnumerable<BoardSpace> trail)
        {
            int vacancies = startingPatrolCount - encounters.FindAll(encounter => encounter.IsPatrol && !encounter.Defeated).Count;
            if (vacancies <= 0)
                return;

            var candidates = encounters.FindAll(encounter => !encounter.Defeated && !encounter.IsPatrol && encounter.Space != hero);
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

        internal void Defeat(BoardSpace space) => At(space)?.Defeat();
    }
}
