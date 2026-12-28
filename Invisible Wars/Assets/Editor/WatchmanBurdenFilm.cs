using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.Media;
using UnityEngine;

namespace InvisibleWars.Editor
{
    public static partial class CombatVisualReview
    {
        const string BurdenReviewKey = "IW.BurdenReview";
        static MediaEncoder burdenCloseup;
        static Texture2D burdenCrop;

        public static void WatchmanAuraDemo()
        {
            SessionState.SetBool(BurdenReviewKey, true);
            Tactical();
        }

        static IEnumerator RecordBurdenDemo(BoardPrototypeController controller)
        {
            const int fps = 24;
            int oldRate = Time.captureFramerate;
            Time.captureFramerate = fps;
            VideoTrackAttributes Video(uint width, uint height) => new()
            {
                width = width, height = height, frameRate = new MediaRational(fps), includeAlpha = false
            };
            var check = (IEnumerator)Call(controller, "WatchmanBurdenCheck");
            try
            {
                using (movie = new MediaEncoder(Path.Combine(Folder, "Watchman-Burden-Gameplay.mp4"), Video(1280, 720)))
                using (burdenCloseup = new MediaEncoder(Path.Combine(Folder, "Watchman-Burden-Closeup.mp4"), Video(656, 544)))
                {
                    burdenCrop = new Texture2D(656, 544, TextureFormat.RGBA32, false);
                    while (check.MoveNext())
                    {
                        if (check.Current is string stamp) Capture(controller, stamp, 1280, 720);
                        Capture(controller, "tactical-film", 1280, 720);
                        yield return null;
                    }
                }
            }
            finally
            {
                (check as IDisposable)?.Dispose();
                Time.captureFramerate = oldRate;
                UnityEngine.Object.DestroyImmediate(burdenCrop);
                burdenCrop = null;
                burdenCloseup = movie = null;
                SessionState.EraseBool(BurdenReviewKey);
            }
        }
    }
}
