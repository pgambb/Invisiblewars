using System.Collections.Generic;
using UnityEngine;
using Kind=InvisibleWars.AdventureMapDefinition.SceneryKind;

namespace InvisibleWars
{
    internal static class AbrahamWilderness
    {
        internal static void Dress(AdventureMapDefinition map,Transform board,Transform[] stops)
        {
            map.terrain=Resources.Load<Texture2D>("AbrahamPastures");
            var sheet=Resources.Load<Texture2D>("AbrahamLandmarks");
            if(!map.terrain || !sheet)throw new System.InvalidOperationException("Missing Abraham terrain or landmark sheet.");
            var pieces=new List<AdventureMapDefinition.Scenery>();
            void Place(string id,int cell,float x,float y,float height)
            {
                var foot=new Vector2(x,y);
                var nearest=BoardSpace.Start;
                float best=float.MaxValue;
                for(int i=0;i<stops.Length;i++)
                {
                    float d=Vector2.Distance(foot,board.InverseTransformPoint(stops[i].position));
                    if(d<best){best=d;nearest=(BoardSpace)i;}
                }
                var kind=cell switch {0=>Kind.ShepherdShelter,1 or 3=>Kind.ShadeTree,2=>Kind.Rock,_=>Kind.Building};
                pieces.Add(new AdventureMapDefinition.Scenery{
                    id=id,kind=kind,texture=sheet,position=foot,pivot=new Vector2(.5f,.2f),
                    atlas=new Rect(cell%3/3f,cell<3?.5f:0,1f/3,.5f),
                    height=height,footprintRadius=height*(kind==Kind.ShadeTree?.14f:.31f),
                    discoverAt=nearest
                });
            }
            Place("Camp",0,-21.75f,2.95f,4.15f);
            Place("Caravan",0,1.2f,12.2f,2.7f);
            Place("Shepherd",0,-17.7f,-12.5f,2.55f);
            Place("EasternCamp",0,11.8f,-4.4f,3.4f);
            Place("Waystation",4,20.0f,1.9f,3.0f);
            Place("Ruin",4,18.8f,8.3f,2.6f);
            Place("Village",5,10.8f,10.0f,4.7f);
            Place("Citadel",5,6.6f,-7.7f,3.8f);
            Place("Well",3,-1.9f,7.4f,2.55f);
            Place("Basin",2,23.5f,9.0f,3.9f);
            Place("Shelf",2,14.25f,12.35f,3.2f);
            Place("Wadi",2,-5.5f,-6.1f,3.5f);
            Place("Dust",2,-12.0f,-6.0f,2.5f);
            Place("Ravine",2,-7.5f,-10.0f,2.9f);
            Place("Pass",2,-5.4f,-14.3f,2.6f);
            Place("Limestone",2,2.2f,-13.7f,3.6f);
            Place("Watch",2,12.6f,-10.4f,2.65f);
            Place("Rock",2,-2.0f,-8.2f,3.2f);
            Place("Worn",2,20.0f,-6.3f,3.65f);
            Place("Rim",2,24.6f,-4.4f,2.3f);
            Place("Upper",2,-11.0f,11.8f,3.3f);
            Place("Oaks",1,-21.6f,10.9f,4.1f);
            Place("Grazing",1,-16.7f,6.1f,3.2f);
            Place("Grove",1,-15.4f,2.2f,3.8f);
            Place("West",1,-24.7f,0.0f,3.0f);
            Place("Yard",1,-19.3f,-2.0f,2.8f);
            Place("Pen",1,-21.6f,-8.8f,3.0f);
            Place("Tether",1,-17.4f,-4.3f,2.4f);
            Place("Shade",1,-12.0f,-2.7f,2.4f);
            Place("Bend",1,-10.0f,5.1f,3.4f);
            Place("North",1,-6.0f,12.3f,2.9f);
            Place("Gate",1,-5.0f,2.2f,3.3f);
            Place("River",3,-0.5f,10.0f,2.1f);
            Place("Rest",1,7.8f,12.0f,2.3f);
            Place("Trail",1,7.0f,4.6f,3.0f);
            Place("Pasture",1,12.8f,5.5f,3.5f);
            Place("YardEast",3,19.6f,12.5f,2.1f);
            Place("Lone",1,24.6f,3.6f,2.2f);
            Place("Thorn",1,-11.8f,-13.0f,2.4f);
            Place("South",1,1.0f,-9.1f,2.1f);
            Place("Ford",3,17.0f,-12.0f,3.5f);
            Place("Cistern",3,13.7f,-8.0f,2.3f);
            Place("East",1,17.3f,-4.3f,2.6f);
            Place("Hall",3,9.9f,-6.8f,2.3f);
            Place("Resting",1,3.2f,3.5f,2.4f);
            Place("Dry",1,10.0f,0.0f,2.8f);
            Place("WestRim",1,-24.6f,-5.1f,2.3f);
            Place("Outer",1,-20.0f,-11.0f,2.0f);
            Place("Branch",1,-23.0f,8.2f,2.5f);
            Place("Terrace",1,-3.5f,10.5f,2.5f);
            map.scenery=pieces.ToArray();
            // Follow the edges of pasture and rock. Leave the straight approaches intact.
            foreach(var road in map.roads)
            {
                var offset=(road.from,road.to) switch
                {
                    (BoardSpace.Start,BoardSpace.CampWatch)=>new Vector2(-.48f,.24f),
                    (BoardSpace.Warrior,BoardSpace.TetherLines)=>new Vector2(0,-.52f),
                    (BoardSpace.WorkLane,BoardSpace.SawPit)=>new Vector2(.46f,-.2f),
                    (BoardSpace.Fork,BoardSpace.LowerRoute)=>new Vector2(-.53f,0),
                    (BoardSpace.CreekBank,(BoardSpace)48)=>new Vector2(0,.65f),
                    (BoardSpace.RavineEnd,BoardSpace.TravelersTent)=>new Vector2(.48f,-.32f),
                    (BoardSpace.TravelersTent,BoardSpace.Rejoin)=>new Vector2(.56f,-.34f),
                    (BoardSpace.StandingStone,BoardSpace.BasinRim)=>new Vector2(-.35f,.45f),
                    _=>Vector2.zero
                };
                road.controlA+=offset;
                road.controlB+=offset;
            }
            map.terrainRegions=new[]{
                new AdventureTerrainRegion{
                    id="Ravine cliffs",terrain=AdventureTerrain.RockyTerrain|AdventureTerrain.RestrictedTerrain,
                    boundary=new[]{new Vector2(-6,-3.6f),new Vector2(-3,-.6f),new Vector2(8,-.5f),new Vector2(10,-2),new Vector2(6,-3.8f)}
                },
                new AdventureTerrainRegion{
                    id="Spring",terrain=AdventureTerrain.Pond|AdventureTerrain.RestrictedTerrain,
                    boundary=new[]{new Vector2(-.6f,7.5f),new Vector2(0,8),new Vector2(.65f,7.6f),new Vector2(0,7.15f)}
                }
            };
            var meadow=new AdventureAmbientAnchor{id="Camp pasture",kind=AmbientAnchorKind.Grazing,position=new Vector2(-17.4f,.8f)};
            map.ambientAnchors=new[]{
                meadow,
                new AdventureAmbientAnchor{id="Spring bank",kind=AmbientAnchorKind.WaterAccess,position=new Vector2(0,6.6f)},
                new AdventureAmbientAnchor{id="Acacia perch",kind=AmbientAnchorKind.Perch,position=new Vector2(-15.4f,2.2f),sceneryId="Grove",elevation=2.1f}
            };
            map.habitats=new[]{map.habitats[0],new AdventureHabitatRegion{
                id="Western grazing land",domain=AmbientMovementDomain.Ground,seedSalt=314,
                anchorIds=new[]{meadow.id},
                boundary=new[]{new Vector2(-20,-3.8f),new Vector2(-15.6f,-3.8f),new Vector2(-14.6f,1.3f),new Vector2(-16,4.5f),new Vector2(-19,4),new Vector2(-20,1)}
            }};
        }
    }
}
