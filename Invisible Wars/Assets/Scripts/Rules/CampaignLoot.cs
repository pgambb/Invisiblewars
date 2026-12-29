using System;
using System.Collections.Generic;

namespace InvisibleWars
{
    [Serializable]
    public struct LootProgress
    {
        public int fightVouchers;
        public int searchVouchers;
        public int silver;

        internal bool IsValid => fightVouchers is >= 0 and < 100 && searchVouchers is >= 0 and < 100 && silver >= 0;
    }

    public enum LootSource { Enemy, Cache, Search }

    public sealed class CampaignLoot
    {
        private readonly HeroOccupation occupation;
        public LootProgress Progress { get; private set; }
        public int Silver => Progress.silver;
        public int FightChance => Math.Min(100, FightBase(occupation) + Progress.fightVouchers);
        public int SearchChance => Math.Min(100, SearchBase(occupation) + Progress.searchVouchers);

        public CampaignLoot(HeroOccupation occupation, LootProgress progress = default)
        {
            this.occupation = occupation;
            Progress = progress;
        }

        internal bool TrySpendSilver(int rent)
        {
            if (rent <= 0 || Silver < rent) return false;
            var progress = Progress;
            progress.silver -= rent;
            Progress = progress;
            return true;
        }

        public static int FightBase(HeroOccupation occupation) => occupation switch
        {
            HeroOccupation.Archaeologist => 20,
            HeroOccupation.BibleScholar => 18,
            HeroOccupation.Minister => 17,
            _ => 15
        };

        public static int SearchBase(HeroOccupation occupation) => occupation switch
        {
            HeroOccupation.Archaeologist => 11,
            HeroOccupation.BibleScholar => 9,
            HeroOccupation.Minister => 7,
            _ => 5
        };

        public static int VictoryPoints(int level) => BoardRun.ProgressionAward(level switch
        {
            1 => 50, 2 => 100, 3 => 175, 4 => 250,
            >= 5 and <= 15 => 250 + (level - 4) * 75,
            _ => throw new ArgumentOutOfRangeException(nameof(level))
        });

        public static int SilverAward(int level, bool boss, int startingAttackers = 0) =>
            boss ? 4 : (level >= 2 ? 2 : 1) + (startingAttackers >= 3 ? 1 : 0);

        public (bool Found, int Chance, int Voucher) RollVictory(int level, bool boss, int roll,
            bool awardSilver = true, int startingAttackers = 0)
        {
            CheckRoll(roll);
            int voucher = boss ? 30 : level switch
            {
                1 => 5, 2 => 9, 3 => 14, 4 => 23,
                >= 5 and <= 15 => Math.Min(35, 23 + (level - 4) * 3),
                _ => throw new ArgumentOutOfRangeException(nameof(level))
            };
            var state = Progress;
            int chance = Math.Min(100, FightChance + voucher);
            bool found = roll < chance;
            state.fightVouchers = found ? 0 : chance - FightBase(occupation);
            if (awardSilver)
                state.silver = (int)Math.Min(int.MaxValue, (long)state.silver + SilverAward(level, boss, startingAttackers));
            Progress = state;
            return (found, chance, voucher);
        }

        // One in four randomly placed chests has extra silver, independent of its item.
        internal int RollChestSilver(int roll)
        {
            CheckRoll(roll);
            int stash = roll < 25 ? 2 + roll % 2 : 0;
            int before = Silver;
            ChangeSilver(stash);
            return Silver - before;
        }

        public (bool Found, int Chance, int Voucher) RollSearch(int voucher, int roll)
        {
            CheckRoll(roll);
            if (voucher is < 1 or > 8)
                throw new ArgumentOutOfRangeException(nameof(voucher));

            var state = Progress;
            int chance = Math.Min(100, SearchChance + voucher);
            bool found = roll < chance;
            state.searchVouchers = found ? 0 : chance - SearchBase(occupation);
            Progress = state;
            return (found, chance, voucher);
        }

        private static void CheckRoll(int roll)
        {
            if (roll is < 0 or >= 100)
                throw new ArgumentOutOfRangeException(nameof(roll));
        }

        public bool TryBuy(Treasure item, TreasureInventory inventory)
        {
            int cost = BuyPrice(item);
            if (Silver < cost || !inventory.CanAddSupply(item))
                return false;
            bool bought = TreasureInventory.IsTreasure(item) || TreasureInventory.IsBackpackUpgrade(item)
                ? inventory.TryAdd(item) : inventory.AcceptStack(item, 1);
            if (!bought) return false;
            ChangeSilver(-cost);
            return true;
        }

