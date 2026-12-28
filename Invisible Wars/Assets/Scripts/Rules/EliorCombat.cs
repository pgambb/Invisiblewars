using System;
using System.Linq;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal EliorState Elior;
        internal string GuardianEvent;
        internal int GuardianStrikeDamage;
        internal bool GuardianCaught;
        internal bool GuardianOrderReady(GuardianOrder order,BoardRun run,out string reason)
        {
            reason=Elior.Reason(order,Faith,WarriorHealth<HeroMaxHealth,HarmfulStatuses(run).Count>0);
            return reason==null;
        }
        internal bool Issue(GuardianOrder order,BoardRun run)
        {
            var harmful=HarmfulStatuses(run);
            if(!Elior.Order(order,Faith,WarriorHealth<HeroMaxHealth,harmful.Count>0))return false;
            if(order==GuardianOrder.Summon)PayFaith(10);
            if(order==GuardianOrder.Touch)WarriorHealth=Math.Min(HeroMaxHealth,WarriorHealth+(HeroMaxHealth+2)/5);
            if(order==GuardianOrder.Cleanse)harmful[0].Clear();
            return true;
        }
        int GuardianIntercept(int damage,int value,bool correct)
        {
            if(Elior?.Active!=true||damage<=0)return damage;
            if(Elior.Shelter)damage=Math.Max(0,damage-2);
            if(ChapterWave==null&&damage>0&&Elior.Guard(value,correct,RollDie(100)-1))
            {
                GuardianCaught=true;
                if(correct&&IncomingAttackKind==TableAttackKind.Projectile)
                    damage=Math.Min(damage,RangedLoss(Occupation,EnemyStrike,IncomingWeapon,value,true));
                GuardianEvent="Intercede −"+Elior.Hurt(damage);
                return 0;
            }
            return damage;
        }

        int GuardianRescue(int damage)
        {
            if (ChapterWave != null || Elior?.Rescue(damage, WarriorHealth + TemporaryHealth) != true) return damage;
            GuardianEvent = "Heaven's Intervention";
            return WarriorHealth + TemporaryHealth - 1;
        }

        void GuardianFinish(bool correct,int value,bool aided)
        {
            var g=Elior;
            if(g==null||WarriorHealth<=0)return;
            if(!LastTableDefense&&g.Stunned){g.Stunned=false;GuardianEvent="Stunned · action lost";}
            else if(g.Active&&g.Maintaining==0&&!LastTableDefense&&!g.Spent&&EnemyHealth>0)
            {
                if(g.AutoRestore())GuardianEvent="Heavenly Restoration";
                else if(correct)
                {
                    bool contact=LastEnemyHitDamage>0&&!FireAttempt&&Serpent==null&&!RangedAttack&&!LastImprovisedItem.HasValue;
                    CompanionRoll=new AllyRoll(RollDie(4),value,heroLevel,TableGuard,contact?1:0);
                    int n=Math.Min(EnemyHealth,ThroughRampart(CompanionRoll.Damage(AllyPower(heroLevel),EnemySoak)));
                    GuardianStrikeDamage=n;EnemyHealth-=n;GuardianEvent="Staff Strike −"+n;
                }
            }
            if(g.Answer(value,correct,LastTableDefense,aided))GuardianEvent="Manifested";
            if(actionsLeft==1)g.EndRound();
        }

        internal sealed partial class Tactical
        {
            internal EliorState Guardian;
            internal Unit Companion;
            internal void AddGuardian(EliorState state)
            {
                if(state==null||Class!=HeroOccupation.BibleScholar)return;
                Guardian=state;state.SetLevel(Level);state.StartFight();
                Companion=Actor(1,"Elior",state.Max,Level);
                Friends.Add(Companion);SyncGuardian();
            }
            internal void SyncGuardian()
            {
                if(Guardian==null)return;
                Guardian.SetLevel(Level);
                Companion.Max=Guardian.Max;Companion.HP=Guardian.HP;
                Companion.Cap=Guardian.Cap;Companion.Fear=Guardian.Faith;
                Companion.Stun=Guardian.Stunned?1:0;Companion.Level=Level;Companion.Done=!Guardian.Active;
                SyncChains();
                Companion.Name=Guardian.Ghost?"Elior · Spirit":"Elior";
            }
            internal bool Issue(GuardianOrder order)
            {
                Book.SyncFormation(this);
                bool curse=order==GuardianOrder.Cleanse&&Hero.Curse>0;
                if(curse)
                {
                    if(!Guardian.Order(order,Faith,false,true))return false;
                    Hero.Curse=0;
                }
                else if(!Book.Issue(order,Board))return false;
                Spent+=Faith-Book.Faith;Faith=Book.Faith;Hero.HP=Book.WarriorHealth;
                SyncGuardian();
                return true;
            }
            bool GuardianHit(Unit source,Unit target,int damage,int value,bool correct)
            {
                var g=Guardian;
                if(g?.Active!=true)return false;
                bool catchHit=g.Maintaining==0&&target==Hero&&damage>0&&g.Guard(value,correct,rng.Next(100));
                if(target!=Companion&&!catchHit)return false;
                if(catchHit&&correct&&source.Card.IncomingAttackKind==TableAttackKind.Projectile)
                    damage=Math.Min(damage,RangedLoss(Class,source.Strike,source.Damage,value,true));
                int n=g.Hurt(damage);
                SyncGuardian();
                Log(source,Companion,(catchHit?"Watchful Guard":"Staff Block")+" −"+n+(g.Active?"":" · Fallen"),Cue.Block);
                if(!correct)source.Fear=Math.Min(source.Cap,source.Fear+1);
                return true;
            }
            void FinishGuardian(int value,bool correct,bool aided)
            {
                var g=Guardian;
                if(g==null||!Hero.Alive)return;
                SyncChains();
                if(NeedQuestion&&!Defense&&g.Stunned){g.Stunned=false;Log(Companion,Companion,"Stunned · action lost",Cue.Skip);}
                else if(NeedQuestion&&!Defense&&g.Active&&g.Maintaining==0&&!g.Spent&&Living.Any())
                {
                    if(g.AutoRestore()){SyncGuardian();Log(Companion,Companion,"Heavenly Restoration",Cue.Renew);}
                    else if(correct)
                    {
                        var target=OffensiveTarget(Focus);
                        Independent(Companion,target,value,AllyPower(Level),0,"Staff Strike");
                    }
                    else Log(Companion,Focus,"Miss",Cue.Swing);
                }
                if(NeedQuestion&&g.Answer(value,correct,Defense,aided))
                {SyncGuardian();Log(Companion,Companion,"Manifested",Cue.Manifest);}
                if(!First)g.EndRound();
                SyncGuardian();
            }
        }
    }
}
