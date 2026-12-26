using System.Collections.Generic;
using UnityEngine;
using Kind=InvisibleWars.AdventureMapDefinition.SceneryKind;

namespace InvisibleWars
{
    internal static class JacobValley
    {
        internal static void Dress(AdventureMapDefinition map,Transform board,Transform[] stops)
        {
            map.terrain=Resources.Load<Texture2D>("JacobPastures");
            var sheet=Resources.Load<Texture2D>("JacobLandmarks");
            if(!map.terrain || !sheet)throw new System.InvalidOperationException("Missing Jacob terrain or landmark sheet.");

            // The river follows the gap between the two southern tracks. Both banks
            // belong to the same geometry used for ford validation and wildlife.
            map.streamHalfWidth=.62f;
            map.stream=new Vector2[113];
            for(int i=0;i<map.stream.Length;i++)
            {
                float x=-28+i*.5f;
                map.stream[i]=new Vector2(x,-8.61f+.37f*Mathf.Sin(x*.52f)+.13f*Mathf.Sin(x*1.31f));
            }
            foreach(var road in map.roads)
            {
                road.crossing=BoardPathTiles.IsCrossing(map.chapter,road.from,road.to);
                if(road.crossing)continue;
                var bend=road.from switch
                {
                    BoardSpace.CampWatch=>new Vector2(0,-.39f),
                    BoardSpace.CampLantern=>new Vector2(0,-.35f),
                    BoardSpace.NightWatch=>new Vector2(0,-.65f),
                    BoardSpace.MessengerPost=>new Vector2(0,-.48f),
                    BoardSpace.Warrior=>new Vector2(0,-.38f),
                    BoardSpace.TorchRise=>new Vector2(0,-.56f),
                    BoardSpace.DryCreek=>new Vector2(0,-.61f),
                    BoardSpace.BramblePass=>new Vector2(0,-.46f),
                    BoardSpace.DeerTrail=>new Vector2(.54f,0),
                    BoardSpace.MossRock=>new Vector2(0,-.61f),
                    BoardSpace.StandingStone=>new Vector2(0,-.5f),
                    BoardSpace.FallenLintel=>new Vector2(0,-.4f),
                    BoardSpace.BasinRim=>new Vector2(0,.61f),
                    BoardSpace.FordGuard=>new Vector2(0,-.38f),
                    _=>Vector2.zero
                };
                road.controlA+=bend;
                road.controlB+=bend;
            }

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
                var kind=cell switch {0=>Kind.ShepherdShelter,1 or 5=>Kind.ShadeTree,2=>Kind.Rock,3=>Kind.Reeds,_=>Kind.Cart};
                pieces.Add(new AdventureMapDefinition.Scenery{
                    id=id,kind=kind,texture=sheet,position=foot,pivot=new Vector2(.5f,.16f),
                    atlas=new Rect(cell%3/3f,cell<3?.5f:0,1f/3,.5f),
                    height=height,footprintRadius=height*(cell is 1 or 3 or 5?.14f:.31f),
                    discoverAt=nearest
                });
            }
            Place("TravelingCamp",0,-1.5f,1.8f,4.2f);
            Place("Tether",4,2.2f,1.6f,1.7f);
            Place("Oak",1,5.2f,1.7f,3.0f);
            Place("Lanterns",5,3.7f,-3.6f,2.6f);
            Place("NightRest",0,0.0f,-6.6f,2.8f);
            Place("Travelers",0,20.6f,2.2f,3.2f);
            Place("Messenger",4,17.5f,1.4f,1.6f);
            Place("Drovers",1,12.7f,1.5f,2.95f);
            Place("GiftOak",1,10.3f,2.3f,2.3f);
            Place("Lookout",5,20.5f,8.3f,3.4f);
            Place("Posts",4,15.6f,8.4f,2.0f);
            Place("UpperOaks",1,12.0f,8.2f,3.0f);
            Place("Sentries",5,9.0f,9.0f,3.0f);
            Place("Stock",4,8.6f,2.9f,1.45f);
            Place("Hollow",1,1.4f,8.5f,3.8f);
            Place("Torch",5,-2.9f,8.4f,3.4f);
            Place("Ravine",2,-9.0f,11.85f,3.8f);
            Place("Ridge",2,-12.5f,5.4f,4.0f);
            Place("Rim",2,-15.8f,11.7f,3.0f);
            Place("Crags",2,-18.0f,5.0f,2.8f);
            Place("Descent",5,-7.2f,4.3f,2.45f);
            Place("Watch",1,-22.0f,11.7f,3.4f);
            Place("End",1,-23.5f,2.3f,3.4f);
            Place("Bluff",2,-16.4f,0.0f,3.9f);
            Place("BluffWest",2,-25.4f,-5.4f,2.8f);
            Place("Goats",1,-20.3f,-2.4f,2.25f);
            Place("Fork",1,-9.0f,-1.6f,3.0f);
            Place("Shepherd",0,-13.4f,-3.0f,2.75f);
            Place("Pasture",1,-8.5f,1.6f,2.4f);
            Place("Cypress",5,-10.0f,-5.7f,2.6f);
            Place("Rams",5,-15.8f,-7.0f,2.4f);
            Place("Wetland",3,-18.3f,-7.4f,1.3f);
            Place("Rushes",3,-21.3f,-7.0f,1.2f);
            Place("Bank",3,-8.2f,-6.4f,1.25f);
            Place("Bend",3,-5.7f,-7.0f,1.2f);
            Place("Pool",3,1.8f,-7.4f,1.1f);
            Place("Cache",3,4.3f,-7.4f,1.2f);
            Place("RiverOak",1,-3.6f,-6.2f,2.7f);
            Place("Cistern",5,-5.7f,-12.2f,1.9f);
            Place("Rock",2,-16.2f,-11.9f,3.2f);
            Place("FordOak",1,-20.5f,-10.9f,2.4f);
            Place("Lower",2,1.5f,-12.1f,2.1f);
            Place("OldTent",0,12.0f,-11.9f,2.6f);
            Place("Abandoned",4,15.4f,-11.4f,1.85f);
            Place("Wall",2,23.3f,-11.5f,3.2f);
            Place("Jabbok",3,21.0f,-9.9f,1.3f);
            Place("Moon",3,17.4f,-7.0f,1.4f);
            Place("Reeds",3,10.7f,-6.0f,1.2f);
            Place("Thicket",5,14.0f,-5.1f,3.3f);
            Place("Rise",1,8.6f,-5.0f,3.1f);
            Place("BankOak",1,17.5f,-5.0f,3.9f);
            Place("Outcrop",2,23.5f,-5.0f,4.7f);
            Place("Edge",5,24.7f,8.2f,3.0f);
            Place("High",1,6.2f,10.4f,3.6f);
            Place("LowOak",1,-12.0f,-11.5f,2.9f);
            Place("Grove",1,-9.7f,3.9f,2.2f);
            Place("CampRise",5,-3.6f,-2.6f,2.5f);
            Place("Track",1,11.6f,-3.4f,2.3f);
            Place("Sheep",1,5.9f,-4.3f,2.2f);
            Place("Thorn",3,-3.0f,-11.2f,1.0f);
            Place("Turf",3,-14.3f,-9.9f,1.1f);
            Place("Cove",3,13.8f,-10.0f,1.35f);
            Place("Briar",3,8.0f,-10.2f,1.4f);
            Place("OakHill",1,-15.6f,3.4f,2.5f);
            Place("Pines",5,-18.2f,11.8f,2.3f);
            Place("Glade",1,20.5f,-3.0f,2.35f);
            map.scenery=pieces.ToArray();
            var pasture=new AdventureAmbientAnchor{id="Drovers meadow",kind=AmbientAnchorKind.Grazing,position=new Vector2(15.9f,3.2f)};
            map.ambientAnchors=new[]{
                pasture,
                new AdventureAmbientAnchor{id="Jabbok shallows",kind=AmbientAnchorKind.WaterAccess,position=new Vector2(3,-7.1f)},
                new AdventureAmbientAnchor{id="Traveling camp perch",kind=AmbientAnchorKind.Perch,position=new Vector2(5.2f,1.7f),sceneryId="Oak",elevation=2.3f}
            };
            map.habitats=new[]{map.habitats[0],new AdventureHabitatRegion{
                id="Gift droves pasture",domain=AmbientMovementDomain.Ground,seedSalt=415,
                anchorIds=new[]{pasture.id},
                boundary=new[]{new Vector2(13.8f,.65f),new Vector2(19,.65f),new Vector2(19,5.8f),new Vector2(13.8f,5.8f)}
            }};
        }
    }
}
