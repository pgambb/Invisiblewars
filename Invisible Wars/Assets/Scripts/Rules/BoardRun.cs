using System;
using System.Collections.Generic;
using System.Linq;

namespace InvisibleWars
{
    public enum BoardChapter { Genesis, Noah, Abraham, Jacob, Joseph, Moses, Wilderness }

    public enum BoardSpace
    {
        Start, Fork, UpperRoute, LowerRoute, Rejoin, Boss,
        Warrior, FernBend, CreekBank, CreekBridge, Inn, PineGrove, DeerTrail, MossRock, HighTrail,
        DryCreek, BramblePass, Ravine, Treasure, HollowLog, FoxTrail, RavineEnd, RidgePath, StandingStone,
        WorkLane, SawPit, RopeStacks, ToolShed, TimberRuts, PitchCover,
        BurntCart, Shallows, Reeds, BrokenCrossing, StreamCache, SupportBeams,
        CampWatch, TetherLines, SplitStone, FirstLie, WadiShelf, GoatTrack,
        StoneCistern, TravelersTent, SecondLie, LimestoneGate, FallenLintel, BasinRim,
        JabbokBank, CampLantern, GiftDroves, NightWatch, MessengerPost, TorchRise, SheepTrack, MoonPool, RiverFord, RavineWatch, FalseStandard, FordGuard
    }

    public sealed class BoardRun
    {
        private static readonly BoardSpace[][] GenesisConnections = BuildConnections(BoardChapter.Genesis);
        private static readonly BoardSpace[][] NoahConnections = BuildConnections(BoardChapter.Noah);
        private static readonly BoardSpace[][] AbrahamConnections = BuildConnections(BoardChapter.Abraham);
        private static readonly BoardSpace[][] JacobConnections = BuildConnections(BoardChapter.Jacob);
        private static readonly BoardSpace[][] JosephConnections = BuildConnections(BoardChapter.Joseph);
        private static readonly BoardSpace[][] MosesConnections = BuildConnections(BoardChapter.Moses);
        private static readonly BoardSpace[][] WildernessConnections = BuildConnections(BoardChapter.Wilderness);
        // Patrols and visibility follow physical roads in either direction.
        internal static readonly BoardSpace[][] EdenRoads = BuildEdenRoads();
        private static BoardSpace[][] BuildEdenRoads()
        {
            var roads = GenesisConnections.Select(_ => new HashSet<BoardSpace>()).ToArray();
            for (int i=0; i<roads.Length; i++)
                foreach (var next in GenesisConnections[i])
                {
                    roads[i].Add(next);
                    roads[(int)next].Add((BoardSpace)i);
                }
            return roads.Select(neighbors => neighbors.OrderBy(space => space).ToArray()).ToArray();
        }

        internal static int[] EdenDistances(BoardSpace origin)
        {
            int[] distances = Enumerable.Repeat(int.MaxValue,EdenRoads.Length).ToArray();
            var queue = new Queue<BoardSpace>();
            distances[(int)origin] = 0;
            queue.Enqueue(origin);
            while(queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach(var next in EdenRoads[(int)current])
                {
                    if(distances[(int)next] != int.MaxValue) continue;
                    distances[(int)next] = distances[(int)current]+1;
                    queue.Enqueue(next);
                }
            }
            return distances;
        }

        internal int EdenMinutes { get; private set; } = 13*60;
        internal HashSet<BoardSpace> EdenSeen { get; } = new();
        internal HashSet<BoardSpace> EdenInSight { get; } = new();
        private int EdenHour => EdenMinutes / 60 % 24;
        private int EdenPhase => EdenHour < 4 || EdenHour >= 20 ? 2 : EdenHour < 6 ? 3 : EdenHour >= 18 ? 1 : 0;
        internal EnvironmentalFear WorldEffects { get; } = new EnvironmentalFear();
        private int unnaturalNightEnd;
        private int nightRollChecked = -1;
        internal bool UnnaturalNight => WorldEffects.Bane == BoardBane.UnnaturalNight && EdenMinutes < unnaturalNightEnd;
        internal bool RollUnnaturalNight(int roll)
        {
            if (Chapter != BoardChapter.Genesis || nightRollChecked == RollNumber) return false;
            nightRollChecked = RollNumber;
            return unnaturalNightEnd == 0 && EdenPhase == 0 && !AltarStanding && !WorldEffects.AltarProtection &&
                Fear >= 20 && roll >= 0 && roll < Math.Min(20, Fear - 10);
        }

