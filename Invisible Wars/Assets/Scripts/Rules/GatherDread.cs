using System;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal bool Gathering, LastGather;
        internal int Drawn;
        private int gatherAfter;
        private bool BeginGather(BoardRun run)
        {
            if (fearRank != FearRank.ChapterBoss || nextTableMove != FearSpecial.None ||
                run.Fear <= 0 || localFear >= fearCapacity || RoundNumber <= gatherAfter ||
                RollDie(100) > 75 * (fearCapacity - localFear) / fearCapacity) return false;
            TableMove = FearSpecial.GatherDread;
            Gathering = true;
            EnemyStrike = ordinaryEnemyStrike = IncomingWeapon = 0;
            gatherAfter = RoundNumber + 1;
            return true;
        }
        internal static int DrawLimit(bool correct, QuestionDifficulty tier) =>
            !correct ? 4 : tier switch { QuestionDifficulty.VeryHard => 0, QuestionDifficulty.Hard => 1,
                QuestionDifficulty.Medium => 2, _ => 4 };
        private string ResolveGather(BoardRun run, bool correct, QuestionDifficulty tier)
        {
            LastDefended = true;
            LastHeroHitDamage = LastEnemyHitDamage = 0;
            LastTableAvoided = true;
            Drawn = rebukedMove != FearSpecial.None ? 0 :
                run.RemoveWorldFear(Math.Min(fearCapacity-localFear, DrawLimit(correct,tier)));
            localFear += Drawn;
            if (correct && EarnCombatFaith) Faith = Math.Min(MaxFaith,Faith+FaithReward(tier));
            return Drawn==0 ? "Gather Dread denied." : $"Gather Dread drew {Drawn} World Fear.";
        }
    }
}
