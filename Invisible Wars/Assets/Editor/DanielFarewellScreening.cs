using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using Unity.Collections;
using UnityEditor;
using UnityEditor.Media;
using UnityEngine;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;

namespace InvisibleWars.Editor
{
    public static partial class CombatVisualReview
    {
        const int ScreeningFps = 24;
        const int ScreeningSampleRate = 48000;

        static IEnumerator RecordOpeningFarewell(BoardPrototypeController controller, bool selah)
        {
            string name = selah ? "Selah" : "Daniel";
            var hero = selah ? HeroOccupation.Psalmist : HeroOccupation.ProdigalSon;
            string voiceFolder = selah ? "SelahVoice" : "ProdigalVoice";
            int firstLine = selah ? 40 : 33;
            int lastLine = selah ? 62 : 56;
            string filmName = selah ? "Selah-at-the-Church.mp4" : "Daniel-at-the-Arch.mp4";
            bool Flag(string member) => (bool)Get(controller, member);
            int Line() => (int)Get(controller, "breadLine");
            object Comic() => Get(controller, "comic");
            AudioSource Voice() => (AudioSource)Get(controller, "breadVoice");

            void StartFarewell()
            {
                ((GameObject)Get(controller, "mainTitleMenu")).SetActive(false);
                ((GameObject)Get(controller, "occupationBackdrop")).SetActive(true);
                ((GameObject)Get(controller, "classMenu")).SetActive(true);
                Set(controller, "previewOccupation", hero);
                Call(controller, "PreviewHeroStory");
                RequireComic(Flag("breadPlaying") && Line()==0, $"Could not start {name}’s class preview.");
                ShowLine(firstLine);
            }

            void ShowLine(int line)
            {
                Set(controller, "storyIndex", line);
                Call(controller, "ShowStoryPage");
            }

            AudioClip[] original = new AudioClip[lastLine-firstLine+1];
            for (int i=0;i<original.Length;i++)
                original[i] = Resources.Load<AudioClip>($"PrototypeAudio/{voiceFolder}/{firstLine+i}");

            int beforeFramerate = Application.targetFrameRate;
            float beforeVolume = AudioListener.volume;
            Application.targetFrameRate = 60;
            AudioListener.volume = 0;
            SessionState.SetBool($"InvisibleWars.{name}.MotionComic", true);
            Set(controller, "reduceStoryMotion", false);
            Directory.CreateDirectory(Folder);
            var offset = new double[original.Length];
            double duration;
            try
            {
                var clock = Stopwatch.StartNew();
                StartFarewell();
                yield return null;
                RequireComic(Line()==firstLine && Comic()!=null, $"{name}’s finale did not open.");
                var cues = (Array)Get(Get(Comic(), "book"), "beats");
                int line = firstLine-1, cueIndex = -1;
                float maxCueLag = 0, lineTime = 0, clipLength = 0;
                using (var timing = new StreamWriter(Path.Combine(Folder, "CueTiming.tsv")) { AutoFlush=true })
                {
                    timing.WriteLine("Event\tPage\tCue\tElapsedSeconds\tVoiceSeconds\tExpectedSeconds");
                    while (Flag("breadPlaying"))
                    {
                        RequireComic(clock.Elapsed.TotalSeconds<(selah?255:175), $"{name}’s farewell did not finish playing.");
                        int currentLine = Line();
                        if (line!=currentLine)
                        {
                            RequireComic(currentLine==line+1 && currentLine<=lastLine,
                                $"Unexpected narration page {currentLine+1}.");
                            if (line>=firstLine)
                                RequireComic(lineTime>=clipLength-.17f, $"Narration page {line+1} ended early.");
                            line = currentLine;
                            var clip = Voice().clip;
                            RequireComic(clip && clip==original[line-firstLine],
                                $"Wrong original voice on page {line+1}.");
                            clipLength = clip.length;
                            lineTime = 0;
                            offset[line-firstLine] = clock.Elapsed.TotalSeconds -
                                (double)Voice().timeSamples/clip.frequency;
                            timing.WriteLine(FormattableString.Invariant(
                                $"page\t{line+1}\t\t{offset[line-firstLine]:F3}\t0\t0"));
                        }
                        var comic = Comic();
                        bool originalPsalm = selah && line==lastLine;
                        RequireComic(originalPsalm ? comic==null && ((RawImage)Get(controller,"storyImage")).texture.name=="SelahOrigin6"
                            : comic!=null, $"Wrong {name} presentation on page {line+1}.");
                        float position = originalPsalm ? Voice().timeSamples/(float)Voice().clip.frequency
                            : (float)Get(comic,"Seconds");
                        lineTime = Mathf.Max(lineTime, Mathf.Min(clipLength, position));
                        int liveCue = originalPsalm ? cueIndex : (int)Get(comic,"BeatIndex");
                        if (liveCue!=cueIndex)
                        {
                            RequireComic(liveCue==cueIndex+1 && liveCue<cues.Length, "A storyboard cue was skipped.");
                            cueIndex = liveCue;
                            var expected = cues.GetValue(liveCue);
                            float at = (float)Get(expected,"at");
                            float lag = lineTime-at;
                            RequireComic(line==(int)Get(expected,"line") && lag>=-.015f && lag<=.20f,
                                $"{name} cue {liveCue+1} at {line+1}/{lineTime:F3}, expected {at:F3}.");
                            maxCueLag = Mathf.Max(maxCueLag,lag);
                            timing.WriteLine(FormattableString.Invariant(
                                $"cue\t{line+1}\t{cueIndex+1}\t{clock.Elapsed.TotalSeconds:F3}\t{lineTime:F3}\t{at:F3}"));
                        }
                        yield return null;
                    }
                }
                duration = clock.Elapsed.TotalSeconds-offset[0];
                RequireComic(line==lastLine && lineTime>=clipLength-.17f && cueIndex==cues.Length-1,
                    "The final narration or illustration was truncated.");
                RequireComic(!Flag("storyRunning") && Comic()==null &&
                    ((GameObject)Get(controller,"occupationBackdrop")).activeSelf &&
                    ((Image)Get(controller,"breadCurtain")).color.a==0,
                    "The continuous preview did not cleanly return to class selection.");
                Debug.Log(FormattableString.Invariant(
                    $"PASS {name} continuous farewell. {original.Length} original clips, {cueIndex+1} cues, {duration:F3}s, maximum cue lag {maxCueLag*1000:F1}ms."));

                // Render the previously observed timing on a fixed frame grid. Mix the original
                // voice files and in-game accompaniment at the measured page times.
                double origin = offset[0];
                for(int i=0;i<offset.Length;i++) offset[i]-=origin;
                var narration = Array.ConvertAll(original, clip=>new ScreeningAudio(clip));
                var hymn = new ScreeningAudio(Resources.Load<AudioClip>("PrototypeAudio/"+(selah ? "SelahLyre" : "JustAsIAm")));
                StartFarewell();
                Set(controller,"storyPaused",true);
                yield return null;
                int totalFrames = (int)Math.Ceiling(duration*ScreeningFps);
                const int perFrame = ScreeningSampleRate/ScreeningFps;
                const float volume = .9f;
                var video = new VideoTrackAttributes
                {
                    width=1280, height=720, frameRate=new MediaRational(ScreeningFps), includeAlpha=false
                };
                var audio = new AudioTrackAttributes
                {
                    channelCount=2, sampleRate=new MediaRational(ScreeningSampleRate), language="eng"
                };
                using (movie = new MediaEncoder(Path.Combine(Folder,filmName),video,audio))
                using (var buffer = new NativeArray<float>(perFrame*2,Allocator.Persistent))
                {
                    int page = 0;
                    int samplePage = 0;
                    float peak = 0, voicePeak = 0;
                    for(int frame=0;frame<totalFrames;frame++)
                    {
                        double seconds = (double)frame/ScreeningFps;
                        while(page+1<offset.Length && seconds>=offset[page+1])
                        {
                            page++;
                            ShowLine(firstLine+page);
                        }
                        float pageTime = (float)(seconds-offset[page]);
                        bool originalPsalm = selah && page==original.Length-1;
                        if(originalPsalm)
                            Call(controller,"RevealStrings",pageTime);
                        else
                        {
                            RequireComic(Comic()!=null,$"{name} overlay disappeared during review recording.");
                            Call(Comic(),"Seek",firstLine+page,pageTime,false);
                        }
                        double fadeStart = offset[^1]+original[^1].length+.72;
                        float curtain = Mathf.Clamp01((float)((seconds-fadeStart)/.65));
                        if(selah && page==original.Length-2)
                            curtain = Mathf.Max(curtain,Mathf.Clamp01((float)((pageTime-original[page].length-.72)/.65)));
                        if(originalPsalm)
                            curtain = Mathf.Max(curtain,1-Mathf.Clamp01(pageTime/.65f));
                        ((Image)Get(controller,"breadCurtain")).color = new Color(0,0,0,curtain);
                        Capture(controller,"origin-film",1280,720);
                        var samples = buffer;
                        for(int i=0;i<perFrame;i++)
                        {
                            double t = (frame*perFrame+(double)i)/ScreeningSampleRate;
                            while(samplePage+1<offset.Length && t>=offset[samplePage+1]) samplePage++;
                            var voice = narration[samplePage];
                            for(int channel=0;channel<2;channel++)
                            {
                                float speech = volume*voice.Sample(t-offset[samplePage],channel);
                                float sample = speech + .18f*volume*hymn.Sample(t%hymn.Duration,channel);
                                voicePeak = Mathf.Max(voicePeak,Mathf.Abs(speech));
                                peak = Mathf.Max(peak,Mathf.Abs(sample));
                                samples[i*2+channel]=sample;
                            }
                        }
                        movie.AddSamples(buffer);
                        if(frame%600==599) Debug.Log($"{name} screening rendered {(frame+1)/ScreeningFps}s");
                        yield return null;
                    }
                    RequireComic(totalFrames>3000 && voicePeak>.1f && peak<1,
                        $"Review audio peaks are out of range. Voice {voicePeak:F4}, mix {peak:F4}.");
                    Debug.Log(FormattableString.Invariant(
                        $"PASS {name} review movie. {totalFrames} frames at {ScreeningFps}fps, peak {peak:F4}, original narration and accompaniment."));
                }
                // Clear the Editor preview after the fixed-frame export.
                Set(controller, "storyPaused", false);
                ((Image)Get(controller,"breadCurtain")).color = Color.clear;
                Call(controller,"SkipStory");
            }
            finally
            {
                movie = null;
                AudioListener.volume = beforeVolume;
                Application.targetFrameRate = beforeFramerate;
            }
        }

        sealed class ScreeningAudio
        {
            readonly AudioClip clip;
            readonly float[] samples;
            internal double Duration => (double)clip.samples/clip.frequency;

            internal ScreeningAudio(AudioClip source)
            {
                RequireComic(source, "An original audio asset was missing.");
                clip = source;
                samples = new float[source.samples*source.channels];
                RequireComic(source.GetData(samples,0), $"Could not read original audio {source.name}.");
            }

            internal float Sample(double seconds,int channel)
            {
                double position = seconds*clip.frequency;
                if(position<0||position>=clip.samples) return 0;
                int i=(int)position;
                int next=Math.Min(i+1,clip.samples-1);
                int c=Math.Min(channel,clip.channels-1);
                return Mathf.LerpUnclamped(samples[i*clip.channels+c],samples[next*clip.channels+c],(float)(position-i));
            }
        }
    }
}
