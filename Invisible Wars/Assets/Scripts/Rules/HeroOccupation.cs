namespace InvisibleWars
{
    public enum HeroOccupation { FutureWarrior, BibleScholar, Archaeologist, Minister }

    public readonly struct HeroAbility
    {
        public readonly string Name;
        public readonly int Cost;
        public readonly string Description;

        public HeroAbility(string name, int cost, string description)
        {
            Name = name;
            Cost = cost;
            Description = description;
        }
    }

    public static class HeroOccupations
    {
        public const int WarriorBlockChance = 75;

        public static string Name(HeroOccupation hero) => hero switch
        {
            HeroOccupation.FutureWarrior => "Future Warrior",
            HeroOccupation.BibleScholar => "Bible Scholar",
            _ => hero.ToString()
        };

        public const int MaxLevel = 4;
        public const int MasterAbilityCost = 4;

        public static int LevelForScore(int score) =>
            score >= 28500 ? 4 : score >= 14500 ? 3 : score >= 5500 ? 2 : 1;

        public static int MaxHealth(HeroOccupation hero, int level = 1) => (hero switch
        {
            HeroOccupation.BibleScholar => 10,
            HeroOccupation.Minister => 11,
            _ => 12
        }) + (System.Math.Clamp(level, 1, MaxLevel) - 1) * (hero switch
        {
            HeroOccupation.FutureWarrior => 4,
            HeroOccupation.Archaeologist => 3,
            HeroOccupation.BibleScholar => 2,
            _ => 1
        });

        public static int MaxFaith(HeroOccupation hero, int level = 1) => 8 +
            (System.Math.Clamp(level, 1, MaxLevel) - 1) * (hero switch
            {
                HeroOccupation.Archaeologist => 2,
                HeroOccupation.BibleScholar => 3,
                HeroOccupation.Minister => 4,
                _ => 1
            });

        public static string WeaponName(HeroOccupation hero) => hero switch
        {
            HeroOccupation.Archaeologist => "Whip",
            HeroOccupation.BibleScholar => "Walking stick",
            HeroOccupation.Minister => "Bible",
            _ => "Sword"
        };

        public static string ArmorName(HeroOccupation hero) => hero switch
        {
            HeroOccupation.Archaeologist => "Field coat",
            HeroOccupation.BibleScholar => "Scholar's robe",
            HeroOccupation.Minister => "Minister's vestments",
            _ => "Armor"
        };

        public static HeroAbility MasterAbility(HeroOccupation hero) => hero switch
        {
            HeroOccupation.FutureWarrior => new HeroAbility("Lay on Hands", MasterAbilityCost, "Restore up to 4 HP · once per board"),
            HeroOccupation.Minister => new HeroAbility("Blessed", MasterAbilityCost, "Gain 4 temporary HP · once per encounter"),
            HeroOccupation.BibleScholar => new HeroAbility("Discernment II", MasterAbilityCost, "Leave two answers on the next question · once per encounter"),
            _ => new HeroAbility("Summon Treasure", MasterAbilityCost, "Conjure a random item · once per board")
        };

        public const int MaxActionCount = 2;

        public static int ActionCount(HeroOccupation hero) => hero == HeroOccupation.FutureWarrior ? 1 : MaxActionCount;

        public static HeroAbility Action(HeroOccupation hero, int slot) => (hero, slot) switch
        {
            (HeroOccupation.BibleScholar, 1) => new HeroAbility("Discernment", 3, "Hide one wrong answer"),
            (HeroOccupation.BibleScholar, 2) => new HeroAbility("Scriptural Rebuke", 3, "+2 damage on a hit; prevents a new Fear roll"),
            (HeroOccupation.Archaeologist, 1) => new HeroAbility("Guided Survey", 2, "Offer a question one tier easier when available"),
            (HeroOccupation.Archaeologist, 2) => new HeroAbility("Expose Weakness", 3, "+2 damage on a hit; bypasses the guard"),
            (HeroOccupation.Minister, 1) => new HeroAbility("Healing Prayer", 2, "Recover 2 HP on a correct answer"),
            (HeroOccupation.Minister, 2) => new HeroAbility("Rebuke Darkness", 3, "+2 damage on a hit"),
            (HeroOccupation.FutureWarrior, 1) => new HeroAbility("Sword of Truth", 2, "+2 damage on a hit"),
            _ => throw new System.ArgumentOutOfRangeException(nameof(slot))
        };

        public static HeroAbility Defense(HeroOccupation hero) => hero switch
        {
            HeroOccupation.BibleScholar => new HeroAbility("Steady Mind", 2, "Block 1 HP"),
            HeroOccupation.Archaeologist => new HeroAbility("Fieldcraft", 3, "Block 2 HP"),
            HeroOccupation.Minister => new HeroAbility("Divine Intervention", 4, "Survive a lethal hit at 1 HP"),
            _ => new HeroAbility("Shield of Faith", 2, $"{WarriorBlockChance}% chance to block up to 2 HP")
        };
    }
}
