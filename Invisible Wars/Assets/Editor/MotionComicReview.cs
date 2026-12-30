using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars.Editor
{
    public static partial class CombatVisualReview
    {
        const string ComicReview="IW.ComicReview";
        static IEnumerator comicTest;
        static double comicStart;
        static int comicFrame;
        public static void OriginalBroadcast()=>StartReview("original");
        public static void ProofBroadcast()=>StartReview("proof");
        public static void MotionBroadcast()=>StartReview("motion");
        static void StartReview(string mode)
        {
            SessionState.SetString(ComicReview,mode);
            Isolate();
            EditorSceneManager.OpenScene("Assets/Scenes/GeneratedBoardPrototype.unity");
            EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        static void RegisterComicReview(){
            if(SessionState.GetString(ComicReview,"")!="")Isolate();
            EditorApplication.update+=ComicTick;
        }
        static void ComicTick(){
            var mode=SessionState.GetString(ComicReview,"");
            if(mode==""||!EditorApplication.isPlaying)return;
            try{
                if(comicStart==0)comicStart=EditorApplication.timeSinceStartup;
                if(EditorApplication.timeSinceStartup-comicStart>840)throw new Exception("Review timeout");
                EditorApplication.QueuePlayerLoopUpdate();
                if(Time.frameCount==comicFrame)return;
                comicFrame=Time.frameCount;
                var c=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
                if(!c||Get(c,"boardActors")==null||Get(c,"mainTitleMenu") is not GameObject title||!title.activeSelf&&comicTest==null)return;
                comicTest??=ReviewBroadcast(c,mode);
                if(comicTest.MoveNext())return;
                SessionState.EraseString(ComicReview);
                EditorApplication.Exit(0);
            }catch(Exception e){
                Debug.LogException(e);
                SessionState.EraseString(ComicReview);
                EditorApplication.Exit(1);
            }
        }
        static void RequireComic(bool condition,string message){
            if(!condition)throw new InvalidOperationException(message);
        }
        static IEnumerator ReviewBroadcast(BoardPrototypeController c,string mode){
            AudioListener.volume=0;
            Application.targetFrameRate=60;
            bool Flag(string name)=>(bool)Get(c,name);
            int Line()=>(int)Get(c,"breadLine");
            AudioSource Voice()=>(AudioSource)Get(c,"breadVoice");
            void Preview(){
                ((GameObject)Get(c,"occupationBackdrop")).SetActive(true);
                ((GameObject)Get(c,"mainTitleMenu")).SetActive(false);
                ((GameObject)Get(c,"classMenu")).SetActive(true);
                Set(c,"previewOccupation",HeroOccupation.Watchman);
                Call(c,"PreviewHeroStory");
                RequireComic(Flag("breadPlaying")&&Line()==0,"Preview failed");
            }
            Set(c,"reduceStoryMotion",false);
            // Verify the default with no comparison switch set.
            SessionState.EraseBool(ComicOption);
            if(mode=="original")SessionState.SetBool(ComicOption,false);
            Preview();
            var pages=(Array)Get(c,"storyPages");
            double duration=0;
            for(int i=0;i<pages.Length;i++){
                var clip=Resources.Load<AudioClip>("PrototypeAudio/WatchVoice/"+i);
                RequireComic(clip&&clip.samples>0,"Voice "+i);
                duration+=clip.length;
            }
            Debug.Log($"Broadcast {pages.Length} clips {duration:F3} s, hymn={((AudioSource)Get(c,"breadMusic")).clip}");
            for(int i=1;i<=3;i++){
                var t=Resources.Load<Texture2D>("Story/WatchSequence"+i);
                Debug.Log($"Sheet {i} {t.width}x{t.height} {t.format} {UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t)} bytes");
            }
            if(mode=="original"){
                for(int i=0;i<10;i++)yield return null;
                var samples=new List<float>();
                int prior=Voice().timeSamples;
                for(int i=0;i<150;i++){samples.Add(Time.unscaledDeltaTime*1000);yield return null;}
                samples.Sort();
                Debug.Log($"Original frame ms median {samples[75]:F2} p95 {samples[142]:F2} voice samples {prior} -> {Voice().timeSamples} playing={Voice().isPlaying}");
                var seen=new HashSet<string>();
                for(int i=0;i<pages.Length;i++){
                    Set(c,"storyIndex",i);Call(c,"ShowStoryPage");
                    yield return null;
                    string scene=(string)Get(pages.GetValue(i),"scene");
                    RequireComic(Voice().clip==Resources.Load<AudioClip>("PrototypeAudio/WatchVoice/"+i),"Wrong voice");
                    var picture=(RawImage)Get(c,"storyImage");
                    RequireComic(picture.texture.name=="WatchSequence"+(1+int.Parse(scene.Substring(9))/4),"Wrong sheet");
                    if(seen.Add(scene))Capture(c,scene,1280,720);
                }
                Debug.Log($"PASS original {pages.Length} pages, {seen.Count} painted scenes");
                Call(c,"AdvanceStory");
                while(Flag("breadPlaying"))yield return null;
                yield break;
            }
            object Comic()=>Get(c,"comic");
            int Beat()=>(int)Get(Comic(),"BeatIndex");
            for(int i=0;i<10;i++)yield return null;
            RequireComic(Comic()!=null,"Default motion comic missing");
            var book=Get(Comic(),"book");
            var beats=(Array)Get(book,"beats");
            var sheets=(Texture2D[])Get(Comic(),"sheets");
            RequireComic(beats.Length==95 && pages.Length==126,"Watchman storyboard incomplete");
            RequireComic(sheets.Select(t=>t.name).SequenceEqual(new[]{"WatchSequence1","WatchSequence2",
                "WatchSequence3","WatchBridges","WatchVision","WatchLift"}),"Unexpected Watchman paintings");
            foreach(Texture2D t in sheets)
                Debug.Log($"Comic sheet {t.name} {t.width}x{t.height} {t.format} {UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t)} bytes");
            int Cue(int i)=>(int)Get(beats.GetValue(i),"line");
            float Offset(int i)=>(float)Get(beats.GetValue(i),"at");

            Call(c,"PauseStory");
            for(int i=0;i<5;i++)yield return null;
            int frozen=Voice().timeSamples;
            for(int i=0;i<12;i++)yield return null;
            RequireComic(Flag("storyPaused")&&Voice().timeSamples==frozen,"Pause failed");
            Call(c,"PauseStory");
            for(int i=0;i<12;i++)yield return null;
            RequireComic(Voice().timeSamples>frozen,"Resume failed");
            Call(c,"FastStory");
            while(Line()==0)yield return null;
            yield return null;
            Call(c,"StepBackStory");
            yield return null;
            RequireComic(Line()==0&&!Flag("scanningStory")&&Beat()==0,"Fast/Back failed");
            SessionState.SetBool(ComicOption,false);
            for(int i=0;i<3;i++)yield return null;
            RequireComic(Comic()==null && Voice().isPlaying,"Live original failed");
            SessionState.SetBool(ComicOption,true);
            for(int i=0;i<3;i++)yield return null;
            RequireComic(Comic()!=null&&Voice().isPlaying,"Live motion comic failed");
            Set(c,"reduceStoryMotion",true);
            yield return null;
            Capture(c,"reduced",1280,720);
            Set(c,"reduceStoryMotion",false);
            var rt=(RectTransform)Get(Comic(),"root");
            var sample=rt.GetComponentsInChildren<Graphic>().First(g=>g.name=="Illustration");
            Debug.Log($"Panel {rt.rect} {sample.rectTransform.rect} layer {rt.GetSiblingIndex()} active {sample.isActiveAndEnabled} depth {sample.depth} culled {sample.canvasRenderer.cull} texture {sample.mainTexture}");
            RequireComic(sample.depth>=0 && sample.mainTexture.name=="WatchSequence1","No visible painting");
            Debug.Log("PASS pause/resume, fast/back, original/comic, reduced motion");

            for(int i=0;i<beats.Length;i++){
                int line=Cue(i);
                Set(c,"storyIndex",line); Call(c,"ShowStoryPage");
                yield return null;
                float start=Offset(i);
                float end=i+1<beats.Length && Cue(i+1)==line ? Offset(i+1) : Voice().clip.length+.7f;
                float delay=((Array)Get(beats.GetValue(i),"panels")).Cast<object>().Max(p=>(float)Get(p,"delay"));
                void Sample(float time){
                    Call(Comic(),"Seek",line,time,false);
                    RequireComic(Beat()==i,"Cue mismatch "+i);
                }
                if(line==31 && start==0){
                    foreach(float t in new[]{.38f,1.1f,1.7f,2.9f,3.48f,4.3f}){
                        Sample(t); Capture(c,"escape-"+Mathf.RoundToInt(t*100),1280,720);
                    }
                }
                if(line==1 && start==0){
                    Sample(3.18f);Capture(c,"memory-in",1280,720);
                    Sample(8.84f);Capture(c,"memory-out",1280,720);
                }
                if((line==32||line==37)&&start==0){
                    foreach(float t in new[]{.18f,.41f,.67f,1.1f}){
                        Sample(t); Capture(c,"rewind-"+line+"-"+Mathf.RoundToInt(t*100),1280,720);
                    }
                }
                if(line==69){
                    Sample(.24f);Capture(c,"light-in",1280,720);
                    Sample(2.15f);Capture(c,"light-out",1280,720);
                }
                Sample(Mathf.Min(end-.05f,start+Mathf.Max(delay+.82f,(end-start)*.56f)));
                string name=$"beat-{i:00}";
                Capture(c,name,1280,720);
                if(new[]{0,2,28,30,31,32,36,37,48,56,59,60,69,84,93,100,101,110,116,119,123,125}.Contains(line)&&start==0){
                    Capture(c,name,1024,768);
                    Capture(c,name,1920,1080);
                    Capture(c,name,2160,900);
                }
            }
            Debug.Log($"PASS {beats.Length} compositions");
            foreach(int line in new[]{28,53,107}){
                Call(c,"ReviewFrom",line);
                yield return null;
                RequireComic(Line()==line && Voice().isPlaying,"Preview jump "+line);
            }
            Call(c,"SkipStory");
            yield return null;
            RequireComic(!Flag("storyRunning")&&Comic()==null&&((GameObject)Get(c,"classMenu")).activeInHierarchy,"Return to class");
            Preview(); yield return null;
            RequireComic(Beat()==0,"Replay failed");
            Call(c,"SkipStory");
            yield return null;
            string id=Guid.NewGuid().ToString("N");
            Set(c,"saveId",id);Set(c,"saveName","Comic QA");Set(c,"checkpointAttempted",false);
            ((GameObject)Get(c,"boardPanel")).SetActive(false);
            Call(c,"SelectOccupation",HeroOccupation.Watchman);
            while(!Flag("breadPlaying")){ yield return null; Call(c,"AdvanceStory"); }
            Debug.Log("PASS preview skip and replay. Starting Watchman origin.");
            if(mode=="proof"){
                int count=0;
                for(int i=0;i<pages.Length;i++){
                    while(Flag("breadTransition")||Line()!=i)yield return null;
                    yield return null;
                    RequireComic(Voice().clip==Resources.Load<AudioClip>("PrototypeAudio/WatchVoice/"+i),"Wrong voice "+i);
                    while(count<beats.Length && Cue(count)==i){
                        if(Offset(count)>0) Voice().time=Offset(count)+.06f;
                        for(int j=0;j<3;j++)yield return null;
                        RequireComic(Beat()==count,"Seek failed at "+count);
                        count++;
                    }
                    Call(c,"AdvanceStory");
                }
                while(Flag("breadPlaying"))yield return null;
                RequireComic(count==beats.Length,"Skipped reveal");
                Debug.Log("PASS manual controls and sample seeks across "+count+" beats");
            } else {
                var frames=new List<float>();
                var timer=System.Diagnostics.Stopwatch.StartNew();
                int lastLine=-1,lastBeat=-1;
                float largestLag=0;
                while(Flag("breadPlaying")){
                    int line=Line();
                    if(line!=lastLine){
                        RequireComic(line==lastLine+1,"Line order "+line);
                        RequireComic(Voice().clip==Resources.Load<AudioClip>("PrototypeAudio/WatchVoice/"+line),"Voice mismatch");
                        lastLine=line;
                        if(line%10==0)Debug.Log($"Continuous line {line} at {timer.Elapsed.TotalSeconds:F2}s");
                    }
                    int beat=Beat();
                    if(beat!=lastBeat){
                        RequireComic(beat==lastBeat+1&&Cue(beat)==line,"Unexpected reveal "+beat+" on line "+line);
                        largestLag=Mathf.Max(largestLag,Voice().time-Offset(beat));
                        lastBeat=beat;
                    }
                    if(frames.Count<150000)frames.Add(Time.unscaledDeltaTime*1000);
                    yield return null;
                }
                frames.Sort();
                Debug.Log($"Continuous {timer.Elapsed.TotalSeconds:F3}s frames {frames.Count} median {frames[frames.Count/2]:F2} p95 {frames[frames.Count*95/100]:F2} ms, largest cue lag {largestLag:F3}s");
                RequireComic(lastLine==pages.Length-1&&lastBeat==beats.Length-1&&largestLag<.2f,"Timeline coverage");
            }
            yield return null;
            var arrival=(Array)Get(c,"storyPages");
            RequireComic(Flag("storyRunning")&&arrival.Length==1&&(string)Get(arrival.GetValue(0),"scene")=="FirstGarden","Missing Eden briefing");
            RequireComic(Comic()==null&&((Image)Get(c,"breadCurtain")).color.a==0&&!Voice().isPlaying&&
                !((RectTransform)Get(c,"storyRoot")).Find("The Last Broadcast"),"Leaked overlay, curtain or voice");
            Call(c,"AdvanceStory");
            yield return null;
            RequireComic(!Flag("storyRunning")&&Flag("checkpointAttempted")&&((GameObject)Get(c,"boardPanel")).activeInHierarchy&&
                Get(c,"chapter").ToString()=="Genesis","Genesis start failed");
            Debug.Log($"PASS all {pages.Length} lines, {beats.Length} cues, cleanup, Eden briefing, Genesis checkpoint");
        }
        const string ComicOption="InvisibleWars.Watchman.MotionComic";
    }
}
