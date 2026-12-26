using System.Collections.Generic;
using UnityEngine;
using Kind=InvisibleWars.AdventureMapDefinition.SceneryKind;

namespace InvisibleWars
{
    internal static class CaravanLandscape
    {
        // These boards use the same small set of caravan and pastoral landmarks.
        private static readonly Kind[] Kinds={
            Kind.Building,Kind.ShadeTree,Kind.Rock,Kind.Building,Kind.Timber,Kind.ShepherdShelter,
            Kind.ShepherdShelter,Kind.ShadeTree,Kind.Rock,Kind.Reeds,Kind.Cart,Kind.ShadeTree
        };

        internal static void Dress(AdventureMapDefinition map,Transform board,Transform[] stops)
        {
            bool coast=map.chapter==BoardChapter.Moses;
            bool sinai=map.chapter==BoardChapter.Wilderness;
            map.terrain=Resources.Load<Texture2D>(sinai?"SinaiOverhead":coast?"ExodusCoast":"JosephFields");
            var caravan=Resources.Load<Texture2D>("CaravanLandmarks");
            var pastoral=Resources.Load<Texture2D>("JacobLandmarks");
            if(!map.terrain||!caravan||!pastoral)throw new System.InvalidOperationException("Missing caravan landscape art.");
            var pieces=new List<AdventureMapDefinition.Scenery>();
            void Place(string id,int index,float x,float y,float height)
            {
                int cell=index%6;
                var foot=new Vector2(x,y);
                int nearest=0;
                float best=float.MaxValue;
                for(int i=0;i<stops.Length;i++)
                {
                    float d=Vector2.Distance(foot,board.InverseTransformPoint(stops[i].position));
                    if(d<best){best=d;nearest=i;}
                }
                var kind=Kinds[index];
                pieces.Add(new AdventureMapDefinition.Scenery{
                    id=id,kind=kind,texture=index<6?caravan:pastoral,position=foot,
                    pivot=new Vector2(.5f,index<6?.1f:.16f),
                    atlas=new Rect(cell%3/3f,cell<3?.5f:0,1f/3,.5f),
                    height=height,footprintRadius=height*(kind is Kind.ShadeTree or Kind.Reeds?.14f:.31f),
                    discoverAt=(BoardSpace)nearest
                });
            }
            if(sinai)Sinai(map,Place);
            else if(coast)Coast(Place);
            else Fields(Place);
            map.scenery=pieces.ToArray();
        }

        private static void Sinai(AdventureMapDefinition map,System.Action<string,int,float,float,float> place)
        {
            map.terrainRegions=new[]{new AdventureTerrainRegion{
                id="Sinai summit",terrain=AdventureTerrain.RockyTerrain|AdventureTerrain.RestrictedTerrain,
                boundary=new[]{new Vector2(-5,0),new Vector2(-2,4),new Vector2(2,4),new Vector2(5,0),
                    new Vector2(3,-3),new Vector2(-3,-3)}
            }};
            // The four inner cuts keep their original cost. Ease the long diagonals
            // into the fork without moving a junction or changing runner distances.
            foreach(var road in map.roads)
            {
                int cut=Mathf.Max((int)road.from,(int)road.to);
                if(cut<40||cut>43)continue;
                var bend=cut switch {40=>Vector2.up,41=>Vector2.right,42=>Vector2.down,_=>Vector2.left};
                road.controlA+=bend*.35f;
                road.controlB+=bend*.35f;
            }
            place("TabletCamp",6,-3.6f,8.05f,2.1f);
            place("Supplies",10,-5.5f,7.82f,1.14f);
            place("Tamarisk",1,3.7f,8.18f,2.08f);
            place("Ridge",2,-8.3f,7.13f,2.63f);
            place("Crags",2,-12.4f,5.2f,2.35f);
            place("Gatherers",6,-6.4f,2.23f,1.88f);
            place("Watch",1,-8.57f,1.05f,1.72f);
            place("Cart",10,-7.4f,-1.22f,1.25f);
            place("Vineyard",1,-15.42f,2.3f,2.2f);
            place("Well",3,-16.24f,-1.5f,1.55f);
            place("Camp",6,-15.2f,-4.9f,2.48f);
            place("Shade",1,-12.9f,-6.03f,2.26f);
            place("Shelf",2,-9.37f,-8.72f,2.58f);
            place("Basin",8,-5.88f,-9.63f,2.03f);
            place("South",2,4.68f,-9.38f,2.28f);
            place("SerpentRocks",8,8.6f,-8.59f,2.13f);
            place("Rim",2,12.47f,-7.38f,2.35f);
            place("Spring",1,15.42f,-4.31f,2.36f);
            place("OuterWell",3,16.52f,-2.17f,1.32f);
            place("OuterCamp",6,16.34f,1.53f,2.27f);
            place("Oasis",1,15.84f,4.2f,2.12f);
            place("High",2,14.97f,6.81f,2.55f);
            place("Nebo",8,6.24f,7.84f,1.96f);
            place("Spur",2,6.13f,-3.34f,1.86f);
            place("Shelter",6,7.73f,1.1f,1.8f);
            place("Fallow",8,-6.64f,-3.89f,1.95f);
        }

