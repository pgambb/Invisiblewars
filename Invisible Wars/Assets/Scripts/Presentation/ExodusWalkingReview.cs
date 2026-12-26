#if UNITY_EDITOR
using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        // Staged shore arrival. Exercise actual spectacle coroutines and crossing steps,
        // bypassing only the intervening story, questions, fights and campaign rewards.
        public IEnumerator ExodusWalkingCheck()
        {
            var tiles=(SpriteRenderer[])typeof(BoardPathTiles).GetField("tiles",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(boardPath);
            void CheckRoute(bool visible)
            {
                foreach(var space in ExodusRoute.Finale)
                {
                    if(!ExodusRoute.BeyondShore(space))continue;
                    var tile=tiles[(int)space];
                    if(tile.gameObject.activeInHierarchy!=visible || visible&&(!tile.enabled||tile.forceRenderingOff))
                        throw new Exception("Crossing visibility failed at "+space);
                }
            }

            moving=true;
            typeof(BoardRun).GetProperty("Position").SetValue(run,ExodusRoute.Shore);
            hero.position=spaces[(int)ExodusRoute.Shore].position;
            run.RevealEdenArrival();
            UpdateEdenMap();
            // Staged daylight and night inspection before the unchanged story cue.
            for(int i=0;i<960;i++)
            {
                pillarReviewFrame=i;
                yield return i switch {
                    90=>"Pillar-Cloud", 315=>"Pillar-Cloud-Detail",
                    570=>"Pillar-Fire", 795=>"Pillar-Fire-Detail", _=>null
                };
            }
            pillarReviewFrame=-1;
            seaSequence=frameExodus=true;
            CheckRoute(false);
            for(int i=0;i<54;i++)yield return null;
            yield return exodus.Shore();
            yield return "Exodus-Shore";
            var surfaces=GetComponentsInChildren<MeshFilter>();
            var strips=Array.FindAll(surfaces,f=>f.sharedMesh && f.sharedMesh.name is "Northern water" or "Southern water");
            if(strips.Length!=2)throw new Exception("Missing water profiles");
            var baseline=Array.ConvertAll(strips,f=>Array.ConvertAll(f.sharedMesh.vertices,f.transform.TransformPoint));
            void VerifyBed()
            {
                for(int s=0;s<strips.Length;s++)
                {
                    var points=strips[s].sharedMesh.vertices;
                    for(int j=0;j<points.Length;j++)
                        if(strips[s].transform.TransformPoint(points[j])!=baseline[s][j])
                            throw new Exception("Moving seabed sample "+j);
                }
            }
            yield return exodus.PartSea();
            CheckRoute(false);
            VerifyBed();
            yield return "Exodus-Parted";
            yield return exodus.ReleaseSpirits();
            RevealMosesCrossing();
            CheckRoute(true);
            yield return "Exodus-Route";
            var initial=new System.Collections.Generic.List<Vector4>();
            var later=new System.Collections.Generic.List<Vector4>();
            strips[0].sharedMesh.GetUVs(1,initial);
            for(int i=0;i<120;i++)yield return null;
            strips[0].sharedMesh.GetUVs(1,later);
            if(later[later.Count/2]==initial[initial.Count/2])throw new Exception("Water stopped moving at rest");
            HideBoardRenderers();
            RestoreBoardRenderers();
            CheckRoute(true);
            VerifyBed();
            for(int i=6;i<ExodusRoute.Finale.Length;i++)
            {
                run.BeginCrossingStep();
                if(!run.TryStep(out var stop)||stop!=ExodusRoute.Finale[i])
                    throw new Exception("Unexpected crossing step "+stop);
                yield return boardActors.MoveHero(spaces[(int)stop].position);
                if(hero.position!=spaces[(int)stop].position)throw new Exception("Missed crossing stop "+stop);
                if(i<=10 && i%2==0)exodus.DismissSpirit((i-6)/2);
            }
            yield return exodus.Ambush(true,hero.position);
            boardPath.SetSeaRoute(false);
            yield return exodus.ReturnWaters();
            CheckRoute(false);
            VerifyBed();
            Debug.Log("Red Sea PASS: fixed world samples, live stationary wave profile and board renderer restoration");
            yield return "Exodus-Returned";
            for(int i=0;i<60;i++)yield return null;
            moving=frameExodus=false;
            Debug.Log("Exodus PASS: shore, parting, spirit release, six trial stops, far bank, ambush, waters returned.");
        }

        public float ExodusOpening => exodus.Opening;
        int pillarReviewFrame=-1;
        public void FrameExodusReview()
        {
            if(pillarReviewFrame>=0)
            {
                int n=pillarReviewFrame%480;
                float zoom=Mathf.SmoothStep(0,1,Mathf.Clamp01((n-105)/60f));
                if(n>465)zoom=Mathf.SmoothStep(1,0,(n-465)/15f);
                exodus.UpdateLandscape(pillarReviewFrame<480?0:2,false);
                UpdateEdenMap();
                var focus=spaces[(int)ExodusRoute.Shore].position;
                FrameInsideMap(focus+new Vector3(2*(1-zoom),2.45f+zoom*.6f),Mathf.Lerp(5f,3.65f,zoom));
                return;
            }
            UpdateMosesScene();
            UpdateEdenMap();
        }
    }
}
#endif
