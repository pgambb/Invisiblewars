#if UNITY_EDITOR
using System;
using System.Linq;
using System.Collections.Generic;
namespace InvisibleWars
{
    public static class TabletopCombatQA
    {
        public static void Run()
        {
            void Check(bool ok, string label) { if (!ok) throw new Exception(label); }
            CheckCampaignProgression();
            TriviaBattle.VerifyClassBalance();
            CheckMinionProgression(Check);
            foreach (bool boss in new[] { false, true })
            foreach (int enemyLevel in new[] { 1, 5, 6, 10, 11, 15 })
            {
                var priced = new TriviaBattle(boss, 50, 20, 0, level: enemyLevel);
                foreach (FearSpecial move in Enum.GetValues(typeof(FearSpecial)))
                {
                    int authored = !boss && move is (FearSpecial.PlayerStunFaith or FearSpecial.PlayerStunItems)
                        ? 3 : FearSpecials.Cost(move);
                    Check(priced.GiftFearCost(move) == authored, $"Final Fear price: {move}, level {enemyLevel}, boss {boss}");
                }
                Check(priced.FearAbilityRank == (enemyLevel >= 11 ? 3 : enemyLevel >= 6 ? 2 : 1), "Pricing does not remove rank progression");
            }
            foreach (BoardChapter chapter in Enum.GetValues(typeof(BoardChapter)))
            {
                int basis = TravelingIdol.BaseChance(chapter);
                if (chapter == BoardChapter.Wilderness)
                {
                    Check(new BoardRun(1, chapter).Idol == null && TravelingIdol.Chance(chapter, 100) == 0, "no wilderness idol");
                    continue;
                }
                Check(TravelingIdol.Chance(chapter, 3) == 0 && TravelingIdol.Chance(chapter, 100) == basis + 25, "idol bounds");
                int seed = Enumerable.Range(0, 5000).First(n => new Random(n ^ 0x194FA).Next(100) == basis);
                var idolBoard = new BoardRun(seed, chapter);
                while (idolBoard.Fear < 4) idolBoard.GainIdolFear();
                idolBoard.Idol.BuildDay(idolBoard);
                idolBoard.Idol.BuildDay(idolBoard);
                Check(idolBoard.Idol.Bearer == null, "no repeated idol roll");
                idolBoard.GainIdolFear();
                idolBoard.GainIdolFear();
                for (int phase = 0; phase < 4; phase++) idolBoard.MovePatrols(false, false);
                Check(idolBoard.Idol.Standing && idolBoard.Fear == 2, chapter + " raises idol in four paid phases");
                var next = idolBoard.Idol.NextSpace;
                Check(next.HasValue && BoardRun.Roads(chapter)[(int)idolBoard.Idol.Bearer.Space].Contains(next.Value), chapter + " idol follows roads");
                idolBoard.MovePatrols(false, false);
                Check(idolBoard.Idol.Bearer.Space == next.Value, chapter + " idol advances one space");
            }
            foreach (BoardChapter chapter in Enum.GetValues(typeof(BoardChapter)))
            {
                if (!BoardRun.UsesExploration(chapter)) continue;
                var distance = BoardRun.EdenDistances(BoardSpace.Start, chapter);
                for (int seed = 0; seed < 100; seed++)
                {
                    var board = new BoardEncounters(seed, chapter);
                    var replay = new BoardEncounters(seed, chapter);
                    Check(board.All.Select(e => e.Space).Distinct().Count() == board.All.Count, "unique spawn hexes");
                    Check(board.All.All(e => !e.HasProfile && distance[(int)e.Space] > 0 &&
                        (!e.IsPatrol || distance[(int)e.Space] >= (chapter == BoardChapter.Moses ? 6 : 3))), "safe hidden spawn");
                    foreach (var pair in board.All.Zip(replay.All, (first, second) => (first, second)))
                    {
                        pair.first.RevealProfile();
                        pair.second.RevealProfile();
                        Check(pair.first.Space == pair.second.Space && pair.first.Level == pair.second.Level &&
                            pair.first.Special == pair.second.Special && pair.first.Level > 0, "reproducible reveal");
                    }
                    if (chapter == BoardChapter.Moses) board.MoveChariots(BoardSpace.Start);
                    else board.AdvancePatrols(BoardSpace.Start, Array.Empty<BoardSpace>(), true);
                    Check(board.At(BoardSpace.Start) == null, "safe first patrol phase");
                }
            }
            Check(TriviaBattle.SkillOdds(30, 0, 0, 2, 95) == 30, "authored proc base");
            Check(TriviaBattle.SkillOdds(30, 4, -2, 2, 95) == 32, "mastery and stronger opponent");
            Check(TriviaBattle.SkillOdds(30, 4, 2, 2, 95) == 44, "weaker opponent");
            Check(TriviaBattle.SkillOdds(90, 14, 5, 2, 95, 10) == 85, "resistance survives cap");
            Check(TriviaBattle.SkillOdds(30, 0, -14, 2, 95, 100) == 0, "explicit immunity");
            var eden = UnityEngine.Resources.Load<BibleQuestionBank>(BibleQuestionBank.PrototypeResourceName).GetReviewedQuestions();
            var noah = UnityEngine.Resources.Load<BibleQuestionBank>("Noah Questions").GetReviewedQuestions();
            var used = new HashSet<string>();
            var pool = new StoryQuestionPool(eden, Array.Empty<BibleQuestion>(), used, new Random(33));
            int veryHard = pool.Count(QuestionDifficulty.VeryHard, QuestionFormat.MultipleChoice);
            Check(veryHard >= 50, "Eden Very Hard capacity");
            for (int i = 0; i < veryHard; i++)
            {
                var card = pool.Draw(QuestionDifficulty.VeryHard, QuestionFormat.MultipleChoice);
                Check(eden.Contains(card) && used.Contains(card.Id), "fresh Eden enemy subject");
            }
            Check(pool.Draw(QuestionDifficulty.VeryHard, QuestionFormat.MultipleChoice) == null, "exhaustion never repeats");
            var oldIds = new HashSet<string>(noah.Select(q => q.Id));
            var nextBoard = new StoryQuestionPool(noah, eden, oldIds, new Random(33));
            Check(eden.Contains(nextBoard.Draw(QuestionDifficulty.VeryHard, QuestionFormat.MultipleChoice)), "earlier story review");
            var original = eden.First(q => q.Format == QuestionFormat.MultipleChoice);
            var duplicate = UnityEngine.Object.Instantiate(original);
            var serialized = new UnityEditor.SerializedObject(duplicate);
            serialized.FindProperty("id").stringValue = "qa-duplicate-id";
            serialized.FindProperty("prompt").stringValue = "  " + original.Prompt.ToUpperInvariant() + "  ";
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var oldHistory = new HashSet<string> { original.Id };
            var duplicatePool = new StoryQuestionPool(new[] { original, duplicate }, Array.Empty<BibleQuestion>(), oldHistory, new Random(1));
            Check(duplicatePool.Draw(original.Difficulty, original.Format) == null, "old ID history blocks duplicate content");
            var deckHistory = new HashSet<string>();
            var duplicateDeck = new QuestionDeck(new[] { original, duplicate }, new Random(1), deckHistory);
            Check(duplicateDeck.Draw(original.Difficulty) != null && duplicateDeck.Draw(original.Difficulty) == null, "general deck blocks duplicate IDs");
            var clock = new TriviaAttempt(original);
            Check(!clock.TryExpire(10000), "no timeout before question timer starts");
            clock.StartTimer(0);
            Check(clock.SecondsRemaining(0) == TriviaAttempt.TimeLimitSeconds && !clock.TryExpire(0), "question starts at full duration");
            UnityEngine.Object.DestroyImmediate(duplicate);
            var scored = new BoardRun(4, startingScore: 14500);
            Check(scored.AddAnswerScore(QuestionDifficulty.VeryHard, 10) == 338 && scored.Score == 14838, "reduced new points on existing score");
            Check(scored.AddResolvedAnswerScore(false, QuestionDifficulty.VeryHard, 15) == 0 && scored.Score == 14838, "fast wrong answer gives no score");
            scored.AddVictoryScore(2);
            Check(scored.Score == 14913 && scored.AddAnswerScore(QuestionDifficulty.Easy, 0) == 0, "victory scaled once and timeout zero");
            BasicBlockQA.Run();
            ParryAndAidQA.Run();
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
            foreach (var tier in new[] { QuestionDifficulty.Easy, QuestionDifficulty.VeryHard })
            {
                var son = new TriviaBattle(false, 20, 12, 1, HeroOccupation.ProdigalSon, 1);
                int roll = 0;
                son.RandomIndex = sides => sides == 6 ? (roll++ % 2 == 0 ? 5 : 0) : sides - 1;
                son.RandomIndex = sides => sides == 6 ? (roll++ % 2 == 0 ? 5 : 0) : 0;
                son.StartTabletop(true, run, true);
                son.TryCommitFaith(0);
                son.ResolveTabletop(true, tier, run);
                Check(son.AttackAidPending && son.Faith == Math.Min(son.MaxFaith, 1 + (int)tier), "passive offer does not spend");
                son.ResolveAttackAid(true);
                Check(son.LastAllyDamage == 1 && son.AllyFollowedUp && son.Faith == Math.Min(son.MaxFaith, 1 + (int)tier) - 1 &&
                    20 - son.EnemyHealth == (tier == QuestionDifficulty.Easy ? 3 : 5), "ordinary or critical punch plus one ally");
                Check(son.ResolveAttackAid(true) == "", "aid resolves once");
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
            CheckClassReactions(run, Check);
            CheckCounterattack(Check);
            var testRun = new BoardRun(100);
            TriviaBattle Boss(BoardChapter chapter, int heroLevel, int percentile)
            {
                var b = new TriviaBattle(true, 50, 25, 8, HeroOccupation.BibleScholar, 5 + (int)chapter);
                b.ConfigureHero(heroLevel, 0, false, 0);
                b.ConfigureFearRank(TriviaBattle.FearRank.ChapterBoss);
                b.AssignFearMoves(BasicEnemy.Warrior, chapter, 17);
                int initiative = 0;
                b.RandomIndex = sides => sides == 6 ? (initiative++ % 2 == 0 ? 5 : 0) :
                    sides == 100 ? percentile : 0;
                b.StartTabletop(true, testRun, true);
                return b;
            }
            for (int hero = 1; hero <= 3; hero++)
            {
                var cinder = Boss(BoardChapter.Noah, hero, 0);
                int neutral = cinder.RebukeChance;
                int ignition = cinder.WallIgnitionChance;
                cinder.SkillResistances = new[] { new TriviaBattle.SkillResistance { skill = "ScripturalRebuke", points = 5 } };
                Check(cinder.RebukeChance == (hero == 1 ? 35 : hero == 2 ? 38 : 40) && neutral - cinder.RebukeChance == 5,
                    "chapter-relative Scholar matchup and targeted resistance");
                Check(cinder.WallIgnitionChance == ignition, "Rebuke resistance cannot affect enemy ignition");
            }
            for (int level = 1; level <= 4; level++)
                Check(Boss(BoardChapter.Genesis, level, 0).TableGuard == Math.Max(2, 5-level), "Genesis challenge Guard");
            foreach (var move in new[]{ FearSpecial.VeilOfConfusion, FearSpecial.CinderWave, FearSpecial.FirebrandCharge })
            {
                var b = Boss(BoardChapter.Noah, 2, 0);
                Check(b.TableGuard == 3 && b.QueueTableWeapon(move, out _), "Cinder setup");
                b.TryCommitFaith(0);
                b.ResolveTabletop(true, QuestionDifficulty.VeryHard, testRun);
                Check(b.EnemyAction && b.TableMove == move, "announced before difficulty");
                if (move == FearSpecial.VeilOfConfusion)
                {
                    Check(b.VeiledDefense && b.GiftFearCost(move) == 4 && !b.QueueTableWeapon(move, out _), "Veil scope, cost and cooldown");
                    Check(b.TryTableClassReaction() && !b.VeiledDefense, "successful Rebuke restores story scope");
                }
                else Check(b.EnemyStrike == (move == FearSpecial.CinderWave ? 4 : 3), "Cinder attack threshold");
            }
            var resisted = Boss(BoardChapter.Genesis, 1, 99);
            resisted.QueueTableWeapon(FearSpecial.VeilOfConfusion, out _);
            resisted.TryCommitFaith(0);
            resisted.ResolveTabletop(true, QuestionDifficulty.VeryHard, testRun);
            Check(resisted.TryTableClassReaction() && resisted.VeiledDefense, "resisted Rebuke preserves curtain");
            resisted.ResolveTabletop(false, QuestionDifficulty.Easy, testRun);
            Check(!resisted.VeiledDefense, "Veil expires on wrong answer");
            var reader = Boss(BoardChapter.Genesis, 1, 0);
            reader.TryCommitFaith(0);
            reader.ResolveTabletop(true, QuestionDifficulty.VeryHard, testRun);
            int faith = reader.Faith;
            Check(reader.TryReadDefense() && !reader.TryReadDefense() && reader.Faith == faith - 3 &&
                reader.WrongChoicesToRemove >= 1, "defensive Discernment spends once");
            foreach (BoardChapter chapter in Enum.GetValues(typeof(BoardChapter)))
            {
                int intended = 1 + (int)chapter;
                int enemyLevel = 5 + (int)chapter;
                int baseChance = 30 + 5 * (int)chapter;
                Check(TriviaBattle.VeilCastChance(enemyLevel, intended, intended) == baseChance, "matched Veil chance " + chapter);
                Check(TriviaBattle.VeilCastChance(enemyLevel, intended, intended + 1) == baseChance - 5, "outlevel boss " + chapter);
                Check(TriviaBattle.VeilCastChance(enemyLevel, intended, 1) == Math.Min(95,baseChance + (int)chapter * 45), "rushed boss " + chapter);
                int guard = chapter == BoardChapter.Noah ? 3 : 4;
                Check(Boss(chapter, intended, 0).TableGuard == guard && Boss(chapter, intended + 2, 0).TableGuard == guard - 2,
                    "chapter Guard " + chapter);
                var mob = new TriviaBattle(false, 20, 20, 4, HeroOccupation.BibleScholar, 9);
                mob.ConfigureFearRank(TriviaBattle.FearRank.Minion);
                mob.AssignFearMoves(BasicEnemy.Warrior, chapter, 21);
                int initiative = 0;
                mob.RandomIndex = sides => sides == 6 ? (initiative++ % 2 == 0 ? 5 : 0) : 0;
                mob.StartTabletop(true, testRun, true);
                mob.TryCommitFaith(0);
                mob.ResolveTabletop(true, QuestionDifficulty.VeryHard, testRun);
                Check(mob.LastTableCritical && mob.EnemyHealth == 17, "ordinary critical then one Soak " + chapter);
                Check(mob.EnemySoak == 1 && mob.TableGuard == 2 && !mob.QueueTableWeapon(FearSpecial.VeilOfConfusion, out _),
                    "ordinary armored enemy " + chapter);
            }
            UnityEngine.Debug.Log("Tabletop combat examples passed");
        }
        public static void CheckCampaignProgression()
        {
            int[] scores = { 0, 5500, 14500, 28500, 42000, 56000, 75000, 97000,
                122000, 150000, 181000, 215000, 252000, 292000, 335000 };
            var root = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "IW-Progression", Guid.NewGuid().ToString("N"));
            var store = new CampaignSaveStore(root);
            void Require(bool ok, string message) { if (!ok) throw new Exception(message); }
            Require(HeroOccupations.MaxLevel == scores.Length && HeroOccupations.ScoreForLevel(16) == -1 &&
                HeroOccupations.LevelForScore(int.MaxValue) == 15, "Campaign cap");
            var run = new BoardRun(77);
            for (int i = 0; i < scores.Length; i++)
            {
                int level = i + 1, score = scores[i];
                run.AddScore(score - run.Score);
                Require(HeroOccupations.ScoreForLevel(level) == score && run.HeroLevel == level &&
                    HeroOccupations.LevelForScore(score + 1) == level &&
                    (i == 0 || HeroOccupations.LevelForScore(score - 1) == i), "Threshold " + level);
                foreach (HeroOccupation hero in Enum.GetValues(typeof(HeroOccupation)))
                {
                    var battle = new TriviaBattle(false, 25, HeroOccupations.MaxHealth(hero) - 1, 0, hero);
                    battle.ConfigureHero(1, 0, false, 0);
                    battle.PromoteHero(level);
                    battle.PromoteHero(level);
                    Require(battle.WarriorHealth == HeroOccupations.MaxHealth(hero, level) - 1 &&
                        battle.MaxFaith == HeroOccupations.MaxFaith(hero, level) &&
                        battle.TableStrikeBonus == (level >= 13 ? 2 : level >= 9 ? 1 : 0), "Promotion " + hero + level);
                    var save = new CampaignCheckpoint {
                        version = CampaignCheckpoint.CurrentVersion, id = Guid.NewGuid().ToString("N"),
                        name = "Progression QA", chapter = "Genesis", occupation = hero.ToString(), score = score,
                        health = battle.HeroMaxHealth, faith = battle.MaxFaith, usedQuestions = new[] {"prior"},
                        inventory = Array.Empty<CampaignCheckpoint.ItemStack>()
                    };
                    store.Write(save);
                    var restored = store.List(out bool skipped).Single();
                    Require(!skipped && restored.score == score && restored.health == save.health &&
                        restored.faith == save.faith && restored.usedQuestions.Single() == "prior" &&
                        restored.TryRead(out _, out var restoredHero, out _) && restoredHero == hero, "Save " + hero + level);
                    store.Delete(save.id);
                    if (hero == HeroOccupation.ProdigalSon && level >= 3)
                    {
                        save.faith = 1 + 3 * (level - 1);
                        Require(save.TryRead(out _,out _,out _), "Existing Prodigal Faith");
                        save.faith++;
                        Require(!save.TryRead(out _,out _,out _), "Reject excessive legacy Faith");
                    }
                    if (level == 15)
                    {
                        save.version = 9;
                        save.health = HeroOccupations.MaxHealth(hero, 6);
                        save.faith = HeroOccupations.MaxFaith(hero, 6);
                        store.Write(save);
                        restored = store.List(out skipped).Single();
                        Require(!skipped && HeroOccupations.LevelForScore(restored.score) == 15 &&
                            restored.health == save.health && restored.faith == save.faith, "Legacy high score " + hero);
                        store.Delete(save.id);
                    }
                }
            }
            UnityEngine.Debug.Log("PASS progression: 15 levels, five heroes, 75 save round trips and five legacy high scores.");
        }

