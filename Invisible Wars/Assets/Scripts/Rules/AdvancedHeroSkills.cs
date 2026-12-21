using System;

namespace InvisibleWars
{
    public enum AdvancedSkill
    {
        None = 0, Riposte = 1, DrivingStrike = 2, ScanWeakness = 3, CrossReference = 4,
        FaultLine = 5, ImprovisedWeapon = 6, Deliverance = 7, Offering = 8, PressTheAttack = 9, HoldTheLine = 10
    }

    public static class AdvancedSkills
    {
        public static (AdvancedSkill First, AdvancedSkill Second) For(HeroOccupation hero) => hero switch
        {
            HeroOccupation.BibleScholar => (AdvancedSkill.ScanWeakness, AdvancedSkill.CrossReference),
            HeroOccupation.Archaeologist => (AdvancedSkill.FaultLine, AdvancedSkill.ImprovisedWeapon),
            HeroOccupation.ProdigalSon => (AdvancedSkill.PressTheAttack, AdvancedSkill.HoldTheLine),
            HeroOccupation.Minister => (AdvancedSkill.Deliverance, AdvancedSkill.Offering),
            _ => (AdvancedSkill.Riposte, AdvancedSkill.DrivingStrike)
        };

        public static int LearnedAt(HeroOccupation hero, AdvancedSkill first, AdvancedSkill skill, int level)
        {
            if (first == AdvancedSkill.None || skill == AdvancedSkill.None)
                return 0;
            var pair = For(hero);
            return skill != pair.First && skill != pair.Second ? 0 : skill == first && level >= 2 ? 2 : level >= 4 ? 4 : 0;
        }

        public static int FieldstoneChance(HeroOccupation hero, AdvancedSkill first, int level)
        {
            int learned = LearnedAt(hero, first, AdvancedSkill.ImprovisedWeapon, level);
            return learned == 0 ? 0 : Math.Min(50, 30 + 2 * (level - learned));
        }

        public static string Name(AdvancedSkill skill) => skill switch
        {
            AdvancedSkill.PressTheAttack => "Press the Attack", AdvancedSkill.HoldTheLine => "Hold the Line",
            AdvancedSkill.DrivingStrike => "Driving Strike", AdvancedSkill.ScanWeakness => "Scan Weakness",
            AdvancedSkill.CrossReference => "Cross-Reference", AdvancedSkill.FaultLine => "Fault Line",
            AdvancedSkill.ImprovisedWeapon => "Improvised Weapon", _ => skill.ToString()
        };

        public static string Description(AdvancedSkill skill) => skill switch
        {
            AdvancedSkill.PressTheAttack => "When Call for Aid offers a follow-up strike, spend 2 Faith total to call the ally with +1 damage. Pick first for Disrupting Blow at level 5 and Breaking Strike at 8. Redirect follows at 10.",
            AdvancedSkill.HoldTheLine => "When Call for Aid offers rescue after a partial Block or failed Dodge, spend 2 Faith total for +1 shield. Pick first for Redirect at level 5. Attack powers follow at 10.",
            AdvancedSkill.Riposte => "A shield block can store up to 2 damage for the next correct answer.",
            AdvancedSkill.DrivingStrike => "Commit to Hard or Very Hard. A hit can add 3 damage. A miss adds 1 incoming damage.",
            AdvancedSkill.ScanWeakness => "Watch for a gold Ready button before choosing difficulty. Activate once per fight for bonus damage on hits. The Scholar pays once for four actions. Scanned hits deal 1.5x total damage, rounded up.",
            AdvancedSkill.CrossReference => "A streak of three distinct correct difficulty tiers can add 2 damage.",
            AdvancedSkill.FaultLine => "3 Faith sets a hazard. Correctly answering a damaging Fear counter can add 2 damage.",
            AdvancedSkill.ImprovisedWeapon => "Spend a Fieldstone or normal consumable. A correct answer deals 3 Blessed damage, then choose a whip follow-up or stay back if the target survives. Eye for Stone can find ammunition on a Search.",
            AdvancedSkill.Deliverance => "Cure a harmful status. A correct Hard or Very Hard answer can add 2 damage.",
            AdvancedSkill.Offering => "On a correct answer, trade up to 2 Faith you would earn for the same amount of damage.",
            _ => string.Empty
        };

        public static int BaseChance(AdvancedSkill skill) => skill switch
        {
            AdvancedSkill.Riposte => 14, AdvancedSkill.FaultLine => 17,
            AdvancedSkill.Deliverance or AdvancedSkill.ImprovisedWeapon or AdvancedSkill.ScanWeakness => 20,
            _ => 22
        };

        public static bool CanImprovise(Treasure item) => !TreasureInventory.IsTreasure(item) &&
            item is not (Treasure.TravelersCloak or Treasure.CampingGear or Treasure.MediumCampingGear or Treasure.LargeCampingGear);
    }

    public enum ScanMatchup { Neutral, Weak, Resistant, Immune }

