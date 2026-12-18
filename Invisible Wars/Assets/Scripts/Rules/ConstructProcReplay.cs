#if INVISIBLE_WARS_CONSTRUCT || UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        // Opt-in standalone Construct regression. No scene, save, or PlayerPrefs writes.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RunRequestedReplay()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-procReplay");
            if (i < 0) return;
            try
            {
                ReplayProcTrials(args[i + 1], args[i + 2]);
                Application.Quit(0);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                Application.Quit(1);
            }
        }

        [Serializable] private sealed class ReplayEnemy { public SkillResistance[] skillResistances; }
        private struct Reply { public QuestionDifficulty Tier; public bool Correct; }

        private static void ReplayProcTrials(string input, string output)
        {
            var pools = new Dictionary<bool, List<Reply>> { [true] = new List<Reply>(), [false] = new List<Reply>() };
            foreach (string line in File.ReadLines(input).Skip(1))
            {
                var fields = line.Split('\t');
                pools[fields[0] == "defense"].Add(new Reply {
                    Tier = (QuestionDifficulty)Enum.Parse(typeof(QuestionDifficulty), fields[1]),
                    Correct = fields[2] == "correct" });
            }
            var cinder = JsonUtility.FromJson<ReplayEnemy>(Resources.Load<TextAsset>("Encounters/CinderHerald").text);
            if (cinder.skillResistances == null) throw new Exception("Missing Cinder resistance");
            CheckProcBoundaries(cinder.skillResistances);
            using var writer = new StreamWriter(output);
            writer.WriteLine("fixture\thero\tlevel\tseed\twin\tattackQ\tdefenseQ\tattackRight\tdefenseRight\tendHP\tendFaith\tspecials\tveils\treactions\trebukesLanded\tcrits");
            foreach (var hero in (HeroOccupation[])Enum.GetValues(typeof(HeroOccupation)))
            foreach (int heroLvl in new[] {1, 2, 3, 6, 15})
            foreach (string fixture in new[] {"Warrior", "Eden", "Cinder", "CinderControl"})
            for (int seed = 1; seed <= 100; seed++)
            {
                bool fire = fixture.StartsWith("Cinder", StringComparison.Ordinal);
                bool boss = fixture != "Warrior";
                var chapter = fire ? BoardChapter.Noah : BoardChapter.Genesis;
                var run = new BoardRun(seed, chapter) { SimulationLevel = heroLvl };
                run.AdjustConstructWorldFear(20);
                var battle = new TriviaBattle(boss, fire ? 26 : boss ? 24 : 16,
                    HeroOccupations.MaxHealth(hero, heroLvl), hero == HeroOccupation.ProdigalSon ? 1 : 3,
                    hero, fire ? 6 : boss ? 5 : 1, fire ? FearSpecial.EmberBrand : boss ? FearSpecial.EarthRampart : FearSpecial.None);
                var rng = new System.Random(seed);
                var replies = new[] {new System.Random(seed+20000), new System.Random(seed+40000)};
                battle.RandomIndex = rng.Next;
                battle.ConfigureHero(heroLvl, 0, false, 0);
                battle.ConfigureFearRank(boss ? FearRank.ChapterBoss : FearRank.Minion);
                battle.AssignFearMoves(BasicEnemy.Warrior, chapter, seed);
                battle.HasEmberMantle = fire;
                if (fixture == "Cinder") battle.SkillResistances = cinder.skillResistances;
                battle.StartTabletop(true, run, true);
                int[] questions = new int[2], right = new int[2];
                int moves = 0, veils = 0, reactions = 0, interruptions = 0, crits = 0;
                while (!battle.IsFinished && questions.Sum() < 250)
                {
                    bool defense = battle.EnemyAction;
                    if (defense)
                    {
                        if (battle.TableMove != FearSpecial.None) moves++;
                        if (battle.VeiledDefense) veils++;
                        if (battle.TryTableClassReaction())
                        {
                            reactions++;
                            if (hero == HeroOccupation.BibleScholar && !battle.resistedRebuke) interruptions++;
                        }
                        else battle.TableDodge = !battle.CanTableBlock || hero == HeroOccupation.BibleScholar;
                    }
                    else battle.TryCommitFaith(0);
                    var legal = pools[defense].Where(x => battle.CanChooseAdvancedTier(x.Tier)).ToArray();
                    if (legal.Length == 0) throw new Exception("No recorded legal tier");
                    int side = defense ? 1 : 0;
                    var pick = legal[replies[side].Next(legal.Length)];
                    questions[side]++;
                    if (pick.Correct) right[side]++;
                    battle.ResolveTabletop(pick.Correct, pick.Tier, run);
                    if (battle.LastTableCritical) crits++;
                }
                if (!battle.IsFinished) throw new Exception("Fight exceeded 250 questions");
                writer.WriteLine(string.Join("\t", fixture, hero, heroLvl, seed, battle.EnemyHealth == 0 ? 1 : 0,
                    questions[0], questions[1], right[0], right[1], battle.WarriorHealth, battle.Faith, moves, veils, reactions, interruptions, crits));
            }
        }

        private static void CheckProcBoundaries(SkillResistance[] resistances)
        {
            void Check(bool value, string label) { if (!value) throw new Exception("Proc test: " + label); }
            foreach (bool tabletop in new[] { false, true })
            {
                int? heldDamage = null;
                foreach (int percentile in new[] { 0, 99 })
                {
                    var board = new BoardRun(20);
                    var scholar = new TriviaBattle(false, 50, 12, 8, HeroOccupation.BibleScholar, 1, FearSpecial.Pressure);
                    scholar.ConfigureHero(2, 0, false, 0);
                    int initiative = 0;
                    scholar.RandomIndex = sides => sides == 6 ? (initiative++ % 2 == 0 ? 5 : 0) : sides == 100 ? percentile : 0;
                    if (tabletop) scholar.StartTabletop(true, board);
                    scholar.armed = true;
                    Check(scholar.RebukeChance == 63 && scholar.TryCommitFaith(2), "level two Rebuke");
                    Check((scholar.ArmedSpecial == FearSpecial.Pressure) == (percentile == 99), "resisted Fear stays armed");
                    Check(scholar.committedDamageBonus == HeroOccupations.ActionDamageBonus(HeroOccupation.BibleScholar, 2, 2),
                        "paid staff bonus survives resistance exactly once");
                    if (tabletop) scholar.ResolveTabletop(true, QuestionDifficulty.VeryHard, board);
                    else scholar.TryResolveQuestion(true, QuestionDifficulty.VeryHard, board);
                    int damage = 50 - scholar.EnemyHealth;
                    Check(damage > 0 && (!heldDamage.HasValue || heldDamage == damage), "same staff damage on both rolls");
                    heldDamage = damage;
                }
            }
            foreach (int h in new[]{1, 2, 3, 6, 15})
            for (int roll = 0; roll < 100; roll++)
            {
                var run = new BoardRun(20, BoardChapter.Noah) { SimulationLevel = h };
                var b = new TriviaBattle(true, 26, 20, 8, HeroOccupation.BibleScholar, 6);
                b.ConfigureHero(h, 0, false, 0);
                b.ConfigureFearRank(FearRank.ChapterBoss);
                b.AssignFearMoves(BasicEnemy.Warrior, BoardChapter.Noah, 20);
                b.SkillResistances = resistances;
                b.RandomIndex = sides => sides == 100 ? roll : 0;
                int Enemy(int basis, int growth = 2, int cap = 95) => Math.Clamp(basis + 5*growth + 3*(2-h),5,cap);
                Check(b.RebukeSucceeds() == (roll < (h switch { 1 => 35, 2 => 38, 3 => 40, 6 => 48, _ => 70 })), "authored Rebuke");
                Check(b.RollEnemyCritical() == (roll < Enemy(15)), "enemy crit");
                b.HasEmberMantle = true;
                b.ResolveEmberMantle(false, false);
                Check(!b.Burning, "ranged contact");
                b.mantleCool = false;
                b.ResolveEmberMantle(true, false);
                Check(b.Burning == (roll < Enemy(25)), "mantle");
                foreach (var wall in new[]{FearSpecial.PitchWall, FearSpecial.PitchWallII})
                {
                    b.ActivePitchWall = wall;
                    b.PitchWallTurns = 1;
                    b.Burning = false;
                    b.ResolvePitchCrossing(true, false);
                    Check(b.Burning == (roll < Enemy(wall == FearSpecial.PitchWall ? 40 : 55)), "wall burn");
                }
                b.Burning = true;
                b.QueueBurn(true, false, QuestionDifficulty.Easy, roll);
                Check(b.Burning == (roll >= Math.Clamp(25+2*(h-1)+3*(h-2),5,95)), "extinguish");
                Check(b.ShockChance == Enemy(25,3,60) && b.TruceRetaliationChance == Enemy(20,4,75), "shock and truce");
                Check(run.WorldChance(30) == Math.Clamp(32+3*(2-h),5,95), "world secondary");
                Check(run.WorldEffects.Chance(16,2,h) == Math.Clamp(31+3*(2-h),5,100), "world activation");
                Check(run.TrapDefenseChance(45) == Math.Clamp(45+2*(h-1)+3*(h-2),5,95), "trap defense");
                int Hero(int basis, int growth = 2, int learned = 1, int cap = 95) =>
                    Math.Clamp(basis + growth*Math.Max(0,h-learned) + 3*(h-4),5,cap);
                foreach (HeroOccupation occupation in Enum.GetValues(typeof(HeroOccupation)))
                {
                    var actor = new TriviaBattle(false, 40, 16, 10, occupation, 4);
                    actor.ConfigureHero(h, 0, false, 0);
                    actor.RandomIndex = b.RandomIndex;
                    actor.FirstAdvancedSkill = AdvancedSkills.For(occupation).First;
                    foreach (var skill in new[]{AdvancedSkills.For(occupation).First, AdvancedSkills.For(occupation).Second})
                    {
                        int learned = AdvancedSkills.LearnedAt(occupation, actor.FirstAdvancedSkill, skill, h);
                        Check(actor.AdvancedChance(skill) == (learned == 0 ? 0 : Hero(AdvancedSkills.BaseChance(skill),2,learned,55)), "advanced skill");
                    }
                    actor.PrepareReadiness();
                    if (occupation == HeroOccupation.ProdigalSon)
                        Check(actor.Readied == (roll < Hero(25,3)), "ally readiness");
                    if (occupation == HeroOccupation.FutureWarrior || occupation == HeroOccupation.Archaeologist)
                        Check(actor.Readied == (h >= 6 && roll < Hero(35,3,6)), "level six readiness");
                    actor.incomingDifficulty = QuestionDifficulty.Hard;
                    Check(actor.CurrentShieldChance == Hero(55), "hard shield");
                    actor.incomingDifficulty = QuestionDifficulty.Easy;
                    Check(actor.CurrentShieldChance == 100, "guaranteed easy shield");
                    if (occupation == HeroOccupation.BibleScholar)
                    {
                        actor.FirstAdvancedSkill = AdvancedSkill.ScanWeakness;
                        actor.scanRollMade = false;
                        actor.PrepareScanReadiness();
                        Check(actor.scanReady == (roll < actor.ScanChance), "scan roll");
                        actor.ScanMatchup = ScanMatchup.Immune;
                        Check(!actor.ScanVisible && actor.ScanChance == 0, "scan immunity");
                    }
                    if (occupation == HeroOccupation.Minister && h >= 6)
                    {
                        actor.Inventory = new TreasureInventory();
                        actor.ApplyDamageToHealth(99,false);
                        Check((actor.WarriorHealth > 0) == (roll < Hero(25,2,6,100)), "resurrection");
                    }
                    if (occupation == HeroOccupation.Archaeologist)
                    {
                        actor.fieldcraftRank = 1;
                        actor.ResolveIncomingHit(4,QuestionDifficulty.Hard,false,roll);
                        Check((actor.LastPassiveBlocked == 2) == (roll < Hero(45)), "fieldcraft");
                        actor.Turn = BattleTurn.AttackQuestion;
                        actor.Defending = true;
                        Check(actor.TryResolveQuestion(true,QuestionDifficulty.Hard,run,techniqueRoll:roll), "fieldcraft defense resolved");
                        Check((actor.LastDefendBlock > 0) == (roll < Hero(65)), "active fieldcraft");
                    }
                    if (occupation == HeroOccupation.BibleScholar && h >= 6)
                    {
                        actor.ResolveIncomingHit(4,QuestionDifficulty.Hard,false,roll);
                        Check((actor.SurvivalEffect == "Dodge") == (roll < Hero(23,4,6)), "backpack dodge");
                    }
                    if (occupation == HeroOccupation.FutureWarrior || occupation == HeroOccupation.BibleScholar)
                    {
                        actor.Turn = BattleTurn.AttackQuestion;
                        bool fire = occupation == HeroOccupation.BibleScholar;
                        if (fire) actor.action = 3;
                        else actor.DoubleStrikeActive = true;
                        Check(actor.TryResolveQuestion(true,QuestionDifficulty.Hard,run,techniqueRoll:roll), "paid attack resolved");
                        int expected = fire ? (roll < Hero(25) ? 3 : 2) : (roll < Hero(35) ? 2 : 1);
                        Check(actor.LastAttackMultiplier == expected, "paid attack multiplier");
                    }
                    actor.capturedMove = FearSpecial.ShieldPin;
                    int damage = QuestionDamage(QuestionDifficulty.Hard);
                    Check(actor.CaptureBaseDamage(QuestionDifficulty.Hard,roll) == (roll < Hero(50) ? (damage*3+1)/2 : damage), "captured pin");
                }
                b.QuestionEffect = FearSpecial.FerociousTaunt;
                Check(b.PickDifficulty(QuestionDifficulty.Easy, _ => true, roll) ==
                    (roll < Enemy(25) ? QuestionDifficulty.Hard : QuestionDifficulty.Medium), "taunt");
                Check(b.ActivationChance(run) == Enemy(65 + run.FearBonus, 2, FearChanceCap(run)), "generic boss activation");
                Check(b.EnemyChance(20) == Enemy(20), "question twist gate");
                b.MakePickpocket();
                b.ResolveThiefRound(run, false, roll, () => true);
                Check(b.HasStolenItem == (roll < Enemy(30,2,75)), "steal");
                if (b.HasStolenItem)
                {
                    run.AdjustConstructWorldFear(20);
                    b.ResolveThiefRound(run,true,roll,()=>false);
                    Check((b.ThiefAction == ThiefMove.Fled) == (roll < Enemy(35,2,80)), "escape");
                }
            }
        }
    }
}
#endif
