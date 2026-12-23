#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        static void VerifyVisibilityShader()
        {
            var material=new Material(Resources.Load<Shader>("EdenVisibility"));
            var input=new Texture2D(1,1,TextureFormat.RGBA32,false,true);
            var mask=new Texture2D(1,1,TextureFormat.RGBA32,false,true);
            var output=new Texture2D(1,1,TextureFormat.RGBA32,false,true);
            var target=new RenderTexture(1,1,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Linear);
            var previous=RenderTexture.active;bool previousSrgb=GL.sRGBWrite;
            try
            {
                input.SetPixel(0,0,new Color(.5f,.5f,.5f,1));input.Apply();
                material.SetTexture("_VisibilityMask",mask);material.SetVector("_ViewRect",new Vector4(0,0,1,1));
                var states=new[]{Color.black,Color.red,Color.yellow};var expected=new[]{.78f,.90f,1f};
                for(int i=0;i<states.Length;i++)
                {
                    mask.SetPixel(0,0,states[i]);mask.Apply();GL.sRGBWrite=false;
                    Graphics.Blit(input,target,material);RenderTexture.active=target;
                    output.ReadPixels(new Rect(0,0,1,1),0,0);output.Apply();
                    float ratio=output.GetPixel(0,0).r/input.GetPixel(0,0).r;
                    if(Mathf.Abs(ratio-expected[i])>.025f)throw new Exception($"Visibility GPU brightness {i}: {ratio}, expected {expected[i]}");
                }
                Debug.Log("EdenVisibility GPU PASS: unknown 78%, remembered 90%, current 100% brightness.");
            }
            finally
            {
                RenderTexture.active=previous;GL.sRGBWrite=previousSrgb;target.Release();
                DestroyImmediate(target);DestroyImmediate(input);DestroyImmediate(mask);DestroyImmediate(output);DestroyImmediate(material);
            }
        }
        public IEnumerator EdenVisibilityCheck()
        {
            void Check(bool condition,string message){if(!condition)throw new Exception("Eden visibility: "+message);}
            VerifyVisibilityShader();
            var distances=BoardRun.EdenDistances(run.Position,chapter);
            var seen=run.EdenSeen.ToArray();run.RefreshEncounterDetection();
            for(int i=0;i<distances.Length;i++)Check(run.CanDetect((BoardSpace)i)==(distances[i]<=3),"Three-edge detection");
            Check(run.EdenSeen.SetEquals(seen),"Detection changed node discovery");
            var originalPosition=run.Position;
            var setter=typeof(BoardRun).GetProperty("Position");
            var chest=run.ChestSpaces[0];setter.SetValue(run,chest);run.RefreshEncounterDetection();
            Check(run.ChestVisible(chest),"Chest not detected");
            var distant=Enumerable.Range(0,distances.Length).Select(i=>(BoardSpace)i).First(s=>BoardRun.EdenDistances(chest,chapter)[(int)s]>3);
            setter.SetValue(run,distant);run.RefreshEncounterDetection();
            Check(run.ChestVisible(chest),"Discovered chest lost");
            Check(run.EdenTerrainExplored.Contains(chest),"Visible terrain was forgotten");
            EdenVisibilityPolicy.RememberDiscoveredChests=false;Check(!run.ChestVisible(chest),"Chest memory configuration ignored");EdenVisibilityPolicy.RememberDiscoveredChests=true;
            setter.SetValue(run,originalPosition);run.RefreshEncounterDetection();
            Check(run.EdenSeen.SetEquals(seen),"Detection polluted movement exploration");
            foreach(var enemy in run.Encounters.All)if(!run.CanDetect(enemy.Space))Check(!SlingEligible(enemy)&&!ScoutEligible(enemy),"Concealed encounter selectable");
            var probe=new GameObject("Visibility fade QA");var sprite=probe.AddComponent<SpriteRenderer>();var collider=probe.AddComponent<BoxCollider2D>();var fade=probe.AddComponent<EncounterVisibilityFade>();
            fade.Show(false,0);Check(sprite.forceRenderingOff&&!collider.enabled,"Hidden fade interaction");fade.Show(true,.15f);Check(Mathf.Abs(fade.Alpha-.5f)<.01f,"Entry fade midpoint");fade.Show(true,.15f);Check(fade.Alpha==1,"Entry fade complete");fade.Show(false,.15f);Check(!collider.enabled&&fade.Alpha>0,"Exit interaction not revoked immediately");fade.Show(false,.15f);Check(sprite.forceRenderingOff,"Exit fade complete");Destroy(probe);
            boardCamera.transform.position=new Vector3(0,0,-10);boardCamera.orthographicSize=16;
            edenFog.Show(true,run);adventureScenery.Reveal(run,edenPainting,true);boardPath.RevealEdenPaths(run.EdenSeen);
            var texture=(Texture2D)typeof(EdenRoadFog).GetField("texture",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(edenFog);
            Check(edenFog.TerrainVisible,"Cloud renderer still active");Check(texture.GetPixel(0,0).r<.01f&&texture.GetPixel(0,0).g<.01f,"Unknown landscape state");
            foreach(var prop in GetComponent<AdventureRoads>().Definition.scenery)Check(!adventureScenery.Find(prop.id).forceRenderingOff,"Landscape prop concealed");
            for(float t=0;t<.4f;t+=Time.unscaledDeltaTime){boardActors.RevealEdenActors(run);yield return null;}
            foreach(var line in GetComponentsInChildren<LineRenderer>())if(line.name.Contains("road",StringComparison.OrdinalIgnoreCase)||line.name.Contains(" to "))Check(!line.forceRenderingOff,"Natural road hidden");
            var unknownBounds=new Bounds(new Vector3(23,12,0),Vector3.one*.2f);
            Check(!edenFog.IsFullyDiscovered(unknownBounds),"Unknown wildlife fixture must be unexplored");
            Check(GetComponent<AdventureEnvironment>().CanActivate(unknownBounds,boardCamera),"Unexplored on-camera wildlife activation blocked");
            edenWildlife.Tick(true,false,false,Color.white,.1f,boardCamera);
            yield return "EdenVisibility-overview";
            for(int zoom=0;zoom<EdenZoomLevels.Length;zoom++)
            {
                FrameInsideMap(hero.position,Mathf.Max(5f,8.15f/boardCamera.aspect)*EdenZoomLevels[zoom]);
                foreach(var enemy in run.Encounters.All)if(!run.CanDetect(enemy.Space))Check(!SlingEligible(enemy)&&!ScoutEligible(enemy),"Zoom revealed target");
                yield return "EdenVisibility-zoom-"+zoom;
            }
            FrameInsideMap(hero.position,5);
            yield return "EdenVisibility-start";
            boardCamera.transform.position=new Vector3(0,0,-10);boardCamera.orthographicSize=16;
            // Keep a few previously discovered regions outside current detection for state review.
            foreach(var stop in new[]{BoardSpace.Boss,BoardSpace.Inn,BoardSpace.RidgePath})run.EdenSeen.Add(stop);
            edenFog.Show(true,run);yield return "EdenVisibility-remembered";
            int landingOverlaps=0;
            foreach(var prop in GetComponent<AdventureRoads>().Definition.scenery)
            {
                var bounds=adventureScenery.Find(prop.id).bounds;
                foreach(var stop in spaces)
                {
                    var landing=new Bounds(stop.position+Vector3.up*.35f,new Vector3(.65f,1.1f,.1f));
                    if(bounds.Intersects(landing)&&AdventureDepthSort.Order(prop.position.y)>AdventureDepthSort.Order(stop.position.y))
                    {landingOverlaps++;Debug.Log("LANDING OCCLUSION: "+prop.id+" / "+stop.name);}
                }
            }
            Check(landingOverlaps==0,"Scenery overlaps a landing zone");
            Debug.Log("EdenVisibility PASS: three-space graph detection, independent node exploration, configurable chest memory, targeting gates, entry/exit fade, visible terrain/scenery/roads. Landing overlaps="+landingOverlaps);
        }
    }
}
#endif
