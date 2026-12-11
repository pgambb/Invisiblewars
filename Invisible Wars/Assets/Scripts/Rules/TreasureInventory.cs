using System;

namespace InvisibleWars
{
    public enum Treasure
    {
        BronzeSerpent, JordanStone, OilAndWine, MannaJar, SmoothStone,
        HealingScroll, HedgeOfProtection, SafePassage, LampOil, TravelersCloak, CampingGear, Camouflage, CakeAndWater, ScribesBookmark, GideonsTrumpet, OliveLeaf, GideonsFleece, ProvisionBasket, AlabasterBox, FishCoin, FigPoultice, BoardManna, WidowOil, WidowMeal, BuddingRod, ElijahMantle, TravelersPrayerCloth,
        HearthCake, ElijahWater, RavensBread, ElishaOil, FiveLoaves, CanaWaterpot, HemToken,
        PrayerCloth, BrassSerpent, PaulHandkerchief, SeamlessCoat, JosephCoat, ElijahGirdle, GoliathSword, PiercingSpear, ScarletCord, MosesRod, DavidSling, JerichoHorn, SamsonJawbone, AaronSerpentRod, JonathanRobe, FishingNet, RunningShoes, FloatingAxe, PaulApron
    }

    public sealed class TreasureInventory
    {
        public static readonly Treasure[] Pool = (Treasure[])Enum.GetValues(typeof(Treasure));
        public const int MaxUnique = 3;
        public const int ExpandedMaxUnique = 5;
        public const int MaxTreasures = 2;
        public bool Expanded { get; private set; }
        internal Treasure? LastConsumed { get; set; }
        public int ItemCapacity => Expanded ? ExpandedMaxUnique : MaxUnique;
        public int ItemCount => UniqueCount - TreasureCount;
        public int TreasureCount => Array.FindAll(Pool, item => IsTreasure(item) && Count(item) > 0).Length;
        public static bool IsTreasure(Treasure item) => item is Treasure.GideonsTrumpet or Treasure.GideonsFleece
            or Treasure.ProvisionBasket or Treasure.AlabasterBox or Treasure.BoardManna or Treasure.WidowOil
            or Treasure.WidowMeal or Treasure.BuddingRod or Treasure.ElijahMantle or Treasure.TravelersPrayerCloth
            or Treasure.PrayerCloth or Treasure.BrassSerpent or Treasure.PaulHandkerchief or Treasure.SeamlessCoat
            or Treasure.JosephCoat or Treasure.ElijahGirdle or Treasure.GoliathSword or Treasure.PiercingSpear
            or Treasure.MosesRod or Treasure.DavidSling or Treasure.JerichoHorn or Treasure.SamsonJawbone or Treasure.AaronSerpentRod or Treasure.JonathanRobe or Treasure.RunningShoes or Treasure.FloatingAxe or Treasure.PaulApron;

        internal bool Expand()
        {
            if (Expanded)
                return false;
            Expanded = true;
            return true;
        }

        private bool HasSlot(Treasure item) =>
            IsTreasure(item) ? TreasureCount < MaxTreasures : ItemCount < ItemCapacity;

        private readonly int[] counts = new int[Pool.Length];

        public int UniqueCount => Array.FindAll(counts, count => count > 0).Length;

        public TreasureInventory Copy()
        {
            var inventory = new TreasureInventory { Expanded = Expanded, LastConsumed = LastConsumed };
            Array.Copy(counts, inventory.counts, counts.Length);
            return inventory;
        }

        public bool TryAdd(Treasure item)
        {
            if (Count(item) >= StackLimit(item) ||
                (Count(item) == 0 && !HasSlot(item)))
                return false;
            counts[(int)item] += Math.Min(StartingCharges(item), StackLimit(item) - Count(item));
            return true;
        }

        internal bool TryRestoreStack(Treasure item, int count)
        {
            if (count <= 0 || count > StackLimit(item) || Count(item) != 0 ||
                !HasSlot(item))
                return false;
            counts[(int)item] = count;
            return true;
        }

        public int Count(Treasure item) => counts[(int)item];

        internal static int StartingCharges(Treasure item) => item switch
        {
            Treasure.HearthCake or Treasure.ElijahWater => 4,
            Treasure.FiveLoaves or Treasure.DavidSling => 5,
            _ => 1
        };

        public static int StackLimit(Treasure item) => item switch
        {
            Treasure.HedgeOfProtection => 4,
            Treasure.SafePassage or Treasure.CampingGear => 1,
            Treasure.HearthCake or Treasure.ElijahWater => 4,
            Treasure.FiveLoaves or Treasure.DavidSling => 5,
            _ => IsTreasure(item) ? 1 : int.MaxValue
        };

