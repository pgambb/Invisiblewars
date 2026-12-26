using System;
using System.Collections.Generic;
using System.Linq;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal sealed partial class Tactical
        {
            internal const int RoarCost=5,RoarDuration=2,RoarCooldown=4;
            // Can be disabled explicitly by isolated balance fixtures.
            internal bool ProvokingRoarEnabled=true;
            readonly Random roarRoll;
            readonly Dictionary<Unit,int> roarReady=new();
            Unit taunter,focusBeforeRoar,pinBeforeRoar;
            internal void SelectFocus(Unit target)
            {
                if(!CanSelectEnemy(target))return;
                Focus=target;
                // An explicit defensive selection during the lock becomes the new preference.
                if(Taunter!=null&&Defense)focusBeforeRoar=target;
            }
            int tauntTurns,tauntImmunity,offensiveSerial,immunityGrantedAt;
            internal Unit Taunter {
                get {
                    if(taunter!=null&&(!taunter.Alive||taunter.InPit))ClearTaunt();
                    return taunter;
                }
            }
            internal int TauntTurns=>Taunter==null?0:tauntTurns;
            internal int TauntImmunity {get {_=Taunter;return tauntImmunity;}}
            internal int RoarWait(Unit a)=>roarReady.TryGetValue(a,out int round)?Math.Max(0,round-Round):0;
            internal static bool RoarRole(Unit a)=>a.Data.Job is Role.Guardian or Role.Brute or Role.Commander;
            internal bool CanRoar(Unit a)=>a!=null&&Foes.Contains(a)&&a.Alive&&!a.Chained&&!a.Done&&!a.NeedsCleanse&&a.Wait==0&&
                !a.InPit&&a.Data.Creature==null&&RoarRole(a)&&a.Fear>=RoarCost&&RoarWait(a)==0&&Living.Count()>1&&Taunter==null&&TauntImmunity==0;
            Unit PlanRoar(List<Unit> queue)
            {
                if(!ProvokingRoarEnabled||roarRoll==null||Taunter!=null||TauntImmunity>0)return null;
                var caster=queue.FirstOrDefault(a=>CanRoar(a)&&roarRoll.Next(100)<30);
                if(caster==null)return null;
                caster.Plan=Move.Taunt;caster.Target=Hero;caster.Cost=RoarCost;caster.Order=7;
                queue.Remove(caster);return caster;
            }
            internal bool ApplyRoar(Unit caster)
            {
                if(caster==null||!Foes.Contains(caster)||!caster.Alive||caster.InPit||
                    Taunter!=null||TauntImmunity>0)return false;
                focusBeforeRoar=Focus;pinBeforeRoar=Pin;
                taunter=caster;tauntTurns=RoarDuration;
                Pin=caster;Second=null;FollowTarget=null;
                if(!Defense)Focus=caster;
                return true;
            }
            internal void ClearTaunt()
            {
                if(taunter==null)return;
                if(Focus==taunter&&focusBeforeRoar?.Alive==true&&!focusBeforeRoar.InPit)Focus=focusBeforeRoar;
                if(Pin==taunter)Pin=pinBeforeRoar?.Alive==true&&!pinBeforeRoar.InPit?pinBeforeRoar:null;
                focusBeforeRoar=pinBeforeRoar=null;
                taunter=null;tauntTurns=0;tauntImmunity=1;immunityGrantedAt=offensiveSerial;
            }
            internal bool CanSelectEnemy(Unit target)=>target?.Alive==true&&!target.InPit&&Foes.Contains(target)&&(Defense||Taunter==null||target==Taunter);
            internal Unit OffensiveTarget(Unit preferred)=>Taunter??(preferred?.Alive==true&&!preferred.InPit?preferred:Living.FirstOrDefault(x=>!x.InPit));
            internal void EnforceTaunt()
            {
                var source=Taunter;
                if(source==null)return;
                if(!Defense)Focus=source;
                Pin=source;Second=null;
            }
            void CompleteTauntTurn()
            {
                if(Taunter!=null&&--tauntTurns==0)ClearTaunt();
                if(tauntImmunity>0&&immunityGrantedAt<offensiveSerial)tauntImmunity--;
            }
            internal static bool CanGuard(Unit guardian,Unit ally)
            {
                if(guardian==null||ally==null||!guardian.Alive||guardian.Chained||!ally.Alive||guardian.InPit||ally.InPit||guardian==ally)return false;
                var visited=new HashSet<Unit>{ally};
                for(var next=guardian;next!=null;next=next.ProtectedBy)
                    if(!visited.Add(next))return false;
                return true;
            }
        }
    }
}