        private static void CheckMinionProgression(Action<bool,string> check)
        {
            foreach (BoardChapter chapter in Enum.GetValues(typeof(BoardChapter)))
            {
                var levels = Enumerable.Range(0,100).Select(i => BoardEncounters.LevelForRoll(chapter,i)).ToArray();
                int floor = 1 + (int)chapter;
                check(levels.Min()==floor && levels.Max()==floor+2 &&
                    levels.Count(n=>n==floor)==(chapter==BoardChapter.Genesis?72:50) &&
                    levels.Count(n=>n==floor+2)==(chapter==BoardChapter.Genesis?2:15), "minion distribution "+chapter);
            }
            check(new[]{0,1,9,10,20,30,40,50,99}.Select(TriviaBattle.MinionRechargeChance)
                .SequenceEqual(new[]{0,10,10,20,30,40,50,60,60}), "world draw thresholds");
            check(new[]{1,2,3,4,5,6,10,11,14,15}.Select(TriviaBattle.MinionSpecialChance)
                .SequenceEqual(new[]{15,20,25,30,30,35,35,40,40,45}), "minion activation thresholds");

            TriviaBattle Open(BoardRun run, int roll, int level=1)
            {
                var b = new TriviaBattle(false,100,100,0,HeroOccupation.FutureWarrior,level,FearSpecial.SplinteringBlow);
                b.ConfigureFearRank(TriviaBattle.FearRank.Minion);
                b.AssignFearMoves(BasicEnemy.Warrior,BoardChapter.Genesis,1);
                int initiative=0;
                b.RandomIndex = n => n==6 ? (initiative++%2==0 ? 0 : 5) : n==100 ? roll : 0;
                check(b.PersonalFear==2,"starting Fear");
                b.StartTabletop(true,run,true);
                return b;
            }
            var board=new BoardRun(77);
            board.AdjustConstructWorldFear(28-board.Fear);
            var foe=Open(board,99,8);
            check(foe.TableGuard==1 && foe.EnemySoak==0 && foe.TableMove==FearSpecial.None &&
                foe.AvailableFear(board)==2 && board.Fear==28,"no direct draw or level-eight armor");
            foe.ResolveTabletop(false,QuestionDifficulty.Hard,board);
            check(foe.PersonalFear==3,"failed defense awards one");
            board.AdjustConstructWorldFear(28-board.Fear);
            foe=Open(board,0);
            check(foe.TableMove==FearSpecial.TwinCut && board.Fear==27 && foe.PersonalFear==0,"one transfer then local spend");
            foe.ResolveTabletop(false,QuestionDifficulty.Hard,board);
            check(foe.PersonalFear==1,"one Fear after failed special defense");
            foe.TryCommitFaith(0);
            foe.ResolveTabletop(true,QuestionDifficulty.VeryHard,board);
            check(foe.EnemyAction && foe.PersonalFear==2 && foe.TableMove==FearSpecial.None,"mandatory ordinary strike");
            foe.ResolveTabletop(true,QuestionDifficulty.Hard,board);
            check(foe.PersonalFear==2,"correct defense gives no Fear");
            foe=Open(board,99);
            foe.ResolveTabletop(false,QuestionDifficulty.Hard,board);
            foe.TryCommitFaith(0);
            foe.ResolveTabletop(false,QuestionDifficulty.Hard,board);
            foe.ResolveTabletop(false,QuestionDifficulty.Hard,board);
            check(foe.PersonalFear==3,"personal cap");
        }

