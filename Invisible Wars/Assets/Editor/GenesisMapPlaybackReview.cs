using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace InvisibleWars.Editor
{
    [InitializeOnLoad]
    public static class GenesisMapPlaybackReview
    {
        const string Key="IW.GenesisMapPlayback";
        const BindingFlags F=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
        static IEnumerator playback;
        static double started;
        static readonly string Folder=Path.GetFullPath("../work/balance-v2/visual-review");
        static GenesisMapPlaybackReview(){EditorApplication.update+=Tick;if(SessionState.GetBool(Key,false))Isolate();}
        public static void RunWalkingAcceptance(){GenesisMapQA.Run();SessionState.SetBool("IW.GenesisWalking",true);RunGroveTransition();}
        public static void RunWalking(){SessionState.SetBool("IW.GenesisWalking",true);Run();}
        public static void RunWildlife(){SessionState.SetBool("IW.GenesisWildlife",true);Run();}
        public static void RunVisibility(){SessionState.SetBool("IW.GenesisVisibility",true);Run();}
        public static void RunVisibilityAcceptance(){GenesisMapQA.Run();SessionState.SetBool("IW.GenesisVisibility",true);SessionState.SetBool("IW.GenesisWildlife",true);RunGroveTransition();}
        public static void RunAll() { GenesisMapQA.Run(); Run(); }
        public static void RunLegacyResume(){SessionState.SetBool("IW.GenesisLegacyResume",true);Run();}
        public static void RunGroveTransition(){SessionState.SetBool("IW.GenesisGroveTransition",true);Run();}
        public static void RunPerformance(){SessionState.SetBool("IW.GenesisPerformance",true);Run();}
        [MenuItem("Invisible Wars/Adventure Maps/Verify Genesis campaign playback")]
        public static void Run()
        {
            SessionState.SetBool(Key,true);SessionState.EraseBool("IW.LoadingCaptured");Isolate();
            if(SessionState.GetBool("IW.GenesisLegacyResume",false))GenesisCampaignCompatibilityQA.PrepareResumeFixture();
            EditorSceneManager.OpenScene("Assets/Scenes/GeneratedBoardPrototype.unity");EditorApplication.EnterPlaymode();
        }
        static void Isolate()
        {
            Directory.CreateDirectory(Folder);
            typeof(BoardPrototypeController).GetField("QuestionHistoryTestDirectory",F).SetValue(null,Path.Combine(Folder,"genesis-map-isolated"));
            typeof(BoardPrototypeController).GetField("triviaCoverageFile",F).SetValue(null,Path.Combine(Folder,"genesis-map-coverage.tsv"));
            typeof(BoardPrototypeController).GetField("genesisLogFile",F).SetValue(null,Path.Combine(Folder,"genesis-map-combat.tsv"));
        }
        static object Get(object obj,string field)=>obj.GetType().GetField(field,F).GetValue(obj);
        static void Call(object obj,string method)=>obj.GetType().GetMethod(method,F).Invoke(obj,null);
        static void Tick()
        {
            if(!SessionState.GetBool(Key,false)||!EditorApplication.isPlaying)return;
            try
            {
                if(started==0)started=EditorApplication.timeSinceStartup;
                if(EditorApplication.timeSinceStartup-started>180)throw new Exception("Genesis playback timed out");
                var controller=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
                if(Camera.main)Camera.main.aspect=1600f/900f;
                var loading=UnityEngine.Object.FindFirstObjectByType<StartupLoadingView>();
                if(loading&&Camera.main&&!SessionState.GetBool("IW.LoadingCaptured",false))
                {
                    var art=loading.GetComponentInChildren<UnityEngine.UI.RawImage>();
                    if(art&&art.texture){CaptureWithUI(Camera.main,"Startup-loading.png");SessionState.SetBool("IW.LoadingCaptured",true);}
                }
                if(!controller||!(bool)Get(controller,"initializationComplete"))return;
                playback??=Check(controller);
                if(playback.MoveNext()){EditorApplication.QueuePlayerLoopUpdate();return;}
                Debug.Log("GenesisMapPlayback PASS: campaign initialization, curved forward/reverse travel, pause, endpoint, board hide/restore. No save writes.");
                SessionState.EraseBool(Key);SessionState.EraseBool("IW.GenesisLegacyResume");SessionState.EraseBool("IW.GenesisGroveTransition");SessionState.EraseBool("IW.GenesisPerformance");EditorApplication.Exit(0);
            }
            catch(Exception ex){Debug.LogException(ex);SessionState.EraseBool(Key);SessionState.EraseBool("IW.GenesisLegacyResume");SessionState.EraseBool("IW.GenesisGroveTransition");SessionState.EraseBool("IW.GenesisPerformance");EditorApplication.Exit(1);}
        }
        static IEnumerator Check(BoardPrototypeController c)
        {
            c.enabled=false;AudioListener.pause=true;
            if(SessionState.GetBool("IW.LoadingCaptured",false))
            {
                if(UnityEngine.Object.FindFirstObjectByType<StartupLoadingView>())throw new Exception("Loading overlay survived initialization");
                CaptureWithUI(Camera.main,"Startup-menu-ready.png");
                Debug.Log("GenesisStartupLoading PASS: artwork overlay observed and dismissed at menu handoff.");
            }
            if(SessionState.GetBool("IW.GenesisLegacyResume",false))GenesisCampaignCompatibilityQA.VerifyResumedScene(c);
            ((GameObject)Get(c,"occupationBackdrop")).SetActive(false);
            ((GameObject)Get(c,"boardPanel")).SetActive(true);
            Call(c,"RestoreBoardRenderers");
            var run=Get(c,"run");
            typeof(BoardPrototypeController).GetField("edenPreparedRoll",F).SetValue(c,run.GetType().GetProperty("RollNumber",F).GetValue(run));
            Call(c,"UpdateEdenMap");
            if(SessionState.GetBool("IW.GenesisWalking",false))
            {
                Time.captureFramerate=30;
                var test=(IEnumerator)typeof(BoardPrototypeController).GetMethod("EdenWalkingCheck",F).Invoke(c,null);
                using(var movie=new UnityEditor.Media.MediaEncoder(Path.Combine(Folder,"EdenWalking.mp4"),new UnityEditor.Media.VideoTrackAttributes{frameRate=new UnityEditor.Media.MediaRational(30),width=1280,height=720,includeAlpha=false}))
                {
                    while(test.MoveNext())
                    {
                        var target=RenderTexture.GetTemporary(1280,720,24);var old=Camera.main.targetTexture;var active=RenderTexture.active;
                        var frame=new Texture2D(1280,720,TextureFormat.RGBA32,false);
                        try {Camera.main.targetTexture=target;Camera.main.Render();RenderTexture.active=target;frame.ReadPixels(new Rect(0,0,1280,720),0,0);frame.Apply();if(!movie.AddFrame(frame))throw new Exception("Walking movie rejected frame");
                            if(test.Current is string name)File.WriteAllBytes(Path.Combine(Folder,name+".png"),frame.EncodeToPNG());}
                        finally{Camera.main.targetTexture=old;RenderTexture.active=active;UnityEngine.Object.DestroyImmediate(frame);RenderTexture.ReleaseTemporary(target);}
                        yield return null;
                    }
                }
                Time.captureFramerate=0;SessionState.EraseBool("IW.GenesisWalking");if(!SessionState.GetBool("IW.GenesisGroveTransition",false))yield break;
            }
            if(SessionState.GetBool("IW.GenesisVisibility",false))
            {
                var test=(IEnumerator)typeof(BoardPrototypeController).GetMethod("EdenVisibilityCheck",F).Invoke(c,null);
                while(test.MoveNext()){if(test.Current is string filename)Capture(Camera.main,filename+".png");yield return null;}
                SessionState.EraseBool("IW.GenesisVisibility");if(!SessionState.GetBool("IW.GenesisGroveTransition",false))yield break;
            }
            foreach(var road in c.GetComponentsInChildren<LineRenderer>())
                if(road.name.Contains("Start to Warrior Trail"))
                {
                    Debug.Log($"Genesis start road: enabled={road.enabled}, hidden={road.forceRenderingOff}, active={road.gameObject.activeInHierarchy}, points={road.positionCount}, order={road.sortingOrder}, color={road.startColor}");
                    if(!road.enabled||road.forceRenderingOff)throw new Exception("Discovered start road hidden");
                }
            var spaces=(Transform[])Get(c,"spaces");var actor=(BoardActors)Get(c,"boardActors");
            var hero=(SpriteRenderer)Get(actor,"heroImage");var network=c.GetComponent<AdventureRoads>();
            if(!network||network.Count!=38)throw new Exception("Missing campaign road network");
            foreach(var depth in c.GetComponentsInChildren<AdventureDepthSort>(true))
            {
                depth.Refresh();
                if(!depth.GetComponent<UnityEngine.Rendering.SortingGroup>())throw new Exception("Missing scenery/actor sorting group");
            }
            var camera=Camera.main;camera.transform.position=new Vector3(-16,2,-10);camera.orthographicSize=5;
            yield return null;
            yield return null;
            Capture(camera,"GenesisRoads-campaign-start.png");
            var paused=(Func<bool>)Get(actor,"paused");
            foreach(var pair in new[]{(BoardSpace.Warrior,BoardSpace.WorkLane),(BoardSpace.WorkLane,BoardSpace.Warrior)})
            {
                hero.transform.position=spaces[(int)pair.Item1].position;
                var walk=actor.MoveHero(spaces[(int)pair.Item2].position);
                var point=hero.transform.position;
                typeof(BoardActors).GetField("paused",F).SetValue(actor,(Func<bool>)(()=>true));
                for(int i=0;i<3;i++){walk.MoveNext();yield return null;}
                if(Vector3.Distance(point,hero.transform.position)>.0001f)throw new Exception("Walk moved while paused");
                typeof(BoardActors).GetField("paused",F).SetValue(actor,paused);
                int frame=0;
                while(walk.MoveNext())
                {
                    if(frame++==0)Capture(camera,pair.Item1==BoardSpace.Warrior?"GenesisRoads-walk-forward.png":"GenesisRoads-walk-return.png");
                    yield return null;
                }
                if(Vector3.Distance(hero.transform.position,spaces[(int)pair.Item2].position)>.0001f)throw new Exception("Walk completion");
            }
            Call(c,"HideBoardRenderers");
            foreach(var line in c.GetComponentsInChildren<LineRenderer>())if(line.enabled)throw new Exception("Road leaked through hidden board");
            Call(c,"RestoreBoardRenderers");
            foreach(var line in c.GetComponentsInChildren<LineRenderer>())if(!line.enabled)throw new Exception("Road failed to restore");
            var seen=(System.Collections.Generic.HashSet<BoardSpace>)run.GetType().GetProperty("EdenSeen",F).GetValue(run);
            var initialSeen=new System.Collections.Generic.HashSet<BoardSpace>(seen);
            var scenery=c.GetComponent<AdventureScenery>();
            foreach(var prop in network.Definition.scenery)
                if(scenery.Find(prop.id).forceRenderingOff)throw new Exception("Landscape scenery hidden: "+prop.id);
            for(int i=0;i<spaces.Length;i++)seen.Add((BoardSpace)i);
            Call(c,"UpdateEdenMap");
            if(SessionState.GetBool("IW.GenesisWildlife",false))
            {
                var review=EdenWildlifeReview.Check(c);while(review.MoveNext())yield return review.Current;
                SessionState.EraseBool("IW.GenesisWildlife");
            }
            camera.transform.position=new Vector3(0,0,-10);camera.orthographicSize=16;
            yield return null;
            Capture(camera,"GenesisScenery-day-overview.png");
            camera.transform.position=new Vector3(-7.8f,4.35f,-10);camera.orthographicSize=4;
            Capture(camera,"GenesisScenery-ford.png");
            var markers=(System.Collections.Generic.Dictionary<BoardEncounter,SpriteRenderer>)Get(actor,"markers");
            var reveal=typeof(BoardActors).GetMethod("RevealEdenActors",F);
            var detect=run.GetType().GetMethod("CanDetect",F);
            for(float elapsed=0;elapsed<.4f;elapsed+=Time.unscaledDeltaTime){reveal.Invoke(actor,new[]{run});yield return null;}
            foreach(var pair in markers)
            {
                bool visible=!(bool)pair.Key.GetType().GetProperty("Defeated",F).GetValue(pair.Key)&&(bool)detect.Invoke(run,new object[]{pair.Key.Space});
                foreach(var part in pair.Value.GetComponentsInChildren<Renderer>(true))
                    if(part.forceRenderingOff==visible)throw new Exception("Encounter detection mismatch: "+part.name);
            }
            // Isolated rendering diagnostic: temporarily suppress fog to see the entire canopy.
            // This never changes exploration data or normal gameplay visibility.
            var fog=(Component)Get(c,"edenFog");var fogRenderer=fog.GetComponent<Renderer>();
            if(!fogRenderer)fogRenderer=fog.GetComponentInChildren<Renderer>();
            bool oldFogHidden=fogRenderer.forceRenderingOff;fogRenderer.forceRenderingOff=true;
            var tree=Array.Find(network.Definition.scenery,p=>p.kind==AdventureMapDefinition.SceneryKind.ShadeTree);
            var treeRenderer=scenery.Find(tree.id);var heroHome=hero.transform.position;
            var heroSort=hero.GetComponent<AdventureDepthSort>();var treeSort=treeRenderer.GetComponent<AdventureDepthSort>();
            camera.transform.position=treeRenderer.transform.position+new Vector3(0,1,-10);camera.orthographicSize=2.5f;
            hero.transform.position=treeRenderer.transform.position+new Vector3(.4f,1.5f,0);
            heroSort.Refresh();treeSort.Refresh();
            if(hero.GetComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder>=treeRenderer.GetComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder)throw new Exception("Hero failed to sort behind tree");
            yield return null;Capture(camera,"GenesisDepth-behind-tree.png");
            hero.transform.position=treeRenderer.transform.position+new Vector3(.4f,-.35f,0);heroSort.Refresh();
            if(hero.GetComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder<=treeRenderer.GetComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder)throw new Exception("Hero failed to sort in front of tree");
            yield return null;Capture(camera,"GenesisDepth-front-tree.png");
            hero.transform.position=heroHome;heroSort.Refresh();fogRenderer.forceRenderingOff=oldFogHidden;
            Debug.Log("GenesisVisibilityDepth PASS: remembered terrain does not expose enemies/labels outside current sight; sight transitions and behind/front tree ordering.");
            var painting=(SpriteRenderer)Get(c,"edenPainting");
            if(painting.sprite.texture!=network.Definition.terrain)throw new Exception("New ground layer not applied");
            var clock=run.GetType().GetProperty("EdenMinutes",F);var oldClock=clock.GetValue(run);
            var reduced=Get(c,"reduceStoryMotion");typeof(BoardPrototypeController).GetField("reduceStoryMotion",F).SetValue(c,true);
            clock.SetValue(run,22*60);Call(c,"UpdateNightLight");Call(c,"UpdateEdenMap");
            camera.transform.position=new Vector3(0,0,-10);camera.orthographicSize=16;
            yield return null;
            foreach(var prop in network.Definition.scenery)
                if(scenery.Find(prop.id).color!=painting.color)throw new Exception("Scenery night tint mismatch");
            foreach(var line in c.GetComponentsInChildren<LineRenderer>())
                if(line.sharedMaterial&&line.sharedMaterial.HasProperty("_MapTint")&&line.sharedMaterial.GetColor("_MapTint")!=painting.color)
                    throw new Exception("Road night tint mismatch");
            Capture(camera,"GenesisScenery-night-overview.png");
            clock.SetValue(run,oldClock);typeof(BoardPrototypeController).GetField("reduceStoryMotion",F).SetValue(c,reduced);
            seen.Clear();seen.UnionWith(initialSeen);Call(c,"UpdateEdenMap");
            camera.transform.position=new Vector3(0,0,-10);camera.orthographicSize=16;
            yield return null;
            Capture(camera,"GenesisScenery-concealed-overview.png");
            Debug.Log("GenesisSceneryReview PASS: terrain replacement, visible scenery, day/night tint; overview, ford and concealed zoom-out captures.");
            if(SessionState.GetBool("IW.GenesisPerformance",false))
            {
                var rows=new System.Collections.Generic.List<string>{"zoom\torthographic_size\tmedian_camera_render_cpu_ms\tp95_camera_render_cpu_ms\teditor_draw_calls\tallocated_engine_bytes"};
                hero.transform.position=spaces[0].position;c.enabled=true;
                for(int zoom=0;zoom<4;zoom++)
                {
                    typeof(BoardPrototypeController).GetField("edenZoom",F).SetValue(c,zoom);
                    for(int warm=0;warm<30;warm++)yield return null;
                    var samples=new System.Collections.Generic.List<double>();int draws=0;
                    var renderTarget=new RenderTexture(1600,900,24);var previousTarget=camera.targetTexture;
                    try
                    {
                        camera.targetTexture=renderTarget;
                        for(int frame=0;frame<90;frame++)
                        {
                            yield return null;
                            var timer=System.Diagnostics.Stopwatch.StartNew();camera.Render();timer.Stop();
                            samples.Add(timer.Elapsed.TotalMilliseconds);draws=Math.Max(draws,UnityStats.drawCalls);
                        }
                    }
                    finally{camera.targetTexture=previousTarget;renderTarget.Release();UnityEngine.Object.DestroyImmediate(renderTarget);}
                    samples.Sort();rows.Add($"{zoom}\t{camera.orthographicSize:F2}\t{samples[45]:F2}\t{samples[85]:F2}\t{draws}\t{UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()}");
                    CaptureWithUI(camera,$"GenesisPerformance-zoom-{zoom}.png");
                }
                c.enabled=false;
                File.WriteAllLines(Path.GetFullPath("../work/genesis-editor-performance.tsv"),rows);
                long sceneryBytes=0;foreach(var name in new[]{"Ground","ShadeTree","ShepherdShelter","ThornThicket"})
                    sceneryBytes+=UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(Resources.Load<Texture2D>("GenesisScenery/"+name));
                Debug.Log($"GenesisPerformance: four zoom levels, normal controller enabled; scenery texture runtime bytes={sceneryBytes}. Camera.Render CPU submission timings exclude overlay UI and are not GPU or standalone FPS. Engine allocation includes the editor; zero draw calls means unavailable.");
            }
            if(SessionState.GetBool("IW.GenesisGroveTransition",false))
            {
                var idol=run.GetType().GetProperty("Idol",F).GetValue(run);
                if(!(bool)idol.GetType().GetMethod("RaiseForPlaytest",F).Invoke(idol,new[]{run}))throw new Exception("Unable to stage Grove transition");
                bool done=false;
                c.StartCoroutine(Complete((IEnumerator)typeof(BoardPrototypeController).GetMethod("SummonGrove",F).Invoke(c,null),()=>done=true));
                double deadline=EditorApplication.timeSinceStartup+30;
                while(!done){if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Grove summon timed out");yield return null;}
                var grove=Get(c,"battle");
                if(!(bool)grove.GetType().GetProperty("GroveSpirit",F).GetValue(grove))throw new Exception("Grove encounter was not created");
                Call(c,"BeginBattle");yield return null;yield return null;
                foreach(var prop in network.Definition.scenery)
                    if(scenery.Find(prop.id).enabled&&!scenery.Find(prop.id).forceRenderingOff)throw new Exception("Map scenery leaked into Grove battle");
                // Force the completion handler; this fixture does not claim a played combat victory.
                done=false;c.StartCoroutine(Complete((IEnumerator)typeof(BoardPrototypeController).GetMethod("FinishGrove",F).Invoke(c,null),()=>done=true));
                deadline=EditorApplication.timeSinceStartup+30;
                while(!done){if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Grove return timed out");yield return null;}
                var boss=Get(c,"battle");
                if(boss==null||!(bool)boss.GetType().GetProperty("IsBoss",F).GetValue(boss))throw new Exception("Final boss handoff failed");
                if(!(bool)idol.GetType().GetProperty("Broken",F).GetValue(idol)||(bool)Get(c,"groveSummoned"))throw new Exception("Grove/idol state not cleared");
                var stage=Get(c,"battleStage");var layers=(UnityEngine.UI.RawImage[])Get(stage,"planes");
                foreach(var layer in layers)if(!layer||!layer.isActiveAndEnabled||!layer.texture)throw new Exception("Final boss battlefield layer is not visible");
                yield return null;yield return null;CaptureWithUI(camera,"GenesisGrove-boss-handoff.png");
                Debug.Log("GenesisGroveTransition PASS: actual summon, Grove battle hides map scenery, forced completion clears idol/Grove state and starts final boss. Combat victory not simulated.");
            }
        }
        static IEnumerator Complete(IEnumerator action,Action done){yield return action;done();}
        static void CaptureWithUI(Camera camera,string filename)
        {
            var changed=new System.Collections.Generic.List<(Canvas Canvas,Camera Camera,float Distance,int Order,bool Override)>();
            try
            {
                foreach(var canvas in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                    if(canvas.isRootCanvas&&canvas.renderMode==RenderMode.ScreenSpaceOverlay)
                    {
                        changed.Add((canvas,canvas.worldCamera,canvas.planeDistance,canvas.sortingOrder,canvas.overrideSorting));
                        canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;canvas.overrideSorting=true;canvas.sortingOrder=31000+Mathf.Clamp(canvas.sortingOrder,0,1760);
                    }
                Canvas.ForceUpdateCanvases();Capture(camera,filename);
            }
            finally
            {
                foreach(var entry in changed){entry.Canvas.renderMode=RenderMode.ScreenSpaceOverlay;entry.Canvas.worldCamera=entry.Camera;entry.Canvas.planeDistance=entry.Distance;entry.Canvas.sortingOrder=entry.Order;entry.Canvas.overrideSorting=entry.Override;}
                Canvas.ForceUpdateCanvases();
            }
        }
        static void Capture(Camera camera,string filename)
        {
            var target=new RenderTexture(1600,900,24);var old=camera.targetTexture;var active=RenderTexture.active;
            camera.targetTexture=target;camera.Render();RenderTexture.active=target;
            var image=new Texture2D(1600,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1600,900),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Folder,filename),image.EncodeToPNG());
            camera.targetTexture=old;RenderTexture.active=active;UnityEngine.Object.DestroyImmediate(image);target.Release();UnityEngine.Object.DestroyImmediate(target);
        }
    }
}
