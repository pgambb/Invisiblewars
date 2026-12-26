using System;
using System.Collections.Generic;
using System.Linq;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal sealed partial class Tactical
        {
            int logTier,logReadyRound;
            internal bool LogArmed=>logTier>0;
            internal int LogWait=>Math.Max(0,logReadyRound-Round);
            internal bool LogPresentation;
            internal int LogFace,LogStrike;
            internal readonly List<Unit> LogTargets=new();
            internal int LogPower(int tier)=>tier+2;
            internal int LogStunChance(Unit target,int tier)=>Math.Clamp(tier*10+2*(Level-target.Level)-new[]{0,10,15,20}[target.Data.Rank]-Math.Max(target.Card.ResistanceTo("Stun"),target.Card.ResistanceTo("Trap")),0,65);
            internal int LogDodge(Unit target)=>target.Stun>0||target.NeedsCleanse?0:Math.Max(target.Card.PilfererEvasion,target.Evade?2:0);
            void SetLog(int tier,bool correct)
            {
                if(correct){int gain=Math.Min(MaxFaith-Faith,Math.Max(0,tier-1-(Hero.Curse>0?1:0)));Faith+=gain;Recovered+=gain;logTier=tier;Log(Hero,Hero,"Log set - releases next offensive phase",Cue.LogSetup);}
                else Log(Hero,Hero,"Trap setup failed",Cue.LogSetup);
            }
            void ReleaseLog()
            {
                if(Defense||!LogArmed)return;
                int tier=logTier;logTier=0;logReadyRound=Round+3;
                LogPresentation=true;Events.Clear();LogTargets.Clear();
                LogTargets.AddRange(Living.Where(x=>!x.InPit));
                LogFace=rng.Next(1,7);LogStrike=LogFace+2;
                var stunned=new HashSet<Unit>();
                foreach(var target in LogTargets)
                {
                    int dodge=3+LogDodge(target);
                    if(LogFace==1||LogStrike<dodge){Log(Hero,target,LogFace==1?"Log missed":"Dodged log",Cue.LogStrike);continue;}
                    int dealt=Hit(Hero,target,Math.Max(0,LogPower(tier)-target.Soak),"Swinging log",false,Cue.LogStrike);
                    if(dealt>0&&target.Alive&&rng.Next(100)<LogStunChance(target,tier))
                    {
                        bool pending=target.Pending;
                        Cancel(target);
                        if(!pending)target.Stun=Math.Max(1,target.Stun);
                        target.StunPose=true;stunned.Add(target);
                        Log(Hero,target,"Stunned by log",Cue.Skip);
                    }
                }
                if(stunned.Count>0&&Living.Any()&&Living.All(x=>stunned.Contains(x)||x.Stun>0||x.NeedsCleanse)){
                    Initiative.BankLog();
                    Log(Hero,Hero,$"All enemies stunned - hero first from round {Initiative.NextRoll}",Cue.Skip);
                }
                Report=string.Join(" / ",Events.Select(e=>e.to.Name+" "+e.text));
                if(Siege)UpdateSiegeHealth();
                CompleteEncounter();
                if(!Finished&&!Living.Any(x=>!x.InPit))foreach(var captive in Living)captive.PitRound=captive.PitReleaseOffense=0;
                if(!Finished&&(!Focus.Alive||Focus.InPit))Focus=Living.First(x=>!x.InPit);
            }
        }
    }
}
