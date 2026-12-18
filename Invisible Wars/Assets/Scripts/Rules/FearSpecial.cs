using System;

namespace InvisibleWars
{
    public enum FearSpecial
    {
        None, ShieldParry, CounterStrike, FerociousTaunt, DirtyTricks,
        RangingShot, PinningShot, ShieldPin, CriticalShot, VenomArrow,
        FalseCounsel, CounterfeitReward, LoadedChoice, FalseTruce, WordsOfDoubt,
        Intimidation, CheapShot, Shakedown, Ambush,
        DarkGuard, DreadCry, FallenBlade, VeilOfDoubt,
        FirebrandCharge, SplinteringBlow, CutTheSeconds, PitchMark, FallingDebris, RallySaboteurs,
        CinderHaste, CinderWave, Confusion, Urgency, AccusingVoice, BorrowedFace, FalseTestimony, Pressure, DreadBlade, Renewal, EmberBrand, AshMantle,
        ReadTheRhythm, CoverWeakSpot, BreakConcentration, PlayerStunFaith, PlayerStunItems, TwistedWords, PincerStrike, CoveringGuard, Shaken, VenomThorns, FrostGale, StormField, PitchWall, PitchWallII, EarthRampart, ChainSnare, WaterWave, GatherDread, FieryFurnace, DeepFreeze, PitchToss, RainingArrows, TwinCut, Undertow, BrineMist, FireCurse, Flamethrower, LightningStorm, LightningStormII, ChillingRain, ChillingRainII, HailOfStones, CargoNet, AshShower, VeilOfConfusion
    }

    public static class FearSpecials
    {
        public static FearSpecial Draw(BasicEnemy enemy, Random random) => enemy switch
        {
            BasicEnemy.Warrior => (FearSpecial)random.Next((int)FearSpecial.ShieldParry, (int)FearSpecial.DirtyTricks + 1),
            BasicEnemy.Bowman => (FearSpecial)random.Next((int)FearSpecial.RangingShot, (int)FearSpecial.VenomArrow + 1),
            BasicEnemy.FalseProphet => (FearSpecial)random.Next((int)FearSpecial.FalseCounsel, (int)FearSpecial.WordsOfDoubt + 1),
            BasicEnemy.Firebrand => FearSpecial.FirebrandCharge,
            BasicEnemy.Hewer => FearSpecial.SplinteringBlow,
            BasicEnemy.RopeCutter => FearSpecial.CutTheSeconds,
            BasicEnemy.PitchBearer => FearSpecial.PitchMark,
            BasicEnemy.ScaffoldWrecker => FearSpecial.FallingDebris,
            BasicEnemy.Overseer => FearSpecial.RallySaboteurs,
            BasicEnemy.FalseGuide => random.Next(2) == 0 ? FearSpecial.FalseTestimony : FearSpecial.Confusion,
            BasicEnemy.CampInfiltrator => FearSpecial.Urgency,
            BasicEnemy.RavineAmbusher => FearSpecial.AccusingVoice,
            BasicEnemy.PossessedScout => FearSpecial.Urgency,
            BasicEnemy.FalseMessenger => FearSpecial.Confusion,
            BasicEnemy.ShepherdAmbusher => FearSpecial.Ambush,
            BasicEnemy.ArmedInfiltrator => FearSpecial.ShieldParry,
            _ => (FearSpecial)random.Next((int)FearSpecial.Intimidation, (int)FearSpecial.Ambush + 1)
        };

        public static FearSpecial[] Followups(BasicEnemy enemy, FearSpecial primary, int enemyLevel = 1)
        {
            var secondary = Followup(enemy, primary);
            if (enemy is BasicEnemy.Firebrand or BasicEnemy.PitchBearer)
                return new[] { enemyLevel >= 6 ? FearSpecial.PitchWallII : FearSpecial.PitchWall, secondary };
            if (enemy == BasicEnemy.FalseProphet)
                return new[] { FearSpecial.Shaken, secondary };
            if (enemy is BasicEnemy.FalseMessenger or BasicEnemy.ShepherdAmbusher)
                return new[] { secondary, enemy == BasicEnemy.FalseMessenger ? FearSpecial.PlayerStunFaith : FearSpecial.PlayerStunItems };
            return enemy is BasicEnemy.Overseer or BasicEnemy.CampInfiltrator
                ? new[] { secondary, FearSpecial.Pressure }
                : new[] { secondary };
        }

