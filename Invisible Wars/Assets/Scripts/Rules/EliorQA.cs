#if UNITY_EDITOR
using System;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal static void GuardianStrikeQA()
        {
            foreach(int face in new[]{1,4}){
                var b=new TriviaBattle(false,20,10,12,HeroOccupation.BibleScholar,1);
                b.Elior=new EliorState(1);b.RandomIndex=_=>face-1;
                int before=b.EnemyHealth;
                b.GuardianFinish(true,2,false);
                if(b.CompanionRoll==null||b.CompanionRoll.Face!=face||
                    b.GuardianStrikeDamage!=before-b.EnemyHealth||
                    (face==1?b.GuardianStrikeDamage!=0:b.GuardianStrikeDamage<=0))
                    throw new Exception("Guardian strike resolved damage / die "+face);
                b.EnemyHealth=0;b.CompanionRoll=null;b.GuardianStrikeDamage=0;
                b.GuardianFinish(true,2,false);
                if(b.CompanionRoll!=null||b.GuardianStrikeDamage!=0)
                    throw new Exception("Guardian attacked defeated target");
            }
            UnityEngine.Debug.Log("PASS guardian resolved hit/miss damage and no attack after hero victory");
        }
        public static void GuardianQA()
        {
            void Require(bool ok,string step){if(!ok)throw new Exception("Elior: "+step);}
            for(int level=1;level<=15;level++){
                var g=new EliorState(level);
                Require(g.HP==10+level*2&&g.Faith==level+3,"starting stats");
                g.Hurt(999);
                Require(!g.Order(GuardianOrder.Summon,9,false,false),"insufficient Faith");
                Require(g.Order(GuardianOrder.Summon,10,false,false)&&g.Ghost&&!g.Active&&g.Faith==0,"spirit");
                int hp=g.HP;
                Require(!g.Guard(4,true,0)&&!g.Answer(4,false,false,false)&&hp==g.HP,"inactive protection");
                Require(!g.Answer(3,true,false,true)&&g.Answer(3,true,true,false)&&g.Active&&g.Faith==4,"return");
                g.Hurt(999);
                g.Travel();
                Require(!g.Active&&g.HP==4,"travel");
                for(int i=0;i<12;i++)g.Travel();
                Require(g.HP==g.Max&&g.Active&&g.Faith==g.Cap/2,"passive revival");
                g.StartFight();
                for(int v=1;v<=4;v++){
                    int caught=0;
                    for(int i=0;i<100;i++)if(g.Guard(v,true,i))caught++;
                    Require(caught==25+v*10,"watchful guard");
                }
                if(level<2)continue;
                g.Answer(1,true,true,false); // level 2 revives with 2 Faith, earn the third
                g.Hurt(5);
                Require(g.Order(GuardianOrder.Restore,0,false,false)&&!g.Guard(4,true,0),"restore");
                g.EndRound();
                Require(!g.Order(GuardianOrder.Restore,0,false,false),"cooldown");
                if(level==15)Require(g.Rescue(5,5)&&!g.Active&&!g.Rescue(5,5),"intervention");
            }
            UnityEngine.Debug.Log("PASS Elior levels 1-15, revival, interception, recovery and intervention");
            TabletopCombatQA.Run();
            EliorTrials();
        }
    }
}
#endif