    public sealed partial class TriviaBattle
    {
        internal AdvancedSkill FirstAdvancedSkill { get; set; }
        internal ScanMatchup ScanMatchup { get; set; }
        private bool scanRollMade, scanReady, scanUsed, scanActive, faultLine, deliverance;
        private int scanPrepaid, scanBonus, scanStreak, riposte, crossTiers;
        private AdvancedSkill committedAdvanced;
        private Treasure committedItem;
        internal Treasure? LastImprovisedItem { get; private set; }

        private readonly System.Collections.Generic.HashSet<AdvancedSkill> advancedUsed = new();
        internal Func<Treasure, bool> ConsumeImprovisedItem { get; set; }
        internal AdvancedSkill ActivatedAdvancedSkill { get; private set; }
        public string LastAdvancedEffect { get; private set; }
        public bool ScholarScan => Occupation == HeroOccupation.BibleScholar;
        public bool ScanActive => scanActive;
        public int ScanPrepaid => scanPrepaid;
        public bool ScanVisible => ScanMatchup != ScanMatchup.Immune &&
            (Knows(AdvancedSkill.ScanWeakness) || ChosenGift == SpiritGift.DiscerningSpirits);
        internal int? FormationScanCost;
        public int ScanRequirement => FormationScanCost ?? ((IsBoss ? 7 : level + 2) + 4);
        private bool CanUseCombatUtility => !IsAngelTrial && !Defending && Turn is BattleTurn.ChooseAction or BattleTurn.AttackQuestion;
        public bool Knows(AdvancedSkill skill) => AdvancedSkills.LearnedAt(Occupation, FirstAdvancedSkill, skill, heroLevel) > 0;
        public int AdvancedChance(AdvancedSkill skill)
        {
            int learned = AdvancedSkills.LearnedAt(Occupation, FirstAdvancedSkill, skill, heroLevel);
            return learned == 0 ? 0 : HeroChance(skill.ToString(), AdvancedSkills.BaseChance(skill), 2, learned, 55);
        }

        public int ScanChance
        {
            get
            {
                int learned = AdvancedSkills.LearnedAt(Occupation, FirstAdvancedSkill, AdvancedSkill.ScanWeakness, heroLevel);
                int cap = learned == 0 ? 35 : heroLevel switch
                {
                    2 => 35, 3 => 40, 4 => 45, 5 => 48, 6 => 50, 7 => 52, 8 => 53, 9 => 54, _ => 55
                };
                int basis = learned == 0 ? 25 + Math.Max(0, heroLevel - 5)
                    : 20 + 4 * (heroLevel - learned) + (ChosenGift == SpiritGift.DiscerningSpirits ? 12 : 0);
                int matchup = ScanMatchup == ScanMatchup.Weak ? 8 : ScanMatchup == ScanMatchup.Resistant ? -8 : 0;
                
                return ScanVisible ? HeroChance("ScanWeakness", basis + matchup + scanStreak, 0, cap: cap) : 0;
            }
        }

        public bool ScanUsed => scanUsed;

        private void PrepareScanReadiness()
        {
            if (scanRollMade || scanUsed || !ScanVisible || !CanUseCombatUtility) return;
            scanRollMade = true;
            scanReady = RandomIndex?.Invoke(100) < ScanChance;
        }

        public bool CanScan => CanUseCombatUtility && ScanVisible &&
            (scanActive || !IsFaithAbilityLocked("Scan Weakness") && scanReady && !scanUsed && Faith >= ScanRequirement);

        public string UseScan()
        {
            if (!CanScan)
                return null;
            if (scanActive)
            {
                StopScan();
                if (ScholarScan) return "Scan Weakness ended.";
                return $"Scan Weakness ended. Maximum Faith restored to {MaxFaith}.";
            }
            scanUsed = true;
            scanReady = false;
            SpendTreasureFaith(ScanRequirement);
            scanActive = true;
            scanPrepaid = 4;
            if (ScholarScan) return "Weakness found. Hits deal 1.5x damage for four actions.";
            int bonus = Knows(AdvancedSkill.ScanWeakness) ? (heroLevel + 1) / 2 : heroLevel >= 8 ? 2 : 1;
            scanBonus = ScanMatchup == ScanMatchup.Weak ? bonus + 1
                : ScanMatchup == ScanMatchup.Resistant ? Math.Max(1, bonus - 1) : bonus;
            return $"Weakness found. +{scanBonus} damage per hit. Maximum Faith is now {MaxFaith}.";
        }

        public bool CanArmAdvanced(AdvancedSkill skill) => CanUseCombatUtility && Knows(skill) &&
            !FaithSkillsDisabled && (skill != AdvancedSkill.ImprovisedWeapon || !ItemsDisabled) &&
            !advancedUsed.Contains(skill) && (skill == AdvancedSkill.FaultLine
                ? !IsBoss && !answeredAny && !faultLine && Faith >= 3
                : committedAdvanced == AdvancedSkill.None &&
                    skill is AdvancedSkill.DrivingStrike or AdvancedSkill.ImprovisedWeapon or AdvancedSkill.Offering);

