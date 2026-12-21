using System;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal bool Gathering, LastGather;
        internal int Drawn;
        private int gatherAfter;
        internal int GatherAvailable(BoardRun run) => Math.Min(run.Fear,Math.Min(fearCapacity-localFear,DrawLimit(false,QuestionDifficulty.Easy)));
        private bool BeginGather(BoardRun run)
        {
            if (fearRank != FearRank.ChapterBoss || nextTableMove != FearSpecial.None ||
                run.Fear <= 0 || localFear >= fearCapacity || RoundNumber <= gatherAfter ||
                RollDie(100) > 75 * (fearCapacity - localFear) / fearCapacity) return false;
            TableMove = FearSpecial.GatherDread;
            // The boss spends its action charging. The hero takes the opening
            // using normal attacks, independently of the hero's initiative slot.
            Gathering = true;
            EnemyAction = false;
            Turn = BattleTurn.ChooseAction;
            EnemyStrike = ordinaryEnemyStrike = IncomingWeapon = 0;
            gatherAfter = RoundNumber + 1;
            return true;
        }
        internal static int DrawLimit(bool correct, QuestionDifficulty tier) =>
            !correct ? 4 : tier switch { QuestionDifficulty.VeryHard => 0, QuestionDifficulty.Hard => 1,
                QuestionDifficulty.Medium => 2, _ => 4 };
        private string ResolveGather(BoardRun run, bool correct, QuestionDifficulty tier)
        {
            Gathering = false;
            Drawn = EnemyHealth <= 0 ? 0 :
                run.RemoveWorldFear(Math.Min(fearCapacity-localFear, DrawLimit(correct,tier)));
            localFear += Drawn;
            if (EnemyHealth <= 0) return "Gather Dread interrupted.";
            return Drawn==0 ? "Gather Dread denied." : $"Gather Dread drew {Drawn} World Fear.";
        }
    }
}
