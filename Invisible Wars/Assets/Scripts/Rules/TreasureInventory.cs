using System;

namespace InvisibleWars
{
    public enum Treasure
    {
        BronzeSerpent, JordanStone, OilAndWine, MannaJar, SmoothStone,
        HealingScroll, HedgeOfProtection, SafePassage, LampOil, TravelersCloak, CampingGear, Camouflage, CakeAndWater, ScribesBookmark, GideonsTrumpet, OliveLeaf, GideonsFleece, ProvisionBasket, AlabasterBox, FishCoin, FigPoultice, BoardManna, WidowOil, WidowMeal, BuddingRod, ElijahMantle, TravelersPrayerCloth,
        HearthCake, ElijahWater, RavensBread, ElishaOil, FiveLoaves, CanaWaterpot, HemToken,
        PrayerCloth, BrassSerpent, PaulHandkerchief, SeamlessCoat, JosephCoat, ElijahGirdle, GoliathSword, PiercingSpear, ScarletCord, MosesRod, DavidSling, JerichoHorn, SamsonJawbone, AaronSerpentRod, JonathanRobe, FishingNet, RunningShoes, FloatingAxe, PaulApron, HolyOil, Fieldstone, RepairKit, Remedy, PilgrimsSalve,
        MediumCampingGear, LargeCampingGear,
        SmallBackpack, MediumBackpack, LargeBackpack,
        Bread, WaterCruse, LentilPottage
    }

    internal enum BackpackTier { None, Small, Medium, Large }

    public sealed class TreasureInventory
    {
        public static readonly Treasure[] Pool = (Treasure[])Enum.GetValues(typeof(Treasure));
        public const int MaxUnique = 3;
        public const int ExpandedMaxUnique = 5;
        public const int MaxTreasures = 2;
        internal const int ScholarBackpackTreasureSlots = 1;
        public bool Expanded { get; private set; }
        internal Treasure? LastConsumed { get; set; }
        private int level = 1;
        private HeroOccupation owner;
        private BackpackTier acquiredBackpack;
        internal Treasure? ActiveTent { get; private set; }
        internal BackpackTier Backpack => owner == HeroOccupation.BibleScholar && acquiredBackpack == BackpackTier.None
            ? BackpackTier.Small : acquiredBackpack;
        public bool HasBackpack => Backpack != BackpackTier.None;
        internal int BackpackItemSlots => ExtraBackpackSlots(Backpack);
        internal int BackpackTreasureSlots => owner == HeroOccupation.BibleScholar ? ScholarBackpackTreasureSlots : 0;
        private readonly bool[] packed = new bool[Pool.Length];
        public int PouchItems => (Expanded ? ExpandedMaxUnique : MaxUnique) + (level >= 4 ? 1 : 0);
        public int PouchTreasures => MaxTreasures + (level >= 6 ? 1 : 0);
        public int ItemCapacity => PouchItems + BackpackItemSlots;
        public int TreasureCapacity => PouchTreasures + BackpackTreasureSlots;
        internal int MaximumSavedStacks => ItemCapacity + TreasureCapacity + (owner == HeroOccupation.Archaeologist ? 1 : 0);
        public bool InBackpack(Treasure item) => Count(item) > 0 && packed[(int)item];
        public void Configure(int heroLevel, HeroOccupation hero)
        {
            level = heroLevel;
            owner = hero;
        }

        internal static BackpackTier BackpackUpgrade(Treasure item) => item switch
        {
            Treasure.SmallBackpack => BackpackTier.Small,
            Treasure.MediumBackpack => BackpackTier.Medium,
            Treasure.LargeBackpack => BackpackTier.Large,
            _ => BackpackTier.None
        };

        internal static int ExtraBackpackSlots(BackpackTier tier) => (int)tier * 2;
        internal static bool IsBackpackUpgrade(Treasure item) => BackpackUpgrade(item) != BackpackTier.None;
        internal static string BackpackName(BackpackTier tier) => tier switch
        {
            BackpackTier.Small => "Small backpack",
            BackpackTier.Medium => "Medium backpack",
            BackpackTier.Large => "Large backpack",
            _ => "No backpack"
        };

        internal bool RestoreBackpack(BackpackTier tier)
        {
            if (tier is < BackpackTier.None or > BackpackTier.Large) return false;
            acquiredBackpack = tier;
            return true;
        }

