namespace InvisibleWars
{
    public enum HeroOccupation { FutureWarrior, BibleScholar, Archaeologist, Minister, ProdigalSon, Psalmist, Watchman }

    public enum CombatTechnique
    {
        None, SwordOfTruth, ShieldOfFaith, SteadyMind, ScripturalRebuke, CallFireDown,
        DoubleStrike, Fieldcraft, ImprovedFieldcraft, DivineIntervention, WhiteSerpent
    }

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
        public const int DoubleStrikeCost = 8;
        public const int DoubleStrikeChance = 35;
        public const int FieldcraftCost = 3;
        public const int FieldcraftUpgradeCost = 6;
        public const int FieldcraftChance = 45;
        public const int InterventionCost = 4;

        public static int ShieldChance(QuestionDifficulty difficulty) => difficulty switch
        {
            QuestionDifficulty.Easy => 100,
            QuestionDifficulty.Medium => 70,
            QuestionDifficulty.Hard => 55,
            _ => 35
        };

        public static string Name(HeroOccupation hero) => hero switch
        {
            HeroOccupation.FutureWarrior => "Future Warrior",
            HeroOccupation.BibleScholar => "Bible Scholar",
            HeroOccupation.ProdigalSon => "Prodigal Son",
            _ => hero.ToString()
        };

        private static readonly int[] CampaignScores =
        {
            0, 5500, 14500, 28500, 42000, 56000, 75000, 97000,
            122000, 150000, 181000, 215000, 252000, 292000, 335000
        };
        public static int MaxLevel => CampaignScores.Length;
        public const int MasterAbilityCost = 4;

        public static int LevelForScore(int score)
        {
            for (int i = MaxLevel - 1; i > 0; --i)
                if (score >= CampaignScores[i]) return i + 1;
            return 1;
        }

        internal static int ScoreForLevel(int level) =>
            level >= 1 && level <= MaxLevel ? CampaignScores[level - 1] : -1;

        public static int MaxHealth(HeroOccupation hero, int level = 1) => (hero switch
        {
            HeroOccupation.Watchman => 17, HeroOccupation.FutureWarrior => 18,
            HeroOccupation.ProdigalSon => level >= 2 ? 17 : 16,
            HeroOccupation.Archaeologist => 14,
            HeroOccupation.Psalmist => 11,
            HeroOccupation.Minister => 12,
            HeroOccupation.BibleScholar => 10,
            _ => 12
        }) + (System.Math.Clamp(level, 1, MaxLevel) - 1) * (hero switch
        {
            HeroOccupation.FutureWarrior => 4,
            HeroOccupation.Watchman or HeroOccupation.Archaeologist => 3,
            HeroOccupation.ProdigalSon => 3,
            HeroOccupation.BibleScholar or HeroOccupation.Psalmist => 2,
            _ => 1
        });

        public static int MaxFaith(HeroOccupation hero, int level = 1) => hero==HeroOccupation.Watchman ? TriviaBattle.Tactical.Ceiling(level,30) : (hero switch
        {
            HeroOccupation.ProdigalSon => level >= 2 ? 3 : 1,
            HeroOccupation.FutureWarrior => 10,
            HeroOccupation.BibleScholar or HeroOccupation.Psalmist => 12,
            HeroOccupation.Minister => 14,
            _ => 8
        }) +
            (System.Math.Clamp(level, 1, MaxLevel) - 1) * (hero switch
            {
                HeroOccupation.Watchman or HeroOccupation.Archaeologist => 2,
                HeroOccupation.BibleScholar or HeroOccupation.Psalmist => 3,
                HeroOccupation.Minister => 4,
                _ => 1
            });

        // Old Prodigal saves can spend their excess, but cannot refill above the revised cap.
        internal static int SavedFaithLimit(HeroOccupation hero, int level) =>
            hero == HeroOccupation.ProdigalSon ? 1 + 3 * (level - 1) : MaxFaith(hero, level);

