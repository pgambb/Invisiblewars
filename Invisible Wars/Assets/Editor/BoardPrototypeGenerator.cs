using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace InvisibleWars.Editor
{
    public static class BoardPrototypeGenerator
    {
        private const string TemplatePath = "Assets/Scenes/BoardPrototype.unity";
        private const string ScenePath = "Assets/Scenes/GeneratedBoardPrototype.unity";
        private const string NoahScenePath = "Assets/Scenes/NoahValley.unity";
        private const string AbrahamScenePath = "Assets/Scenes/AbrahamWilderness.unity";
        private const string SpritePath = "Assets/Scenes/BoardPlaceholder.png";
        private const string TerrainPath = "Assets/Scenes/GenesisWilderness.png";
        private const string NoahTerrainPath = "Assets/Content/Resources/Story/NoahValley.png";
        private const string AbrahamTerrainPath = "Assets/Content/Resources/Story/AbrahamWilderness.png";
        private const string FontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
        private const string LabelMaterialPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat";

        private static readonly Color Pine = new Color32(136, 186, 134, 255);
        private static readonly Color Clay = new Color32(212, 168, 108, 255);
        private static readonly Color Stone = new Color32(178, 187, 163, 255);
        private static readonly Color Gold = new Color32(248, 203, 111, 255);
        private static readonly Color Danger = new Color32(210, 111, 102, 255);
        private static readonly Color TrailEdge = new Color32(47, 35, 25, 255);
        private static readonly Color TrailCenter = new Color32(232, 203, 151, 255);

        // Ordered by BoardSpace so the scene's marker array and movement rules share the same IDs.
        private static readonly (string Name, float X, float Y, Color Color, bool Labeled)[] Spaces =
        {
            ("Start", -7.069f, 0.405f, Gold, true),
            ("Fork", -4.58f, 0.332f, Gold, true),
            ("Pine Trail", -3.942f, 1.282f, Pine, false),
            ("Ravine Trail", -3.745f, -0.621f, Clay, false),
            ("Rejoin", 4.488f, 0.471f, Stone, false),
            ("Fallen Angel", 7.147f, 2.196f, Danger, true),
            ("Warrior", -5.832f, 0.483f, Danger, true),
            ("Fern Bend", -3.508f, 2.068f, Pine, false),
            ("Creek Bank", -3.029f, 1.312f, Pine, false),
            ("Creek Ford", -2.179f, 1.588f, Pine, false),
            ("Inn", -1.272f, 1.589f, Gold, true),
            ("Pine Grove", -0.106f, 1.848f, Pine, false),
            ("Deer Trail", 1.144f, 1.938f, Pine, false),
            ("Moss Rock", 2.4f, 1.755f, Pine, false),
            ("High Trail", 3.583f, 1.343f, Pine, false),
            ("Dry Creek", -2.71f, -1.321f, Clay, false),
            ("Bramble Pass", -1.553f, -1.474f, Clay, false),
            ("Ravine", -0.438f, -1.136f, Clay, false),
            ("Treasure", 0.625f, -1.648f, Gold, true),
            ("Hollow Log", 1.754f, -1.479f, Clay, false),
            ("Fox Trail", 2.846f, -1.101f, Clay, false),
            ("Ravine End", 3.892f, -0.623f, Clay, false),
            ("Ridge Path", 5.55f, 0.62f, Stone, false),
            ("Standing Stone", 6.453f, 1.274f, Stone, false),
        };

        private static (string Name,float X,float Y,Color Color,bool Labeled)[] EdenLayout()
        {
            var layout = new (string Name,float X,float Y,Color Color,bool Labeled)[BoardRun.SpaceCount(BoardChapter.Genesis)];
            for (int i=0; i<Spaces.Length; i++)
            {
                var spot = Spaces[i];
                layout[i] = (spot.Name,spot.X*3,spot.Y*3,spot.Color,spot.Labeled);
            }
            void Place(BoardSpace id,string label,float x,float y) =>
                layout[(int)id] = (label,x,y,Pine,false);
            Place(BoardSpace.WorkLane,"Orchard Lane",-19,4);
            Place(BoardSpace.SawPit,"Fig Tree Rise",-20,7);
            Place(BoardSpace.RopeStacks,"Western Lookout",-24,10);
            Place(BoardSpace.ToolShed,"Shepherd's Ascent",-5,7.5f);
            Place(BoardSpace.TimberRuts,"North Meadow",-1,10);
            Place(BoardSpace.PitchCover,"Foothill Spring",5,8.5f);
            Place(BoardSpace.BurntCart,"Thorn Hollow",-11,-6);
            Place(BoardSpace.Shallows,"South Field",-12,-10);
            Place(BoardSpace.Reeds,"Bramble Ridge",-4,-9);
            Place(BoardSpace.BrokenCrossing,"Dry Wash",11,-6);
            Place(BoardSpace.StreamCache,"Eastern Hollow",15,-8.5f);
            Place(BoardSpace.SupportBeams,"End of the Gully",21,-11);
            return layout;
        }

        private static readonly (string Name, float X, float Y, Color Color, bool Labeled)[] NoahSpaces =
        {
            ("Valley Approach", -25f, -13f, Gold, true),
            ("Gate Fork", -18f, -9f, Gold, true),
            ("Market Street", -20f, -5f, TrailCenter, false),
            ("Drainage Lane", -13f, -10f, TrailCenter, false),
            ("Timber Yard", 12f, 8f, Gold, true),
            ("Ark Forecourt", 21f, 10f, Gold, true),
            ("Broken Cart", -22f, -11f, TrailCenter, false),
            ("Near Bank", -7f, 1f, TrailCenter, false),
            ("Quarry Cut", -21f, 9f, TrailCenter, false),
            ("Bedrock Crossing", -15f, 11f, TrailCenter, false),
            ("Supply Shelter", 19f, -9f, Gold, true),
            ("Log Trail", 3f, 12f, TrailCenter, false),
            ("Cutting Yard", 6f, 13f, TrailCenter, false),
            ("Timber Haul", -9f, 10f, TrailCenter, false),
            ("Upland Road", -6f, 8f, TrailCenter, false),
            ("Quarry Spur", -24f, 6f, TrailCenter, false),
            ("Drainage Cut", -8f, -4f, TrailCenter, false),
            ("Pitch Road", 3f, -10f, TrailCenter, false),
            ("Spent Quarry", -25f, 10f, TrailCenter, false),
            ("Reed Spur", 5f, -6f, TrailCenter, false),
            ("Willow Bend", 18f, 0f, TrailCenter, false),
            ("Farm Lane", 21f, 3f, TrailCenter, false),
            ("Scaffold Walk", 17f, 8f, TrailCenter, false),
            ("Farm Rise", 23f, 6f, TrailCenter, false),
            ("Shuttered Market", -17f, 0f, TrailCenter, false),
            ("Quarry Village", -19f, 5f, TrailCenter, false),
            ("Rope Stacks", 15f, 6f, TrailCenter, false),
            ("Tool Shed", 10f, 11f, TrailCenter, false),
            ("Sawpit", 0f, 8f, TrailCenter, false),
            ("Pitch Store", -7f, -10f, TrailCenter, false),
            ("Kiln Yard", -2f, -12f, TrailCenter, false),
            ("Ford Approach", 11f, -11f, TrailCenter, false),
            ("Stream Ford", 21f, -5f, TrailCenter, false),
            ("Ruined Span", -2f, 2f, TrailCenter, false),
            ("Reed Cache", 7f, -3f, TrailCenter, false),
            ("Support Beams", 13f, 6f, TrailCenter, false)
        };

        private static readonly (string Name, float X, float Y, Color Color, bool Labeled)[] AbrahamSpaces =
        {
            ("Abraham’s Camp", -21f, 1f, Gold, true),
            ("Forked Ravine", -8f, 0f, Gold, true),
            ("Grazing Trail", -10f, 3f, Pine, false),
            ("Guarded Ravine", -7f, -3f, Danger, false),
            ("Abandoned Waystation", 18f, 2f, Gold, true),
            ("Dry Basin", 21f, 11f, Danger, true),
            ("Tether Gate", -22f, -5f, Danger, false),
            ("Acacia Bend", -13f, 5f, Pine, false),
            ("Dry Wadi", -14f, 8f, Danger, false),
            ("Shale Shelf", -11f, 10f, Stone, false),
            ("Caravan Rest", 3f, 12f, Gold, true),
            ("Acacia Shade", 9f, 7f, Pine, false),
            ("Rocky Pasture", 10f, 4f, Danger, false),
            ("Worn Hooves", 12f, 3f, Stone, false),
            ("Ravine Exit", 15f, 4f, Pine, false),
            ("Washout", -9f, -6f, Clay, false),
            ("Thorn Run", -10f, -11f, Stone, false),
            ("Narrow Pass", -6f, -12f, Danger, false),
            ("Supply Chest", 6f, 12f, Gold, true),
            ("Dry Fall", 0f, -11f, Danger, false),
            ("Limestone Cut", 4f, -10f, Clay, false),
            ("Guard Post", 9f, -9f, Danger, false),
            ("Dust Track", 20f, 6f, Stone, false),
            ("Watering Track", 15f, 10f, Stone, false),
            ("Sheep Track", -16f, -6f, Pine, false),
            ("Loose Stones", -14f, -3f, Stone, false),
            ("Rope Debris", 23f, -3f, Clay, false),
            ("Lone Tree", 24f, 2f, Pine, false),
            ("Ridge Foot", 25f, -1f, Danger, false),
            ("Blind Turn", -12f, -8f, Danger, false),
            ("Overturned Cart", -13f, 0f, Gold, true),
            ("Goatherd View", -8f, 11f, Pine, false),
            ("Windbreak", -6f, 9f, Danger, false),
            ("Wadi Crossing", -2f, 5f, Stone, false),
            ("Water Jar Cache", 6f, 8f, Gold, true),
            ("Broken Gate", 20f, -1f, Danger, false),
            ("Camp Lookout", -23f, -2f, Clay, false),
            ("Grazing Grounds", -19f, -7f, Pine, false),
            ("Rutted Track", -10f, 1f, Clay, false),
            ("False Directions", -4f, 7f, Danger, true),
            ("Clouded Spring", 1f, 5f, Danger, false),
            ("High Track", 2f, 8f, Pine, false),
            ("Well Crossing", 1f, 10f, Gold, false),
            ("Empty Tent", 14f, -5f, Danger, false),
            ("False Sighting", -3f, -10f, Danger, true),
            ("Limestone Gate", 22f, 4f, Danger, false),
            ("Fallen Lintel", 17f, 7f, Danger, false),
            ("Basin Rim", 18f, 12f, Danger, false),
            ("Oak Lookout", -19f, 10f, Pine, false),
            ("Goatherd Shelter", -16f, -11f, Clay, false),
            ("Olive Hollow", 17f, -9f, Pine, false),
        };

        private static readonly (string Name, float X, float Y, Color Color, bool Labeled)[] JacobSpaces =
        {
            ("Traveling Camp", -1.800f, -0.169f, Gold, true),
            ("Messenger Track", -5.400f, 6.581f, Gold, true),
            ("Riverside Pasture", -5.400f, 3.206f, Gold, true),
            ("Guarded Ravine", -5.400f, 9.956f, Gold, true),
            ("River Bluffs", -19.800f, -0.169f, Gold, true),
            ("Rocky Ford", 23.400f, -13.669f, Gold, true),
            ("Messenger Ridge", 16.200f, 6.581f, TrailCenter, false),
            ("Fern Bend", -5.400f, -0.169f, TrailCenter, false),
            ("Creek Bank", -1.800f, -3.544f, TrailCenter, false),
            ("Reed Crossing", 12.600f, -6.919f, TrailCenter, false),
            ("Night Camp", 1.800f, -3.544f, Gold, true),
            ("Pasture Oaks", 5.400f, -6.919f, TrailCenter, false),
            ("Deer Trail", -23.400f, -0.169f, TrailCenter, false),
            ("Moss Rock", -23.400f, -10.294f, TrailCenter, false),
            ("High Trail", -23.400f, -6.919f, TrailCenter, false),
            ("Dry Creek", -9.000f, 9.956f, TrailCenter, false),
            ("Bramble Pass", -12.600f, 9.956f, TrailCenter, false),
            ("Ravine", -16.200f, 9.956f, TrailCenter, false),
            ("Abandoned Baggage", 16.200f, -13.669f, Gold, true),
            ("Hollow Log", -23.400f, 6.581f, TrailCenter, false),
            ("Fox Trail", -19.800f, 6.581f, TrailCenter, false),
            ("Ravine End", -19.800f, 3.206f, TrailCenter, false),
            ("Ridge Path", -9.000f, -13.669f, TrailCenter, false),
            ("Standing Stone", -5.400f, -13.669f, TrailCenter, false),
            ("Drovers’ Lane", 16.200f, -0.169f, TrailCenter, false),
            ("Watch Hollow", 1.800f, 6.581f, TrailCenter, false),
            ("Tether Stones", 23.400f, -0.169f, TrailCenter, false),
            ("Abandoned Shelter", 12.600f, -13.669f, TrailCenter, false),
            ("Cart Ruts", 23.400f, 6.581f, TrailCenter, false),
            ("Ford Thicket", 9.000f, -13.669f, TrailCenter, false),
            ("Burnt Cart", 12.600f, 6.581f, TrailCenter, false),
            ("Shallows", 5.400f, -10.294f, TrailCenter, false),
            ("Reeds", 9.000f, -6.919f, TrailCenter, false),
            ("Broken Crossing", -12.600f, -6.919f, TrailCenter, false),
            ("Stream Cache", -1.800f, -10.294f, TrailCenter, false),
            ("Chalk Descent", -19.800f, -13.669f, TrailCenter, false),
            ("Camp Watch", 1.800f, -0.169f, TrailCenter, false),
            ("Tether Lines", 9.000f, -0.169f, TrailCenter, false),
            ("Split Stone", 9.000f, 6.581f, TrailCenter, false),
            ("First Lie", 5.400f, 6.581f, TrailCenter, false),
            ("Wadi Shelf", -12.600f, -13.669f, TrailCenter, false),
            ("Goat Track", -23.400f, -3.544f, TrailCenter, false),
            ("Stone Cistern", -9.000f, -10.294f, TrailCenter, false),
            ("Travelers Tent", 23.400f, 3.206f, TrailCenter, false),
            ("Second Lie", -23.400f, 9.956f, TrailCenter, false),
            ("Limestone Gate", -16.200f, -13.669f, TrailCenter, false),
            ("Fallen Lintel", -1.800f, -13.669f, TrailCenter, false),
            ("Basin Rim", 5.400f, -13.669f, TrailCenter, false),
            ("Wrestle the Angel", 19.800f, -10.294f, Gold, true),
            ("Camp Lantern", 5.400f, -0.169f, TrailCenter, false),
            ("Gift Droves", 12.600f, -0.169f, TrailCenter, false),
            ("Night Watch", 19.800f, -0.169f, TrailCenter, false),
            ("Messenger Post", 19.800f, 6.581f, TrailCenter, false),
            ("Torch Rise", -1.800f, 6.581f, TrailCenter, false),
            ("Sheep Track", -5.400f, -3.544f, TrailCenter, false),
            ("Moon Pool", 16.200f, -6.919f, TrailCenter, false),
            ("River Ford", -16.200f, -3.544f, TrailCenter, false),
            ("Ravine Watch", -19.800f, 9.956f, TrailCenter, false),
            ("False Standard", 1.800f, -13.669f, TrailCenter, false),
            ("Ford Guard", 19.800f, -13.669f, TrailCenter, false),
        };

        private static (string Name, float X, float Y, Color Color, bool Labeled)[] JosephLayout()
        {
            var result = new (string, float, float, Color, bool)[BoardRun.SpaceCount(BoardChapter.Joseph)];
            Put(BoardSpace.Start, "Southern Caravan Road", -24f, -12f, true);
            Put(BoardSpace.CampWatch, "Roadside Shelter", -21f, -10f, true);
            Put(BoardSpace.Warrior, "Caravan Track", -19f, -7f);
            Put(BoardSpace.TetherLines, "Water Jars", -21f, -4f);
            Put(BoardSpace.WorkLane, "Village Well", -19f, -1f, true);
            Put(BoardSpace.SawPit, "Famine Market", -16f, 1f, true);
            Put(BoardSpace.BurntCart, "Empty Grain Cart", -13f, -1f);
            Put(BoardSpace.SplitStone, "Stone Terrace", -11f, 1f);
            Put(BoardSpace.Fork, "The Divided Road", -8f, 1f, true);
            Put(BoardSpace.UpperRoute, "Exposed Fields", -10f, 4f);
            Put(BoardSpace.FernBend, "Field Gate", -14f, 5f);
            Put(BoardSpace.CreekBank, "Withered Furrows", -17f, 6f);
            Put(BoardSpace.CreekBridge, "Cut Stubble", -20f, 7f);
            Put(BoardSpace.Shallows, "Field Boundary", -20f, 10f);
            Put(BoardSpace.Reeds, "Grazing Track", -17f, 12f);
            Put(BoardSpace.WadiShelf, "Thirsty Pasture", -13f, 11f);
            Put(BoardSpace.GoatTrack, "Animal Pens", -9f, 12f);
            Put(BoardSpace.StoneCistern, "Shade Wall", -6f, 10f);
            Put(BoardSpace.Inn, "Shepherds’ Rest", -2f, 10f, true);
            Put(BoardSpace.PineGrove, "Dry Watercourse", 0f, 7f);
            Put(BoardSpace.DeerTrail, "Terrace Path", 3f, 6f);
            Put(BoardSpace.MossRock, "Bare Stones", 5f, 4f);
            Put(BoardSpace.HighTrail, "Field Road", 7f, 2f);
            Put(BoardSpace.LowerRoute, "Rocky Ravine", -7f, -2f);
            Put(BoardSpace.DryCreek, "Dry Creek", -10f, -4f);
            Put(BoardSpace.PitchCover, "Limestone Cut", -9f, -7f);
            Put(BoardSpace.BramblePass, "Tangled Brush", -6f, -9f);
            Put(BoardSpace.Ravine, "Ravine Shelf", -4f, -12f);
            Put(BoardSpace.SecondLie, "Abandoned Blanket", -1f, -11f);
            Put(BoardSpace.HollowLog, "Loose Stones", 1f, -8f);
            Put(BoardSpace.FoxTrail, "Donkey Track", 4f, -7f);
            Put(BoardSpace.RavineEnd, "Shallow Pool", 6f, -10f);
            Put(BoardSpace.Treasure, "Hidden Provisions", 9f, -12f, true);
            Put(BoardSpace.TravelersTent, "False Messengers’ Shelter", 13f, -11f);
            Put(BoardSpace.StreamCache, "Cache by the Water", 16f, -9f);
            Put(BoardSpace.BrokenCrossing, "Broken Crossing", 13f, -6f);
            Put(BoardSpace.FirstLie, "Ravine Exit", 10f, -4f);
            Put(BoardSpace.Rejoin, "Household Road", 9f, 0f, true);
            Put(BoardSpace.SupportBeams, "Stone Shoulder", 12f, 2f);
            Put(BoardSpace.RopeStacks, "Caravan Turn", 16f, 1f);
            Put(BoardSpace.TimberRuts, "Wheel Ruts", 19f, -1f);
            Put(BoardSpace.ToolShed, "Limestone Shoulder", 22f, 1f);
            Put(BoardSpace.LimestoneGate, "Low Boundary Wall", 23f, 4f);
            Put(BoardSpace.RidgePath, "The Last Ridge", 20f, 6f, true);
            Put(BoardSpace.FallenLintel, "Ridge Watch", 17f, 7f);
            Put(BoardSpace.StandingStone, "Outer Trough", 14f, 9f);
            Put(BoardSpace.BasinRim, "Tents Approach", 16f, 12f);
            Put(BoardSpace.Boss, "Israel’s Outer Encampment", 20f, 12f, true);
            Put(BoardSpace.JabbokBank, "Dry Cistern", -23f, 5f);
            Put(BoardSpace.CampLantern, "Kiln Track", -21f, 3f);
            Put(BoardSpace.GiftDroves, "Threshing Sledge", -18f, 3f);
            Put(BoardSpace.NightWatch, "Fallow Vineyard", -13f, 8f);
            Put(BoardSpace.MessengerPost, "Watchman?s Cairn", -9f, 8f);
            Put(BoardSpace.TorchRise, "Lambing Fold", -5f, 13f);
            Put(BoardSpace.SheepTrack, "Ridge Descent", 3f, 2f);
            Put(BoardSpace.MoonPool, "Wadi Ledge", 1f, -2f);
            Put(BoardSpace.RiverFord, "Reed Spring", 2f, -5f);
            Put(BoardSpace.RavineWatch, "Salt Track", 19f, -8f);
            Put(BoardSpace.FalseStandard, "Caravan Stones", 23f, -10f);
            Put(BoardSpace.FordGuard, "Olive Press", 21f, -5f);
            return result;

            void Put(BoardSpace space, string name, float x, float y, bool landmark = false) =>
                result[(int)space] = (name, x, y, landmark ? Gold : TrailCenter, landmark);
        }

        private static (string Name, float X, float Y, Color Color, bool Labeled)[] MosesLayout()
        {
            var result = new (string, float, float, Color, bool)[BoardRun.SpaceCount(BoardChapter.Moses)];
            Set(BoardSpace.Start, "Departure Road", 0.046875f, 0.503704f);
            Set(BoardSpace.CampWatch, "Caravan Road 2", 0.078125f, 0.527778f);
            Set(BoardSpace.Warrior, "Caravan Road 3", 0.106250f, 0.562963f);
            Set(BoardSpace.TetherLines, "Caravan Road 4", 0.129167f, 0.609259f);
            Set(BoardSpace.BurntCart, "Caravan Road 5", 0.160417f, 0.588889f);
            Set(BoardSpace.SplitStone, "Caravan Road 6", 0.175000f, 0.531481f);
            Set(BoardSpace.Fork, "The Divided Road", 0.200000f, 0.483333f);
            Set(BoardSpace.UpperRoute, "Rocky Ridge", 0.214583f, 0.412963f);
            Set(BoardSpace.FernBend, "Ridge Trail 2", 0.204167f, 0.342593f);
            Set(BoardSpace.CreekBank, "Reed Bend", 0.483333f, 0.527778f);
            Set(BoardSpace.CreekBridge, "Ridge Trail 4", 0.181250f, 0.288889f);
            Set(BoardSpace.Shallows, "Ridge Trail 5", 0.198958f, 0.233333f);
            Set(BoardSpace.Reeds, "Ridge Trail 6", 0.235417f, 0.200000f);
            Set(BoardSpace.WadiShelf, "Ridge Trail 7", 0.271875f, 0.194444f);
            Set(BoardSpace.GoatTrack, "Ridge Trail 8", 0.311458f, 0.196296f);
            Set(BoardSpace.StoneCistern, "Ridge Trail 9", 0.347917f, 0.164815f);
            Set(BoardSpace.Inn, "Caravan Shelter", 0.386458f, 0.177778f);
            Set(BoardSpace.PineGrove, "Ridge Trail 11", 0.422917f, 0.205556f);
            Set(BoardSpace.DeerTrail, "Ridge Trail 12", 0.450000f, 0.255556f);
            Set(BoardSpace.MossRock, "Ridge Trail 13", 0.473958f, 0.301852f);
            Set(BoardSpace.HighTrail, "Ridge Trail 14", 0.507292f, 0.350000f);
            Set(BoardSpace.LowerRoute, "Reed Road", 0.223958f, 0.550000f);
            Set(BoardSpace.DryCreek, "Reed Trail 2", 0.231250f, 0.624074f);
            Set(BoardSpace.PitchCover, "Reed Trail 3", 0.207292f, 0.675926f);
            Set(BoardSpace.BramblePass, "Reed Trail 4", 0.183333f, 0.733333f);
            Set(BoardSpace.Ravine, "Reed Trail 5", 0.211458f, 0.792593f);
            Set(BoardSpace.SecondLie, "Reed Trail 6", 0.253125f, 0.824074f);
            Set(BoardSpace.HollowLog, "Reed Trail 7", 0.290625f, 0.800000f);
            Set(BoardSpace.FoxTrail, "Reed Trail 8", 0.325000f, 0.816667f);
            Set(BoardSpace.RavineEnd, "Reed Trail 9", 0.364583f, 0.809259f);
            Set(BoardSpace.Treasure, "Reed Cache", 0.400000f, 0.774074f);
            Set(BoardSpace.TravelersTent, "Reed Trail 11", 0.427083f, 0.722222f);
            Set(BoardSpace.StreamCache, "Reed Trail 12", 0.447917f, 0.653704f);
            Set(BoardSpace.BrokenCrossing, "Reed Trail 13", 0.463542f, 0.588889f);
            Set(BoardSpace.FirstLie, "Reed Trail 14", 0.506250f, 0.462963f);
            Set(BoardSpace.Rejoin, "Camp Approach", 0.530208f, 0.407407f);
            Set(BoardSpace.SupportBeams, "Caravan Road 2", 0.554167f, 0.435185f);
            Set(BoardSpace.RopeStacks, "Caravan Road 3", 0.571875f, 0.481481f);
            Set(BoardSpace.TimberRuts, "Caravan Road 4", 0.581250f, 0.540741f);
            Set(BoardSpace.ToolShed, "Last Camp", 0.583333f, 0.577778f);
            Set(BoardSpace.LimestoneGate, "Red Sea Shore", 0.598958f, 0.548148f);
            Set(BoardSpace.WorkLane, "Crossing 1", 0.671875f, 0.535185f);
            Set(BoardSpace.SawPit, "Crossing 2", 0.715625f, 0.514815f);
            Set(BoardSpace.RidgePath, "Crossing 3", 0.761458f, 0.500000f);
            Set(BoardSpace.FallenLintel, "Crossing 4", 0.805208f, 0.483333f);
            Set(BoardSpace.StandingStone, "Crossing 5", 0.854167f, 0.470370f);
            Set(BoardSpace.BasinRim, "Crossing 6", 0.905208f, 0.457407f);
            Set(BoardSpace.Boss, "Wilderness Shore", 0.985417f, 0.444444f);
            Set(BoardSpace.JabbokBank, "Lookout hollow", 0.142708f, 0.325926f);
            Set(BoardSpace.CampLantern, "Bundled reeds", 0.293750f, 0.881481f);
            Set(BoardSpace.GiftDroves, "Herders well", 0.375000f, 0.659259f);
            return result;
            void Set(BoardSpace id, string name, float x, float y) =>
                result[(int)id] = (name, (x - .5f) * 54f, (.5f - y) * 30.375f, Color.white, false);
        }

        [MenuItem("Invisible Wars/Generate Moses Board")]
        public static void GenerateMoses()
        {
            Generate(BoardChapter.Moses);
            const string path = "Assets/Scenes/MosesExodus.unity";
            if (!System.Array.Exists(EditorBuildSettings.scenes, scene => scene.path == path))
                EditorBuildSettings.scenes = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Append(EditorBuildSettings.scenes,
                    new EditorBuildSettingsScene(path, true)));
        }

        [MenuItem("Invisible Wars/Generate Joseph Board")]
        public static void GenerateJoseph() => Generate(BoardChapter.Joseph);

        [MenuItem("Invisible Wars/Generate Jacob Board")]
        public static void GenerateJacob() => Generate(BoardChapter.Jacob);

        [MenuItem("Invisible Wars/Generate Prototype Board")]
        public static void Generate() => Generate(BoardChapter.Genesis);

        [MenuItem("Invisible Wars/Generate Wilderness Pursuit")]
        public static void GenerateWilderness() => Generate(BoardChapter.Wilderness);

        private static (string Name,float X,float Y,Color Color,bool Labeled)[] WildernessLayout()
        {
            var result = new (string,float,float,Color,bool)[46];
            string[] sites = { "Broken Tablets", "Struck Rock", "Bronze Serpent", "Grapes of Eshcol" };
            for (int i=0;i<44;i++)
            {
                int sector = i<40 ? i/10 : i-40;
                int index = i<40 ? i : sector*10+2;
                float angle = (index-2)*Mathf.PI/20;
                float radius = i<40 ? 1f : .74f;
                result[i] = (sites[sector]+" "+(i<40 ? "Road "+(i%10+1) : "Cut"), 13.8f*radius*Mathf.Sin(angle),
                    7.1f*radius*Mathf.Cos(angle), Stone,false);
            }
            result[44] = ("Nebo Approach",8.7f,6.9f,Gold,false);
            result[45] = ("Mount Nebo",11f,8.1f,Gold,false);
            return result;
        }

        [MenuItem("Invisible Wars/Generate Noah Board")]
        public static void GenerateNoah() => Generate(BoardChapter.Noah);

        [MenuItem("Invisible Wars/Generate Abraham Board")]
        public static void GenerateAbraham() => Generate(BoardChapter.Abraham);

        private static void Generate(BoardChapter chapter)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Exit Play mode before generating a board.");
                return;
            }

            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            if (font == null)
                throw new InvalidOperationException("Import TMP Essentials before generating the board.");

            bool wild = chapter == BoardChapter.Wilderness;
            bool isNoah = chapter == BoardChapter.Noah;
            bool isAbraham = chapter == BoardChapter.Abraham;
            bool isJacob = chapter == BoardChapter.Jacob;
            bool isJoseph = chapter == BoardChapter.Joseph;
            bool isMoses = chapter == BoardChapter.Moses;
            string outputScene = wild ? "Assets/Scenes/WildernessPursuit.unity" : isMoses ? "Assets/Scenes/MosesExodus.unity" : isJoseph ? "Assets/Scenes/JosephCanaan.unity" :
                isJacob ? "Assets/Scenes/JacobNight.unity" : isAbraham ? AbrahamScenePath : isNoah ? NoahScenePath : ScenePath;
            var layout = wild ? WildernessLayout() : isMoses ? MosesLayout() : isJoseph ? JosephLayout() : isJacob ? JacobSpaces : isAbraham ? AbrahamSpaces : isNoah ? NoahSpaces : EdenLayout();
            var questionBank = Resources.Load<BibleQuestionBank>(
                wild ? "Wilderness Questions" : isMoses ? "Moses Questions" : isJoseph ? "Joseph Questions" : isJacob ? "Jacob Questions" : isAbraham ? "Abraham Questions" :
                isNoah ? "Noah Questions" : BibleQuestionBank.PrototypeResourceName);
            if (isJoseph && questionBank == null)
                questionBank = Resources.Load<BibleQuestionBank>("Jacob Questions");
            if (questionBank == null)
                throw new InvalidOperationException("The prototype Bible question bank is missing.");

            var sprite = LoadSquareSprite();
            var terrain = LoadTerrainSprite(wild ? "Assets/Content/Resources/Story/WildernessPursuit.png" : isMoses ? "Assets/Content/Resources/Story/MosesExodus.png" : isJoseph ? "Assets/Content/Resources/Story/JosephCanaan.png" :
                isJacob ? "Assets/Content/Resources/Story/JacobNight.png" : isAbraham ? AbrahamTerrainPath : isNoah ? NoahTerrainPath : TerrainPath);
            var labelMaterial = AssetDatabase.LoadAssetAtPath<Material>(LabelMaterialPath);
            var scene = EditorSceneManager.OpenScene(TemplatePath);
            var root = new GameObject(isMoses ? "Moses Through the Sea Board" : isJoseph ? "Joseph's Canaan Board" : isJacob ? "Jacob Night Board" :
                isAbraham ? "Abraham Wilderness Board" : isNoah ? "Ark Valley Board" : "Wilderness Board").transform;
            var camera = Camera.main;
            camera.backgroundColor = isJoseph || isNoah ? new Color32(33, 27, 26, 255) : new Color32(22, 42, 36, 255);
            DrawTerrain(root, terrain, sprite, font, labelMaterial, chapter);

            if (BoardRun.UsesExploration(chapter)) root.Find("Illustrated Board Terrain").localScale *= 3f;
            if (wild) root.Find("Illustrated Board Terrain").localScale *= 2.1f;
            int routes = 0;
            for (int from = 0; from < layout.Length; from++)
            {
                foreach (BoardSpace destination in BoardRun.Exits((BoardSpace)from, chapter))
                {
                    var to = (int)destination;
                    string connection = $"{layout[from].Name} to {layout[to].Name}";
                    var start = new Vector2(layout[from].X, layout[from].Y);
                    var end = new Vector2(layout[to].X, layout[to].Y);
                    DrawLine(connection + " edge", root, sprite, start, end, 0.115f, TrailEdge, -1);
                    DrawLine(connection, root, sprite, start, end, 0.052f, TrailCenter, 0);
                    routes++;
                }
            }

            var markers = new Transform[layout.Length];
            for (int i = 0; i < layout.Length; i++)
            {
                var (spaceName, x, y, color, labeled) = layout[i];
                var position = new Vector2(x, y);
                float size = labeled ? (isJoseph ? 0.37f : 0.52f) :
                    isJoseph ? 0.22f : isNoah ? 0.25f : 0.31f;
                var edge = PlaceSprite(spaceName + " Edge", root, sprite, position,
                    Vector2.one * (size + 0.09f), TrailEdge, 1);
                markers[i] = PlaceSprite(spaceName, root, sprite, position, Vector2.one * size, color, 2);
                if (labeled && !isAbraham && !isJacob && !isJoseph)
                {
                    float offset = (BoardSpace)i switch
                    {
                        BoardSpace.Boss => 0.90f,
                        BoardSpace.StreamCache => 0.43f,
                        BoardSpace.Treasure when isNoah || isAbraham => 0.46f,
                        BoardSpace.Inn when isAbraham => -0.45f,
                        BoardSpace.FirstLie when isAbraham => 0.53f,
                        _ => -0.49f
                    };
                    AddLabel(spaceName, root, sprite, font, labelMaterial, position + new Vector2(0f, offset), 2.75f);
                }
                else
                {
                    edge.localRotation = Quaternion.Euler(0f, 0f, 45f);
                    markers[i].localRotation = edge.localRotation;
                }
            }

            var hero = new GameObject("Hero").transform;
            hero.SetParent(root, false);
            hero.localPosition = markers[(int)BoardSpace.Start].localPosition;

            var controller = root.gameObject.AddComponent<BoardPrototypeController>();
            controller.Configure(hero, markers, font, chapter);
            var serializedController = new SerializedObject(controller);
            serializedController.FindProperty("questionBank").objectReferenceValue = questionBank;
            serializedController.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, outputScene))
                throw new IOException($"Unity could not save {outputScene}.");

            Debug.Log($"Generated {outputScene} with {layout.Length} spaces and {routes} connections.");
        }

        private static void DrawTerrain(Transform root, Sprite terrain, Sprite square, TMP_FontAsset font, Material labelMaterial, BoardChapter chapter)
        {
            var size = terrain.bounds.size;
            var scale = new Vector2(18f / size.x, 10.125f / size.y);
            PlaceSprite("Illustrated Board Terrain", root, terrain, Vector2.zero, scale, Color.white, -4);
            if (chapter is BoardChapter.Joseph or BoardChapter.Moses or BoardChapter.Wilderness)
                return;
            if (chapter == BoardChapter.Jacob) return;
            if (chapter == BoardChapter.Abraham)
            {
                AddLabel("Abraham · The Promised Son", root, square, font, labelMaterial, new Vector2(-5.45f, 3.97f), 3.8f);
                return;
            }
            if (chapter == BoardChapter.Noah) return;
            AddLabel("Genesis Wilderness", root, square, font, labelMaterial, 3f * new Vector2(-5.92f, 4.03f), 4.2f);
            AddLabel("Family’s Fields", root, square, font, labelMaterial, 3f * new Vector2(-6.39f, 2.43f), 3.1f);
            AddLabel("Abel’s Grazing Grounds", root, square, font, labelMaterial, 3f * new Vector2(0.46f, 3.43f), 3.1f);
            AddLabel("Stream Crossing", root, square, font, labelMaterial, 3f * new Vector2(-2.83f, 0.82f), 2.85f);
            AddLabel("Thorn Country", root, square, font, labelMaterial, 3f * new Vector2(-1.65f, -2.43f), 3.1f);
            AddLabel("Wooded Foothills", root, square, font, labelMaterial, 3f * new Vector2(5.92f, 3.45f), 3.1f);
        }

        private static void DrawLine(string name, Transform root, Sprite sprite, Vector2 start, Vector2 end,
            float width, Color color, int order)
        {
            var direction = end - start;
            var line = PlaceSprite(name, root, sprite, (start + end) / 2f, new Vector2(direction.magnitude, width), color, order);
            line.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        }

        private static Transform PlaceSprite(string objectName, Transform root, Sprite sprite, Vector2 position,
            Vector2 size, Color color, int order)
        {
            var renderer = new GameObject(objectName).AddComponent<SpriteRenderer>();
            renderer.transform.SetParent(root, false);
            renderer.transform.localPosition = position;
            renderer.transform.localScale = new Vector3(size.x, size.y, 1f);
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = order;
            return renderer.transform;
        }

        private static void AddLabel(string spaceName, Transform root, Sprite square, TMP_FontAsset font, Material material,
            Vector2 position, float fontSize)
        {
            var label = new GameObject($"{spaceName} Label").AddComponent<TextMeshPro>();
            label.transform.SetParent(root, false);
            label.transform.localPosition = position;
            label.rectTransform.sizeDelta = new Vector2(4.4f, 0.50f);
            label.font = font;
            if (material != null)
                label.fontSharedMaterial = material;
            label.fontSize = fontSize;
            label.alignment = TextAlignmentOptions.Center;
            label.color = new Color32(242, 239, 226, 255);
            label.text = spaceName;
            label.sortingOrder = 5;
            Vector2 textSize = label.GetPreferredValues();
            PlaceSprite(spaceName + " Label Back", root, square, position, textSize + new Vector2(0.20f, 0.03f),
                new Color32(29, 33, 24, 206), 4);
        }

        private static Sprite LoadTerrainSprite(string path)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
                throw new InvalidOperationException($"Import the board artwork at {path} before generating the board.");

            if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(settings);
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path)
                ?? throw new InvalidOperationException("Unity did not import the board artwork as a sprite.");
        }

        private static Sprite LoadSquareSprite()
        {
            var existingSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
            if (existingSprite != null)
                return existingSprite;

            var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            try
            {
                texture.SetPixel(0, 0, Color.white);
                texture.Apply();
                File.WriteAllBytes(SpritePath, texture.EncodeToPNG());
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(texture);
            }

            AssetDatabase.ImportAsset(SpritePath, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(SpritePath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 1;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();

            return AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath)
                ?? throw new InvalidOperationException("Unity did not import the placeholder sprite.");
        }
    }
}
