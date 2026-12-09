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
        CinderHaste, CinderWave, Confusion, Urgency, AccusingVoice, BorrowedFace, FalseTestimony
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
            _ => (FearSpecial)random.Next((int)FearSpecial.Intimidation, (int)FearSpecial.Ambush + 1)
        };

        public static FearSpecial Followup(BasicEnemy enemy, FearSpecial primary) => enemy switch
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
            _ => FearSpecial.DirtyTricks
        };

        public static int Cost(FearSpecial special) => special switch
        {
            FearSpecial.None => 0,
            FearSpecial.FalseTestimony => 4,
            FearSpecial.ShieldParry or FearSpecial.RangingShot or FearSpecial.PinningShot or FearSpecial.FalseCounsel
                or FearSpecial.Intimidation or FearSpecial.DarkGuard or FearSpecial.CutTheSeconds or FearSpecial.PitchMark => 1,
            FearSpecial.FerociousTaunt or FearSpecial.CriticalShot or FearSpecial.FalseTruce
                or FearSpecial.Ambush or FearSpecial.VeilOfDoubt or FearSpecial.CinderWave => 3,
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