        internal void CastUnnaturalNight()
        {
            RemoveWorldFear(EnvironmentalFear.Cost(BoardBane.UnnaturalNight));
            WorldEffects.Apply(BoardBane.UnnaturalNight);
            unnaturalNightEnd = EdenMinutes + 240;
            Encounters.SetNightWatch(true, Position);
            RefreshEdenSight(false);
        }
        internal string BoardTime => UnnaturalNight ? $"{EdenHour:00}:{EdenMinutes%60:00} · Unnatural Night · {(unnaturalNightEnd-EdenMinutes+59)/60}h left" : Chapter == BoardChapter.Genesis ? $"{EdenHour:00}:{EdenMinutes%60:00} {PhaseName}" : PhaseName;
        internal void AdvanceEdenTime(int minutes)
        {
            if (Chapter != BoardChapter.Genesis) return;
            int end = EdenMinutes + minutes;
            for (int hour = EdenMinutes / 60; hour < end / 60; hour++)
                Fear += hour % 24 < 4 || hour % 24 >= 20 || (UnnaturalNight && (hour + 1) * 60 <= unnaturalNightEnd) ? 2 : 1;
            EdenMinutes = end;
            if (unnaturalNightEnd > 0 && end >= unnaturalNightEnd)
                WorldEffects.ExpireUnnaturalNight();
            Encounters.SetNightWatch(AtNight, Position);
            RefreshEdenSight(false);
        }

        internal void RevealEdenArrival()
        {
            if (Chapter != BoardChapter.Genesis) return;
            RefreshEdenSight(true);
        }

        private void RefreshEdenSight(bool discover)
        {
            int[] distances = EdenDistances(Position);
            EdenInSight.Clear();
            for(int i=0;i<distances.Length;i++)
                if (distances[i] <= (AtNight ? 1 : 2))
                {
                    if (discover) EdenSeen.Add((BoardSpace)i);
                    if (EdenSeen.Contains((BoardSpace)i)) EdenInSight.Add((BoardSpace)i);
                }
        }
        internal bool SeaOpened { get; set; }
        internal bool LastCampCleared { get; set; }
        internal HashSet<BoardSpace> VolleyHexes { get; } = new();
        public const int SearchFaithCost = 4;
        public const int RestLimit = 4;
        private const int DamagePerFear = 4;
        private const int ActivationPointsPerWorldFear = 3;

        private BoardSpace? chosenRoute;
        private bool stoppedByPatrol;
        private bool landedOnEmptyGround;
        private readonly HashSet<BoardSpace> searchedSpaces = new HashSet<BoardSpace>();
        private int damageTowardFear;
        private readonly Stack<BoardSpace> trail = new Stack<BoardSpace>();
        private readonly HashSet<BoardSpace> resolvedDeceptions = new HashSet<BoardSpace>();
        private readonly HashSet<BoardSpace> openedCaches = new HashSet<BoardSpace>();

        public BoardSpace Position { get; private set; } = BoardSpace.Start;
        internal int CompletedMoves { get; private set; }
        internal int LightPhase => Chapter == BoardChapter.Genesis ? (UnnaturalNight ? 2 : EdenPhase) : Chapter == BoardChapter.Moses && (SeaOpened || Position == ExodusRoute.Shore)
            ? 2 : ExodusRoute.LightPhase(CompletedMoves);
        internal int NightNumber => Chapter == BoardChapter.Genesis ? (UnnaturalNight ? (unnaturalNightEnd / 60 % 24 >= 20 ? (unnaturalNightEnd + 240) / 1440 : -2) : (EdenMinutes + 240) / 1440) : CompletedMoves / 6;
        internal bool AtNight => LightPhase == 2;
        internal string PhaseName => LightPhase switch { 1 => "Dusk", 2 => "Night", 3 => "Dawn", _ => "Day" };
        internal void CompleteBoardMove()
        {
            if (CompletedMoves == RollNumber) return;
            CompletedMoves = RollNumber;
            if (Chapter == BoardChapter.Noah) Encounters.SetNightWatch(AtNight, Position);
        }

