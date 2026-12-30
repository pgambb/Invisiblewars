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
        public static void RunPatrolRecovery(){SessionState.SetBool("IW.PatrolRecovery",true);Run();}
        public static void RunMapInput(){SessionState.SetBool("IW.MapInput",true);Run();}
        public static void RunSinaiMapInput()
        {
            SessionState.SetString("IW.WalkScene","WildernessPursuit");
            RunMapInput();
        }
        [MenuItem("Invisible Wars/Adventure Maps/Verify Genesis campaign playback")]
        public static void Run()
        {
            SessionState.SetBool(Key,true);SessionState.EraseBool("IW.LoadingCaptured");Isolate();
            if(SessionState.GetBool("IW.GenesisLegacyResume",false))GenesisCampaignCompatibilityQA.PrepareResumeFixture();
            EditorSceneManager.OpenScene("Assets/Scenes/"+SessionState.GetString("IW.WalkScene","GeneratedBoardPrototype")+".unity");EditorApplication.EnterPlaymode();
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
                if(EditorApplication.timeSinceStartup-started>360)throw new Exception("Genesis playback timed out");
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
        public static void RunNoahValley()
        {
            SessionState.SetString("IW.WalkScene","NoahValley");
            RunCampaignWalking();
        }
        public static void RunSinai()
        {
            SessionState.SetString("IW.WalkScene","WildernessPursuit");
            RunCampaignWalking();
        }
        public static void RunJosephFields()
        {
            SessionState.SetString("IW.WalkScene","JosephCanaan");
            RunCampaignWalking();
        }
        public static void RunSinaiTwins()
        {
            SessionState.SetString("IW.WalkScene","WildernessPursuit");
            SessionState.SetBool("IW.TwinsReview",true);
            Run();
        }
        public static void RunExodusVolley()
        {
            SessionState.SetString("IW.WalkScene","MosesExodus");
            SessionState.SetBool("IW.VolleyReview",true);
            Run();
        }
        public static void RunExodusCoast()
        {
            SessionState.SetString("IW.WalkScene","MosesExodus");
            RunCampaignWalking();
        }
        public static void RunJacobValley()
        {
            SessionState.SetString("IW.WalkScene","JacobNight");
            RunCampaignWalking();
        }
        public static void RunAbrahamWilderness()
        {
            SessionState.SetString("IW.WalkScene","AbrahamWilderness");
            RunCampaignWalking();
        }
        public static void RunCampaignWalking(){SessionState.SetBool("IW.CampaignWalk",true);Run();}
        static IEnumerator CampaignWalk(BoardPrototypeController c)
        {
            Time.captureFramerate=30;
            AudioListener.pause=true;
            var single=SessionState.GetString("IW.WalkScene","");
            SessionState.EraseString("IW.WalkScene");
            foreach(string scene in single.Length>0?new[]{single}:new[]{"GeneratedBoardPrototype","NoahValley","AbrahamWilderness","JacobNight","JosephCanaan","MosesExodus","WildernessPursuit"})
            {
                if(c.gameObject.scene.name!=scene)
                {
                    UnityEngine.SceneManagement.SceneManager.LoadScene(scene);
                    yield return null;
                    c=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
                    while(c.gameObject.scene.name!=scene || !(bool)Get(c,"initializationComplete"))
                    {
                        yield return null;
                        c=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
                    }
                }
                c.enabled=false;
                c.StopAllCoroutines();
                typeof(BoardPrototypeController).GetField("storyRunning",F).SetValue(c,false);
                if(Get(c,"occupationBackdrop") is GameObject backdrop)backdrop.SetActive(false);
                ((GameObject)Get(c,"boardPanel")).SetActive(true);
                Call(c,"RestoreBoardRenderers");
                var roads=c.GetComponent<AdventureRoads>();
                var actors=c.GetComponent<BoardActors>();
                var stops=(Transform[])Get(c,"spaces");
                var hero=(Transform)Get(c,"hero");
                if(!roads || roads.Count==0)throw new Exception(scene+" missing roads");
                foreach(var edge in roads.Definition.roads)
                {
                    Vector3 prev=stops[(int)edge.from].position;
                    for(int i=0;i<=40;i++)
                    {
                        var point=roads.At(edge.from,edge.to,i/40f);
                        if(Vector3.Distance(point,roads.At(edge.to,edge.from,1-i/40f))>.001f ||
                           i==0 && Vector3.Distance(point,prev)>.001f ||
                           i==40 && Vector3.Distance(point,stops[(int)edge.to].position)>.001f)
                            throw new Exception(scene+" disconnected "+edge.from+" to "+edge.to);
                        prev=point;
                    }
                }
                var first=roads.Definition.roads[0];
                hero.position=stops[(int)first.from].position;
                int frames=0;
                foreach(var end in new[]{first.to,first.from})
                {
                    var goal=stops[(int)end].position;
                    var walk=actors.MoveHero(goal);
                    var last=hero.position;
                    while(walk.MoveNext())
                    {
                        if(Vector3.Distance(last,hero.position)>.082f || ++frames>1500)throw new Exception(scene+" skipped or stalled");
                        last=hero.position;
                        yield return null;
                    }
                    if(hero.position!=goal || Vector3.Distance(last,goal)>.082f)throw new Exception(scene+" landing failed");
                }
                if(frames<38)throw new Exception(scene+" walk too short");
                if(scene!="WildernessPursuit")
                {
                    var run=Get(c,"run");
                    typeof(BoardPrototypeController).GetField("edenPreparedRoll",F).SetValue(c,run.GetType().GetProperty("RollNumber",F).GetValue(run));
                    Call(c,"UpdateEdenMap");
                    var playback=c.EdenWalkingCheck();
                    while(playback.MoveNext())yield return null;
                }
                else
                {
                    var trail=(Vector3[])Get(c,"wildView").GetType().GetProperty("AscendingTrail",F).GetValue(Get(c,"wildView"));
                    hero.position=stops[10].position;
                    var ascent=actors.MoveHero(stops[45].position,trail);
                    var previous=hero.position;
                    while(ascent.MoveNext())
                    {
                        float step=Vector3.Distance(previous,hero.position);
                        if(step>.082f)throw new Exception("Ascent jump");
                        previous=hero.position;
                        yield return null;
                    }
                    if(hero.position!=stops[45].position)throw new Exception("Nebo landing");
                    var chase=RecordMapSequence(c,true);
                    while(chase.MoveNext())
                    {
                        yield return null;
                    }
                    Camera.main.orthographicSize=10.5f;Camera.main.transform.position=new Vector3(0,0,-10);
                }
                Capture(Camera.main,"Walk-"+scene+".png");
                if(scene is "JosephCanaan" or "MosesExodus")
                {
                    bool coast=scene=="MosesExodus";
                    var scenery=c.GetComponent<AdventureScenery>();
                    if(!scenery.HasTerrain || !scenery.Find(coast?"Camp":"Village") ||
                        stops.Length!=(coast?51:60) || roads.Count!=(coast?51:63))
                        throw new Exception(scene+" landscape or road network changed");
                    if(single.Length>0)
                    {
                        var film=RecordApproach(c,actors,stops,coast?"ExodusApproach.mp4":"JosephMarket.mp4",coast
                            ? new[]{BoardSpace.Warrior,BoardSpace.TetherLines,BoardSpace.BurntCart,BoardSpace.SplitStone,BoardSpace.Fork}
                            : new[]{BoardSpace.Warrior,BoardSpace.TetherLines,BoardSpace.WorkLane,BoardSpace.SawPit,BoardSpace.BurntCart});
                        while(film.MoveNext())yield return null;
                    }
                    var camera=Camera.main;
                    camera.transform.position=new Vector3(0,0,-10);camera.orthographicSize=15.18f;
                    Capture(camera,coast?"Exodus-Coast.png":"Joseph-Fields.png");
                    if(coast&&single.Length>0)
                    {
                        var crossing=RecordMapSequence(c);
                        while(crossing.MoveNext())yield return null;
                    }
                }
                if(scene is "NoahValley" or "AbrahamWilderness" or "JacobNight")
                {
                    bool abraham=scene=="AbrahamWilderness";
                    bool jacob=scene=="JacobNight";
                    var label=jacob?"Jacob":abraham?"Abraham":"Noah";
                    if(single.Length>0)
                    {
                        var film=RecordApproach(c,actors,stops,jacob?"JacobCamp.mp4":abraham?"AbrahamCamp.mp4":"NoahGate.mp4",jacob
                            ? new[]{BoardSpace.CampLantern,BoardSpace.TetherLines,BoardSpace.GiftDroves,BoardSpace.WorkLane,BoardSpace.NightWatch}
                            : abraham
                            ? new[]{BoardSpace.Warrior,BoardSpace.TetherLines,BoardSpace.WorkLane,BoardSpace.SawPit}
                            : new[]{BoardSpace.Fork,BoardSpace.UpperRoute,BoardSpace.WorkLane});
                        while(film.MoveNext())yield return null;
                    }
                    var scenery=c.GetComponent<AdventureScenery>();
                    if(jacob)
                    {
                        int crossings=Array.FindAll(roads.Definition.roads,edge=>edge.crossing).Length;
                        if(crossings!=4 || stops.Length!=60 || roads.Count!=63)throw new Exception("Jacob road network changed");
                        if(single.Length>0)
                        {
                            var run=Get(c,"run");
                            void CheckAngel(bool visible)
                            {
                                var angel=actors.transform.Find("Jabbok angel marker");
                                var ladder=actors.transform.Find("Ladder Landmark").GetComponent<SpriteRenderer>();
                                foreach(var part in angel.GetComponentsInChildren<SpriteRenderer>(true))
                                    if(part.forceRenderingOff==visible)throw new Exception("Visibility mismatch on "+part.name);
                                if(ladder.forceRenderingOff==visible)throw new Exception("Ladder visibility mismatch");
                            }
                            CheckAngel(false);
                            run.GetType().GetProperty("EdenMinutes",F).SetValue(run,22*60);
                            var reduced=typeof(BoardPrototypeController).GetField("reduceStoryMotion",F);
                            var saved=reduced.GetValue(c);
                            reduced.SetValue(c,true);
                            Call(c,"UpdateNightLight");
                            reduced.SetValue(c,saved);
                            run.GetType().GetProperty("Position",F).SetValue(run,BoardSpace.Reeds);
                            hero.position=stops[(int)BoardSpace.Reeds].position;
                            Call(run,"RevealEdenArrival");
                            Call(c,"UpdateEdenMap");
                            var ford=RecordApproach(c,actors,stops,"JacobFord.mp4",new[]{BoardSpace.CreekBridge,BoardSpace.MoonPool,BoardSpace.JabbokBank});
                            CheckAngel(true);
                            while(ford.MoveNext())yield return null;
                            CheckAngel(true);
                            Capture(Camera.main,"Jacob-NightFord.png");
                            run.GetType().GetProperty("EdenMinutes",F).SetValue(run,13*60);
                            reduced.SetValue(c,true);
                            Call(c,"UpdateNightLight");
                            reduced.SetValue(c,saved);
                            Call(c,"UpdateEdenMap");
                        }
                    }
                    foreach(var id in jacob?new[]{"TravelingCamp","Bluff","Jabbok","Moon"}:abraham?new[]{"Camp","Village","Well","Waystation"}:new[]{"Ark","TowerWest","TowerEast"})
                        if(!scenery.HasTerrain || !scenery.Find(id))throw new Exception(label+" landmark missing "+id);
                    var camera=Camera.main;
                    foreach(var stop in jacob?new[]{BoardSpace.Start,BoardSpace.Ravine,BoardSpace.JabbokBank,BoardSpace.Shallows}:abraham?new[]{BoardSpace.Start,BoardSpace.WadiShelf,BoardSpace.Rejoin,BoardSpace.BramblePass}:new[]{BoardSpace.Fork,BoardSpace.Boss,BoardSpace.CreekBank})
                    {
                        var p=stops[(int)stop].position;
                        camera.transform.position=new Vector3(Mathf.Clamp(p.x,-18,18),Mathf.Clamp(p.y,-10,10),-10);
                        camera.orthographicSize=5;
                        Capture(camera,label+"-"+stop+".png");
                    }
                    camera.transform.position=new Vector3(0,0,-10);camera.orthographicSize=15.18f;
                    Capture(camera,jacob?"Jacob-Valley.png":abraham?"Abraham-Wilderness.png":"Noah-Valley.png");
                }
                Debug.Log($"CampaignWalking PASS {scene} roads={roads.Count} frames={frames}");
            }
        }
        static void WriteFrame(Camera camera,RenderTexture target,Texture2D frame,UnityEditor.Media.MediaEncoder movie)
        {
            var old=camera.targetTexture;var active=RenderTexture.active;
            try
            {
                camera.targetTexture=target;camera.Render();RenderTexture.active=target;
                frame.ReadPixels(new Rect(0,0,1280,720),0,0);
                frame.Apply();
                if(!movie.AddFrame(frame))throw new Exception("Map frame rejected");
            }
            finally{camera.targetTexture=old;RenderTexture.active=active;}
        }

        static IEnumerator RecordMapSequence(BoardPrototypeController c,bool sinai=false)
        {
            var target=RenderTexture.GetTemporary(1280,720,24);
            var frame=new Texture2D(1280,720,TextureFormat.RGBA32,false);
            var track=new UnityEditor.Media.VideoTrackAttributes{frameRate=new UnityEditor.Media.MediaRational(30),width=1280,height=720,includeAlpha=false};
            try
            {
                using var movie=new UnityEditor.Media.MediaEncoder(Path.Combine(Folder,sinai?"Sinai-Chase.mp4":"Exodus-Pillars.mp4"),track);
                // EditorApplication.update drives the fixture, including nested animation iterators.
                var stack=new System.Collections.Generic.Stack<IEnumerator>();
                int percent=25;
                stack.Push(sinai?c.SinaiChaseReview():c.ExodusWalkingCheck());
                while(stack.Count>0)
                {
                    var action=stack.Peek();
                    if(!action.MoveNext()){stack.Pop();continue;}
                    if(action.Current is IEnumerator child){stack.Push(child);continue;}
                    if(!sinai)c.FrameExodusReview();
                    if(!sinai && percent<=100 && c.ExodusOpening>=percent*.01f)
                    {
                        Capture(Camera.main,"Pillars-Sea-"+percent+".png");
                        percent+=25;
                    }
                    if(action.Current is string name)Capture(Camera.main,(sinai?"":"Presence-")+name+".png");
                    WriteFrame(Camera.main,target,frame,movie);
                    yield return null;
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(frame);
                RenderTexture.ReleaseTemporary(target);
            }
        }

        static IEnumerator RecordApproach(BoardPrototypeController c,BoardActors actors,Transform[] stops,string filename,BoardSpace[] path)
        {
            var camera=Camera.main;
            var run=Get(c,"run");
            var hero=(Transform)Get(c,"hero");
            var target=RenderTexture.GetTemporary(1280,720,24);
            var frame=new Texture2D(1280,720,TextureFormat.RGBA32,false);
            var wildlife=c.GetComponentInChildren<EdenWildlife>();
            if(!wildlife || wildlife.Count<3)throw new Exception("Missing wildlife");
            var track=new UnityEditor.Media.VideoTrackAttributes{frameRate=new UnityEditor.Media.MediaRational(30),width=1280,height=720,includeAlpha=false};
            typeof(BoardPrototypeController).GetField("moving",F).SetValue(c,true);
            try
            {
                using var movie=new UnityEditor.Media.MediaEncoder(Path.Combine(Folder,filename),track);
                foreach(var stop in path)
                {
                    run.GetType().GetProperty("Position",F).SetValue(run,stop);
                    var walk=actors.MoveHero(stops[(int)stop].position);
                    var last=hero.position;
                    while(walk.MoveNext())
                    {
                        if(Vector3.Distance(last,hero.position)>.082f)throw new Exception("Map walker skipped a step");
                        last=hero.position;
                        Call(c,"UpdateEdenMap");
                        wildlife.Tick(true,false,false,((SpriteRenderer)Get(c,"nightTerrain")).color,1f/30,camera);
                        WriteFrame(camera,target,frame,movie);
                        yield return null;
                    }
                    Call(run,"RevealEdenArrival");
                }
                Debug.Log($"Walk recording {filename} wildlife={wildlife.Count} visible={wildlife.VisibleCount}");
            }
            finally
            {
                typeof(BoardPrototypeController).GetField("moving",F).SetValue(c,false);
                UnityEngine.Object.DestroyImmediate(frame);
                RenderTexture.ReleaseTemporary(target);
            }
        }
        static IEnumerator Check(BoardPrototypeController c)
        {
            if (SessionState.GetBool("IW.MapInput",false))
            {
                SessionState.EraseBool("IW.MapInput");
                SessionState.EraseString("IW.WalkScene");
                var input = GenesisMapQA.CheckMapInput(c);
                while(input.MoveNext()) yield return input.Current;
                yield break;
            }
            if (SessionState.GetBool("IW.PatrolRecovery", false))
            {
                SessionState.EraseBool("IW.PatrolRecovery");
                var test = GenesisMapQA.CheckPatrolRecovery(c);
                while (test.MoveNext()) yield return null;
                yield break;
            }
            bool twins=SessionState.GetBool("IW.TwinsReview",false);
            if (twins||SessionState.GetBool("IW.VolleyReview",false))
            {
                SessionState.EraseBool("IW.TwinsReview");
                SessionState.EraseBool("IW.VolleyReview");
                SessionState.EraseString("IW.WalkScene");
                Time.captureFramerate=30;
                var shots=Environment.GetEnvironmentVariable("IW_VISUAL_REVIEW_DIR") ?? Folder;
                Directory.CreateDirectory(shots);
                var test=twins?c.SinaiTwinsCheck():c.ExodusVolleyCheck();
                while(test.MoveNext())
                {
                    if(test.Current is string shot) CaptureWithUI(Camera.main,Path.Combine(shots,shot+".png"));
                    yield return null;
                }
                Debug.Log(twins?"PASS Sinai summit and Twin Captors":"PASS Moses volley timing, item, equipment and chariot screens");
                yield break;
            }
            if(SessionState.GetBool("IW.CampaignWalk",false))
            {
                SessionState.EraseBool("IW.CampaignWalk");
                var test=CampaignWalk(c);
                while(test.MoveNext())yield return null;
                yield break;
            }
            c.enabled=false;AudioListener.pause=true;
            if(SessionState.GetBool("IW.LoadingCaptured",false))
            {
                if(UnityEngine.Object.FindFirstObjectByType<StartupLoadingView>() is { Blocking:true })throw new Exception("Loading overlay survived initialization");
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