        public bool TryReplaceSet(Treasure oldItem, Treasure newItem)
        {
            if (oldItem == newItem || Count(oldItem) == 0 || Count(newItem) != 0 || IsTreasure(oldItem) != IsTreasure(newItem))
                return false;
            counts[(int)oldItem] = 0;
            return TryAdd(newItem);
        }

        public bool TryConsume(Treasure item) => RemoveCopy(item, track: true);

        internal bool RemoveCopy(Treasure item, bool track)
        {
            if (Count(item) == 0)
                return false;
            counts[(int)item]--;
            if (track && Count(item) == 0 && item is not (Treasure.FloatingAxe or Treasure.ProvisionBasket) && IsTreasure(item))
                LastConsumed = item;
            return true;
        }

        public bool TryUse(Treasure item, TriviaBattle battle, BoardRun run = null, int? healingRoll = null)
        {
            if (Count(item) == 0 || !battle.TryUseTreasure(item, run, healingRoll: healingRoll))
                return false;
            return IsTreasure(item) || item == Treasure.TravelersCloak || TryConsume(item);
        }

        public static string Name(Treasure item) => item switch
        {
            Treasure.BronzeSerpent => "Bronze Serpent Token",
            Treasure.JordanStone => "Jordan Memorial Stone",
            Treasure.OilAndWine => "Samaritan’s Oil and Wine",
            Treasure.MannaJar => "Manna Jar",
            Treasure.SmoothStone => "David’s Smooth Stone",
            Treasure.HealingScroll => "Scroll of Healing",
            Treasure.HedgeOfProtection => "Hedge of Protection",
            Treasure.SafePassage => "Safe Passage",
            Treasure.LampOil => "Lamp Oil",
            Treasure.CampingGear => "Camping Gear",
            Treasure.Camouflage => "Camouflage",
            Treasure.CakeAndWater => "Cake and Cruse of Water",
            Treasure.ScribesBookmark => "Scribe’s Bookmark",
            Treasure.GideonsTrumpet => "Gideon’s Trumpet and Pitcher",
            Treasure.OliveLeaf => "Noah’s Olive Leaf",
            Treasure.GideonsFleece => "Gideon’s Fleece",
            Treasure.ProvisionBasket => "Provision Basket",
            Treasure.AlabasterBox => "Alabaster Box",
            Treasure.FishCoin => "The Fish’s Coin",
            Treasure.FigPoultice => "Hezekiah’s Fig Poultice",
            Treasure.BoardManna => "Manna",
            Treasure.WidowOil => "The Widow’s Cruse of Oil",
            Treasure.WidowMeal => "The Widow’s Barrel of Meal",
            Treasure.BuddingRod => "Aaron’s Budding Rod",
            Treasure.ElijahMantle => "Elijah’s Mantle",
            Treasure.HearthCake => "Elijah’s Hearth Cake",
            Treasure.ElijahWater => "Elijah’s Cruse of Water",
            Treasure.RavensBread => "Bread from the Ravens",
            Treasure.ElishaOil => "Elisha’s Pot of Oil",
            Treasure.FiveLoaves => "Five Loaves and Two Fishes",
            Treasure.CanaWaterpot => "Waterpot of Cana",
            Treasure.HemToken => "Hem of His Garment Token",
            Treasure.PrayerCloth => "Prayer Cloth",
            Treasure.BrassSerpent => "The Brass Serpent",
            Treasure.PaulHandkerchief => "Paul’s Handkerchief",
            Treasure.SeamlessCoat => "The Seamless Coat",
            Treasure.JosephCoat => "Joseph’s Coat of Many Colours",
            Treasure.ElijahGirdle => "Elijah’s Girdle",
            Treasure.GoliathSword => "Goliath’s Sword",
            Treasure.PiercingSpear => "The Spear That Pierced Jesus",
            Treasure.ScarletCord => "Rahab’s Scarlet Cord",
            Treasure.TravelersPrayerCloth => "Traveler’s Prayer Cloth",
            Treasure.MosesRod => "Moses’ Rod",
            Treasure.DavidSling => "David’s Sling",
            Treasure.JerichoHorn => "Jericho Ram’s Horn",
            Treasure.SamsonJawbone => "Samson’s Jawbone",
            Treasure.AaronSerpentRod => "Aaron’s Serpent Rod",
            Treasure.JonathanRobe => "Jonathan’s Robe",
            Treasure.FishingNet => "Peter’s Fishing Net",
            Treasure.RunningShoes => "Elijah’s Running Shoes",
            Treasure.FloatingAxe => "The Floating Axe Head",
            Treasure.PaulApron => "Paul’s Work Apron",
            _ => "Traveler’s Cloak"
        };