        internal int RollNumber { get; private set; }
        public int RemainingSteps { get; private set; }
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
        private int worldFearBalance;
        internal bool UnlimitedWorldFear { get; set; }
        public int Fear
        {
            get => UnlimitedWorldFear ? Math.Max(32, worldFearBalance) : worldFearBalance;
            private set { if (!UnlimitedWorldFear) worldFearBalance = value; }
        }
        internal void AdjustConstructWorldFear(int delta) => Fear = Math.Clamp(Fear + delta, 0, 99);
#else
        public int Fear { get; private set; }
#endif
        public int FearBonus => Fear * ActivationPointsPerWorldFear;
        public int Score { get; private set; }
        internal int? SimulationLevel { get; set; }
        public int HeroLevel => SimulationLevel ?? HeroOccupations.LevelForScore(Score);
        public bool BoardAbilityUsed { get; private set; }
        public bool PitchMarked { get; internal set; }
        public bool LandedExactly { get; private set; }
        public int RestsLeft { get; private set; }
        public bool CampingGearUsed { get; private set; }
        public bool CanSearch => IsFieldLanding && RestsLeft > 0 && !searchedSpaces.Contains(Position);
        public int AltarStages { get; private set; }
        public BoardSpace AltarSpace { get; private set; }
        public bool AltarStanding => AltarStages == 4;
        public bool CanBuildAltar => IsFieldLanding && !AltarStanding;
        internal void FinishAltarQuestion(bool correct)
        {
            if (AltarStages == 0) AltarSpace = Position;
            AltarStages = correct ? AltarStages + 1 : 0;
        }

        private void CheckAltarAfterPatrols()
        {
            if (AltarStanding && Position != AltarSpace && Encounters.At(AltarSpace)?.IsPatrol == true)
                AltarStages = 0;
        }

        private void LeaveAltarSpace()
        {
            if (!AltarStanding) AltarStages = 0;
        }

        public bool CanRest => IsFieldLanding && RestsLeft > 0;
        private bool IsFieldLanding => landedOnEmptyGround && (CanRoll || Chapter == BoardChapter.Genesis && NeedsRoute) && Encounters.At(Position) == null;
        public BoardEncounters Encounters { get; }
        internal TravelingIdol Idol { get; }
        internal void GainIdolFear() => Fear++;
        internal bool BearerAtHero => Idol?.Broken == false && Idol.Bearer is BoardEncounter bearer && !bearer.Defeated && bearer.Space == Position;
        public BoardChapter Chapter { get; }
        public bool Finished => Chapter == BoardChapter.Wilderness ? (int)Position == 45 : Position == BoardSpace.Boss;
        public bool CanRoll => !Finished && RemainingSteps == 0;
        internal IReadOnlyList<BoardSpace> TravelOptions => Chapter == BoardChapter.Genesis
            ? EdenRoads[(int)Position] : Exits(Position, Chapter);
        internal BoardSpace EdenChestSpace { get; }
        internal bool EdenChestAvailable => Chapter == BoardChapter.Genesis && Position == EdenChestSpace &&
            !openedCaches.Contains(Position);
        internal bool TryOpenEdenChest() => EdenChestAvailable && openedCaches.Add(Position);
        public bool IsJunction => Chapter == BoardChapter.Genesis ? EdenRoads[(int)Position].Length > 2 : Exits(Position, Chapter).Count > 1;
        public bool NeedsRoute => RemainingSteps > 0 && !chosenRoute.HasValue && (Chapter == BoardChapter.Genesis || IsJunction);

        public BoardRun(int encounterSeed = 0, BoardChapter chapter = BoardChapter.Genesis, int startingScore = 0, int? chestSeed = null)
        {
            Chapter = chapter;
            RevealEdenArrival();
            int idolChance = chapter switch { BoardChapter.Genesis => 5, BoardChapter.Abraham => 15, _ => 0 };
            if (idolChance > 0 && new Random(encounterSeed ^ 0x194FA).Next(100) < idolChance)
                Idol = new TravelingIdol();
            Score = startingScore;
            Encounters = new BoardEncounters(encounterSeed, chapter);
            if (chapter == BoardChapter.Genesis)
            {
                var candidates = Enumerable.Range(0, EdenRoads.Length).Select(i => (BoardSpace)i)
                    .Where(space => space is not (BoardSpace.Start or BoardSpace.Inn or BoardSpace.Boss)
                        && Encounters.At(space) == null && !Encounters.Traps.Contains(space)).ToArray();
                EdenChestSpace = candidates[new Random(chestSeed ?? (encounterSeed ^ 0x31CE)).Next(candidates.Length)];
            }
        }

