using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;

namespace InvisibleWars.Editor
{
    public static partial class CombatVisualReview
    {
        const string ShopKey="InvisibleWars.ShopReview";
        public static void Victory()
        {
            SessionState.SetBool("IW.VictoryReview",true);
            Shop();
        }

        static IEnumerator CheckRewards(BoardPrototypeController c)
        {
            var check=(IEnumerator)Call(c,"CheckVictory");
            while(check.MoveNext())
            {
                if(check.Current is string name)
                {
                    int frame=Time.frameCount;
                    while(Time.frameCount<=frame+2)yield return null;
                    foreach(int w in new[]{1280,1920})Capture(c,"victory-"+name,w,w*9/16);
                }
                yield return null;
            }
            Call(c,"FinishRestStop");
            var veil=GameObject.Find("Chapter travel");
            if(!veil||!veil.GetComponentInChildren<RawImage>().texture)throw new Exception("Missing travel illustration");
            while(c)
            {
                if(!veil)throw new Exception("Travel artwork disappeared before activation");
                yield return null;
            }
            var next=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
            while(veil)yield return null;
            if(!next||(BoardChapter)Get(next,"chapter")!=BoardChapter.Noah||!(bool)Get(next,"storyRunning")||(bool)Get(next,"breadPlaying"))
                throw new Exception("Expected Noah prologue");
            Capture(next,"victory-noah",1920,1080);
            Debug.Log("PASS illustrated Waystation transition to Noah");
            SessionState.EraseBool("IW.VictoryReview");
            PlayerPrefs.DeleteKey(ReviewPrefs);
        }

        public static void Shop()
        {
            PlayerPrefs.DeleteKey(ReviewPrefs);
            SessionState.SetBool(LayoutTest,true);
            SessionState.SetBool(ShopKey,true);
            Run();
        }