        public bool TrySell(Treasure item, TreasureInventory inventory)
        {
            int price = SellPrice(item);
            if (price == 0 || Silver > int.MaxValue - price || !inventory.RemoveCopy(item, track: false))
                return false;
            if (TreasureInventory.IsTreasure(item))
                while (inventory.RemoveCopy(item, track: false)) { }
            ChangeSilver(price);
            return true;
        }

        internal static int GearSalePrice(GearPiece piece)
        {
            int price=1+2*piece.rank+(piece.resistance==ChestResistance.None?0:1);
            return System.Math.Max(1,price-(piece.wear+1)/2);
        }

        internal bool TrySellGear(ref HeroGear gear,int slot,GearPiece expected)
        {
            if(slot<0 || slot>=GearStorage.CarryCapacity || !expected.Valid) return false;
            var storage=gear.Storage;
            if(storage.At(slot) is not GearPiece current || !current.Equals(expected))return false;
            int price=GearSalePrice(current);
            if(Silver>int.MaxValue-price)return false;
            storage.Put(slot,null);
            gear=gear.WithStorage(storage);
            ChangeSilver(price);
            return true;
        }

        internal void ChangeSilver(int amount)
        {
            var state = Progress;
            state.silver = (int)Math.Min(int.MaxValue, (long)state.silver + amount);
            Progress = state;
        }

        public static int BuyPrice(Treasure item) => item switch
        {
            // One-time supplies are priced per serving. Reusable or board-long effects
            // are worth several uses of the equivalent common supplies.
            Treasure.Fieldstone => 0,
            Treasure.BuddingRod or Treasure.FloatingAxe => 24,
            Treasure.ProvisionBasket or Treasure.BoardManna or Treasure.WidowOil or Treasure.WidowMeal
                or Treasure.JonathanRobe => 18,
            Treasure.GideonsTrumpet or Treasure.ElijahMantle or Treasure.PaulHandkerchief
                or Treasure.TravelersPrayerCloth or Treasure.MosesRod or Treasure.DavidSling => 15,
            Treasure.GideonsFleece or Treasure.AlabasterBox or Treasure.PrayerCloth or Treasure.BrassSerpent
                or Treasure.SeamlessCoat or Treasure.JosephCoat or Treasure.ElijahGirdle or Treasure.JerichoHorn
                or Treasure.RunningShoes or Treasure.PaulApron => 12,
            Treasure.GoliathSword or Treasure.PiercingSpear or Treasure.SamsonJawbone or Treasure.AaronSerpentRod
                or Treasure.HemToken => 9,
            Treasure.ElishaOil => 8,
            Treasure.CanaWaterpot or Treasure.ScarletCord => 6,
            Treasure.HearthCake or Treasure.ElijahWater or Treasure.RavensBread or Treasure.HolyOil => 5,
            Treasure.FigPoultice => 4,
            Treasure.RepairKit => 5,
            Treasure.SafePassage => 9,
            Treasure.Bread => 2,
            Treasure.WaterCruse or Treasure.LentilPottage => 3,
            Treasure.PilgrimsSalve => 4,
            Treasure.CampingGear or Treasure.TravelersCloak => 8,
            Treasure.MediumCampingGear => 12,
            Treasure.LargeCampingGear => 16,
            Treasure.SmallBackpack => 8,
            Treasure.MediumBackpack => 14,
            Treasure.LargeBackpack => 22,
            Treasure.OilAndWine or Treasure.HealingScroll or Treasure.CakeAndWater => 4,
            _ => 3
        };

        public static int SellPrice(Treasure item) => (2 * BuyPrice(item) + 1) / 3;

        // Keep duplicate drops and migration of old excess inventory at their historical values.
        internal static int ExcessItemSilver(Treasure item) => item switch
        {
            Treasure.Fieldstone => 0,
            Treasure.RepairKit or Treasure.PilgrimsSalve or Treasure.OilAndWine
                or Treasure.HealingScroll or Treasure.CakeAndWater => 2,
            Treasure.SafePassage or Treasure.CampingGear or Treasure.TravelersCloak or Treasure.SmallBackpack => 4,
            Treasure.MediumCampingGear => 6,
            Treasure.MediumBackpack => 7,
            Treasure.LargeCampingGear => 8,
            Treasure.LargeBackpack => 11,
            _ => 1
        };

