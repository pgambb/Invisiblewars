using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Media;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Unity.Collections;
using Object=UnityEngine.Object;

namespace InvisibleWars.Editor
{
    public static partial class CombatVisualReview
    {
        const string TitleKey="IW.ThresholdReview", FilmKey="IW.ThresholdFilm", WatchmanTitleKey="IW.SeatedWatchmanTitle";
        const int FPS=24, Rate=48000;
        static int frame, menuFrames, visionCount, titlesOpened;
        static double deadline;
        static float lastSight,lastOmen,peak;
        static bool disturbance;
        static Texture2D still;
        static RenderTexture surface;
        static MediaEncoder encoder;
        static StartupLoadingView screen;
        static readonly Dictionary<AudioSource,float[]> samples=new();
        static readonly Dictionary<AudioSource,double> cursor=new();
        static AudioSource travel;
        static readonly int[] samplesAt={1,3,5,7,9,11,13,16,22,39,68,79,90};
        public static void TitleCatalog()
        {
            var names=Array.ConvertAll(Resources.LoadAll<BibleQuestionBank>(string.Empty),b=>b.name);
            if(!System.Linq.Enumerable.SequenceEqual(names,StartupLoadingView.BankPaths))
                throw new Exception("Reconcile Threshold bank paths with "+string.Join(", ",names));
            Debug.Log("PASS title resource order and coverage "+names.Length);
            EditorApplication.Exit(0);
        }
        static UnityEngine.InputSystem.Gamepad reviewPad;
        static int padFrame;
        static void CheckTitleInput()
        {
            var keyboard=UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>();
            var mouse=UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Mouse>();
            var pad=UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Gamepad>();
            try
            {
                foreach(var device in new UnityEngine.InputSystem.InputDevice[]{keyboard,mouse,pad})
                    if(!device.enabled)UnityEngine.InputSystem.InputSystem.EnableDevice(device);
                void AssertPressed(string device)
                {
                    UnityEngine.InputSystem.InputSystem.Update();
                    if(!(bool)typeof(StartupLoadingView).GetMethod("Pressed",F).Invoke(screen,null))
                        throw new Exception(device+" failed to advance the title");
                    UnityEngine.InputSystem.InputSystem.Update();
                    if((bool)typeof(StartupLoadingView).GetMethod("Pressed",F).Invoke(screen,null))
                        throw new Exception(device+" repeated a held input");
                }
                UnityEngine.InputSystem.InputSystem.QueueStateEvent(keyboard,new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.Space));
                AssertPressed("keyboard");
                UnityEngine.InputSystem.InputSystem.QueueStateEvent(mouse,new UnityEngine.InputSystem.LowLevel.MouseState{buttons=1});
                AssertPressed("mouse");
                UnityEngine.InputSystem.InputSystem.QueueStateEvent(pad,new UnityEngine.InputSystem.LowLevel.GamepadState().WithButton(UnityEngine.InputSystem.LowLevel.GamepadButton.South));
                // With the game view unfocused Unity defers controller events to the player update.
                reviewPad=pad;padFrame=Time.frameCount;
            }
            finally
            {
                if(reviewPad==null)UnityEngine.InputSystem.InputSystem.RemoveDevice(pad);
                UnityEngine.InputSystem.InputSystem.RemoveDevice(mouse);
                UnityEngine.InputSystem.InputSystem.RemoveDevice(keyboard);
            }
        }
        static void CheckTitleMenu(BoardPrototypeController board)
        {
            // Exercise real callbacks without selecting a save or persisting a layout.
            var window=(RectTransform)Get(board,"titleActions");
            var layout=Get(board,"layout");
            var positions=(Vector2[])Get(layout,"positions");
            var oldJson=JsonUtility.ToJson(layout);
            var old=(Vector2[])positions.Clone();
            Array.Resize(ref old,18);
            Set(layout,"positions",old);
            Call(board,"ReadLayout",JsonUtility.ToJson(layout));
            var migrated=Get(board,"layout");
            var result=(Vector2[])Get(migrated,"positions");
            if(result.Length!=positions.Length||result[18]!=new Vector2(.5f,.5f))throw new Exception("Menu migration");
            for(int i=0;i<18;i++)if(old[i]!=result[i])throw new Exception("Moved legacy panel");
            foreach(int size in new[]{-4,0,10})
            {
                Set(migrated,"titleSteps",size);
                Call(board,"RefreshBattleFrames");
                if(Mathf.Abs(window.localScale.x-(1+size*.05f))>.01f)throw new Exception("Menu scaling");
                Grab("menu-size-"+size,1280,720);
            }
            Call(board,"ReadLayout",oldJson);
            Call(board,"RefreshBattleFrames");
            ((Button)Get(board,"newGameButton")).onClick.Invoke();
            if(!((GameObject)Get(board,"nameMenu")).activeInHierarchy)throw new Exception("New game");
            Call(board,"ShowTitleMenu");
            ((Button)Get(board,"loadGameButton")).onClick.Invoke();
            if(!((GameObject)Get(board,"loadMenu")).activeInHierarchy)throw new Exception("Load game");
            CheckCampaignPages(board);
            Debug.Log("PASS title menu callbacks, legacy layout, 80/100/150 percent");
        }
        static void CheckCampaignPages(BoardPrototypeController board)
        {
            var pages=(RectTransform[])Get(board,"campaignPages");
            var state=Get(board,"layout");
            var old=JsonUtility.ToJson(state);
            var positions=(Vector2[])Get(state,"positions");
            var legacy=(Vector2[])positions.Clone();
            Array.Resize(ref legacy,19);
            legacy[18]=new Vector2(.64f,.23f);
            Set(state,"positions",legacy);
            Call(board,"ReadLayout",JsonUtility.ToJson(state));
            var migrated=(Vector2[])Get(Get(board,"layout"),"positions");
            if(migrated.Length!=positions.Length||migrated[18]!=legacy[18])throw new Exception("Lost release 97 title position");
            for(int i=19;i<24;i++)if(migrated[i]!=Vector2.one*.5f)throw new Exception("Page migration");
            var prior=(Vector2[])migrated.Clone();
            Array.Resize(ref prior,26);
            prior[25]=new Vector2(.87f,.92f);
            Set(Get(board,"layout"),"positions",prior);
            Call(board,"ReadLayout",JsonUtility.ToJson(Get(board,"layout")));
            var upgraded=(Vector2[])Get(Get(board,"layout"),"positions");
            if(upgraded.Length!=27||upgraded[25]!=prior[25]||upgraded[26]!=positions[26])throw new Exception("Defeat migration");
            Call(board,"ReadLayout",old);
            state=Get(board,"layout");
            Call(board,"RefreshBattleFrames");
            if(((Button)Get(board,"loadConfirm")).interactable)throw new Exception("Expected empty test store");
            Grab("empty",1280,720);
            Call(board,"CloseLoadMenu");
            Call(board,"OpenNameMenu");
            Grab("name",1280,720);
            Call(board,"ShowTitleMenu");
            var storePath=(string)typeof(BoardPrototypeController).GetField("QuestionHistoryTestDirectory",F).GetValue(null);
            if(storePath!=Path.Combine(Folder,"isolated-saves"))throw new Exception("Not isolated");
            var names=new[]{"Knight","Scholar","Archaeologist","Minister","The return of the prodigal son","Selah Bennett"};
            for(int i=names.Length-1;i>=0;i--)
            {
                Set(board,"saveId",Guid.NewGuid().ToString("N"));
                Set(board,"saveName",names[i]);
                Set(board,"occupation",(HeroOccupation)i);
                Set(board,"warriorHealth",10);
                Set(board,"warriorFaith",0);
                Call(board,"WriteBoardCheckpoint",false);
            }
            Call(board,"OpenLoadMenu");
            var saves=(System.Collections.IList)Get(board,"savedCampaigns");
            if(saves.Count!=names.Length)throw new Exception("Expected six isolated saves, got "+saves.Count);
            for(int i=0;i<names.Length;i++)
            {
                if(i>0)((Button)Get(board,"loadNext")).onClick.Invoke();
                if((int)Get(board,"selectedSave")!=i)throw new Exception("Save browsing");
                Grab("load-"+i,1280,720);
            }
            ((Button)Get(board,"loadDelete")).onClick.Invoke();
            Grab("delete",1280,720);
            ((Button)Get(board,"deleteSaveCancel")).onClick.Invoke();
            if(saves.Count!=names.Length||(int)Get(board,"selectedSave")!=names.Length-1)throw new Exception("Deletion cancel");
            ((Button)Get(board,"loadPrevious")).onClick.Invoke();
            if((int)Get(board,"selectedSave")!=names.Length-2)throw new Exception("Previous checkpoint");
            ((Button)Get(board,"loadDelete")).onClick.Invoke();
            Call(board,"DeleteSelectedSave");
            if(saves.Count!=names.Length-1||Directory.GetFiles(storePath,"*.json").Length!=names.Length-1)throw new Exception("Isolated deletion");
            Call(board,"CloseLoadMenu");
            var kind=typeof(BoardPrototypeController).GetNestedType("LayoutPart",F);
            string[] settings={"loadSteps","nameSteps","deleteSteps","foundSteps","encounterSteps","journeySteps","menuSteps","defeatSteps"};
            for(int i=0;i<pages.Length;i++)
            {
                if(settings[i]=="menuSteps")continue; // Separate corner button
                var preview=new GameObject("Review page",typeof(RectTransform),typeof(Image)).GetComponent<RectTransform>();
                preview.SetParent(pages[0].parent.parent,false);
                var part=Enum.ToObject(kind,19+i);
                Call(board,"DrawCampaignPage",preview,part,true);
                foreach(int steps in new[]{-4,0,10})
                {
                    Set(state,settings[i],steps);
                    Grab("page-"+part+"-"+steps,steps<0?1024:steps==0?1280:2560,steps<0?768:steps==0?720:1080,()=>
                    {
                        Call(board,"RefreshBattleFrames");
                        Call(board,"PlaceCombatFrame",preview,part,true);
                        var canvas=((RectTransform)Get(board,"layoutScreen")).rect.size;
                        float expected=Mathf.Min(1+steps*.05f,canvas.x/preview.rect.width,canvas.y/preview.rect.height);
                        if((pages[i] && (preview.localScale!=pages[i].localScale||preview.rect!=pages[i].rect))||
                            Mathf.Abs(preview.localScale.x-expected)>.001f)throw new Exception($"Scale {part} expected {expected}, got {preview.localScale.x}");
                    });
                }
                Object.DestroyImmediate(preview.gameObject);
            }
            Call(board,"ReadLayout",old);
            Call(board,"RefreshBattleFrames");
            Call(board,"OpenExitMenu");
            Call(board,"OpenLayoutEditor");
            var samples=(RectTransform[])Get(board,"samples");
            for (int i=19;i<samples.Length;i++)
            {
                var part=Enum.ToObject(kind,i);
                Set(board,"editingPart",part);
                Call(board,"RefreshLayoutEditor");
                if (!samples[i].gameObject.activeInHierarchy) throw new Exception("Preview "+part);
                if(i==24) Grab("arrange-journey",1280,720,()=>Call(board,"RefreshLayoutEditor"));
            }
            Debug.Log("PASS campaign pages, six isolated saves, cancel and delete, layout migration and scaling");
        }
        public static void TitleProof()=>OpenTitle(false);
        public static void TitleFilm()=>OpenTitle(true);
        public static void TitleWatchmanProof()
        {
            SessionState.SetBool(WatchmanTitleKey,true);
            OpenTitle(false);
        }
        static void CheckSeatedWatchman()
        {
            var heroes=(RawImage[])Get(screen,"heroes");
            var reflection=((RawImage[])Get(screen,"echoes"))[6];
            var actor=heroes[6];
            if(actor.texture?.name!="Watch6"||reflection.texture!=actor.texture)
                throw new Exception("Seated Watchman title texture or reflection missing");
            var contact=actor.rectTransform.anchoredPosition;
            float savedClock=(float)Get(screen,"clock");
            screen.SetReduced(true);
            Rect rest=actor.uvRect;
            Grab("drubles-title-rest",1672,941);
            screen.SetReduced(false);
            Set(screen,"clock",18.55f);
            screen.Step(0);
            if(actor.uvRect==rest||actor.rectTransform.anchoredPosition!=contact||reflection.uvRect.height>=0)
                throw new Exception("Seated Watchman glance changed the ground contact or failed to play");
            Grab("drubles-title-glance",1672,941);
            Grab("drubles-title-4x3",1024,768);
            Grab("drubles-title-ultrawide",1680,720);
            screen.SetReduced(true);
            if(actor.uvRect!=rest)
                throw new Exception("Seated Watchman must use the still pose in reduced motion");
            Set(screen,"clock",savedClock);
            screen.SetReduced(false);
            screen.Step(0);
            Debug.Log("PASS seated Watchman title art, still pose, glance, fixed contact, and reflection");
        }
        static void OpenTitle(bool film)
        {
            SessionState.SetBool(TitleKey,true);SessionState.SetBool(FilmKey,film);
            Isolate();
            EditorSceneManager.OpenScene("Assets/Scenes/GeneratedBoardPrototype.unity");
            EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        static void TitleHook()
        {
            if(SessionState.GetBool(TitleKey,false))Isolate();
            EditorApplication.update-=RecordTitle;
            EditorApplication.update+=RecordTitle;
        }
        static void FinishTitle(int code)
        {
            SessionState.EraseBool(TitleKey);SessionState.EraseBool(FilmKey);SessionState.EraseBool(WatchmanTitleKey);
            encoder?.Dispose();encoder=null;
            if(surface)Object.DestroyImmediate(surface);
            if(still)Object.DestroyImmediate(still);
            EditorApplication.Exit(code);
        }
        static void RecordTitle()
        {
            if(!SessionState.GetBool(TitleKey,false)||!EditorApplication.isPlaying)return;
            try
            {
                bool film=SessionState.GetBool(FilmKey,false);
                if(deadline==0)deadline=EditorApplication.timeSinceStartup+800;
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Title timeout");
                if(!screen)screen=Object.FindFirstObjectByType<StartupLoadingView>();
                if(!screen||!Camera.main)return;
                if((bool)Get(screen,"failed"))throw new Exception("Startup failed at "+Get(screen,"stageName"));
                if(frame==0)
                {
                    Time.captureFramerate=FPS;
                    if(!screen.ReviewClock)throw new Exception("Review clock missing");
                    if(film)
                    {
                        encoder=new MediaEncoder(Path.Combine(Folder,"Invisible-Wars-Threshold.mp4"),
                            new VideoTrackAttributes{width=1280,height=720,frameRate=new MediaRational(FPS),includeAlpha=false},
                            new AudioTrackAttributes{sampleRate=new MediaRational(Rate),channelCount=2,language="eng"});
                    }
                    Debug.Log("Title review start");
                }
                if(!screen.Ready&&frame>=FPS*12)return;
                if(!film&&!screen.Ready)
                {
                    if(frame==1){screen.Advance();if(screen.InMenu)throw new Exception("Early access");}
                    frame++;return;
                }
                if(!film&&screen.Ready&&titlesOpened==0)
                {
                    titlesOpened++;
                    screen.SetReduced(true);
                    var art=(Material)Get(screen,"environment");
                    art.SetFloat("_Brand",0);
                    foreach(var text in screen.GetComponentsInChildren<TMPro.TMP_Text>())text.alpha=0;
                    ((RawImage)Get(screen,"logo")).enabled=false;
                    Grab("ThresholdWatch",1672,941);
                    ((RawImage)Get(screen,"logo")).enabled=true;
                    CheckTitleInput();
                    screen.SetReduced(true);Grab("still",1280,720);
                    screen.SetReduced(false);
                    Grab("standard",1024,768);Grab("wide",1680,720);
                    if(SessionState.GetBool(WatchmanTitleKey,false))CheckSeatedWatchman();
                }
                if(reviewPad!=null)
                {
                    if(Time.frameCount==padFrame)return;
                    try
                    {
                        if(!(bool)typeof(StartupLoadingView).GetMethod("Pressed",F).Invoke(screen,null))
                            throw new Exception("Gamepad did not advance after player update");
                        if((bool)typeof(StartupLoadingView).GetMethod("Pressed",F).Invoke(screen,null))
                            throw new Exception("Repeated controller input");
                        Debug.Log("PASS title keyboard, mouse and gamepad rising edges");
                    }
                    finally
                    {
                        UnityEngine.InputSystem.InputSystem.RemoveDevice(reviewPad);
                        reviewPad=null;
                    }
                }
                if(screen.Ready&&travel==null)
                {
                    var player=Object.FindFirstObjectByType<PrototypeAudio>();
                    if(player)travel=Get(player,"travel") as AudioSource;
                    Debug.Log("Title loading complete at frame "+frame);
                }
                screen.Step(film?1f/FPS:.22f);
                bool snapshot=false;
                if(screen.Vision>.8f&&lastSight<=.8f){
                    visionCount++;snapshot=true;Debug.Log("Title vision "+visionCount+" at "+screen.Age);
                }
                if(screen.Omen>.93f&&lastOmen<=.93f){
                    disturbance=snapshot=true;Debug.Log("Title presence at "+screen.Age);
                }
                if(screen.InMenu)menuFrames++;
                if(film)
                {
                    Grab(null,1280,720);
                    if(!encoder.AddFrame(still))throw new Exception("Title frame rejected");
                    MixTrack();
                    if(frame%FPS==0&&Array.IndexOf(samplesAt,frame/FPS)>=0)snapshot=true;
                    if(frame%240==0)Debug.Log("Title encoder frame "+frame);
                }
                if(snapshot||!film&&(frame%49==0||titlesOpened==1)||menuFrames==FPS)
                    Grab("frame-"+frame.ToString("D4"),1280,720);
                if(titlesOpened==1)titlesOpened=2;
                lastSight=screen.Vision;lastOmen=screen.Omen;
                frame++;
                if(screen.Age>=110&&screen.Ready&&!screen.InMenu&&!(bool)Get(screen,"entering"))
                {
                    if(!disturbance||visionCount<3)throw new Exception("Idle events missing");
                    screen.Advance();
                }
                if(menuFrames>=FPS*2)
                {
                    var board=Object.FindFirstObjectByType<BoardPrototypeController>();
                    if(!((GameObject)Get(board,"mainTitleMenu")).activeInHierarchy||!((Button)Get(board,"newGameButton")).interactable)
                        throw new Exception("Missing active menu");
                    if(SessionState.GetBool(WatchmanTitleKey,false))
                        Grab("drubles-main-menu",1672,941);
                    else if(!film)CheckTitleMenu(board);
                    if(film&&peak<.001f)throw new Exception("Silent track");
                    Debug.Log($"PASS title frames={frame}, visions={visionCount}, presence={disturbance}, peak={peak}, menu active");
                    FinishTitle(0);
                }
            }
            catch(Exception ex){Debug.LogException(ex);FinishTitle(1);}
        }
        static void Grab(string name,int width,int height,Action fitLayout=null)
        {
            if(!surface||surface.width!=width||surface.height!=height)
            {
                if(surface)Object.DestroyImmediate(surface);
                if(still)Object.DestroyImmediate(still);
                surface=new RenderTexture(width,height,24,RenderTextureFormat.ARGB32);
                still=new Texture2D(width,height,TextureFormat.RGBA32,false);
            }
            var cam=Camera.main;
            var canvas=screen.GetComponentInParent<Canvas>().rootCanvas;
            var old=cam.targetTexture;
            var prior=canvas.renderMode;var world=canvas.worldCamera;
            var active=RenderTexture.active;
            float scale=canvas.scaleFactor;var scaler=canvas.GetComponent<CanvasScaler>();
            bool enabled=scaler&&scaler.enabled;
            try{
                if(scaler)scaler.enabled=false;
                cam.targetTexture=surface;
                canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=cam;canvas.planeDistance=1;
                canvas.scaleFactor=height/941f;
                Canvas.ForceUpdateCanvases();
                Call(screen,"Fit");Canvas.ForceUpdateCanvases();
                if(fitLayout!=null){fitLayout();Canvas.ForceUpdateCanvases();}
                cam.Render();RenderTexture.active=surface;
                still.ReadPixels(new Rect(0,0,width,height),0,0);still.Apply();
                if(name!=null)File.WriteAllBytes(Path.Combine(Folder,name+".png"),still.EncodeToPNG());
            }
            finally{
                RenderTexture.active=active;cam.targetTexture=old;
                canvas.renderMode=prior;canvas.worldCamera=world;canvas.scaleFactor=scale;
                if(scaler)scaler.enabled=enabled;
            }
        }

        // Batch mode can have a null audio device. Render the actual clip, pitch,
        // gain and trigger schedule from the running title on a sample clock.
        static void MixTrack()
        {
            using var mix=new NativeArray<float>(Rate/FPS*2,Allocator.Temp);
            var stereo=mix;
            void Add(AudioSource src,bool trigger=false)
            {
                if(!src||!src.clip)return;
                var clip=src.clip;
                if(!samples.TryGetValue(src,out var pcm))
                {
                    pcm=new float[clip.samples*clip.channels];
                    if(!clip.GetData(pcm,0))throw new Exception("Unable to read "+clip.name);
                    samples.Add(src,pcm);cursor[src]=src.loop?0:clip.samples;
                }
                double position=trigger?0:cursor[src];
                double step=clip.frequency*(double)src.pitch/Rate;
                for(int i=0;i<Rate/FPS;i++)
                {
                    if(position>=clip.samples){if(!src.loop)break;position-=clip.samples;}
                    int a=(int)position,b=(a+1)%clip.samples;
                    for(int j=0;j<2;j++)
                    {
                        int channel=j%clip.channels;
                        float sample=Mathf.Lerp(pcm[a*clip.channels+channel],pcm[b*clip.channels+channel],(float)(position-a));
                        stereo[2*i+j]+=src.volume*sample;
                        peak=Mathf.Max(peak,Mathf.Abs(stereo[2*i+j]));
                    }
                    position+=step;
                }
                cursor[src]=position;
            }
            var sound=screen.GetComponent<ThresholdAudio>();
            var voices=(AudioSource[])Get(sound,"voices");
            for(int i=0;i<voices.Length;i++)Add(voices[i],sound.Triggered(i));
            Add(travel);
            encoder.AddSamples(mix);
        }
    }
}
