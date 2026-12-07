using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace InvisibleWars.Editor
{
    public static class BoardPrototypeGenerator
    {
        private const string TemplatePath = "Assets/Scenes/BoardPrototype.unity";
        private const string ScenePath = "Assets/Scenes/GeneratedBoardPrototype.unity";
        private const string SpritePath = "Assets/Scenes/BoardPlaceholder.png";
        private const string FontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
        private const string QuestionBankPath = "Assets/Content/Questions/Genesis Prototype Questions.asset";

        private static readonly (string Name, Vector2 Position, Color Color)[] Spaces =
        {
            ("Start", new Vector2(-4f, 0f), new Color32(71, 131, 100, 255)),
            ("Fork", new Vector2(-2f, 0f), new Color32(105, 122, 152, 255)),
            ("Upper Route", new Vector2(0f, 1.25f), new Color32(83, 125, 157, 255)),
            ("Lower Route", new Vector2(0f, -1.25f), new Color32(83, 125, 157, 255)),
            ("Rejoin", new Vector2(2f, 0f), new Color32(105, 122, 152, 255)),
            ("Boss", new Vector2(4f, 0f), new Color32(158, 79, 83, 255)),
        };

        [MenuItem("Invisible Wars/Generate Prototype Board")]
        public static void Generate()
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

            var questionBank = AssetDatabase.LoadAssetAtPath<BibleQuestionBank>(QuestionBankPath);
            if (questionBank == null)
                throw new InvalidOperationException("The prototype Bible question bank is missing.");

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            {
                var existingScene = EditorSceneManager.OpenScene(ScenePath);
                var existingBoard = Array.Find(existingScene.GetRootGameObjects(), item => item.name == "Practice Board");
                if (existingBoard == null)
                    throw new InvalidOperationException("The generated scene has no Practice Board object.");

                ConfigureBoard(existingScene, existingBoard.transform, font, questionBank);
                return;
            }

            var sprite = LoadSquareSprite();
            var scene = EditorSceneManager.OpenScene(TemplatePath);
            var root = new GameObject("Practice Board").transform;

            int routes = 0;
            for (int from = 0; from < Spaces.Length; from++)
            {
                foreach (BoardSpace destination in BoardRun.Exits((BoardSpace)from))
                {
                    var to = (int)destination;
                    var start = Spaces[from].Position;
                    var end = Spaces[to].Position;
                    var direction = end - start;
                    var line = PlaceSprite($"{Spaces[from].Name} to {Spaces[to].Name}", root, sprite,
                        (start + end) / 2f, new Vector2(direction.magnitude, 0.08f), new Color32(171, 183, 197, 255), 0);
                    line.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
                    routes++;
                }
            }

            foreach (var (spaceName, position, color) in Spaces)
            {
                PlaceSprite(spaceName, root, sprite, position, Vector2.one, color, 1);
                AddLabel(spaceName, root, font, position + new Vector2(0f, -0.74f));
            }

            var hero = PlaceSprite("Hero", root, sprite, Spaces[0].Position, new Vector2(0.42f, 0.42f),
                new Color32(247, 208, 108, 255), 2);
            hero.localRotation = Quaternion.Euler(0f, 0f, 45f);

            ConfigureBoard(scene, root, font, questionBank);

            Debug.Log($"Generated {ScenePath} with {Spaces.Length} spaces and {routes} connections.");
        }

        private static void ConfigureBoard(Scene scene, Transform board, TMP_FontAsset font, BibleQuestionBank questionBank)
        {
            bool added = !board.TryGetComponent<BoardPrototypeController>(out var controller);
            if (added)
            {
                var spaces = Array.ConvertAll(Spaces, space => board.Find(space.Name));
                var hero = board.Find("Hero");
                if (hero == null || Array.Exists(spaces, space => space == null))
                    throw new InvalidOperationException("The practice board is missing a space or the hero marker.");

                controller = board.gameObject.AddComponent<BoardPrototypeController>();
                controller.Configure(hero, spaces, font);
            }

            var serializedController = new SerializedObject(controller);
            var bankField = serializedController.FindProperty("questionBank");
            if (bankField.objectReferenceValue != questionBank)
            {
                bankField.objectReferenceValue = questionBank;
                serializedController.ApplyModifiedPropertiesWithoutUndo();
            }
            else if (!added)
            {
                return;
            }

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new IOException($"Unity could not save {ScenePath}.");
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

        private static void AddLabel(string spaceName, Transform root, TMP_FontAsset font, Vector2 position)
        {
            var label = new GameObject($"{spaceName} Label").AddComponent<TextMeshPro>();
            label.transform.SetParent(root, false);
            label.transform.localPosition = position;
            label.rectTransform.sizeDelta = new Vector2(2.4f, 0.45f);
            label.font = font;
            label.fontSize = 2.8f;
            label.alignment = TextAlignmentOptions.Center;
            label.color = new Color32(242, 239, 226, 255);
            label.text = spaceName;
            label.sortingOrder = 3;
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
