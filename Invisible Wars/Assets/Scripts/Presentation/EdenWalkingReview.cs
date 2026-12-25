#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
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
                    if(frames==18){paused=true;previous=hero.position;}
                    if(frames>18&&frames<24){Check(hero.position==previous,"Moved while paused");pausedChecked=true;}
                    if(frames==24)paused=false;
                    if(!paused){Check(Vector3.Distance(previous,hero.position)<=BoardActors.MapWalkSpeed*Mathf.Max(BoardActors.MapWalkDelta,1f/30)*1.5f+.01f,"Position jumped");elapsed+=BoardActors.MapWalkDelta;}
                    UpdateEdenMap();
                    if(frames==0)firstUpload=mask.updateCount;
                    if(run.EdenTravelProgress>.2f&&run.EdenTravelProgress<.75f)
                    {
                        blended|=edenFog.TerrainMaterial.GetFloat("_TravelBlend")>0;
                        Check(mask.updateCount<=firstUpload+2,"Visibility texture uploaded repeatedly during one road segment");
                    }
                    textures.Add(image.sprite.texture);previous=hero.position;frames++;
                    yield return frames==1?"EdenWalking-start":frames==45?"EdenWalking-mid":null;
                }
                Check(!run.EdenTravelActive&&!boardActors.HeroWalking,"Travel state not cleared");
                Check(Vector3.Distance(hero.position,spaces[(int)destination].position)<.001f,"Did not reach arrival");
                Check(elapsed>=distance/BoardActors.MapWalkSpeed-.1f&&frames>30,$"Walk too short: {distance:F2}u, {elapsed:F2}s, {frames} frames");
                Check(textures.Count>=4&&pausedChecked,"Missing animated gait or pause coverage");
                Check(blended,"Shader did not blend visibility while walking");
                run.RevealEdenArrival();UpdateEdenMap();yield return "EdenWalking-arrival";
                Debug.Log($"EdenWalking PASS: {distance:F2} world units, {elapsed:F2}s, {frames} frames, {textures.Count} gait textures, curved travel, paused position, delayed encounter detection and continuous terrain masks. Isolated presentation fixture; no save writes.");
            }
            finally{(walk as IDisposable)?.Dispose();pauseField.SetValue(boardActors,oldPause);moving=false;}
        }
    }
}
#endif
