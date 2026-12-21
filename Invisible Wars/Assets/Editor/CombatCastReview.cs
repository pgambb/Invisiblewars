using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars.Editor
{
    public static partial class CombatVisualReview
    {
        private const string CastKey="InvisibleWars.CastReview";
        private static readonly string[] Matches={"knight-ready","scholar-ready","archaeologist-ready","minister-ready","prodigal-attack","knight-boss-ready","altar-siege"};
        private static int shot=-1, frameTick;
        private static Texture previousHero,previousEnemy;
        private static int changes, enemyChanges;
        public static void RunCast()
        {
            SessionState.SetBool(CastKey,true);
            Run();
        }
        static bool capturing;
        static void RecordCast(BoardPrototypeController c)
        {
            if(capturing)return;
            capturing=true;
            c.StartCoroutine(CaptureFrames(c));
        }
        static System.Collections.IEnumerator CaptureFrames(BoardPrototypeController c)
        {
            while(SessionState.GetBool(CastKey,false))
            {
                try{ CaptureFrame(c); }
                catch(Exception ex)
                {
                    Debug.LogException(ex);
                    SessionState.EraseBool(CastKey);
                    SessionState.EraseBool(Key);
                    EditorApplication.Exit(1);
                }
                yield return null;
            }
        }
        static void CaptureFrame(BoardPrototypeController c)
        {
            if(frameTick>=Time.frameCount)return;
            if(shot==10)Debug.Log($"Guard clock {Time.deltaTime} unscaled {Time.unscaledDeltaTime} frame {Time.frameCount-frameTick}");
            frameTick=Time.frameCount;
            if(shot<0)
            {
                if(index>=Matches.Length)
                {
                    Debug.Log("PASS cast playback");
                    SessionState.EraseBool(CastKey);
                    SessionState.EraseBool(Key);
                    EditorApplication.Exit(0);
                    return;
                }
                Directory.CreateDirectory(Path.Combine(Folder,"cast"));
                Time.captureFramerate=30;
                if(index==0){Prepare(c,"prodigal-attack");CheckWarnings(c);}
                Prepare(c,Matches[index]);
                shot=changes=enemyChanges=0;
                frameTick+=6;
                return;
            }
            var stage=Get(c,"battleStage");
            var hero=((RawImage)Get(stage,"hero")).texture;
            var enemy=((RawImage)Get(stage,"enemy")).texture;
            if(hero!=previousHero) changes++;
            if(enemy!=previousEnemy) enemyChanges++;
            previousHero=hero;previousEnemy=enemy;
            Capture(c,$"cast/pose{index*66+shot:000}",1280,720);
            if(++shot<66)return;
            Debug.Log($"CAST {Matches[index]} {hero.name} {changes} / {enemy.name} {enemyChanges}");
            if(index==5 && (!enemy.name.Contains("Watch_") || enemyChanges<18))throw new Exception("Angel failed to idle");
            if(!hero.name.Contains("Stance_") || changes<35 || (index<5 && (!enemy.name.Contains("Stance_") || enemyChanges<35)))
                throw new Exception("Inactive guard "+Matches[index]);
            index++;shot=-1;
        }
    }
}
