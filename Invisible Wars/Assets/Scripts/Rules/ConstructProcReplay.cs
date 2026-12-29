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
        public static void ReplayScholarBackpack()
        {
            void Require(bool ok, string message) { if (!ok) throw new Exception(message); }
            var scholarSave = new CampaignCheckpoint
            {
                version = 11,
                id = Guid.NewGuid().ToString("N"),
                name = "Scholar starter pack",
                chapter = "Genesis",
                occupation = "BibleScholar",
                health = HeroOccupations.MaxHealth(HeroOccupation.BibleScholar),
                usedQuestions = Array.Empty<string>(),
                inventory = new[]
                {
                    new CampaignCheckpoint.ItemStack { item = "OilAndWine", count = 2 }
                }
            };
            Require(scholarSave.TryRead(out _, out _, out var scholarBag) && scholarBag.HasBackpack &&
                scholarBag.ItemCapacity == 5 && scholarBag.TreasureCapacity == 3 &&
                !scholarBag.InBackpack(Treasure.OilAndWine), "existing level 1 Scholar save gets the small pack");
            foreach (var item in new[] { Treasure.HearthCake, Treasure.ElijahWater, Treasure.MannaJar, Treasure.HealingScroll,
                Treasure.GideonsTrumpet, Treasure.DavidSling, Treasure.ElijahMantle })
                Require(scholarBag.TryAdd(item), "fill the level 1 Scholar pouch and backpack");
            Require(scholarBag.InBackpack(Treasure.MannaJar) && scholarBag.InBackpack(Treasure.HealingScroll) &&
                scholarBag.InBackpack(Treasure.ElijahMantle) && !scholarBag.TryAdd(Treasure.Remedy) &&
                !scholarBag.TryAdd(Treasure.PaulApron), "both backpack limits");
            scholarSave.inventory = TreasureInventory.Pool.Where(item => scholarBag.Count(item) > 0)
                .Select(item => new CampaignCheckpoint.ItemStack
                {
                    item = item.ToString(),
                    count = scholarBag.Count(item),
                    backpack = scholarBag.InBackpack(item)
                }).ToArray();
            Require(scholarSave.TryRead(out _, out _, out var reloaded) && reloaded.ItemCount == 5 &&
                reloaded.TreasureCount == 3 && reloaded.InBackpack(Treasure.MannaJar) &&
                reloaded.InBackpack(Treasure.ElijahMantle), "early pack survives checkpoint reload");
            reloaded.Configure(6, HeroOccupation.BibleScholar);
            Require(reloaded.ItemCapacity == 6 && reloaded.TreasureCapacity == 4 &&
                reloaded.InBackpack(Treasure.ElijahMantle), "level 6 still grants the normal pouch growth");
            Debug.Log("PASS Scholar starter backpack, capacity limits, checkpoint reload and level 6 pouch growth.");
        }

        public static void ReplayBackpackUpgrades()
        {
            void Require(bool ok, string message) { if (!ok) throw new Exception(message); }
            ReplayScholarBackpack();
            var ranks = new[] { Treasure.SmallBackpack, Treasure.MediumBackpack, Treasure.LargeBackpack };
            foreach (HeroOccupation hero in Enum.GetValues(typeof(HeroOccupation)))
            {
                var bag = new TreasureInventory();
                bag.Configure(15, hero);
                bag.Expand();
                bool scholar = hero == HeroOccupation.BibleScholar;
                var shop = new CampaignLoot(hero, new LootProgress { silver = 100 });
                Require(bag.HasBackpack == scholar, "only the Scholar starts with a pack");
                var supplies = TreasureInventory.Pool.Where(item => !TreasureInventory.IsTreasure(item) &&
                    !TreasureInventory.IsBackpackUpgrade(item) && item != Treasure.Fieldstone).ToArray();
                foreach (var item in supplies.Take(bag.PouchItems))
                    Require(bag.TryAdd(item), "fill the primary pouch");
                int first = scholar ? 1 : 0;
                for (int i = first; i < ranks.Length; i++)
                {
                    var upgrade = ranks[i];
                    int balance = shop.Silver;
                    Require(shop.TryBuy(upgrade, bag) && shop.Silver == balance - CampaignLoot.BuyPrice(upgrade) &&
                        bag.BackpackItemSlots == (i + 1) * 2 && bag.Count(upgrade) == 0, "equip without a free pouch slot");
                    Require(!shop.TryBuy(upgrade, bag) && !shop.TryBuy(ranks[0], bag) &&
                        shop.Silver == balance - CampaignLoot.BuyPrice(upgrade), "reject duplicates and downgrades");
                    for (int j = bag.ItemCount; j < bag.ItemCapacity; j++)
                        Require(bag.TryAdd(supplies[j]) && bag.InBackpack(supplies[j]), "fill pack and preserve its old contents");
                }
                Require(bag.PouchItems == 6 && bag.ItemCapacity == 12 && !bag.TryAdd(supplies[12]),
                    "large pack reaches exactly six additional regular slots");
                foreach (var artifact in TreasureInventory.Pool.Where(TreasureInventory.IsTreasure).Take(bag.TreasureCapacity))
                    Require(bag.TryAdd(artifact), "fill separate treasure capacity");
                Require(bag.TreasureCapacity == 3 + (scholar ? 1 : 0), "only Scholar gains a treasure slot");
                if (hero == HeroOccupation.Archaeologist)
                    Require(bag.TryAdd(Treasure.Fieldstone) && !bag.MoveStack(Treasure.Fieldstone), "Fieldstones remain outside pack limits");

                var checkpoint = new CampaignCheckpoint
                {
                    version = CampaignCheckpoint.CurrentVersion, id = Guid.NewGuid().ToString("N"),
                    name = "Pack limits", chapter = "Moses", occupation = hero.ToString(),
                    score = HeroOccupations.ScoreForLevel(15), health = HeroOccupations.MaxHealth(hero, 15),
                    backpackTier = bag.Backpack, expandedPouch = true, usedQuestions = Array.Empty<string>(),
                    inventory = TreasureInventory.Pool.Where(item => bag.Count(item) > 0).Select(item =>
                        new CampaignCheckpoint.ItemStack { item = item.ToString(), count = bag.Count(item), backpack = bag.InBackpack(item) }).ToArray()
                };
                var loaded = JsonUtility.FromJson<CampaignCheckpoint>(JsonUtility.ToJson(checkpoint));
                Require(loaded.inventory.Length > 12 && loaded.TryRead(out _, out _, out var restored) &&
                    restored.Backpack == BackpackTier.Large && restored.UniqueCount == bag.UniqueCount &&
                    TreasureInventory.Pool.All(item => bag.InBackpack(item) == restored.InBackpack(item)), "load a full large pack");
            }
            Require(CampaignLoot.SanctuaryStock(1, BoardChapter.Genesis).Contains(Treasure.SmallBackpack) &&
                !CampaignLoot.MerchantStock(1, BoardChapter.Abraham).Contains(Treasure.MediumBackpack) &&
                CampaignLoot.MerchantStock(1, BoardChapter.Jacob).Contains(Treasure.MediumBackpack) &&
                !CampaignLoot.SanctuaryStock(1, BoardChapter.Wilderness).Contains(Treasure.LargeBackpack), "chapter shelves");
            var traveler = new TreasureInventory();
            Require(CampaignLoot.DrawRegularEnemy(BoardChapter.Genesis, 1, 99, 0, traveler) == Treasure.SmallBackpack &&
                CampaignLoot.DrawRegularEnemy(BoardChapter.Abraham, 3, 99, 0, traveler) == Treasure.MediumBackpack &&
                CampaignLoot.DrawRegularEnemy(BoardChapter.Moses, 6, 99, 0, traveler) == Treasure.LargeBackpack &&
                !TreasureInventory.IsBackpackUpgrade(CampaignLoot.DrawRegularEnemy(BoardChapter.Moses, 6, 0, 0, traveler)),
                "rare tier gates and no pack on a common roll");
            Require(traveler.TryAdd(Treasure.LargeBackpack) &&
                !TreasureInventory.IsBackpackUpgrade(CampaignLoot.DrawRegularEnemy(BoardChapter.Moses, 6, 99, 0, traveler)),
                "max pack owners receive ordinary loot");
            Debug.Log("PASS backpack upgrades for seven heroes, merchant and drop tiers, full-pack round trips, and Fieldstone exemption.");
        }

        public static void ReplaySuppliesAndTents()
        {
            void Require(bool ok, string message) { if (!ok) throw new Exception(message); }
            int rows = 0;
            foreach (HeroOccupation hero in Enum.GetValues(typeof(HeroOccupation)))
            foreach (int level in new[] { 1, 3, 5, 8, 10, 12, 15 })
            {
                int hp = HeroOccupations.MaxHealth(hero, level);
                int fp = HeroOccupations.MaxFaith(hero, level);
                int bread = TreasureInventory.SupplyRecovery(Treasure.Bread, hp, fp).HP;
                int oil = TreasureInventory.SupplyRecovery(Treasure.OilAndWine, hp, fp).HP;
                int cruse = TreasureInventory.SupplyRecovery(Treasure.WaterCruse, hp, fp).Faith;
                Require(bread == 1 + (hp * 10 + 50) / 100 && oil == 2 + (hp * 15 + 50) / 100 &&
                    5 * oil > 5 * bread && cruse == Math.Min(8, 1 + (fp * 15 + 50) / 100),
                    $"recovery and full stack {hero} at {level}");
                rows++;
            }
            Require(rows == 49 && TreasureInventory.SupplyRecovery(Treasure.OilAndWine, 74, 24).HP == 13 &&
                TreasureInventory.SupplyRecovery(Treasure.Bread, 74, 24).HP == 8 &&
                TreasureInventory.SupplyRecovery(Treasure.ElijahWater, 30, 24, 4).Faith == 7,
                "late effectiveness and reserved Faith capacity");
            int draws = 0;
            foreach (BoardChapter chapter in Enum.GetValues(typeof(BoardChapter)))
            foreach (int seed in new[] { 1, 12, 99 })
            {
                var stock = CampaignLoot.SanctuaryStock(seed, chapter);
                Require(stock.Count(i => i == Treasure.Bread) == 3 && stock.Count(i => i == Treasure.OilAndWine) == 2 &&
                    !stock.Any(TreasureInventory.IsTreasure) && !stock.Contains(Treasure.MannaJar) &&
                    !stock.Contains(Treasure.CakeAndWater), "ordinary provisions only");
                Require(stock.Contains(Treasure.CampingGear) &&
                    stock.Contains(Treasure.MediumCampingGear) == (chapter >= BoardChapter.Moses) &&
                    !stock.Contains(Treasure.LargeCampingGear), "tent stocking milestones");
                Require(stock.Contains(Treasure.WaterCruse) == (chapter >= BoardChapter.Abraham) &&
                    stock.Contains(Treasure.LentilPottage) == (chapter >= BoardChapter.Jacob), "ordinary provision milestones");
                Require(stock.SequenceEqual(CampaignLoot.MerchantStock(seed, chapter)), "same seed and board give repeatable offers");
                draws++;
            }
            var tentLoot = new TreasureInventory();
            Require(CampaignLoot.DrawRegularEnemy(BoardChapter.Joseph, 5, 99, 16, tentLoot) == Treasure.MediumCampingGear &&
                CampaignLoot.DrawRegularEnemy(BoardChapter.Jacob, 4, 99, 16, tentLoot) != Treasure.MediumCampingGear &&
                CampaignLoot.DrawRegularEnemy(BoardChapter.Joseph, 5, 0, 16, tentLoot) != Treasure.MediumCampingGear,
                "medium tent rare discovery gate");
            var checkout = new CampaignLoot(HeroOccupation.FutureWarrior, new LootProgress { silver=6 });
            Require(checkout.TryBuy(Treasure.ElijahWater, tentLoot) && tentLoot.Count(Treasure.ElijahWater) == 1 &&
                checkout.TrySell(Treasure.ElijahWater, tentLoot) && checkout.Silver < 6, "merchant unit is one serving, never a loot bundle");

            var save = new CampaignCheckpoint
            {
                version=CampaignCheckpoint.CurrentVersion, id=Guid.NewGuid().ToString("N"), name="Camp fixture",
                chapter="Genesis", occupation="FutureWarrior", health=18, usedQuestions=Array.Empty<string>(),
                inventory=new[] { Treasure.CampingGear, Treasure.MediumCampingGear, Treasure.LargeCampingGear }
                    .Select(x => new CampaignCheckpoint.ItemStack { item=x.ToString(), count=1 }).ToArray(),
                activeTent=nameof(Treasure.MediumCampingGear)
            };
            var copy = JsonUtility.FromJson<CampaignCheckpoint>(JsonUtility.ToJson(save));
            Require(copy.TryRead(out _,out _,out var tents) && tents.ActiveTent == Treasure.MediumCampingGear &&
                tents.Count(Treasure.CampingGear) == 1 && tents.Count(Treasure.LargeCampingGear) == 1,
                "one tent selection and all owned tents survive save round trip");
            Require(tents.Copy().ActiveTent == tents.ActiveTent && tents.TryConsume(Treasure.MediumCampingGear) &&
                !tents.ActiveTent.HasValue, "copy and sell or consume last active tent");
            save.activeTent = null;
            Require(save.TryRead(out _,out _,out var legacy) && !legacy.ActiveTent.HasValue &&
                legacy.Count(Treasure.LargeCampingGear) == 1, "older saves keep their owned tents");
            Require(TreasureInventory.CampRecovery(Treasure.CampingGear,20,4) == 2 &&
                TreasureInventory.CampRecovery(Treasure.MediumCampingGear,20,4) == 5 &&
                TreasureInventory.CampRecovery(Treasure.LargeCampingGear,20,4) == 8 &&
                TreasureInventory.CampRecovery(Treasure.LargeCampingGear,10) == 9, "full and interrupted camp rounding");

            var book = new TriviaBattle(false, 10, 74, 8, HeroOccupation.FutureWarrior, 15, FearSpecial.None);
            book.ConfigureHero(15, 0, false, 0);
            book.Tabletop = true;
            var tactical = new Tactical(HeroOccupation.FutureWarrior, 15, BoardChapter.Genesis,
                new[] { new Tactical.Spec(BasicEnemy.Warrior, 1), new Tactical.Spec(BasicEnemy.Bowman, 1) }, 1, 91, new Tactical.Balance());
            tactical.Book = book;
            tactical.Defense = false;
            tactical.First = true;
            tactical.Hero.HP = 60;
            book.SyncFormation(tactical);
            var supplies = new TreasureInventory();
            Require(supplies.TryAdd(Treasure.OilAndWine) && supplies.TryAdd(Treasure.FigPoultice) &&
                supplies.TryUse(Treasure.OilAndWine, book) && book.WarriorHealth == 73 &&
                supplies.Count(Treasure.OilAndWine) == 0, "formation recovery from one serving");
            tactical.Hero.HP = book.WarriorHealth;
            tactical.AfterSupply();
            book.SyncFormation(tactical);
            Require(tactical.Defense && tactical.Questions == 0 && !supplies.TryUse(Treasure.FigPoultice, book) &&
                supplies.Count(Treasure.FigPoultice) == 1, "supply spends one attack and cannot be used in defense");
            tactical.Defense = false;
            tactical.Hero.HP = 48;
            book.SyncFormation(tactical);
            Require(supplies.TryUse(Treasure.FigPoultice, book) && book.WarriorHealth == 48 &&
                book.PoulticeRemaining == 11, "Lump of Figs queues recovery");
            book.ResolvePoultice();
            Require(book.WarriorHealth == 51 && book.PoulticeRemaining == 8, "poultice pays first scheduled tick");
            book.EnemyHealth = 0;
            book.ResolvePoultice();
            Require(book.WarriorHealth == 59 && book.PoulticeRemaining == 0, "victory pays only remaining poultice");
            Debug.Log($"PASS Phase 2B: {rows} hero/level recovery pairs, {draws} stock fixtures, per-serving sales, tent checkpoint and interrupted recovery, one-action formation supplies.");
        }

        public static void ReplayCampaignRewards()
        {
            void Require(bool ok, string message) { if (!ok) throw new Exception(message); }
            var loot = new CampaignLoot(HeroOccupation.FutureWarrior);
            Require(!loot.RollVictory(1, false, 99).Found && loot.Silver == 1, "Level 1 silver even on an item miss");
            loot.RollVictory(2, false, 99, startingAttackers: 2);
            Require(loot.Silver == 3, "Level 2 pays two silver");
            loot.RollVictory(3, false, 99, startingAttackers: 3);
            Require(loot.Silver == 6, "Three initial attackers add one silver per win");
            loot.RollVictory(9, false, 0, startingAttackers: 4);
            Require(loot.Silver == 9, "Four initial attackers earn the same bonus");
            loot.RollVictory(9, false, 0, awardSilver: false, startingAttackers: 4);
            Require(loot.Silver == 9, "Artifact clears earn no victory silver");
            loot.RollVictory(0, true, 99, startingAttackers: 4);
            Require(loot.Silver == 13, "Boss clear pays four silver");
            int vouchers = loot.FightChance;
            var stashes = Enumerable.Range(0, 100).Select(loot.RollChestSilver).ToArray();
            Require(stashes.Count(value => value == 0) == 75 && stashes.Count(value => value == 2) == 13
                && stashes.Count(value => value == 3) == 12 && loot.Silver == 75 && loot.FightChance == vouchers,
                "Random chests award a separate stash on 25 of 100 rolls");

            var bag = new TreasureInventory();
            Require(CampaignLoot.BuyPrice(Treasure.BuddingRod) == 24 && CampaignLoot.SellPrice(Treasure.BuddingRod) == 16,
                "Budding Rod has premium trade values");
            Require(loot.TryBuy(Treasure.BuddingRod, bag) && loot.Silver == 51 &&
                loot.TrySell(Treasure.BuddingRod, bag) && loot.Silver == 67 && bag.Count(Treasure.BuddingRod) == 0,
                "Treasure sale uses the quoted price without a profitable round trip");
            Require(TreasureInventory.Pool.Where(TreasureInventory.IsTreasure).All(item =>
                CampaignLoot.BuyPrice(item) >= 9 && CampaignLoot.SellPrice(item) < CampaignLoot.BuyPrice(item)),
                "Every treasure has a premium price and a lower resale value");
            Require(CampaignLoot.ExcessItemSilver(Treasure.BuddingRod) == 1 &&
                CampaignLoot.SellPrice(Treasure.OilAndWine) == 3, "Merchant resale and duplicate conversion have distinct rates");
            Debug.Log("PASS campaign silver, cache stash odds, and item and treasure prices.");
        }

        public static void ReplaySanctuary()
        {
            void Require(bool ok, string message) { if (!ok) throw new Exception(message); }
            ReplayScholarBackpack();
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
            ReplaySuppliesAndTents();
            ReplayCampaignRewards();
            var inventory = new TreasureInventory();
            for (int i=0;i<5;i++) Require(inventory.TryAdd(Treasure.OilAndWine),"five oils");
            Require(!inventory.TryAdd(Treasure.OilAndWine),"sixth oil");
            Require(inventory.TryAdd(Treasure.DavidSling) && inventory.TryConsume(Treasure.DavidSling) &&
                !inventory.TryAdd(Treasure.DavidSling) && inventory.Count(Treasure.DavidSling)==4,"one sling");
            var storage = new GearStorage { carrying=true, parcel = new GearPiece { rank=2, wear=4 },
                supplies = new[] {new StoredSupply {item=Treasure.BuddingRod,count=1}} };
            Require(!inventory.OwnsArtifact(Treasure.BuddingRod), "retired storage does not block acquiring an artifact");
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
                test.WarriorHealth==test.HeroMaxHealth && inventory.Count(Treasure.OilAndWine)==4,"heal and defend");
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
                        int itemRound=b.RoundNumber;
                        if(!defend && b.WarriorHealth<=max/2 && bag.TryUse(Treasure.OilAndWine,b,run))
                        {
                            if (usedOpening) Require(!b.Gathering && b.LastGather,"healing consumed the Gather opening");
                            else if (b.Gathering) Require(!b.EnemyAction && b.Turn==BattleTurn.ChooseAction,"boss spent its action gathering");
                            else Require(b.EnemyAction && !b.CanUseTreasure(Treasure.OilAndWine,run) ||
                                b.RoundNumber > itemRound && !b.EnemyAction && b.Order.HeroFirst,
                                "healing advances to defense or a new hero-first round");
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