        internal static List<Treasure> SanctuaryStock(int seed, BoardChapter chapter = BoardChapter.Genesis) =>
            MerchantStock(seed, chapter);

        public static List<Treasure> MerchantStock(int seed, BoardChapter chapter = BoardChapter.Genesis)
        {
            var stock = new List<Treasure>
            {
                Treasure.Bread, Treasure.Bread, Treasure.Bread,
                Treasure.OilAndWine, Treasure.OilAndWine,
                Treasure.RepairKit, Treasure.RepairKit,
                Treasure.Remedy, Treasure.Remedy,
                Treasure.CampingGear
            };
            if (chapter >= BoardChapter.Abraham)
            {
                stock.Add(Treasure.WaterCruse);
                stock.Add(Treasure.WaterCruse);
            }
            if (chapter >= BoardChapter.Jacob)
            {
                stock.Add(Treasure.LentilPottage);
                stock.Add(Treasure.LentilPottage);
                stock.Add(Treasure.PilgrimsSalve);
            }
            if (chapter >= BoardChapter.Moses) stock.Add(Treasure.MediumCampingGear);
            // Rotate mundane supplies. Named relics and divine provisions remain discoveries.
            stock.Add(chapter >= BoardChapter.Abraham && new Random(seed).Next(2) == 0
                ? Treasure.TravelersCloak : Treasure.LampOil);
            AddBackpacks(stock, chapter);
            return stock;
        }

        private static void AddBackpacks(List<Treasure> stock, BoardChapter chapter)
        {
            stock.Add(Treasure.SmallBackpack);
            if (chapter >= BoardChapter.Jacob) stock.Add(Treasure.MediumBackpack);
            if (chapter > BoardChapter.Wilderness) stock.Add(Treasure.LargeBackpack);
        }

        // One row per Treasure enum value, in enum order. Each column totals 100.
        private static readonly (int Enemy, int Cache, int Search)[] Weights =
        {
            (0, 8, 5), (0, 8, 5), (10, 9, 13), (10, 8, 11), (8, 7, 8),
            (16, 8, 13), (14, 8, 11), (4, 6, 3), (8, 8, 7), (4, 8, 3),
            (0, 9, 4), (12, 4, 6), (8, 5, 6), (6, 4, 5)
        };

        private static readonly Treasure[] UtilityDrops =
        {
            Treasure.GideonsTrumpet, Treasure.OliveLeaf, Treasure.GideonsFleece, Treasure.ProvisionBasket,
            Treasure.AlabasterBox, Treasure.FishCoin, Treasure.FigPoultice, Treasure.BoardManna,
            Treasure.WidowOil, Treasure.WidowMeal, Treasure.BuddingRod, Treasure.ElijahMantle,
            Treasure.TravelersPrayerCloth,
            Treasure.HearthCake, Treasure.ElijahWater, Treasure.RavensBread, Treasure.ElishaOil,
            Treasure.FiveLoaves, Treasure.CanaWaterpot, Treasure.HemToken,
            Treasure.PrayerCloth, Treasure.BrassSerpent, Treasure.PaulHandkerchief, Treasure.SeamlessCoat,
            Treasure.JosephCoat, Treasure.ElijahGirdle, Treasure.GoliathSword, Treasure.PiercingSpear,
            Treasure.MosesRod, Treasure.DavidSling, Treasure.JerichoHorn, Treasure.SamsonJawbone, Treasure.AaronSerpentRod,
            Treasure.JonathanRobe, Treasure.ScarletCord, Treasure.FishingNet, Treasure.RunningShoes, Treasure.FloatingAxe, Treasure.PaulApron
        };

        private static readonly Treasure[] CommonEnemyDrops =
        {
            Treasure.OilAndWine, Treasure.MannaJar, Treasure.SmoothStone, Treasure.HealingScroll,
            Treasure.HedgeOfProtection, Treasure.LampOil, Treasure.Camouflage, Treasure.CakeAndWater,
            Treasure.ScribesBookmark, Treasure.RavensBread, Treasure.ElijahWater, Treasure.HearthCake, Treasure.HolyOil
        };

