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
    public static class SanctuaryQA
    {
        public static void Run()
        {
            var scene=EditorSceneManager.NewPreviewScene();
            try
            {
                var root=new GameObject("Sanctuary verification",typeof(RectTransform),typeof(Canvas));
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
                Set("layoutScreen",root.transform);
                Set("layoutCanvas",root.GetComponent<Canvas>());
                var board = new GameObject("Board",typeof(RectTransform),typeof(RawImage));
                board.transform.SetParent(root.transform,false);
                Set("boardPanel",board);
                Set("boardHeroPortrait",board.GetComponent<RawImage>());
                var battlePanel = new GameObject("Battle",typeof(RectTransform));
                battlePanel.transform.SetParent(root.transform,false);
                Set("battlePanel",battlePanel);
                var inventory = new TreasureInventory();
                Set("treasures",inventory);
                var loot = new CampaignLoot(HeroOccupation.ProdigalSon,new LootProgress{silver=30});
                Set("campaignLoot",loot);
                Call("CreatePouch",root.transform);
                Call("CreateInnPanel",root.transform);
                Call("PromptEdenInn");
                Get<Button>("sanctuaryShop").onClick.Invoke();
                Check(Get<GameObject>("merchantPanel").activeSelf,"shop opened");
                for(int n=0;n<3;n++)
                {
                    Call("InspectMerchantItem",0,true);
                    Call("TradeMerchantSelection");
                }
                Check(inventory.Count(Treasure.OilAndWine)==3 && loot.Silver==18,"healing stock");
                Call("CloseMerchant");
                Call("OpenMerchant");
                var stock=Get<System.Collections.Generic.List<Treasure>>("merchantStock");
                Check(!stock.Contains(Treasure.OilAndWine),"reopening does not restock");
                var artifact=stock.Single(TreasureInventory.IsTreasure);
                Call("InspectMerchantItem",stock.IndexOf(artifact),true);
                Call("TradeMerchantSelection");
                Check(inventory.Count(artifact)>0 && !stock.Contains(artifact),"treasure sale");
                Call("CloseMerchant");
                Call("OpenGearVault");
                Call("UseVault");
                Call("SetVaultView",true,false);
                var carried=Get<System.Collections.Generic.List<Treasure>>("vaultPouch");
                Call("UseVaultRow",carried.IndexOf(artifact),false);
                Check(inventory.Count(artifact)==0,"vault deposit");
                Get<Button>("vaultBack").onClick.Invoke();
                stock.Add(artifact);
                Call("OpenMerchant");
                Check(!Get<System.Collections.Generic.List<Treasure>>("merchantRows").Contains(artifact),"vault treasure hidden");
                Call("CloseMerchant");
                int before=loot.Silver;
                string feedback=null;
                Call("ShowItemReward",artifact,"Found",(Action<string>)(s=>feedback=s));
                Check(feedback=="Found +"+CampaignLoot.SellPrice(artifact)+" silver" &&
                    loot.Silver==before+CampaignLoot.SellPrice(artifact),"silent silver");
                Call("OpenGearVault");
                Call("UseVaultRow",0,false);
                Check(inventory.Count(artifact)>0,"vault withdrawal");
                Get<Button>("vaultBack").onClick.Invoke();
                Get<GameObject>("sanctuary").SetActive(false);
                Set("visitingSanctuary",false);

                Call("CreateCharacterWindow",root.transform);
                Call("ShowPouch");
                Check(Get<Button[]>("characterTabs")[2].interactable,"equipment link");
                Get<Button[]>("characterTabs")[2].onClick.Invoke();
                Button Cell(int i)
                {
                    var cell=Call("Cell",i);
                    return (Button)cell.GetType().GetField("button",flags).GetValue(cell);
                }
                Check(Cell(-1).isActiveAndEnabled && Cell(-2).isActiveAndEnabled,"gear slots");
                var gearField=type.GetField("gear",flags);
                var gearType=gearField.FieldType;
                var storageType=gearType.GetField("Storage").FieldType;
                var data=JsonUtility.FromJson("{\"armorWear\":5,\"carrying\":true,\"parcel\":{\"rank\":2,\"wear\":3}}",storageType);
                object Gear()=>gearField.GetValue(controller);
                object Storage()=>gearType.GetField("Storage").GetValue(Gear());
                int Wear()=>(int)storageType.GetField("armorWear").GetValue(Storage());
                Set("gear",gearType.GetMethod("WithStorage").Invoke(Gear(),new[]{data}));
                Call("RefreshCharacter");
                Cell(-1).onClick.Invoke();
                Check(!Get<Button>("gearAction").interactable,"starter locked");
                Check(Wear()==5,"incompatible slot");
                Cell(0).onClick.Invoke();
                Get<Button>("gearAction").onClick.Invoke();
                Check(Wear()==3,"equip carried armor");
                Canvas.ForceUpdateCanvases();
                var parcel = Cell(0);
                var pointer = new UnityEngine.EventSystems.PointerEventData(null);
                void Drop(int target)
                {
                    var rect=(RectTransform)Cell(target).transform;
                    pointer.position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));
                    parcel.GetComponent<UnityEngine.EventSystems.IBeginDragHandler>().OnBeginDrag(pointer);
                    parcel.GetComponent<UnityEngine.EventSystems.IEndDragHandler>().OnEndDrag(pointer);
                }
                Drop(-1);
                Check(Wear()==3,"wrong drop ignored");
                Drop(-2);
                Check(Wear()==5,"drop equips armor");
                Cell(0).onClick.Invoke();
                Get<Button>("gearAction").onClick.Invoke();
                Cell(0).onClick.Invoke();
                Set("battle",new TriviaBattle(false,10,10,1,HeroOccupation.ProdigalSon,1,FearSpecial.None));
                Call("RefreshCharacter");
                Check(!Get<Button>("gearAction").interactable,"combat swap disabled");
                Set("battle",null);
                Get<GameObject>("characterWindow").SetActive(false);
                Get<GameObject>("pouchPanel").SetActive(false);
                Call("PromptEdenInn");
                int wallet=loot.Silver;
                Get<Button>("sanctuaryRepair").onClick.Invoke();
                Check(Wear()==1 && loot.Silver==wallet-1,"paid repair");
                Debug.Log("PASS Sanctuary UI");
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
            TriviaBattle.ReplaySanctuary();
            TabletopCombatQA.Run();
            Debug.Log("PASS tabletop suite");
            NativeBattleLayoutQA.Run();
        }
    }
}
