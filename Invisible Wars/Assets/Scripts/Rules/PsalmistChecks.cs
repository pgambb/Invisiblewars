#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEngine;
using H=InvisibleWars.HeroOccupation;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        // This entry point never opens a live campaign or creates a question.
        public static void SelahChecks()
        {
            Tactical.CheckPerformance();
            string temp=Path.Combine(Path.GetFullPath("../work"),"save-check-"+Guid.NewGuid().ToString("N"));
            foreach(H hero in Enum.GetValues(typeof(H)))
            {
                var store=new CampaignSaveStore(Path.Combine(temp,hero.ToString()));
                for(int v=1;v<=CampaignCheckpoint.CurrentVersion;v++)
                {
                    var save=new CampaignCheckpoint {
                        version=v,id=Guid.NewGuid().ToString("N"),name="Synthetic",chapter="Genesis",
                        occupation=hero.ToString(),health=HeroOccupations.MaxHealth(hero),faith=hero==H.Psalmist?6:1,
                        encounterSeed=123,inventory=Array.Empty<CampaignCheckpoint.ItemStack>(),usedQuestions=Array.Empty<string>()
                    };
                    store.Write(save);
                }
                var saves=store.List(out bool skipped);
                if(skipped||saves.Count!=CampaignCheckpoint.CurrentVersion||
                    saves.Any(save=>!save.TryRead(out _,out var id,out _)||id!=hero||save.faith!=(hero==H.Psalmist?6:1)))
                    throw new Exception("Save round trip failed "+hero);
                Debug.Log("SELAH SAVE "+hero+" "+saves.Count+" versions");
            }
            for(int i=0;i<63;i++)
                if(!Resources.Load<AudioClip>("PrototypeAudio/SelahVoice/"+i))throw new Exception("Missing narration "+i);
            for(int i=1;i<=6;i++)if(!Resources.Load<Texture2D>("Story/SelahOrigin"+i))throw new Exception("Missing scene "+i);
            Debug.Log("SELAH PASS");
        }
        internal sealed partial class Tactical
        {
#if UNITY_EDITOR
            internal void ReviewActiveSong(S song,int rounds)
            {
                performance.Song=song;performance.Life=rounds;
            }
            internal void PrepareFinaleReview()
            {
                performance.Notes=5;performance.FirstNote=false;
            }
#endif
            internal static void CheckPerformance()
            {
                void Require(bool valid,string label){if(!valid)throw new Exception(label);}
                Tactical Encounter(H hero,int level,int seed,int count=2,int hp=-1)
                {
                    var squad=Enumerable.Range(0,count).Select(i=>new Spec(BasicEnemy.Warrior,Math.Max(1,level-3))).ToArray();
                    return new Tactical(hero,level,BoardChapter.Genesis,squad,4,seed,new Balance(),hp);
                }
                Require((int)H.Psalmist==5&&H.FutureWarrior==0&&(int)H.ProdigalSon==4,"id");
                for(int l=1;l<=15;l++){
                    var z=Encounter(H.Psalmist,l,42);
                    Require(z.Hero.Max==9+l*2&&z.MaxFaith==9+l*3&&z.Faith==6,"progression "+l);
                    Require(z.Armor.HP==GearPiece.Durability(0),"full starting armor "+l);
                    z.Faith=z.MaxFaith;
                    foreach(var song in Psalmist.Songs)
                        if(song.Id!=S.Finale&&song.Id!=S.Breath)
                            Require((z.SongReason(song.Id)==null)==(l>=song.Level),"unlock "+l+" "+song.Name);
                    Require(z.SongReason(S.Breath)!=null,"no opening ultimate");
                }
                foreach(int level in new[]{12,13}){
                    var trial=Encounter(H.Psalmist,level,42);
                    trial.Defense=false;trial.First=true;trial.NeedQuestion=true;trial.Focus=trial.Foes[0];
                    trial.performance.Notes=5;trial.performance.FirstNote=false;
                    int fp=trial.Faith;
                    Require(trial.Cost(S.Finale)==0,"Free Finale");
                    trial.Resolve(S.Finale,1,false);
                    Require(trial.Faith==fp&&trial.Notes==(level>=13?5:4)&&trial.Foes.All(x=>x.before==x.HP),"Finale miss");
                    if(level==13){
                        trial.FinishPerformance(S.Finale,1,false,true);
                        Require(trial.Notes==4,"Unbroken Praise protects only the first miss");
                    }
                }
                var t=Encounter(H.Psalmist,15,42);
                var p=t.performance;var a=t.Foes[0];var b=t.Foes[1];
                a.HP=b.HP=a.Max=b.Max=40;
                p.Song=S.Refuge;p.Life=2;p.Notes=4;
                Require(t.SongLabel(S.Refuge).Contains("Active · 2")&&!t.SongLabel(S.JudgmentSong).Contains("Active"),"Refuge count");
                t.PrepareRefuge();
                Require(t.Shelter(2)==0&&t.Shelter(3)==1&&p.Energy==3,"Refuge pool attribution");
                t.PrepareRefuge();t.Shelter(1);
                Require(p.Energy==4,"Reprisal ready");t.Defense=false;t.First=true;
                t.FinishPerformance(S.Attack,4,false,true);Require(p.Energy==4&&p.Notes==4,"miss and grace");
                a.before=41;t.Focus=a;
                t.FinishPerformance(S.Attack,4,true,true);Require(a.HP==38&&p.Energy==0,"Reprisal amount");
                p.Energy=4;t.PlaySong(S.JudgmentSong,1,true);Require(p.Energy==0,"replacement");
                Require(!t.SongLabel(S.Refuge).Contains("Active")&&t.SongLabel(S.JudgmentSong).Contains("Active · 3"),"Judgment count");
                t.PlaySong(S.Chorus,4,true);t.FinishPerformance(S.Chorus,4,true,true);
                Require(b.HP==40,"delayed choir");
                t.FinishPerformance(S.Attack,4,true,true);Require(b.HP==38,"choir pulse");
                t.PlaySong(S.Finale,4,true);t.FinishPerformance(S.Finale,4,true,true);
                Require(p.Notes==0&&b.HP==33,"Finale");
                p.Notes=3;t.Faith=30;
                Require(t.SongReason(S.Breath)==null,"ultimate ready");t.PlaySong(S.Breath,4,true);
                t.FinishPerformance(S.Breath,4,true,true);Require(p.Notes==5&&t.SongReason(S.Breath)!=null,"ultimate spent");
                int activations=0;
                for(int seed=0;seed<100;seed++){
                    t=Encounter(H.Psalmist,14,seed,2,10);
                    p=t.performance;a=t.Foes[0];b=t.Foes[1];a.HP=b.HP=40;
                    t.Hero.Max=36;
                    t.Hit(a,t.Hero,1,"to 25%");
                    Require(!p.EmergencyUsed,"strict quarter");
                    t.Hit(a,t.Hero,1,"cross");
                    Require(p.EmergencyUsed,"opportunity");
                    if(p.NextBand!=0){
                        activations++;
                        Require(a.HP==33&&b.HP==35&&p.Barrier==4&&p.NextBand==t.Round+4,"source");
                    }
                    int hp=a.HP;t.Round+=5;t.Hero.HP=10;t.Hit(a,t.Hero,3,"repeat");
                    Require(hp==a.HP,"no second roll");
                }
                Require(activations>0&&activations<100,"both chance branches");
                t=Encounter(H.Psalmist,10,1,2,4);
                t.Hit(t.Hero,t.Hero,1,"self");Require(!t.performance.EmergencyUsed,"ignore self");
                t.Hit(t.Foes[0],t.Hero,1,"hostile");Require(t.performance.EmergencyUsed,"low entry");
                t=Encounter(H.Psalmist,10,1,2,4);t.Hit(t.Foes[0],t.Hero,4,"lethal");
                Require(!t.performance.EmergencyUsed,"ignore lethal");
                Debug.Log("SELAH RULES PASS, L14 "+activations+"/100");
                foreach(H hero in Enum.GetValues(typeof(H))){
                    int wins=0,questions=0;
                    for(int i=0;i<24;i++){
                        t=Encounter(hero,1+i%15,1000+i,1+i%4);
                        for(int step=0;step<150&&!t.Finished;step++){
                            if(!t.Defense)t.Focus=t.Living.First();
                            t.Resolve(t.Defense?S.Block:S.Attack,4,true);
                            if(!t.Finished)t.Next();
                        }
                        Require(t.Finished&&t.Hero.HP>=0&&t.Faith>=0,"unresolved "+hero+" "+i);
                        if(t.Won)wins++;
                        questions+=t.Questions;
                    }
                    Debug.Log($"SELAH REGRESSION {hero} {wins}/24 wins {questions} questions");
                }
            }
        }
    }
}
#endif
