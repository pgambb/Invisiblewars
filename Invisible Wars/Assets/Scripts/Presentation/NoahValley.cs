using System.Collections.Generic;
using UnityEngine;
using Kind=InvisibleWars.AdventureMapDefinition.SceneryKind;

namespace InvisibleWars
{
    internal static class NoahValley
    {
        internal static void Dress(AdventureMapDefinition map, Transform board, Transform[] stops)
        {
            map.terrain=Resources.Load<Texture2D>("NoahPastures");
            var sheet=Resources.Load<Texture2D>("NoahLandmarks");
            var pieces=new List<AdventureMapDefinition.Scenery>();
            void Place(string id,int cell,float x,float y,float height)
            {
                Vector2 foot=new Vector2(x,y);
                int nearest=0;
                float best=float.MaxValue;
                for(int i=0;i<stops.Length;i++)
                {
                    float d=Vector2.Distance(foot,board.InverseTransformPoint(stops[i].position));
                    if(d<best){best=d;nearest=i;}
                }
                // The Ark is a wide hull with extra sky and ground padding in its cell.
                var rect=cell==2 ? new Rect(1024/1536f,590/1024f,511/1536f,325/1024f)
                    : new Rect(cell%3/3f,cell<3?.5f:0,1f/3,.5f);
                var kind=cell switch {3=>Kind.Timber,4=>Kind.ShadeTree,5=>Kind.Quarry,_=>Kind.Building};
                var art=sheet;
                if(id is "Supply" or "Weavers" or "Village")
                {
                    art=Resources.Load<Texture2D>("GenesisScenery/ShepherdShelter");
                    kind=Kind.ShepherdShelter;rect=default;height*=.68f;
                }
                else if(id is "North" or "West" or "Lambs" or "Olive" or "Hillside" or "East" or "Bank" or "Quarry")
                {
                    art=Resources.Load<Texture2D>("GenesisScenery/ShadeTree");
                    rect=default;
                }
                pieces.Add(new AdventureMapDefinition.Scenery{
                    id=id,kind=kind,texture=art,atlas=rect,position=foot,pivot=new Vector2(.5f,.20f),
                    height=height,footprintRadius=height*(kind==Kind.ShadeTree?.14f:.31f),
                    discoverAt=(BoardSpace)nearest
                });
            }
            Place("Ark",2,19.8f,12.1f,3.8f);
            Place("TowerWest",0,-21.7f,-9.4f,2.25f);
            Place("TowerEast",0,-19.4f,-12.1f,2.25f);
            Place("Market",1,-22.6f,-6.4f,3.65f);
            Place("Weavers",1,-17.0f,-6.8f,3.3f);
            Place("Courtyard",1,-21.6f,-2.7f,3.2f);
            Place("Potters",1,-14.8f,-3.0f,3.3f);
            Place("Blocks",5,-24.0f,11.9f,3.65f);
            Place("CutStone",5,-22.8f,7.5f,2.45f);
            Place("Escarpment",5,-14.6f,6.6f,3.4f);
            Place("Sawyers",3,13.3f,9.6f,2.6f);
            Place("Cedar",3,8.0f,9.3f,2.25f);
            Place("Pitch",3,-10.5f,-8.7f,2.15f);
            Place("Kiln",5,-3.0f,-10.1f,2.5f);
            Place("Supply",1,16.0f,-8.2f,3.0f);
            Place("Farm",1,22.0f,-0.2f,3.45f);
            Place("FarmLogs",3,21.0f,-2.8f,1.75f);
            Place("Village",1,-16.4f,2.5f,2.65f);
            Place("North",4,-11.5f,11.5f,3.25f);
            Place("Ridge",4,-6.0f,10.0f,2.6f);
            Place("West",4,-24.1f,-9.8f,2.0f);
            Place("Shade",4,-14.2f,-7.2f,2.6f);
            Place("Orchard",4,-17.4f,-3.8f,2.0f);
            Place("Bank",4,-11.0f,2.4f,3.25f);
            Place("Yard",4,-4.0f,6.0f,2.0f);
            Place("Lambs",4,13.8f,-2.6f,3.4f);
            Place("Meadow",4,16.2f,-4.0f,2.25f);
            Place("Olive",4,9.0f,4.6f,3.0f);
            Place("Upper",4,5.0f,9.1f,2.5f);
            Place("Cluster",4,2.8f,5.6f,2.5f);
            Place("Quarry",4,-24.2f,2.0f,3.5f);
            Place("Entrance",4,-16.0f,-13.5f,2.0f);
            Place("South",4,3.0f,-13.0f,2.5f);
            Place("Rise",4,24.0f,3.0f,2.6f);
            Place("East",4,24.0f,-6.5f,3.0f);
            Place("Southbank",4,10.0f,-9.4f,2.35f);
            Place("Hollow",4,5.4f,-9.2f,2.2f);
            Place("Wadi",4,-6.0f,-7.0f,2.7f);
            Place("Gate",4,-24.0f,-3.3f,2.2f);
            Place("Fields",4,17.0f,1.6f,2.5f);
            Place("Wood",4,11.5f,4.2f,2.15f);
            Place("Glade",4,-2.0f,9.2f,2.6f);
            Place("Hill",4,-14.0f,12.5f,2.1f);
            Place("Willow",4,-14.2f,3.85f,2.1f);
            Place("Twins",4,-11.6f,5.8f,2.2f);
            Place("Reeds",4,18.4f,-3.8f,2.0f);
            Place("Grass",4,9.0f,-4.7f,2.0f);
            Place("Hillside",4,-3.7f,-6.8f,2.5f);
            Place("Cut",4,-21.6f,2.7f,2.4f);
            map.scenery=pieces.ToArray();
            map.streamHalfWidth=.43f;
            map.stream=new[]{
                new Vector2(-19,15.3f),new Vector2(-18.25f,14),new Vector2(-18.12f,13.35f),
                new Vector2(-18.4f,12.25f),new Vector2(-18.36f,11.64f),new Vector2(-18,10),
                new Vector2(-17.45f,8.8f),new Vector2(-17.3f,7.55f),new Vector2(-17.15f,6.3f),
                new Vector2(-16.65f,5.58f),new Vector2(-15.82f,5.16f),new Vector2(-14.4f,4.9f)
            };
            foreach(var road in map.roads)
                road.crossing=road.from==BoardSpace.CreekBank && road.to==BoardSpace.CreekBridge;
            map.terrainRegions=new[]{new AdventureTerrainRegion{
                id="Limestone ledge",terrain=AdventureTerrain.RockyTerrain,
                boundary=new[]{new Vector2(-7,-1),new Vector2(-3,4),new Vector2(2,4),new Vector2(6,-1),new Vector2(1,-4)}
            }};
            var grazing=new AdventureAmbientAnchor{
                id="East pasture",kind=AmbientAnchorKind.Grazing,position=new Vector2(12,0)
            };
            map.ambientAnchors=new[]{grazing};
            map.habitats=new[]{map.habitats[0],new AdventureHabitatRegion{
                id="Valley flock",domain=AmbientMovementDomain.Ground,seedSalt=153,
                anchorIds=new[]{grazing.id},
                boundary=new[]{new Vector2(9,-3),new Vector2(15,-3),new Vector2(16,3),new Vector2(9,3)}
            }};
        }
    }
}
