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
            hero is HeroOccupation.FutureWarrior or HeroOccupation.Archaeologist or HeroOccupation.BibleScholar or HeroOccupation.Minister or HeroOccupation.ProdigalSon;

        internal string Clip(int weaponRank, int armorRank,
            HeroOccupation hero = HeroOccupation.FutureWarrior, bool backpack = false) => hero switch
        {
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

    internal enum ChestResistance { None, Burn, Poison }

    [System.Serializable]
    internal struct GearPiece
    {
        public bool weapon;
        public int rank;
        public ChestResistance resistance;

        public int wear;
        public int MaxHP => weapon ? 0 : 8 + rank * 4;
        public int HP => MaxHP - wear;
        public int Protection(int damage, ChestResistance type)
        {
            int limit = resistance == ChestResistance.None || type == ChestResistance.None ? 1 :
                type == resistance ? 2 : 0;
            return System.Math.Clamp(damage, 0, System.Math.Min(limit, HP));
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
            return $"{name} +{rank}" + (resistance == ChestResistance.None ? "" : $" ({resistance} resistance)");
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
        public GearSlot[] extra;
        public bool loanWeapon, loanArmor;
        public int reserveWear;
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
        public int rentalChapter;
        public bool Valid => System.Enum.IsDefined(typeof(ChestResistance), chestResistance) &&
            reserveWear is >= 0 and <= 8 && (!carrying || parcel.Valid) &&
            (extra == null || extra.Length < CarryCapacity && System.Array.TrueForAll(extra, slot => !slot.occupied || slot.piece.Valid)) &&
            rentalChapter >= 0 &&
            Count <= Capacity && (supplies == null || System.Array.TrueForAll(supplies, x =>
                System.Enum.IsDefined(typeof(Treasure),x.item) && x.count > 0 && x.count <= TreasureInventory.StackLimit(x.item))) &&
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
            if (source < 0) return target >= 0 && Removable(item) && !Storage.At(target).HasValue;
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
