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
            bool archer = Array.IndexOf(args, "-archerReplay") >= 0;
            int balance = Array.IndexOf(args, "-balanceReplay");
            int minions = Array.IndexOf(args, "-minionReplay");
            int i = balance >= 0 ? balance : minions >= 0 ? minions : Array.IndexOf(args, archer ? "-archerReplay" : "-procReplay");
            if (i < 0) return;
            try
            {
                if (balance >= 0) ReplayBalance(args[i+1], args[i+2], Array.IndexOf(args, "-wounded") >= 0);
                else if (minions >= 0) ReplayMinions(args[i + 1], args[i + 2]);
                else if (archer) ReplayArcherTrials(args[i + 1], args[i + 2]);
                else ReplayProcTrials(args[i + 1], args[i + 2]);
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

        // Invoked in batch mode. No scene load, campaign file access, or PlayerPrefs changes.
        public static void ReplaySanctuary()
        {
            void Require(bool ok, string message) { if (!ok) throw new Exception(message); }
            var legacy = new CampaignCheckpoint {
                version=10,id=Guid.NewGuid().ToString("N"),name="Legacy",chapter="Genesis",occupation="Minister",
                health=11,usedQuestions=Array.Empty<string>(),
                inventory=new[]{new CampaignCheckpoint.ItemStack{item="OilAndWine",count=8},
                    new CampaignCheckpoint.ItemStack{item="BuddingRod",count=1}},
                gearStorage=new GearStorage{supplies=new[]{new StoredSupply{item=Treasure.BuddingRod,count=1}}}
            };
            Require(legacy.TryRead(out _,out _,out var oldBag) && oldBag.Count(Treasure.OilAndWine)==5 &&
                oldBag.Count(Treasure.BuddingRod)==1 && legacy.gearStorage.Count==0 && legacy.lootProgress.silver==7,
                "legacy overflow and duplicates");
            Require(legacy.TryRead(out _,out _,out _) && legacy.lootProgress.silver==7,"load twice");
            var campBag=new TreasureInventory();
            var campLoot=new CampaignLoot(HeroOccupation.Minister,new LootProgress{silver=36});
            var campShop=CampaignLoot.MerchantStock(1);
            var inn=CampaignLoot.SanctuaryStock(1);
            foreach(var (tent,expected) in new[]{(Treasure.CampingGear,5),(Treasure.MediumCampingGear,10),(Treasure.LargeCampingGear,17)})
            {
                Require(campShop.Contains(tent) && inn.Contains(tent) && campLoot.TryBuy(tent,campBag),"tent purchase");
                Require(TreasureInventory.CampRecovery(tent,20)==expected &&
                    TreasureInventory.CampRecovery(tent,20,4)==expected/2 &&
                    TreasureInventory.CampRecovery(tent,1)==1 && !AdvancedSkills.CanImprovise(tent),"tent recovery and interruption");
            }
            Require(campLoot.Silver==0 && TreasureInventory.CampRecovery(null,20)==1 &&
                TreasureInventory.CampRecovery(Treasure.LargeCampingGear,10)==9,"tent prices, rounding, unassisted rest");
            legacy.inventory=Array.ConvertAll(new[]{"CampingGear","MediumCampingGear","LargeCampingGear"},
                x=>new CampaignCheckpoint.ItemStack{item=x,count=1});
            Require(legacy.TryRead(out _,out _,out var tents) && tents.Count(Treasure.LargeCampingGear)==1 &&
                tents.Count(Treasure.MediumCampingGear)==1 && tents.Count(Treasure.CampingGear)==1,"tent checkpoint");
            var inventory = new TreasureInventory();
            for (int i=0;i<5;i++) Require(inventory.TryAdd(Treasure.OilAndWine),"five oils");
            Require(!inventory.TryAdd(Treasure.OilAndWine),"sixth oil");
            Require(inventory.TryAdd(Treasure.DavidSling) && inventory.TryConsume(Treasure.DavidSling) &&
                !inventory.TryAdd(Treasure.DavidSling) && inventory.Count(Treasure.DavidSling)==4,"one sling");
            var storage = new GearStorage { carrying=true, parcel = new GearPiece { rank=2, wear=4 },
                supplies = new[] {new StoredSupply {item=Treasure.BuddingRod,count=1}} };
            Require(inventory.OwnsArtifact(Treasure.BuddingRod,storage),"vault ownership");
            var swapped = new HeroGear(0,0,0,default,storage).SwapParcel();
            Require(swapped.Armor==2 && swapped.Worn(false).wear==4 && swapped.SwapParcel().Storage.parcel.wear==4,"gear swap");
            const HeroOccupation hero = HeroOccupation.ProdigalSon;
            var fixture=new BoardRun(88);
            var test=new TriviaBattle(false,10,12,1,hero,1,FearSpecial.None);
            test.RandomIndex=new System.Random(57).Next;
            test.StartTabletop(true,fixture,true);
            if(test.EnemyAction)
            {
                test.TrySelectTableReaction(TableReaction.Block);
                test.ResolveTabletop(true,QuestionDifficulty.Hard,fixture);
            }
            test.WarriorHealth=test.HeroMaxHealth;
            Require(!inventory.TryUse(Treasure.OilAndWine,test,fixture) && !test.EnemyAction &&
                inventory.Count(Treasure.OilAndWine)==5,"no wasted attack or supply");
            test.WarriorHealth-=4;
            Require(inventory.TryUse(Treasure.OilAndWine,test,fixture) && test.EnemyAction &&
                test.WarriorHealth==test.HeroMaxHealth-1 && inventory.Count(Treasure.OilAndWine)==4,"heal and defend");
            Require(inventory.TryAdd(Treasure.LampOil) && test.TryUseLiveTimeTreasure(Treasure.LampOil,inventory,fixture)
                && test.EnemyAction && test.Turn==BattleTurn.AttackQuestion && test.TimeTreasureReady,"live timer");
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath,"../../planning"));
            var profile = File.ReadLines(Path.Combine(dir,"Construct_Answer_Profile.tsv")).Skip(1)
                .Select(x=>x.Split('\t')).GroupBy(x=>x[0]).ToDictionary(g=>g.Key,g=>g.Select(x=>new Reply {
                    Tier=(QuestionDifficulty)Enum.Parse(typeof(QuestionDifficulty),x[1]),Correct=x[2]=="correct" }).ToArray());
            var output = new List<string>{"answers\tlevel\tstart\toils\tfights\twins\tuses\tarmorBlocked"};
            int used=0;
            foreach(bool perfect in new[]{true,false})
            foreach(int lvl in new[]{3,4})
            foreach(bool prepared in new[]{false,true})
            foreach(int oils in new[]{0,3})
            {
                int wins=0, uses=0, blocked=0;
                for (int seed=1;seed<=1000;seed++)
                {
                    var run=new BoardRun(seed,BoardChapter.Genesis){SimulationLevel=lvl};
                    run.AdjustConstructWorldFear(3-run.Fear);
                    int max=HeroOccupations.MaxHealth(hero,lvl);
                    var b=new TriviaBattle(true,BossStartingHealth,prepared?max:max/2,
                        prepared?HeroOccupations.MaxFaith(hero,lvl):1,hero,5,FearSpecial.EarthRampart,
                        FearSpecial.DreadBlade,FearSpecial.DarkGuard,FearSpecial.Renewal,FearSpecial.DreadCry);
                    b.ConfigureHero(lvl,0,false,0);
                    b.FirstAdvancedSkill=AdvancedSkill.HoldTheLine;
                    b.ConfigureFearRank(FearRank.ChapterBoss,charges:true);
                    b.AssignFearMoves(BasicEnemy.Warrior,BoardChapter.Genesis,seed^5);
                    var dice=new System.Random(seed);
                    b.RandomIndex=dice.Next;
                    var answers=new System.Random(seed+30000);
                    var chest=new GearPiece{wear=prepared?0:GearPiece.Durability(0)};
                    b.PreviewArmor=d=>chest.Protection(d,ChestResistance.None);
                    b.AbsorbArmor=(d,t)=> {int n=chest.Protection(d,t); chest.wear+=n; blocked+=n; return n;};
                    var bag=new TreasureInventory();
                    b.Inventory=bag;
                    var shop=new CampaignLoot(hero,new LootProgress{silver=12});
                    for(int i=0;i<oils;i++) Require(shop.TryBuy(Treasure.OilAndWine,bag),"purchase");
                    b.StartTabletop(true,run,true);
                    for(int step=0;!b.IsFinished;step++)
                    {
                        Require(step<250,"fight stalled");
                        bool defend=b.EnemyAction;
                        bool usedOpening=b.Gathering;
                        if(!defend && b.WarriorHealth<=max/2 && bag.TryUse(Treasure.OilAndWine,b,run))
                        {
                            if (usedOpening) Require(!b.Gathering && b.LastGather,"healing consumed the Gather opening");
                            else if (b.Gathering) Require(!b.EnemyAction && b.Turn==BattleTurn.ChooseAction,"boss spent its action gathering");
                            else Require(b.EnemyAction && !b.CanUseTreasure(Treasure.OilAndWine,run),"defend after healing");
                            uses++; used++; continue;
                        }
                        if(defend)
                        {
                            Require(b.TrySelectTableReaction(TableReaction.Block),"block");
                            b.TryTableClassReaction();
                        }
                        else Require(b.TryCommitFaith(0),"attack");
                        var pool=profile[defend?"defense":"attack"];
                        var reply=perfect?new Reply{Tier=QuestionDifficulty.Hard,Correct=true}:pool[answers.Next(pool.Length)];
                        if(!b.CanChooseAdvancedTier(reply.Tier) || b.LocksTier(reply.Tier,QuestionDifficulty.VeryHard))
                            reply.Tier=Enum.GetValues(typeof(QuestionDifficulty)).Cast<QuestionDifficulty>()
                                .Last(t=>b.CanChooseAdvancedTier(t)&&!b.LocksTier(t,QuestionDifficulty.VeryHard));
                        b.ResolveTabletop(reply.Correct,reply.Tier,run);
                        if(b.AttackAidPending) b.ResolveAttackAid(true);
                    }
                    if(b.Turn==BattleTurn.Victory) wins++;
                }
                output.Add(string.Join("\t",perfect?"Hard-correct":"profile",lvl,prepared?"prepared":"depleted",oils,1000,wins,uses,blocked));
            }
            Require(used>0,"no healing tested");
            File.WriteAllLines(Path.Combine(System.Environment.GetEnvironmentVariable("IW_SANCTUARY_OUTPUT") ?? dir,"Construct_Sanctuary.tsv"),output);
            Debug.Log("PASS Sanctuary trials");
        }

        // -minionReplay profile.tsv output.tsv. Reuse combat resolution without loading a player save.
        internal static void ReplayMinions(string input, string output)
        {
            var answers = File.ReadLines(input).Skip(1).Select(row => row.Split('\t')).ToArray();
            Reply[] Pool(string side) => answers.Where(a => a[1] == side).Select(a =>
                new Reply {Tier = (QuestionDifficulty)Enum.Parse(typeof(QuestionDifficulty), a[0]), Correct = a[2] == "correct"}).ToArray();
            var attack = Pool("attack");
            var defense = Pool("defense");
            using var writer = new StreamWriter(output);
            writer.WriteLine("hero\tlevel\tworld\tstart\tfights\twins\tattacks\tspecials\tchains\thpLost");
            foreach (HeroOccupation hero in Enum.GetValues(typeof(HeroOccupation)))
            foreach (int lvl in new[] {1,2,3,4,5,6,7,8,9,11,15})
            foreach (int world in new[] {2,28})
            foreach (int start in new[] {1,2,3}) // 3 denotes full capacity
            {
                int wins=0, attacks=0, specials=0, chains=0, lost=0;
                const int trials=120;
                for (int seed=1; seed<=trials; seed++)
                {
                    var chapter = (BoardChapter)Math.Min(6, lvl-1);
                    var run = new BoardRun(seed, chapter) { SimulationLevel = lvl };
                    run.AdjustConstructWorldFear(world-run.Fear);
                    var enemy = seed%2==0 ? BasicEnemy.Bowman : BasicEnemy.Warrior;
                    var special = FearSpecials.Draw(enemy,new System.Random(seed));
                    if (chapter==BoardChapter.Genesis && special==FearSpecial.VenomArrow) special=FearSpecial.CriticalShot;
                    int hp=HeroOccupations.MaxHealth(hero,lvl);
                    int enemyHp=Math.Min(lvl>=13?28:lvl>=8?22:99,(enemy==BasicEnemy.Bowman?10:lvl==1?16:12)+2*(lvl-1));
                    var b=new TriviaBattle(false,enemyHp,hp,HeroOccupations.MaxFaith(hero,lvl),hero,lvl,special,
                        FearSpecials.Followups(enemy,special,lvl));
                    b.ConfigureHero(lvl,0,false,0);
                    b.ConfigureFearRank(FearRank.Minion);
                    if (start==3) b.localFear=b.fearCapacity;
                    else if (start==1) b.localFear=1; // 2 uses the live starting value.
                    b.AssignFearMoves(enemy,chapter,seed);
                    b.ArmorUpgrade=1;
                    b.RandomIndex=new System.Random(3000+seed).Next;
                    var replies=new System.Random(5000+seed);
                    b.StartTabletop(true,run,true);
                    bool previous=false;
                    for (int q=0; !b.IsFinished; q++)
                    {
                        if (q>=250) throw new Exception("Minion replay stalled "+hero+" "+lvl);
                        bool defend=b.EnemyAction;
                        if (defend)
                        {
                            attacks++;
                            bool heavy=b.TableMove!=FearSpecial.None;
                            if (heavy) specials++;
                            if (heavy && previous) chains++;
                            previous=heavy;
                            if (!b.TryTableClassReaction()) b.TrySelectTableReaction(TableReaction.Block);
                        }
                        else if (!b.TryCommitFaith(0)) throw new Exception("Cannot attack");
                        var pool=defend?defense:attack;
                        Reply pick;
                        int tries=0;
                        do {
                            if (++tries>1000) throw new Exception("No legal answer in profile");
                            pick=pool[replies.Next(pool.Length)];
                        } while (!b.CanChooseAdvancedTier(pick.Tier) || b.LocksTier(pick.Tier,QuestionDifficulty.VeryHard));
                        b.ResolveTabletop(pick.Correct,pick.Tier,run);
                        if (b.AttackAidPending) b.ResolveAttackAid(true);
                    }
                    if (b.EnemyHealth==0) wins++;
                    lost+=hp-b.WarriorHealth;
                }
                writer.WriteLine(string.Join("\t",hero,lvl,world,start,trials,wins,attacks,specials,chains,lost));
            }
        }

        // Input is a de-identified distribution of campaign answers, not a scripted combat policy.
        private static void ReplayArcherTrials(string input, string output)
        {
            var pool = File.ReadLines(input).Skip(1).Select(line =>
            {
                var fields = line.Split('\t');
                return new Reply { Tier = (QuestionDifficulty)Enum.Parse(typeof(QuestionDifficulty), fields[0]),
                    Correct = fields[2] == "correct" };
            }).ToArray();
            if (pool.Length == 0) throw new Exception("No recorded answers");
            using var writer = new StreamWriter(output);
            writer.WriteLine("hero\tbowman\tstartHP\tpolicy\tseed\twin\tendHP\tquestions\tblocks\toffers\tshieldHP\tshieldFaith\tattackAid");
            const HeroOccupation hero = HeroOccupation.ProdigalSon;
            foreach (var (lvl, enemy, hurt) in new[] { (1,2,false), (1,2,true), (1,4,false), (4,4,false), (4,6,false) })
            foreach (string policy in new[] {"before","rescue","prepay"})
            for (int seed=1;seed<=1000;seed++)
            {
                var run = new BoardRun(seed, BoardChapter.Genesis) { SimulationLevel = lvl };
                run.AdjustConstructWorldFear(2 - run.Fear);
                int hp = HeroOccupations.MaxHealth(hero,lvl) / (hurt ? 2 : 1);
                var special = FearSpecials.Draw(BasicEnemy.Bowman,new System.Random(seed));
                if (special == FearSpecial.VenomArrow) special = FearSpecial.CriticalShot;
                var b = new TriviaBattle(false,10+2*(enemy-1),hp,HeroOccupations.MaxFaith(hero,lvl),hero,enemy,
                    special,FearSpecials.Followups(BasicEnemy.Bowman,special,enemy));
                b.ConfigureHero(lvl,0,false,0);
                b.ConfigureFearRank(FearRank.Minion);
                b.AssignFearMoves(BasicEnemy.Bowman,BoardChapter.Genesis,seed);
                var dice = new System.Random(seed);
                var aid = new System.Random(60000+seed);
                var attack = new System.Random(20000+seed);
                var defense = new System.Random(40000+seed);
                b.RandomIndex = dice.Next;
                b.StartTabletop(true,run,true);
                int questions=0, blocks=0, offers=0, shield=0, paid=0, attacks=0;
                while (!b.IsFinished)
                {
                    if (++questions>250) throw new Exception("Unfinished archer fight "+seed);
                    bool defend = b.EnemyAction;
                    bool prepaid=false;
                    if (defend)
                    {
                        blocks++;
                        if (!b.TrySelectTableReaction(TableReaction.Block)) throw new Exception("Cannot Block");
                        prepaid = policy=="prepay" && b.TryTableClassReaction();
                        if (prepaid) paid++;
                    }
                    else if (!b.TryCommitFaith(0)) throw new Exception("Cannot attack");
                    var rng = defend ? defense : attack;
                    Reply pick;
                    int attempts=0;
                    do
                    {
                        if (++attempts>1000) throw new Exception("No legal answer");
                        pick=pool[rng.Next(pool.Length)];
                    } while (!b.CanChooseAdvancedTier(pick.Tier) || b.LocksTier(pick.Tier,QuestionDifficulty.VeryHard));
                    if (defend && policy=="rescue")
                    {
                        // The extra roll must not shift the matched enemy and attack rolls.
                        b.RandomIndex=aid.Next;
                        if (b.OfferAidRescue(pick.Correct,pick.Tier))
                        {
                            offers++;
                            if (!b.AcceptAidRescue()) throw new Exception("Cannot accept rescue");
                            paid++;
                        }
                        b.RandomIndex=dice.Next;
                    }
                    b.ResolveTabletop(pick.Correct,pick.Tier,run);
                    if (defend) shield+=b.LastAllyBlock;
                    if (b.AttackAidPending) { b.ResolveAttackAid(true); attacks++; }
                }
                writer.WriteLine(string.Join("\t",lvl,enemy,hp,policy,seed,b.EnemyHealth==0?1:0,
                    b.WarriorHealth,questions,blocks,offers,shield,paid,attacks));
            }
            Debug.Log("PASS Construct archer replay: 15000 fights from "+pool.Length+" answers");
        }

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
