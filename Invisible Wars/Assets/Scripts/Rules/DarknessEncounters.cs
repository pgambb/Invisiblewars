using System;
using System.Collections.Generic;
using System.Linq;
namespace InvisibleWars
{
    internal static class DarknessSpawnPolicy
    {
        internal const int NightPercent=15,IdolPercent=25,MaximumRoamers=2;
        internal static int Chance(bool night,bool idol)=>idol?IdolPercent:night?NightPercent:0;
    }
    public sealed partial class BoardEncounters
    {
        int darknessSeed,lastDarknessTurn=-1;
        internal int DarknessRolls {get;private set;}
        internal IEnumerable<BoardEncounter> DarknessRoamers=>encounters.Where(e=>e.Darkness!=null&&!e.Defeated);
        internal void RetireDarkness(bool active)
        {
            if(!active)foreach(var e in DarknessRoamers.Where(e=>!e.Fought).ToArray())e.Defeat();
        }
        internal BoardEncounter PlaceDarkness(BoardSpace at,string creature,int level)
        {
            if(creature!="RoaringLion"&&creature!="UncleanSpirit")throw new ArgumentException(creature);
            var e=new BoardEncounter(at,creature=="RoaringLion"?BasicEnemy.FutureThug:BasicEnemy.FalseProphet,Math.Max(1,level),FearSpecial.None,false){Darkness=creature};
            encounters.Add(e);return e;
        }
        internal void DarknessTurn(int turn,bool night,bool idol,BoardSpace hero,int level,IEnumerable<BoardSpace> reserved)
        {
            if(turn<=lastDarknessTurn)return;
            lastDarknessTurn=turn;
            int chance=DarknessSpawnPolicy.Chance(night,idol);RetireDarkness(chance>0);
            if(chance==0||!BoardRun.UsesExploration(chapter))return;
            var rng=new Random(unchecked(darknessSeed^turn*73856093^0x461E));
            var blocked=new HashSet<BoardSpace>(reserved){hero,BoardSpace.Start,BoardSpace.Boss,BoardSpace.Inn,BoardSpace.JabbokBank,BoardSpace.TravelersTent};
            if(chapter==BoardChapter.Joseph)blocked.UnionWith(new[]{BoardSpace.WorkLane,BoardSpace.CampWatch,BoardSpace.RidgePath,BoardSpace.SawPit});
            var distance=BoardRun.EdenDistances(hero,chapter);var roads=BoardRun.Roads(chapter);
            bool Free(BoardSpace n)=>!blocked.Contains(n)&&!traps.Contains(n)&&At(n)==null&&!(chapter==BoardChapter.Moses&&ExodusRoute.Protected(n));
            foreach(var e in DarknessRoamers.ToArray()){
                var exits=roads[(int)e.Space].Where(Free).ToArray();
                if(exits.Length==0)continue;
                if(e.Darkness=="RoaringLion")exits=exits.Where(n=>distance[(int)n]==exits.Min(x=>distance[(int)x])).ToArray();
                var next=exits[rng.Next(exits.Length)];
                EdenMoves[e]=new List<BoardSpace>{next};e.MoveTo(next);
            }
            if(DarknessRoamers.Count()>=DarknessSpawnPolicy.MaximumRoamers)return;
            DarknessRolls++;
            if(rng.Next(100)>=chance)return;
            var places=Enumerable.Range(0,roads.Length).Select(i=>(BoardSpace)i).Where(n=>roads[(int)n].Length>0&&distance[(int)n]!=int.MaxValue&&distance[(int)n]>EdenVisibilityPolicy.Range()&&Free(n)).ToArray();
            if(places.Length==0)return;
            PlaceDarkness(places[rng.Next(places.Length)],rng.Next(3)==0?"RoaringLion":"UncleanSpirit",level);
        }
    }
}
