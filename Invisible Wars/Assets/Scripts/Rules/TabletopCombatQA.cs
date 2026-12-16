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
                Check(b.EnemyHealth == (tier == QuestionDifficulty.Easy ? 10 : 8) && b.Faith == (int)tier && b.EnemyAction,"margin and reward");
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
            Check(legacy.EnemyHealth == 8 && legacy.Faith == 3 && !legacy.LastTableCritical, "legacy tier damage");
            var trial = new TriviaBattle(false, 4, 12, 0);
            trial.BeginAngelTrial();
            trial.TryResolveQuestion(true, QuestionDifficulty.VeryHard, run);
            Check(!trial.Tabletop && trial.TrialCorrect == 1 && trial.EnemyHealth == 3, "Jabbok trial");
            var crossing = new TriviaBattle(false, 12, 12, 0);
            crossing.UseJourneyRules(TriviaBattle.JourneyQuiz.Crossing);
            crossing.TryResolveQuestion(false, QuestionDifficulty.Hard, run);
            Check(!crossing.Tabletop && crossing.WarriorHealth == 12, "crossing miss preserves HP");
            CheckCriticals(run, Check);
            UnityEngine.Debug.Log("Tabletop combat examples passed");
        }
        private static void CheckCriticals(BoardRun run, Action<bool,string> check)
        {
            TriviaBattle Setup(int heroLevel = 1, int enemyLevel = 1, bool earn = true,
                HeroOccupation hero = HeroOccupation.FutureWarrior, int roll = 99)
            {
                var b = new TriviaBattle(false, 50, 12, 12, hero, enemyLevel);
                b.ConfigureHero(heroLevel, 8, false, 0);
                int initiative = 0;
                b.RandomIndex = sides => sides == 6 ? (initiative++ % 2 == 0 ? 5 : 0) : Math.Min(roll, sides - 1);
                b.StartTabletop(earn, run);
                return b;
            }

            void Margin(int level, TriviaBattle.FearRank rank, QuestionDifficulty tier, bool expected)
            {
                var b = Setup(level);
                b.ConfigureFearRank(rank);
                check(b.TryCommitFaith(0), "basic strike");
                check(b.PredictTableCritical(tier) == expected, "critical preview " + tier);
                b.ResolveTabletop(true,tier,run);
                check(b.LastTableCritical == expected && b.LastEnemyHitDamage > 0, "critical resolution " + tier);
            }
            Margin(1, TriviaBattle.FearRank.Minion, QuestionDifficulty.Easy, false);
            Margin(1, TriviaBattle.FearRank.Minion, QuestionDifficulty.Medium, true);
            Margin(9, TriviaBattle.FearRank.Minion, QuestionDifficulty.Easy, true);
            Margin(1, TriviaBattle.FearRank.Lieutenant, QuestionDifficulty.Hard, false);
            Margin(1, TriviaBattle.FearRank.Lieutenant, QuestionDifficulty.VeryHard, true);
            Margin(13, TriviaBattle.FearRank.SubBoss, QuestionDifficulty.VeryHard, true);
            Margin(13, TriviaBattle.FearRank.ChapterBoss, QuestionDifficulty.VeryHard, false);

            foreach (bool earn in new[]{false,true})
            foreach (var tier in new[]{QuestionDifficulty.Medium,QuestionDifficulty.VeryHard})
            {
                var b = Setup(enemyLevel:8, earn:earn, roll:0);
                b.WeaponUpgrade = 1;
                b.TryCommitFaith(0);
                int faith = b.Faith;
                var review = b.ResolveTabletop(true,tier,run);
                int loss = tier == QuestionDifficulty.Medium ? 2 : 5;
                check(b.EnemyHealth == 50-loss && review.Contains($"for {loss} HP"),"weapon, crit, soak, review");
                check(b.Faith == Math.Min(b.MaxFaith, faith + (earn ? (int)tier : 0)), "Faith mode");
            }
            var miss = Setup();
            miss.TryCommitFaith(0);
            miss.ResolveTabletop(false,QuestionDifficulty.VeryHard,run);
            check(!miss.LastTableCritical && miss.EnemyHealth == 50, "wrong or expired answer");
            var expired = new TriviaAttempt(BibleQuestion.ConstructOutcome(QuestionDifficulty.VeryHard));
            expired.StartTimer(0);
            check(expired.TryExpire(TriviaAttempt.TimeLimitSeconds), "timer expired");
            var timeout = Setup();
            timeout.TryCommitFaith(0);
            timeout.ResolveTabletop(expired.IsCorrect, QuestionDifficulty.VeryHard, run);
            check(!timeout.LastTableCritical && timeout.EnemyHealth == 50, "timeout misses");

            var sustained = Setup(3,roll:0);
            check(sustained.TryActivateSustained(CombatTechnique.DoubleStrike), "arm Double Strike");
            sustained.TryCommitFaith(0);
            sustained.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
            check(!sustained.LastTableCritical && sustained.LastAttackMultiplier == 2 && sustained.EnemyHealth == 46,
                "Double Strike and margin do not stack");
            var sword = Setup();
            check(sword.TryCommitFaith(1),"commit Sword of Truth");
            check(!sword.PredictTableCritical(QuestionDifficulty.VeryHard),"paid preview");
            sword.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
            check(!sword.LastTableCritical && sword.LastEnemyHitDamage == 2 + HeroOccupations.ActionDamageBonus(HeroOccupation.FutureWarrior,1,1), "paid strike");
            var scholar = Setup(4, hero:HeroOccupation.BibleScholar);
            check(scholar.TryCommitFaith(3),"commit Call Fire Down");
            scholar.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
            check(!scholar.LastTableCritical && scholar.LastAttackMultiplier == 2,"Call Fire Down multiplier");
            var knight = Setup(6,roll:0);
            knight.PrepareReadiness();
            knight.TryCommitFaith(0);
            knight.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
            check(knight.LastTableCritical && knight.SecondStrikePending && knight.EnemyHealth == 46,"critical first strike");
            check(knight.ResolveSecondStrike(true) && knight.EnemyHealth == 44,"ordinary paid follow-up");
        }
    }
}
#endif
