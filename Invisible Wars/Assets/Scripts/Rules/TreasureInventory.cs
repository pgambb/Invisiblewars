using System;

namespace InvisibleWars
{
    public enum Treasure
    {
        BronzeSerpent, JordanStone, OilAndWine, MannaJar, SmoothStone,
        HealingScroll, HedgeOfProtection, SafePassage, LampOil, TravelersCloak
    }

    public sealed class TreasureInventory
    {
        public static readonly Treasure[] Pool = (Treasure[])Enum.GetValues(typeof(Treasure));
        public static readonly Treasure[] MobDrops =
        {
            Treasure.HealingScroll, Treasure.HealingScroll,
            Treasure.HedgeOfProtection, Treasure.HedgeOfProtection,
            Treasure.SafePassage, Treasure.LampOil, Treasure.MannaJar, Treasure.SmoothStone, Treasure.TravelersCloak
        };
        public const int MaxUnique = 3;
        public const int MobDropChance = 40;
        private readonly int[] counts = new int[Pool.Length];

        public int UniqueCount => Array.FindAll(counts, count => count > 0).Length;

        public TreasureInventory Copy()
        {
            var inventory = new TreasureInventory();
            Array.Copy(counts, inventory.counts, counts.Length);
            return inventory;
        }

        public bool TryAdd(Treasure item)
        {
            if (Count(item) >= StackLimit(item) ||
                (Count(item) == 0 && UniqueCount >= MaxUnique))
                return false;
            counts[(int)item]++;
            return true;
        }

        internal bool TryRestoreStack(Treasure item, int count)
        {
            if (count <= 0 || count > StackLimit(item) || Count(item) != 0 ||
                UniqueCount >= MaxUnique)
                return false;
            counts[(int)item] = count;
            return true;
        }

        public int Count(Treasure item) => counts[(int)item];

        public static int StackLimit(Treasure item) => item switch
        {
            Treasure.HedgeOfProtection => 4,
            Treasure.SafePassage => 1,
            _ => int.MaxValue
        };

        public bool TryReplaceSet(Treasure oldItem, Treasure newItem)
        {
            if (oldItem == newItem || Count(oldItem) == 0 || Count(newItem) != 0)
                return false;
            counts[(int)oldItem] = 0;
            return TryAdd(newItem);
        }

        public bool TryConsume(Treasure item)
        {
            if (Count(item) == 0)
                return false;
            counts[(int)item]--;
            return true;
        }

        public bool TryUse(Treasure item, TriviaBattle battle)
        {
            if (Count(item) == 0 || !battle.TryUseTreasure(item))
                return false;
            return TryConsume(item);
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
            _ => "Douse Burning or prevent the next Fear-driven poison, flame, or difficulty lock"
        });
    }
}
