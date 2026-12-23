#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace InvisibleWars
{
    // Structural route regression, not a combat or full story-completion simulation.
    public static class GenesisRoutePlacementQA
    {
        public static void Run()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/GeneratedBoardPrototype.unity");
            var controller=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
            var spaces=(Transform[])typeof(BoardPrototypeController).GetField("spaces",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(controller);
            var network=controller.gameObject.AddComponent<AdventureRoads>();network.Initialize(spaces);
            var environment=controller.gameObject.AddComponent<AdventureEnvironment>();environment.Initialize(network);
            var errors=AdventurePlacement.Validate(network,spaces);
            Require(errors.Count==0,string.Join("; ",errors));
            var thinWall=new[]{new Vector2(-.001f,-1),new Vector2(.001f,-1),new Vector2(.001f,1),new Vector2(-.001f,1)};
            Require(AdventurePlacement.CorridorIntersectsPolygon(new Vector2(-2,0),new Vector2(2,0),thinWall,.2f),"Narrow restricted wall missed between samples");
            Require(AdventurePlacement.CorridorIntersectsPolygon(new Vector2(-2,1.1f),new Vector2(2,1.1f),thinWall,.2f),"Road width ignored at restricted edge");
            Require(!AdventurePlacement.CorridorIntersectsPolygon(new Vector2(-2,2),new Vector2(2,2),thinWall,.2f),"Clear corridor rejected");
            var distances=BoardRun.EdenDistances(BoardSpace.Start);
            Require(distances.Length==spaces.Length,"Graph and scene space count differ");
            for(int i=0;i<spaces.Length;i++)
            {
                Require(distances[i]!=int.MaxValue,"Unreachable location: "+(BoardSpace)i);
                foreach(var prop in network.Definition.scenery)
                    Require(Vector2.Distance(network.transform.InverseTransformPoint(spaces[i].position),prop.position)>=prop.footprintRadius+AdventurePlacement.ActorClearance,"Blocked location: "+(BoardSpace)i);
            }
            int segments=0,nightMoves=0,spawns=0;
            var edges=new HashSet<(BoardSpace,BoardSpace)>();
            var report=new List<string>{"seed\tphases\troute_segments\tnight_moves\tencounters"};
            for(int seed=1;seed<=256;seed++)
            {
                var encounters=new BoardEncounters(seed);
                var control=new BoardEncounters(seed);
                var trail=new List<BoardSpace>{BoardSpace.Start};
                var hero=BoardSpace.Start;
                int seedSegments=0,seedNight=0;
                for(int phase=0;phase<64;phase++)
                {
                    bool night=phase%16>=8;
                    encounters.SetNightWatch(night,hero);control.SetNightWatch(night,hero);
                    var starts=encounters.All.ToDictionary(e=>e,e=>e.Space);
                    foreach(var encounter in encounters.All)
                        Require((int)encounter.Space<spaces.Length&&distances[(int)encounter.Space]!=int.MaxValue,"Invalid spawn at seed "+seed);
                    // Exercise presentation queries and independent ambient random draws between rule phases.
                    var ambient=environment.CreateAmbientRandom(network.Definition.habitats[0],seed);
                    ambient.Next();environment.Classify(network.transform.InverseTransformPoint(spaces[(int)hero].position));
                    encounters.AdvancePatrols(hero,trail,phase%2==0,BoardSpace.StandingStone);
                    control.AdvancePatrols(hero,trail,phase%2==0,BoardSpace.StandingStone);
                    Require(State(encounters)==State(control),"Presentation changed seeded encounters: "+seed+" / "+phase);
                    foreach(var move in encounters.EdenMoves)
                    {
                        var from=starts[move.Key];
                        foreach(var to in move.Value){CheckSegment(from,to);from=to;seedSegments++;}
                    }
                    foreach(var enemy in new[]{encounters.NightThief,encounters.NightShadow})
                        if(enemy!=null&&starts.TryGetValue(enemy,out var from)&&from!=enemy.Space)
                        {CheckSegment(from,enemy.Space);seedNight++;}
                    var exits=BoardRun.Roads(BoardChapter.Genesis)[(int)hero];
                    hero=exits[(seed+phase)%exits.Length];trail.Add(hero);
                }
                segments+=seedSegments;nightMoves+=seedNight;spawns+=encounters.All.Count;
                report.Add($"{seed}\t64\t{seedSegments}\t{seedNight}\t{encounters.All.Count}");
            }
            string folder=Path.GetFullPath("../work");
            File.WriteAllLines(Path.Combine(folder,"genesis-route-placement-seeds.tsv"),report);
            File.WriteAllLines(Path.Combine(folder,"genesis-route-distances.tsv"),new[]{"location\tminimum_movement_points"}.Concat(Enumerable.Range(0,spaces.Length).Select(i=>$"{(BoardSpace)i}\t{distances[i]}")));
            Debug.Log($"GenesisRoutePlacementQA PASS: 256 seeds, 16384 patrol phases, {segments} patrol segments, {nightMoves} night movements, {edges.Count} directed roads exercised; all {spaces.Length} locations reachable and clear. Seeded encounter states unchanged. Boss minimum distance {distances[(int)BoardSpace.Boss]}. Encounter records {spawns}.");

            void CheckSegment(BoardSpace from,BoardSpace to)
            {
                Require(BoardRun.Roads(BoardChapter.Genesis)[(int)from].Contains(to),"Non-road patrol jump: "+from+" -> "+to);
                edges.Add((from,to));var route=network.Get(from,to);
                Require(route!=null,"Missing visual patrol route");
                for(int i=0;i<=10;i++)
                {
                    var point=network.At(from,to,i/10f);
                    Require(float.IsFinite(point.x)&&float.IsFinite(point.y),"Invalid patrol curve");
                    foreach(var prop in network.Definition.scenery)
                        Require(Vector2.Distance(network.transform.InverseTransformPoint(point),prop.position)>=prop.footprintRadius+AdventurePlacement.ActorClearance,"Patrol hits scenery: "+prop.id);
                }
            }
        }
        static string State(BoardEncounters encounters)=>string.Join(";",encounters.All.Select(e=>$"{e.Origin},{e.Space},{e.Enemy},{e.IsPatrol},{e.Defeated}"))+"|"+string.Join(",",encounters.Traps.OrderBy(s=>s));
        static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
    }
}
#endif