        private static void CheckCounterattack(Action<bool, string> check)
        {
            var run = new BoardRun(34);
            TriviaBattle Incoming(int hp, int armor)
            {
                var b = new TriviaBattle(false, 16, hp, 0);
                int roll = 0;
                b.RandomIndex = sides => sides == 6 ? (roll++ % 2 == 0 ? 0 : 5) : sides - 1;
                b.ArmorUpgrade = armor;
                b.StartTabletop(true, run, true);
                return b;
            }
            var lethal = Incoming(1, 0);
            check(lethal.TakeStrikeToCounter(out _) && lethal.Turn == BattleTurn.Defeat, "enemy lands first");
            lethal.ResolveTabletop(true, QuestionDifficulty.VeryHard, run);
            check(lethal.EnemyHealth == 16 && lethal.Faith == 0, "no posthumous counter");
            foreach (bool correct in new[] { true, false })
            {
                var fight = Incoming(12, 0);
                int loss = fight.UnopposedLoss;
                check(fight.TakeStrikeToCounter(out _) && !fight.TakeStrikeToCounter(out _) &&
                    fight.WarriorHealth == 12 - loss && fight.EnemyHealth == 16, "single incoming hit before counter");
                fight.ResolveTabletop(correct, QuestionDifficulty.VeryHard, run);
                check(fight.WarriorHealth == 12 - loss && fight.EnemyHealth == (correct ? 12 : 16) &&
                    fight.Faith == (correct ? 3 : 0) && !fight.EnemyAction, "single counter and normal initiative");
            }
            foreach (bool dodge in new[] { false, true })
            {
                var storm = Incoming(12, 0);
                storm.TableMove = FearSpecial.LightningStormII;
                storm.TableDodge = dodge;
                storm.RandomIndex = sides => sides == 100 ? 0 : sides - 1;
                storm.ResolveTabletop(true, QuestionDifficulty.VeryHard, run);
                check(storm.WarriorHealth == 12 && storm.ShockRank == (dodge ? 0 : 2),
                    "charged block risks shock while successful dodge avoids it");
            }
            var soaked = Incoming(12, 8);
            check(soaked.HarmlessStrike && soaked.TakeStrikeToCounter(out _) && soaked.WarriorHealth == 12,
                "harmless attack skips enemy playback");
            var poison = Incoming(12, 8);
            poison.TableMove = FearSpecial.VenomArrow;
            check(!poison.HarmlessStrike && poison.TakeStrikeToCounter(out _) && poison.Poisoned,
                "armor does not skip a harmful rider");

            // Matched Genesis boss fixture, basic weapons, clean Very Hard answers.
            foreach (bool trade in new[] { false, true })
            {
                var route = new BoardRun(34);
                var boss = new TriviaBattle(true, 24, 14, 3, HeroOccupation.BibleScholar, 5,
                    FearSpecial.EarthRampart, FearSpecial.DreadBlade, FearSpecial.DarkGuard, FearSpecial.Renewal, FearSpecial.DreadCry);
                var random = new Random(34);
                boss.RandomIndex = random.Next;
                boss.ConfigureHero(3, 0, false, 0);
                boss.ConfigureFearRank(TriviaBattle.FearRank.ChapterBoss, FearSpecial.None, charges:true);
                boss.AssignFearMoves(BasicEnemy.Warrior, BoardChapter.Genesis, 34);
                boss.WeaponUpgrade = boss.ArmorUpgrade = 1;
                boss.StartTabletop(true, route, true);
                int questions = 0, counters = 0, defenses = 0;
                while (!boss.IsFinished && questions < 100)
                {
                    if (boss.EnemyAction)
                    {
                        if (trade && boss.WarriorHealth > boss.UnopposedLoss + 3)
                        {
                            check(boss.TakeStrikeToCounter(out _), "live counter offered");
                            counters++;
                        }
                        else defenses++;
                    }
                    else if (boss.Turn == BattleTurn.ChooseAction) boss.TryCommitFaith(0);
                    boss.ResolveTabletop(true, QuestionDifficulty.VeryHard, route);
                    questions++;
                }
                check(boss.IsFinished, "Genesis comparison finished");
                UnityEngine.Debug.Log($"Genesis exchange trial: trade={trade}, {boss.Turn}, questions={questions}, defenses={defenses}, counters={counters}, HP={boss.WarriorHealth}");
            }
        }

