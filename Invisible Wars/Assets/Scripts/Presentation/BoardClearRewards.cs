using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random=UnityEngine.Random;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private GameObject clearPanel;
        private RectTransform victoryWindow,victoryBody;
        private TMP_Text victoryStats;
        private VictoryDraft prize;
        private Treasure? selectedPrize;
        private bool victoryRolled,victoryClaimed,reviewLoss;
        private int earnedSilver;
        private RawImage prizeGhost,chest;
        private readonly Dictionary<Treasure,RectTransform> prizeSlots=new();
        private static readonly string[] VictoryVerses={
            "“But thanks be to God, which giveth us the victory through our Lord Jesus Christ.”   —   1 Corinthians 15:57, KJV",
            "“The LORD is my strength and song, and is become my salvation.”   —   Psalm 118:14, KJV",
            "“Nay, in all these things we are more than conquerors through him that loved us.”   —   Romans 8:37, KJV"
        };

        private void CreateClearPanel(Transform screen)
        {
            var overlay=AddPanel("Board-clear rewards",screen,Vector2.zero,Vector2.one);
            overlay.GetComponent<Image>().color=new Color32(14,8,4,115);
            clearPanel=overlay.gameObject;
            victoryWindow=AddPanel("Victory Rewards",overlay,Vector2.zero,Vector2.one);
            VictoryFrame(victoryWindow);
            chest=PouchIcon(victoryWindow,.132f,.86f,201);
            victoryStats=ShopText(victoryWindow,"",.227f,.748f,.961f,.812f,24,RpgUi.Ivory);
            clearPanel.SetActive(false);
        }

        private void VictoryFrame(RectTransform panel,bool exchange=false)
        {
            RpgUi.Skin(panel.GetComponent<Image>(),new Color32(42,25,14,253));
            RpgUi.Frame(panel,Highlight);
            RpgUi.Frame(GearPanel(panel,"Gilt inset",.006f,.009f,.994f,.991f,Color.clear),Brass);
            foreach(float x in new[]{.019f,.981f})
            foreach(float y in new[]{.028f,.972f})
            {
                var jewel=GearPanel(panel,"Corner",x-.006f,y-.009f,x+.006f,y+.009f,Highlight);
                jewel.localRotation=Quaternion.Euler(0,0,45);
            }
            foreach(float y in new[]{.739f,.204f})
            {
                GearPanel(panel,"Filigree",.026f,y,.974f,y+.002f,Brass);
                GearPanel(panel,"Diamond",.495f,y-.007f,.505f,y+.009f,Highlight).localRotation=Quaternion.Euler(0,0,45);
            }
            if(exchange)return;
            var title=ShopText(panel,"Victory!",.217f,.882f,.962f,.988f,64,Highlight);
            title.fontStyle=FontStyles.Bold;
            ShopText(panel,VictoryVerses[(int)chapter%VictoryVerses.Length].Replace("   —   ","\n— "),.217f,.808f,.962f,.88f,21,RpgUi.Ivory).fontStyle=FontStyles.Italic;
        }

        private void VictorySample(RectTransform panel)
        {
            VictoryFrame(panel);
            PouchIcon(panel,.132f,.86f,201).texture=Resources.Load<Texture2D>("VictoryChest_4");
            ShopText(panel,"Board cleared    ·    +4 Silver",.227f,.748f,.961f,.812f,24,RpgUi.Ivory);
            ShopText(panel,"New rewards",.03f,.61f,.46f,.72f,34,Highlight);
            SupplyArt(PouchIcon(panel,.245f,.434f,190),Treasure.CakeAndWater);
            ShopText(panel,"Your pouch",.49f,.61f,.94f,.72f,34,Highlight);
            for(int i=0;i<3;i++)SupplyArt(PouchIcon(panel,.565f+i*.153f,.44f,118),new[]{Treasure.OilAndWine,Treasure.HearthCake,Treasure.CampingGear}[i]);
            ShopText(panel,"Collect all & continue",.25f,.04f,.75f,.175f,28,RpgUi.Gold);
        }

        private void ShowClearReward()
        {
            if(victoryClaimed)return;
            bool first=!victoryRolled;
            if(first)
            {
                victoryRolled=true;
                prize=new VictoryDraft(treasures);
                int before=campaignLoot.Silver;
                var boss=campaignLoot.RollVictory(0,true,Random.Range(0,100));
                LogSilverChange("clear", before, $"board={chapter}");
                if(boss.Found)
                {
                    var item=CampaignLoot.Draw(LootSource.Enemy,Random.Range(0,100),Random.Range(0,100));
                    if(!ConvertDuplicate(item,out _))prize.Add(item);
                }
                earnedSilver=campaignLoot.Silver-before;
                selectedPrize=prize.Found.Keys.Cast<Treasure?>().FirstOrDefault();
                reviewLoss=false;
                if(prize.Found.Count>0)SignalDiscovery();
            }
            clearPanel.SetActive(true);
            PlaceCombatFrame(victoryWindow,LayoutPart.Victory);
            DrawVictory();
            if(first)StartCoroutine(RevealVictory());
        }

        private string VictoryTotals(int silver)
        {
            string boss=chapter==BoardChapter.Moses?"Lucifer":battleEnemyName;
            string name=string.IsNullOrEmpty(boss)?"Board cleared":boss+" defeated";
            return $"{name}   ·   {run.Encounters.All.Count(x=>x.Untouched)} foes avoided   ·   +{silver} Silver   ·   Score {run.Score:N0}";
        }

        private IEnumerator RevealVictory()
        {
            prototypeAudio.PlayOutcome(true);
            var frames=Enumerable.Range(0,5).Select(i=>Resources.Load<Texture2D>("VictoryChest_"+i)).ToArray();
            var burst=GearPanel(victoryWindow,"Golden light",.02f,.752f,.242f,.98f,Color.clear);
            var motes=Enumerable.Range(0,28).Select(i=>GearPanel(burst,"Spark",0,0,0,0,Highlight)).ToArray();
            for(float t=0;clearPanel.activeSelf&&t<1.65f;t+=Time.unscaledDeltaTime)
            {
                chest.texture=frames[reduceStoryMotion?4:Mathf.Min(4,(int)(t*10))];
                victoryStats.text=VictoryTotals(reduceStoryMotion?earnedSilver:Mathf.RoundToInt(earnedSilver*Mathf.SmoothStep(0,1,t)));
                if(reduceStoryMotion)break;
                for(int i=0;i<motes.Length;i++)
                {
                    float u=Mathf.Clamp01((t-.17f-i%7*.058f)/1.03f);
                    float x=.5f+Mathf.Sin(i*2.4f)*.44f*u,y=.43f+(.45f+.24f*Mathf.Cos(i*3.7f))*u-.2f*u*u;
                    float s=.01f*Mathf.Sin(u*Mathf.PI);
                    RpgUi.Place(motes[i],x-s,y-2*s,x+s,y+2*s);
                    motes[i].localRotation=Quaternion.Euler(0,0,45+90*u);
                }
                yield return null;
            }
            Destroy(burst.gameObject);
            chest.texture=frames[4];victoryStats.text=VictoryTotals(earnedSilver);
        }

        private RectTransform PrizeList(string name,float l,float b,float r,float t,int rows,int visible)
        {
            var view=AddPanel(name,victoryBody,new Vector2(l,b),new Vector2(r,t));
            view.GetComponent<Image>().color=Color.clear;
            view.gameObject.AddComponent<RectMask2D>();
            var scroll=view.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal=false;scroll.scrollSensitivity=52;scroll.movementType=ScrollRect.MovementType.Clamped;
            scroll.viewport=view;
            var content=GearPanel(view,"Stacks",0,1,1,1,Color.clear);
            content.pivot=Vector2.up;
            content.sizeDelta=Vector2.up*(826*(t-b)*Mathf.Max(1,(float)rows/visible));
            return scroll.content=content;
        }

        private Button PrizeButton(string text,float l,float r,Action action,bool primary=false)
        {
            var btn=AddButton(text,victoryBody,l,r,()=>{if(!MenuIsOpen)action();},.037f,.117f);
            RpgUi.StyleButton(btn,primary);
            btn.GetComponentInChildren<TMP_Text>().fontSizeMax=24;
            return btn;
        }

        private void DrawVictory()
        {
            if(victoryBody){victoryBody.gameObject.SetActive(false);Destroy(victoryBody.gameObject);}
            prizeSlots.Clear();
            var page=victoryBody=GearPanel(victoryWindow,"Spoils",0,0,1,1,Color.clear);
            var changes=prize.Changes().ToArray();
            if(reviewLoss)
            {
                ShopText(page,"Confirm your rewards",.06f,.626f,.94f,.726f,35,Highlight);
                var list=PrizeList("Review changes",.065f,.233f,.935f,.62f,changes.Length,5);
                float row=1f/Math.Max(5,changes.Length);
                for(int i=0;i<changes.Length;i++)
                    ShopText(list,changes[i],.01f,1-(i+1)*row,.99f,1-i*row,24,RpgUi.Ivory);
                ShopText(page,"Only the listed items will be left behind.",.05f,.124f,.95f,.193f,21,RpgUi.Muted);
                var revise=PrizeButton("Revise selection",.18f,.48f,()=>{reviewLoss=false;DrawVictory();});
                EventSystem.current?.SetSelectedGameObject(revise.gameObject);
                PrizeButton("Confirm & continue",.52f,.82f,FinishClearReward,true);
                return;
            }
            GearPanel(page,"Divider",.46f,.232f,.4615f,.705f,Brass);
            ShopText(page,"New rewards",.027f,.647f,.448f,.727f,34,Highlight).fontStyle=FontStyles.Bold;
            ShopText(page,"Your pouch",.484f,.647f,.703f,.727f,31,Highlight,TextAlignmentOptions.Left).fontStyle=FontStyles.Bold;
            var bag=prize.Original;
            ShopText(page,$"Items {bag.ItemCount}/{bag.ItemCapacity}   ·   Treasures {bag.TreasureCount}/{bag.TreasureCapacity}",.694f,.647f,.97f,.727f,19,RpgUi.Ivory);
            var icon=PouchIcon(page,.238f,.513f,191);
            var name=ShopText(page,"",.028f,.326f,.445f,.4f,28,RpgUi.Ivory);
            var type=ShopText(page,"",.028f,.282f,.445f,.328f,19,Highlight);
            var desc=ShopText(page,"",.028f,.214f,.445f,.282f,19,RpgUi.Muted);
            var gained=ShopText(page,"",.325f,.453f,.442f,.563f,18,Highlight);
            void Inspect(Treasure? item,bool owned)
            {
                if(item is Treasure x)
                {
                    SupplyArt(icon,x);
                    gained.text=owned||prize.Found.Count<=1?"":prize.Excess.ContainsKey(x)?"Review":"Fits";
                    name.text=TreasureInventory.Name(x);
                    type.text=$"×{(owned?bag.Count(x):prize.Found[x])}   ·   {(TreasureInventory.IsTreasure(x)?"Treasure":"Item")}   ·   {TreasureInventory.UseLocation(x)}";
                    desc.text=TreasureInventory.Description(x);
                }
                else
                {
                    MerchantArt(icon,0);name.text=$"+{earnedSilver} Silver";type.text="Board reward";desc.text="Added to your balance.";
                }
            }
            Inspect(selectedPrize,false);
            var stacks=prize.Owned.OrderBy(TreasureInventory.IsTreasure).ToArray();
            if(stacks.Length==0)ShopText(page,"Your pouch is empty.",.49f,.343f,.96f,.542f,25,RpgUi.Muted);
            var held=PrizeList("Pouch",.48f,.226f,.971f,.645f,stacks.Length,5);
            float step=1f/Math.Max(5,stacks.Length);
            int slot=0;
            foreach(var x in stacks)
            {
                float top=1-step*slot++;
                var button=AddButton("",held,.01f,.99f,()=>TradePrize(x),top-step+.004f,top-.004f);
                var rect=(RectTransform)button.transform;
                prizeSlots[x]=rect;
                bool trading=prize.Swaps.ContainsValue(x);
                bool possible=selectedPrize.HasValue&&prize.CanTrade(selectedPrize.Value,x);
                RpgUi.Skin(button.image,trading?new Color32(21,70,68,255):new Color32(53,33,20,245));
                RpgUi.Frame(rect,trading?Highlight:possible?RpgUi.Gold:Brass);
                SupplyArt(PouchIcon(rect,.068f,.5f,63),x);
                ShopText(rect,TreasureInventory.Name(x),.14f,.38f,.88f,.98f,22,RpgUi.Ivory,TextAlignmentOptions.Left);
                string tag=trading?"Replace with "+TreasureInventory.Name(prize.Swaps.First(p=>p.Value==x).Key):
                    (bag.InBackpack(x)?"Backpack  ·  ":"")+(TreasureInventory.IsTreasure(x)?"Treasure":"Item")+"  ·  "+TreasureInventory.UseLocation(x);
                ShopText(rect,tag,.14f,.04f,.965f,.45f,16,trading?Highlight:RpgUi.Muted,TextAlignmentOptions.Left);
                ShopText(rect,"×"+bag.Count(x),.875f,.36f,.985f,.97f,22,Highlight);
                button.gameObject.AddComponent<CommandHover>().Show=over=>Inspect(over?x:selectedPrize,over);
            }
            if(selectedPrize is Treasure selected)
            {
                var dragArea=GearPanel(page,"Reward art",.158f,.404f,.318f,.619f,Color.clear);
                BindPrize(dragArea,selected);
                if(prize.Found.Count>1)
                {
                    var choices=PrizeList("Rewards",.036f,.409f,.127f,.631f,prize.Found.Count,3);
                    float unit=1f/Math.Max(3,prize.Found.Count);
                    int n=0;
                    foreach(var x in prize.Found.Keys)
                    {
                        float y=1-unit*n++;
                        var choice=AddButton("",choices,.06f,.94f,()=>{selectedPrize=x;DrawVictory();},y-unit+.006f,y-.006f);
                        var rect=(RectTransform)choice.transform;
                        RpgUi.Frame(rect,x==selected?Highlight:Brass);
                        if(x==selected)RpgUi.Skin(choice.image,new Color32(21,70,68,255));
                        SupplyArt(PouchIcon(rect,.39f,.5f,50),x);
                        ShopText(rect,"×"+prize.Found[x],.66f,.08f,.99f,.9f,16,RpgUi.Ivory);
                        BindPrize(rect,x);
                    }
                }
            }
            string hint=changes.Length==0?prize.Found.Count==0?"Your reward is ready.":"All rewards fit in your pouch.":
                selectedPrize is Treasure pick&&prize.Swaps.TryGetValue(pick,out var old)?
                "Leave "+VictoryDraft.Stack(old,bag.Count(old))+" and take "+VictoryDraft.Stack(pick,prize.Result.Count(pick))+"?":
                selectedPrize is Treasure extra&&prize.CanPrioritize(extra)?"The last slot is reserved for another reward. Change priority or swap a stack.":
                selectedPrize is Treasure free&&stacks.Any(x=>prize.CanTrade(free,x))?
                "Pouch full. Drag the reward or select a matching stack to replace.":
                selectedPrize is Treasure capped&&prize.Excess.ContainsKey(capped)?"No room for "+VictoryDraft.Stack(capped,prize.Excess[capped])+". Review before continuing.":
                "Review the remaining rewards before continuing.";
            ShopText(page,hint,.024f,.124f,.976f,.194f,23,RpgUi.Ivory);
            bool priority=selectedPrize.HasValue&&prize.CanPrioritize(selectedPrize.Value);
            if(priority)PrizeButton("Take this reward first",.04f,.303f,()=>{prize.Prioritize(selectedPrize.Value);DrawVictory();});
            if(prize.Swaps.Count>0)PrizeButton("Undo exchanges",priority?.318f:.175f,priority?.584f:.477f,()=>{prize.Reset();DrawVictory();});
            var accept=PrizeButton(changes.Length>0?prize.Swaps.Count>0?"Review exchange":"Review what to leave":
                prize.Found.Count>0?"Collect all & continue":"Continue",priority?.6f:prize.Swaps.Count>0?.521f:.32f,priority?.955f:prize.Swaps.Count>0?.86f:.68f,FinishClearReward,true);
            EventSystem.current?.SetSelectedGameObject(accept.gameObject);
        }

        private void BindPrize(RectTransform rect,Treasure item)
        {
            rect.GetComponent<Image>().raycastTarget=true;
            var drag=rect.gameObject.AddComponent<ParcelDrag>();
            drag.Hover=_=>{};
            drag.Begin=e=>{
                if(MenuIsOpen)return;
                e.eligibleForClick=false;
                selectedPrize=item;
                prizeGhost=PouchIcon(victoryWindow,.5f,.5f,86);
                SupplyArt(prizeGhost,item);
                foreach(var p in prizeSlots)
                    p.Value.GetComponent<Image>().color=prize.CanTrade(item,p.Key)?new Color32(34,99,90,255):RpgUi.Deep;
            };
            drag.Move=e=>{
                if(prizeGhost&&RectTransformUtility.ScreenPointToWorldPointInRectangle(victoryWindow,e.position,e.pressEventCamera,out var point))
                    prizeGhost.rectTransform.position=point;
            };
            drag.End=e=>{
                if(!prizeGhost)return;
                Destroy(prizeGhost.gameObject);
                if(!MenuIsOpen)
                    foreach(var p in prizeSlots)
                        if(RectTransformUtility.RectangleContainsScreenPoint(p.Value,e.position,e.pressEventCamera)
                            &&RectTransformUtility.RectangleContainsScreenPoint((RectTransform)p.Value.parent.parent,e.position,e.pressEventCamera))
                        {prize.Trade(item,p.Key);break;}
                DrawVictory();
            };
        }

        private void TradePrize(Treasure item)
        {
            if(MenuIsOpen||!selectedPrize.HasValue||!prize.CanTrade(selectedPrize.Value,item))return;
            prize.Trade(selectedPrize.Value,item);
            DrawVictory();
        }

        private bool CommitVictory()
        {
            if(MenuIsOpen||victoryClaimed||!victoryRolled||!clearPanel.activeSelf)return false;
            if(!reviewLoss&&prize.Changes().Any()){reviewLoss=true;DrawVictory();return false;}
            victoryClaimed=true;
            treasures=prize.Result;
            LogGenesis("economy-clear", $"silver={campaignLoot.Silver}");
            clearPanel.SetActive(false);
            return true;
        }

        private void FinishClearReward()
        {
            if(!CommitVictory())return;
            HideBoardRenderers();
            StartStory(epilogue:true);
        }
    }

}
