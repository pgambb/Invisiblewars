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
            ("Valley Approach", -7.38f, 1.53f, Gold, true),
            ("Worksite Fork", -2.358f, -0.405f, Gold, true),
            ("Stream Path", -2.156f, -1.293f, Pine, false),
            ("Pitch Store", -1.905f, 0.409f, Danger, false),
            ("Scaffold Walk", 4.358f, -0.034f, Gold, true),
            ("Ark Forecourt", 7.651f, 0.904f, Danger, true),
            ("Timber Yard", -6.608f, 0.743f, Danger, false),
            ("Willow Bend", -1.552f, -1.953f, Pine, false),
            ("Stream Bank", -1.114f, -2.751f, Pine, false),
            ("Timber Crossing", -0.64f, -1.983f, Pine, false),
            ("Supply Shelter", -3.919f, 0.279f, Gold, true),
            ("Reed Bank", 2.487f, -2.845f, Pine, false),
            ("Washed Stakes", 3.184f, -2.29f, Pine, false),
            ("Wet Stone", 3.926f, -1.793f, Pine, false),
            ("Scaffold Approach", 4.181f, -0.927f, Pine, false),
            ("Eroded Track", -0.038f, -2.639f, Pine, false),
            ("Blackened Ground", -0.337f, 0.118f, Danger, false),
            ("Pitch Vats", 0.378f, 0.672f, Danger, false),
            ("Supply Chest", -3.256f, -0.331f, Gold, true),
            ("Sparks", 2.044f, -0.028f, Danger, false),
            ("Service Lane", 2.907f, 0.248f, Clay, false),
            ("Outer Scaffold", 3.734f, 0.627f, Clay, false),
            ("Ramp Landing", 6.467f, 0.394f, Clay, false),
            ("Entrance Ramp", 7.299f, 0.076f, Danger, false),
            ("Work Lane", -5.843f, 1.228f, Clay, false),
            ("Saw Pit", -5.338f, 0.473f, Clay, false),
            ("Hanging Ropes", 5.737f, 0.931f, Clay, false),
            ("Tool Shed", 5.944f, -0.328f, Clay, false),
            ("Timber Ruts", -4.553f, 0.919f, Clay, false),
            ("Covered Pitch", -1.041f, 0.687f, Danger, false),
            ("Overturned Cart", 1.194f, 0.284f, Danger, false),
            ("Shallows", 0.759f, -3.044f, Pine, false),
            ("Reeds", 0.841f, -2.15f, Pine, false),
            ("Broken Crossing", 1.695f, -2.404f, Pine, false),
            ("Stream Cache", 2.244f, -1.695f, Gold, true),
            ("Support Beams", 5.212f, 0.212f, Clay, false)
        };

        private static readonly (string Name, float X, float Y, Color Color, bool Labeled)[] AbrahamSpaces =
        {
            ("Abraham’s Camp", -7.866f, 0.379f, Gold, true),
            ("Forked Ravine", -3.637f, 0.048f, Gold, true),
            ("Grazing Trail", -3.681f, 0.989f, Pine, false),
            ("Guarded Ravine", -3.709f, -0.85f, Danger, false),
            ("Abandoned Waystation", 3.549f, -0.1f, Gold, true),
            ("Dry Basin", 7.787f, 1.68f, Danger, true),
            ("Tether Gate", -6.893f, -0.113f, Danger, false),
            ("Acacia Bend", -2.81f, 0.832f, Pine, false),
            ("Dry Wadi", -2.991f, 1.701f, Danger, false),
            ("Shale Shelf", -2.211f, 2.142f, Stone, false),
            ("Caravan Rest", 1.259f, 2.368f, Gold, true),
            ("Acacia Shade", 2.614f, 1.753f, Pine, false),
            ("Rocky Pasture", 2.829f, 0.909f, Danger, false),
            ("Worn Hooves", 3.481f, 1.516f, Stone, false),
            ("Ravine Exit", 3.901f, 0.723f, Pine, false),
            ("Washout", -2.82f, -0.952f, Clay, false),
            ("Thorn Run", -1.952f, -1.209f, Stone, false),
            ("Narrow Pass", -1.357f, -1.873f, Danger, false),
            ("Supply Chest", 2.113f, 2.517f, Gold, true),
            ("Dry Fall", -0.3f, -1.628f, Danger, false),
            ("Limestone Cut", 0.595f, -1.63f, Clay, false),
            ("Guard Post", 1.408f, -1.247f, Danger, false),
            ("Dust Track", 6.819f, -0.767f, Stone, false),
            ("Watering Track", 7.524f, 0.012f, Stone, false),
            ("Sheep Track", -5.587f, 1.096f, Pine, false),
            ("Loose Stones", -5.304f, 0.229f, Stone, false),
            ("Rope Debris", 5.058f, -0.656f, Clay, false),
            ("Lone Tree", 5.86f, -1.42f, Pine, false),
            ("Ridge Foot", 4.973f, -1.543f, Danger, false),
            ("Blind Turn", -2.604f, -1.82f, Danger, false),
            ("Overturned Cart", -4.664f, -0.376f, Gold, true),
            ("Goatherd View", -2f, 1.277f, Pine, false),
            ("Windbreak", -1.362f, 1.867f, Danger, false),
            ("Wadi Crossing", -0.432f, 1.741f, Stone, false),
            ("Water Jar Cache", 1.937f, 1.165f, Gold, true),
            ("Broken Gate", 4.178f, -0.743f, Danger, false),
            ("Camp Lookout", -7.057f, 0.77f, Clay, false),
            ("Grazing Grounds", -6.211f, 0.436f, Pine, false),
            ("Rutted Track", -4.433f, 0.475f, Clay, false),
            ("False Directions", -0.789f, 2.585f, Danger, true),
            ("Clouded Spring", 0.231f, 1.179f, Danger, false),
            ("High Track", 0.397f, 2.048f, Pine, false),
            ("Well Crossing", 1.1f, 1.461f, Gold, false),
            ("Empty Tent", 2.329f, -0.826f, Danger, false),
            ("False Sighting", -0.671f, -2.441f, Danger, true),
            ("Limestone Gate", 5.961f, -0.532f, Danger, false),
            ("Fallen Lintel", 6.635f, 0.11f, Danger, false),
            ("Basin Rim", 7.362f, 0.889f, Danger, false),
        };

        private static readonly (string Name, float X, float Y, Color Color, bool Labeled)[] JacobSpaces =
        {
            ("Traveling Camp", -8.05f, 2.2f, Gold, true),
            ("Messenger Track", -8.05f, 1.024f, Gold, true),
            ("Riverside Pasture", -7.653f, -0.642f, Gold, true),
            ("Guarded Ravine", -7.326f, 0.482f, Gold, true),
            ("River Bluffs", 4.129f, -0.234f, Gold, true),
            ("Rocky Ford", 4.118f, 2.898f, Gold, true),
            ("Warrior", -3.112f, 1.456f, TrailCenter, false),
            ("Fern Bend", -6.831f, -1.03f, TrailCenter, false),
            ("Creek Bank", -5.184f, -1.102f, TrailCenter, false),
            ("Creek Bridge", -1.981f, -1.181f, TrailCenter, false),
            ("Night Camp", -4.324f, -0.864f, Gold, true),
            ("Pine Grove", -3.627f, -1.424f, TrailCenter, false),
            ("Deer Trail", 5.25f, -0.07f, TrailCenter, false),
            ("Moss Rock", 7.45f, 0.8f, TrailCenter, false),
            ("High Trail", 7.45f, -0.16f, TrailCenter, false),
            ("Dry Creek", -6.081f, 0.499f, TrailCenter, false),
            ("Bramble Pass", -4.74f, 0.752f, TrailCenter, false),
            ("Ravine", -3.376f, 0.602f, TrailCenter, false),
            ("Abandoned Baggage", 5.96f, 3.06f, Gold, true),
            ("Hollow Log", 0.734f, 0.276f, TrailCenter, false),
            ("Fox Trail", 2.077f, 0.301f, TrailCenter, false),
            ("Ravine End", 3.368f, 0.436f, TrailCenter, false),
            ("Ridge Path", 4.152f, 1.992f, TrailCenter, false),
            ("Standing Stone", 5.07f, 1.97f, TrailCenter, false),
            ("Work Lane", -3.964f, 2.359f, TrailCenter, false),
            ("Saw Pit", -6.442f, 1.338f, TrailCenter, false),
            ("Rope Stacks", -2.197f, 2.203f, TrailCenter, false),
            ("Tool Shed", 6.88f, 3.11f, TrailCenter, false),
            ("Timber Ruts", -1.351f, 1.52f, TrailCenter, false),
            ("Pitch Cover", 7.8f, 3.014f, TrailCenter, false),
            ("Burnt Cart", -3.971f, 1.285f, TrailCenter, false),
            ("Shallows", 0.357f, -1.072f, TrailCenter, false),
            ("Reeds", -2.759f, -1.621f, TrailCenter, false),
            ("Broken Crossing", 2.793f, -1.263f, TrailCenter, false),
            ("Stream Cache", 1.149f, -0.645f, TrailCenter, false),
            ("Support Beams", 6.35f, 0.814f, TrailCenter, false),
            ("Camp Watch", -7.268f, 2.648f, TrailCenter, false),
            ("Tether Lines", -5.58f, 2.124f, TrailCenter, false),
            ("Split Stone", -4.783f, 1.7f, TrailCenter, false),
            ("First Lie", -5.529f, 1.231f, TrailCenter, false),
            ("Wadi Shelf", 4.15f, 0.99f, TrailCenter, false),
            ("Goat Track", 6.35f, -0.094f, TrailCenter, false),
            ("Stone Cistern", 1.896f, -1.118f, TrailCenter, false),
            ("Travelers Tent", -1.336f, 2.426f, TrailCenter, false),
            ("Second Lie", -0.624f, 0.366f, TrailCenter, false),
            ("Limestone Gate", 5.25f, 0.86f, TrailCenter, false),
            ("Fallen Lintel", 5.99f, 1.83f, TrailCenter, false),
            ("Basin Rim", 7.83f, 1.846f, TrailCenter, false),
            ("Wrestle the Angel", -0.496f, -0.808f, Gold, true),
            ("Camp Lantern", -6.484f, 2.244f, TrailCenter, false),
            ("Gift Droves", -4.843f, 2.6f, TrailCenter, false),
            ("Night Watch", -3.093f, 2.37f, TrailCenter, false),
            ("Messenger Post", -2.213f, 1.294f, TrailCenter, false),
            ("Torch Rise", -7.308f, 1.547f, TrailCenter, false),
            ("Sheep Track", -5.991f, -0.711f, TrailCenter, false),
            ("Moon Pool", -1.128f, -1.447f, TrailCenter, false),
            ("River Ford", 3.677f, -1.363f, TrailCenter, false),
            ("Ravine Watch", -1.989f, 0.433f, TrailCenter, false),
            ("False Standard", 6.91f, 1.77f, TrailCenter, false),
            ("Ford Guard", 5.04f, 2.93f, TrailCenter, false),
        };

        private static (string Name, float X, float Y, Color Color, bool Labeled)[] JosephLayout()
        {
            var result = new (string, float, float, Color, bool)[BoardRun.SpaceCount(BoardChapter.Joseph)];
            Put(BoardSpace.Start, "Southern Caravan Road", 0.091722f, 0.801235f, true);
            Put(BoardSpace.CampWatch, "Roadside Shelter", 0.140778f, 0.785333f, true);
            Put(BoardSpace.Warrior, "Caravan Track", 0.153222f, 0.699901f);
            Put(BoardSpace.TetherLines, "Water Jars", 0.202722f, 0.707704f);
            Put(BoardSpace.WorkLane, "Village Well", 0.212056f, 0.620395f, true);
            Put(BoardSpace.SawPit, "Famine Market", 0.260944f, 0.642519f, true);
            Put(BoardSpace.BurntCart, "Empty Grain Cart", 0.303944f, 0.599753f);
            Put(BoardSpace.SplitStone, "Stone Terrace", 0.354333f, 0.589679f);
            Put(BoardSpace.Fork, "The Divided Road", 0.402889f, 0.575852f, true);
            Put(BoardSpace.UpperRoute, "Exposed Fields", 0.435389f, 0.507506f);
            Put(BoardSpace.FernBend, "Field Gate", 0.481667f, 0.477679f);
            Put(BoardSpace.CreekBank, "Withered Furrows", 0.446222f, 0.416444f);
            Put(BoardSpace.CreekBridge, "Cut Stubble", 0.396111f, 0.406074f);
            Put(BoardSpace.Shallows, "Field Boundary", 0.409889f, 0.320642f);
            Put(BoardSpace.Reeds, "Grazing Track", 0.458944f, 0.303654f);
            Put(BoardSpace.WadiShelf, "Thirsty Pasture", 0.489667f, 0.373481f);
            Put(BoardSpace.GoatTrack, "Animal Pens", 0.528056f, 0.316790f);
            Put(BoardSpace.StoneCistern, "Shade Wall", 0.554333f, 0.243210f);
            Put(BoardSpace.Inn, "Shepherds’ Rest", 0.582889f, 0.315901f, true);
            Put(BoardSpace.PineGrove, "Dry Watercourse", 0.582389f, 0.404000f);
            Put(BoardSpace.DeerTrail, "Terrace Path", 0.631556f, 0.400049f);
            Put(BoardSpace.MossRock, "Bare Stones", 0.680333f, 0.389284f);
            Put(BoardSpace.HighTrail, "Field Road", 0.697333f, 0.472049f);
            Put(BoardSpace.LowerRoute, "Rocky Ravine", 0.437111f, 0.641136f);
            Put(BoardSpace.DryCreek, "Dry Creek", 0.388944f, 0.665531f);
            Put(BoardSpace.PitchCover, "Limestone Cut", 0.352611f, 0.725778f);
            Put(BoardSpace.BramblePass, "Tangled Brush", 0.378056f, 0.801235f);
            Put(BoardSpace.Ravine, "Ravine Shelf", 0.427389f, 0.801235f);
            Put(BoardSpace.SecondLie, "Abandoned Blanket", 0.477000f, 0.801235f);
            Put(BoardSpace.HollowLog, "Loose Stones", 0.477444f, 0.714222f);
            Put(BoardSpace.FoxTrail, "Donkey Track", 0.526222f, 0.695457f);
            Put(BoardSpace.RavineEnd, "Shallow Pool", 0.535444f, 0.782173f);
            Put(BoardSpace.Treasure, "Hidden Provisions", 0.583889f, 0.801235f, true);
            Put(BoardSpace.TravelersTent, "False Messengers’ Shelter", 0.607056f, 0.723605f);
            Put(BoardSpace.StreamCache, "Cache by the Water", 0.656722f, 0.723210f);
            Put(BoardSpace.BrokenCrossing, "Broken Crossing", 0.650611f, 0.635309f);
            Put(BoardSpace.FirstLie, "Ravine Exit", 0.699722f, 0.621284f);
            Put(BoardSpace.Rejoin, "Household Road", 0.725778f, 0.545926f, true);
            Put(BoardSpace.SupportBeams, "Stone Shoulder", 0.774111f, 0.524198f);
            Put(BoardSpace.RopeStacks, "Caravan Turn", 0.746167f, 0.450815f);
            Put(BoardSpace.TimberRuts, "Wheel Ruts", 0.771833f, 0.374568f);
            Put(BoardSpace.ToolShed, "Limestone Shoulder", 0.808222f, 0.434617f);
            Put(BoardSpace.LimestoneGate, "Low Boundary Wall", 0.851778f, 0.476790f);
            Put(BoardSpace.RidgePath, "The Last Ridge", 0.877722f, 0.401037f, true);
            Put(BoardSpace.FallenLintel, "Ridge Watch", 0.920000f, 0.354716f);
            Put(BoardSpace.StandingStone, "Outer Trough", 0.881167f, 0.300000f);
            Put(BoardSpace.BasinRim, "Tents Approach", 0.837944f, 0.346321f);
            Put(BoardSpace.Boss, "Israel’s Outer Encampment", 0.836667f, 0.257037f, true);
            return result;

            void Put(BoardSpace space, string name, float x, float y, bool landmark = false) =>
                result[(int)space] = (name, (x - .5f) * 18f, (.5f - y) * 10.125f, landmark ? Gold : TrailCenter, landmark);
        }

        private static (string Name, float X, float Y, Color Color, bool Labeled)[] MosesLayout()
        {
            var result = new (string, float, float, Color, bool)[BoardRun.SpaceCount(BoardChapter.Moses)];
            Set(BoardSpace.Start, "Departure Road", 0.045f, 0.36f);
            Set(BoardSpace.CampWatch, "Caravan Road 2", 0.082f, 0.4f);
            Set(BoardSpace.Warrior, "Caravan Road 3", 0.123f, 0.43f);
            Set(BoardSpace.TetherLines, "Caravan Road 4", 0.163f, 0.444f);
            Set(BoardSpace.BurntCart, "Caravan Road 5", 0.204f, 0.449f);
            Set(BoardSpace.SplitStone, "Caravan Road 6", 0.245f, 0.458f);
            Set(BoardSpace.Fork, "The Divided Road", 0.285f, 0.47f);
            Set(BoardSpace.UpperRoute, "Rocky Ridge", 0.3f, 0.389f);
            Set(BoardSpace.FernBend, "Ridge Trail 2", 0.275f, 0.312f);
            Set(BoardSpace.CreekBank, "Reed Bend", 0.375f, 0.56f);
            Set(BoardSpace.CreekBridge, "Ridge Trail 4", 0.188f, 0.283f);
            Set(BoardSpace.Shallows, "Ridge Trail 5", 0.145f, 0.277f);
            Set(BoardSpace.Reeds, "Ridge Trail 6", 0.103f, 0.261f);
            Set(BoardSpace.WadiShelf, "Ridge Trail 7", 0.064f, 0.235f);
            Set(BoardSpace.GoatTrack, "Ridge Trail 8", 0.088f, 0.17f);
            Set(BoardSpace.StoneCistern, "Ridge Trail 9", 0.136f, 0.174f);
            Set(BoardSpace.Inn, "Caravan Shelter", 0.181f, 0.194f);
            Set(BoardSpace.PineGrove, "Ridge Trail 11", 0.227f, 0.204f);
            Set(BoardSpace.DeerTrail, "Ridge Trail 12", 0.274f, 0.218f);
            Set(BoardSpace.MossRock, "Ridge Trail 13", 0.321f, 0.237f);
            Set(BoardSpace.HighTrail, "Ridge Trail 14", 0.363f, 0.29f);
            Set(BoardSpace.LowerRoute, "Reed Road", 0.268f, 0.548f);
            Set(BoardSpace.DryCreek, "Reed Trail 2", 0.225f, 0.563f);
            Set(BoardSpace.PitchCover, "Reed Trail 3", 0.179f, 0.559f);
            Set(BoardSpace.BramblePass, "Reed Trail 4", 0.135f, 0.55f);
            Set(BoardSpace.Ravine, "Reed Trail 5", 0.09f, 0.545f);
            Set(BoardSpace.SecondLie, "Reed Trail 6", 0.061f, 0.61f);
            Set(BoardSpace.HollowLog, "Reed Trail 7", 0.086f, 0.679f);
            Set(BoardSpace.FoxTrail, "Reed Trail 8", 0.132f, 0.688f);
            Set(BoardSpace.RavineEnd, "Reed Trail 9", 0.182f, 0.696f);
            Set(BoardSpace.Treasure, "Reed Cache", 0.232f, 0.703f);
            Set(BoardSpace.TravelersTent, "Reed Trail 11", 0.281f, 0.702f);
            Set(BoardSpace.StreamCache, "Reed Trail 12", 0.327f, 0.668f);
            Set(BoardSpace.BrokenCrossing, "Reed Trail 13", 0.364f, 0.596f);
            Set(BoardSpace.FirstLie, "Reed Trail 14", 0.381f, 0.518f);
            Set(BoardSpace.Rejoin, "Camp Approach", 0.392f, 0.403f);
            Set(BoardSpace.SupportBeams, "Caravan Road 2", 0.43f, 0.379f);
            Set(BoardSpace.RopeStacks, "Caravan Road 3", 0.472f, 0.368f);
            Set(BoardSpace.TimberRuts, "Caravan Road 4", 0.511f, 0.367f);
            Set(BoardSpace.ToolShed, "Last Camp", 0.548f, 0.369f);
            Set(BoardSpace.LimestoneGate, "Red Sea Shore", 0.589f, 0.366f);
            Set(BoardSpace.WorkLane, "Crossing 1", 0.63f, 0.36f);
            Set(BoardSpace.SawPit, "Crossing 2", 0.674f, 0.343f);
            Set(BoardSpace.RidgePath, "Crossing 3", 0.719f, 0.326f);
            Set(BoardSpace.FallenLintel, "Crossing 4", 0.764f, 0.309f);
            Set(BoardSpace.StandingStone, "Crossing 5", 0.809f, 0.293f);
            Set(BoardSpace.BasinRim, "Crossing 6", 0.853f, 0.277f);
            Set(BoardSpace.Boss, "Wilderness Shore", 0.918f, 0.254f);
            return result;
            void Set(BoardSpace id, string name, float x, float y) =>
                result[(int)id] = (name, (x - .5f) * 18f, (.5f - y) * 10.125f, Color.white, false);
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

            if (chapter == BoardChapter.Genesis) root.Find("Illustrated Board Terrain").localScale *= 3f;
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
                float size = labeled ? (isAbraham || isJoseph ? 0.37f : 0.52f) :
                    isAbraham || isJoseph ? 0.22f : isNoah ? 0.25f : 0.31f;
                var edge = PlaceSprite(spaceName + " Edge", root, sprite, position,
                    Vector2.one * (size + 0.09f), TrailEdge, 1);
                markers[i] = PlaceSprite(spaceName, root, sprite, position, Vector2.one * size, color, 2);
                if (labeled && !isJacob && !isJoseph)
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
            if (chapter == BoardChapter.Jacob)
            {
                AddLabel("Jacob | The False Charge", root, square, font, labelMaterial, new Vector2(-5.20f, 3.95f), 3.8f);
                return;
            }
            if (chapter == BoardChapter.Abraham)
            {
                AddLabel("Abraham · The Promised Son", root, square, font, labelMaterial, new Vector2(-5.45f, 3.97f), 3.8f);
                return;
            }
            if (chapter == BoardChapter.Noah)
            {
                AddLabel("Noah’s Valley", root, square, font, labelMaterial, new Vector2(-6.18f, 4.03f), 4.2f);
                AddLabel("Timber Yard", root, square, font, labelMaterial, new Vector2(-5.96f, 2.35f), 3.1f);
                AddLabel("Pitch Store", root, square, font, labelMaterial, new Vector2(0.05f, 1.23f), 2.85f);
                AddLabel("Stream Path", root, square, font, labelMaterial, new Vector2(0.07f, -1.48f), 2.85f);
                return;
            }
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
