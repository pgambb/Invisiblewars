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
            // Remains opt-in for QA until dedicated presentation assets are verified.
            internal bool PreviewProvokingRoar;
            readonly Random roarRoll;
            readonly Dictionary<Unit,int> roarReady=new();
            Unit taunter;
            int tauntTurns,tauntImmunity,offensiveSerial,immunityGrantedAt;
            internal Unit Taunter {
                get {
                    if(taunter!=null&&(!taunter.Alive||taunter.PitRound>=Round&&taunter.PitRound>0))ClearTaunt();
                    return taunter;
                }
            }
            internal int TauntTurns=>Taunter==null?0:tauntTurns;
            internal int TauntImmunity {get {_=Taunter;return tauntImmunity;}}
            internal int RoarWait(Unit a)=>roarReady.TryGetValue(a,out int round)?Math.Max(0,round-Round):0;
            internal static bool RoarRole(Unit a)=>a.Data.Job is Role.Guardian or Role.Brute or Role.Commander;
            internal bool CanRoar(Unit a)=>a!=null&&Foes.Contains(a)&&a.Alive&&!a.Done&&!a.NeedsCleanse&&a.Wait==0&&
                a.PitRound<Round&&RoarRole(a)&&a.Fear>=RoarCost&&RoarWait(a)==0&&Living.Count()>1&&Taunter==null&&TauntImmunity==0;
            Unit PlanRoar(List<Unit> queue)
            {
                if(!PreviewProvokingRoar||roarRoll==null||Taunter!=null||TauntImmunity>0)return null;
                var caster=queue.FirstOrDefault(a=>CanRoar(a)&&roarRoll.Next(100)<30);
                if(caster==null)return null;
                caster.Plan=Move.Taunt;caster.Target=Hero;caster.Cost=RoarCost;caster.Order=7;
                queue.Remove(caster);return caster;
            }
            internal bool ApplyRoar(Unit caster)
            {
                if(caster==null||!Foes.Contains(caster)||!caster.Alive||caster.PitRound>=Round&&caster.PitRound>0||
                    Taunter!=null||TauntImmunity>0)return false;
                taunter=caster;tauntTurns=RoarDuration;
                Pin=caster;Second=null;FollowTarget=null;
                if(!Defense)Focus=caster;
                return true;
            }
            internal void ClearTaunt()
            {
                if(taunter==null)return;
                taunter=null;tauntTurns=0;tauntImmunity=1;immunityGrantedAt=offensiveSerial;
            }
            internal bool CanSelectEnemy(Unit target)=>target?.Alive==true&&Foes.Contains(target)&&(Defense||Taunter==null||target==Taunter);
            internal Unit OffensiveTarget(Unit preferred)=>Taunter??(preferred?.Alive==true?preferred:Living.FirstOrDefault());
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
                if(guardian==null||ally==null||!guardian.Alive||!ally.Alive||guardian==ally)return false;
                var visited=new HashSet<Unit>{ally};
                for(var next=guardian;next!=null;next=next.ProtectedBy)
                    if(!visited.Add(next))return false;
                return true;
            }
        }
    }
}
