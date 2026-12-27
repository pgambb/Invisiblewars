using System;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal sealed partial class Tactical
        {
            [Serializable]
            internal sealed class JudgmentData
            {
                public int level,faith,cooldown,targets,perLevel;
                public int minChance,maxChance,minExtension,maxExtension;
                public int[] chance,actions,bonus,extension;
                public int interruptionCap,pressureWeight,finishBonus,urgentPenalty;
                static string source;
                internal static JudgmentData Load()
                {
                    source??=Resources.Load<TextAsset>("Judgment/Ability").text;
                    var rules=JsonUtility.FromJson<JudgmentData>(source);
                    rules.Validate();
                    return rules;
                }
                internal int Chance(int rank,int tier,int delta)=>Math.Clamp(chance[rank]+bonus[tier-1]+delta*perLevel,minChance,maxChance);
                internal int Extension(int tier,int delta)=>Math.Clamp(extension[tier-1]+delta*perLevel,minExtension,maxExtension);
                internal void Validate()
                {
                    if(level<1||faith<0||targets<1||targets>4||cooldown<1||perLevel<0||
                        minChance<0||maxChance>100||minChance>maxChance||minExtension<0||maxExtension>100||minExtension>maxExtension||
                        new[]{chance,actions,bonus,extension}.Any(a=>a?.Length!=4)||actions.Any(n=>n<1||n>3)||
                        interruptionCap<0||interruptionCap>100||pressureWeight<0||finishBonus<0||urgentPenalty<0)
                        throw new ArgumentException("Invalid Chains of Judgment balance");
                }
            }
            JudgmentData judgment;
            internal JudgmentData Judgment=>judgment??=JudgmentData.Load();
            int nextJudgment;
            internal int ChainWait=>Math.Max(0,nextJudgment-Round);
            internal IEnumerable<Unit> ChainTargets()=>Living.Where(a=>!a.InPit&&!a.Bound).Take(Judgment.targets);
            internal int BindingChance(Unit a,int tier)=>Judgment.Chance(a.Data.Rank,tier,Level-a.Level);
            internal int BindingLimit(Unit a)=>Judgment.actions[a.Data.Rank];
            internal string ChainReason()
            {
                if(Class!=HeroOccupation.BibleScholar||Level<Judgment.level)return $"Requires Bible Scholar level {Judgment.level}.";
                if(Guardian?.Active!=true||Companion?.Alive!=true)return "Summon and fully restore Elior.";
                if(Guardian.Maintaining>0)return $"Elior is maintaining chains. Cooldown {ChainWait} rounds.";
                if(Guardian.Stunned||Companion.Stun>0)return "Elior is stunned.";
                if(Guardian.Restoring||Guardian.Spent||Guardian.Ordered||Guardian.Intercede||Guardian.Vigil>0||Guardian.Shelter)
                    return "Elior is committed to another order.";
                if(ChainWait>0)return $"Ready in {ChainWait} rounds.";
                if(Faith<Judgment.faith)return $"Requires {Judgment.faith} Faith.";
                return ChainTargets().Any()?null:"No eligible enemies.";
            }

            void CastJudgment(int tier,bool correct)
            {
                nextJudgment=Round+Judgment.cooldown;
                // The invocation uses this staff action even when nobody is caught.
                Guardian.Spent=true;
                foreach(var foe in ChainTargets())
                {
                    int turns=0;
                    if(correct&&rng.Next(100)<BindingChance(foe,tier))
                    {
                        turns=1;
                        int extension=Judgment.Extension(tier,Level-foe.Level);
                        while(turns<BindingLimit(foe)&&rng.Next(100)<extension)turns++;
                        foe.AngelicBinding=turns;
                        foe.Evade=false;
                        foreach(var ally in Foes)if(ally.ProtectedBy==foe)ally.ProtectedBy=null;
                    }
                    Log(Companion,foe,turns>0?"Chained · "+turns:correct?"Resisted":"Miss",Cue.Judgment);
                }
                SyncChains();
            }
            internal void SyncChains()
            {
                if(Guardian==null)return;
                bool interrupted=Finished||!Hero.Alive||!Guardian.Active||Guardian.Stunned||!Companion.Alive||Companion.Stun>0;
                int held=0;
                foreach(var a in Foes)
                {
                    if(interrupted||!a.Alive||a.InPit)a.AngelicBinding=0;
                    if(a.Chained)held++;
                }
                Guardian.Maintaining=held;
            }
            internal void ReleaseChains()
            {
                foreach(var a in Foes)a.AngelicBinding=0;
                SyncChains();
                if(Siege)UpdateSiegeHealth();
            }
            void SkipChainedAction(Unit a)
            {
                a.Done=true;
                if(Siege||a.Direct)a.AngelicBinding--;
                // Spend the scheduled action before releasing the final link. No attack, ward or cover proc.
                Hit(Companion,a,1,"Chains",
                    cover:false,cue:Cue.Skip,bypassProtection:true);
                SyncChains();
            }
            // A support turn can restore an already reserved strike. No extra
            // strike slot or additional question is created by cleansing.
            bool Rescuable(Unit a)=>a.Chained&&!a.Done&&a.Direct&&!a.NeedsCleanse&&
                Living.Any(h=>h.Pending&&h.Plan==Move.Cleanse&&h.Target==a&&h.Fear>=h.Cost);
            int BindingPressure(Unit a)=>(1+a.Data.Rank)*(a.AngelicBinding+1)+a.Level/3;
            Unit ChainRescue()=>Living.Where(a=>a.Chained&&!a.Done&&!a.NeedsCleanse)
                .OrderByDescending(BindingPressure).FirstOrDefault();
            void ConsiderInterruption(Unit actor,List<Unit> legal)
            {
                if(Guardian?.Maintaining is not >0||actor.Chained||actor.Data.Creature!=null||
                    !legal.Contains(Companion)||actor.Target==Companion||actor.NeedsCleanse)return;
                int score=Living.Where(a=>a.Chained).Sum(BindingPressure)*Judgment.pressureWeight;
                if(Companion.HP*3<=Companion.Max)score+=Judgment.finishBonus;
                if(Hero.HP*3<=Hero.Max)score-=Judgment.urgentPenalty;
                if(Living.Any(a=>a.Pending&&a.Plan==Move.Cleanse&&a.Target.Chained))score/=2;
                if(rng.Next(100)<Math.Min(score,Judgment.interruptionCap))actor.Target=Companion;
            }
        }
    }
}
