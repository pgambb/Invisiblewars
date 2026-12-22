using System;
using System.Linq;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal static int InsightChance(int level)=>Math.Min(35,14+level+(level>=10?3:0)+(level>=15?3:0));
        internal static string InsightName(int level)=>level>=7?"Discernment II":"Discernment";
        internal int Insight {get;private set;}
        object lastInsight;
        internal int RollInsight(object attempt,QuestionDifficulty difficulty,int count,bool eligible){
            if(attempt==lastInsight)return Insight;
            lastInsight=attempt;
            Insight=0;
            if(!eligible||Occupation!=HeroOccupation.BibleScholar||difficulty<QuestionDifficulty.Hard||
                count<3||WrongChoicesToRemove>0||GiftHalvesChoices||IsAngelTrial||Journey!=JourneyQuiz.None)return 0;
            if(RollDie(100)<=InsightChance(heroLevel))Insight=heroLevel>=7?2:1;
            return Insight;
        }

        internal sealed class Venom
        {
            internal int Turns,Damage;
            internal void Inflict(int level,int rank){
                if(Turns>0)return;
                Turns=4-rank;Damage=1+(level-1)/5;
            }
            internal int Tick(int hp){
                if(Turns<=0||hp<=0)return 0;
                Turns--;return Math.Min(Damage,hp);
            }
            internal string Hint=>$"Poison · {Damage} HP before each action, even while stunned. {Turns} turns left. Cleansed by enemy support or at combat end.";
        }
        internal sealed class Coil
        {
            internal const int Cost=5;
            internal const string Description="Three bites and a crush on one enemy. Soak applies once. Poison lasts 4/3/2/1 turns by rank. Can stun for one turn. Two-round cooldown.";
            internal readonly int Direct,Poison,Stun,Rank,Level;
            internal int Loss;
            internal bool Poisoned,Stunned,Success;
            internal Coil(int level,int enemy,int rank,int tier,int soak,bool immune,int ward=0){
                Level=level;Rank=rank;
                int resistance=new[]{0,10,15,20}[rank];
                Direct=Math.Max(0,3+tier+Math.Min(3,level/4)-soak);
                if(ward>0&&Direct>0)Direct=Math.Max(1,(Direct*(4-ward)+2)/4);
                Poison=immune?0:Math.Clamp(35+10*tier-5+3*level-2*enemy-resistance,5,95);
                Stun=Math.Clamp(15+new[]{5,10,20,30}[tier-1]+2*(level-enemy)-resistance,5,65);
            }
            internal string Forecast=>$"{Direct} DMG\nPoison "+(Poison==0?"Immune":Poison+"%")+$" · Stun {Stun}%";
            internal void Effects(Venom venom,bool stunned,Func<int> roll){
                int p=roll(),s=roll();
                Poisoned=p<Poison&&venom.Turns==0;
                if(Poisoned)venom.Inflict(Level,Rank);
                Stunned=s<Stun&&!stunned;
            }
        }
        [Serializable] internal sealed class VenomProfile { public bool poisonImmune=false,poisonType=false; }
        static readonly System.Collections.Generic.Dictionary<string,bool> venomProfiles=new();
        internal static bool PoisonProof(string id){
            if(string.IsNullOrEmpty(id))return false;
            if(venomProfiles.TryGetValue(id,out bool proof))return proof;
            var data=Resources.Load<TextAsset>("Encounters/"+id);
            var p=data?JsonUtility.FromJson<VenomProfile>(data.text):null;
            return venomProfiles[id]=p!=null&&(p.poisonImmune||p.poisonType);
        }
        internal bool ImmuneToPoison;
        internal readonly Venom[] Venoms={new(),new(),new()};
        internal readonly int[] PoisonLoss=new int[3];
        internal Coil Serpent;
        internal int CoilTarget;
        int nextSerpent;
        internal int SerpentWait=>Math.Max(0,nextSerpent-RoundNumber);
        internal Coil SnakePreview(int tier)=>new(heroLevel,level,(int)(fearRank??(IsBoss?FearRank.ChapterBoss:FearRank.Minion)),tier,piercingSpear?0:EnemySoak,ImmuneToPoison);
        int ApplyCoil(){
            int hp=Frogs==null?EnemyHealth:Frogs[Target].Hp;
            Serpent.Loss=Math.Min(hp,Serpent.Direct);
            EnemyHealth-=Serpent.Loss;
            if(hp>Serpent.Loss){
                Serpent.Effects(Venoms[CoilTarget],EnemyStunTurns>0,()=>RollDie(100)-1);
                if(Serpent.Stunned)EnemyStunTurns=1;
            }
            return Serpent.Loss;
        }
        void PoisonBeforeAction(){
            int selected=Target;
            for(int i=0;i<(Frogs?.Length??1);i++){
                int loss=Venoms[i].Tick(Frogs==null?EnemyHealth:Frogs[i].Hp);
                if(loss==0)continue;
                if(Frogs!=null)Target=i;
                EnemyHealth-=loss;PoisonLoss[i]+=loss;
            }
            if(Frogs!=null&&EnemyHealth>0)Target=Frogs[selected].Hp>0?selected:Array.FindIndex(Frogs,f=>f.Hp>0);
        }
        internal sealed partial class Tactical
        {
            internal Coil Serpent;
            internal Unit CoilTarget;
            int nextSerpent;
            internal int SerpentWait=>Math.Max(0,nextSerpent-Round);
            internal Coil SnakePreview(Unit x,int tier,bool preview=true)=>new(Level,x.Level,x.Data.Rank,tier,SpearReady(Skill.Serpent)?0:x.Soak,
                x.Card.ImmuneToPoison,preview&&!SpearReady(Skill.Serpent)?x.WardTier:0);
            void Constrict(int tier,bool correct){
                nextSerpent=Round+3;CoilTarget=Focus;
                Serpent=SnakePreview(Focus,tier,false);
                Serpent.Success=correct;
                if(!correct){Log(Hero,Focus,"White Serpent failed",Cue.Coil);return;}
                var x=Focus;
                Serpent.Loss=Hit(Hero,x,Serpent.Direct,"White Serpent",false,Cue.Coil);
                if(x.Alive){
                    Serpent.Effects(x.Poison,x.Stun>0||x.NeedsCleanse,()=>rng.Next(100));
                    if(Serpent.Stunned){
                        if(First&&!x.Done)Cancel(x);
                        else if(!First)x.Stun=1;
                        else Serpent.Stunned=false;
                        x.StunPose=Serpent.Stunned;
                    }
                }
                int gain=Math.Min(MaxFaith-Faith,Math.Max(0,tier-1-(Hero.Curse>0?1:0)));
                Faith+=gain;Recovered+=gain;
            }
            void PoisonFormation(){
                foreach(var x in Foes){
                    int loss=x.Poison.Tick(x.HP);
                    if(loss==0)continue;
                    if(x.HP==loss)Cancel(x);
                    x.HP-=loss;
                    Log(Hero,x,"Poison −"+loss,Cue.Venom);
                }
            }
        }
    }
}
