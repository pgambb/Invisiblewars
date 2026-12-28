using System;
using System.Collections;
using System.IO;
using Unity.Collections;
using UnityEditor;
using UnityEditor.Media;
using UnityEngine;

namespace InvisibleWars.Editor
{
    public static partial class CombatVisualReview
    {
        const string WarningReviewKey = "IW.WarningReview";

        public static void WatchmanWarningDemo()
        {
            SessionState.SetBool(WarningReviewKey, true);
            Tactical();
        }

        static IEnumerator RecordWarningDemo(BoardPrototypeController controller)
        {
            const int fps = 24;
            const int sampleRate = 48000;
            const int samplesPerFrame = sampleRate / fps;
            const int channels = 2;
            int oldRate = Time.captureFramerate;
            Time.captureFramerate = fps;
            var check = (IEnumerator)Call(controller, "WatchmanWarningCheck");
            var mix = new float[sampleRate * channels * 2];
            var video = new VideoTrackAttributes { width = 1280, height = 720, frameRate = new MediaRational(fps) };
            var audio = new AudioTrackAttributes { sampleRate = new MediaRational(sampleRate), channelCount = channels, language = "eng" };
            int cursor = 0;
            PrototypeAudio.JudgmentReviewAudio = (clip, volume) =>
            {
                var source = new float[clip.samples * clip.channels];
                clip.GetData(source, 0);
                for (int i = 0; i < clip.samples * sampleRate / clip.frequency; i++)
                {
                    int sourceFrame = i * clip.frequency / sampleRate;
                    int target = (cursor + i * channels) % mix.Length;
                    mix[target] += source[sourceFrame * clip.channels] * volume;
                    mix[target + 1] += source[sourceFrame * clip.channels + clip.channels - 1] * volume;
                }
            };
            try
            {
                using (movie = new MediaEncoder(Path.Combine(Folder, "Watchmans-Warning.mp4"), video, audio))
                using (var samples = new NativeArray<float>(samplesPerFrame * channels, Allocator.Persistent))
                {
                    while (check.MoveNext())
                    {
                        if (check.Current is string stamp) Capture(controller, stamp, 1280, 720);
                        Capture(controller, "tactical-film", 1280, 720);
                        var buffer = samples;
                        for (int i = 0; i < samples.Length; i++)
                        {
                            buffer[i] = Mathf.Clamp(mix[cursor], -.98f, .98f);
                            mix[cursor] = 0;
                            cursor = (cursor + 1) % mix.Length;
                        }
                        movie.AddSamples(buffer);
                        yield return null;
                    }
                }
            }
            finally
            {
                (check as IDisposable)?.Dispose();
                PrototypeAudio.JudgmentReviewAudio = null;
                Time.captureFramerate = oldRate;
                movie = null;
                SessionState.EraseBool(WarningReviewKey);
            }
        }
    }
}
