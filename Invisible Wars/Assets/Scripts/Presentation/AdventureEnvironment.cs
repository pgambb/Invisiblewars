using System;
using UnityEngine;

namespace InvisibleWars
{
    // Query service only: no animals, autonomous updates, gameplay RNG or node-following behavior.
    public sealed class AdventureEnvironment : MonoBehaviour
    {
        AdventureRoads roads;
        readonly Plane[] cameraPlanes=new Plane[6];
        public AdventureMapDefinition Definition=>roads.Definition;
        public void Initialize(AdventureRoads network)=>roads=network;
        public static bool Contains(Vector2[] polygon,Vector2 point)
        {
            bool inside=false;
            for(int i=0,j=polygon.Length-1;i<polygon.Length;j=i++)
            {
                var a=polygon[i];var b=polygon[j];
                if((a.y>point.y)!=(b.y>point.y)&&point.x<(b.x-a.x)*(point.y-a.y)/(b.y-a.y)+a.x)inside=!inside;
            }
            return inside;
        }
        public AdventureTerrain Classify(Vector2 local)
        {
            if(!float.IsFinite(local.x)||!float.IsFinite(local.y)||Mathf.Abs(local.x)>27||Mathf.Abs(local.y)>15.1875f)return AdventureTerrain.RestrictedTerrain;
            var map=Definition;var flags=AdventureTerrain.Grassland|AdventureTerrain.OpenSky;
            float water=AdventurePlacement.StreamDistance(local,map);
            if(water<map.streamHalfWidth)flags=(flags&~AdventureTerrain.Grassland)|AdventureTerrain.River;
            else if(water<map.streamHalfWidth+.7f)flags|=AdventureTerrain.Riverbank;
            foreach(var region in map.terrainRegions)if(Contains(region.boundary,local))flags|=region.terrain;
            foreach(var edge in map.roads)
            {
                var route=roads.Get(edge.from,edge.to);
                for(int i=1;i<route.points.Length;i++)if(AdventurePlacement.DistanceToSegment(transform.TransformPoint(local),route.points[i-1],route.points[i])<route.width*.5f){flags|=AdventureTerrain.Roads;break;}
            }
            foreach(var prop in map.scenery)
            {
                float width=prop.Width;
                if(prop.kind==AdventureMapDefinition.SceneryKind.ShadeTree && local.x>prop.position.x-width*prop.pivot.x && local.x<prop.position.x+width*(1-prop.pivot.x) && local.y>prop.position.y && local.y<prop.position.y+prop.height*(1-prop.pivot.y))flags|=AdventureTerrain.TreeCanopy;
                if(Vector2.Distance(local,prop.position)<prop.footprintRadius)
                    flags|=prop.kind is AdventureMapDefinition.SceneryKind.ShepherdShelter or AdventureMapDefinition.SceneryKind.Building?AdventureTerrain.Buildings:AdventureTerrain.RestrictedTerrain;
            }
            return flags;
        }
        public bool CanOccupy(AdventureHabitatRegion habitat,Vector2 local,float radius=.2f)
        {
            if(habitat==null||!float.IsFinite(radius)||radius<0||!Contains(habitat.boundary,local))return false;
            for(int i=0;i<habitat.boundary.Length;i++)if(AdventurePlacement.DistanceToSegment(local,habitat.boundary[i],habitat.boundary[(i+1)%habitat.boundary.Length])<radius)return false;
            var flags=Classify(local);
            if((flags&habitat.allowedTerrain)==0||(flags&habitat.excludedTerrain)!=0)return false;
            if((habitat.excludedTerrain&AdventureTerrain.Roads)!=0)
            {
                var world=transform.TransformPoint(local);
                foreach(var edge in Definition.roads)
                {
                    var route=roads.Get(edge.from,edge.to);
                    for(int i=1;i<route.points.Length;i++)
                        if(AdventurePlacement.DistanceToSegment(world,route.points[i-1],route.points[i])<route.width*.5f+radius)return false;
                }
            }
            bool water=(flags&(AdventureTerrain.River|AdventureTerrain.Pond))!=0;
            if(habitat.domain==AmbientMovementDomain.Ground&&water||habitat.domain==AmbientMovementDomain.Water&&!water)return false;
            if(habitat.domain==AmbientMovementDomain.Ground&&AdventurePlacement.StreamDistance(local,Definition)<Definition.streamHalfWidth+radius)return false;
            foreach(var prop in Definition.scenery)
            {
                if(habitat.domain==AmbientMovementDomain.Air&&habitat.elevation>prop.height+.2f)continue;
                if(Vector2.Distance(local,prop.position)<prop.footprintRadius+radius)return false;
            }
            foreach(var region in Definition.terrainRegions)
            {
                bool forbidden=(region.terrain&habitat.excludedTerrain)!=0 || habitat.domain==AmbientMovementDomain.Ground&&(region.terrain&(AdventureTerrain.River|AdventureTerrain.Pond))!=0;
                if(!forbidden)continue;
                for(int i=0;i<region.boundary.Length;i++)if(AdventurePlacement.DistanceToSegment(local,region.boundary[i],region.boundary[(i+1)%region.boundary.Length])<radius)return false;
            }
            return true;
        }
        public bool CanTraverse(AdventureHabitatRegion habitat,Vector2 from,Vector2 to,float radius=.2f)
        {
            if(!CanOccupy(habitat,from,radius)||!CanOccupy(habitat,to,radius))return false;
            foreach(var prop in Definition.scenery)
            {
                if(habitat.domain==AmbientMovementDomain.Air&&habitat.elevation>prop.height+.2f)continue;
                if(AdventurePlacement.DistanceToSegment(prop.position,from,to)<prop.footprintRadius+radius)return false;
            }
            int samples=Mathf.Max(1,Mathf.CeilToInt(Vector2.Distance(from,to)/.1f));
            for(int i=1;i<samples;i++)if(!CanOccupy(habitat,Vector2.Lerp(from,to,i/(float)samples),radius))return false;
            return true;
        }
        // Future wildlife supplies its full projected bounds, not just its feet.
        public bool CanActivate(Bounds worldBounds,Camera camera)
        {
            var concealment=GetComponentInChildren<EdenRoadFog>();
            if(!camera||!concealment||!concealment.MapVisible)return false;
            if(!concealment.TerrainVisible&&!concealment.IsFullyDiscovered(worldBounds))return false;
            GeometryUtility.CalculateFrustumPlanes(camera,cameraPlanes);
            return GeometryUtility.TestPlanesAABB(cameraPlanes,worldBounds);
        }
        public System.Random CreateAmbientRandom(AdventureHabitatRegion habitat,int worldSeed)
        {
            int hash=17;foreach(char letter in habitat.id??string.Empty)hash=unchecked(hash*31+letter);
            return new System.Random(unchecked(worldSeed^habitat.seedSalt^hash));
        }
    }
}