        // Keep the moving villagers' yard open between the well and the market.
        private static void Fields(System.Action<string,int,float,float,float> Place)
        {
            Place("Well",3,-21.77f,0.3f,1.35f);
            Place("Market",5,-16.5f,2.45f,1.95f);
            Place("Village",0,-24.1f,1.5f,3.1f);
            Place("Cart",10,-14.3f,1.2f,1.55f);
            Place("Shelter",6,-23.0f,-8.0f,3.3f);
            Place("Grain",4,-21.0f,-7.0f,1.0f);
            Place("Acacia",7,-17.0f,-8.0f,3.2f);
            Place("South",8,-19.0f,-13.0f,3.2f);
            Place("Shade",7,-25.6f,-11.0f,2.25f);
            Place("Rock",8,-12.8f,-10.2f,4.0f);
            Place("Oaks",7,-24.0f,-4.0f,2.7f);
            Place("Sheaves",4,-17.0f,-4.0f,1.25f);
            Place("Trees",11,-15.0f,6.6f,3.0f);
            Place("Barn",0,-22.2f,9.0f,3.5f);
            Place("Stacks",4,-18.0f,7.4f,1.35f);
            Place("Harvest",4,-22.0f,7.0f,1.2f);
            Place("Upper",7,-25.0f,9.4f,3.0f);
            Place("Crops",4,-15.0f,10.0f,1.45f);
            Place("Cistern",3,-11.0f,9.2f,1.6f);
            Place("Oak",7,-7.6f,4.0f,3.8f);
            Place("Field",4,-9.8f,6.0f,1.35f);
            Place("Packing",10,-6.0f,7.2f,1.9f);
            Place("Foreman",6,-3.2f,7.0f,3.1f);
            Place("GrainSacks",4,-1.0f,10.4f,1.25f);
            Place("East",11,2.0f,9.0f,3.3f);
            Place("Farm",0,6.0f,9.0f,3.6f);
            Place("Palm",1,10.0f,8.0f,3.45f);
            Place("Wheat",4,8.0f,6.0f,1.15f);
            Place("Stone",8,13.4f,11.6f,3.8f);
            Place("Spring",3,21.0f,10.0f,1.75f);
            Place("TreesEast",11,23.2f,9.0f,3.35f);
            Place("UpperRidge",8,19.6f,2.2f,3.75f);
            Place("Stand",7,16.0f,3.8f,3.3f);
            Place("Travelers",6,9.6f,2.4f,3.25f);
            Place("Goods",10,13.0f,0.2f,1.65f);
            Place("Hill",7,5.0f,0.0f,3.15f);
            Place("Green",11,1.0f,2.0f,2.85f);
            Place("Rest",7,-4.0f,2.0f,3.3f);
            Place("Spinney",7,-10.2f,-2.4f,2.95f);
            Place("Slope",8,-6.0f,-5.2f,3.2f);
            Place("Sun",7,-2.0f,-4.0f,2.7f);
            Place("Crags",2,4.4f,-4.0f,3.8f);
            Place("Rocks",8,7.8f,-5.0f,3.3f);
            Place("Bluff",2,15.0f,-5.0f,3.2f);
            Place("DryWell",3,18.8f,-4.0f,1.65f);
            Place("SouthPalm",1,23.2f,-4.0f,3.5f);
            Place("Cliff",2,20.4f,-12.8f,4.2f);
            Place("Gully",8,17.0f,-12.2f,3.3f);
            Place("Lower",2,10.0f,-10.0f,3.55f);
            Place("Dunes",1,5.6f,-13.0f,3.1f);
            Place("Stop",6,1.6f,-12.4f,3.6f);
            Place("RoadCart",10,-3.2f,-10.6f,1.65f);
            Place("Ravine",8,-8.4f,-12.0f,3.75f);
        }

        // Leave both banks and the army's approach to ExodusSpectacle.
        private static void Coast(System.Action<string,int,float,float,float> Place)
        {
            Place("Ridge",2,-20.0f,7.0f,3.5f);
            Place("RedCliff",2,-24.0f,3.0f,3.8f);
            Place("Lookout",8,-17.0f,11.0f,3.2f);
            Place("Stone",2,-12.0f,11.0f,3.5f);
            Place("Cairn",8,-8.0f,11.8f,2.5f);
            Place("Rest",6,-6.0f,7.0f,2.4f);
            Place("Cart",10,-4.0f,7.0f,1.15f);
            Place("Upper",2,-1.0f,10.0f,3.45f);
            Place("High",2,2.0f,7.0f,2.9f);
            Place("Palms",1,-9.0f,4.4f,2.95f);
            Place("Shade",1,-14.0f,4.2f,2.65f);
            Place("Shelf",2,-13.0f,0.3f,3.4f);
            Place("Bluff",2,-5.6f,0.8f,3.75f);
            Place("Camp",6,1.85f,-5.0f,2.95f);
            Place("Oasis",1,-1.0f,-6.0f,2.75f);
            Place("Well",3,-4.4f,-5.2f,1.15f);
            Place("Reeds",9,-12.2f,-11.0f,1.37f);
            Place("Marsh",9,-14.2f,-10.6f,1.0f);
            Place("Wetland",9,-17.0f,-10.0f,1.24f);
            Place("Rushes",9,-18.2f,-7.0f,1.37f);
            Place("Bank",9,-20.0f,-7.0f,1.4f);
            Place("Pool",1,-20.0f,-9.4f,2.9f);
            Place("Sedge",9,-11.0f,-7.8f,1.4f);
            Place("Water",9,-6.0f,-10.2f,1.3f);
            Place("Dune",2,-3.8f,-12.0f,3.55f);
            Place("Grove",1,-24.0f,-5.0f,3.1f);
            Place("Herders",6,-10.0f,-4.0f,2.6f);
            Place("Wagon",10,-12.0f,-4.0f,1.3f);
            Place("Departure",0,-21.2f,1.4f,2.55f);
            Place("West",1,-19.0f,1.5f,2.55f);
            Place("Reed",9,-8.0f,-12.0f,1.45f);
        }
    }
}
