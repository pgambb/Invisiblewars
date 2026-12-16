#if UNITY_EDITOR
using System;
namespace InvisibleWars
{
    public static class TabletopCombatQA
    {
        public static void Run()
        {
            void Check(bool ok, string label) { if (!ok) throw new Exception(label); }
            var run = new BoardRun(4);
            TriviaBattle Make(bool enemyFirst, int hp = 12, bool earn = true)
            {
                var b = new TriviaBattle(false,hp,12,0);
                int n = 0;
                b.RandomIndex = sides => sides == 6 ? ((n++ % 2 == 0) == enemyFirst ? 0 : 5) : sides - 1;
                b.StartTabletop(earn, run);
                return b;
            }
            foreach (var tier in new[]{QuestionDifficulty.Easy,QuestionDifficulty.VeryHard})
            {
                var b = Make(false);
                Check(b.TryCommitFaith(0),"free attack");
                b.ResolveTabletop(true,tier,run);
                Check(b.EnemyHealth == 10 && b.Faith == (int)tier && b.EnemyAction,"tier-independent damage and reward");
            }
            Check(!TriviaBattle.TableHits(2,1,4) && TriviaBattle.TableHits(3,1,4),"guard threshold");
            Check(TriviaBattle.DefenseLoss(4,6,4,true,false,1)==0 && TriviaBattle.DefenseLoss(4,6,3,true,false,1)==2 &&
                TriviaBattle.DefenseLoss(4,6,4,true,true,1)==0 && TriviaBattle.DefenseLoss(4,6,4,false,false,1)==5,"reaction examples");
            var first = Make(true);
            Check(first.EnemyAction && first.EnemyStrike == 4,"enemy initiative");
            first.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
            Check(!first.EnemyAction && first.RoundNumber == 1 && first.WarriorHealth == 12 && first.Faith == 0,"free reaction preserves action");
            var miss = Make(false);
            miss.TryCommitFaith(0); miss.ResolveTabletop(false,QuestionDifficulty.Hard,run);
            Check(miss.WarriorHealth == 12 && miss.EnemyAction && miss.RoundNumber == 1,"no retaliation");
            miss.ResolveTabletop(false,QuestionDifficulty.Easy,run);
            Check(miss.WarriorHealth == 10 && miss.RoundNumber == 2,"exactly one enemy action");
            var kill = Make(false,2,false);
            kill.TryCommitFaith(0); kill.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
            Check(kill.Turn == BattleTurn.Victory && !kill.EnemyAction && kill.Faith == 0,"cancel pending action and board-only reward");
            var legacy = new TriviaBattle(false, 12, 12, 0);
            Check(!legacy.Tabletop, "campaign default");
            legacy.TryResolveQuestion(true, QuestionDifficulty.VeryHard, run);
            Check(legacy.EnemyHealth == 8, "legacy tier damage");
            var trial = new TriviaBattle(false, 4, 12, 0);
            trial.BeginAngelTrial();
            trial.TryResolveQuestion(true, QuestionDifficulty.VeryHard, run);
            Check(!trial.Tabletop && trial.TrialCorrect == 1 && trial.EnemyHealth == 3, "Jabbok trial");
            var crossing = new TriviaBattle(false, 12, 12, 0);
            crossing.UseJourneyRules(TriviaBattle.JourneyQuiz.Crossing);
            crossing.TryResolveQuestion(false, QuestionDifficulty.Hard, run);
            Check(!crossing.Tabletop && crossing.WarriorHealth == 12, "crossing miss preserves HP");
            UnityEngine.Debug.Log("Tabletop combat examples passed");
        }
    }
}
#endif
