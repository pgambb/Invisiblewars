using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Collections;
using UnityEditor.Media;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars.Editor
{
    public static partial class CombatVisualReview
    {
        [Serializable] sealed class ScreeningIndex { public ScreeningScene[] entries; }
        [Serializable] sealed class ScreeningScene
        {
            public string movie, book, source, section, voice;
            public int pages, cues;
        }

        // Records the real story renderer with a fixed capture clock. Results use isolated saves.
        public static void ScreenRemainingCinematics() => StartReview("campaign-screen");

        static IEnumerator RecordRemainingCinematics(BoardPrototypeController c)
        {
            const int width = 1280, height = 720, fps = 24, rate = 48000;
            string indexPath = Environment.GetEnvironmentVariable("IW_CINEMATIC_INDEX");
            var index = JsonUtility.FromJson<ScreeningIndex>(File.ReadAllText(indexPath));
            AudioListener.volume = 0;
            Application.targetFrameRate = -1;
            Set(c, "reduceStoryMotion", false);
            bool Flag(string member) => (bool)Get(c, member);
            void ShowIndex(int page)
            {
                Set(c, "storyIndex", page);
                Call(c, "ShowStoryPage");
            }
            void SelectClass()
            {
                ((GameObject)Get(c, "mainTitleMenu")).SetActive(false);
                ((GameObject)Get(c, "occupationBackdrop")).SetActive(true);
                ((GameObject)Get(c, "classMenu")).SetActive(true);
            }

            var camera = (Camera)Get(c, "boardCamera");
            var canvas = ((RectTransform)Get(c, "layoutScreen")).GetComponent<Canvas>();
            var scaler = canvas.GetComponent<CanvasScaler>();
            var video = new VideoTrackAttributes { width=width, height=height, frameRate=new MediaRational(fps) };
            var audio = new AudioTrackAttributes { channelCount=2, sampleRate=new MediaRational(rate), language="eng" };
            var chapterType = typeof(BoardPrototypeController).GetNestedType("ChapterStory", F);

            foreach (var group in index.entries.GroupBy(scene => scene.movie))
            {
                bool voiced = group.Any(scene => !string.IsNullOrEmpty(scene.voice));
                var path = Path.Combine(Folder, group.Key + ".mp4");
                if (File.Exists(path) && File.Exists(path+".ok")) continue;
                var output = Path.Combine(Folder, group.Key + ".partial.mp4");
                float volumePeak = 0;
                int totalFrames = 0;
                using (var encoder = voiced ? new MediaEncoder(output,video,audio) : new MediaEncoder(output,video))
                using (var samples = new NativeArray<float>(rate/fps*2,Allocator.Persistent))
                {
                    foreach (var scene in group)
                    {
                        bool heroOrigin = scene.book.EndsWith("Origin", StringComparison.Ordinal);
                        bool usesOriginPlayer = heroOrigin || scene.book == "GenesisPrelude";
                        string data = Resources.Load<TextAsset>("Story/" + scene.source).text;
                        object story = JsonUtility.FromJson(data, chapterType);
                        var pages = (Array)Get(story, scene.section);
                        RequireComic(pages.Length==scene.pages, "Unexpected script page count for "+scene.book);
                        var cameraTarget = camera.targetTexture;
                        var mode = canvas.renderMode;
                        var world = canvas.worldCamera;
                        bool scaling = scaler.enabled;
                        float scale = canvas.scaleFactor, plane = canvas.planeDistance;
                        var target = new RenderTexture(width,height,24,RenderTextureFormat.ARGB32);
                        var frame = new Texture2D(width,height,TextureFormat.RGBA32,false);
                        try
                        {
                            camera.targetTexture = target;
                            scaler.enabled = false;
                            canvas.renderMode = RenderMode.ScreenSpaceCamera;
                            canvas.worldCamera = camera;
                            canvas.planeDistance = 1;
                            canvas.scaleFactor = Mathf.Sqrt(width/1920f*height/1080f);
                            Canvas.ForceUpdateCanvases();
                            if (scene.book=="GenesisPrelude")
                            {
                                SelectClass();
                                Set(c, "saveId", Guid.NewGuid().ToString("N"));
                                Set(c, "saveName", "Cinematic screening");
                                Set(c, "checkpointAttempted", false);
                                Call(c, "SelectOccupation", HeroOccupation.Watchman);
                                RequireComic(Flag("campaignPrelude") && Flag("breadPlaying"),
                                    "New campaign did not start the shared narrated prelude.");
                                RequireComic(((Array)Get(c,"storyPages")).Length==scene.pages,
                                    "Hero origin is still in the automatic campaign route.");
                            }
                            else if (heroOrigin)
                            {
                                SelectClass();
                                Set(c,"previewOccupation", scene.book switch {
                                    "JonahOrigin"=>HeroOccupation.Minister, "MateoOrigin"=>HeroOccupation.Archaeologist,
                                    "MairiOrigin"=>HeroOccupation.BibleScholar, _=>HeroOccupation.FutureWarrior
                                });
                                Call(c,"PreviewHeroStory");
                                RequireComic(Flag("previewingOrigin") && Flag("breadPlaying"),
                                    "Class preview did not start for "+scene.book);
                            }
                            else
                            {
                                Set(c,"saveId",null);
                                if (scene.book=="MosesOutro") Set(c,"occupation",HeroOccupation.Watchman);
                                Set(c,"chapter",Enum.Parse(typeof(BoardChapter),
                                    scene.book.Replace("Intro","").Replace("Outro","")));
                                Set(c,"story",story);
                                Call(c,"StartStory",scene.section=="epilogue",null,(Action)(()=>{}));
                            }
                            Set(c,"storyPaused",true);
                            Canvas.ForceUpdateCanvases();
                            Call(c,"RefreshStoryLayout",true);
                            yield return null;

                            object comic = Get(c,usesOriginPlayer?"comic":"chapterComic");
                            RequireComic(comic!=null, "Storyboard did not load for "+scene.book);
                            object book = Get(comic,"book");
                            var seconds = (float[])Get(book,"seconds");
                            var beats = (Array)Get(book,"beats");
                            RequireComic(beats.Length==scene.cues, "Wrong cue count for "+scene.book);
                            var clips = voiced
                                ? Enumerable.Range(0,scene.pages).Select(i=>Resources.Load<AudioClip>($"PrototypeAudio/{scene.voice}/{i}")).ToArray()
                                : Array.Empty<AudioClip>();
                            var voices = Array.ConvertAll(clips,clip=>new ScreeningAudio(clip));
                            string hymnName = scene.voice switch {
                                "MinisterVoice"=>"WhereHeLeadsMe", "MateoVoice"=>"AbideWithMe",
                                "MairiVoice"=>"BeThouMyVision", "BreadVoice"=>"GodOfOurFathers", _=>null };
                            var hymn = hymnName==null ? null : new ScreeningAudio(Resources.Load<AudioClip>("PrototypeAudio/"+hymnName));

                            var slices = ((IList)Get(c,"compiledStory")).Cast<object>().ToArray();
                            var weights = slices.Select(slice=>Math.Max(1,((string)Get(slice,"Text")).Split(
                                ' ',StringSplitOptions.RemoveEmptyEntries).Length)).ToArray();
                            var lines = slices.Select(slice=>(int)Get(slice,"Scene")).ToArray();
                            var sliceCounts = new int[scene.pages];
                            for (int i=0;i<lines.Length;i++) sliceCounts[lines[i]]+=weights[i];
                            var ages = new double[scene.pages];
                            var visited = new HashSet<int>();
                            for (int slice=0;slice<slices.Length;slice++)
                            {
                                int line=lines[slice];
                                double duration = (seconds[line]+(voiced?.72f:0))*weights[slice]/sliceCounts[line];
                                if (slice==slices.Length-1) duration+=1;
                                ShowIndex(slice);
                                ((Button)Get(c,"storyPause")).GetComponentInChildren<TMPro.TMP_Text>(true).text="Pause";
                                if (scene.book=="MosesOutro" &&
                                    (string)Get(pages.GetValue(line),"scene")=="FarShoreRefusal")
                                {
                                    var portrait = (RawImage)Get(c,"shoreHero");
                                    Set(c,"occupation",HeroOccupation.Psalmist);
                                    ShowIndex(slice);
                                    RequireComic(portrait.texture && portrait.texture.name=="FarShoreHeroPsalmist",
                                        "Psalmist portrait did not load on the Far Shore.");
                                    Set(c,"occupation",HeroOccupation.Watchman);
                                    ShowIndex(slice);
                                    RequireComic(portrait.texture && portrait.texture.name=="FarShoreHeroWatchman",
                                        "Watchman portrait did not load on the Far Shore.");
                                    ((Button)Get(c,"storyPause")).GetComponentInChildren<TMPro.TMP_Text>(true).text="Pause";
                                }
                                if (voiced)
                                {
                                    var applied = (AudioSource)Get(c,usesOriginPlayer?"breadVoice":"chapterVoice");
                                    RequireComic(applied.clip==clips[line] &&
                                        Mathf.Abs(clips[line].length-seconds[line])<.08,
                                        "Narration mapping changed in "+scene.book+" page "+(line+1));
                                }
                                int frames=Mathf.CeilToInt((float)duration*fps);
                                for (int i=0;i<frames;i++)
                                {
                                    float age=(float)(ages[line]+(double)i/fps);
                                    Call(comic,"Seek",line,age,false);
                                    visited.Add((int)Get(comic,"BeatIndex"));
                                    Canvas.ForceUpdateCanvases();
                                    camera.Render();
                                    var active=RenderTexture.active;
                                    RenderTexture.active=target;
                                    frame.ReadPixels(new Rect(0,0,width,height),0,0);
                                    frame.Apply(false);
                                    RenderTexture.active=active;
                                    RequireComic(encoder.AddFrame(frame),"MP4 frame rejected for "+scene.book);
                                    if (voiced)
                                    {
                                        int sampleFrames=rate/fps;
                                        var writableSamples=samples;
                                        for (int j=0;j<sampleFrames;j++)
                                        for (int channel=0;channel<2;channel++)
                                        {
                                            double time=age+(double)j/rate;
                                            double rendered=(double)totalFrames/fps+(double)j/rate;
                                            float mix=.9f*voices[line].Sample(time,channel);
                                            if (hymn!=null &&
                                                (string)Get(pages.GetValue(line),"scene")!="Bread4")
                                                mix+=.16f*hymn.Sample(rendered%hymn.Duration,channel);
                                            volumePeak=Mathf.Max(volumePeak,Mathf.Abs(mix));
                                            writableSamples[j*2+channel]=Mathf.Clamp(mix,-.99f,.99f);
                                        }
                                        encoder.AddSamples(samples);
                                    }
                                    totalFrames++;
                                    if (totalFrames%90==0) yield return null;
                                }
                                ages[line]+=duration;
                            }
                            RequireComic(visited.Count==scene.cues, $"Missed cue in {scene.book}: {visited.Count}/{scene.cues}");
                            Set(c,"storyPaused",false);
                            Call(c,"FinishStory");
                            RequireComic(!Flag("storyRunning") && Get(c,"comic")==null && Get(c,"chapterComic")==null,
                                "Story overlay leaked after "+scene.book);
                            if (voiced && !usesOriginPlayer)
                            {
                                var narration = (AudioSource)Get(c,"chapterVoice");
                                RequireComic(narration && !narration.isPlaying && !narration.clip,
                                    "Board narration continued after leaving " + scene.book);
                            }
                            if (scene.book=="GenesisPrelude")
                                RequireComic(((GameObject)Get(c,"boardPanel")).activeInHierarchy && Flag("checkpointAttempted"),
                                    "Shared prelude did not lead straight to the Genesis checkpoint.");
                            if (heroOrigin)
                                RequireComic(!Flag("previewingOrigin") && ((GameObject)Get(c,"classMenu")).activeInHierarchy,
                                    "Optional origin preview did not return to class selection.");
                            Debug.Log($"PASS {scene.book}: {scene.pages} authored pages, {scene.cues} cues, {slices.Length} rendered caption pages.");
                        }
                        finally
                        {
                            camera.targetTexture=cameraTarget;
                            canvas.renderMode=mode;canvas.worldCamera=world;
                            scaler.enabled=scaling;canvas.scaleFactor=scale;canvas.planeDistance=plane;
                            target.Release();
                            UnityEngine.Object.DestroyImmediate(target);
                            UnityEngine.Object.DestroyImmediate(frame);
                        }
                        yield return null;
                    }
                }
                RequireComic(totalFrames>0 && (!voiced||volumePeak>.09f), "Empty screening "+group.Key);
                if (File.Exists(path)) File.Delete(path);
                File.Move(output,path);
                File.WriteAllText(path+".ok",$"{totalFrames} frames, {fps} fps. Peak {volumePeak:F3}.\n");
                Debug.Log($"PASS MP4 {group.Key}: {totalFrames/fps:F0}s.");
            }
            Debug.Log("PASS complete cinematic screening collection.");
        }
    }
}
