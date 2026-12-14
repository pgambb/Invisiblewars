namespace InvisibleWars
{
    internal readonly struct HeroGear
    {
        public readonly int Weapon;
        public readonly int Armor;
        public readonly int LastUpgradeLevel;

        public HeroGear(int weapon, int armor, int lastUpgradeLevel)
        {
            Weapon = weapon;
            Armor = armor;
            LastUpgradeLevel = lastUpgradeLevel;
        }

        public bool CanUpgrade(int level) => level % 2 == 1 && level > LastUpgradeLevel;

        public HeroGear Upgrade(bool weapon, int level) =>
            new HeroGear(Weapon + (weapon ? 1 : 0), Armor + (weapon ? 0 : 1), level);

        public bool IsValid(int level) => Weapon is >= 0 and <= 3 && Armor is >= 0 and <= 3 &&
            LastUpgradeLevel <= level && (LastUpgradeLevel switch
            {
                0 => Weapon + Armor == 0,
                1 => Weapon + Armor == 1,
                3 => Weapon + Armor is 1 or 2,
                5 => Weapon + Armor is >= 1 and <= 3,
                _ => false
            });
    }
}
