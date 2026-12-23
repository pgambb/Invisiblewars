using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
namespace InvisibleWars.Editor
{
    public static class EdenWildlifeReview
    {
        const BindingFlags F=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
        static void Assert(bool condition,string message){if(!condition)throw new Exception("Eden wildlife: "+message);}
        static readonly string Folder=Path.GetFullPath("../work/eden-wildlife-review");
        public static IEnumerator Check(BoardPrototypeController controller)
        {
            Directory.CreateDirectory(Folder);
            var wildlife=controller.GetComponentInChildren<EdenWildlife>(true);var environment=controller.GetComponent<AdventureEnvironment>();var camera=Camera.main;
            Assert(wildlife&&wildlife.Count>=4&&wildlife.Count<=9,"Expected a bounded flock and doves, got "+(wildlife?wildlife.Count:0));
            Assert(!controller.GetComponentsInChildren<Transform>(true).Any(t=>t.name=="Sheep 1"||t.name=="Bird shadow 1"),"Legacy wildlife remains");
            var roots=wildlife.GetComponentsInChildren<Transform>().Where(t=>t.name=="Eden grazing sheep"||t.name=="Eden dove").ToArray();
            Assert(roots.Any(t=>t.name=="Eden grazing sheep")&&roots.Any(t=>t.name=="Eden dove"),"Missing species");
            var originalCamera=camera.transform.position;float originalSize=camera.orthographicSize;
            camera.transform.position=new Vector3(0,0,-10);camera.orthographicSize=17;
            for(int activation=0;activation<20;activation++)wildlife.Tick(true,false,false,Color.white,.05f,camera);
            Assert(wildlife.VisibleCount>0,"No discovered wildlife visible");
            var state=JsonUtility.ToJson(UnityEngine.Random.state);
            var start=roots.Select(t=>t.position).ToArray();
            for(int i=0;i<20;i++)wildlife.Tick(true,true,false,Color.white,.05f,camera);
            for(int i=0;i<roots.Length;i++)Assert(roots[i].position==start[i],"Pause moved animal");
            for(int i=0;i<20;i++)wildlife.Tick(true,false,true,Color.white,.05f,camera);
            for(int i=0;i<roots.Length;i++)Assert(roots[i].position==start[i],"Reduced motion moved animal");
            wildlife.Tick(false,false,false,Color.white,.05f,camera);Assert(wildlife.VisibleCount==0,"Battle hid no wildlife");
            camera.transform.position=new Vector3(100,100,-10);wildlife.Tick(true,false,false,Color.white,.05f,camera);Assert(wildlife.VisibleCount==0,"Off-camera wildlife visible");
            camera.transform.position=new Vector3(0,0,-10);
            var fog=typeof(BoardPrototypeController).GetField("edenFog",F).GetValue(controller) as MonoBehaviour;
            fog.gameObject.SetActive(false);wildlife.Tick(true,false,false,Color.white,.05f,camera);Assert(wildlife.VisibleCount==0,"Missing concealment did not fail closed");fog.gameObject.SetActive(true);
            wildlife.Tick(true,false,false,Color.white,0,camera);
            var focus=roots.First(t=>t.name=="Eden grazing sheep"&&!t.GetComponentInChildren<SpriteRenderer>().forceRenderingOff);
            camera.transform.position=new Vector3(focus.position.x,focus.position.y,-10);camera.orthographicSize=3.2f;
            int moved=0;var elapsed=new System.Diagnostics.Stopwatch();elapsed.Start();
            for(int frame=0;frame<240;frame++)
            {
                wildlife.Tick(true,false,false,Color.white,.05f,camera);
                foreach(var t in roots)
                {
                    bool bird=t.name=="Eden dove";
                    if(!bird)Assert((environment.Classify(controller.transform.InverseTransformPoint(t.position))&(AdventureTerrain.Roads|AdventureTerrain.Buildings|AdventureTerrain.River|AdventureTerrain.RestrictedTerrain))==0,"Sheep entered prohibited terrain");
                }
                for(int i=0;i<roots.Length;i++)for(int j=i+1;j<roots.Length;j++)
                    if(roots[i].name==roots[j].name)Assert(Vector2.Distance(roots[i].position,roots[j].position)>=.94f,"Animals overlap");
                if(frame%2==0)Capture(camera,$"{frame/2:0000}.png");
                if(frame%10==0)yield return null;
            }
            for(int i=0;i<roots.Length;i++)if(Vector3.Distance(roots[i].position,start[i])>.05f)moved++;
            Assert(moved>0,"All animals remained stationary");
            Assert(state==JsonUtility.ToJson(UnityEngine.Random.state),"Wildlife consumed gameplay random state");
            Capture(camera,"day.png");
            camera.transform.position=new Vector3(0,0,-10);camera.orthographicSize=17;wildlife.Tick(true,false,false,Color.white,0,camera);
            var birdRoot=roots.FirstOrDefault(t=>t.name=="Eden dove"&&!t.GetComponentInChildren<SpriteRenderer>().forceRenderingOff);
            Assert(birdRoot,"No dove visible after discovered habitat activation");
            if(birdRoot){camera.transform.position=new Vector3(birdRoot.position.x,birdRoot.position.y,-10);camera.orthographicSize=2.8f;Capture(camera,"dove.png");}
            camera.transform.position=new Vector3(focus.position.x,focus.position.y,-10);camera.orthographicSize=3.2f;wildlife.Tick(true,false,true,new Color(.52f,.63f,.81f),0,camera);Capture(camera,"night-animals.png");
            camera.transform.position=originalCamera;camera.orthographicSize=originalSize;
            Debug.Log($"EdenWildlife PASS: {wildlife.Count} original actors; {moved} moved, 240 habitat/road checks, paused/reduced motion, camera culling, missing concealment, battle hide, isolated random. Recorded 12 seconds in {elapsed.Elapsed.TotalSeconds:F2}s including PNG capture. No player saves.");
        }
        static void Capture(Camera camera,string name)
        {
            var target=RenderTexture.GetTemporary(1280,720,24);var old=camera.targetTexture;var active=RenderTexture.active;
            camera.targetTexture=target;camera.Render();RenderTexture.active=target;
            var texture=new Texture2D(1280,720,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,1280,720),0,0);texture.Apply();File.WriteAllBytes(Path.Combine(Folder,name),texture.EncodeToPNG());
            UnityEngine.Object.Destroy(texture);camera.targetTexture=old;RenderTexture.active=active;RenderTexture.ReleaseTemporary(target);
        }
    }
}
