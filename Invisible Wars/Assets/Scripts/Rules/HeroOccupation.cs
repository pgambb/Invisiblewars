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

        public static int MaxHealth(HeroOccupation hero) => hero switch
        {
            HeroOccupation.BibleScholar => 10,
            HeroOccupation.Minister => 11,
            _ => 12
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
