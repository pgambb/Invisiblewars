using System;
using System.Collections.Generic;
using System.Linq;
using static InvisibleWars.FearSpecial;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        private FearSpecial[] assignedFear;
        internal IReadOnlyList<FearSpecial> AssignedMoves => assignedFear;
        private bool HasFearMove(FearSpecial move) => assignedFear == null || Array.IndexOf(assignedFear, move) >= 0;

        internal void AssignFearMoves(BasicEnemy type, BoardChapter chapter, int seed, bool tacticalArcher=false)
        {
            enemyChapter = chapter;
            opponentType = type;
            EnemyUsesRangedWeapon = type == BasicEnemy.Bowman;
            HardenedResolve = !IsBoss && fearRank == FearRank.Minion && type == BasicEnemy.FalseProphet &&
                new Random(seed ^ 0x5AD817).Next(4) == 0;
            var random = new Random(seed);
            int count = fearRank switch {
                FearRank.ChapterBoss => 9 + random.Next(4), FearRank.SubBoss => 7 + random.Next(2),
                FearRank.Lieutenant => 5 + random.Next(2), _ => 4 };
            var moves = new List<FearSpecial>();
            void Add(FearSpecial move)
            {
                if (FearSpecials.IsPitchWall(move) && Occupation is (HeroOccupation.Minister or HeroOccupation.Archaeologist)) move = FireCurse;
                if (!(chapter == BoardChapter.Genesis && !IsBoss && move == VenomArrow) && move != None && moves.Count < count && !moves.Contains(move) && GiftFearCost(move) <= fearCapacity)
                    moves.Add(move);
            }
            // The encounter supplies fixed moves first; optional slots use its saved board seed.
            if (IsBoss && chapter == BoardChapter.Noah) { Add(FieryFurnace); Add(PitchWall); }
            if (IsBoss && chapter == BoardChapter.Abraham) Add(EarthRampart);
            if (IsBoss && chapter == BoardChapter.Jacob) Add(EarthRampart);
            if (IsBoss && chapter == BoardChapter.Wilderness) Add(DeepFreeze);
            if (!IsBoss && type == BasicEnemy.Bowman && fearRank == FearRank.Minion) Add(RainingArrows);
            if (!IsBoss && type is (BasicEnemy.Warrior or BasicEnemy.Hewer) && fearRank == FearRank.Minion) Add(TwinCut);
            if (!IsBoss && type is (BasicEnemy.Firebrand or BasicEnemy.PitchBearer))
                Add(FearSpecials.IsPitchWall(special) ? special : level >= 6 ? PitchWallII : PitchWall);
            if (IsBoss && chapter == BoardChapter.Genesis) Add(HailOfStones);
            if (IsBoss && chapter == BoardChapter.Noah) Add(AshShower);
            if (IsBoss && chapter == BoardChapter.Joseph) Add(level >= 7 ? ChillingRainII : ChillingRain);
            if (IsBoss && chapter == BoardChapter.Wilderness) Add(level >= 7 ? LightningStormII : LightningStorm);
            if (!IsBoss && type == BasicEnemy.ScaffoldWrecker) Add(CargoNet);
            Add(special);
            if (IsBoss && chapter == BoardChapter.Joseph) Add(DeepFreeze);
            if (!IsBoss && type == BasicEnemy.PitchBearer) Add(PitchToss);
            foreach (var move in remainingSpecials) Add(move);
            if (!IsBoss && type is BasicEnemy.PitchBearer or BasicEnemy.Firebrand && !moves.Any(FearSpecials.IsPitchWall)) Add(PitchWall);

            FearSpecial[] pool;
            if (IsBoss)
                pool = chapter switch {
                    BoardChapter.Noah => new[]{ FirebrandCharge, PitchMark, Intimidation, Pressure, DarkGuard, Renewal, DreadCry, ReadTheRhythm },
                    BoardChapter.Joseph => new[]{ DeepFreeze, FrostGale, Pressure, CutTheSeconds, ReadTheRhythm, Intimidation, FalseCounsel },
                    BoardChapter.Genesis => new[]{ EarthRampart, FallingDebris, SplinteringBlow, ShieldParry, Ambush, CounterStrike, Intimidation },
                    BoardChapter.Wilderness => new[]{ WaterWave, StormField, ChainSnare, Pressure, Intimidation, ReadTheRhythm, Urgency },
                    _ => new[]{ FalseCounsel, FalseTruce, BorrowedFace, TwistedWords, Confusion, Pressure, CounterfeitReward, Shaken } };
            else if (fearRank == FearRank.SubBoss)
                pool = new[]{ CoveringGuard, PincerStrike, CounterStrike, ShieldParry, Ambush, Intimidation, ChainSnare, ReadTheRhythm };
            else pool = type switch {
                BasicEnemy.Bowman => new[]{ RangingShot, PinningShot, ShieldPin, CriticalShot, Ambush, ReadTheRhythm },
                BasicEnemy.FalseGuide or BasicEnemy.FalseProphet or BasicEnemy.FalseMessenger => new[]{ FalseCounsel, LoadedChoice, WordsOfDoubt, Confusion, TwistedWords, Shaken, FalseTruce },
                BasicEnemy.Firebrand or BasicEnemy.PitchBearer => new[]{ PitchToss, PitchMark, FirebrandCharge, CinderHaste, Intimidation, Ambush },
                BasicEnemy.RopeCutter or BasicEnemy.CampInfiltrator or BasicEnemy.PossessedScout or BasicEnemy.FutureThug => new[]{ DirtyTricks, CheapShot, Ambush, CutTheSeconds, Shakedown, ReadTheRhythm },
                _ => new[]{ ShieldParry, CounterStrike, SplinteringBlow, Intimidation, FerociousTaunt, DirtyTricks, Ambush, ReadTheRhythm } };
            // Keep the signature volley first when fully charged. A starting Bowman
            // has only two Fear and needs an affordable shot in the four slots.
            if (tacticalArcher && fearRank==FearRank.Minion) Add(RangingShot);
            foreach (var move in pool.OrderBy(_ => random.Next())) Add(move);
            assignedFear = moves.ToArray();
            special = moves[0];
            remainingSpecials.Clear();
            foreach (var move in moves.Skip(1)) remainingSpecials.Enqueue(move);
        }
    }
}
