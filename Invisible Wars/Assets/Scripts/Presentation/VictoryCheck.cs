#if UNITY_EDITOR
using System;
using System.Collections;
using UnityEngine;
using T=InvisibleWars.Treasure;
using UnityEngine.EventSystems;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private IEnumerator CheckVictory()
        {
            void Check(bool value,string label){if(!value)throw new Exception("Victory check "+label);}
            occupationBackdrop?.SetActive(false);
            boardPanel.SetActive(false);
            RestoreBoardRenderers();
            saveId=null;
            occupation=HeroOccupation.FutureWarrior;
            battleEnemyName="Fallen Angel";
            treasures=new TreasureInventory();
            campaignLoot=new CampaignLoot(HeroOccupation.ProdigalSon,new LootProgress{silver=46});
            ShowClearReward();
            var first=prize;
            int balance=campaignLoot.Silver;
            ShowClearReward();
            Check(prize==first&&balance==campaignLoot.Silver&&balance==50,"single roll");
            float deadline=Time.realtimeSinceStartup+2;
            while(Time.realtimeSinceStartup<deadline)yield return null;
            void Stage(params T[] rewards)
            {
                prize=new VictoryDraft(treasures);
                foreach(var item in rewards)prize.Add(item);
                selectedPrize=rewards[0];reviewLoss=false;
                DrawVictory();
            }
            Stage(T.CakeAndWater);
            Check(prize.Result.Count(T.CakeAndWater)==1&&treasures.UniqueCount==0,"automatic collect");
            yield return "empty";
            foreach(var x in new[]{T.OilAndWine,T.CampingGear,T.HearthCake,T.PaulHandkerchief,T.DavidSling})
                Check(treasures.TryAdd(x),"pack "+x);
            var limited=treasures.Copy();
            limited.RemoveStack(T.CampingGear);
            var last=new VictoryDraft(limited);
            last.Add(T.RepairKit);last.Add(T.CakeAndWater);last.Prioritize(T.CakeAndWater);
            Check(last.Result.Count(T.CakeAndWater)==1&&last.Excess.ContainsKey(T.RepairKit),"last slot priority");
            Stage(T.CakeAndWater);
            Check(prize.Excess.Count==1&&!prize.CanTrade(T.CakeAndWater,T.DavidSling),"full and incompatible");
            yield return "full";
            Stage(T.CakeAndWater,T.HearthCake,T.RepairKit);
            Check(prize.Result.Count(T.HearthCake)==5&&prize.Excess[T.HearthCake]==3,"stack and overflow");
            TradePrize(T.CampingGear);
            selectedPrize=T.RepairKit;
            TradePrize(T.OilAndWine);
            Check(prize.Swaps.Count==2,"two exchanges");
            yield return "multiple";
            prize.Reset();Check(prize.Result.Count(T.OilAndWine)==1,"undo");
            Stage(T.CakeAndWater);
            Canvas.ForceUpdateCanvases();
            var drag=victoryBody.Find("Reward art").GetComponent<ParcelDrag>();
            var dest=prizeSlots[T.CampingGear];
            var e=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,dest.position)};
            drag.OnBeginDrag(e);drag.OnDrag(e);drag.OnEndDrag(e);
            Check(prize.Swaps.Count==1&&treasures.Count(T.CampingGear)==1,"drag");
            yield return "exchange";
            Check(!CommitVictory()&&reviewLoss,"explicit approval");
            yield return "confirmation";
            Check(CommitVictory()&&!CommitVictory(),"once");
            ShowClearReward();
            Check(!clearPanel.activeSelf&&campaignLoot.Silver==balance&&treasures.Count(T.CakeAndWater)==1&&treasures.Count(T.CampingGear)==0,"reopen");
            Debug.Log("PASS victory rewards, stacking, full pouch, swaps, drag, approval and replay");
            boardPanel.SetActive(true);
            OpenExitMenu();arrangeButton.onClick.Invoke();
            editingPart=LayoutPart.Victory;
            RefreshLayoutEditor();lockButton.onClick.Invoke();linkButton.onClick.Invoke();
            MovePart(editingPart,new Vector2(65,-37));
            yield return "arrange";
            CloseLayoutEditor();CloseExitMenu();
            string json=JsonUtility.ToJson(layout);
            layout=new LayoutSettings();LoadLayout();
            Check(json==JsonUtility.ToJson(layout)&&layout.victorySteps==1,"persist");
            Debug.Log("PASS victory layout persistence");
            boardPanel.SetActive(false);warriorHealth=HeroMaxHealth;warriorFaith=0;
            int minute = run.EdenMinutes;
            int silver = campaignLoot.Silver;
            StartWaystation();
            Check(warriorFaith==Math.Min(4,BoardMaxFaith),"church gift");
            Check(sanctuary.activeSelf && innStay==null,"Waystation opens on the settlement menu");
            Check(BoardMaxFaith>4,"test requires headroom");
            StartWaystation();
            Check(warriorFaith==Math.Min(4,BoardMaxFaith),"church gift is given once");
            yield return "waystation-services";
            LeaveSanctuary(true);
            deadline=Time.realtimeSinceStartup+2;
            while(!innPanel.activeSelf && Time.realtimeSinceStartup<deadline)yield return null;
            Check(innPanel.activeSelf && innStay!=null && returnToWaystationButton.gameObject.activeSelf,"faith-only rest");
            returnToWaystationButton.onClick.Invoke();
            Check(sanctuary.activeSelf && sanctuaryRest.interactable && innStay==null,"declining rest returns to services");
            LeaveSanctuary(true);
            deadline=Time.realtimeSinceStartup+2;
            while(!innPanel.activeSelf && Time.realtimeSinceStartup<deadline)yield return null;
            Check(innPanel.activeSelf && innStay!=null,"rest is available after going back");
            for(int i=0;i<4;i++)ResolveInnQuestion(true);
            Check(warriorFaith+innStay.FaithRecovered==BoardMaxFaith,"recovery cap");
            for(int answers=0;answers<=4;answers++){
                var rest=new InnStay(1,19,4,22);
                for(int i=0;i<4;i++)rest.TryRecordAnswer(i<answers);
                Check(rest.Healing==Math.Min(18,(19*answers+2)/4)&&rest.FaithRecovered==Math.Min(18,(22*answers+2)/4),"rest ratio");
            }
            ShowInnResult();
            AdvanceInn();
            Check(sanctuary.activeSelf && !sanctuaryRest.interactable && warriorFaith==BoardMaxFaith &&
                run.EdenMinutes==minute && campaignLoot.Silver==silver && !chapterLoading,"completed rest stays free and returns to services");
            gear=gear.WithWear(5);
            int fee=gear.Worn(false).FullRepairPrice;
            StopForMerchant(TradeTab.Repair);
            Check(merchantPanel.activeSelf,"repair after resting");
            TradeMerchantSelection();
            Check(gear.Worn(false).wear==0 && campaignLoot.Silver==silver-fee,"paid Waystation repair");
            CloseMerchant();
            Check(sanctuary.activeSelf && !sanctuaryRest.interactable,"shop return keeps the completed rest");
            Debug.Log("PASS Waystation prayer, optional free rest, repair and return to services");
        }
    }
}
#endif
