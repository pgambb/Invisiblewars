#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEngine;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        public static void DarknessRulesQA()
        {
            void Check(bool ok,string label){if(!ok)throw new Exception(label);}
            Check(DarknessSpawnPolicy.Chance(true,false)==15&&DarknessSpawnPolicy.Chance(false,true)==25&&DarknessSpawnPolicy.Chance(true,true)==25&&DarknessSpawnPolicy.Chance(false,false)==0,"Darkness chances");
            int night=0,idol=0;
            for(int seed=0;seed<600;seed++){
                foreach(bool activeIdol in new[]{false,true}){
                    var e=new BoardEncounters(seed);foreach(var old in e.All)old.Defeat();
                    e.DarknessTurn(1,!activeIdol,activeIdol,BoardSpace.Start,2,Array.Empty<BoardSpace>());
                    var spawned=e.DarknessRoamers.ToArray();if(activeIdol)idol+=spawned.Length;else night+=spawned.Length;
                    Check(spawned.All(x=>BoardRun.EdenDistances(BoardSpace.Start,BoardChapter.Genesis)[(int)x.Space]>3),"Spawn inside detection");
                    int rolls=e.DarknessRolls;e.DarknessTurn(1,true,true,BoardSpace.Start,2,Array.Empty<BoardSpace>());
                    Check(rolls==e.DarknessRolls&&spawned.Length==e.DarknessRoamers.Count(),"Repeated turn rerolled");
                    for(int turn=2;turn<30;turn++){
                        e.DarknessTurn(turn,true,true,BoardSpace.Start,2,Array.Empty<BoardSpace>());
                        Check(e.DarknessRoamers.Count()<=2,"Roamer cap");
                        Check(e.DarknessRoamers.Select(x=>x.Space).Distinct().Count()==e.DarknessRoamers.Count(),"Overlapping creatures");
                    }
                    e.RetireDarkness(false);Check(!e.DarknessRoamers.Any(),"Dawn retirement");
                }
                var specs=TriviaBattle.Tactical.BossFormation(5,5,seed);var ranks=specs.Select(x=>x.Rank).ToArray();
                ApplyDarknessBoss(specs,seed);
                Check(specs.Length==3&&specs.Select(x=>x.Rank).SequenceEqual(ranks),"Boss support ranks changed");
            }
            Check(night>55&&night<125&&idol>110&&idol<195,"Spawn frequency outside broad deterministic sample bounds");
            Debug.Log($"DarknessRulesQA PASS: night {night}/600, Idol {idol}/600; duplicate-turn guard, two-roamer cap, detection distance, dawn retirement and 600 boss rank combinations.");
        }
    }
}
#endif
