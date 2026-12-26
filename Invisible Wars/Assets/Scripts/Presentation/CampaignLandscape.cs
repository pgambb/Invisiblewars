using System.Collections.Generic;
using UnityEngine;

namespace InvisibleWars
{
    // Chapter scenes own their anchors. Derive visual curves from their existing edges
    // without consuming encounter RNG or changing traversal costs. Authored assets win.
    internal static class CampaignLandscape
    {
        internal static AdventureMapDefinition Create(BoardChapter chapter,Transform board,Transform[] stops)
        {
            var map=ScriptableObject.CreateInstance<AdventureMapDefinition>();
            map.chapter=chapter;
            bool race=chapter==BoardChapter.Wilderness;
            // The ruined spur ends on the shelf beside the limestone, clear of the cliff face.
            if(chapter==BoardChapter.Noah)
                stops[(int)BoardSpace.BrokenCrossing].position=board.TransformPoint(new Vector3(-5.2f,4.1f,0));
            var roads=new List<AdventureMapDefinition.Road>();
            var used=new HashSet<(int,int)>();
            Vector2 Local(int i)=>board.InverseTransformPoint(stops[i].position);
            for(int i=0;i<stops.Length;i++)
            foreach(var next in BoardRun.Exits((BoardSpace)i,chapter))
            {
                int j=(int)next;
                if(!used.Add((Mathf.Min(i,j),Mathf.Max(i,j))))continue;
                Vector2 a=Local(i),d=Local(j),span=d-a;
                bool fixedLine=BoardPathTiles.IsCrossing(chapter,(BoardSpace)i,next)||
                    chapter==BoardChapter.Moses&&(ExodusRoute.BeyondShore(next)||ExodusRoute.BeyondShore((BoardSpace)i));
                var normal=Vector2.Perpendicular(span.normalized);
                float bend=fixedLine?0:Mathf.Min(.64f,span.magnitude*.135f);
                // Avoid cutting across a third landing space, especially at forks.
                float best=-1,offset=0;
                foreach(float factor in new[]{0f,.5f,-.5f,1f,-1f})
                {
                    float clearance=.94f;
                    var prev=a;
                    for(int s=1;s<=10;s++)
                    {
                        float u=s*.1f;
                        var p=a+span*u+normal*(3*u*(1-u)*bend*factor);
                        for(int k=0;k<stops.Length;k++)
                            if(k!=i&&k!=j)clearance=Mathf.Min(clearance,AdventurePlacement.DistanceToSegment(Local(k),prev,p));
                        prev=p;
                    }
                    if(clearance>best){best=clearance;offset=factor*bend;}
                    if(clearance>=.94f||bend==0)break;
                }
                roads.Add(new AdventureMapDefinition.Road{
                    from=(BoardSpace)i,to=next,controlA=a+span/3+normal*offset,
                    controlB=d-span/3+normal*offset,width=race?.36f:chapter==BoardChapter.Moses?.38f:.46f
                });
            }
            map.roads=roads.ToArray();
            // Flight stays separate from the traversal network. Only add ground species
            // where the chapter has surveyed grazing and water boundaries.
            var sky=new[]{new Vector2(-25,-13),new Vector2(25,-13),new Vector2(25,13),new Vector2(-25,13)};
            if(!race)map.habitats=new[]{new AdventureHabitatRegion{
                id=chapter+"-sky",boundary=sky,domain=AmbientMovementDomain.Air,
                allowedTerrain=AdventureTerrain.OpenSky,excludedTerrain=AdventureTerrain.None,
                elevation=4,seedSalt=710+(int)chapter
            }};
            if(chapter==BoardChapter.Noah)NoahValley.Dress(map,board,stops);
            if(chapter==BoardChapter.Abraham)AbrahamWilderness.Dress(map,board,stops);
            if(chapter==BoardChapter.Jacob)JacobValley.Dress(map,board,stops);
            if(chapter is BoardChapter.Joseph or BoardChapter.Moses or BoardChapter.Wilderness)CaravanLandscape.Dress(map,board,stops);
            return map;
        }
    }
}
