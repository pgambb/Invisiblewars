using System;
using System.Collections.Generic;

namespace InvisibleWars
{
    public enum BasicEnemy { Warrior, Bowman, FalseProphet, FutureThug, Firebrand, Hewer, RopeCutter, PitchBearer, ScaffoldWrecker, Overseer,
        FalseGuide, CampInfiltrator, RavineAmbusher }

    public sealed class BoardEncounter
    {
        public BoardSpace Space { get; private set; }
        public BasicEnemy Enemy { get; }
        public int Level { get; }
        public FearSpecial Special { get; }
        public bool IsPatrol { get; }
        public bool Defeated { get; private set; }

        internal BoardEncounter(BoardSpace space, BasicEnemy enemy, int level, FearSpecial special, bool isPatrol)
        {
            Space = space;
            Enemy = enemy;
            Level = level;
            Special = special;
            IsPatrol = isPatrol;
        }

        internal void MoveTo(BoardSpace space) => Space = space;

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
        private readonly int spaceCount;
        private readonly List<BoardEncounter> encounters = new List<BoardEncounter>();
        private readonly Random random;
        public IReadOnlyList<BoardEncounter> All => encounters;

        public BoardEncounters(int seed, BoardChapter chapter = BoardChapter.Genesis)
        {
            random = new Random(seed);
            spaceCount = BoardRun.SpaceCount(chapter);
            var roster = chapter switch
            {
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
            }
        }

        public BoardEncounter At(BoardSpace space) =>
            encounters.Find(encounter => !encounter.Defeated && encounter.Space == space);

        internal void AdvancePatrols(BoardSpace hero)
        {
            var occupied = new HashSet<BoardSpace> { hero, BoardSpace.Boss };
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

        internal void Defeat(BoardSpace space) => At(space)?.Defeat();
    }
}
