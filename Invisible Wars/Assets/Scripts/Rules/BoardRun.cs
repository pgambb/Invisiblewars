using System;
using System.Collections.Generic;
using System.Linq;

namespace InvisibleWars
{
    public enum BoardChapter { Genesis, Noah, Abraham }

    public enum BoardSpace
    {
        Start, Fork, UpperRoute, LowerRoute, Rejoin, Boss,
        Warrior, FernBend, CreekBank, CreekBridge, Inn, PineGrove, DeerTrail, MossRock, HighTrail,
        DryCreek, BramblePass, Ravine, Treasure, HollowLog, FoxTrail, RavineEnd, RidgePath, StandingStone,
        WorkLane, SawPit, RopeStacks, ToolShed, TimberRuts, PitchCover,
        BurntCart, Shallows, Reeds, BrokenCrossing, StreamCache, SupportBeams,
        CampWatch, TetherLines, SplitStone, FirstLie, WadiShelf, GoatTrack,
        StoneCistern, TravelersTent, SecondLie, LimestoneGate, FallenLintel, BasinRim
    }

    public sealed class BoardRun
    {
        private static readonly BoardSpace[][] GenesisConnections = BuildConnections(BoardChapter.Genesis);
        private static readonly BoardSpace[][] NoahConnections = BuildConnections(BoardChapter.Noah);
        private static readonly BoardSpace[][] AbrahamConnections = BuildConnections(BoardChapter.Abraham);
        private const int DamagePerFear = 4;
        private const int ActivationPointsPerWorldFear = 3;

        private BoardSpace? chosenRoute;
        private bool stoppedByPatrol;
        private int damageTowardFear;
        private readonly Stack<BoardSpace> trail = new Stack<BoardSpace>();
        private readonly HashSet<BoardSpace> resolvedDeceptions = new HashSet<BoardSpace>();
        private readonly HashSet<BoardSpace> openedCaches = new HashSet<BoardSpace>();

        public BoardSpace Position { get; private set; } = BoardSpace.Start;
        public int RemainingSteps { get; private set; }
        public int Fear { get; private set; }
        public int FearBonus => Fear * ActivationPointsPerWorldFear;
        public int Score { get; private set; }
        public int HeroLevel => HeroOccupations.LevelForScore(Score);
        public bool BoardAbilityUsed { get; private set; }
        public bool PitchMarked { get; internal set; }
        public bool LandedExactly { get; private set; }
        public BoardEncounters Encounters { get; }
        public BoardChapter Chapter { get; }
        public bool Finished => Position == BoardSpace.Boss;
        public bool CanRoll => !Finished && RemainingSteps == 0;
        public bool IsJunction => Exits(Position, Chapter).Count > 1;
        public bool NeedsRoute => RemainingSteps > 0 && !chosenRoute.HasValue && IsJunction;

        public BoardRun(int encounterSeed = 0, BoardChapter chapter = BoardChapter.Genesis, int startingScore = 0)
        {
            Chapter = chapter;
            Score = startingScore;
            Encounters = new BoardEncounters(encounterSeed, chapter);
        }

        public static int SpaceCount(BoardChapter chapter) => chapter switch
        {
            BoardChapter.Abraham => 48,
            BoardChapter.Noah => 36,
            _ => 24
        };

        public static IReadOnlyList<BoardSpace> Exits(BoardSpace space, BoardChapter chapter = BoardChapter.Genesis) =>
            (chapter switch
            {
                BoardChapter.Abraham => AbrahamConnections,
                BoardChapter.Noah => NoahConnections,
                _ => GenesisConnections
            })[(int)space];