        private static FearSpecial Followup(BasicEnemy enemy, FearSpecial primary) => enemy switch
        {
            BasicEnemy.Warrior => primary == FearSpecial.CounterStrike ? FearSpecial.ShieldParry : FearSpecial.CounterStrike,
            BasicEnemy.Bowman => primary == FearSpecial.PinningShot ? FearSpecial.RangingShot : FearSpecial.PinningShot,
            BasicEnemy.FalseProphet => primary == FearSpecial.FalseCounsel ? FearSpecial.CounterfeitReward : FearSpecial.FalseCounsel,
            BasicEnemy.FutureThug => primary == FearSpecial.Intimidation ? FearSpecial.CheapShot : FearSpecial.Intimidation,
            BasicEnemy.Firebrand or BasicEnemy.PitchBearer => FearSpecial.Intimidation,
            BasicEnemy.Hewer or BasicEnemy.ScaffoldWrecker or BasicEnemy.RavineAmbusher => FearSpecial.CounterStrike,
            BasicEnemy.RopeCutter => FearSpecial.Ambush,
            BasicEnemy.Overseer => FearSpecial.Shakedown,
            BasicEnemy.FalseGuide => primary == FearSpecial.Confusion ? FearSpecial.FalseTestimony : FearSpecial.Confusion,
            BasicEnemy.PossessedScout => FearSpecial.RangingShot,
            BasicEnemy.FalseMessenger => FearSpecial.FerociousTaunt,
            BasicEnemy.ShepherdAmbusher => FearSpecial.CounterStrike,
            BasicEnemy.ArmedInfiltrator => FearSpecial.SplinteringBlow,
            _ => FearSpecial.DirtyTricks
        };

        public static bool IsOverhead(FearSpecial move) => move is FearSpecial.RainingArrows or FearSpecial.FallingDebris or
            FearSpecial.LightningStorm or FearSpecial.LightningStormII or FearSpecial.ChillingRain or FearSpecial.ChillingRainII or
            FearSpecial.HailOfStones or FearSpecial.CargoNet or FearSpecial.AshShower;

        public static bool IsDirect(FearSpecial move) => (IsOverhead(move) && move != FearSpecial.FallingDebris) ||
            move is FearSpecial.DreadBlade or FearSpecial.ChainSnare or FearSpecial.WaterWave or FearSpecial.TwinCut or FearSpecial.Undertow;

        public static bool IsPitchWall(FearSpecial move) => move is FearSpecial.PitchWall or FearSpecial.PitchWallII;
        public static int WallTurns(FearSpecial move) => move == FearSpecial.PitchWallII ? 3 : 2;
        public static int WallBurnChance(FearSpecial move) => move == FearSpecial.PitchWallII ? 55 : 40;

        public static int GuardAmount(FearSpecial special) => special switch
        {
            FearSpecial.ShieldParry => 1,
            FearSpecial.CoveringGuard or FearSpecial.DarkGuard or FearSpecial.FalseTruce or FearSpecial.AshMantle or FearSpecial.BorrowedFace => 2,
            _ => 0
        };

        public static int StrikeAmount(FearSpecial special) => special switch
        {
            FearSpecial.ChainSnare or FearSpecial.PincerStrike => 2,
            FearSpecial.WaterWave or FearSpecial.RainingArrows or FearSpecial.TwinCut or FearSpecial.Undertow => 3,
            FearSpecial.CounterStrike or FearSpecial.RangingShot or FearSpecial.Ambush or
                FearSpecial.FirebrandCharge or FearSpecial.CinderWave or FearSpecial.ReadTheRhythm or FearSpecial.FrostGale or FearSpecial.StormField => 3,
            FearSpecial.LightningStorm or FearSpecial.LightningStormII or FearSpecial.HailOfStones => 3,
            FearSpecial.DreadBlade or FearSpecial.CriticalShot or FearSpecial.SplinteringBlow or
                FearSpecial.FallingDebris or FearSpecial.AccusingVoice => 4,
            _ => 0
        };

