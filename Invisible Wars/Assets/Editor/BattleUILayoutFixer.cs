using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace InvisibleWars.Editor
{
    public static class BattleUILayoutFixer
    {
        private static readonly string[][] Roles = {
            new[] { "Player HUD", "Hero Status" },
            new[] { "Action Menu", "Boss Battle Actions" },
            new[] { "Enemy/Turn HUD", "Enemy Status" }
        };
        private static readonly Vector2[] Anchors = { Vector2.zero, Vector2.right, new Vector2(.5f, 1) };

        [MenuItem("Tools/Fix Battle UI Layout")]
        public static void Apply() => FindAndRun(false);
        [MenuItem("Tools/Preview Battle UI Layout Changes")]
        public static void Preview() => FindAndRun(true);

        private static void FindAndRun(bool dryRun)
        {
            var scene = SceneManager.GetActiveScene();
            var candidates = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Canvas>(true))
                .Where(c => Roles.All(role => Find(c, role) != null)).ToArray();
            if (candidates.Length != 1)
            {
                Debug.LogWarning($"Battle UI: found {candidates.Length} complete battle canvases in {scene.name}. " +
                    "Expected one canvas containing Player HUD/Hero Status, Action Menu/Boss Battle Actions and Enemy/Turn HUD/Enemy Status. " +
                    "This project's Board Controls canvas is built at runtime with native layout. Preview it in Play mode; Apply is for an authored edit-mode battle canvas.");
                return;
            }
            if (Application.isPlaying && !dryRun)
            {
                Debug.LogWarning("Battle UI: use Preview in Play mode. Apply requires authored edit-mode UI; generated Play-mode objects are not persistent scene content.");
                return;
            }
            Run(candidates[0], dryRun);
        }
        private static RectTransform Find(Canvas canvas, string[] names)
        {
            var matches = canvas.GetComponentsInChildren<RectTransform>(true).Where(t => names.Contains(t.name)).ToArray();
            return matches.Length == 1 ? matches[0] : null;
        }
        private static string Path(Component c) => c.transform.parent == null ? c.name : Path(c.transform.parent) + "/" + c.name;

        public static void Run(Canvas canvas, bool dryRun)
        {
            if (!canvas) throw new ArgumentNullException(nameof(canvas));
            var frames = Roles.Select(role => Find(canvas, role)).ToArray();
            if (frames.Any(f => f == null)) throw new InvalidOperationException("Missing or ambiguous battle HUD roles; nothing changed.");
            int group = -1;
            if (!dryRun) { Undo.IncrementCurrentGroup(); group = Undo.GetCurrentGroup(); Undo.SetCurrentGroupName("Fix Battle UI Layout"); }
            T Ensure<T>(GameObject target) where T : Component
            {
                var existing = target.GetComponent<T>();
                if (!existing) Debug.Log($"{(dryRun ? "DRY RUN" : "APPLY")} {Path(target.transform)}: add {typeof(T).Name}");
                return existing ? existing : dryRun ? null : Undo.AddComponent<T>(target);
            }
            void Change(Component target, string description, Action action)
            {
                Debug.Log($"{(dryRun ? "DRY RUN" : "APPLY")} {Path(target)}: {description}");
                if (dryRun) return;
                Undo.RecordObject(target, "Fix Battle UI Layout"); action();
                EditorUtility.SetDirty(target);
                if (PrefabUtility.IsPartOfPrefabInstance(target)) PrefabUtility.RecordPrefabInstancePropertyModifications(target);
            }
            try
            {
                var scaler = Ensure<CanvasScaler>(canvas.gameObject);
                if (scaler) Change(scaler, $"scaler {scaler.uiScaleMode}, {scaler.referenceResolution}, match {scaler.matchWidthOrHeight} -> ScaleWithScreenSize, 1920x1080, MatchWidthOrHeight, .5", () => {
                    scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    scaler.referenceResolution = new Vector2(1920,1080);
                    scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                    scaler.matchWidthOrHeight = .5f;
                });
                else Debug.Log("DRY RUN: new CanvasScaler -> ScaleWithScreenSize, 1920x1080, MatchWidthOrHeight, .5");
                for (int i = 0; i < frames.Length; i++)
                {
                    var frame = frames[i]; var anchor = Anchors[i];
                    Change(frame, $"anchors {frame.anchorMin}/{frame.anchorMax}, pivot {frame.pivot} -> {anchor}; reset manual translation/scale; native preferred sizing", () => {
                        frame.anchorMin = frame.anchorMax = frame.pivot = anchor;
                        frame.anchoredPosition = Vector2.zero; frame.localScale = Vector3.one;
                    });
                    // Do not silently combine two competing layout controllers.
                    var existing = frame.GetComponent<LayoutGroup>();
                    if (existing && !(existing is VerticalLayoutGroup)) throw new InvalidOperationException("Conflicting layout group on " + Path(frame));
                    var layout = Ensure<VerticalLayoutGroup>(frame.gameObject);
                    if (layout) Change(layout, "vertical layout: padding 8, spacing 8, control child size; no forced expansion", () => {
                        layout.padding = new RectOffset(8,8,8,8); layout.spacing = 8;
                        layout.childControlWidth = layout.childControlHeight = true;
                        layout.childForceExpandWidth = layout.childForceExpandHeight = false;
                        layout.childAlignment = TextAnchor.UpperLeft;
                    });
                    var fit = Ensure<ContentSizeFitter>(frame.gameObject);
                    if (fit) Change(fit, "content fitter -> preferred width and height", () => {
                        fit.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                        fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
                    });
                    foreach (Transform child in frame)
                    {
                        if (child.GetComponent<BattleLayoutOwned>())
                        {
                            Debug.Log($"{(dryRun ? "DRY RUN" : "APPLY")} {Path(child)}: preserve native child layout constraints");
                            continue;
                        }
                        // Backgrounds and ornamental borders remain overlays, not rows.
                        bool content = child.GetComponent<TMP_Text>() || child.GetComponent<Selectable>() ||
                            child.name.Contains("Health") || child.name.Contains("Faith") || child.name.Contains("Fear");
                        var element = Ensure<LayoutElement>(child.gameObject);
                        if (element) Change(element, $"layout participation -> {content}; readable minimum row height", () => {
                            element.ignoreLayout = !content;
                            if (content) { element.minHeight = 48; element.preferredWidth = 360; element.flexibleWidth = 0; }
                        });
                    }
                }
                foreach (var text in canvas.GetComponentsInChildren<TextMeshProUGUI>(true))
                    Change(text, $"TMP margins {text.margin}, size {text.fontSizeMin}-{text.fontSizeMax} -> margins >=8, wrap, autosize 16-28", () => {
                        var m = text.margin;
                        text.margin = new Vector4(Mathf.Max(8,m.x),Mathf.Max(8,m.y),Mathf.Max(8,m.z),Mathf.Max(8,m.w));
                        text.textWrappingMode = TextWrappingModes.Normal;
                        text.enableAutoSizing = true; text.fontSizeMin = 16; text.fontSizeMax = 28;
                    });
                if (!dryRun) { Canvas.ForceUpdateCanvases(); EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene); }
            }
            catch
            {
                if (!dryRun) Undo.RevertAllDownToGroup(group);
                throw;
            }
            finally { if (!dryRun) Undo.CollapseUndoOperations(group); }
        }
    }
}
