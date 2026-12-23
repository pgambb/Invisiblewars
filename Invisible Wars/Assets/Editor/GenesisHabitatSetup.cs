using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace InvisibleWars.Editor
{
    public static class GenesisHabitatSetup
    {
        static Vector2[] Box(float x,float y,float w,float h)=>new[]{new Vector2(x,y),new Vector2(x+w,y),new Vector2(x+w,y+h),new Vector2(x,y+h)};
        public static void Populate(AdventureMapDefinition map,AdventureRoads roads)
        {
            if(map.habitats.Length>0)return;
            map.terrainRegions=new[]{
                new AdventureTerrainRegion{id="western-woodland",terrain=AdventureTerrain.Forest,boundary=Box(-26,4,13,9)},
                new AdventureTerrainRegion{id="eastern-woodland",terrain=AdventureTerrain.Forest,boundary=Box(10,0,16,11)},
                new AdventureTerrainRegion{id="foothill-rock",terrain=AdventureTerrain.RockyTerrain,boundary=Box(12,10,14,4.9f)},
                new AdventureTerrainRegion{id="meadow-flowers",terrain=AdventureTerrain.FlowerBeds,boundary=Box(0,6,4,2)},
                new AdventureTerrainRegion{id="stream-pool",terrain=AdventureTerrain.Pond,boundary=Box(-3,-1.8f,3.7f,1.9f)},
                new AdventureTerrainRegion{id="upper-cliff-boundary",terrain=AdventureTerrain.RestrictedTerrain,boundary=Box(20,12,6,2.9f)} };
            var grazing=new AdventureHabitatRegion{id="northern-grazing",boundary=Box(-8,6,17,7),domain=AmbientMovementDomain.Ground,allowedTerrain=AdventureTerrain.Grassland|AdventureTerrain.FlowerBeds,seedSalt=7103};
            var bank=new AdventureHabitatRegion{id="stream-bank",boundary=Box(-12,-2,14,14),domain=AmbientMovementDomain.Ground,allowedTerrain=AdventureTerrain.Riverbank|AdventureTerrain.Grassland,seedSalt=7311};
            var birds=new AdventureHabitatRegion{id="woodland-sky",boundary=Box(-26,-13,52,27.8f),domain=AmbientMovementDomain.Air,allowedTerrain=AdventureTerrain.OpenSky,excludedTerrain=AdventureTerrain.None,elevation=6,seedSalt=7621};
            var water=new AdventureHabitatRegion{id="stream-life",boundary=Box(-12,-3,14,18),domain=AmbientMovementDomain.Water,allowedTerrain=AdventureTerrain.River|AdventureTerrain.Pond,excludedTerrain=AdventureTerrain.Buildings|AdventureTerrain.RestrictedTerrain,seedSalt=7937};
            map.habitats=new[]{grazing,bank,birds,water};
            var query=roads.gameObject.AddComponent<AdventureEnvironment>();query.Initialize(roads);
            var anchors=new List<AdventureAmbientAnchor>();var perches=new List<string>();
            foreach(var prop in map.scenery)if(prop.kind==AdventureMapDefinition.SceneryKind.ShadeTree)
            {
                string id=prop.id+"-perch";anchors.Add(new AdventureAmbientAnchor{id=id,kind=AmbientAnchorKind.Perch,position=prop.position,elevation=prop.height*.72f,sceneryId=prop.id});perches.Add(id);
            }
            birds.anchorIds=perches.ToArray();
            Vector2 Find(AdventureHabitatRegion habitat,Vector2 wanted,bool waterEdge)
            {
                for(int ring=0;ring<20;ring++)for(int i=0;i<(ring==0?1:16);i++)
                {
                    float angle=i*Mathf.PI/8;var p=wanted+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*ring*.15f;
                    if(query.CanOccupy(habitat,p,.2f)&&(!waterEdge||(query.Classify(p)&AdventureTerrain.Riverbank)!=0))return p;
                }
                throw new InvalidOperationException("No valid ambient anchor in "+habitat.id);
            }
            anchors.Add(new AdventureAmbientAnchor{id="grazing-clearing",kind=AmbientAnchorKind.Grazing,position=Find(grazing,new Vector2(1,8),false)});
            anchors.Add(new AdventureAmbientAnchor{id="safe-water-access",kind=AmbientAnchorKind.WaterAccess,position=Find(bank,new Vector2(-6.1f,2.5f),true)});
            grazing.anchorIds=new[]{"grazing-clearing"};bank.anchorIds=new[]{"safe-water-access"};
            map.ambientAnchors=anchors.ToArray();
            map.flightCurves=new[]{new AdventureFlightCurve{id="meadow-flight-guide",habitatId=birds.id,start=new Vector2(-18,2),controlA=new Vector2(-7,12),controlB=new Vector2(8,10),end=new Vector2(20,4),elevation=6}};
            EditorUtility.SetDirty(map);
        }
    }
}