        private static readonly Treasure[] UncommonEnemyDrops =
        {
            Treasure.GideonsFleece, Treasure.OliveLeaf, Treasure.FishCoin, Treasure.FigPoultice,
            Treasure.FiveLoaves, Treasure.ElishaOil, Treasure.CanaWaterpot, Treasure.PrayerCloth,
            Treasure.BrassSerpent, Treasure.PaulHandkerchief, Treasure.FishingNet, Treasure.ScarletCord,
            Treasure.ElijahMantle, Treasure.TravelersPrayerCloth, Treasure.BuddingRod
        };

        private static readonly Treasure[] RareEnemyDrops =
        {
            Treasure.SafePassage, Treasure.TravelersCloak, Treasure.CampingGear, Treasure.GideonsTrumpet,
            Treasure.ProvisionBasket, Treasure.AlabasterBox, Treasure.BoardManna, Treasure.WidowOil,
            Treasure.WidowMeal, Treasure.HemToken, Treasure.SeamlessCoat, Treasure.JosephCoat,
            Treasure.ElijahGirdle, Treasure.GoliathSword, Treasure.PiercingSpear, Treasure.MosesRod,
            Treasure.DavidSling, Treasure.JerichoHorn, Treasure.SamsonJawbone, Treasure.AaronSerpentRod,
            Treasure.JonathanRobe, Treasure.RunningShoes, Treasure.FloatingAxe, Treasure.PaulApron
        };

        internal static int DropRarity(Treasure item) =>
            Array.IndexOf(CommonEnemyDrops, item) >= 0 ? 0 :
            Array.IndexOf(UncommonEnemyDrops, item) >= 0 ? 1 :
            Array.IndexOf(RareEnemyDrops, item) >= 0 ? 2 : -1;

        public static Treasure DrawRegularEnemy(BoardChapter chapter, int level, int rarityRoll, int itemRoll) =>
            DrawRegularEnemy(chapter, level, rarityRoll, itemRoll, null);

        internal static Treasure DrawRegularEnemy(BoardChapter chapter, int level, int rarityRoll, int itemRoll, TreasureInventory inventory)
        {
            CheckRoll(rarityRoll);
            CheckRoll(itemRoll);
            var (common, rare) = (level - BoardEncounters.TypicalLevel(chapter)) switch
            {
                < 0 => (80, 2), 0 => (70, 5), 1 => (60, 9), _ => (50, 14)
            };
            // Use a portion of existing rare drops, without another loot roll.
            if (inventory != null && rarityRoll >= 100 - rare)
            {
                if (itemRoll < 2 && chapter >= BoardChapter.Moses && inventory.CanAddSupply(Treasure.LargeBackpack))
                    return Treasure.LargeBackpack;
                if (itemRoll < 7 && chapter >= BoardChapter.Abraham && inventory.CanAddSupply(Treasure.MediumBackpack))
                    return Treasure.MediumBackpack;
                if (itemRoll < 15 && inventory.CanAddSupply(Treasure.SmallBackpack))
                    return Treasure.SmallBackpack;
                if (itemRoll is >= 15 and < 19 && chapter >= BoardChapter.Joseph &&
                    inventory.Count(Treasure.MediumCampingGear) == 0 && inventory.CanAddSupply(Treasure.MediumCampingGear))
                    return Treasure.MediumCampingGear;
            }
            var pool = rarityRoll < common ? CommonEnemyDrops
                : rarityRoll >= 100 - rare ? RareEnemyDrops : UncommonEnemyDrops;
            return pool[itemRoll * pool.Length / 100];
        }

        public static Treasure Draw(LootSource source, int roll, int utilityRoll = -1)
        {
            CheckRoll(roll);
            int utilityChance = source == LootSource.Cache ? 20 : 13;
            if (utilityRoll >= 0 && utilityRoll < utilityChance)
                return UtilityDrops[roll * UtilityDrops.Length / 100];
            for (int i = 0; i < Weights.Length; i++)
            {
                var weights = Weights[i];
                roll -= source switch
                {
                    LootSource.Enemy => weights.Enemy,
                    LootSource.Cache => weights.Cache,
                    LootSource.Search => weights.Search,
                    _ => throw new ArgumentOutOfRangeException(nameof(source))
                };
                if (roll < 0)
                    return (Treasure)i;
            }
            throw new InvalidOperationException("Loot weights must cover all 100 roll values.");
        }
    }
}
