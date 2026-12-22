#if UNITY_EDITOR
using System;
using UnityEngine;
using H=InvisibleWars.HeroOccupation;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal sealed partial class Tactical
        {
            internal void CheckCleanse(){
                var patient=Foes[0];var medic=Foes[1];
                patient.Poison.Inflict(6,0);
                medic.Wait=0;medic.Fear=2;
                Begin();
                if(medic.Plan!=Move.Cleanse)throw new Exception("Did not plan cleanse");
                Enemies(S.Block,3,true);
                if(patient.Poison.Turns!=0||medic.Fear!=1)throw new Exception("Cleanse failed");
            }
            internal void CheckLethal(){
                Focus.Poison.Inflict(6,0);
                Focus.HP=1;Focus.Stun=1;
                Begin();
                Enemies(S.Block,3,true);
                if(Focus.HP!=0||Focus.Pending)throw new Exception("Poison kill failed");
            }
        }
        public static void SerpentQA(){
            void Check(bool ok,string m){if(!ok)throw new Exception("White Serpent "+m);}
            Tactical Group(int level,int rank,bool medic=false){
                var warrior=new Tactical.Spec(BasicEnemy.Warrior,5,rank);
                var group=medic?new[]{warrior,new Tactical.Spec(BasicEnemy.FalseProphet,5,0)}:new[]{warrior};
                var g=new EliorState(level);
                var t=new Tactical(H.BibleScholar,level,0,group,group.Length-1,31,new Tactical.Balance(),guardian:g);
                t.Connect(null,new BoardRun(123){SimulationLevel=level});
                t.Defense=false;t.NeedQuestion=true;t.First=true;t.Focus=t.Foes[0];t.Faith=10;g.Spent=true;
                t.Focus.HP=t.Focus.Max=50;t.Focus.Soak=2;t.Focus.WardTier=0;
                t.SetQuestion(S.Serpent);return t;
            }
            foreach(int level in new[]{1,3,6,10,15})for(int rank=0;rank<4;rank++)for(int v=1;v<=4;v++){
                var t=Group(level,rank);
                t.Resolve(S.Serpent,v,true);
                Check(t.Serpent!=null&&t.Serpent.Success,"cast "+level);
                Check(t.Focus.HP==50-(1+v+level/4),"damage "+level+" "+rank+" "+v+" "+t.Focus.HP);
                Check(t.Faith==5+v-1,"cost "+t.Faith);
                var venom=new Venom();
                var hit=new Coil(level,5,rank,v,2,false);
                hit.Effects(venom,false,()=>0);
                Check(hit.Poisoned&&hit.Stunned,"both");
                Check(venom.Tick(100)==1+(level-1)/5,"tick");
                hit.Effects(venom,true,()=>0);
                Check(!hit.Stunned&&(rank==3||!hit.Poisoned&&venom.Turns==3-rank),"repeat");
                for(int i=0;i<4;i++)venom.Tick(100);
                Check(venom.Tick(100)==0,"duration");
            }
            var standard=new Coil(5,5,0,4,0,false);
            Check(standard.Direct==8&&standard.Poison==75&&standard.Stun==45,"example");
            var high=new Coil(15,1,0,4,0,false);
            var low=new Coil(1,15,3,1,0,false);
            Check(high.Poison==95&&high.Stun==65&&low.Poison==5&&low.Stun==5,"limits");
            var immune=new Coil(6,6,2,2,0,true);
            immune.Effects(new Venom(),false,()=>0);
            Check(!immune.Poisoned&&immune.Stunned,"immune");
            var wrong=Group(6,0);
            wrong.Resolve(S.Serpent,3,false);
            Check(wrong.Focus.HP==50&&wrong.Faith==5&&wrong.SerpentWait>0,"failure");
            var expired=new TriviaAttempt(BibleQuestion.ConstructOutcome(QuestionDifficulty.Hard));
            expired.StartTimer(0);
            Check(expired.TryExpire(30)&&expired.HasTimedOut,"timer");
            var missed=Group(6,1);
            int start=missed.Round;
            missed.Resolve(S.Serpent,3,expired.IsCorrect);
            Check(missed.Faith==5&&missed.Focus.HP==50&&!missed.Serpent.Success,"timeout");
            missed.Round=start+2;Check(missed.SerpentWait==1,"lockout");
            missed.Round++;Check(missed.SerpentWait==0,"ready");
            var warded=Group(10,2);
            warded.Focus.WardTier=2;
            int predicted=warded.SnakePreview(warded.Focus,4).Direct;
            warded.Resolve(S.Serpent,4,true);
            Check(warded.Serpent.Loss==predicted&&warded.Focus.WardTier==0,"ward preview");
            var final=Group(15,3);
            final.Focus.HP=1;final.Resolve(S.Serpent,4,true);
            Check(final.Finished&&final.Focus.HP==0&&!final.Serpent.Poisoned&&!final.Serpent.Stunned,"lethal");
            Group(6,0,true).CheckCleanse();
            Group(6,0).CheckLethal();
            foreach(bool correct in new[]{false,true}){
                var b=new TriviaBattle(true,50,50,20,H.BibleScholar,3);
                b.ConfigureHero(7,8,false,0);
                int r=0;b.RandomIndex=n=>n==6&&++r%2==1?5:0;
                var run=new BoardRun(123);b.StartTabletop(true,run,true);
                Check(b.TryCommitFaith(1),"commit");
                b.ResolveTabletop(correct,QuestionDifficulty.VeryHard,run);
                Check(b.Serpent!=null&&b.Serpent.Success==correct&&b.Serpent.Loss==(correct?b.Serpent.Direct:0),"solo");
            }
            Check(InsightChance(1)==15&&InsightChance(15)==35,"passive endpoints");
            foreach(string clip in new[]{"OakStaff","BandedStaff"})
                foreach(string kit in new[]{"","Pack","Mantle","MantlePack"})
                    foreach(string part in new[]{"Release","Rod"})
                        Check(Resources.Load<Texture2D>("Serpent/"+clip+kit+part)!=null,clip+kit+part);
            foreach(int level in new[]{1,6,7,15}){
                var b=new TriviaBattle(false,50,50,20,H.BibleScholar,3);
                b.ConfigureHero(level,8,false,0);
                int calls=0;b.RandomIndex=n=>{calls++;return 0;};
                var key=new object();
                Check(b.RollInsight(new object(),QuestionDifficulty.Medium,4,true)==0,"tier");
                Check(b.RollInsight(key,QuestionDifficulty.Hard,4,true)==(level>=7?2:1),"rank "+level);
                b.RollInsight(key,QuestionDifficulty.Hard,4,true);
                Check(calls==1,"reroll");
            }
            Debug.Log("PASS White Serpent 80 combinations, venom, stun, cleanse, failure, solo, Discernment");
        }
    }
}
#endif
