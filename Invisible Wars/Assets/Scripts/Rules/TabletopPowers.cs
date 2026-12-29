using System;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        private bool poweredDefense, poweredAttack, disruptingBlow, prayerUsed;
        private int braceDelay;
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
        internal bool TrialRewards, FixedProvisionTrial;
#endif
        internal int ProvisionRecovery(int maximum, int roll)
        {
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
            if (FixedProvisionTrial) return roll;
#endif
            return TreasureInventory.ProvisionRecovery(maximum, roll);
        }

        internal int TableReward(QuestionDifficulty tier)
        {
            int gain = (int)tier;
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
            if (TrialRewards && gain >= 2) gain += MaxFaith / 20;
#endif
            return EarnCombatFaith ? Math.Clamp(gain, 0, Math.Max(0, MaxFaith - Faith)) : 0;
        }
        internal bool PowerCommitted => poweredAttack || disruptingBlow;
        internal string CommittedPowerName => disruptingBlow ? Disruption.Name : PowerStrike.Name;
        internal bool PowerDefenseCommitted => poweredDefense;
        internal bool OffensivePath => FirstAdvancedSkill != AdvancedSkill.HoldTheLine;
        internal int PowerLevel => Occupation == HeroOccupation.Minister ? 10 :
            Occupation == HeroOccupation.ProdigalSon ? (OffensivePath ? 8 : 10) : 5;
        internal int PowerDefenseLevel => Occupation is HeroOccupation.BibleScholar or HeroOccupation.Psalmist ? 1 :
            Occupation == HeroOccupation.ProdigalSon && OffensivePath ? 10 : 5;

        internal HeroAbility PowerStrike => PowerStrikeFor(Occupation);

        internal static HeroAbility PowerStrikeFor(HeroOccupation hero) => hero switch
        {
            HeroOccupation.Minister => new HeroAbility("Prayers of the Righteous", 12, "Once per fight. Add 7 to 10 damage on a hit."),
            HeroOccupation.FutureWarrior => new HeroAbility("Sword of Truth II", 7, "Add 4 to 7 damage on a hit."),
            HeroOccupation.ProdigalSon => new HeroAbility("Breaking Strike", 8, "Add 5 to 8 damage and ignore physical soak."),
            HeroOccupation.Archaeologist => new HeroAbility("Shattering Lash", 7, "Add 3 to 6 damage and bypass physical soak."),
            _ => new HeroAbility("Word of Power", 8, "Add 5 to 8 damage on a hit.")
        };
        internal HeroAbility Disruption => new HeroAbility("Disrupting Blow", 2, "On a hit remove up to 2 personal Fear. No stun or World Fear drain.");
        internal HeroAbility PowerDefense => PowerDefenseFor(Occupation, heroLevel);

        internal static HeroAbility PowerDefenseFor(HeroOccupation hero, int level) => hero switch
        {
            HeroOccupation.Psalmist => new HeroAbility("Harmonic Barrier", 1, "On a correct Block, absorb 2 additional attack damage total this defense phase. Stacks with Song of Refuge."),
            HeroOccupation.Minister => new HeroAbility("Greater Shield", 6, "Absorb a heavy hit on a correct answer."),
            HeroOccupation.FutureWarrior => new HeroAbility("Brace", 3, "Reinforce Block. Lose 5 seconds on your next question."),
            HeroOccupation.ProdigalSon => new HeroAbility("Redirect", 2, "Melee Parry with more protection and higher counter chance. Counter damage reduced by 1."),
            HeroOccupation.Archaeologist => new HeroAbility("Whip Guard", 4, "Disarm a melee power attack with additional protection, even if the disarm roll fails."),
            _ => new HeroAbility("Steady Mind", level >= 2 ? 3 : 2, "Strengthen Staff Block on a correct answer.")
        };

        internal bool CanPowerStrike(bool disrupt) => Playtest && Tabletop && !IsFinished && !EnemyAction &&
            Turn == BattleTurn.ChooseAction && Journey == JourneyQuiz.None && !IsAngelTrial &&
            (disrupt ? LeadershipCombat && heroLevel >= (OffensivePath ? 5 : 10) && localFear > 0 :
                heroLevel >= PowerLevel && !prayerUsed) &&
            Faith >= (disrupt ? Disruption : PowerStrike).Cost && !IsFaithAbilityLocked((disrupt ? Disruption : PowerStrike).Name);

        internal bool TryPowerStrike(bool disrupt)
        {
            if (!CanPowerStrike(disrupt) || !TryCommitFaith(0)) return false;
            disruptingBlow = disrupt;
            poweredAttack = !disrupt;
            if (poweredAttack && Occupation == HeroOccupation.Minister) prayerUsed = true;
            CommittedFaith = (disrupt ? Disruption : PowerStrike).Cost;
            PayFaith(CommittedFaith);
            return true;
        }
        internal int HitBonus => TableStrikeBonus + SpearStrikeBonus + (poweredAttack ? 3 : 0);
        private int StrikePower(QuestionDifficulty tier) => !poweredAttack ? 0 : (int)tier + (Occupation switch
        {
            HeroOccupation.Minister => 7, HeroOccupation.FutureWarrior => 4,
            HeroOccupation.Archaeologist => 3, _ => 5
        });
        private int StrikeSoak => (spearAttack || piercingSpear && !EnemyAction) ? 0 : poweredAttack && Occupation is (HeroOccupation.ProdigalSon or HeroOccupation.Archaeologist) ? 0 : EnemySoak;

        internal bool OffersPowerDefense => !Gathering && Tabletop && Playtest && !IsFinished && EnemyAction && !CounterCommitted &&
            Turn == BattleTurn.AttackQuestion && heroLevel >= PowerDefenseLevel &&
            (!classReaction || poweredDefense) &&
            (Occupation is not (HeroOccupation.ProdigalSon or HeroOccupation.Archaeologist) || CanTableParry);
        internal bool CanPowerDefend => OffersPowerDefense && !classReaction && Faith >= PowerDefense.Cost &&
            !IsFaithAbilityLocked(PowerDefense.Name);
        internal bool TryPowerDefense()
        {
            if (!CanPowerDefend) return false;
            PayFaith(PowerDefense.Cost);
            classReaction = poweredDefense = true;
            TableDodge = false;
            TableParry = Occupation is HeroOccupation.ProdigalSon or HeroOccupation.Archaeologist;
            return true;
        }
        private int PowerProtection(int tier) => Occupation switch
        {
            HeroOccupation.Psalmist => 2,
            HeroOccupation.Minister => 4 + tier,
            HeroOccupation.FutureWarrior => 2 + tier / 2,
            HeroOccupation.BibleScholar => heroLevel >= 2 ? 2 : 1,
            HeroOccupation.Archaeologist => (tier + 1) / 2,
            _ => 0
        };
    }
}