        private static BoardSpace[][] BuildConnections(BoardChapter chapter)
        {
            var exits = new BoardSpace[SpaceCount(chapter)][];
            if (chapter == BoardChapter.Abraham)
            {
                Link(exits, BoardSpace.Start, BoardSpace.CampWatch, BoardSpace.Warrior, BoardSpace.TetherLines,
                    BoardSpace.WorkLane, BoardSpace.SawPit, BoardSpace.BurntCart, BoardSpace.SplitStone, BoardSpace.Fork);
                Link(exits, BoardSpace.UpperRoute, BoardSpace.FernBend, BoardSpace.CreekBank, BoardSpace.CreekBridge,
                    BoardSpace.Shallows, BoardSpace.Reeds, BoardSpace.FirstLie, BoardSpace.BrokenCrossing,
                    BoardSpace.WadiShelf, BoardSpace.GoatTrack, BoardSpace.StoneCistern, BoardSpace.Inn,
                    BoardSpace.Treasure, BoardSpace.StreamCache, BoardSpace.PineGrove, BoardSpace.DeerTrail,
                    BoardSpace.MossRock, BoardSpace.HighTrail, BoardSpace.Rejoin);
                Link(exits, BoardSpace.LowerRoute, BoardSpace.DryCreek, BoardSpace.PitchCover, BoardSpace.BramblePass,
                    BoardSpace.Ravine, BoardSpace.SecondLie, BoardSpace.HollowLog, BoardSpace.FoxTrail,
                    BoardSpace.RavineEnd, BoardSpace.TravelersTent, BoardSpace.Rejoin);
                Link(exits, BoardSpace.Rejoin, BoardSpace.SupportBeams, BoardSpace.RopeStacks, BoardSpace.TimberRuts,
                    BoardSpace.ToolShed, BoardSpace.LimestoneGate, BoardSpace.RidgePath, BoardSpace.FallenLintel,
                    BoardSpace.StandingStone, BoardSpace.BasinRim, BoardSpace.Boss);
                exits[(int)BoardSpace.StoneCistern] = new[] { BoardSpace.Inn, BoardSpace.StreamCache };
            }
            else if (chapter == BoardChapter.Noah)
            {
                Link(exits, BoardSpace.Start, BoardSpace.Warrior, BoardSpace.WorkLane, BoardSpace.SawPit,
                    BoardSpace.TimberRuts, BoardSpace.Inn, BoardSpace.Treasure, BoardSpace.Fork);
                Link(exits, BoardSpace.UpperRoute, BoardSpace.FernBend, BoardSpace.CreekBank, BoardSpace.CreekBridge,
                    BoardSpace.DryCreek, BoardSpace.Shallows, BoardSpace.Reeds, BoardSpace.BrokenCrossing,
                    BoardSpace.StreamCache, BoardSpace.PineGrove, BoardSpace.DeerTrail, BoardSpace.MossRock,
                    BoardSpace.HighTrail, BoardSpace.Rejoin);
                Link(exits, BoardSpace.LowerRoute, BoardSpace.PitchCover, BoardSpace.BramblePass, BoardSpace.Ravine,
                    BoardSpace.BurntCart, BoardSpace.HollowLog, BoardSpace.FoxTrail, BoardSpace.RavineEnd, BoardSpace.Rejoin);
                Link(exits, BoardSpace.Rejoin, BoardSpace.SupportBeams, BoardSpace.RopeStacks, BoardSpace.ToolShed,
                    BoardSpace.RidgePath, BoardSpace.StandingStone, BoardSpace.Boss);
                exits[(int)BoardSpace.BrokenCrossing] = new[] { BoardSpace.PineGrove, BoardSpace.StreamCache };
            }
            else
            {
                Link(exits, BoardSpace.Start, BoardSpace.Warrior, BoardSpace.Fork);
                Link(exits, BoardSpace.UpperRoute, BoardSpace.FernBend, BoardSpace.CreekBank, BoardSpace.CreekBridge,
                    BoardSpace.Inn, BoardSpace.PineGrove, BoardSpace.DeerTrail, BoardSpace.MossRock, BoardSpace.HighTrail,
                    BoardSpace.Rejoin);
                Link(exits, BoardSpace.LowerRoute, BoardSpace.DryCreek, BoardSpace.BramblePass, BoardSpace.Ravine,
                    BoardSpace.Treasure, BoardSpace.HollowLog, BoardSpace.FoxTrail, BoardSpace.RavineEnd, BoardSpace.Rejoin);
                Link(exits, BoardSpace.Rejoin, BoardSpace.RidgePath, BoardSpace.StandingStone, BoardSpace.Boss);
            }
            exits[(int)BoardSpace.Fork] = new[] { BoardSpace.UpperRoute, BoardSpace.LowerRoute };
            exits[(int)BoardSpace.Boss] = Array.Empty<BoardSpace>();
            return exits;
        }

