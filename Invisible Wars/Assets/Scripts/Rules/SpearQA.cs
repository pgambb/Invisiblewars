#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEngine;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        public static void SpearQA()
        {
            void Check(bool ok,string label){if(!ok)throw new Exception("Spear: "+label);}
            Check(!TreasureInventory.Description(Treasure.PiercingSpear).Contains("10 Faith")&&TreasureInventory.Description(Treasure.PiercingSpear).Contains("One use"),"player-facing consumption/cost");
            foreach(var hero in new[]{HeroOccupation.FutureWarrior,HeroOccupation.BibleScholar,HeroOccupation.Archaeologist,HeroOccupation.Minister,HeroOccupation.ProdigalSon})
            foreach(bool correct in new[]{false,true}){
                var run=new BoardRun(771);var pack=new TreasureInventory();pack.TryAdd(Treasure.PiercingSpear);
                var b=new TriviaBattle(true,100,30,0,hero,5);b.ConfigureHero(5,0,false,0);b.Inventory=pack;
                int initiative=0;b.RandomIndex=n=>n==6?(initiative++%2==0?5:0):n-1;
                b.StartTabletop(true,run,true);
                int cap=b.MaxFaith,faith=b.Faith;
                Check(pack.TryUse(Treasure.PiercingSpear,b,run),hero+" activation");
                Check(pack.Count(Treasure.PiercingSpear)==0&&b.PiercingSpear&&b.SpearStrikeBonus==2,"one-use charge");
                Check(b.MaxFaith==cap&&b.Faith==faith&&!b.CostsAttack(Treasure.PiercingSpear),"no Faith reservation/action cost");
                Check(!pack.TryUse(Treasure.PiercingSpear,b,run),"no second use");
                Check(b.TryCommitFaith(0),"normal attack commit");
                Check(b.PiercingSpear,"charge persists through question");
                b.ResolveTabletop(correct,QuestionDifficulty.Easy,run);
                Check(b.SpearResolved&&b.SpearSucceeded==correct&&!b.PiercingSpear,"consumed on success or wrong answer");
                Check(correct?b.EnemyHealth<100:b.EnemyHealth==100,"exact attack result");
            }
            foreach(bool correct in new[]{false,true}){
                var t=new Tactical(HeroOccupation.Archaeologist,10,0,new[]{new Tactical.Spec(BasicEnemy.Warrior,4),new Tactical.Spec(BasicEnemy.Bowman,4)},4,44,new Tactical.Balance());
                t.Connect(null,new BoardRun(44){SimulationLevel=10});t.Defense=false;t.NeedQuestion=true;
                foreach(var x in t.Foes){x.HP=x.Max=100;x.Guard=99;x.Soak=99;x.WardTier=3;x.WardRounds=3;x.Done=true;x.Plan=Tactical.Move.Hold;}
                t.PrepareBook();t.Book.piercingSpear=true;
                var target=t.Focus;target.ProtectedBy=t.Foes.First(x=>x!=target);
                int forecast=t.Preview(target,Tactical.Skill.Attack,1);
                Check(forecast>0,"formation forecast bypasses guard/soak");
                t.Resolve(Tactical.Skill.Attack,1,correct);
                Check(!t.Book.PiercingSpear&&t.Book.SpearResolved,"formation consumption");
                Check(correct?target.HP<100:target.HP==100,"formation damage");
                Check(target.WardTier==3,"ward bypass does not destroy ward");
                Check(t.Foes.Where(x=>x!=target).All(x=>x.HP==100),"no damage to unrelated targets");
            }
            foreach(var skill in new[]{Tactical.Skill.Prayer,Tactical.Skill.Trap,Tactical.Skill.FaultLine}){
                var t=new Tactical(skill==Tactical.Skill.Prayer?HeroOccupation.Minister:HeroOccupation.Archaeologist,10,0,new[]{new Tactical.Spec(BasicEnemy.Warrior,4),new Tactical.Spec(BasicEnemy.Bowman,4)},4,67,new Tactical.Balance());
                t.Learned=AdvancedSkill.FaultLine;
                t.Connect(null,new BoardRun(67){SimulationLevel=10});t.Defense=false;t.NeedQuestion=true;t.Hero.HP=10;t.Faith=t.MaxFaith;t.PrepareBook();t.Book.piercingSpear=true;
                foreach(var x in t.Foes){x.Done=true;x.Plan=Tactical.Move.Hold;}
                t.Resolve(skill,2,true);
                Check(t.Book.PiercingSpear&&!t.Book.SpearResolved,"non-attack preserves charge: "+skill);
            }
            foreach(var skill in new[]{Tactical.Skill.Fire,Tactical.Skill.Flurry}){
                var hero=skill==Tactical.Skill.Fire?HeroOccupation.BibleScholar:HeroOccupation.ProdigalSon;
                var t=new Tactical(hero,10,0,new[]{new Tactical.Spec(BasicEnemy.Warrior,4),new Tactical.Spec(BasicEnemy.Bowman,4)},4,89,new Tactical.Balance());
                t.Connect(null,new BoardRun(89){SimulationLevel=10});t.Defense=false;t.NeedQuestion=true;t.Faith=t.MaxFaith;t.PrepareBook();t.Book.piercingSpear=true;
                foreach(var x in t.Foes){x.HP=x.Max=100;x.Guard=x.Soak=99;x.WardTier=3;x.Done=true;x.Plan=Tactical.Move.Hold;}
                if(skill==Tactical.Skill.Flurry)t.Second=t.Foes.First(x=>x!=t.Focus);
                t.Resolve(skill,4,true);
                Check(!t.Book.PiercingSpear&&t.Foes.All(x=>x.HP<100),"multi-target charge: "+skill);
                Check(t.Events.Where(e=>e.from==t.Hero&&e.to.Id>=4&&e.cue is Tactical.Cue.Attack or Tactical.Cue.Cast).Count()==2,"one resolved hero hit per target: "+skill);
            }
            Debug.Log("PASS Spear: five heroes, zero Faith activation, single inventory consumption, persistent question charge, wrong answers, guard/soak/ward bypass, unrelated targets unchanged");
            ArchaeologistRulesQA();
        }
    }
}
#endif
