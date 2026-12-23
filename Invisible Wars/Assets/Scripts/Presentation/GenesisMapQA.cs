#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace InvisibleWars
{
    public static class GenesisMapQA
    {
        const BindingFlags F=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
        public static void Run()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/GeneratedBoardPrototype.unity");
            var controller=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
            var spaces=(Transform[])typeof(BoardPrototypeController).GetField("spaces",F).GetValue(controller);
            var network=controller.gameObject.AddComponent<AdventureRoads>();network.Initialize(spaces);
            var environment=controller.gameObject.AddComponent<AdventureEnvironment>();environment.Initialize(network);
            Assert(AdventurePlacement.Validate(network,spaces).Count==0,"Scenery clearance");
            var map=network.Definition;
            Assert(map.habitats.Length>=4 && map.ambientAnchors.Length>2 && map.flightCurves.Length>0,"Habitat authoring");
            foreach(var prop in map.scenery)
            {
                var ground=new AdventureHabitatRegion { boundary=new[]{new Vector2(-27,-15),new Vector2(27,-15),new Vector2(27,15),new Vector2(-27,15)} };
                Assert(!environment.CanOccupy(ground,prop.position),"Animal cannot occupy scenery footprint");
            }
            foreach(var habitat in map.habitats)
            {
                Assert(!environment.CanOccupy(habitat,new Vector2(100,100)),"Habitat boundary");
                foreach(var id in habitat.anchorIds)
                    Assert(Array.Exists(map.ambientAnchors,a=>a.id==id),"Habitat anchor reference");
            }
            var randomState=UnityEngine.Random.state;
            var ambientA=environment.CreateAmbientRandom(map.habitats[0],123);
            var ambientB=environment.CreateAmbientRandom(map.habitats[0],123);
            for(int i=0;i<50;i++)Assert(ambientA.Next()==ambientB.Next(),"Independent ambient seed");
            Assert(JsonUtility.ToJson(randomState)==JsonUtility.ToJson(UnityEngine.Random.state),"Ambient RNG isolation");
            Assert(AdventureDepthSort.Order(2)<AdventureDepthSort.Order(-2),"Ground depth ordering");
            Assert(AdventureDepthSort.Order(0,AdventureDepthSort.DepthBand.Air)<AdventureDepthSort.FogOrder,"Air remains beneath concealment");
            Assert(!environment.CanActivate(new Bounds(Vector3.zero,Vector3.one),Camera.main),"Missing concealment fails closed");
            int checkedRoads=0;
            for(int i=0;i<spaces.Length;i++)foreach(var next in BoardRun.Roads(BoardChapter.Genesis)[i])
            {
                var from=(BoardSpace)i;
                Assert(Vector3.Distance(network.At(from,next,0),spaces[i].position)<.0001f,"Start anchor");
                Assert(Vector3.Distance(network.At(from,next,1),spaces[(int)next].position)<.0001f,"End anchor");
                float min=float.MaxValue,max=0;
                for(int j=1;j<=20;j++)
                {
                    float t=j/20f;
                    Assert(Vector3.Distance(network.At(from,next,t),network.At(next,from,1-t))<.0001f,"Reverse path");
                    float step=Vector3.Distance(network.At(from,next,t),network.At(from,next,t-.05f));
                    min=Mathf.Min(min,step);max=Mathf.Max(max,step);
                }
                Assert(max/min<1.05f,"Steady traversal speed");checkedRoads++;
            }
            // Geometry must not consume Unity's random stream, nor alter seeded encounters.
            UnityEngine.Random.InitState(4567);var before=UnityEngine.Random.state;
            for(int i=0;i<1000;i++)network.At(BoardSpace.Start,BoardSpace.Warrior,i/999f);
            var after=UnityEngine.Random.state;Assert(JsonUtility.ToJson(before)==JsonUtility.ToJson(after),"Visual RNG independence");
            var paths=controller.gameObject.AddComponent<BoardPathTiles>();paths.Initialize(spaces,BoardChapter.Genesis);
            var fog=new GameObject("Genesis visibility QA").AddComponent<EdenRoadFog>();fog.transform.SetParent(controller.transform,false);fog.Initialize(spaces,BoardChapter.Genesis);
            var run=new BoardRun(33,BoardChapter.Genesis);
            paths.RevealEdenPaths(run.EdenSeen);fog.Show(true,run);
            var texture=(Texture2D)typeof(EdenRoadFog).GetField("texture",F).GetValue(fog);
            Assert(fog.TerrainVisible&&texture.GetPixel(0,0).r<.01f&&texture.GetPixel(0,0).g<.01f,"Unknown terrain uses grading, not opaque clouds");
            Assert(run.EdenSeen.SetEquals(new[]{BoardSpace.Start,BoardSpace.Warrior,BoardSpace.Fork,BoardSpace.WorkLane}),"Original daytime discovery distance");
            Assert(run.TryRoll(2),"Roll");Assert(run.TryChooseRoute(BoardSpace.Warrior),"Choose road");
            Assert(run.TryStep(out var destination,false,true)&&destination==BoardSpace.Warrior&&run.RemainingSteps==1,"One edge one move");
            Assert(run.TryChooseRoute(BoardSpace.Fork),"Choose second road");
            Assert(run.TryStep(out destination,false,true)&&destination==BoardSpace.Fork&&run.RemainingSteps==0,"Two edges two moves");
            string folder=Path.GetFullPath("../work/balance-v2/visual-review");Directory.CreateDirectory(folder);
            var camera=Camera.main;
            camera.orthographicSize=16;camera.transform.position=new Vector3(0,0,-10);
            Capture(camera,Path.Combine(folder,"GenesisCurvedRoads-hidden.png"));
            run.EdenSeen.Clear();for(int i=0;i<spaces.Length;i++)run.EdenSeen.Add((BoardSpace)i);
            paths.RevealEdenPaths(run.EdenSeen);fog.Show(true,run);
            Capture(camera,Path.Combine(folder,"GenesisCurvedRoads-overview.png"));
            Debug.Log($"GenesisMapQA PASS: {checkedRoads} directed traversals, reverse paths, speed, RNG, discovery, movement cost, concealed terrain. Rendered before/after discovery.");
            Debug.Log("GenesisHabitatQA PASS: placement, habitat boundaries, scenery exclusion, anchor references, isolated randomness, depth and concealment guard.");
        }
        static void Assert(bool condition,string message){if(!condition)throw new Exception(message);}
        static void Capture(Camera camera,string path)
        {
            var texture=new RenderTexture(1600,900,24);var old=camera.targetTexture;var active=RenderTexture.active;
            camera.targetTexture=texture;camera.Render();RenderTexture.active=texture;
            var image=new Texture2D(1600,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1600,900),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());
            camera.targetTexture=old;RenderTexture.active=active;UnityEngine.Object.DestroyImmediate(image);texture.Release();UnityEngine.Object.DestroyImmediate(texture);
        }
    }
}
#endif