        internal string AdvancedActiveCue(AdvancedSkill skill) =>
            committedAdvanced == skill || skill == AdvancedSkill.FaultLine && faultLine ? "Armed" :
            advancedUsed.Contains(skill) ? "Used" : null;

        public bool TryArmAdvanced(AdvancedSkill skill, Treasure item = default)
        {
            if (!CanArmAdvanced(skill) || skill == AdvancedSkill.ImprovisedWeapon && !AdvancedSkills.CanImprovise(item))
                return false;
            if (skill == AdvancedSkill.FaultLine)
            {
                SpendTreasureFaith(3);
                faultLine = true;
            }
            else
            {
                if (skill == AdvancedSkill.ImprovisedWeapon && ConsumeImprovisedItem?.Invoke(item) != true) return false;
                if (skill == AdvancedSkill.ImprovisedWeapon) committedItem = item;
                advancedUsed.Add(skill);
                committedAdvanced = skill;

            }
            return true;
        }

        public bool CanChooseAdvancedTier(QuestionDifficulty tier) =>
            (ShockRank == 0 || tier < (ShockRank == 2 ? QuestionDifficulty.Hard : QuestionDifficulty.VeryHard)) &&
            (committedAdvanced != AdvancedSkill.DrivingStrike || tier >= QuestionDifficulty.Hard);
        private int DrivingRisk => committedAdvanced == AdvancedSkill.DrivingStrike ? 1 : 0;

        private void StopScan()
        {
            scanActive = false;
            scanPrepaid = 0;
        }

        private void CompleteScanTurn()
        {
            if (!scanActive)
                return;
            if (scanPrepaid > 0)
                scanPrepaid--;
            else if (!ScholarScan && Faith > 0)
                PayFaith(1);
            if (scanPrepaid == 0 && (ScholarScan || Faith == 0))
                StopScan();
        }

        private void NoteShieldBlock(int amount, int roll)
        {
            if (amount > 0 && !advancedUsed.Contains(AdvancedSkill.Riposte) && roll < AdvancedChance(AdvancedSkill.Riposte))
                riposte = Math.Max(riposte, Math.Min(2, amount));
        }

        internal void NoteStatusCured()
        {
            if (Knows(AdvancedSkill.Deliverance) && !advancedUsed.Contains(AdvancedSkill.Deliverance))
                deliverance = true;
        }

        private int AdvancedAttackBonus(QuestionDifficulty tier, int roll, BoardRun run, ref int faithAward)
        {
            int tierBit = 1 << (int)tier;
            crossTiers = (crossTiers & tierBit) != 0 ? tierBit : crossTiers | tierBit;
            bool crossReady = crossTiers is 7 or 11 or 13 or 14 or 15;
            if (crossReady)
                crossTiers = tierBit;

            if (roll < AdvancedChance(committedAdvanced))
            {
                if (committedAdvanced == AdvancedSkill.DrivingStrike && tier >= QuestionDifficulty.Hard)
                    return DescribeBonus(AdvancedSkill.DrivingStrike, 3);

                if (committedAdvanced == AdvancedSkill.Offering && faithAward > 0)
                {
                    int offered = Math.Min(2, faithAward);
                    faithAward -= offered;
                    return DescribeBonus(AdvancedSkill.Offering, offered);
                }
            }
            if (scanActive && !ScholarScan)
            {
                if (ArmedSpecial == FearSpecial.CoverWeakSpot && PayForSpecial(run))
                {
                    LastAdvancedEffect = "The enemy covered its scanned weak spot.";
                    return 0;
                }
                return DescribeBonus(AdvancedSkill.ScanWeakness, scanBonus);
            }
            if (riposte > 0)
            {
                int stored = riposte;
                riposte = 0;
                advancedUsed.Add(AdvancedSkill.Riposte);
                return DescribeBonus(AdvancedSkill.Riposte, stored);
            }
            if (crossReady && !advancedUsed.Contains(AdvancedSkill.CrossReference) && roll < AdvancedChance(AdvancedSkill.CrossReference))
            {
                advancedUsed.Add(AdvancedSkill.CrossReference);
                return DescribeBonus(AdvancedSkill.CrossReference, 2);
            }
            if (faultLine && FearSpecials.StrikeAmount(ArmedSpecial) > 0 && roll < AdvancedChance(AdvancedSkill.FaultLine))
            {
                faultLine = false;
                advancedUsed.Add(AdvancedSkill.FaultLine);
                return DescribeBonus(AdvancedSkill.FaultLine, 2);
            }
            if (deliverance && tier >= QuestionDifficulty.Hard && roll < AdvancedChance(AdvancedSkill.Deliverance))
            {
                deliverance = false;
                advancedUsed.Add(AdvancedSkill.Deliverance);
                return DescribeBonus(AdvancedSkill.Deliverance, 2);
            }
            return 0;
        }

        private int DescribeBonus(AdvancedSkill skill, int damage)
        {
            ActivatedAdvancedSkill = skill;
            LastAdvancedEffect = $"{AdvancedSkills.Name(skill)} added {damage} damage.";
            return damage;
        }
    }
}
