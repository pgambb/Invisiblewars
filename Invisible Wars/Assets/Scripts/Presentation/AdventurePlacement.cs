using System.Collections.Generic;
using UnityEngine;

namespace InvisibleWars
{
    public static class AdventurePlacement
    {
        public const float ActorClearance=.28f;
        public static float DistanceToSegment(Vector2 p,Vector2 a,Vector2 b)
        {
            var d=b-a;return Vector2.Distance(p,a+d*Mathf.Clamp01(Vector2.Dot(p-a,d)/Mathf.Max(.000001f,d.sqrMagnitude)));
        }
        public static float RoadClearance(AdventureMapDefinition.Scenery prop,AdventureRoads roads)
        {
            Vector2 world=roads.transform.TransformPoint(prop.position);float result=float.MaxValue;
            foreach(var edge in roads.Definition.roads)
            {
                var route=roads.Get(edge.from,edge.to);
                for(int i=1;i<route.points.Length;i++)result=Mathf.Min(result,DistanceToSegment(world,route.points[i-1],route.points[i])-route.width*.5f-prop.footprintRadius);
            }
            return result;
        }
        public static float StreamDistance(Vector2 p,AdventureMapDefinition map)
        {
            float d=float.MaxValue;for(int i=1;i<map.stream.Length;i++)d=Mathf.Min(d,DistanceToSegment(p,map.stream[i-1],map.stream[i]));return d;
        }
        public static bool CorridorIntersectsPolygon(Vector2 a,Vector2 b,Vector2[] boundary,float radius)
        {
            if(boundary==null||boundary.Length<3)return false;
            if(AdventureEnvironment.Contains(boundary,a)||AdventureEnvironment.Contains(boundary,b))return true;
            for(int i=0;i<boundary.Length;i++)
            {
                var c=boundary[i];var d=boundary[(i+1)%boundary.Length];
                var ab=b-a;var cd=d-c;float cross=ab.x*cd.y-ab.y*cd.x;
                if(Mathf.Abs(cross)>.000001f)
                {
                    var offset=c-a;
                    float t=(offset.x*cd.y-offset.y*cd.x)/cross;
                    float u=(offset.x*ab.y-offset.y*ab.x)/cross;
                    if(t>=0&&t<=1&&u>=0&&u<=1)return true;
                }
                float distance=Mathf.Min(Mathf.Min(DistanceToSegment(a,c,d),DistanceToSegment(b,c,d)),Mathf.Min(DistanceToSegment(c,a,b),DistanceToSegment(d,a,b)));
                if(distance<=radius)return true;
            }
            return false;
        }
        public static bool LandingZonesClear(AdventureMapDefinition.Scenery prop,Transform[] spaces,Transform mapRoot)
        {
            float width=prop.height*prop.texture.width/prop.texture.height;
            var art=new Rect(prop.position.x-width*prop.pivot.x,prop.position.y-prop.height*prop.pivot.y,width,prop.height);
            foreach(var stop in spaces)
            {
                Vector2 p=mapRoot.InverseTransformPoint(stop.position);
                if(AdventureDepthSort.Order(prop.position.y)<=AdventureDepthSort.Order(p.y))continue;
                if(art.Overlaps(new Rect(p.x-.325f,p.y-.2f,.65f,1.1f)))return false;
            }
            return true;
        }
        public static List<string> Validate(AdventureRoads roads,Transform[] spaces)
        {
            var errors=new List<string>();var map=roads.Definition;var ids=new HashSet<string>();
            var restricted=new List<AdventureTerrainRegion>();
            foreach(var region in map.terrainRegions)
            {
                bool valid=region!=null&&region.boundary!=null&&region.boundary.Length>=3;
                if(valid)foreach(var point in region.boundary)valid&=float.IsFinite(point.x)&&float.IsFinite(point.y);
                if(!valid){errors.Add("Terrain region needs at least three finite vertices.");continue;}
                if((region.terrain&(AdventureTerrain.RestrictedTerrain|AdventureTerrain.Buildings))!=0)restricted.Add(region);
            }
            if(map.terrain && Mathf.Abs(map.terrain.width/(float)map.terrain.height-16f/9f)>.015f)errors.Add("Terrain must retain the Genesis board aspect ratio.");
            foreach(var prop in map.scenery)
            {
                if(prop==null||string.IsNullOrWhiteSpace(prop.id)||!ids.Add(prop.id)){errors.Add("Scenery needs unique identifiers.");continue;}
                if(!prop.texture||!float.IsFinite(prop.position.x)||!float.IsFinite(prop.position.y)||!float.IsFinite(prop.height)||!float.IsFinite(prop.footprintRadius)||!float.IsFinite(prop.pivot.x)||!float.IsFinite(prop.pivot.y)||prop.height<=0||prop.footprintRadius<=0){errors.Add(prop.id+": invalid asset/scale/footprint.");continue;}
                if((int)prop.discoverAt<0||(int)prop.discoverAt>=spaces.Length){errors.Add(prop.id+": invalid discovery anchor.");continue;}
                if(Vector2.Distance(prop.position,roads.transform.InverseTransformPoint(spaces[(int)prop.discoverAt].position))>5)errors.Add(prop.id+": too far from discovery anchor.");
                if(!LandingZonesClear(prop,spaces,roads.transform))errors.Add(prop.id+": obscures a landing zone.");
                if(RoadClearance(prop,roads)<ActorClearance)errors.Add(prop.id+": blocks a road corridor.");
                if(StreamDistance(prop.position,map)<map.streamHalfWidth+prop.footprintRadius)errors.Add(prop.id+": occupies the stream.");
                float width=prop.height*prop.texture.width/prop.texture.height;
                if(prop.position.x-width*prop.pivot.x < -27 || prop.position.x+width*(1-prop.pivot.x)>27 || prop.position.y-prop.height*prop.pivot.y < -15.1875f || prop.position.y+prop.height*(1-prop.pivot.y)>15.1875f)errors.Add(prop.id+": artwork extends outside terrain.");
            }
            for(int i=0;i<map.scenery.Length;i++)for(int j=i+1;j<map.scenery.Length;j++)
            {
                var a=map.scenery[i];var b=map.scenery[j];if(a!=null&&b!=null&&Vector2.Distance(a.position,b.position)<a.footprintRadius+b.footprintRadius+.15f)errors.Add(a.id+" overlaps "+b.id);
            }
            foreach(var edge in map.roads)
            {
                var route=roads.Get(edge.from,edge.to);bool water=false;
                foreach(var region in restricted)
                    for(int i=1;i<route.points.Length;i++)
                        if(CorridorIntersectsPolygon(roads.transform.InverseTransformPoint(route.points[i-1]),roads.transform.InverseTransformPoint(route.points[i]),region.boundary,route.width*.54f+ActorClearance))
                        {errors.Add(edge.from+" to "+edge.to+": corridor intersects "+region.id);break;}
                for(int i=0;i<route.points.Length;i++)if(StreamDistance(roads.transform.InverseTransformPoint(route.points[i]),map)<map.streamHalfWidth+route.width*.5f)water=true;
                if(water&&!edge.crossing)errors.Add(edge.from+" to "+edge.to+": water without a crossing.");
                if(edge.crossing&&!water)errors.Add(edge.from+" to "+edge.to+": crossing does not span water.");
                if(edge.crossing && (StreamDistance(roads.transform.InverseTransformPoint(route.points[0]),map)<map.streamHalfWidth || StreamDistance(roads.transform.InverseTransformPoint(route.points[^1]),map)<map.streamHalfWidth))errors.Add("Crossing approaches must be on land.");
            }
            return errors;
        }
    }
}