        public static int SpaceCount(BoardChapter chapter) => chapter switch
        {
            BoardChapter.Wilderness => 46,
            BoardChapter.Jacob => 60,
            BoardChapter.Abraham or BoardChapter.Joseph or BoardChapter.Moses => 48,
            BoardChapter.Noah or BoardChapter.Genesis => 36,
            _ => 24
        };

        public static IReadOnlyList<BoardSpace> Exits(BoardSpace space, BoardChapter chapter = BoardChapter.Genesis) =>
            (chapter switch
            {
                BoardChapter.Wilderness => WildernessConnections,
                BoardChapter.Moses => MosesConnections,
                BoardChapter.Joseph => JosephConnections,
                BoardChapter.Jacob => JacobConnections,
                BoardChapter.Abraham => AbrahamConnections,
                BoardChapter.Noah => NoahConnections,
                _ => GenesisConnections
            })[(int)space];

        private static BoardSpace[][] BuildConnections(BoardChapter chapter)
        {
            var exits = new BoardSpace[SpaceCount(chapter)][];
            if (chapter == BoardChapter.Wilderness)
            {
                for (int i = 0; i < 40; i++)
                    exits[i] = i % 10 == 0 ? new[] { (BoardSpace)(i+1), (BoardSpace)(40+i/10) } : new[] { (BoardSpace)((i+1)%40) };
                for (int i = 0; i < 4; i++) exits[40+i] = new[] { (BoardSpace)(10*i+4) };
                exits[44] = new[] { (BoardSpace)45 };
                exits[45] = Array.Empty<BoardSpace>();
                return exits;
            }
            if (chapter == BoardChapter.Moses)
            {
                Link(exits, ExodusRoute.Approach);
                Link(exits, ExodusRoute.Ridge.Append(BoardSpace.Rejoin).ToArray());
                Link(exits, ExodusRoute.Reeds.Append(BoardSpace.Rejoin).ToArray());
                Link(exits, ExodusRoute.Finale);
            }
            else if (chapter == BoardChapter.Joseph)
            {
                Link(exits, BoardSpace.Start, BoardSpace.CampWatch, BoardSpace.Warrior, BoardSpace.TetherLines,
                    BoardSpace.WorkLane, BoardSpace.SawPit, BoardSpace.BurntCart, BoardSpace.SplitStone, BoardSpace.Fork);
                Link(exits, BoardSpace.UpperRoute, BoardSpace.FernBend, BoardSpace.CreekBank, BoardSpace.CreekBridge,
                    BoardSpace.Shallows, BoardSpace.Reeds, BoardSpace.WadiShelf, BoardSpace.GoatTrack,
                    BoardSpace.StoneCistern, BoardSpace.Inn, BoardSpace.PineGrove, BoardSpace.DeerTrail,
                    BoardSpace.MossRock, BoardSpace.HighTrail, BoardSpace.Rejoin);
                Link(exits, BoardSpace.LowerRoute, BoardSpace.DryCreek, BoardSpace.PitchCover, BoardSpace.BramblePass,
                    BoardSpace.Ravine, BoardSpace.SecondLie, BoardSpace.HollowLog, BoardSpace.FoxTrail,
                    BoardSpace.RavineEnd, BoardSpace.Treasure, BoardSpace.TravelersTent, BoardSpace.StreamCache,
                    BoardSpace.BrokenCrossing, BoardSpace.FirstLie, BoardSpace.Rejoin);
                Link(exits, BoardSpace.Rejoin, BoardSpace.SupportBeams, BoardSpace.RopeStacks, BoardSpace.TimberRuts,
                    BoardSpace.ToolShed, BoardSpace.LimestoneGate, BoardSpace.RidgePath, BoardSpace.FallenLintel,
                    BoardSpace.StandingStone, BoardSpace.BasinRim, BoardSpace.Boss);
            }
            else if (chapter == BoardChapter.Jacob)
            {
                Link(exits, BoardSpace.Start, BoardSpace.CampWatch, BoardSpace.CampLantern, BoardSpace.TetherLines,
                    BoardSpace.GiftDroves, BoardSpace.WorkLane, BoardSpace.NightWatch, BoardSpace.RopeStacks,
                    BoardSpace.TravelersTent, BoardSpace.TimberRuts, BoardSpace.MessengerPost, BoardSpace.Warrior,
                    BoardSpace.BurntCart, BoardSpace.SplitStone, BoardSpace.FirstLie, BoardSpace.SawPit,
                    BoardSpace.TorchRise, BoardSpace.Fork);
                Link(exits, BoardSpace.LowerRoute, BoardSpace.DryCreek, BoardSpace.BramblePass, BoardSpace.Ravine,
                    BoardSpace.RavineWatch, BoardSpace.SecondLie, BoardSpace.HollowLog, BoardSpace.FoxTrail,
                    BoardSpace.RavineEnd, BoardSpace.Rejoin);
                Link(exits, BoardSpace.UpperRoute, BoardSpace.FernBend, BoardSpace.SheepTrack, BoardSpace.CreekBank,
                    BoardSpace.Inn, BoardSpace.PineGrove, BoardSpace.Reeds, BoardSpace.CreekBridge,
                    BoardSpace.MoonPool, BoardSpace.JabbokBank, BoardSpace.Shallows, BoardSpace.StreamCache,
                    BoardSpace.StoneCistern, BoardSpace.BrokenCrossing, BoardSpace.RiverFord, BoardSpace.Rejoin);
                Link(exits, BoardSpace.Rejoin, BoardSpace.DeerTrail, BoardSpace.GoatTrack, BoardSpace.HighTrail,
                    BoardSpace.MossRock, BoardSpace.SupportBeams, BoardSpace.LimestoneGate, BoardSpace.WadiShelf,
                    BoardSpace.RidgePath, BoardSpace.StandingStone, BoardSpace.FallenLintel, BoardSpace.FalseStandard,
                    BoardSpace.BasinRim, BoardSpace.PitchCover, BoardSpace.ToolShed, BoardSpace.Treasure,
                    BoardSpace.FordGuard, BoardSpace.Boss);
            }
            else if (chapter == BoardChapter.Abraham)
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
                // Spur tips lead back to the junction where the player left the main road.
                exits[(int)BoardSpace.Warrior] = new[] { BoardSpace.Fork, BoardSpace.WorkLane };
                exits[(int)BoardSpace.WorkLane] = new[] { BoardSpace.SawPit, BoardSpace.Warrior };
                exits[(int)BoardSpace.SawPit] = new[] { BoardSpace.WorkLane, BoardSpace.RopeStacks };
                Link(exits, BoardSpace.RopeStacks, BoardSpace.SawPit);
                exits[(int)BoardSpace.Inn] = new[] { BoardSpace.PineGrove, BoardSpace.ToolShed };
                Link(exits, BoardSpace.ToolShed, BoardSpace.TimberRuts, BoardSpace.PitchCover, BoardSpace.MossRock);
                exits[(int)BoardSpace.DryCreek] = new[] { BoardSpace.BramblePass, BoardSpace.BurntCart };
                Link(exits, BoardSpace.BurntCart, BoardSpace.Shallows, BoardSpace.Reeds, BoardSpace.Treasure);
                exits[(int)BoardSpace.FoxTrail] = new[] { BoardSpace.RavineEnd, BoardSpace.BrokenCrossing };
                exits[(int)BoardSpace.BrokenCrossing] = new[] { BoardSpace.StreamCache, BoardSpace.FoxTrail };
                exits[(int)BoardSpace.StreamCache] = new[] { BoardSpace.BrokenCrossing, BoardSpace.SupportBeams };
                Link(exits, BoardSpace.SupportBeams, BoardSpace.StreamCache);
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
            while (destinations.Count < steps && TryRetraceStep(out var space))
            {
                destinations.Add(space);
                if (Encounters.At(space) != null) break;
            }
            return destinations;
        }

