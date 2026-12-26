using System;
using System.Linq;
using System.Collections.Generic;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal sealed partial class Tactical
        {
            internal enum Host { Ordinary, Possessed, Spirit, Fallen }
            internal static Host HostFor(Spec spec)
            {
                if(spec.Rank==3)return spec.HostOverride==Host.Possessed?Host.Possessed:Host.Fallen;
                if(spec.HostOverride.HasValue)return spec.HostOverride.Value;
                if(spec.Creature!=null)return spec.Creature=="UncleanSpirit"?Host.Spirit:Host.Ordinary;
                return Host.Possessed;
            }

            int nextCast;
            internal int CastWait=>Math.Max(0,nextCast-Round);
            internal bool CanBind(Unit x)=>x?.Data!=null&&x.Alive&&!x.InPit&&!x.Bound&&
                HostFor(x.Data) is Host.Possessed or Host.Spirit;
            internal IEnumerable<Unit> CastTargets()
            {
                var first=OffensiveTarget(Focus);
                if(!CanBind(first))yield break;
                yield return first;
                var other=Foes.FirstOrDefault(x=>x.Id==first.Id+1&&CanBind(x))??
                    Foes.FirstOrDefault(x=>x.Id==first.Id-1&&CanBind(x));
                if(other!=null)yield return other;
            }
            internal int CastChance(Unit x,int tier)=>!CanBind(x)?0:Math.Clamp(
                (x.Data.Rank switch{0=>90,1=>70,2=>45,_=>20})+5*(tier-1)+2*(Level-x.Level),0,95);
            internal int CastDuration(Unit x,int tier)=>x.Data.Rank==3?1:Strike(tier,Skill.CastOut)>=2*x.Guard?3:2;

            void Banish(int tier,bool correct)
            {
                nextCast=Round+4;
                foreach(var x in CastTargets().ToArray())
                {
                    if(!correct||rng.Next(100)>=CastChance(x,tier))
                    {
                        Log(Hero,x,correct?"Resisted":"Miss",Cue.CastMiss);
                        continue;
                    }
                    int turns=CastDuration(x,tier);
                    Cancel(x);
                    x.Plan=Move.Hold;x.Target=null;x.Cost=0;x.Power=FearSpecial.None;
                    if(Taunter==x)ClearTaunt();
                    foreach(var ally in Foes)
                    {
                        if(ally.ProtectedBy==x)ally.ProtectedBy=null;
                        if(ally.Target==x&&ally!=x)Cancel(ally);
                    }
                    x.ProtectedBy=null;
                    x.WardTier=x.WardRounds=x.Stun=0;
                    x.NeedsCleanse=x.StunPose=x.Empowered=false;
                    x.StoredGuard=x.Guard;x.Guard=0;x.Evade=false;
                    x.BanishTurns=x.BanishTotal=turns;
                    Log(Hero,x,"Cast Out · "+turns,Cue.Banish);
                }
            }
            void TickBanishment()
            {
                foreach(var x in Foes.Where(x=>x.Alive&&x.Bound))
                {
                    if(--x.BanishTurns!=0)continue;
                    x.Guard=x.StoredGuard;
                    Log(x,x,"Returned",Cue.ReturnSpirit);
                }
            }
        }
    }
}
