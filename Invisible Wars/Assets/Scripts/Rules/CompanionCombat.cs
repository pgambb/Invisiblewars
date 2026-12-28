using System;
using System.Collections.Generic;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal sealed class AllyRoll
        {
            internal readonly int Face, TierBonus, Training, OrderBonus, Pressure, HitAt, CriticalAt;
            internal int Total=>Face+TierBonus+Training+Pressure+OrderBonus;
            internal bool Hit=>Face!=1 && Total>=HitAt;
            internal bool Critical=>Hit && Total>=CriticalAt;
            internal string Result=>Critical?"Critical":Hit?"Hit":"Miss";
            internal string LogDetails => $"face={Face} tierBonus={TierBonus} training={Training} pressure={Pressure} " +
                $"orderBonus={OrderBonus} total={Total} hitAt={HitAt} criticalAt={CriticalAt} result={Result}";
            internal AllyRoll(int face,int tier,int level,int guard,int pressure,int orderBonus=0)
            {
                Face=face;
                TierBonus=tier-1;
                Training=level>=15?2:level>=7?1:0;OrderBonus=orderBonus;
                Pressure=Math.Clamp(pressure,0,3);
                HitAt=3+Math.Max(1,guard);
                CriticalAt=HitAt+2;
            }
            internal int Damage(int power,int soak,int bonus=0)=>
                Hit?Math.Max(0,power*(Critical?2:1)+bonus-soak):0;
        }
        internal AllyRoll CompanionRoll;
        internal static int AllyPower(int level)=>level>=13?4:level>=4?3:2;
        internal bool PrayerAttempt;
        internal int PrayerGain;
        private int aidTier;
        internal int ProjectileGuard=>!IsBoss && opponentType==BasicEnemy.Warrior
            ? (fearRank is FearRank.Lieutenant or FearRank.SubBoss?2:1):0;
        internal bool ThrowBlocked(int tier)=>!piercingSpear&&ProjectileGuard>0&&tier+HitBonus<TableGuard+ProjectileGuard;
        internal static int RangedLoss(HeroOccupation hero,int strike,int damage,int tier,bool shield)
        {
            if(shield||hero==HeroOccupation.FutureWarrior)
                return Math.Min(damage,Math.Max(damage-4,Math.Max(0,strike-tier)));
            if(hero==HeroOccupation.Minister)return damage;
            if(hero==HeroOccupation.ProdigalSon)
                return tier<3?damage:Math.Min(damage,Math.Max(0,(damage+1)/2-(tier-3)+Math.Max(0,strike-tier)));
            if(tier==1)return damage;
            if(tier==2)return Math.Min(damage,Math.Max(1,damage-1+Math.Max(0,strike-3)));
            return Math.Min(damage,Math.Max(0,strike-tier));
        }

        internal sealed partial class Tactical
        {
            internal AllyRoll CompanionRoll;
            internal readonly Dictionary<Unit,AllyRoll> Rolls=new();
            readonly Dictionary<Unit,HashSet<Unit>> contacts=new();
            internal int PressuredAttacks,PressurePoints;
            int Pressure(Unit target)=>contacts.TryGetValue(target,out var attackers)?Math.Min(3,attackers.Count):0;
            int Pressure(Unit target,Unit attacker)=>contacts.TryGetValue(target,out var attackers)?Math.Min(3,attackers.Count-(attackers.Contains(attacker)?1:0)):0;
            void Contact(Unit attacker,Unit target)
            {
                if(!contacts.TryGetValue(target,out var attackers))contacts[target]=attackers=new HashSet<Unit>();
                attackers.Add(attacker);
            }
            void Independent(Unit actor,Unit target,int tier,int power,int bonus,string label,Command order=Command.None)
            {
                CompanionRoll=new AllyRoll(rng.Next(1,5),tier,Level,target.Guard,Pressure(target),order==Command.Press?1:0);
                Rolls[actor]=CompanionRoll;
                if(!CompanionRoll.Hit){Log(actor,target,label+" Miss",Cue.Swing);return;}
                int damage=CompanionRoll.Damage(power,order==Command.Judgment?0:target.Soak,bonus);
                var chapterBattle=target.Card;
                if(chapterBattle?.EscortFight==this){
                    damage=Math.Min(target.HP,chapterBattle.ThroughRampart(chapterBattle.SpiritResists?(damage+1)/2:damage));
                    chapterBattle.EnemyHealth-=damage;
                    if(order==Command.Disrupt&&damage>0){
                        if(chapterBattle.Frogs==null)chapterBattle.localFear=Math.Max(0,chapterBattle.localFear-2);
                        else {var frog=chapterBattle.Frogs[chapterBattle.Target];frog.Fear=Math.Max(0,frog.Fear-2);}
                    }
                }
                if(Hit(actor,target,damage,label+(CompanionRoll.Critical?" critical":""))>0)
                    Contact(actor,target);
            }
            static int GroupHit(Unit target,int strike,int power,bool critical,int bonus=0,int lower=0)=>
                strike<Math.Max(1,target.Guard-lower)?0:Math.Max(0,power*(critical?2:1)+bonus-target.Soak);
        }
    }
}