        internal bool TryRetraceStep(out BoardSpace space)
        {
            space = Position;
            if (trail.Count == 0) return false;
            LeaveAltarSpace();
            Position = space = trail.Pop();
            AdvanceEdenTime(60);
            RevealEdenArrival();
            LandedExactly = landedOnEmptyGround = stoppedByPatrol = false;
            return true;
        }

        private static void Link(BoardSpace[][] exits, params BoardSpace[] trail)
        {
            for (int i = 0; i < trail.Length - 1; i++)
                exits[(int)trail[i]] = new[] { trail[i + 1] };
        }

        public bool TryRoll(int result, bool freezePatrols = false, bool extended = false)
        {
            if (!CanRoll || result < 1 || result > (extended ? HeroOccupations.MaxLevel + 6 : 6))
                return false;

            RollNumber++;
            RemainingSteps = result;
            LandedExactly = false;
            landedOnEmptyGround = false;
            stoppedByPatrol = false;
            if (Chapter != BoardChapter.Genesis)
            {
                Fear += AtNight ? 2 : 1;
                MovePatrols(freezePatrols, false);
            }
            return true;
        }

        internal bool TrySearch()
        {
            if (!CanSearch)
                return false;
            if (Chapter == BoardChapter.Genesis) FinishMovement();
            searchedSpaces.Add(Position);
            if (Chapter == BoardChapter.Genesis) AdvanceEdenTime(60);
            else Fear += AtNight ? 2 : 1;
            return true;
        }

