using System;

namespace InvisibleWars
{
    internal enum TableReaction { Block, Dodge, Parry }
    internal enum TableAttackKind { Melee, Projectile, Area }

    public sealed partial class TriviaBattle
    {
        internal bool EnemyUsesRangedWeapon { get; set; }
        internal bool TableParry { get; private set; }
        internal bool LastTableParryAttempt { get; private set; }
        internal bool LastTableParried { get; private set; }
        internal bool LastParryCounterTriggered { get; private set; }
        internal int LastParryCounterDamage { get; private set; }
        private BasicEnemy? opponentType;
        private int initiativeReward;
        internal bool LastDisarmed { get; private set; }
        internal bool Disarming => Occupation == HeroOccupation.Archaeologist;
        internal string ParryLabel => Disarming ? "Disarm" : "Parry";
        internal int ParryProtection => Occupation == HeroOccupation.ProdigalSon
            ? 2 + Math.Min(1, Math.Max(0, WeaponUpgrade)) + (poweredDefense ? 1 : 0) : 3;

        // Positive resistance lowers the chance. Only the move type determines eligibility.
        internal static int ResistanceToParry(BasicEnemy? enemy) => enemy switch
        {
            BasicEnemy.Warrior or BasicEnemy.ArmedInfiltrator => 15,
            BasicEnemy.Overseer or BasicEnemy.Hewer or BasicEnemy.PossessedScout => 10,
            BasicEnemy.ScaffoldWrecker or BasicEnemy.RavineAmbusher or BasicEnemy.RopeCutter => 5,
            BasicEnemy.FutureThug or BasicEnemy.CampInfiltrator or BasicEnemy.ShepherdAmbusher => 0,
            BasicEnemy.Firebrand or BasicEnemy.PitchBearer => -5,
            BasicEnemy.Bowman or BasicEnemy.FalseGuide or BasicEnemy.FalseMessenger => -10,
            BasicEnemy.FalseProphet => -15,
            _ => 0
        };

        internal static int CounterRate(HeroOccupation hero, int defender, int attacker, int resistance, int bonus = 0)
        {
            int start = hero switch {
                HeroOccupation.ProdigalSon => 40, HeroOccupation.FutureWarrior => 30,
                HeroOccupation.Archaeologist => 20, HeroOccupation.BibleScholar => 10, _ => 0 };
            return start == 0 ? 0 : Math.Clamp(start + 3 * (defender - 1) - 2 * (attacker - 1)
                - resistance + bonus, 0, start + 40);
        }
        internal int ReactionChance => CounterRate(Occupation, heroLevel, level, ResistanceToParry(opponentType),
            poweredDefense && Occupation == HeroOccupation.ProdigalSon ? 10 : 0);
        internal int LastParryChance { get; private set; }
        internal int LastParryPercentRoll { get; private set; } = -1;
        internal int EnemyAccuracyBonus => Math.Min(2, level / 6);
        internal int ParryWeaponDamage => 2 + Math.Max(0, WeaponUpgrade);