        private static void CheckClassReactions(BoardRun run, Action<bool,string> check)
        {
            TriviaBattle Incoming(HeroOccupation hero, int faith = 8, bool playtest = true,
                bool ready = true, bool resist = false, FearSpecial move = FearSpecial.None)
            {
                var b = new TriviaBattle(false, 40, 24, faith, hero, 4);
                b.ConfigureHero(4, 0, false, 0);
                b.IntroductoryCall = ready;
                int initiative = 0;
                b.RandomIndex = sides => sides == 6 ? (initiative++ % 2 == 0 ? 0 : 5)
                    : sides == 100 ? (resist || !ready ? 99 : 0) : sides - 1;
                if (move != FearSpecial.None) check(b.QueueTableWeapon(move, out _), "queue test move");
                b.StartTabletop(true, run, playtest);
                return b;
            }

            foreach (var hero in new[]{HeroOccupation.Minister, HeroOccupation.ProdigalSon, HeroOccupation.BibleScholar})
                check(!Incoming(hero, playtest:false, move:FearSpecial.ChainSnare).CanTableClassReaction, "baseline isolation");
            foreach (var hero in new[] { HeroOccupation.FutureWarrior, HeroOccupation.Archaeologist })
            {
                var opener = new TriviaBattle(false, 16, 12, 0, hero, 1);
                int die = 0;
                opener.RandomIndex = sides => sides == 6 ? (die++ % 2 == 0 ? 5 : 0) : 0;
                opener.StartTabletop(true, run, true);
                check(!opener.EnemyAction && opener.ClassReactionOffer == string.Empty &&
                    opener.TryCommitFaith(0), "opening attack without a class reaction: " + hero);
                opener.ResolveTabletop(true, QuestionDifficulty.Hard, run);
                check(opener.EnemyHealth < 16 && opener.EnemyAction && !opener.CanTableClassReaction &&
                    opener.ClassReactionOffer == string.Empty, "attack reaches first defense: " + hero);
            }
            var twin = Incoming(HeroOccupation.FutureWarrior, move: FearSpecial.TwinCut);
            twin.EnemyStrike = 3;
            twin.IncomingWeapon = 6;
            for (int tier = 1; tier <= 4; tier++)
                check(twin.PreviewTableLoss(tier, false) == (tier == 1 ? 3 : 2), "Twin Cut block preview at tier " + tier);
            check(twin.CounterHpAtRisk == 6, "Twin Cut counter preview");
            var shield = Incoming(HeroOccupation.Minister);
            int paid = 0, faith = shield.Faith, hp = shield.WarriorHealth, strike = shield.EnemyStrike;
            shield.FaithPaid = n => paid += n;
            check(shield.LightShieldOffer.Contains("1 Faith") && !shield.ClassReactionCommitted && paid == 0, "shield preview has no side effects");
            check(shield.TryTableClassReaction() && !shield.TryTableClassReaction() && paid == 1, "shield selects once");
            int predicted = shield.PreviewTableLoss(1,false);
            shield.ResolveTabletop(true,QuestionDifficulty.Easy,run);
            check(paid == 1 && shield.Faith == faith-1 && shield.WarriorHealth == hp-predicted && !shield.EnemyAction, "shield pays once");
            shield = Incoming(HeroOccupation.Minister);
            shield.TryTableClassReaction();
            shield.ResolveTabletop(false,QuestionDifficulty.Easy,run);
            check(shield.Faith == 7 && shield.LastHeroHitDamage > 0, "wrong shield answer still costs one");
            shield = Incoming(HeroOccupation.Minister);
            shield.TryTableClassReaction();
            shield.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
            check(shield.Faith == 7 && shield.LastHeroHitDamage == 0, "correct high-tier shield pays no extra Faith");
            check(!Incoming(HeroOccupation.Minister,0).CanTableClassReaction, "shield affordability");

            var son = Incoming(HeroOccupation.ProdigalSon,1);
            int gross = son.IncomingWeapon; hp = son.WarriorHealth;
            son.TableDodge = false;
            check(son.TryTableClassReaction() && !son.TryTableClassReaction() && son.CommitTableDefense() && son.Faith == 0, "shield costs once at commitment");
            check(!son.OfferAidRescue(false, QuestionDifficulty.Easy), "paid shield has no passive rescue");
            son.ResolveTabletop(false,QuestionDifficulty.Easy,run);
            check(!son.LastTableBearer && son.WarriorHealth == hp-gross && son.Faith == 0, "wrong shield answer has no shield protection");
            son = Incoming(HeroOccupation.ProdigalSon,1);
            hp = son.WarriorHealth;
            check(son.OfferAidRescue(false, QuestionDifficulty.Easy) && son.Faith == 1 && son.AcceptAidRescue() && !son.AcceptAidRescue(), "failed dodge offers optional paid rescue once");
            son.ResolveTabletop(false,QuestionDifficulty.Easy,run);
            check(son.LastTableBearer && son.WarriorHealth == hp-son.IncomingWeapon+2 && son.Faith == 0, "rescue adds two soak");
            check(!Incoming(HeroOccupation.ProdigalSon,0).CanChooseBearer && Incoming(HeroOccupation.ProdigalSon,ready:false).CanChooseBearer, "chosen shield needs faith but no proc");
            check(TriviaBattle.BaseCallChance(1) == 15 && TriviaBattle.BaseCallChance(15) == 35, "aid growth endpoints");

            foreach (bool resist in new[]{false,true})
            {
                var b = Incoming(HeroOccupation.BibleScholar,resist:resist,move:FearSpecial.ChainSnare);
                strike = b.EnemyStrike; gross = b.IncomingWeapon; paid = 0;
                b.FaithPaid = n => paid += n;
                int cost = HeroOccupations.Action(HeroOccupation.BibleScholar,2,4).Cost;
                check(b.TryTableClassReaction() && !b.TryTableClassReaction() && paid == cost && b.EnemyStrike == strike, "Rebuke single payment and original roll");
                check(b.IncomingWeapon == gross-(resist?0:FearSpecials.StrikeAmount(FearSpecial.ChainSnare)), "canceled Fear damage");
                b.ResolveTabletop(false,QuestionDifficulty.Easy,run);
                check((b.LastTableMove == FearSpecial.ChainSnare) == resist && (b.LockedFaithAbility != null) == resist &&
                    !b.EnemyAction && paid == cost, "only resisted Fear applies its rider");
            }
            check(!Incoming(HeroOccupation.BibleScholar).CanTableClassReaction &&
                !Incoming(HeroOccupation.BibleScholar,0,move:FearSpecial.ChainSnare).CanTableClassReaction, "Rebuke needs announced Fear and Faith");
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
            foreach (int enemyLevel in new[] { 1, 8 })
            foreach (bool correct in new[] { false, true })
            foreach (var tier in new[] { QuestionDifficulty.Medium, QuestionDifficulty.VeryHard })
            {
                var minister = Setup(enemyLevel: enemyLevel, hero: HeroOccupation.Minister);
                int faith = minister.Faith;
                check(minister.TryCommitFaith(2) && minister.Faith == faith - 3, "Minister pays once for Rebuke Darkness");
                bool crit = (int)tier + 1 >= 2 * minister.TableGuard;
                int expected = (crit ? 4 : 2) + 2 - minister.EnemySoak;
                check(minister.PredictTableCritical(tier) == crit &&
                    minister.RebukeBaseDamagePreview(tier).Contains($"{expected} base damage"), "Rebuke forecast");
                minister.ResolveTabletop(correct, tier, run);
                check(minister.LastTableCritical == (correct && crit) &&
                    50 - minister.EnemyHealth == (correct ? expected : 0), "weapon crit then flat Rebuke then soak");
            }
            foreach (bool earn in new[] { false, true })
            foreach (int enemyLevel in new[] { 1, 8 })
            foreach (int slot in new[] { 1, 2 })
            foreach (bool correct in new[] { false, true })
            foreach (var tier in new[] { QuestionDifficulty.Easy, QuestionDifficulty.VeryHard })
            {
                var team = Setup(4, enemyLevel: enemyLevel, earn: earn, hero: HeroOccupation.ProdigalSon);
                int before = team.Faith;
                int cost = HeroOccupations.Action(HeroOccupation.ProdigalSon, slot, 4).Cost;
                check(team.TryCommitFaith(slot), "commit team attack");
                bool crit = team.PredictTableCritical(tier);
                bool lands = correct && TriviaBattle.TableHits((int)tier + 1, team.TableStrikeBonus, team.TableGuard);
                int expected = (crit ? 4 : 2) + HeroOccupations.ActionDamageBonus(HeroOccupation.ProdigalSon, slot, 4) - team.EnemySoak;
                check(team.TableBaseDamage(tier) == expected, "team forecast: weapon crit plus flat ally bonus then soak");
                team.ResolveTabletop(correct, tier, run);
                check(team.LastTableCritical == (correct && crit) && team.LastEnemyHitDamage == (lands ? expected : 0), $"team damage slot={slot} enemy={enemyLevel} correct={correct} tier={tier} crit={team.LastTableCritical}/{crit} damage={team.LastEnemyHitDamage}/{expected}");
                check(team.Faith == before - cost + (lands && earn ? (int)tier : 0), "team cost once and existing Faith reward");
            }
            var sword = Setup();
            check(sword.TryCommitFaith(1),"commit Sword of Truth");
            check(!sword.PredictTableCritical(QuestionDifficulty.VeryHard),"paid preview");
            sword.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
            check(!sword.LastTableCritical && sword.LastEnemyHitDamage == 2 + HeroOccupations.ActionDamageBonus(HeroOccupation.FutureWarrior,1,1), "paid strike");
            foreach (int scholarLevel in new[] { 1, 4 })
            foreach (bool correct in new[] { false, true })
            {
                var staff = Setup(scholarLevel, enemyLevel:8, hero:HeroOccupation.BibleScholar);
                staff.RandomIndex = _ => throw new Exception("Offensive Rebuke rolled without a Fear target");
                check(staff.TryCommitFaith(2), "commit staff Rebuke");
                int damage = 4 + (scholarLevel >= 4 ? 3 : 2) - staff.EnemySoak;
                check(staff.RebukeBaseDamagePreview(QuestionDifficulty.VeryHard).Contains($"{damage} base damage"), "staff forecast");
                staff.RandomIndex = sides => sides - 1;
                staff.ResolveTabletop(correct, QuestionDifficulty.VeryHard, run);
                check(staff.LastTableCritical == correct && staff.LastEnemyHitDamage == (correct ? damage : 0),
                    "only the staff portion crits and soak applies once");
            }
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