        internal bool TryRest(bool camouflaged, out BoardEncounter interruption)
        {
            interruption = null;
            if (!CanRest) return false;
            if (Chapter == BoardChapter.Genesis)
            {
                BeginHourlyRest();
                for (int hour = 0; hour < 4 && interruption == null; hour++)
                {
                    AdvanceEdenTime(60);
                    MoveEdenHour(camouflaged);
                    interruption = Encounters.At(Position);
                }
                return true;
            }
            SpendFieldDay();
            interruption = MoveFieldPatrols(camouflaged);
            return true;
        }

        internal bool SkipFieldPatrol { get; private set; }
        internal void BeginHourlyRest()
        {
            FinishMovement();
            RestsLeft = Math.Max(0, RestsLeft - 1);
        }

        internal void MoveEdenHour(bool frozen, bool sheltered = false)
        {
            MovePatrols(frozen, !sheltered);
            if (!frozen && EdenMinutes / 60 % 2 == 0 && Encounters.At(Position)?.IsPatrol != true)
                Encounters.WanderEden(Position, EdenChestSpace, AltarStages > 0 ? AltarSpace : (BoardSpace?)null, AtNight);
        }

        internal void SpendFieldDay()
        {
            SkipFieldPatrol = Chapter == BoardChapter.Genesis && RemainingSteps > 0;
            if (Chapter == BoardChapter.Genesis) FinishMovement();
            RestsLeft = Math.Max(0, RestsLeft - 1);
            Fear += AtNight ? 2 : 1;
        }

        internal BoardEncounter MoveFieldPatrols(bool camouflaged)
        {
            if (SkipFieldPatrol) return Encounters.At(Position);
            MovePatrols(camouflaged, true);
            return camouflaged ? null : Encounters.At(Position);
        }

        internal void MovePatrols(bool frozen, bool allowInterception)
        {
            Encounters.EdenMoves.Clear();
            BoardSpace? target = AltarStanding && Position != AltarSpace ? AltarSpace : null;
            if (Chapter == BoardChapter.Moses)
            {
                Encounters.ChariotMoves.Clear();
                if (!frozen) Encounters.MoveChariotsOnLoop(Position, target);
            }
            else if (!frozen)
            {
                bool traveling = Idol?.Standing == true;
                Idol?.BuildDay(this);
                Encounters.IdolBearer = Idol?.Broken == true ? null : Idol?.Bearer;
                Encounters.AdvancePatrols(Position, trail, allowInterception, target);
                Idol?.Travel(this, traveling);
            }
            CheckAltarAfterPatrols();
        }

        internal void UseCampingGear()
        {
            CampingGearUsed = true;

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
            if (!NeedsRoute || !TravelOptions.Contains(route))
                return false;

            chosenRoute = route;
            return true;
        }

