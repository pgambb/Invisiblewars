using System;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace InvisibleWars.Editor
{
    public static class BattleUILayoutFixerQA
    {
        public static void Run()
        {
            var original = SceneManager.GetActiveScene();
            var scene = EditorSceneManager.NewPreviewScene();
            var root = new GameObject("Battle Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            SceneManager.MoveGameObjectToScene(root, scene);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            var frames = new RectTransform[3];
            var names = new[] { "Player HUD", "Action Menu", "Enemy/Turn HUD" };
            for (int i=0;i<3;i++)
            {
                frames[i] = new GameObject(names[i], typeof(RectTransform)).GetComponent<RectTransform>();
                frames[i].SetParent(root.transform,false);
                var text = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
                text.transform.SetParent(frames[i],false);
                text.text = "Long ability description and remaining status duration";
                text.font = TMP_Settings.defaultFontAsset;
            }
            void Check(bool ok,string label) { if (!ok) throw new Exception(label); }
            try
            {
                var originalScale = scaler.uiScaleMode;
                BattleUILayoutFixer.Run(canvas,true);
                Check(!frames[0].GetComponent<LayoutGroup>() && scaler.uiScaleMode == originalScale,"Dry run did not mutate");
                BattleUILayoutFixer.Run(canvas,false);
                Check(scaler.referenceResolution == new Vector2(1920,1080) && scaler.matchWidthOrHeight == .5f,"Canvas scaling");
                Check(frames[0].pivot == Vector2.zero && frames[1].pivot == Vector2.right && frames[2].pivot == new Vector2(.5f,1),"HUD anchors");
                foreach(var f in frames)
                {
                    Check(f.GetComponent<VerticalLayoutGroup>() && f.GetComponent<ContentSizeFitter>(),"Native layout components");
                    var t=f.GetComponentInChildren<TextMeshProUGUI>();
                    Check(t.margin.x>=8 && t.margin.y>=8 && t.fontSizeMin==16 && t.fontSizeMax==28 && t.enableAutoSizing,"Text constraints");
                }
                Undo.FlushUndoRecordObjects(); Undo.PerformUndo();
                Check(!frames[0].GetComponent<LayoutGroup>() && scaler.uiScaleMode == originalScale,"One-step undo restores components/properties");
                Undo.PerformRedo();
                Check(frames[0].GetComponent<VerticalLayoutGroup>(),"Redo restores layout");
                BattleUILayoutFixer.Run(canvas,false);
                Check(frames[0].GetComponents<VerticalLayoutGroup>().Length==1,"Repeated run adds no duplicate groups");
                Debug.Log("PASS BattleUILayoutFixer: dry-run, scaler, anchors, TMP bounds, native layout, undo/redo, repeat application. Synthetic edit-mode fixture; live campaign migration remains separate.");
                InvisibleWars.TabletopCombatQA.Run();
                NativeBattleLayoutQA.Run();
                AidPromptQA.Run();
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
                if(original.IsValid()) SceneManager.SetActiveScene(original);
            }
        }
    }
}