        private bool Room(Treasure item, bool backpack)
        {
            bool rare = IsTreasure(item);
            int capacity = backpack
                ? (rare ? BackpackTreasureSlots : BackpackItemSlots)
                : (rare ? PouchTreasures : PouchItems);
            return Array.FindAll(Pool, x => x != Treasure.Fieldstone && Count(x) > 0 && InBackpack(x) == backpack && IsTreasure(x) == rare).Length < capacity;
        }
        internal bool MoveStack(Treasure item, Treasure? swap = null)
        {
            if (!HasBackpack || item == Treasure.Fieldstone || Count(item) == 0) return false;
            bool toPack = !InBackpack(item);
            if (swap.HasValue)
            {
                var other = swap.Value;
                if (other == Treasure.Fieldstone || Count(other) == 0 || IsTreasure(other) != IsTreasure(item) || InBackpack(other) != toPack) return false;
                packed[(int)other] = !toPack;
            }
            else if (!Room(item,toPack)) return false;
            packed[(int)item] = toPack;
            return true;
        }
        internal int ResurrectionChance(SpiritGift gift) =>
            25 + 10 * TreasureCount + 2 * Math.Min(ItemCount, PouchItems) + (gift == SpiritGift.GiftOfHealing ? 20 : 0);

        internal void LoseInventory()
        {
            Array.Clear(counts,0,counts.Length);
            Array.Clear(packed,0,packed.Length);
            LastConsumed = null;
            ActiveTent = null;
        }
        public int ItemCount => UniqueCount - TreasureCount - (Count(Treasure.Fieldstone) > 0 ? 1 : 0);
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
            IsTreasure(item) ? TreasureCount < TreasureCapacity : ItemCount < ItemCapacity;

        private readonly int[] counts = new int[Pool.Length];

        public int UniqueCount => Array.FindAll(counts, count => count > 0).Length;

        public TreasureInventory Copy()
        {
            var inventory = new TreasureInventory { Expanded = Expanded, LastConsumed = LastConsumed, ActiveTent = ActiveTent };
            inventory.level = level;
            inventory.owner = owner;
            inventory.acquiredBackpack = acquiredBackpack;
            Array.Copy(packed, inventory.packed, packed.Length);
            Array.Copy(counts, inventory.counts, counts.Length);
            return inventory;
        }

        internal static int ProvisionPercent(int roll) => roll is >= 1 and <= 4
            ? 10 + 5 * roll : throw new ArgumentOutOfRangeException(nameof(roll));

        // Round once, halves up, so even a one-point Faith pool can benefit.
        internal static int ProvisionRecovery(int maximum, int roll) =>
            maximum <= 0 ? 0 : Math.Max(1, (maximum * ProvisionPercent(roll) + 50) / 100);

        internal static int RecoveryDie(Treasure item) => item switch
        {
            Treasure.HearthCake or Treasure.ElijahWater or Treasure.CakeAndWater => 4,
            Treasure.RavensBread => 6,
            _ => 0
        };

        internal static bool BattleRecoverySupply(Treasure item) =>
            item is Treasure.Bread or Treasure.WaterCruse or Treasure.OilAndWine or Treasure.MannaJar
                or Treasure.HearthCake or Treasure.ElijahWater or Treasure.CakeAndWater or Treasure.RavensBread
                or Treasure.FiveLoaves or Treasure.FigPoultice;

        internal static (int HP, int Faith) SupplyRecovery(Treasure item, int hp, int faith, int roll = 1)
        {
            static int Percent(int maximum, int rate) => (maximum * rate + 50) / 100;
            return item switch
            {
                Treasure.Bread => (1 + Percent(hp, 10), 0),
                Treasure.OilAndWine => (2 + Percent(hp, 15), 0),
                Treasure.WaterCruse => (0, 1 + Math.Min(7, Percent(faith, 15))),
                Treasure.LentilPottage => (2 + Percent(hp, 10), 1),
                Treasure.MannaJar => (0, 1 + Math.Min(4, Percent(faith, 10))),
                Treasure.FigPoultice => (2 + Percent(hp, 12), 0),
                Treasure.HearthCake => (ProvisionRecovery(hp, roll), 0),
                Treasure.ElijahWater => (0, ProvisionRecovery(faith, roll)),
                Treasure.RavensBread => (roll + Percent(hp, 8), 0),
                Treasure.CakeAndWater => (roll + Percent(hp, 10), 2 + Percent(faith, 5)),
                Treasure.FiveLoaves => (1 + Percent(hp, 6), 1 + Percent(faith, 6)),
                Treasure.HemToken => (hp, faith),
                Treasure.CanaWaterpot => (0, (faith + 1) / 2),
                _ => (0, 0)
            };
        }