        public static string WeaponName(HeroOccupation hero) => hero switch
        {
            HeroOccupation.Archaeologist => "Whip",
            HeroOccupation.BibleScholar => "Walking stick",
            HeroOccupation.ProdigalSon => "Hand wraps",
            HeroOccupation.Watchman => "Hook of Deliverance",
            HeroOccupation.Psalmist => "Shepherd’s Lyre",
            HeroOccupation.Minister => "Bible",
            _ => "Sword"
        };

        public static string ArmorName(HeroOccupation hero) => hero switch
        {
            HeroOccupation.ProdigalSon => "Patched travel cloak",
            HeroOccupation.Archaeologist => "Field coat",
            HeroOccupation.BibleScholar => "Scholar's robe",
            HeroOccupation.Watchman => "Reinforced Workman’s Jacket",
            HeroOccupation.Psalmist => "Embroidered Traveling Mantle",
            HeroOccupation.Minister => "Minister's vestments",
            _ => "Armor"
        };

        public static HeroAbility MasterAbility(HeroOccupation hero) => hero switch
        {
            HeroOccupation.FutureWarrior => new HeroAbility("Lay on Hands", MasterAbilityCost, "Restore up to 4 HP · once per board"),
            HeroOccupation.Watchman => new HeroAbility("Hook Strike",0,"Release stored force on a successful physical attack."),
            HeroOccupation.Psalmist => new HeroAbility("Echo", 0, "Resonance may reach a second enemy at level 3."),
            HeroOccupation.Minister => new HeroAbility("Blessed", MasterAbilityCost, "Gain 4 temporary HP · once per encounter"),
            HeroOccupation.BibleScholar => new HeroAbility("Discernment II", 0, "Passive at level 7. May leave two choices or place two books on Hard and Very Hard."),
            _ => new HeroAbility("Summon Treasure", MasterAbilityCost, "Conjure a random item · once per board")
        };

        public const int MaxActionCount = 3;

        public static int ActionCount(HeroOccupation hero, int level = 1) => hero switch
        {
            HeroOccupation.ProdigalSon => level >= 4 ? 2 : level >= 2 ? 1 : 0,
            HeroOccupation.FutureWarrior => 1,
            HeroOccupation.Watchman or HeroOccupation.Psalmist => 0,
            HeroOccupation.BibleScholar when level >= 4 => 3,
            _ => 2
        };

        internal static int ActionDamageBonus(HeroOccupation hero, int slot, int level) => (hero, slot) switch
        {
            (HeroOccupation.ProdigalSon, 1) => 2,
            (HeroOccupation.ProdigalSon, 2) => 4,
            (HeroOccupation.FutureWarrior, 1) => level >= 3 ? 3 : 2,
            (HeroOccupation.BibleScholar, 2) => level >= 4 ? 3 : 2,
            (HeroOccupation.Archaeologist or HeroOccupation.Minister, 2) => 2,
            _ => 0
        };

        internal static CombatTechnique ActionTechnique(HeroOccupation hero, int slot) => (hero, slot) switch
        {
            (HeroOccupation.FutureWarrior, 1) => CombatTechnique.SwordOfTruth,
            (HeroOccupation.BibleScholar, 1) => CombatTechnique.WhiteSerpent,
            (HeroOccupation.BibleScholar, 2) => CombatTechnique.ScripturalRebuke,
            (HeroOccupation.BibleScholar, 3) => CombatTechnique.CallFireDown,
            _ => CombatTechnique.None
        };

        public static int HealingPrayerRecovery(int level,int maxHP,int tier)
        {
            // Retain the fractional level scaling until rounding the final HP.
            int rate=14*(10+10*tier)+40*(System.Math.Clamp(level,1,15)-1);
            return (maxHP*rate+700)/1400;
        }

