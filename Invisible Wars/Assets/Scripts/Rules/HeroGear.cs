namespace InvisibleWars
{
    [System.Serializable]
    internal struct EquipmentLoadout
    {
        // Zero follows the campaign upgrade. Explicit selections persist across upgrades.
        public int sword, chest;
        public bool roundShield;

        internal bool Tempered(int rank) => sword == 2 || (sword == 0 && rank > 0);
        internal bool Bronze(int rank) => chest == 2 || (chest == 0 && rank > 0);
        internal static bool Supports(HeroOccupation hero) =>
            hero is HeroOccupation.FutureWarrior or HeroOccupation.Archaeologist or HeroOccupation.BibleScholar or HeroOccupation.Minister or HeroOccupation.ProdigalSon or HeroOccupation.Psalmist or HeroOccupation.Watchman;

        internal string Clip(int weaponRank, int armorRank,
            HeroOccupation hero = HeroOccupation.FutureWarrior, bool backpack = false) => hero switch
        {
            HeroOccupation.Watchman => "Watchman"+weaponRank,
            HeroOccupation.Psalmist => "Selah" + (Tempered(weaponRank) ? "Gold" : "") + (Bronze(armorRank) ? "Plate" : ""),
            HeroOccupation.ProdigalSon => (Tempered(weaponRank) ? "HideBracer" : "LinenWrap") +
                (Bronze(armorRank) ? "Cloak" : ""),
            HeroOccupation.Minister => (Tempered(weaponRank) ? "GiltBible" : "LeatherBible") +
                (Bronze(armorRank) ? "Vestment" : ""),
            HeroOccupation.BibleScholar => (Tempered(weaponRank) ? "BandedStaff" : "OakStaff") +
                (Bronze(armorRank) ? "Mantle" : "") + (backpack ? "Pack" : ""),
            HeroOccupation.Archaeologist => (Tempered(weaponRank) ? "CopperWhip" : "FieldWhip") +
                (Bronze(armorRank) ? "Vest" : ""),
            _ => (Tempered(weaponRank) ? "KnightTempered" : "KnightBlade") +
                (Bronze(armorRank) ? "Bronze" : "") + (roundShield ? "Round" : "")
        };
    }

    // Serialized item property. Keep the original resistance IDs stable.
    internal enum ChestResistance { None, Burn, Poison, Reinforced, Tempered, Blessed, Lightweight, Heavy }

    [System.Serializable]
    internal struct GearPiece
    {
        public bool weapon;
        public int rank;
        public ChestResistance resistance;

        public int wear;
        internal static int Durability(int rank) => rank switch
        {
            0 => 20, 1 => 28, 2 => 38, 3 => 50, 4 => 64, _ => 0
        };
        internal static int PreviousDurability(int rank) => rank switch
        {
            0 => 10, 1 => 15, 2 => 20, 3 => 26, 4 => 32, _ => 0
        };
        public int MaxHP => weapon ? 0 : resistance == ChestResistance.Reinforced
            ? (5 * Durability(rank) + 2) / 4 : Durability(rank);
        public int HP => MaxHP - wear;
        internal int FullRepairPrice => (wear + 1) / 2;
        internal int FieldRepairAmount(bool emergency)
        {
            int mapRepair = System.Math.Clamp(2 + (MaxHP * 12 + 50) / 100, 6, 12);
            return System.Math.Min(wear, emergency ? (mapRepair + 1) / 2 : mapRepair);
        }
        internal bool Lightweight => resistance == ChestResistance.Lightweight && HP > 0;
        internal string Trait => resistance switch
        {
            ChestResistance.Reinforced => "+25% durability",
            ChestResistance.Tempered => "25% chance to prevent wear",
            ChestResistance.Blessed => "+1 armor HP per 4 perfect rounds",
            ChestResistance.Lightweight => "+1 initiative while intact",
            ChestResistance.Heavy => "25% chance to block 1 extra, costing 1 HP",
            ChestResistance.Burn => "Blocks 2 fire, no poison",
            ChestResistance.Poison => "Blocks 2 poison, no fire",
            _ => "Standard armor"
        };

        // Previews only promise guaranteed protection and never consume a roll.
        public int Protection(int damage, ChestResistance type)
        {
            int limit = type == ChestResistance.None || resistance is not (ChestResistance.Burn or ChestResistance.Poison)
                ? 1 : type == resistance ? 2 : 0;
            return System.Math.Clamp(damage, 0, System.Math.Min(limit, HP));
        }

        internal int Absorb(int damage, ChestResistance type, System.Func<int> percent)
        {
            int blocked = Protection(damage, type);
            if (blocked == 0) return 0;
            if (resistance == ChestResistance.Heavy && damage > blocked && HP > blocked && percent() < 25)
                blocked++;
            if (resistance != ChestResistance.Tempered || percent() >= 25) wear += blocked;
            return blocked;
        }

        public bool Valid => wear >= 0 && wear <= MaxHP && rank is >= 0 and <= 4 && System.Enum.IsDefined(typeof(ChestResistance), resistance)
            && (!weapon || resistance == ChestResistance.None);

        public string Label(HeroOccupation hero)
        {
            string name = weapon ? HeroOccupations.WeaponName(hero) : resistance switch
            {
                ChestResistance.Burn => "Ashweave mantle",
                ChestResistance.Poison => "Apothecary's coat",
                _ => HeroOccupations.ArmorName(hero)
            };
            string suffix = resistance switch
            {
                ChestResistance.None => "",
                ChestResistance.Burn => " (Fire resistant)",
                ChestResistance.Poison => " (Poison resistant)",
                _ => $" ({resistance})"
            };
            return $"{name} +{rank}{suffix}";
        }
    }

    [System.Serializable]
    internal struct GearSlot
    {
        public bool occupied;
        public GearPiece piece;
    }

    [System.Serializable]
    internal struct GearStorage
    {
        public ChestResistance chestResistance;
        public bool carrying;
        public GearPiece parcel;
        // Slot zero is the original inn parcel. Old saves need no conversion.
        public const int CarryCapacity = 8;
        internal const int SpareArmorLimit = 2;
        public GearSlot[] extra;
        public bool loanWeapon, loanArmor;
        public int reserveWear;
        // Convert a copy, including arrays shared with a retry checkpoint.
        // Keep the previous condition percentage, including broken gear.
        internal bool UpgradeDurability(int rank, int version = 10)
        {
            bool Convert(ref GearPiece piece)
            {
                if (!piece.Valid || (version <= 10 && piece.resistance > ChestResistance.Poison)) return false;
                if (piece.weapon) return true;
                int previousMax = GearPiece.PreviousDurability(piece.rank);
                if (version <= 10)
                {
                    int legacyMax = 8 + 4 * piece.rank;
                    if (piece.wear > legacyMax) return false;
                    if (piece.wear == legacyMax) piece.wear = previousMax;
                }
                else if (piece.resistance == ChestResistance.Reinforced)
                {
                    previousMax = (5 * previousMax + 2) / 4;
                }
                if (piece.wear > previousMax) return false;
                piece.wear = (piece.wear * piece.MaxHP + previousMax / 2) / previousMax;
                return true;
            }
            var worn = new GearPiece { rank = rank, resistance = chestResistance, wear = armorWear };
            var reserve = new GearPiece { wear = reserveWear };
            if (!Valid || !Convert(ref worn) || !Convert(ref reserve)) return false;
            var copy = this;
            copy.armorWear = worn.wear;
            copy.reserveWear = reserve.wear;
            if (copy.carrying && !Convert(ref copy.parcel)) return false;
            if (extra != null)
            {
                copy.extra = (GearSlot[])extra.Clone();
                for (int i = 0; i < copy.extra.Length; i++)
                    if (copy.extra[i].occupied && !Convert(ref copy.extra[i].piece)) return false;
            }
            if (vault != null)
            {
                copy.vault = (GearPiece[])vault.Clone();
                for (int i = 0; i < copy.vault.Length; i++)
                    if (!Convert(ref copy.vault[i])) return false;
            }
            this = copy;
            return true;
        }

        public int FirstCarried()
        {
            for (int i=0; i<CarryCapacity; ++i) if (At(i).HasValue) return i;
            return -1;
        }
        public GearPiece? At(int index)
        {
            if (index < 0 || index >= CarryCapacity) throw new System.ArgumentOutOfRangeException(nameof(index));
            if (index == 0) return carrying ? parcel : null;
            return extra != null && index <= extra.Length && extra[index-1].occupied ? extra[index-1].piece : null;
        }

        public int FreeSlot()
        {
            for (int i=0; i<CarryCapacity; ++i) if (!At(i).HasValue) return i;
            return -1;
        }

        internal int CarriedArmorCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < CarryCapacity; i++)
                    if (At(i) is GearPiece piece && !piece.weapon) count++;
                return count;
            }
        }

        internal int FreeSlotFor(GearPiece piece) =>
            !piece.weapon && CarriedArmorCount >= SpareArmorLimit ? -1 : FreeSlot();

        // Copy on write so chapter checkpoints keep their original gear.
        public void Put(int index, GearPiece? value)
        {
            if (index < 0 || index >= CarryCapacity) throw new System.ArgumentOutOfRangeException(nameof(index));
            if (index == 0) { carrying = value.HasValue; parcel = value.GetValueOrDefault(); return; }
            var slots = new GearSlot[CarryCapacity-1];
            if (extra != null) System.Array.Copy(extra, slots, extra.Length);
            slots[index-1] = new GearSlot { occupied=value.HasValue, piece=value.GetValueOrDefault() };
            extra = slots;
        }

        public GearPiece[] vault;
        public int armorWear;
        public StoredSupply[] supplies;
        public const int Capacity = 20;
        public int Count => (vault?.Length ?? 0) + (supplies?.Length ?? 0);
        public bool Valid => System.Enum.IsDefined(typeof(ChestResistance), chestResistance) &&
            reserveWear >= 0 && reserveWear <= GearPiece.Durability(0) && (!carrying || parcel.Valid) &&
            (extra == null || extra.Length < CarryCapacity && System.Array.TrueForAll(extra, slot => !slot.occupied || slot.piece.Valid)) &&
            Count <= Capacity && (supplies == null || System.Array.TrueForAll(supplies, x =>
                System.Enum.IsDefined(typeof(Treasure),x.item) && !TreasureInventory.IsBackpackUpgrade(x.item) &&
                x.count > 0 && x.count <= TreasureInventory.StackLimit(x.item))) &&
            (vault == null || System.Array.TrueForAll(vault, piece => piece.Valid));
    }

    [System.Serializable]
    internal struct StoredSupply
    {
        public Treasure item;
        public int count;
    }

    internal readonly struct HeroGear
    {
        public readonly int Weapon;
        public readonly int Armor;
        public readonly int LastUpgradeLevel;

        public readonly EquipmentLoadout Loadout;
        public readonly GearStorage Storage;
        public HeroGear(int weapon, int armor, int lastUpgradeLevel, EquipmentLoadout loadout = default, GearStorage storage = default)
        {
            Loadout = loadout;
            Storage = storage;
            Weapon = weapon;
            Armor = armor;
            LastUpgradeLevel = lastUpgradeLevel;
        }

        public HeroGear WithLoadout(EquipmentLoadout loadout) => new HeroGear(Weapon, Armor, LastUpgradeLevel, loadout, Storage);
        public HeroGear WithStorage(GearStorage storage) => new HeroGear(Weapon, Armor, LastUpgradeLevel, Loadout, storage);
        public GearPiece Worn(bool weapon) => new GearPiece { weapon = weapon, rank = weapon ? Weapon : Armor,
            wear = weapon ? 0 : Storage.armorWear, resistance = weapon ? ChestResistance.None : Storage.chestResistance };

        internal const int WeaponSlot = -1, ArmorSlot = -2;
        internal int SpareArmorSlot()
        {
            int best=-1,hp=0;
            for(int i=0;i<GearStorage.CarryCapacity;i++)
                if(Storage.At(i) is GearPiece piece&&!piece.weapon&&piece.HP>hp)
                {
                    best=i;
                    hp=piece.HP;
                }
            return best;
        }

        internal GearPiece? Piece(int slot) => slot < 0 ? Worn(slot == WeaponSlot) : Storage.At(slot);
        internal static bool Removable(GearPiece piece) => piece.rank > 0 || piece.resistance != ChestResistance.None;

        internal bool CanMove(int source, int target)
        {
            if (source == target || source < ArmorSlot || target < ArmorSlot ||
                source >= GearStorage.CarryCapacity || target >= GearStorage.CarryCapacity ||
                Piece(source) is not GearPiece item) return false;
            if (source < 0)
                return target >= 0 && Removable(item) && !Storage.At(target).HasValue && Storage.FreeSlotFor(item) >= 0;
            return target >= 0 || item.weapon == (target == WeaponSlot);
        }

        internal HeroGear Move(int source, int target)
        {
            if (!CanMove(source,target)) return this;
            var storage = Storage;
            var item = Piece(source).Value;
            if (source < 0)
            {
                storage.Put(target,item);
                return WithStorage(storage).WithStarter(item.weapon);
            }
            if (target < 0)
            {
                var old = Worn(item.weapon);
                bool fallback = item.weapon ? storage.loanWeapon : storage.loanArmor;
                storage.Put(source, fallback && !Removable(old) ? null : old);
                return WithStorage(storage).Equip(item);
            }
            storage.Put(source,storage.At(target));
            storage.Put(target,item);
            return WithStorage(storage);
        }

        internal HeroGear SwapParcel() => Move(0,Storage.parcel.weapon ? WeaponSlot : ArmorSlot);

        internal HeroGear WithStarter(bool weapon)
        {
            var basic=Equip(new GearPiece { weapon=weapon, wear=weapon ? 0 : Storage.reserveWear });
            var storage=basic.Storage;
            if (weapon) storage.loanWeapon=true;
            else storage.loanArmor=true;
            return basic.WithStorage(storage);
        }

        internal HeroGear WithWear(int wear)
        {
            var storage=Storage;
            storage.armorWear=wear;
            if (storage.loanArmor) storage.reserveWear=wear;
            return WithStorage(storage);
        }

        public HeroGear Equip(GearPiece piece)
        {
            var storage = Storage;
            if (piece.weapon) storage.loanWeapon=false;
            else
            {
                storage.loanArmor=false;
                storage.chestResistance = piece.resistance;
                storage.armorWear = piece.wear;
            }
            return new HeroGear(piece.weapon ? piece.rank : Weapon, piece.weapon ? Armor : piece.rank,
                LastUpgradeLevel, Loadout, storage);
        }

        public bool IsValid(int level) => Weapon is >= 0 and <= 4 && Armor is >= 0 and <= 4 &&
            LastUpgradeLevel >= 0 && LastUpgradeLevel <= level && Storage.Valid && Worn(false).Valid;
    }
}