        internal void BeginCrossingStep()
        {
            if (Chapter != BoardChapter.Moses || !SeaOpened ||
                (Position != ExodusRoute.Shore && !ExodusRoute.TrialStop(Position)) || RemainingSteps != 0)
                throw new System.InvalidOperationException("A crossing step must start at an open crossing stop.");
            RemainingSteps = 1;
        }

        public bool TryStep(out BoardSpace destination) => TryStep(out destination, false);

        internal bool TryStep(out BoardSpace destination, bool ignorePatrol, bool deferEdenArrival = false)
        {
            destination = Position;
            if (RemainingSteps == 0 || NeedsRoute ||
                Chapter == BoardChapter.Moses && Position == ExodusRoute.Shore && !SeaOpened)
                return false;

            LeaveAltarSpace();
            destination = chosenRoute ?? TravelOptions[0];
            trail.Push(Position);
            Position = destination;
            if (!deferEdenArrival) { AdvanceEdenTime(60); RevealEdenArrival(); }
            chosenRoute = null;
            LandedExactly = RemainingSteps == 1;
            var encounter = VolleyHexes.Contains(destination) ? null : Encounters.At(destination);
            stoppedByPatrol = !ignorePatrol && encounter?.IsPatrol == true;
            landedOnEmptyGround = LandedExactly && encounter == null && !IsJunction &&
                destination is not (BoardSpace.Boss or BoardSpace.Inn or BoardSpace.Treasure or BoardSpace.StreamCache or BoardSpace.JabbokBank)
                && (Chapter != BoardChapter.Abraham || destination is not (BoardSpace.FirstLie or BoardSpace.SecondLie));
            if (Chapter == BoardChapter.Genesis)
                landedOnEmptyGround = encounter == null && destination is not (BoardSpace.Inn or BoardSpace.Boss)
                    && !EdenChestAvailable;
            if (Chapter == BoardChapter.Moses && (ExodusRoute.Protected(destination) || VolleyHexes.Contains(destination)))
                landedOnEmptyGround = false;
            CampingGearUsed = false;
            RestsLeft = landedOnEmptyGround ? RestLimit : 0;
            bool chapterStop = Chapter == BoardChapter.Moses &&
                (destination == ExodusRoute.LastCamp && !LastCampCleared || destination == ExodusRoute.Shore && !SeaOpened);
            RemainingSteps = Finished || stoppedByPatrol || chapterStop ? 0 : RemainingSteps - 1;
            return true;
        }

        internal List<BoardSpace> EscapeRoute()
        {
            var route = new List<BoardSpace>();
            var position = Position;
            for (int i = 0; i < Encounters.All.Count; i++)
            {
                var next = Exits(position, Chapter);
                if (next.Count != 1)
                    break;
                position = next[0];
                if (position is BoardSpace.Boss or BoardSpace.Inn or BoardSpace.Treasure or BoardSpace.StreamCache
                    or BoardSpace.JabbokBank or BoardSpace.FirstLie or BoardSpace.SecondLie ||
                    Chapter == BoardChapter.Moses && ExodusRoute.Protected(position))
                    break;
                route.Add(position);
                if (Encounters.At(position) == null)
                    return route;
            }
            route.Clear();
            return route;
        }

        internal void RestoreWilderness(WildernessRace state)
        {
            Position = (BoardSpace)state.hero;
            CompletedMoves = RollNumber = state.turns;
            Fear = Math.Max(0, state.worldFear);
        }

        internal void BeginWildernessRoll()
        {
            if (AtNight) Fear++;
            RollNumber++;
        }

        internal void EscapeStep(BoardSpace next)
        {
            LeaveAltarSpace();
            trail.Push(Position);
            Position = next;
            AdvanceEdenTime(60);
            RevealEdenArrival();
            LandedExactly = stoppedByPatrol = landedOnEmptyGround = false;
        }

        internal void FinishMovement() => RemainingSteps = 0;

        public void DefeatEncounter() => Encounters.Defeat(Position);

        internal int RemoveWorldFear(int amount)
        {
            int removed = Math.Clamp(amount, 0, Fear);
            Fear -= removed;
            return removed;
        }

        internal void AddScore(int points) => Score += points;

        internal void AddVictoryScore(int enemyLevel) => Score += CampaignLoot.VictoryPoints(enemyLevel);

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
