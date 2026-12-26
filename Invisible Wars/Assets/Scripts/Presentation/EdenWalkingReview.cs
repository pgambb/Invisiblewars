#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using UnityEngine;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        public IEnumerator EdenWalkingCheck()
        {
            void Check(bool ok,string message){if(!ok)throw new Exception("Eden walking: "+message);}
            var roads=GetComponent<AdventureRoads>();
            var field=typeof(BoardActors).GetField("heroImage",BindingFlags.NonPublic|BindingFlags.Instance);
            var image=(SpriteRenderer)field.GetValue(boardActors);
            var pauseField=typeof(BoardActors).GetField("paused",BindingFlags.NonPublic|BindingFlags.Instance);
            var oldPause=pauseField.GetValue(boardActors);bool paused=false;
            pauseField.SetValue(boardActors,(Func<bool>)(()=>paused));
            var setter=typeof(BoardRun).GetProperty("Position");
            var start=run.Position;var destination=BoardRun.Roads(chapter)[(int)start][0];
            hero.position=spaces[(int)start].position;edenZoom=0;moving=true;
            run.RefreshEncounterDetection();var startDetected=new HashSet<BoardSpace>(run.EdenDetected);
            setter.SetValue(run,destination); // Same order as TryStep: rules commit before presentation.
            var walk=boardActors.MoveHero(spaces[(int)destination].position);
            var textures=new HashSet<Texture>();Vector3 previous=hero.position;int frames=0;float elapsed=0;bool pausedChecked=false;
            var mask=edenFog.TerrainMaterial.GetTexture("_VisibilityMask");
            uint firstUpload=0;
            bool blended=false;
            float distance=roads.Get(start,destination).length;
            try
            {
                while(walk.MoveNext())
                {
                    if(frames==0){Check(run.EdenTravelActive,"No presentation travel state");Check(run.EdenTravelProgress==0,"Started beyond departure");run.RefreshEncounterDetection();Check(run.EdenDetected.SetEquals(startDetected),"Destination revealed before walking");}
                    if(frames==10){paused=true;previous=hero.position;}
                    if(frames>10&&frames<16){Check(hero.position==previous,"Moved while paused");pausedChecked=true;}
                    if(frames==16)paused=false;
                    if(!paused){Check(Vector3.Distance(previous,hero.position)<=BoardActors.MapWalkSpeed*Mathf.Max(BoardActors.MapWalkDelta,1f/30)*1.5f+.01f,"Position jumped");elapsed+=BoardActors.MapWalkDelta;}
                    var watch=System.Diagnostics.Stopwatch.StartNew();
                    UpdateEdenMap();
                    if(frames==0||watch.ElapsedMilliseconds>15)Debug.Log($"Eden map update frame {frames}: {watch.Elapsed.TotalMilliseconds:F2} ms");
                    if(frames==0)firstUpload=mask.updateCount;
                    if(run.EdenTravelProgress>.2f&&run.EdenTravelProgress<.75f)
                    {
                        blended|=edenFog.TerrainMaterial.GetFloat("_TravelBlend")>0;
                        Check(mask.updateCount==firstUpload,"Visibility texture uploaded repeatedly during one road segment");
                    }
                    textures.Add(image.sprite.texture);previous=hero.position;frames++;
                    yield return frames==1?"EdenWalking-start":frames==45?"EdenWalking-mid":null;
                }
                Check(!run.EdenTravelActive&&!boardActors.HeroWalking,"Travel state not cleared");
                Check(Vector3.Distance(hero.position,spaces[(int)destination].position)<.001f,"Did not reach arrival");
                Check(elapsed>=distance/BoardActors.MapWalkSpeed-.1f&&frames>=(chapter==BoardChapter.Genesis?31:26),$"Walk too short: {distance:F2}u, {elapsed:F2}s, {frames} frames");
                Check(textures.Count>=4&&pausedChecked,"Missing animated gait or pause coverage");
                Check(blended,"Shader did not blend visibility while walking");
                run.RevealEdenArrival();
                var timer=System.Diagnostics.Stopwatch.StartNew();
                UpdateEdenMap();
                Debug.Log($"Eden map arrival update: {timer.Elapsed.TotalMilliseconds:F2} ms");
                yield return "EdenWalking-arrival";
                if(chapter==BoardChapter.Genesis)
                {
                    var patrol=boardActors.CheckConcurrentPatrols(start,destination);
                    while(patrol.MoveNext())yield return null;
                }
                Debug.Log($"EdenWalking PASS: {chapter} {distance:F2} world units, {elapsed:F2}s, {frames} frames, {textures.Count} gait textures, road travel, paused position, delayed encounter detection and continuous terrain masks. Isolated presentation fixture; no save writes.");
            }
            finally{(walk as IDisposable)?.Dispose();pauseField.SetValue(boardActors,oldPause);moving=false;}
        }
    }

    public sealed partial class BoardActors
    {
        internal IEnumerator CheckConcurrentPatrols(BoardSpace from,BoardSpace to)
        {
            var sample=markers.Where(p=>!p.Key.Defeated&&!p.Key.IsPatrol&&p.Key.Darkness==null&&p.Key!=boardEncounters.NightThief).Take(2).ToArray();
            if(sample.Length!=2)throw new Exception("Missing Eden patrol fixtures");
            var old=sample.Select(p=>(p.Value.transform.position,p.Value.sprite,p.Value.flipX)).ToArray();
            var paths=boardEncounters.EdenMoves.ToArray();
            try
            {
                boardEncounters.EdenMoves.Clear();
                foreach(var p in sample)
                {
                    p.Value.transform.position=Position(from);
                    boardEncounters.EdenMoves[p.Key]=new List<BoardSpace>{to};
                }
                var walk=MovePatrols();
                int frames=0;
                while(walk.MoveNext())
                {
                    if(++frames>60||sample[0].Value.transform.position!=sample[1].Value.transform.position)
                        throw new Exception("Genesis patrols stalled or ran sequentially");
                    yield return null;
                }
                if(frames==0||sample.Any(p=>p.Value.transform.position!=Position(to)))throw new Exception("Visible patrol animation missing");
                Debug.Log($"Eden parallel patrols PASS: two paths in {frames} frames");
            }
            finally
            {
                boardEncounters.EdenMoves.Clear();
                foreach(var p in paths)boardEncounters.EdenMoves.Add(p.Key,p.Value);
                for(int i=0;i<sample.Length;i++)
                {
                    var marker=sample[i].Value;
                    marker.transform.position=old[i].position;
                    marker.flipX=old[i].flipX;
                    SetMarkerSprite(marker,old[i].sprite);
                }
            }
        }
    }
}
#endif
