#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEngine;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        public static void ArchaeologistRulesQA()
        {
            SwingingLogQA();CampaignEscortQA();ProvokingRoarQA();
        }
        public static void SwingingLogQA()
        {
            int hits=0,misses=0,awards=0;
            for(int seed=1;seed<=160;seed++){
                var t=new T(HeroOccupation.Archaeologist,10,0,new[]{new T.Spec(BasicEnemy.Warrior,4),new T.Spec(BasicEnemy.Bowman,4)},4,seed,new T.Balance());
                t.Connect(null,new BoardRun(seed){SimulationLevel=10});
                t.Defense=false;t.First=seed%2==0;t.NeedQuestion=true;
                foreach(var foe in t.Foes){foe.HP=foe.Max=100;foe.Guard=999;foe.Soak=1;foe.Evade=false;foe.Done=true;foe.Plan=T.Move.Hold;foe.Target=t.Hero;}
                int spent=t.Spent;bool correct=seed>1;int tier=1+seed%4;
                t.Resolve(S.Trap,tier,correct);
                if(t.Foes.Any(x=>x.HP!=100)||t.Spent-spent!=6||t.LogArmed!=correct)throw new Exception("Trap setup damaged, cost or armed incorrectly");
                if(!correct)continue;
                if(t.Options().Contains(S.Trap))throw new Exception("Stacked traps allowed");
                for(int step=0;step<5&&!t.LogPresentation;step++){
                    if(t.Defense)t.Resolve(S.Block,4,true);
                    int beforeQuestions=t.Questions,beforeSpent=t.Spent;
                    t.Next();
                    if(t.Questions!=beforeQuestions||t.Spent!=beforeSpent)throw new Exception("Automatic log charged or asked a question");
                }
                if(!t.LogPresentation||t.LogArmed||t.Defense||!t.NeedQuestion||t.LogWait!=3)throw new Exception("Missing automatic offensive release");
                if(t.LogFace==1){misses++;if(t.Foes.Any(x=>x.HP!=100))throw new Exception("Natural one hit");}
                else {hits++;if(t.Foes.Any(x=>x.HP!=100-(tier+1)))throw new Exception("Guard blocked log or soak applied incorrectly");}
                bool award=t.Events.Any(e=>e.text.StartsWith("All enemies stunned"));
                if(award)
                {
                    awards++;
                    bool first=t.Initiative.HeroFirst;
                    while(t.Round<5)
                    {
                        if(!t.Initiative.LogBanked||t.Initiative.HeroFirst!=first)throw new Exception("Log changed the current order");
                        t.Next();
                    }
                    if(t.Defense||!t.Initiative.LogWon||t.Initiative.LogBanked)throw new Exception("All-stunned initiative not awarded");
                    while(t.Round<9){if(!t.Initiative.HeroFirst)throw new Exception("Short log guarantee");t.Next();}
                    if(t.Initiative.LogWon)throw new Exception("Log won two rolls");
                }
            }
            int pitReleases=0,dodged=0;
            for(int seed=1;seed<=40;seed++){
                var t=new T(HeroOccupation.Archaeologist,10,0,new[]{new T.Spec(BasicEnemy.Warrior,4),new T.Spec(BasicEnemy.Bowman,4)},4,seed,new T.Balance());
                t.Connect(null,new BoardRun(seed){SimulationLevel=10});t.Defense=false;t.NeedQuestion=true;
                foreach(var foe in t.Foes){foe.HP=foe.Max=100;foe.Done=true;foe.Plan=T.Move.Hold;foe.Target=t.Hero;foe.Soak=0;}
                t.Resolve(S.Trap,4,true);
                var captive=t.Foes[0];
                captive.Card.SkillResistances=new[]{new SkillResistance{skill="Stun",points=100}};
                if(t.LogStunChance(captive,4)!=0)throw new Exception("Log ignored configured stun immunity");
                if(seed%2==0){captive.PitRound=t.Round;captive.PitReleaseOffense=999;t.Foes[1].HP=1;}
                else captive.Evade=true;
                t.Defense=true;t.First=true;t.Next();
                if(seed%2==0&&t.LogFace>1){
                    pitReleases++;
                    if(captive.InPit||captive.HP!=100||t.Focus!=captive||t.Finished)throw new Exception("Lone pit captive stalled or took log damage");
                }
                if(seed%2!=0&&t.LogFace==2){dodged++;if(captive.HP!=100)throw new Exception("Evasion did not avoid log");}
            }
            if(pitReleases==0||dodged==0)throw new Exception("Missing log isolation/evasion coverage");
            if(hits==0||misses==0||awards==0)throw new Exception("Log coverage incomplete");
            Debug.Log($"PASS Swinging Log: setup/no damage, 6 Faith once, automatic release/no extra question, Guard bypass, soak, natural one, cooldown, initiative; {hits} hits, {misses} misses, {awards} awards");
        }
    }
    public sealed partial class BoardPrototypeController
    {
        private int FindStunnedLogSeed(int count)
        {
            for(int seed=1;seed<=300;seed++){
                var t=new T(HeroOccupation.Archaeologist,6,0,ReviewGroup(count),4,seed,ruleset);
                t.Connect(null,new BoardRun(seed){SimulationLevel=6});t.Defense=false;t.First=true;t.NeedQuestion=true;t.Faith=t.MaxFaith;
                foreach(var foe in t.Foes){foe.HP=foe.Max=40;foe.Soak=1;foe.Guard=99;foe.Done=true;foe.Plan=T.Move.Hold;foe.Target=t.Hero;}
                t.Foes[0].Card.SkillResistances=new[]{new TriviaBattle.SkillResistance{skill="Stun",points=100}};
                t.Resolve(S.Trap,4,true);
                for(int step=0;step<6&&!t.LogPresentation;step++){if(t.Defense)t.Resolve(S.Block,4,true);t.Next();}
                if(t.LogPresentation&&t.LogTargets.Any(x=>x.Stun>0||x.StunPose))return seed;
            }
            throw new Exception("No real successful stun fixture");
        }
        private System.Collections.IEnumerator SwingingLogCheck()
        {
            TriviaBattle.SwingingLogQA();TriviaBattle.ProvokingRoarQA();
            foreach(int count in new[]{1,2,4}){
            reviewHero=HeroOccupation.Archaeologist;testSeed=count==1?40:FindStunnedLogSeed(count);ReviewFormation(count==1?2:count);
            var t=tactics;t.Defense=false;t.First=true;t.NeedQuestion=true;t.Faith=t.MaxFaith;
            foreach(var foe in t.Foes){foe.HP=foe.Max=40;foe.Soak=1;foe.Guard=99;foe.Done=true;foe.Plan=T.Move.Hold;foe.Target=t.Hero;}
            if(count==1)t.Foes[1].HP=0;
            t.Foes[0].Card.SkillResistances=new[]{new TriviaBattle.SkillResistance{skill="Stun",points=100}};
            NewPhase();tactic=S.Trap;t.Resolve(S.Trap,4,true);StartCoroutine(PlayTactics());
            while(playingMoves)yield return null;
            yield return "log-"+count+"-set";
            AdvanceTactics();
            int openingFrame=0;while(playingMoves)yield return ++openingFrame==31?"log-"+count+"-sweep":null;
            for(int phase=0;t.Defense&&phase<4;phase++){
                t.Resolve(S.Block,4,true);StartCoroutine(PlayTactics());
                while(playingMoves)yield return null;
                AdvanceTactics();
                int frame=0;while(playingMoves)yield return ++frame==31?"log-"+count+"-sweep":null;
            }
            if(t.LogArmed||t.Defense||!t.NeedQuestion)throw new Exception("No hero action after log");
            yield return "log-"+count+"-hero-action";
            }
            Debug.Log("PASS Swinging Log staged 1/2/4-target sweeps, actual Stun plus immunity, preserved hero action");
        }
    }
}
#endif