        public static string Label(Treasure item) => Name(item) + " · " + (item switch
        {
            Treasure.BronzeSerpent => "Cure Poisoned",
            Treasure.JordanStone => "Clear difficulty locks or automatically prevent one trail deception",
            Treasure.OilAndWine => "Recover 3 HP",
            Treasure.MannaJar => "Recover 2 Faith",
            Treasure.SmoothStone => "+2 damage on next correct answer",
            Treasure.HealingScroll => "Answer four questions to heal before moving",
            Treasure.HedgeOfProtection => "Block 1 HP on your next miss",
            Treasure.SafePassage => "Skip one regular encounter",
            Treasure.LampOil => "Add 3 seconds to the next question",
            Treasure.CampingGear => "+1 HP and +1 Faith on one successful rest per landing",
            Treasure.Camouflage => "Keeps patrols still for one rest",
            Treasure.CakeAndWater => "Recover 1d4 HP and 2 Faith before moving",
            Treasure.ScribesBookmark => "Remove one wrong answer from the next battle question",
            Treasure.GideonsTrumpet => "14 Faith · Convert World Fear to Faith · Reusable",
            Treasure.OliveLeaf => "Convert World Fear to Faith",
            Treasure.GideonsFleece => "4 Faith · Freeze patrols for one roll · Reusable",
            Treasure.ProvisionBasket => "Permanently add two normal item slots",
            Treasure.AlabasterBox => "Clear harmful effects and heal 1d6 per effect",
            Treasure.FishCoin => "Skip inn trivia and recover up to 4 HP and 4 Faith",
            Treasure.FigPoultice => "Heal 1 HP for four battle questions",
            Treasure.BoardManna => "10 Faith · Heal per step on this board",
            Treasure.WidowOil => "10 Faith · Recover Faith per step on this board",
            Treasure.WidowMeal => "10 Faith · Heal per step on this board",
            Treasure.BuddingRod => "4 Faith · Heal every four steps",
            Treasure.ElijahMantle => "8 Faith · Prevent incoming board Fear",
            Treasure.TravelersPrayerCloth => "Heal every eight spaces, twice per board",
            Treasure.HearthCake => "Restore 1d4 HP",
            Treasure.ElijahWater => "Restore 1d4 Faith",
            Treasure.RavensBread => "Restore 1d6 HP",
            Treasure.ElishaOil => "Refill Faith",
            Treasure.FiveLoaves => "Restore 1 HP and 1 Faith",
            Treasure.CanaWaterpot => "Restore half of maximum Faith",
            Treasure.HemToken => "Refill HP and Faith",
            Treasure.PrayerCloth => "4 Faith · Remove one chosen harmful status",
            Treasure.BrassSerpent => "4 Faith · Remove one random harmful status",
            Treasure.PaulHandkerchief => "6 Faith · Clear up to two statuses and heal 1d6",
            Treasure.SeamlessCoat => "14 Faith · Gain 10 temporary HP",
            Treasure.JosephCoat => "14 Faith · Negate one damage event; suspend Faith gain until used",
            Treasure.ElijahGirdle => "14 Faith · Add 10 seconds to the next question",
            Treasure.GoliathSword => "10 Faith · Deal 1 damage on the next four questions",
            Treasure.PiercingSpear => "10 Faith · Toggle enemy Fear guard bypass",
            Treasure.ScarletCord => "6 Faith · Arm survival at 1 HP once",
            Treasure.MosesRod => "8 Faith · Remove foes along your next roll",
            Treasure.DavidSling => "14 Faith · Defeat a chosen regular enemy",
            Treasure.JerichoHorn => "10 Faith · Move farther and heal when passing enemies",
            Treasure.SamsonJawbone => "8 Faith on contact · Intercept an enemy and empower a hit",
            Treasure.FishingNet => "Bypass a regular foe and move to the next empty space",
            Treasure.RunningShoes => "8 Faith · Bypass a foe once per board",
            Treasure.FloatingAxe => "8 Faith · Recover the last consumed treasure",
            Treasure.PaulApron => "6 Faith · Prevent the next harmful status when offered",
            Treasure.JonathanRobe => "6 Faith · Toggle status immunity and reserve 6 Faith",
            Treasure.AaronSerpentRod => "6 Faith · Weaken a foe before battle",
            _ => "4 Faith to clear one random harmful status; reusable"
        });
    }
}