        internal void GrantGenesisSupplies()
        {
            foreach (var item in new[] { Treasure.HearthCake, Treasure.ElijahWater })
                TryRestoreStack(item, 3);
        }

        internal static int CampPercent(Treasure item) => item switch
        {
            Treasure.CampingGear=>25, Treasure.MediumCampingGear=>50, Treasure.LargeCampingGear=>85, _=>0
        };

        internal bool SelectTent(Treasure? tent)
        {
            if (tent.HasValue && (CampPercent(tent.Value) == 0 || Count(tent.Value) == 0)) return false;
            ActiveTent = tent;
            return true;
        }

        internal static int CampRecovery(Treasure? tent,int maximum,int elapsed=8,int hours=8)
        {
            int percent=tent.HasValue ? CampPercent(tent.Value) : 0;
            int amount=percent==0 ? 1 : Math.Max(1,(maximum*percent+50)/100);
            return Math.Min(maximum,amount)*elapsed/hours;
        }

        internal bool CanAddSupply(Treasure item)
        {
            var upgrade = BackpackUpgrade(item);
            if (upgrade != BackpackTier.None) return upgrade > Backpack;
            return item != Treasure.Fieldstone && (!IsTreasure(item) || Count(item) == 0)
                && Count(item) < StackLimit(item) && (Count(item) > 0 || HasSlot(item));
        }

        public bool TryAdd(Treasure item)
        {
            if (item == Treasure.Fieldstone)
            {
                if (owner != HeroOccupation.Archaeologist || Count(item) >= StackLimit(item)) return false;
                counts[(int)item]++;
                return true;
            }
            if (!CanAddSupply(item))
                return false;
            var upgrade = BackpackUpgrade(item);
            if (upgrade != BackpackTier.None)
            {
                acquiredBackpack = upgrade;
                return true;
            }
            if (Count(item) == 0) packed[(int)item] = !Room(item,false);
            counts[(int)item] += Math.Min(StartingCharges(item), StackLimit(item) - Count(item));
            return true;
        }

        internal bool CanMakeOil(Treasure ingredient) =>
            ingredient is (Treasure.WidowOil or Treasure.CanaWaterpot) && Count(ingredient) > 0 &&
            Count(Treasure.HolyOil) < StackLimit(Treasure.HolyOil) &&
            (Count(Treasure.HolyOil) > 0 || HasSlot(Treasure.HolyOil) ||
             ingredient == Treasure.CanaWaterpot && Count(ingredient) == 1);

        internal bool MakeOil(Treasure ingredient)
        {
            if (!CanMakeOil(ingredient)) return false;
            TryConsume(ingredient);
            return TryAdd(Treasure.HolyOil);
        }

        internal bool TryRestoreStack(Treasure item, int count, bool? backpack = null)
        {
            if (IsBackpackUpgrade(item)) return false;
            if (item == Treasure.Fieldstone)
            {
                if (owner != HeroOccupation.Archaeologist || backpack == true || Count(item) != 0 ||
                    count < 1 || count > StackLimit(item)) return false;
                counts[(int)item] = count;
                return true;
            }
            if (count <= 0 || count > StackLimit(item) || Count(item) != 0 ||
                !HasSlot(item))
                return false;
            bool toPack = backpack ?? !Room(item,false);
            if (!Room(item,toPack)) return false;
            packed[(int)item] = toPack;
            counts[(int)item] = count;
            return true;
        }

        internal int RemoveStack(Treasure item)
        {
            int count = Count(item);
            counts[(int)item] = 0;
            packed[(int)item] = false;
            if (ActiveTent == item) ActiveTent = null;
            return count;
        }

        internal bool AcceptStack(Treasure item, int count)
        {
            if (Count(item) == 0) return TryRestoreStack(item, count);
            if (IsTreasure(item) || count < 1 || count > StackLimit(item) - Count(item)) return false;
            counts[(int)item] += count;
            return true;
        }