        static IEnumerator CheckShop(BoardPrototypeController c)
        {
            void Check(bool ok,string test){if(!ok)throw new Exception("Shop review "+test);}
            Button Btn(string key)=>(Button)Get(c,key);
            void Press(string key)=>Btn(key).onClick.Invoke();
            void Enable(string key,bool enabled=true)=>((GameObject)Get(c,key)).SetActive(enabled);
            void Shot(string name)
            {
                Canvas.ForceUpdateCanvases();
                foreach(int w in new[]{1280,1920})Capture(c,name,w,w*9/16);
            }
            Hide(Get(c,"occupationBackdrop"));Call(c,"RestoreBoardRenderers");Enable("boardPanel");
            var bag=new TreasureInventory();
            var loot=new CampaignLoot(HeroOccupation.ProdigalSon,new LootProgress{silver=46});
            Set(c,"treasures",bag);Set(c,"campaignLoot",loot);
            var gear=Get(c,"gear");
            Set(c,"gear",Call(gear,"WithStorage",JsonUtility.FromJson("{\"armorWear\":5,\"carrying\":true,\"parcel\":{\"rank\":2,\"wear\":3}}",Get(gear,"Storage").GetType())));
            for(int i=0;i<3;i++)bag.TryAdd(Treasure.HearthCake);
            bag.TryAdd(Treasure.ElijahWater);
            yield return null;
            var world=(EnvironmentalFear)Get(c,"boardEffects");
            world.Apply(BoardBane.Slowed);
            Set(c,"boardPoison",true);
            Set(c,"freezeNextPatrols",true);
            void Read(){Set(c,"nextEffectRead",0f);Call(c,"UpdateEffectRows");}
            Read();
            var row=Get(c,"mapRow");
            var badges=(IList)Get(row,"Icons");
            Check(badges.Count==3,"map status count");
            Shot("status-application");
            Set(row,"Until",0f);
            var first=(RectTransform)Get(badges[0],"Frame");
            ExecuteEvents.Execute(first.gameObject,new PointerEventData(EventSystem.current),ExecuteEvents.pointerEnterHandler);
            Shot("status-map");
            Check(((TMPro.TMP_Text)Get(c,"tipBody")).text.Contains(Call(Get(c,"run"),"WorldChance",30,95)+"%"),"chance");
            world.ClearBane();Read();
            Check((float)Get(badges[0],"End")>=0,"fade started");
            Set(badges[0],"End",Time.unscaledTime-.5f);
            Read();
            Check(badges.Count==2 && ((RectTransform)Get(badges[0],"Frame")).anchoredPosition.x==20,"reflow");
            Set(c,"boardPoison",false);Set(c,"freezeNextPatrols",false);Read();
            foreach(var badge in badges)Set(badge,"End",Time.unscaledTime-.5f);
            Read();
            Check(!((RectTransform)Get(row,"Frame")).gameObject.activeSelf,"empty strip");
            Debug.Log("PASS map tooltip, application, expiration, reflow and hide");
            var breadBag = new TreasureInventory();
            Check(breadBag.TryAdd(Treasure.Bread), "bread in pouch");
            Set(c, "treasures", breadBag);
            Set(c, "warriorHealth", 5);
            Set(c, "moving", false);
            Check((bool)Call(c, "CanUseBoardTreasure", Treasure.Bread), "bread can be used before moving");
            Call(c, "ShowPouch");
            Call(c, "UseTreasure", Treasure.Bread);
            int max = (int)Get(c,"HeroMaxHealth");
            Check(breadBag.Count(Treasure.Bread) == 0 && (int)Get(c,"warriorHealth") == 6 + (max * 10 + 50) / 100,
                "board pouch consumes one bread and heals with the same formula as combat");
            Call(c, "ClosePouch");
            var tents=new TreasureInventory();
            Set(c,"treasures",tents);
            Set(c,"warriorHealth",5);
            Set(Get(c,"run"),"landedOnEmptyGround",true);
            Set(Get(c,"run"),"RestsLeft",4);
            Enable("boardPanel",false);
            Enable("fieldActionPanel");
            foreach(var tent in new[]{Treasure.CampingGear,Treasure.MediumCampingGear,Treasure.LargeCampingGear})
            {
                Check(tents.TryAdd(tent),"buyable tent");
                Call(c,"RefreshFieldActions");
                Check(Btn("fieldGearButton").interactable,"field gear enabled");
                Press("fieldGearButton");
                Check((Treasure?)Get(c,"SelectedTent")==tent,"cycle tent "+tent);
            }
            Shot("camp-rest");
            Call(c,"ToggleCampingGear");
            Check(Get(c,"SelectedTent")==null,"tent off");
            Enable("fieldActionPanel",false);
            Set(c,"treasures",bag);
            Debug.Log("PASS field tent selector, three tiers and off");
            Enable("boardPanel",false);
            Set(c,"chapter",BoardChapter.Noah);
            Set(c,"betweenBoards",true);
            Call(c,"HideBoardRenderers");
            Enable("innBackdrop");Enable("innPanel");
            ((GameObject)Get(c,"innBackdrop")).GetComponent<RawImage>().texture=Resources.Load<Texture2D>("Story/FutureChurch");
            Call(c,"OpenMerchant");
            Check(((GameObject)Get(c,"merchantPanel")).activeSelf,"open");
            var tabs=(Button[])Get(c,"tradeTabs");
            void Tab(int index)=>tabs[index].onClick.Invoke();
            yield return null;
            Shot("merchant-welcome");
            var stock=(RectTransform)Get(c,"shopContent");
            void Row(int i)=>stock.GetChild(i).GetComponent<Button>().onClick.Invoke();
            int StockIndex(Treasure item) => ((List<Treasure>)Get(c,"merchantRows")).IndexOf(item);
            Row(StockIndex(Treasure.Remedy));
            Check((Treasure?)Get(c,"merchantSelection")==Treasure.Remedy,"select stock row");
            Check(loot.Silver==46 && bag.Count(Treasure.Remedy)==0,"inspect only");
            yield return null;
            Shot("merchant-buy");
            Check(StockIndex(Treasure.CampingGear) >= 0 && StockIndex(Treasure.MediumCampingGear) < 0 &&
                StockIndex(Treasure.LargeCampingGear) < 0,"early tent shelf");
            Row(StockIndex(Treasure.SmallBackpack));
            yield return null;
            Check(stock.anchoredPosition.y>0,"scroll to selection");
            Shot("merchant-camping");
            Row(StockIndex(Treasure.Remedy));
            Press("merchantTrade");
            Check(loot.Silver==43 && bag.Count(Treasure.Remedy)==1,"purchase");
            Row(StockIndex(Treasure.Bread));
            Check(!Btn("merchantTrade").interactable,"capacity");
            Press("merchantTrade");
            Check(loot.Silver==43,"capacity enforcement");
            Row(StockIndex(Treasure.Remedy));
            Press("merchantTrade");
            Check(bag.Count(Treasure.Remedy)==2 && loot.Silver==40 &&
                StockIndex(Treasure.Remedy)<0,"two real shelf servings");
            Tab(1);
            Call(c,"InspectMerchantItem",((List<Treasure>)Get(c,"merchantHeld")).IndexOf(Treasure.Remedy),false);
            Press("more");Press("more");
            Check(loot.Silver==40 && (int)Get(c,"sellCount")==2,"sale preview");
            yield return null;
            Shot("merchant-sell");
            Press("merchantTrade");
            Check(bag.Count(Treasure.Remedy)==0 && loot.Silver==42,"sale");
            Tab(2);
            yield return null;
            Shot("merchant-repair");
            int Wear(int slot)=>(int)Get(Call(c,"RepairTarget",slot),"wear");
            Press("merchantTrade");
            Check(Wear(-2) == 0 && loot.Silver == 39, "equipped armor repaired in one transaction");
            Row(1);
            Press("merchantTrade");
            Check(Wear(-3) == 0 && loot.Silver == 37 && !Btn("merchantTrade").interactable, "carried armor repaired in one transaction");
            Set(c, "gear", Call(Get(c, "gear"), "WithWear", 4));
            Call(loot, "ChangeSilver", -37);
            Tab(2);
            Row(0);
            Press("merchantTrade");
            Check(Wear(-2) == 4 && loot.Silver == 0, "repair funds");
            Tab(0);Call(c,"InspectMerchantItem",1,true);Press("merchantTrade");
            Check(!Btn("merchantTrade").interactable && bag.Count(Treasure.Remedy)==0,"buy funds");
            Debug.Log("PASS merchant selection, capacity, stacking, multi-sale, equipped and carried repair, silver checks");
            Call(loot,"ChangeSilver",46);
            Press("merchantBack");
            Check(((GameObject)Get(c,"innPanel")).activeSelf,"return to Waystation");
            Enable("innPanel",false);Enable("innBackdrop",false);
            Set(c,"betweenBoards",false);Enable("boardPanel");
            Call(c,"OpenExitMenu");Press("arrangeButton");
            var part=Get(c,"editingPart").GetType();
            Set(c,"editingPart",Enum.Parse(part,"Merchant"));
            Call(c,"RefreshLayoutEditor");
            Press("lockButton");
            void Adjust(int i)
            {
                Press("linkButton");Press("linkButton");
                Canvas.ForceUpdateCanvases();
                var frame=((RectTransform[])Get(c,"samples"))[i];
                var data=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,frame.position),delta=new Vector2(42,-21)};
                frame.GetComponent<IDragHandler>().OnDrag(data);
            }
            Adjust(7);Shot("merchant-arrange");
            Press("partButton");Adjust(8);Shot("status-arrange");
            Press("partButton");Adjust(9);Press("partButton");Adjust(10);
            var settlement = Enum.Parse(part, "Settlement");
            Set(c, "editingPart", settlement);
            Call(c, "RefreshLayoutEditor");
            Adjust(Convert.ToInt32(settlement));
            Shot("settlement-arrange");
            Call(c,"CloseLayoutEditor");Call(c,"CloseExitMenu");
            var saved=Get(c,"layout");Set(c,"layout",Activator.CreateInstance(saved.GetType(),true));Call(c,"LoadLayout");
            Check(JsonUtility.ToJson(saved)==JsonUtility.ToJson(Get(c,"layout")),"layout persistence");
            PlayerPrefs.DeleteKey(ReviewPrefs);
            Set(c,"betweenBoards",true);Enable("boardPanel",false);Enable("innBackdrop");Enable("innPanel");
            Call(c,"OpenMerchant");
            Check(((RectTransform)Get(c,"merchantWindow")).localScale.x>1.05f,"scale");
            Shot("merchant-resized");
            Set(c,"layout",Activator.CreateInstance(saved.GetType(),true));
            Debug.Log("PASS saved layout drag and resize, all four new controls");
            Press("merchantBack");Enable("innPanel",false);Enable("innBackdrop",false);
            Set(c,"betweenBoards",false);Set(c,"chapter",BoardChapter.Genesis);
            Call(c,"RestoreBoardRenderers");
            Set(c, "moving", false);
            Hide(Get(c, "shopFarewell"));
            var settlementRun = (BoardRun)Get(c, "run");
            Set(settlementRun, "Position", BoardSpace.Inn);
            Set(c, "freezeNextPatrols", true);
            Check(settlementRun.TryRoll(3), "offer services during a roll");
            Set(c, "edenPausedRoute", new[] { BoardSpace.Reeds, BoardSpace.CreekBridge });
            Call(c,"PromptEdenInn");
            yield return null;
            Shot("settlement-camp");
            Check(settlementRun.RemainingSteps == 3 && Btn("sanctuaryLeave").GetComponentInChildren<TMPro.TMP_Text>().text == "Pass through",
                "arrival lets the player pass through");
            Press("sanctuaryShop");
            Check(settlementRun.CanRoll && Get(c,"edenPausedRoute") == null, $"choosing a service forfeits the old roll (moves {settlementRun.RemainingSteps}, moving {Get(c, "moving")}, menu {Get(c, "MenuIsOpen")}, active merchant {((GameObject)Get(c, "merchantPanel")).activeSelf})");
            Check(((TMPro.TMP_Text)Get(c,"merchantTitle")).text=="Settlement Merchant","settlement title");
            Check(Btn("merchantBack").GetComponentInChildren<TMPro.TMP_Text>().text=="Settlement","settlement return label");
            yield return null;
            Shot("merchant-inn");
            Tab(1);
            Row(((List<Treasure>)Get(c,"merchantHeld")).Count);
            yield return null;
            Check(Btn("merchantEquip").gameObject.activeInHierarchy, "equip and sell share the gear detail");
            Shot("settlement-equip");
            Press("merchantTrade");
            Check((bool)Get(c,"confirmGear") && loot.Silver==46,"gear requires confirmation");
            yield return null;
            Shot("merchant-confirm");
            Row(0);
            Check(!(bool)Get(c,"confirmGear") && loot.Silver==46,"cancel gear sale");
            Press("merchantBack");
            Check(((GameObject)Get(c,"sanctuary")).activeSelf,"return to settlement");
            Press("sanctuaryLeave");
            Check(((GameObject)Get(c,"boardPanel")).activeSelf && settlementRun.CanRoll,
                "leaving after a stop returns to the board without leftover moves");
            double rollDeadline = EditorApplication.timeSinceStartup + 8;
            while (!Btn("rollButton").interactable && EditorApplication.timeSinceStartup < rollDeadline)
                yield return null;
            Check(Btn("rollButton").interactable, "fresh roll is available after normal patrol preparation");
            Debug.Log("PASS Settlement and Waystation return, fresh roll, stock scrolling, equip and sale controls");
            Enable("boardPanel",false);
            Prepare(c,"minister-ready");
            var battle=Get(c,"battle");
            Set(battle,"Poisoned",true);Set(battle,"ShakenQuestions",3);Set(battle,"bleedQuestions",4);
            yield return null;
            Enable("boardPanel",false);
            Call(c,"FieldLabels");Read();
            foreach(string key in new[]{"heroRow","enemyRow"})
            {
                var strip=Get(c,key);
                Check(((IList)Get(strip,"Icons")).Count>0,key);
                Set(strip,"Until",0f);
            }
            Shot("status-combat");
            Debug.Log("PASS combat effects on both actors");
        }
    }
}