        internal static TableAttackKind AttackKindFor(FearSpecial move, bool rangedWeapon) => move switch
        {
            FearSpecial.RangingShot or FearSpecial.PinningShot or FearSpecial.ShieldPin or
            FearSpecial.CriticalShot or FearSpecial.VenomArrow or FearSpecial.RainingArrows or
            FearSpecial.HailOfStones or FearSpecial.FallingDebris or FearSpecial.CargoNet or
            FearSpecial.PitchToss or FearSpecial.ChainSnare => TableAttackKind.Projectile,
            FearSpecial.WaterWave or FearSpecial.Undertow or
            FearSpecial.CinderWave or FearSpecial.VenomThorns or FearSpecial.FrostGale or
            FearSpecial.StormField or FearSpecial.LightningStorm or FearSpecial.LightningStormII or
            FearSpecial.ChillingRain or FearSpecial.ChillingRainII or FearSpecial.AshShower or
            FearSpecial.Flamethrower or FearSpecial.FieryFurnace or FearSpecial.DeepFreeze or
            FearSpecial.AccusingVoice or FearSpecial.FirebrandCharge => TableAttackKind.Area,
            _ => rangedWeapon ? TableAttackKind.Projectile : TableAttackKind.Melee
        };
        internal TableAttackKind IncomingAttackKind => AttackKindFor(TableMove, EnemyUsesRangedWeapon);
        internal bool CanTableDodge => !Gathering && IncomingAttackKind != TableAttackKind.Projectile;
        internal bool CanTableParry => !Gathering && Occupation != HeroOccupation.Minister && TableMove != FearSpecial.VeilOfConfusion && IncomingAttackKind == TableAttackKind.Melee &&
            (!Disarming || FearSpecials.StrikeAmount(TableMove) > 0);
        internal string TableReactionName => TableParry ? ParryLabel : TableDodge ? "Dodge" : BasicBlockName;

        internal bool TrySelectTableReaction(TableReaction reaction)
        {
            if (!Tabletop || !EnemyAction || Turn != BattleTurn.AttackQuestion || IsFinished ||
                CounterCommitted || classReaction || reaction == TableReaction.Dodge && !CanTableDodge ||
                reaction == TableReaction.Parry && !CanTableParry) return false;
            TableParry = reaction == TableReaction.Parry;
            TableDodge = reaction == TableReaction.Dodge;
            return true;
        }

        // Also enforce restrictions at resolution: fixtures or stale selection must not bypass them.
        internal void NormalizeTableReaction()
        {
            if (!CanTableParry) TableParry = false;
            if (!CanTableDodge) TableDodge = false;
            if (TableParry) TableDodge = false;
        }
        private bool RollReaction()
        {
            LastParryChance = ReactionChance;
            LastParryPercentRoll = RollDie(100) - 1;
            return LastParryPercentRoll < LastParryChance;
        }

        private void ResolveDisarm(bool correct)
        {
            if (!correct || !TableParry || !Disarming || !CanTableParry || !RollReaction()) return;
            LastDisarmed = true;
            IncomingWeapon = Math.Max(0, IncomingWeapon - FearSpecials.StrikeAmount(TableMove));
            EnemyStrike = ordinaryEnemyStrike;
            TableMove = FearSpecial.None;
        }

        private void ResetParryResult()
        {
            LastDisarmed = LastTableParryAttempt = LastTableParried = LastParryCounterTriggered = false;
            LastParryCounterDamage = LastParryChance = 0;
            LastParryPercentRoll = -1;
        }

        private string ResolveParryCounter(int tier)
        {
            if (LastDisarmed) return " Disarmed. Ordinary weapon strike only.";
            if (!LastTableParried || WarriorHealth <= 0 || EnemyHealth <= 0) return "";
            bool counter = RollReaction();
            string result = $" Parry counter {LastParryChance}%, roll {LastParryPercentRoll}.";
            if (!counter) return result;
            initiativeReward = Math.Max(0, tier - 2);
            LastParryCounterTriggered = true;
            int damage = Math.Max(1, ParryWeaponDamage - (poweredDefense ? 1 : 0));
            // Bypass Guard, charging soak and armor, but retain spirit resistance and temporary rampart HP.
            if (SpiritResists) damage = (damage + 1) / 2;
            int absorbed = Math.Min(damage, RampartHealth);
            RampartHealth -= absorbed;
            LastRampartBlock = absorbed;
            LastParryCounterDamage = Math.Min(Frogs == null ? EnemyHealth : Frogs[Target].Hp, damage - absorbed);
            EnemyHealth -= LastParryCounterDamage;
            LastEnemyHitDamage = LastParryCounterDamage;
            return result + $" Parry counter deals {LastParryCounterDamage} HP" + (absorbed > 0 ? $"; rampart absorbs {absorbed}" : "") + ".";
        }
    }
}