        public int Count(Treasure item) => counts[(int)item];

        internal static int StartingCharges(Treasure item) => item switch
        {
            Treasure.HearthCake or Treasure.ElijahWater => 4,
            Treasure.FiveLoaves or Treasure.DavidSling => 5,
            _ => 1
        };

        // A sling is one artifact. Its count represents remaining shots.
        public static int StackLimit(Treasure item) => IsTreasure(item) || IsBackpackUpgrade(item) ? StartingCharges(item) : 5;

        internal bool OwnsArtifact(Treasure item) => IsTreasure(item) && Count(item) > 0;

        public bool TryReplaceSet(Treasure oldItem, Treasure newItem)
        {
            if (oldItem == Treasure.Fieldstone || newItem == Treasure.Fieldstone || IsBackpackUpgrade(newItem) || oldItem == newItem || Count(oldItem) == 0 || Count(newItem) != 0 || IsTreasure(oldItem) != IsTreasure(newItem))
                return false;
            bool backpack = InBackpack(oldItem);
            int count = counts[(int)oldItem];
            counts[(int)oldItem] = 0;
            if (!TryRestoreStack(newItem, StartingCharges(newItem), backpack))
            {
                counts[(int)oldItem] = count;
                return false;
            }
            packed[(int)oldItem] = false;
            if (ActiveTent == oldItem) ActiveTent = null;
            return true;
        }

        public bool TryConsume(Treasure item) => RemoveCopy(item, track: true);

        internal bool RemoveCopy(Treasure item, bool track)
        {
            if (Count(item) == 0)
                return false;
            counts[(int)item]--;
            if (ActiveTent == item && Count(item) == 0) ActiveTent = null;
            if (track && Count(item) == 0 && item is not (Treasure.FloatingAxe or Treasure.ProvisionBasket) && IsTreasure(item))
                LastConsumed = item;
            return true;
        }

        public bool TryUse(Treasure item, TriviaBattle battle, BoardRun run = null, int? healingRoll = null)
        {
            if (Count(item) == 0 || !battle.TryUseTreasure(item, run, healingRoll: healingRoll))
                return false;
            return item==Treasure.PiercingSpear ? TryConsume(item) : IsTreasure(item) || item is Treasure.ScribesBookmark or Treasure.TravelersCloak || TryConsume(item);
        }

        public static string Quantity(Treasure item, int count) =>
            item == Treasure.DavidSling ? $"{count} shots" : $"x{count}";

