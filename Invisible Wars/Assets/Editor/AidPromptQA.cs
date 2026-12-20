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
    public static class AidPromptQA
    {
        public static void Run()
        {
            var scene=EditorSceneManager.NewPreviewScene();
            try
            {
                var root=new GameObject("Isolated aid prompt",typeof(RectTransform),typeof(Canvas));
                SceneManager.MoveGameObjectToScene(root,scene);
                root.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
                ((RectTransform)root.transform).sizeDelta=new Vector2(1663,1247);
                var controller=root.AddComponent<BoardPrototypeController>(); controller.enabled=false;
                var type=typeof(BoardPrototypeController);
                const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
                void Set(string name,object value)=>type.GetField(name,flags).SetValue(controller,value);
                T Get<T>(string name)=>(T)type.GetField(name,flags).GetValue(controller);
                object Call(string name,params object[] args)=>type.GetMethod(name,flags).Invoke(controller,args);
                void Check(bool ok,string message) { if(!ok) throw new Exception(message); }
                Set("font",TMP_Settings.defaultFontAsset);
                Set("occupation",HeroOccupation.ProdigalSon);
                Set("run",new BoardRun(991));
                Call("CreateBoardEffects",root.transform);
                var prompt=Get<GameObject>("boardEffectPrompt");
                var order=Get<Button>("effectOrder");
                var accept=Get<Button>("effectAccept");
                var cancel=Get<Button>("effectCancel");

                foreach(bool attack in new[]{true,false})
                {
                    var battle=ParryAndAidQA.CreateAidFixture(attack);
                    Set("battle",battle);
                    int finished=0;
                    if(attack) Call("OpenAttackAidOffer",(Action<string>)(_=>finished++));
                    else Call("OpenRescueAidOffer",(Action)(()=>finished++));
                    Check(prompt.activeSelf && order.gameObject.activeSelf,"Relevant learned order appears in passive offer");
                    string label=order.GetComponentInChildren<TMP_Text>().text;
                    Check(label.Contains(attack?"Press the Attack":"Hold the Line") && label.Contains("2 Faith total"),"Correct contextual label and total cost");
                    for(int pass=0;pass<3;pass++) { Canvas.ForceUpdateCanvases(); LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)prompt.transform); }
                    foreach(var text in prompt.GetComponentsInChildren<TMP_Text>())
                    {
                        text.ForceMeshUpdate();
                        Check(text.fontSizeMin>=16 && text.margin.x>=8 && !text.isTextOverflowing,"Readable native aid prompt: "+text.text);
                    }
                    var controls=new[]{cancel,accept,order};
                    for(int i=1;i<controls.Length;i++)
                    {
                        var a=new Vector3[4]; var b=new Vector3[4];
                        ((RectTransform)controls[i-1].transform).GetWorldCorners(a);
                        ((RectTransform)controls[i].transform).GetWorldCorners(b);
                        Check(a[2].x<=b[0].x,"Confirmation buttons do not overlap");
                    }
                    order.onClick.Invoke(); order.onClick.Invoke();
                    Check(finished==1 && battle.Faith==1 && !prompt.activeSelf,"Actual upgrade button pays once and resumes once");

                    battle=ParryAndAidQA.CreateAidFixture(attack,1); Set("battle",battle); finished=0;
                    if(attack) Call("OpenAttackAidOffer",(Action<string>)(_=>finished++));
                    else Call("OpenRescueAidOffer",(Action)(()=>finished++));
                    Check(!order.gameObject.activeSelf,"Unaffordable upgrade omitted");
                    accept.onClick.Invoke();
                    Check(finished==1 && battle.Faith==0,"Base aid remains usable with one Faith");

                    battle=ParryAndAidQA.CreateAidFixture(attack); Set("battle",battle); finished=0;
                    if(attack) Call("OpenAttackAidOffer",(Action<string>)(_=>finished++));
                    else Call("OpenRescueAidOffer",(Action)(()=>finished++));
                    cancel.onClick.Invoke(); cancel.onClick.Invoke();
                    Check(finished==1 && battle.Faith==3,"Actual decline button resumes once without spending");
                }

                int ordinary=0;
                Call("OpenBoardConfirmation","Ordinary confirmation",(Action)(()=>ordinary++),null,"Confirm","Cancel");
                Check(!order.gameObject.activeSelf,"Aid order does not leak into ordinary confirmation");
                order.onClick.Invoke();
                Check(ordinary==0 && prompt.activeSelf,"Stale alternate callback cannot run");
                accept.onClick.Invoke(); Check(ordinary==1,"Ordinary confirmation still works");

                Set("battle",ParryAndAidQA.CreateAidFixture(true));
                Call("CreateBattlePanel",root.transform);
                Call("RefreshCombatBar",true,false);
                var skills=Get<RectTransform>("combatBar");
                var captions=skills.GetComponentsInChildren<Button>(true).SelectMany(b=>b.GetComponentsInChildren<TMP_Text>(true)).Select(t=>t.text);
                Check(!captions.Any(t=>t.Contains("Call for Aid") || t.Contains("Press the Attack") || t.Contains("Hold the Line")),"Passive and contextual orders absent from tabletop skill buttons");
                Debug.Log("PASS AidPromptQA: actual attack/rescue order buttons, total costs, repeated clicks, declines, affordability, ordinary-modal reset, native readability, and no passive/contextual hotbar buttons. Preview scene only; saves untouched.");
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }
    }
}