        public static HeroAbility Action(HeroOccupation hero, int slot, int level = 1) => (hero, slot) switch
        {
            (HeroOccupation.ProdigalSon, 1) => new HeroAbility("Team Up", 4,
                "Step in with a kick alongside the staff fighter. +2 damage on a hit. Called aid can shield a miss."),
            (HeroOccupation.ProdigalSon, 2) => new HeroAbility("Triple Team Up", 6,
                "The shield bearer and staff fighter set up your finishing punch. +4 damage on a hit. Called aid can shield a miss."),
            (HeroOccupation.BibleScholar, 1) => new HeroAbility("White Serpent", TriviaBattle.Coil.Cost, TriviaBattle.Coil.Description),
            (HeroOccupation.BibleScholar, 2) => new HeroAbility("Scriptural Rebuke", 3,
                $"+{ActionDamageBonus(hero, slot, level)} staff damage on a hit if Rebuke holds. Cast early or interrupt a readied Fear move before choosing difficulty. One attempt per question."),
            (HeroOccupation.BibleScholar, 3) when level >= 4 => new HeroAbility("Call Fire Down", Brimstone.Rules.faith, Brimstone.Rules.Description),
            (HeroOccupation.Archaeologist, 1) => new HeroAbility("Guided Survey", 2, "Offer a question one tier easier when available"),
            (HeroOccupation.Archaeologist, 2) => new HeroAbility("Expose Weakness", 3, "+2 damage on a hit. Ignores enemy guard. Earth Rampart absorbs damage first."),
            (HeroOccupation.Minister, 1) => new HeroAbility("Healing Prayer", 5+3*((level-1)/3),
                $"Spend your attack to heal {10+40*(level-1)/14.0:0.#}% of max HP plus 10% per difficulty tier on a correct answer. A miss spends Faith."),
            (HeroOccupation.Minister, 2) => new HeroAbility("Rebuke Darkness", 3, "+2 damage on a hit"),
            (HeroOccupation.FutureWarrior, 1) => new HeroAbility("Sword of Truth", 3, $"+{ActionDamageBonus(hero, slot, level)} damage on a hit"),
            _ => throw new System.ArgumentOutOfRangeException(nameof(slot))
        };

        public static HeroAbility Defense(HeroOccupation hero, int level = 1) => hero switch
        {
            HeroOccupation.BibleScholar => new HeroAbility("Steady Mind", level >= 2 ? 3 : 2,
                $"Block {(level >= 2 ? 2 : 1)} HP"),
            HeroOccupation.Archaeologist => new HeroAbility("Fieldcraft", FieldcraftCost, "Deploy a 6 HP decoy. 45% base chance to attract a strike, 65% on correct Block."),
            HeroOccupation.Watchman => new HeroAbility("Power Punch",0,"Block and bank actively stopped damage."),
            HeroOccupation.Psalmist => new HeroAbility("Deflection", 0, "Block incoming attacks. Four notes absorb one extra damage per phase."),
            HeroOccupation.Minister => new HeroAbility("Divine Intervention", InterventionCost, "Survive one lethal hit at 1 HP"),
            _ => new HeroAbility("Shield of Faith", level >= 3 ? 3 : 2,
                level >= 3 ? "Leave one-third of incoming damage, rounded down" : "Block half the damage, rounded down, at least 1 HP")
        };

        public static HeroAbility SustainedAbility(CombatTechnique technique) => technique switch
        {
            CombatTechnique.DoubleStrike => new HeroAbility("Double Strike", DoubleStrikeCost, "35% base chance on a hit to deal double damage"),
            CombatTechnique.Fieldcraft => Defense(HeroOccupation.Archaeologist),
            CombatTechnique.ImprovedFieldcraft => new HeroAbility("Upgrade Fieldcraft", FieldcraftUpgradeCost, "Fit a steel plate to the existing decoy. Soak 1 per hit, minimum 1 damage."),
            CombatTechnique.DivineIntervention => Defense(HeroOccupation.Minister),
            _ => throw new System.ArgumentOutOfRangeException(nameof(technique))
        };
    }
}