        public static string Name(Treasure item) => item switch
        {
            Treasure.SmallBackpack or Treasure.MediumBackpack or Treasure.LargeBackpack => BackpackName(BackpackUpgrade(item)),
            Treasure.RepairKit => "Armor Repair Kit",
            Treasure.Remedy => "Healing Herbs",
            Treasure.PilgrimsSalve => "Balm of Gilead",
            Treasure.Fieldstone => "Fieldstone",
            Treasure.HolyOil => "Holy Oil",
            Treasure.BronzeSerpent => "Bronze Serpent Token",
            Treasure.JordanStone => "Jordan Memorial Stone",
            Treasure.OilAndWine => "Samaritan’s Oil and Wine",
            Treasure.MannaJar => "Pot of Manna",
            Treasure.Bread => "Bread",
            Treasure.WaterCruse => "Cruse of Water",
            Treasure.LentilPottage => "Lentil Pottage",
            Treasure.SmoothStone => "David’s Smooth Stone",
            Treasure.HealingScroll => "Scroll of Healing",
            Treasure.HedgeOfProtection => "Hedge of Protection",
            Treasure.SafePassage => "Safe Passage",
            Treasure.LampOil => "Lamp Oil",
            Treasure.CampingGear => "Camping Gear",
            Treasure.MediumCampingGear => "Medium Camping Gear",
            Treasure.LargeCampingGear => "Large Camping Gear",
            Treasure.Camouflage => "Camouflage",
            Treasure.CakeAndWater => "Cake and Cruse of Water",
            Treasure.ScribesBookmark => "Scribe’s Bookmark",
            Treasure.GideonsTrumpet => "Gideon’s Trumpet and Pitcher",
            Treasure.OliveLeaf => "Noah’s Olive Leaf",
            Treasure.GideonsFleece => "Gideon’s Fleece",
            Treasure.ProvisionBasket => "Provision Basket",
            Treasure.AlabasterBox => "Alabaster Box",
            Treasure.FishCoin => "The Fish’s Coin",
            Treasure.FigPoultice => "Lump of Figs",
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

        public static string Label(Treasure item) => Name(item) + " · " + Description(item);

        public static string UseLocation(Treasure item) => item switch
        {
            Treasure.SmallBackpack or Treasure.MediumBackpack or Treasure.LargeBackpack => "Equipped on acquisition",
            Treasure.RepairKit => "Map or battle",
            Treasure.Remedy => "Battle only",
            _ when BattleRecoverySupply(item) => "Map or battle",
            Treasure.HedgeOfProtection or Treasure.SmoothStone or Treasure.JordanStone or Treasure.TravelersCloak => "Map or battle",
            Treasure.PrayerCloth or Treasure.BrassSerpent or Treasure.PaulHandkerchief => "Battle only",
            Treasure.SafePassage or Treasure.AaronSerpentRod or Treasure.FishingNet or Treasure.RunningShoes => "Before battle",
            Treasure.CampingGear or Treasure.MediumCampingGear or Treasure.LargeCampingGear or Treasure.Camouflage => "During a map rest",
            Treasure.FishCoin => "Inn only",
            Treasure.Fieldstone or Treasure.HolyOil or Treasure.ElishaOil or Treasure.BronzeSerpent
                or Treasure.LampOil or Treasure.ScribesBookmark
                or Treasure.SeamlessCoat or Treasure.JosephCoat or Treasure.ElijahGirdle or Treasure.GoliathSword
                or Treasure.PiercingSpear or Treasure.ScarletCord or Treasure.PaulApron => "Battle only",
            _ => "Map only"
        };

        public static string Description(Treasure item) => item switch
        {
            Treasure.SmallBackpack or Treasure.MediumBackpack or Treasure.LargeBackpack =>
                $"Adds {ExtraBackpackSlots(BackpackUpgrade(item))} regular item slots while equipped. Replaces a smaller pack and keeps its contents.",
            Treasure.RepairKit => "Restore 6–12 Armor HP based on maximum durability. Emergency repair in battle restores half, rounded up, and spends your attack.",
            Treasure.PilgrimsSalve => "Removes one harmful map condition. Use on the map.",
            Treasure.Remedy => "Choose one harmful encounter effect to clear for this fight.",
            Treasure.Fieldstone => "Ammunition for Improvised Weapon. Carry up to five outside pouch capacity.",
            Treasure.BronzeSerpent => "Cure Poisoned",
            Treasure.JordanStone => "Clear difficulty locks, Pitch or Cold; shelter from the environment for 2 questions, or prevent one trail deception",
            Treasure.Bread => "Recover 1 HP plus 10% of maximum HP.",
            Treasure.WaterCruse => "Recover 1 Faith plus 15% of available maximum Faith, up to 8.",
            Treasure.LentilPottage => "On the map, recover 2 HP plus 10% of maximum HP and 1 Faith.",
            Treasure.OilAndWine => "Recover 2 HP plus 15% of maximum HP.",
            Treasure.MannaJar => "Recover 1 Faith plus 10% of available maximum Faith, up to 5.",
            Treasure.SmoothStone => "Use in combat for +2 damage on the next correct answer, or spend at an empty rest space to build an altar",
            Treasure.HealingScroll => "Before moving, answer one question at each difficulty. Each correct answer restores 1 HP",
            Treasure.HedgeOfProtection => "Encounter: block 1 damage on your next miss. Map: after a failed patrol-trap question, choose Hedge on the damage prompt to spend one copy and block 1 damage. Once per trap.",
            Treasure.SafePassage => "Skip one regular encounter",
            Treasure.LampOil => "Add 3 seconds before or during a question",
            Treasure.CampingGear or Treasure.MediumCampingGear or Treasure.LargeCampingGear =>
                $"Restores {CampPercent(item)}% of maximum HP and Faith in an 8-hour rest. Reusable once per landing. Patrols can interrupt.",
            Treasure.Camouflage => "Keeps patrols still for one rest",
            Treasure.CakeAndWater => "Recover 1d4 HP plus 10% of maximum HP, and 2 Faith plus 5% of available maximum Faith.",
            Treasure.ScribesBookmark => "Remove one wrong answer from the next battle question",
            Treasure.GideonsTrumpet => "14 Faith · Roll 1d6 and add your hero level. Convert up to that much World Fear into Faith. Reusable",
            Treasure.OliveLeaf => "Roll 1d6 and add your hero level. Convert up to that much World Fear into Faith",
            Treasure.GideonsFleece => "4 Faith · Freeze patrols for one roll · Reusable",
            Treasure.ProvisionBasket => "Permanently add two normal item slots",
            Treasure.AlabasterBox => "Clear harmful effects and heal 1d6 per effect",
            Treasure.FishCoin => "Skip inn trivia and recover up to 4 HP and 4 Faith",
            Treasure.FigPoultice => "Recover 2 HP plus 12% of maximum HP. On the map it heals immediately. In battle it heals across up to four questions, with the remainder on victory.",
            Treasure.BoardManna => "10 Faith · Heal per step on this board",
            Treasure.WidowOil => "10 Faith · Recover Faith per step on this board",
            Treasure.WidowMeal => "10 Faith · Heal per step on this board",
            Treasure.BuddingRod => "Spend 4 Faith to activate. Restore 1 HP every four steps while active. Reserves 4 maximum Faith and can be turned off.",
            Treasure.ElijahMantle => "When a board Fear effect is about to activate, you can spend 8 Faith to prevent it",
            Treasure.TravelersPrayerCloth => "Heal every eight spaces, twice per board",
            Treasure.HearthCake => "Restore 15%, 20%, 25% or 30% of maximum HP (d4)",
            Treasure.ElijahWater => "Restore 15%, 20%, 25% or 30% of maximum Faith (d4)",
            Treasure.RavensBread => "Recover 1d6 HP plus 8% of maximum HP.",
            Treasure.ElishaOil => "Refill Faith and bless attacks for this encounter. +1 damage per attack and full damage against the grove spirit",
            Treasure.HolyOil => "Bless attacks for this encounter. +1 damage per attack and full damage against the grove spirit",
            Treasure.FiveLoaves => "Recover 1 HP plus 6% of maximum HP and 1 Faith plus 6% of available maximum Faith per serving.",
            Treasure.CanaWaterpot => "Restore half of maximum Faith",
            Treasure.HemToken => "Refill HP and Faith",
            Treasure.PrayerCloth => "4 Faith · Remove one chosen harmful status",
            Treasure.BrassSerpent => "4 Faith · Dispel the encounter environment or remove one harmful status",
            Treasure.PaulHandkerchief => "6 Faith · Clear up to two statuses and heal 1d6",
            Treasure.SeamlessCoat => "14 Faith · Gain 10 temporary HP",
            Treasure.JosephCoat => "14 Faith · Negate one damage event; suspend Faith gain until used",
            Treasure.ElijahGirdle => "14 Faith · Add 10 seconds before or during a question",
            Treasure.GoliathSword => "10 Faith · Deal 1 damage on the next four questions",
            Treasure.PiercingSpear => "One use · +2 Strike and protection bypass on your next attack · No Faith cost",
            Treasure.ScarletCord => "Automatically spend 6 Faith and consume the cord to survive a lethal hit at 1 HP",
            Treasure.MosesRod => "8 Faith · Remove foes along your next roll",
            Treasure.DavidSling => "14 Faith · Defeat a chosen regular enemy",
            Treasure.JerichoHorn => "10 Faith · Move farther and heal when passing enemies",
            Treasure.SamsonJawbone => "8 Faith on contact · Intercept an enemy and empower a hit",
            Treasure.FishingNet => "Bypass a regular foe and move to the next empty space",
            Treasure.RunningShoes => "8 Faith · Bypass a foe once per board",
            Treasure.FloatingAxe => "8 Faith · Recover the last consumed treasure",
            Treasure.PaulApron => "6 Faith · Prevent the next harmful status when offered",
            Treasure.JonathanRobe => "6 Faith · Toggle status immunity and reserve 6 Faith",
            Treasure.AaronSerpentRod => "6 Faith · Roll 1d6 and add your hero level to reduce a regular foe's HP, leaving at least 1 HP",
            _ => "4 Faith to clear one random harmful status; reusable"
        };
    }
}
