#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEngine;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
using H=InvisibleWars.HeroOccupation;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        public static void ProvokingRoarQA()
        {
            int checks=0;
            void Check(bool ok,string name){checks++;if(!ok)throw new Exception("Provoking Roar: "+name);}
            T Fight(H hero=H.ProdigalSon,int seed=42){
                var t=new T(hero,8,0,new[]{new T.Spec(BasicEnemy.Warrior,6,1,T.Role.Guardian),
                    new T.Spec(BasicEnemy.Warrior,6,0,T.Role.Guardian),new T.Spec(BasicEnemy.FalseProphet,6,0,T.Role.Mender),
                    new T.Spec(BasicEnemy.Bowman,6,0,T.Role.Archer)},4,seed,new T.Balance(),
                    guardian:hero==H.BibleScholar?new EliorState(8):null,escort:hero==H.ProdigalSon?new T.Escort():null);
                Check(t.ProvokingRoarEnabled,"natural planning enabled by default");
                t.Connect(null,new BoardRun(seed){SimulationLevel=8});
                foreach(var x in t.Foes){x.HP=x.Max=200;x.Guard=1;x.Soak=0;x.Fear=x.Cap=20;x.Done=true;x.Wait=0;x.NeedsCleanse=false;x.WardTier=x.WardRounds=0;x.ProtectedBy=null;x.Plan=T.Move.Hold;x.Target=t.Hero;}
                t.Defense=false;t.NeedQuestion=true;t.Focus=t.Foes[0];t.Faith=t.MaxFaith;
                return t;
            }
            void Roar(T t,bool correct=false,int tier=1){
                t.Defense=t.NeedQuestion=true;var a=t.Focus=t.Foes[0];a.Done=false;a.Plan=T.Move.Taunt;a.Target=t.Hero;a.Cost=5;
                t.Resolve(S.Block,tier,correct);
            }
            var d=Fight();int enemyFear=d.Foes[0].Fear,hp=d.Hero.HP;
            Roar(d);Check(d.Taunter==d.Foes[0]&&d.TauntTurns==2,"activation and duration");
            Check(d.Foes[0].Fear==enemyFear-5&&d.RoarWait(d.Foes[0])==4&&d.Hero.HP==hp,"cost cooldown no damage");
            Check(!d.ApplyRoar(d.Foes[1])&&d.Taunter==d.Foes[0],"cannot replace or stack");
            d.Defense=false;Check(!d.CanSelectEnemy(d.Foes[1])&&d.CanSelectEnemy(d.Foes[0]),"selection lock");
            d.Focus=d.Foes[1];d.Second=d.Foes[2];d.Pin=d.Foes[3];d.Resolve(S.Flurry,4,true);
            Check(d.Focus==d.Foes[0]&&d.Second==null&&d.TauntTurns==1,"flurry and one offensive turn");
            Check(d.Events.Where(e=>e.from.Id<4&&e.to.Id>=4&&e.cue is T.Cue.Attack or T.Cue.Swing).All(e=>e.to==d.Foes[0]),"hero and angels obey lock");
            d.Defense=true;d.Resolve(S.Block,1,false);Check(d.TauntTurns==1,"defense does not consume duration");
            d.Defense=false;d.Resolve(S.Attack,1,false);Check(d.Taunter==null&&d.TauntImmunity==1,"miss consumes second offense and grants immunity");
            Check(!d.ApplyRoar(d.Foes[1]),"chain taunt immunity");d.Resolve(S.Attack,1,false);
            Check(d.TauntImmunity==0,"one full offensive immunity turn");
            d.Foes[0].Done=false;d.Foes[0].Wait=0;d.Round+=3;Check(!d.CanRoar(d.Foes[0]),"cooldown round three");
            d.Round++;Check(d.CanRoar(d.Foes[0]),"cooldown round four");
            d=Fight();Roar(d,true,4);Check(d.Taunter==null&&d.RoarWait(d.Foes[0])==4,"ranked resistance still spends activation");
            d=Fight();d.ApplyRoar(d.Foes[0]);d.Foes[0].HP=0;Check(d.Taunter==null&&d.TauntImmunity==1,"death ends taunt");
            d=Fight();d.ApplyRoar(d.Foes[0]);d.Foes[0].PitRound=d.Round+1;Check(d.Taunter==null&&d.TauntImmunity==1,"untargetable ends taunt");
            d=Fight();d.ApplyRoar(d.Foes[0]);d.Book.HarmfulStatuses(d.Board).Single(x=>x.Name=="Taunted").Clear();
            Check(d.Taunter==null&&d.TauntImmunity==1&&d.CanSelectEnemy(d.Foes[1]),"remove status clears entire party");
            d.AfterSupply(true);Check(d.TauntImmunity==1,"cleansing supply preserves following offensive immunity");
            d=Fight();d.ApplyRoar(d.Foes[0]);d.AfterSupply();Check(d.TauntTurns==2,"nonoffensive supply preserves duration");
            d=Fight(H.BibleScholar);d.ApplyRoar(d.Foes[0]);d.Focus=d.Foes[1];d.Resolve(S.Fire,4,true);
            Check(d.Foes.All(x=>x.HP<x.Max)&&d.TauntTurns==1,"genuine AOE bypass");
            d=Fight(H.BibleScholar);d.ApplyRoar(d.Foes[0]);d.Focus=d.Foes[1];d.Resolve(S.Serpent,4,true);
            Check(d.CoilTarget==d.Foes[0],"serpent target");
            d=Fight(H.BibleScholar);d.ApplyRoar(d.Foes[0]);Check(d.Issue(GuardianOrder.Cleanse)&&d.Taunter==null,"guardian cleanse");
            d=Fight(H.Minister);d.ApplyRoar(d.Foes[0]);d.Hero.HP-=4;d.Resolve(S.Prayer,4,true);
            Check(d.Hero.HP>d.Hero.Max-4&&d.TauntTurns==2,"healing does not consume offensive duration");
            d=Fight(H.Archaeologist);d.ApplyRoar(d.Foes[0]);Check(d.DeployField()&&d.TauntTurns==2,"fieldcraft unaffected");
            bool pit=false,rebuke=false;
            for(int seed=1;seed<=30&&(!pit||!rebuke);seed++){
                if(!pit){d=Fight(H.Archaeologist,seed);d.Learned=AdvancedSkill.FaultLine;d.ApplyRoar(d.Foes[0]);d.Resolve(S.FaultLine,4,true);pit=d.Foes[0].PitRound>0; if(pit)Check(d.Taunter==null,"successful Fault Line breaks taunt");}
                if(!rebuke){d=Fight(H.BibleScholar,seed);var a=d.Foes[0];d.Defense=true;a.Plan=T.Move.Taunt;a.Target=d.Hero;a.Cost=5;a.Done=false;int before=a.Fear;d.Resolve(S.Rebuke,1,true);rebuke=d.Rebuke==T.RebukeResult.Interrupted;if(rebuke)Check(d.Taunter==null&&a.Fear==before,"Rebuke interrupts before cost");}
            }
            Check(pit&&rebuke,"pit and rebuke coverage");
            d=Fight();var tank=d.Foes[0];var guard=d.Foes[1];tank.ProtectedBy=guard;
            Check(!T.CanGuard(tank,guard)&&T.CanGuard(d.Foes[2],tank),"no circular guarding");
            d.ApplyRoar(tank);d.Defense=false;d.Resolve(S.Attack,4,true);
            Check(d.Taunter==tank&&guard.HP<guard.Max,"guard does not inherit taunt");
            d=Fight();d.ProvokingRoarEnabled=false;d.First=false;d.Next();
            Check(!d.Foes.Any(x=>x.Plan==T.Move.Taunt),"unfinished Roar excluded from normal gameplay");
            int protects=0,heals=0,wards=0,casts=0;
            for(int seed=1;seed<=100;seed++){
                d=Fight(seed:seed);tank=d.Foes[0];d.ApplyRoar(tank);tank.HP=100;d.First=false;d.Next();
                protects+=d.Foes.Count(x=>x.Plan==T.Move.Protect&&x.Target==tank);
                heals+=d.Foes.Count(x=>x.Plan==T.Move.Mend&&x.Target==tank);
                d=Fight(seed:seed);tank=d.Foes[0];d.ApplyRoar(tank);d.First=false;d.Next();if(tank.WardTier>0)wards++;
                d=Fight(seed:seed);d.First=false;d.Next();casts+=d.Foes.Count(x=>x.Plan==T.Move.Taunt);
            }
            Check(protects>0&&heals>0&&wards>0&&casts>0,"natural planning and coordinated support");
            Debug.Log($"PASS Provoking Roar: {checks} checks; planning samples {casts} roars, {protects} guards, {heals} heals, {wards} shields. Forced fixtures are not live-frequency estimates.");
            CampaignEscortQA();
        }
    }
}
#endif
