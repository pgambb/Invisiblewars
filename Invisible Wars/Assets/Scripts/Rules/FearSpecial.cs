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
        CinderHaste, CinderWave, Confusion, Urgency, AccusingVoice, BorrowedFace, FalseTestimony, Pressure, DreadBlade, Renewal, EmberBrand, AshMantle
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

        public static FearSpecial[] Followups(BasicEnemy enemy, FearSpecial primary)
        {
            var secondary = Followup(enemy, primary);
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

        public static int GuardAmount(FearSpecial special) => special switch
        {
            FearSpecial.ShieldParry => 1,
            FearSpecial.DarkGuard or FearSpecial.FalseTruce or FearSpecial.AshMantle or FearSpecial.BorrowedFace => 2,
            _ => 0
        };

        public static int StrikeAmount(FearSpecial special) => special switch
        {
            FearSpecial.CounterStrike or FearSpecial.RangingShot or FearSpecial.CheapShot or FearSpecial.Ambush or
                FearSpecial.FirebrandCharge or FearSpecial.CinderWave => 3,
            FearSpecial.DreadBlade or FearSpecial.CriticalShot or FearSpecial.SplinteringBlow or
                FearSpecial.FallingDebris or FearSpecial.AccusingVoice => 4,
            _ => 0
        };

        public static QuestionDifficulty RequiredTier(FearSpecial special) => special switch
        {
            FearSpecial.DreadBlade or FearSpecial.EmberBrand => QuestionDifficulty.Hard,
            FearSpecial.Renewal => QuestionDifficulty.VeryHard,
            _ => StrikeAmount(special) == 4 ? QuestionDifficulty.VeryHard : QuestionDifficulty.Hard
        };

        public const int RenewalAmount = 4;

        public static int Cost(FearSpecial special) => special switch
        {
            FearSpecial.None => 0,
            FearSpecial.FalseTestimony or FearSpecial.DreadBlade or FearSpecial.Renewal or
                FearSpecial.CinderWave or FearSpecial.AccusingVoice => 4,
            FearSpecial.EmberBrand => 5,
            FearSpecial.AshMantle or FearSpecial.BorrowedFace or FearSpecial.DreadCry => 3,
            FearSpecial.Pressure => 8,
            FearSpecial.ShieldParry or FearSpecial.RangingShot or FearSpecial.PinningShot or FearSpecial.FalseCounsel
                or FearSpecial.Intimidation or FearSpecial.DarkGuard or FearSpecial.CutTheSeconds or FearSpecial.PitchMark => 1,
            FearSpecial.FerociousTaunt or FearSpecial.CriticalShot or FearSpecial.FalseTruce
                or FearSpecial.Ambush or FearSpecial.VeilOfDoubt => 3,
            _ => 2
        };

        public static string Name(FearSpecial special) => special switch
        {
            FearSpecial.CutTheSeconds => "Cut the Seconds",
            FearSpecial.CinderHaste => "Choking Smoke",
            _ => System.Text.RegularExpressions.Regex.Replace(special.ToString(), "(?<!^)[A-Z]", " $0").Replace("Of", "of")
        };
    }
}