        public static bool CanInterrupt(FearSpecial special) => special is not (FearSpecial.FalseTruce or FearSpecial.None or FearSpecial.FieryFurnace or FearSpecial.DeepFreeze or FearSpecial.EarthRampart or FearSpecial.PitchWall or FearSpecial.PitchWallII or FearSpecial.BrineMist or FearSpecial.FireCurse or FearSpecial.PitchToss);

        public const int RenewalAmount = 4;
        public const int ShakedownAmount = 2;

        public static int Cost(FearSpecial special) => special switch
        {
            FearSpecial.FieryFurnace or FearSpecial.DeepFreeze => 5,
            FearSpecial.LightningStormII => 7,
            FearSpecial.LightningStorm or FearSpecial.ChillingRainII => 5,
            FearSpecial.ChillingRain or FearSpecial.CargoNet or FearSpecial.HailOfStones or FearSpecial.AshShower => 3,
            FearSpecial.VeilOfConfusion => 4,
            FearSpecial.None => 0,
            FearSpecial.ChainSnare or FearSpecial.WaterWave or FearSpecial.Undertow or FearSpecial.RainingArrows or FearSpecial.TwinCut => 3,
            FearSpecial.PitchWall or FearSpecial.EarthRampart => 2,
            FearSpecial.FireCurse or FearSpecial.Flamethrower => 3,
            FearSpecial.PitchWallII => 4,
            FearSpecial.FalseTestimony or FearSpecial.DreadBlade or FearSpecial.Renewal or
                FearSpecial.CinderWave or FearSpecial.AccusingVoice or FearSpecial.FrostGale or FearSpecial.StormField => 4,
            FearSpecial.EmberBrand or FearSpecial.VenomThorns => 5,
            FearSpecial.AshMantle or FearSpecial.BorrowedFace or FearSpecial.DreadCry or FearSpecial.Shaken => 3,
            FearSpecial.Pressure or FearSpecial.PlayerStunFaith or FearSpecial.PlayerStunItems => 8,
            FearSpecial.ShieldParry or FearSpecial.RangingShot or FearSpecial.PinningShot or FearSpecial.FalseCounsel
                or FearSpecial.Intimidation or FearSpecial.DarkGuard or FearSpecial.CutTheSeconds or FearSpecial.PitchMark => 1,
            FearSpecial.FerociousTaunt or FearSpecial.CriticalShot or FearSpecial.FalseTruce
                or FearSpecial.Ambush or FearSpecial.VeilOfDoubt => 3,
            _ => 2
        };

        public static string Name(FearSpecial special) => special switch
        {
            FearSpecial.LightningStormII => "Lightning Storm II",
            FearSpecial.ChillingRainII => "Chilling Rain II",
            FearSpecial.FireCurse => "Fire's Curse",
            FearSpecial.PitchToss => "Sticky Pitch",
            FearSpecial.PitchWallII => "Pitch Wall II",
            FearSpecial.TwistedWords => "Twisted Words",
            FearSpecial.CutTheSeconds => "Cut the Seconds",
            FearSpecial.CinderHaste => "Choking Smoke",
            FearSpecial.ReadTheRhythm => "Read the Rhythm",
            FearSpecial.CoverWeakSpot => "Cover the Weak Spot",
            FearSpecial.PlayerStunFaith => "Stun Faith Skills",
            FearSpecial.PlayerStunItems => "Stun Items",
            _ => System.Text.RegularExpressions.Regex.Replace(special.ToString(), "(?<!^)[A-Z]", " $0").Replace("Of", "of")
        };
    }
}
