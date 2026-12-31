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
            int silver=((CampaignLoot)Get(c,"campaignLoot")).Silver;
            ((Button)Get(c,"sanctuaryLeave")).onClick.Invoke();
            var veil=GameObject.Find("Chapter travel");
            if(!veil||!veil.GetComponentInChildren<RawImage>().texture)throw new Exception("Missing travel illustration");
            if (!Array.Exists(veil.GetComponentsInChildren<TMPro.TMP_Text>(), text => text.text == "Loading Noah’s Valley…") ||
                !veil.transform.Find("Waystation/Journey/Loading track/Loading progress"))
                throw new Exception("Noah travel loading status or progress meter is missing.");
            var travelCanvas = veil.GetComponent<Canvas>();
            travelCanvas.renderMode = RenderMode.ScreenSpaceCamera;
            travelCanvas.worldCamera = (Camera)Get(c,"boardCamera");
            Capture(c,"victory-noah-loading",1280,720);
            travelCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            while(c)
            {
                if(!veil)throw new Exception("Travel artwork disappeared before activation");
                yield return null;
            }
            var next=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
            while(veil)yield return null;
            if(!next||(BoardChapter)Get(next,"chapter")!=BoardChapter.Noah||!(bool)Get(next,"storyRunning")||(bool)Get(next,"breadPlaying"))
                throw new Exception("Expected Noah prologue");
            if(((CampaignLoot)Get(next,"campaignLoot")).Silver!=silver ||
                (int)Get(Call(Get(next,"gear"),"Worn",false),"wear")!=0)
                throw new Exception("Noah did not receive the Waystation balance and repaired armor.");
            var voice = (AudioSource)Get(next,"chapterVoice");
            if (!voice || voice.clip != Resources.Load<AudioClip>("PrototypeAudio/BoardNarration/NoahIntro/0"))
                throw new Exception($"Noah’s live opening did not start page one. Page {Get(next,"storyIndex")}, " +
                    $"folder {Get(next,"chapterVoiceFolder")}, clip {(voice && voice.clip ? voice.clip.name : "missing")}.");
            Call(next,"PauseStory");
            if (!(bool)Get(next,"storyPaused") || !(bool)Get(next,"chapterVoiceHeld"))
                throw new Exception("Pausing Noah's opening did not pause the narrator.");
            yield return null;
            Call(next,"PauseStory");
            if ((bool)Get(next,"storyPaused") || (bool)Get(next,"chapterVoiceHeld"))
                throw new Exception("Resuming Noah's opening did not release the narrator.");
            Capture(next,"victory-noah",1920,1080);
            Debug.Log("PASS Noah loading status and progress, live narration, pause and resume.");
            Debug.Log("PASS illustrated Waystation transition to Noah with silver and repaired armor carried forward");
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
            Call(c,"HideBoardRenderers");
            Call(c,"StartWaystation");
            Press("sanctuaryShop");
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
            int afterSale = 40 + 2 * CampaignLoot.SellPrice(Treasure.Remedy);
            Check(bag.Count(Treasure.Remedy)==0 && loot.Silver==afterSale,"sale");
            Tab(2);
            yield return null;
            Shot("merchant-repair");
            int Wear(int slot)=>(int)Get(Call(c,"RepairTarget",slot),"wear");
            Press("merchantTrade");
            Check(Wear(-2) == 0 && loot.Silver == afterSale - 3, "equipped armor repaired in one transaction");
            Row(1);
            Press("merchantTrade");
            Check(Wear(-3) == 0 && loot.Silver == afterSale - 5 && !Btn("merchantTrade").interactable, "carried armor repaired in one transaction");
            Set(c, "gear", Call(Get(c, "gear"), "WithWear", 4));
            Call(loot, "ChangeSilver", -loot.Silver);
            Tab(2);
            Row(0);
            Press("merchantTrade");
            Check(Wear(-2) == 4 && loot.Silver == 0, "repair funds");
            Tab(0);Call(c,"InspectMerchantItem",1,true);Press("merchantTrade");
            Check(!Btn("merchantTrade").interactable && bag.Count(Treasure.Remedy)==0,"buy funds");
            Debug.Log("PASS merchant selection, capacity, stacking, multi-sale, equipped and carried repair, silver checks");
            Call(loot,"ChangeSilver",46);
            Press("merchantBack");
            Check(((GameObject)Get(c,"sanctuary")).activeSelf,"return to Waystation");
            Enable("sanctuary",false);Enable("innBackdrop",false);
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
            Call(c,"StartWaystation");
            Press("sanctuaryShop");
            Check(((RectTransform)Get(c,"merchantWindow")).localScale.x>1.05f,"scale");
            Shot("merchant-resized");
            Set(c,"layout",Activator.CreateInstance(saved.GetType(),true));
            Debug.Log("PASS saved layout drag and resize, all four new controls");
            Press("merchantBack");Enable("sanctuary",false);Enable("innBackdrop",false);
            Set(c,"betweenBoards",false);
            Set(c,"waystationStock",null);
            foreach(var chapter in new[]{BoardChapter.Genesis,BoardChapter.Noah,BoardChapter.Abraham,
                BoardChapter.Jacob,BoardChapter.Joseph,BoardChapter.Moses})
            {
                Set(c,"chapter",chapter);
                Call(c,"StartWaystation");
                Check(((GameObject)Get(c,"sanctuary")).activeSelf &&
                    ((TMPro.TMP_Text)Get(c,"sanctuaryTitle")).text=="The Church of Beginnings" &&
                    Btn("sanctuaryLeave").GetComponentInChildren<TMPro.TMP_Text>().text==(string)Get(c,"NextChapterLabel"),
                    $"Waystation and travel label for {chapter}");
                Press("sanctuaryShop");
                Check(((GameObject)Get(c,"merchantPanel")).activeSelf &&
                    ((TMPro.TMP_Text)Get(c,"merchantTitle")).text=="The Church of Beginnings" &&
                    Btn("merchantBack").GetComponentInChildren<TMPro.TMP_Text>().text=="Back to the church" &&
                    ((string)Get(c,"MerchantSite"))=="waystation" && StockIndex(Treasure.Bread)>=0,
                    $"provisions for {chapter}");
                var shelf=Get(c,"merchantStock");
                Press("merchantBack");
                var services=((RectTransform)Get(c,"settlementWindow")).GetComponentsInChildren<Button>();
                foreach(var service in new[]{"Equipment","Armor repair"})
                {
                    var button=Array.Find(services,b=>b.GetComponentInChildren<TMPro.TMP_Text>(true)?.text==service);
                    Check(button,"shared settlement service "+service);
                    button.onClick.Invoke();
                    Check(((GameObject)Get(c,"merchantPanel")).activeSelf &&
                        ReferenceEquals(Get(c,"merchantStock"),shelf) &&
                        Get(c,"tradeTab").ToString()==(service=="Equipment"?"Sell":"Repair"),
                        $"shared {service} controls and retained stock for {chapter}");
                    Press("merchantBack");
                }
                Enable("sanctuary",false);
                Set(c,"betweenBoards",false);
                Set(c,"waystationStock",null);
            }
            Set(c,"chapter",BoardChapter.Wilderness);
            Call(c,"StartWaystation");
            Check(!(bool)Get(c,"betweenBoards") && !((GameObject)Get(c,"sanctuary")).activeSelf,"Nebo ends at credits");
            Debug.Log("PASS all six campaign Waystations share the settlement menu, merchant stock and travel labels");
            Enable("innBackdrop",false);
            Set(c,"chapter",BoardChapter.Genesis);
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
            Call(c,"UpdateEdenMap");
            double rollDeadline = EditorApplication.timeSinceStartup + 8;
            while (!Btn("rollButton").interactable && EditorApplication.timeSinceStartup < rollDeadline)
            {
                EditorApplication.QueuePlayerLoopUpdate();
                yield return null;
            }
            Check(Btn("rollButton").interactable, $"fresh roll after patrol preparation (prepared {Get(c,"EdenPatrolReady")}, moving {Get(c,"moving")}, modal {((GameObject)Get(c,"boardEffectPrompt")).activeSelf}, battle {Get(c,"battle") != null})");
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
