#if UNITY_EDITOR
using System;
using System.Linq;
using H=InvisibleWars.HeroOccupation;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        public static void CompanionQA()
        {
            void Check(bool ok,string label){if(!ok)throw new Exception("Companion QA "+label);}
            for(int tier=1;tier<=4;tier++)
            {
                int i=tier-1;
                Check(RangedLoss(H.ProdigalSon,3,4,tier,false)==new[]{4,4,2,1}[i],"braced");
                Check(RangedLoss(H.Archaeologist,3,4,tier,false)==new[]{4,3,0,0}[i],"armed");
                Check(RangedLoss(H.BibleScholar,3,4,tier,true)==new[]{2,1,0,0}[i],"shield");
                for(int face=1;face<=4;face++)
                {
                    var a=new AllyRoll(face,tier,1,1,0);
                    Check(a.Hit==(face>1&&face+i>=4)&&a.Critical==(face+i>=6),"die");
                }
            }
            Check(!new AllyRoll(1,4,15,1,3).Hit,"natural one");
            Check(new AllyRoll(2,2,1,1,1).Damage(2,0)==2,"pressure accuracy only");
            Check(HeroOccupations.HealingPrayerRecovery(15,100,4)==90,"max heal");
            for(int l=1;l<=15;l++){
                Check(HeroOccupations.Action(H.Minister,1,l).Cost==5+3*((l-1)/3),"price");
                Check(AllyPower(l)==(l<4?2:l<13?3:4),"power");
            }
            foreach(bool correct in new[]{true,false}){
                var run=new BoardRun(543);
                var b=new TriviaBattle(false,25,1,14,H.Minister,1);
                b.ConfigureHero(1,0,false,0);
                int init=0;
                b.RandomIndex=s=>s==6&&init++%2==0?5:0;
                b.StartTabletop(true,run,true);
                Check(!b.EnemyAction&&b.TryCommitFaith(1),"commit");
                b.ResolveTabletop(correct,QuestionDifficulty.VeryHard,run);
                Check(b.EnemyHealth==25&&b.WarriorHealth==(correct?7:1)&&b.Faith==(correct?12:9),"solo prayer "+b.WarriorHealth+"/"+b.Faith);
            }
            var guard=new TriviaBattle(false,20,12,2,H.Archaeologist,1);
            guard.ConfigureFearRank(FearRank.Minion);
            guard.AssignFearMoves(BasicEnemy.Warrior,BoardChapter.Genesis,5);
            Check(guard.ProjectileGuard==1&&guard.ThrowBlocked(1)&&!guard.ThrowBlocked(4),"physical projectile");
            guard.AssignFearMoves(BasicEnemy.FutureThug,BoardChapter.Genesis,5);
            Check(guard.ProjectileGuard==0,"unshielded");
            var g=new EliorState(1);
            g.HP--;g.Faith--;g.SetLevel(5);g.SetLevel(5);
            Check(g.HP==g.Max-1&&g.Faith==g.Cap-1,"Elior promotion once");
            GuardianStrikeQA();
            Tactical.CheckContacts();
            UnityEngine.Debug.Log("PASS companion dice, ranged defense, progression, prayer and melee pressure");
        }
        internal sealed partial class Tactical
        {
            internal static void CheckContacts()
            {
                var specs=Enumerable.Range(0,4).Select(_=>new Spec(BasicEnemy.FutureThug,1)).ToArray();
                var t=new Tactical(H.FutureWarrior,4,0,specs,3,129,new Balance());
                t.Hero.Max=t.Hero.HP=100;
                for(int pass=0;pass<2;pass++){
                    t.contacts.Clear();
                    int pool=0;
                    for(int i=0;i<4;i++){
                        var x=t.Foes[i];
                        x.Target=t.Hero;x.Strike=3;x.Damage=6;x.Card.TableMove=FearSpecial.None;
                        x.Card.EnemyUsesRangedWeapon=pass==1&&i==1;
                        t.IncomingHit(x,S.Block,1,true,ref pool);
                        int expected=pass==0?i:Math.Max(0,i-1);
                        if(x.Card.EnemyStrike!=3+expected)throw new Exception("Pressure "+pass+"/"+i);
                    }
                }
                // Full blocks still establish pressure; repeated swings are not extra attackers.
                t.contacts.Clear();t.Hero.HP=100;
                int blockedPool=0;
                for(int i=0;i<4;i++){
                    var x=t.Foes[i];x.Target=t.Hero;x.Strike=0;x.Damage=1;x.Card.TableMove=FearSpecial.None;x.Card.EnemyUsesRangedWeapon=false;
                    t.IncomingHit(x,S.Block,4,true,ref blockedPool);
                    if(x.Card.EnemyStrike!=i||t.Hero.HP!=100)throw new Exception("Blocked melee pressure "+i);
                }
                if(t.Pressure(t.Hero,t.Foes[0])!=3||t.Pressure(t.Hero,t.Foes[3])!=3)throw new Exception("Distinct attacker pressure");
                t.contacts.Clear();t.Contact(t.Foes[0],t.Hero);t.Contact(t.Foes[0],t.Hero);
                if(t.Pressure(t.Hero,t.Foes[0])!=0||t.Pressure(t.Hero,t.Foes[1])!=1||t.Pressure(t.Foes[0],t.Foes[1])!=0)throw new Exception("Pressure attacker/target isolation");
                var m=new Tactical(H.Minister,3,0,specs,3,11,new Balance());
                m.Connect(null,new BoardRun(112));
                m.Hero.HP=1;m.Faith=5;m.Defense=false;m.NeedQuestion=true;
                m.SetQuestion(S.Prayer);m.Level=4;
                int hp=m.Focus.HP;
                m.Resolve(S.Prayer,3,true);
                if(m.Hero.HP<=1||m.Focus.HP!=hp||m.Spent!=5||m.Faith!=2)throw new Exception("Healing prayer level boundary");
            }
        }
    }
}
#endif
