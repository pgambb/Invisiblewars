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
            ("Start", -7.15f, 0.40f, Gold, true),
            ("Fork", -4.55f, 0.40f, Gold, true),
            ("Pine Trail", -3.85f, 1.45f, Pine, false),
            ("Ravine Trail", -3.75f, -0.65f, Clay, false),
            ("Rejoin", 4.6f, 0.48f, Stone, false),
            ("Fallen Angel", 7.15f, 2.2f, Danger, true),
            ("Warrior", -5.85f, 0.50f, Danger, true),
            ("Fern Bend", -3.48f, 1.71f, Pine, false),
            ("Creek Bank", -2.91f, 1.58f, Pine, false),
            ("Creek Ford", -2.38f, 1.51f, Pine, false),
            ("Inn", -1.35f, 1.58f, Gold, true),
            ("Pine Grove", -0.16f, 1.85f, Pine, false),
            ("Deer Trail", 1.13f, 1.96f, Pine, false),
            ("Moss Rock", 2.42f, 1.77f, Pine, false),
            ("High Trail", 3.60f, 1.38f, Pine, false),
            ("Dry Creek", -2.65f, -1.37f, Clay, false),
            ("Bramble Pass", -1.55f, -1.48f, Clay, false),
            ("Ravine", -0.45f, -1.12f, Clay, false),
            ("Treasure", 0.65f, -1.66f, Gold, true),
            ("Hollow Log", 1.75f, -1.48f, Clay, false),
            ("Fox Trail", 2.85f, -1.10f, Clay, false),
            ("Ravine End", 3.85f, -0.70f, Clay, false),
            ("Ridge Path", 5.55f, 0.62f, Stone, false),
            ("Standing Stone", 6.45f, 1.27f, Stone, false),
        };

        private static readonly (string Name, float X, float Y, Color Color, bool Labeled)[] NoahSpaces =
        {
            ("Valley Approach", -7.38f, 1.53f, Gold, true),
            ("Worksite Fork", -2.48f, -0.42f, Gold, true),
            ("Stream Path", -2.05f, -1.39f, Pine, false),
            ("Pitch Store", -1.87f, 0.42f, Danger, false),
            ("Scaffold Walk", 4.66f, 0.06f, Gold, true),
            ("Ark Forecourt", 7.59f, 0.76f, Danger, true),
            ("Timber Yard", -6.55f, 0.78f, Danger, false),
            ("Willow Bend", -1.60f, -1.90f, Pine, false),
            ("Stream Bank", -1.07f, -2.55f, Pine, false),
            ("Timber Crossing", -0.54f, -2.34f, Pine, false),
            ("Supply Shelter", -3.88f, 0.25f, Gold, true),
            ("Reed Bank", 2.66f, -2.65f, Pine, false),
            ("Washed Stakes", 3.18f, -2.32f, Pine, false),
            ("Wet Stone", 3.73f, -1.84f, Pine, false),
            ("Scaffold Approach", 4.15f, -1.03f, Pine, false),
            ("Eroded Track", -0.02f, -2.53f, Pine, false),
            ("Blackened Ground", -0.32f, 0.22f, Danger, false),
            ("Pitch Vats", 0.38f, 0.58f, Danger, false),
            ("Supply Chest", -3.25f, -0.23f, Gold, true),
            ("Sparks", 2.02f, 0.02f, Danger, false),
            ("Service Lane", 2.85f, 0.23f, Clay, false),
            ("Outer Scaffold", 3.74f, 0.62f, Clay, false),
            ("Ramp Landing", 6.55f, 0.08f, Clay, false),
            ("Entrance Ramp", 7.07f, 0.33f, Danger, false),
            ("Work Lane", -5.88f, 1.16f, Clay, false),
            ("Saw Pit", -5.26f, 0.56f, Clay, false),
            ("Hanging Ropes", 5.57f, 0.76f, Clay, false),
            ("Tool Shed", 6.12f, -0.20f, Clay, false),
            ("Timber Ruts", -4.57f, 0.78f, Clay, false),
            ("Covered Pitch", -1.02f, 0.63f, Danger, false),
            ("Overturned Cart", 1.20f, 0.29f, Danger, false),
            ("Shallows", 0.55f, -2.74f, Pine, false),
            ("Reeds", 1.10f, -2.42f, Pine, false),
            ("Broken Crossing", 1.61f, -2.19f, Pine, false),
            ("Stream Cache", 2.11f, -1.84f, Gold, true),
            ("Support Beams", 5.10f, 0.37f, Clay, false)
        };

        private static readonly (string Name, float X, float Y, Color Color, bool Labeled)[] AbrahamSpaces =
        {
            ("Abraham’s Camp", -7.72f, 0.45f, Gold, true),
            ("Forked Ravine", -3.78f, 0.00f, Gold, true),
            ("Grazing Trail", -3.54f, 0.84f, Pine, false),
            ("Guarded Ravine", -3.43f, -0.76f, Danger, false),
            ("Abandoned Waystation", 3.98f, 0.08f, Gold, true),
            ("Dry Basin", 7.70f, 1.50f, Danger, true),
            ("Tether Gate", -6.68f, 0.17f, Danger, false),
            ("Acacia Bend", -3.13f, 1.20f, Pine, false),
            ("Dry Wadi", -2.70f, 1.53f, Danger, false),
            ("Shale Shelf", -2.28f, 1.82f, Stone, false),
            ("Caravan Rest", 1.33f, 2.31f, Gold, true),
            ("Acacia Shade", 2.42f, 1.51f, Pine, false),
            ("Rocky Pasture", 2.89f, 1.37f, Danger, false),
            ("Worn Hooves", 3.36f, 1.20f, Stone, false),
            ("Ravine Exit", 3.71f, 0.73f, Pine, false),
            ("Washout", -3.00f, -1.14f, Clay, false),
            ("Thorn Run", -1.93f, -1.61f, Stone, false),
            ("Narrow Pass", -1.38f, -1.81f, Danger, false),
            ("Supply Chest", 1.95f, 2.40f, Gold, true),
            ("Dry Fall", -0.16f, -1.85f, Danger, false),
            ("Limestone Cut", 0.51f, -1.56f, Clay, false),
            ("Guard Post", 1.25f, -1.32f, Danger, false),
            ("Dust Track", 6.53f, -0.51f, Stone, false),
            ("Watering Track", 7.24f, 0.32f, Stone, false),
            ("Sheep Track", -5.72f, 0.67f, Pine, false),
            ("Loose Stones", -5.23f, 0.31f, Stone, false),
            ("Rope Debris", 4.79f, -0.96f, Clay, false),
            ("Lone Tree", 5.67f, -1.18f, Pine, false),
            ("Ridge Foot", 5.22f, -1.23f, Danger, false),
            ("Blind Turn", -2.48f, -1.45f, Danger, false),
            ("Overturned Cart", -4.76f, 0.04f, Gold, true),
            ("Goatherd View", -1.82f, 1.63f, Pine, false),
            ("Windbreak", -1.35f, 1.87f, Danger, false),
            ("Wadi Crossing", -0.31f, 1.88f, Stone, false),
            ("Water Jar Cache", 1.93f, 1.17f, Gold, true),
            ("Broken Gate", 4.36f, -0.57f, Danger, false),
            ("Camp Lookout", -7.18f, 0.60f, Clay, false),
            ("Grazing Grounds", -6.18f, 0.45f, Pine, false),
            ("Rutted Track", -4.27f, 0.23f, Clay, false),
            ("False Directions", -0.85f, 2.13f, Danger, true),
            ("Clouded Spring", 0.14f, 1.62f, Danger, false),
            ("High Track", 0.58f, 1.79f, Pine, false),
            ("Well Crossing", 1.03f, 1.48f, Gold, false),
            ("Empty Tent", 2.12f, -0.95f, Danger, false),
            ("False Sighting", -0.78f, -2.03f, Danger, true),
            ("Limestone Gate", 6.10f, -0.88f, Danger, false),
            ("Fallen Lintel", 6.92f, -0.11f, Danger, false),
            ("Basin Rim", 7.49f, 0.79f, Danger, false),
        };

        private static readonly (string Name, float X, float Y, Color Color, bool Labeled)[] JacobSpaces =
        {
            ("Traveling Camp", -8.05f, 2.30f, Gold, true),
            ("Messenger Track", -8.05f, 1.52f, Gold, true),
            ("Riverside Pasture", -7.50f, -1.15f, Gold, true),
            ("Guarded Ravine", -7.50f, 0.53f, Gold, true),
            ("River Bluffs", 4.15f, -0.18f, Gold, true),
            ("Rocky Ford", 4.12f, 2.84f, Gold, true),
            ("Warrior", -3.13f, 1.27f, TrailCenter, false),
            ("Fern Bend", -6.71f, -0.96f, TrailCenter, false),
            ("Creek Bank", -5.14f, -0.93f, TrailCenter, false),
            ("Creek Bridge", -2.00f, -1.39f, TrailCenter, false),
            ("Night Camp", -4.36f, -1.11f, Gold, true),
            ("Pine Grove", -3.57f, -1.31f, TrailCenter, false),
            ("Deer Trail", 5.25f, -0.07f, TrailCenter, false),
            ("Moss Rock", 7.45f, 0.80f, TrailCenter, false),
            ("High Trail", 7.45f, -0.16f, TrailCenter, false),
            ("Dry Creek", -6.12f, 0.72f, TrailCenter, false),
            ("Bramble Pass", -4.75f, 0.81f, TrailCenter, false),
            ("Ravine", -3.38f, 0.75f, TrailCenter, false),
            ("Abandoned Baggage", 5.96f, 3.06f, Gold, true),
            ("Hollow Log", 0.75f, 0.26f, TrailCenter, false),
            ("Fox Trail", 2.12f, 0.29f, TrailCenter, false),
            ("Ravine End", 3.50f, 0.45f, TrailCenter, false),
            ("Ridge Path", 4.15f, 2.05f, TrailCenter, false),
            ("Standing Stone", 5.07f, 1.97f, TrailCenter, false),
            ("Work Lane", -3.95f, 2.44f, TrailCenter, false),
            ("Saw Pit", -6.41f, 1.27f, TrailCenter, false),
            ("Rope Stacks", -2.31f, 2.16f, TrailCenter, false),
            ("Tool Shed", 6.88f, 3.11f, TrailCenter, false),
            ("Timber Ruts", -1.49f, 1.54f, TrailCenter, false),
            ("Pitch Cover", 7.80f, 3.03f, TrailCenter, false),
            ("Burnt Cart", -3.95f, 1.45f, TrailCenter, false),
            ("Shallows", 0.36f, -0.89f, TrailCenter, false),
            ("Reeds", -2.79f, -1.42f, TrailCenter, false),
            ("Broken Crossing", 2.71f, -1.24f, TrailCenter, false),
            ("Stream Cache", 1.14f, -0.89f, TrailCenter, false),
            ("Support Beams", 6.35f, 0.78f, TrailCenter, false),
            ("Camp Watch", -7.23f, 2.44f, TrailCenter, false),
            ("Tether Lines", -5.59f, 2.16f, TrailCenter, false),
            ("Split Stone", -4.77f, 1.53f, TrailCenter, false),
            ("First Lie", -5.59f, 1.34f, TrailCenter, false),
            ("Wadi Shelf", 4.15f, 0.99f, TrailCenter, false),
            ("Goat Track", 6.35f, -0.06f, TrailCenter, false),
            ("Stone Cistern", 1.93f, -1.03f, TrailCenter, false),
            ("Travelers Tent", -1.49f, 2.33f, TrailCenter, false),
            ("Second Lie", -0.62f, 0.37f, TrailCenter, false),
            ("Limestone Gate", 5.25f, 0.86f, TrailCenter, false),
            ("Fallen Lintel", 5.99f, 1.83f, TrailCenter, false),
            ("Basin Rim", 7.83f, 1.83f, TrailCenter, false),
            ("Wrestle the Angel", -0.43f, -1.02f, Gold, true),
            ("Camp Lantern", -6.41f, 2.29f, TrailCenter, false),
            ("Gift Droves", -4.77f, 2.32f, TrailCenter, false),
            ("Night Watch", -3.13f, 2.28f, TrailCenter, false),
            ("Messenger Post", -2.31f, 1.36f, TrailCenter, false),
            ("Torch Rise", -7.23f, 1.46f, TrailCenter, false),
            ("Sheep Track", -5.93f, -0.87f, TrailCenter, false),
            ("Moon Pool", -1.21f, -1.23f, TrailCenter, false),
            ("River Ford", 3.50f, -1.40f, TrailCenter, false),
            ("Ravine Watch", -2.00f, 0.57f, TrailCenter, false),
            ("False Standard", 6.91f, 1.77f, TrailCenter, false),
            ("Ford Guard", 5.04f, 2.93f, TrailCenter, false),
        };

        [MenuItem("Invisible Wars/Generate Jacob Board")]
        public static void GenerateJacob() => Generate(BoardChapter.Jacob);

        [MenuItem("Invisible Wars/Generate Prototype Board")]
        public static void Generate() => Generate(BoardChapter.Genesis);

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

            bool isNoah = chapter == BoardChapter.Noah;
            bool isAbraham = chapter == BoardChapter.Abraham;
            bool isJacob = chapter == BoardChapter.Jacob;
            string outputScene = isJacob ? "Assets/Scenes/JacobNight.unity" : isAbraham ? AbrahamScenePath : isNoah ? NoahScenePath : ScenePath;
            var layout = isJacob ? JacobSpaces : isAbraham ? AbrahamSpaces : isNoah ? NoahSpaces : Spaces;
            var questionBank = Resources.Load<BibleQuestionBank>(
                isJacob ? "Jacob Questions" : isAbraham ? "Abraham Questions" : isNoah ? "Noah Questions" : BibleQuestionBank.PrototypeResourceName);
            if (questionBank == null)
                throw new InvalidOperationException("The prototype Bible question bank is missing.");

            var sprite = LoadSquareSprite();
            var terrain = LoadTerrainSprite(isJacob ? "Assets/Content/Resources/Story/JacobNight.png" : isAbraham ? AbrahamTerrainPath : isNoah ? NoahTerrainPath : TerrainPath);
            var labelMaterial = AssetDatabase.LoadAssetAtPath<Material>(LabelMaterialPath);
            var scene = EditorSceneManager.OpenScene(TemplatePath);
            var root = new GameObject(isJacob ? "Jacob Night Board" : isAbraham ? "Abraham Wilderness Board" : isNoah ? "Ark Valley Board" : "Wilderness Board").transform;
            var camera = Camera.main;
            camera.backgroundColor = isNoah ? new Color32(33, 27, 26, 255) : new Color32(22, 42, 36, 255);
            DrawTerrain(root, terrain, sprite, font, labelMaterial, chapter);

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
                float size = labeled ? (isAbraham ? 0.37f : 0.52f) : isAbraham ? 0.22f : isNoah ? 0.25f : 0.31f;
                var edge = PlaceSprite(spaceName + " Edge", root, sprite, position,
                    Vector2.one * (size + 0.09f), TrailEdge, 1);
                markers[i] = PlaceSprite(spaceName, root, sprite, position, Vector2.one * size, color, 2);
                if (labeled && !isJacob)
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
            AddLabel("Genesis Wilderness", root, square, font, labelMaterial, new Vector2(-5.92f, 4.03f), 4.2f);
            AddLabel("Family’s Fields", root, square, font, labelMaterial, new Vector2(-6.39f, 2.43f), 3.1f);
            AddLabel("Abel’s Grazing Grounds", root, square, font, labelMaterial, new Vector2(0.46f, 3.43f), 3.1f);
            AddLabel("Stream Crossing", root, square, font, labelMaterial, new Vector2(-2.83f, 0.82f), 2.85f);
            AddLabel("Thorn Country", root, square, font, labelMaterial, new Vector2(-1.65f, -2.43f), 3.1f);
            AddLabel("Wooded Foothills", root, square, font, labelMaterial, new Vector2(5.92f, 3.45f), 3.1f);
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
