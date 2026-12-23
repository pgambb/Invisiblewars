using System;
using System.Linq;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal sealed partial class Tactical
        {
            internal static string CreatureStrike(Unit u)=>u.Data?.Creature=="UncleanSpirit"?"Lashing Tongue":u.Pouncing?"Pounce":u.Devouring?"Devour":"Rending Claw";
            bool PlanCreatureCall(Unit u,ref bool status)
            {
                if(u.NeedsCleanse||u.Wait>0||u.Data.Creature==null)return false;
                if(u.Data.Creature=="UncleanSpirit"){
                    if(u.Fear<2){u.Plan=Move.Croak;u.Target=u;return true;}
                    if(!status&&u.Data.Job!=Role.Mender&&rng.Next(100)<35){
                        status=true;u.Plan=Move.Curse;u.Target=Hero;u.Cost=2;return true;
                    }
                }
                if(u.Data.Creature=="RoaringLion"&&!status&&Round>1&&u.Fear>=4&&rng.Next(100)<35){
                    status=true;u.Plan=Move.RoaringFear;u.Target=Hero;u.Cost=4;return true;
                }
                return false;
            }
            void ResolveCreatureCall(Unit u,bool correct)
            {
                if(u.Plan==Move.Croak){
                    int gain=Math.Min(2,u.Cap-u.Fear);u.Fear+=gain;u.Wait=2;
                    Log(u,u,"Corrupting Croak",Cue.Creature);return;
                }
                // One shared defense answer protects the entire living party. No HP damage.
                if(!correct){
                    Faith=Math.Max(0,Faith-1);
                    foreach(var ally in Friends.Where(a=>a!=Hero&&a.Alive)){
                        if(ally==Companion&&Guardian!=null){Guardian.Faith=Math.Max(0,Guardian.Faith-1);SyncGuardian();}
                        else ally.Fear=Math.Max(0,ally.Fear-1);
                    }
                }
                Log(u,Hero,correct?"Roaring Fear resisted":"Roaring Fear · party loses 1 Faith each",Cue.Creature);
            }
        }
    }
}
