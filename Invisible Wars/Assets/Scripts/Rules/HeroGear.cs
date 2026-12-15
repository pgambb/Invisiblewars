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

        public bool Valid => rank is >= 0 and <= 4 && System.Enum.IsDefined(typeof(ChestResistance), resistance)
            && (!weapon || resistance == ChestResistance.None);

        public string Label(HeroOccupation hero)
        {
            string name = weapon ? HeroOccupations.WeaponName(hero) : resistance switch
            {
                ChestResistance.Burn => "Ashweave mantle",
                ChestResistance.Poison => "Apothecary's coat",
                _ => HeroOccupations.ArmorName(hero)
            };
            return $"{name} +{rank}" + (resistance == ChestResistance.None ? "" : $" ({resistance} resistance +1)");
        }
    }

    [System.Serializable]
    internal struct GearStorage
    {
        public ChestResistance chestResistance;
        public bool carrying;
        public GearPiece parcel;
        public GearPiece[] vault;
        public int rentalChapter;
        public bool Valid => System.Enum.IsDefined(typeof(ChestResistance), chestResistance) &&
            (!carrying || parcel.Valid) && rentalChapter >= 0 &&
            (vault == null || vault.Length <= 6 && System.Array.TrueForAll(vault, piece => piece.Valid));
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
            resistance = weapon ? ChestResistance.None : Storage.chestResistance };

        public HeroGear Equip(GearPiece piece)
        {
            var storage = Storage;
            if (!piece.weapon) storage.chestResistance = piece.resistance;
            return new HeroGear(piece.weapon ? piece.rank : Weapon, piece.weapon ? Armor : piece.rank,
                LastUpgradeLevel, Loadout, storage);
        }

        public bool IsValid(int level) => Weapon is >= 0 and <= 4 && Armor is >= 0 and <= 4 &&
            LastUpgradeLevel >= 0 && LastUpgradeLevel <= level && Storage.Valid;
    }
}
