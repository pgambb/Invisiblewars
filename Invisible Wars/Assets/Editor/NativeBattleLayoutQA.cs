using System;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace InvisibleWars.Editor
{
    public static class NativeBattleLayoutQA
    {
        public static void Run()
        {
            var scene = EditorSceneManager.NewPreviewScene();
            try
            {
                var root = new GameObject("Isolated battle layout", typeof(RectTransform), typeof(Canvas));
                SceneManager.MoveGameObjectToScene(root, scene);
                root.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
                var controller = root.AddComponent<BoardPrototypeController>();
                controller.enabled = false; // Do not start campaign, read preferences or access saves.
                var type = typeof(BoardPrototypeController);
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
                type.GetField("font", flags).SetValue(controller, TMP_Settings.defaultFontAsset);
                type.GetMethod("CreateBattlePanel", flags).Invoke(controller, new object[] { root.transform });
                var panel = (GameObject)type.GetField("battlePanel", flags).GetValue(controller);
                panel.SetActive(true);
                var banner = root.transform.Find("Boss Battle Status"); banner.gameObject.SetActive(true);
                var tiers = (Button[])type.GetField("difficultyButtons", flags).GetValue(controller);
                foreach (var button in panel.GetComponentsInChildren<Button>(true)) button.gameObject.SetActive(false);
                foreach (var tier in tiers)
                {
                    tier.gameObject.SetActive(true);
                    tier.GetComponentInChildren<TMP_Text>(true).text = "Very Hard\nTake 12 HP on correct\n3 Faith at impact";
                }
                ((RectTransform)type.GetField("combatBar", flags).GetValue(controller)).gameObject.SetActive(false);
                foreach (string field in new[] { "tabletopReaction", "tabletopDodge", "tabletopParry", "tabletopCounter", "tabletopClassReaction", "tabletopDiscernment", "tabletopDetails" })
                {
                    var go = new GameObject(field, typeof(RectTransform), typeof(Image), typeof(Button));
                    go.transform.SetParent(panel.transform,false);
                    var label = new GameObject("Label",typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
                    label.transform.SetParent(go.transform,false);
                    label.font = TMP_Settings.defaultFontAsset;
                    label.text = "Counterattack\nTake 12 HP to counter";
                    type.GetField(field,flags).SetValue(controller,go.GetComponent<Button>());
                }
                var pouch = (Button)type.GetField("pouchButton",flags).GetValue(controller);
                pouch.gameObject.SetActive(true);
                type.GetMethod("RefreshNativeBattleMenu",flags).Invoke(controller,null);
                var hero = (RectTransform)banner.Find("Hero Status");
                var enemy = (RectTransform)banner.Find("Enemy Status");
                foreach (var label in banner.GetComponentsInChildren<TMP_Text>(true)) label.text = "Champion of Faith | Level 15";
                var menu = (RectTransform)panel.transform;
                void Check(bool ok,string message) { if (!ok) throw new Exception(message); }
                foreach (var size in new[] { new Vector2(1920,1080), new Vector2(1663,1247), new Vector2(2217,935) })
                {
                    ((RectTransform)root.transform).sizeDelta = size;
                    for(int pass=0; pass<3; pass++)
                    {
                        Canvas.ForceUpdateCanvases();
                        LayoutRebuilder.ForceRebuildLayoutImmediate(menu);
                        LayoutRebuilder.ForceRebuildLayoutImmediate(hero);
                        LayoutRebuilder.ForceRebuildLayoutImmediate(enemy);
                    }
                    Rect Bounds(RectTransform r)
                    {
                        var corners=new Vector3[4]; r.GetWorldCorners(corners);
                        var a=root.transform.InverseTransformPoint(corners[0]);
                        var b=root.transform.InverseTransformPoint(corners[2]);
                        return Rect.MinMaxRect(a.x,a.y,b.x,b.y);
                    }
                    var screen=Bounds((RectTransform)root.transform);
                    foreach(var frame in new[]{menu,hero,enemy})
                    {
                        var b=Bounds(frame);
                        Check(b.xMin>=screen.xMin-1 && b.yMin>=screen.yMin-1 && b.xMax<=screen.xMax+1 && b.yMax<=screen.yMax+1,"Frame outside canvas: "+frame.name+" "+size+" "+b);
                    }
                    Check(!Bounds(hero).Overlaps(Bounds(menu)),"Hero HUD overlaps actions: "+size);
                    foreach (var row in new[]{menu.Find("Action and reaction row"),menu.Find("Question tiers")})
                    {
                        var buttons=row.GetComponentsInChildren<Button>().Where(b=>b.gameObject.activeInHierarchy).ToArray();
                        for(int i=0;i<buttons.Length;i++) for(int j=i+1;j<buttons.Length;j++)
                            Check(!Bounds((RectTransform)buttons[i].transform).Overlaps(Bounds((RectTransform)buttons[j].transform)),"Overlapping buttons");
                        foreach(var button in buttons)
                            foreach(var text in button.GetComponentsInChildren<TMP_Text>())
                            {
                                text.ForceMeshUpdate();
                                Check(text.fontSizeMin>=16 && text.margin.x>=8,"Unreadable text settings");
                                Check(!text.isTextOverflowing,"Text overflow: "+button.name+" "+text.text);
                            }
                    }
                }
                Check(menu.pivot==Vector2.right && hero.pivot==Vector2.zero && enemy.pivot==new Vector2(.5f,1),"Anchor presets");
                // Exercise the actual lazily-created skills, pagination and description column.
                foreach(var tier in tiers) tier.gameObject.SetActive(false);
                var skills=(RectTransform)type.GetField("combatBar",flags).GetValue(controller);
                skills.gameObject.SetActive(true);
                for(int i=0;i<3;i++) type.GetMethod("AddCombatSlot",flags).Invoke(controller,null);
                var skillList=(RectTransform)type.GetField("nativeSkillList",flags).GetValue(controller);
                foreach(var button in skillList.GetComponentsInChildren<Button>(true))
                {
                    button.gameObject.SetActive(true);
                    if(button.name=="Ability") button.GetComponentInChildren<TMP_Text>(true).text="Guided Deflection | 3 Faith";
                }
                ((Button)type.GetField("useSkill",flags).GetValue(controller)).gameObject.SetActive(true);
                var description=(TMP_Text)type.GetField("skillInfo",flags).GetValue(controller);
                description.text="Reinforce your guard against the next incoming strike. This longer description explains the cost, protection, duration, and why a skill may be unavailable without hiding its requirements.";
                for(int pass=0;pass<3;pass++) { Canvas.ForceUpdateCanvases(); LayoutRebuilder.ForceRebuildLayoutImmediate(menu); }
                foreach(var text in skills.GetComponentsInChildren<TMP_Text>())
                {
                    text.ForceMeshUpdate();
                    Check(!text.isTextOverflowing,"Skill text overflow: "+text.transform.parent.name+" / "+text.text);
                }
                Check(skillList.rect.height>=LayoutUtility.GetPreferredHeight(skillList.GetChild(0).GetComponent<RectTransform>()),"Skill list height");
                Debug.Log("PASS NativeBattleLayout: actual runtime builder; dense reaction menu, long labels, separated HUDs and non-overlapping controls at 16:9, 4:3 and ultrawide canvas proportions. Isolated preview scene; no saves accessed.");
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }
    }
}