        internal void RallySaboteurs() => Fear += 2;

        public bool TryUseBoardAbility()
        {
            if (HeroLevel < 3 || BoardAbilityUsed)
                return false;
            BoardAbilityUsed = true;
            return true;
        }

        public bool TryResolveDeception() => Chapter == BoardChapter.Abraham && LandedExactly
            && Position is (BoardSpace.FirstLie or BoardSpace.SecondLie) && resolvedDeceptions.Add(Position);

        public bool TryClaimCache() =>
            (Position == BoardSpace.Treasure || (Chapter != BoardChapter.Genesis && Position == BoardSpace.StreamCache)) &&
            (LandedExactly || stoppedByPatrol) && Encounters.At(Position) == null && openedCaches.Add(Position);

        public IReadOnlyList<BoardSpace> Retrace(int steps)
        {
            var destinations = new List<BoardSpace>();
            for (int i = 0; i < steps && trail.Count > 0; i++)
            {
                Position = trail.Pop();
                destinations.Add(Position);
            }
            LandedExactly = false;
            stoppedByPatrol = false;
            return destinations;
        }

        private static void Link(BoardSpace[][] exits, params BoardSpace[] trail)
        {
            for (int i = 0; i < trail.Length - 1; i++)
                exits[(int)trail[i]] = new[] { trail[i + 1] };
        }

        public bool TryRoll(int result)
        {
            if (!CanRoll || result is < 1 or > 6)
                return false;

            RemainingSteps = result;
            LandedExactly = false;
            stoppedByPatrol = false;
            Fear++;
            Encounters.AdvancePatrols(Position);
            return true;
        }

        public void RecordWarriorDamage(int damage)
        {
            if (damage <= 0)
                return;

            damageTowardFear += damage;
            Fear += damageTowardFear / DamagePerFear;
            damageTowardFear %= DamagePerFear;
        }

        public bool TrySpendFear(int sharedCost, int totalCost)
        {
            if (sharedCost < 0 || totalCost < sharedCost || Fear < sharedCost)
                return false;

            Fear -= sharedCost;
                return true;
        }

        public bool TryChooseRoute(BoardSpace route)
        {
            if (!NeedsRoute || !Exits(Position, Chapter).Contains(route))
                return false;

            chosenRoute = route;
            return true;
        }

        public bool TryStep(out BoardSpace destination)
        {
            destination = Position;
            if (RemainingSteps == 0 || NeedsRoute)
                return false;

            trail.Push(Position);
            Position = destination = chosenRoute ?? Exits(Position, Chapter)[0];
            chosenRoute = null;
            LandedExactly = RemainingSteps == 1;
            stoppedByPatrol = Encounters.At(destination)?.IsPatrol == true;
            RemainingSteps = Finished || stoppedByPatrol ? 0 : RemainingSteps - 1;
            return true;
        }

        public void DefeatEncounter() => Encounters.Defeat(Position);

        public int AddAnswerScore(QuestionDifficulty difficulty, double secondsRemaining)
        {
            int points = PotentialAnswerScore(difficulty, secondsRemaining);
            Score += points;
            return points;
        }

        public static int PotentialAnswerScore(QuestionDifficulty difficulty, double secondsRemaining) =>
            secondsRemaining > 0d ? 100 * ((int)difficulty + 1) + (int)Math.Clamp(secondsRemaining * 5, 0d, 99d) : 0;
    }
}
