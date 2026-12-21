using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private enum TradeTab { Buy, Sell, Repair }
        private TradeTab tradeTab;
        private RectTransform merchantWindow, shopContent, repairRail, repairFill;
        private ScrollRect shopScroll;
        private TMP_Text shopCapacity, shopReason, shopQuantity, shopFarewell;
        private float farewellUntil;
        private System.Collections.IEnumerator Farewell()
        {
            farewellUntil=Time.unscaledTime+2;
            shopFarewell.gameObject.SetActive(true);
            yield return null;
            while(Time.unscaledTime<farewellUntil && !MenuIsOpen && !merchantPanel.activeSelf &&
                (innPanel.activeInHierarchy || sanctuary.activeInHierarchy))
            {
                shopFarewell.alpha=Mathf.Clamp01((farewellUntil-Time.unscaledTime)*3);
                yield return null;
            }
            shopFarewell.gameObject.SetActive(false);
        }
        private RawImage shopArt;
        private Button fewer, more;
        private readonly System.Collections.Generic.List<int> saleSlots=new();
        private int saleSlot=-1;
        private bool awaitingSaleSelection;
        private GearPiece salePiece;
        private bool confirmGear;
        private int sellCount=1, repairIndex;
        private readonly Button[] tradeTabs=new Button[3];
        private readonly List<int> shopArmor=new();
        private readonly List<(Button Button,RawImage Art,TMP_Text Name,TMP_Text Price,Image Border)> offers=new();
        private static Texture2D shopAtlas, travelAtlas;
        private static void MerchantArt(RawImage icon,int index)
        {
            if(!shopAtlas)shopAtlas=Resources.Load<Texture2D>("MerchantAtlas");
            if(index>=16 && !travelAtlas)travelAtlas=Resources.Load<Texture2D>("TravelAtlas");
            icon.texture=index>=16?travelAtlas:shopAtlas;
            index%=16;
            icon.uvRect=new Rect(index%4*.25f+.003f,(3-index/4)*.25f+.003f,.244f,.244f);
        }

        private static void SupplyArt(RawImage icon,Treasure item)
        {
            int index=item switch
            {
                Treasure.FishCoin=>0,Treasure.RepairKit=>1,Treasure.Remedy=>2,Treasure.PilgrimsSalve=>3,
                Treasure.CampingGear=>16,Treasure.MediumCampingGear=>17,Treasure.LargeCampingGear=>18,
                Treasure.Camouflage=>19,Treasure.BronzeSerpent or Treasure.BrassSerpent or Treasure.AaronSerpentRod=>20,
                Treasure.HedgeOfProtection=>21,Treasure.GideonsFleece=>22,Treasure.GideonsTrumpet or Treasure.JerichoHorn=>23,
                Treasure.DavidSling=>24,Treasure.BuddingRod or Treasure.MosesRod=>25,
                Treasure.TravelersPrayerCloth or Treasure.PrayerCloth or Treasure.PaulHandkerchief=>26,
                Treasure.AlabasterBox=>27,Treasure.GoliathSword=>28,Treasure.PiercingSpear=>29,
                Treasure.RunningShoes=>30,Treasure.JonathanRobe or Treasure.JosephCoat=>31,
                Treasure.SafePassage=>5,Treasure.TravelersCloak=>6,Treasure.LampOil=>7,Treasure.OilAndWine=>8,
                Treasure.HearthCake=>9,Treasure.ElijahWater=>10,Treasure.CakeAndWater=>11,Treasure.HealingScroll=>12,
                Treasure.ScribesBookmark=>13,Treasure.MannaJar=>14,Treasure.SmoothStone or Treasure.JordanStone=>15,_=>-1
            };
            if(index>=0){MerchantArt(icon,index);return;}
            icon.uvRect=new Rect(0,0,1,1);
            icon.texture=PrototypeArt.ReadTexture(item==Treasure.HolyOil?"HolyOil":"Improvised"+BattleStage.ImprovisedProp(item));
        }

        private TMP_Text ShopText(RectTransform parent,string name,float x,float y,float r,float t,int size,Color color,TextAlignmentOptions align=TextAlignmentOptions.Center)
        {
            var label=GearText(parent,name,x,y,r,t,size);
            label.text=name;
            label.alignment=align;
            label.color=color;
            label.raycastTarget=false;
            return label;
        }

        private void MerchantSample(RectTransform frame)
        {
            ShopText(frame,"Waystation Merchant",.04f,.87f,.74f,.97f,34,RpgUi.Gold,TextAlignmentOptions.Left);
            MerchantArt(PouchIcon(frame,.88f,.92f,42),0);
            ShopText(frame,"Buy                 Sell                 Repair",.03f,.77f,.97f,.86f,28,RpgUi.Ivory);
            for(int i=0;i<4;i++)
            {
                float y=.68f-.147f*i;
                MerchantArt(PouchIcon(frame,.105f,y,72),i==3?16:i+1);
                ShopText(frame,new[]{"Armor Repair Kit","Healing Herbs","Pilgrim’s Salve","Camping Gear"}[i],.17f,y-.07f,.49f,y+.07f,23,RpgUi.Ivory,TextAlignmentOptions.Left);
            }
            MerchantArt(PouchIcon(frame,.75f,.55f,196),2);
            ShopText(frame,"Healing Herbs",.51f,.29f,.98f,.4f,28,RpgUi.Gold);
            ShopText(frame,"Back to Waystation",.58f,.02f,.98f,.115f,22,RpgUi.Ivory);
            ShopRules(frame);
        }

        private static void ShopRules(RectTransform frame)
        {
            foreach(float y in new[]{.866f,.757f,.113f}) GearPanel(frame,"Brass rule",.02f,y,.98f,y+.0025f,Brass);
            GearPanel(frame,"Divider",.514f,.135f,.5155f,.736f,Brass);
        }

        private void BuildShop(RectTransform overlay)
        {
            var panel=merchantWindow=AddPanel("Merchant Window",overlay,Vector2.zero,Vector2.one);
            panel.GetComponent<Image>().color=new Color32(37,24,16,249);
            RpgUi.Frame(panel,Highlight);
            RpgUi.Frame(GearPanel(panel,"Inset",.006f,.008f,.994f,.992f,Color.clear),Brass);
            ShopRules(panel);
            merchantTitle=ShopText(panel,"Waystation Merchant",.043f,.88f,.695f,.984f,34,RpgUi.Gold,TextAlignmentOptions.Left);
            merchantTitle.fontStyle=FontStyles.Bold;
            MerchantArt(PouchIcon(panel,.781f,.932f,43),0);
            merchantBalance=ShopText(panel,"Silver",.809f,.885f,.974f,.98f,25,RpgUi.Ivory);
            for(int i=0;i<3;i++)
            {
                var tab=(TradeTab)i;
                tradeTabs[i]=AddButton(tab.ToString(),panel,.033f+i*.317f,.331f+i*.317f,()=>SelectTradeTab(tab),.777f,.847f);
            }
            var list=AddPanel("Stock",panel,new Vector2(.03f,.133f),new Vector2(.499f,.737f));
            list.GetComponent<Image>().color=Color.clear;
            shopScroll=list.gameObject.AddComponent<ScrollRect>();
            shopScroll.horizontal=false;
            shopScroll.movementType=ScrollRect.MovementType.Clamped;
            shopScroll.scrollSensitivity=48;
            shopScroll.viewport=GearPanel(list,"Browse",0,0,.95f,1,Color.clear);
            shopScroll.viewport.gameObject.AddComponent<RectMask2D>();
            shopScroll.content=shopContent=GearPanel(shopScroll.viewport,"Rows",0,1,1,1,Color.clear);
            shopContent.pivot=Vector2.up;
            var rail=AddPanel("Scroll",list,new Vector2(.966f,0),Vector2.one);
            var bar=rail.gameObject.AddComponent<Scrollbar>();
            bar.direction=Scrollbar.Direction.BottomToTop;
            bar.targetGraphic=(bar.handleRect=AddPanel("Thumb",rail,Vector2.zero,Vector2.one)).GetComponent<Image>();
            bar.targetGraphic.color=RpgUi.Gold;
            shopScroll.verticalScrollbar=bar;
            shopScroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;
            shopArt=PouchIcon(panel,.75f,.638f,134);
            merchantDetailName=ShopText(panel,"Item",.534f,.491f,.97f,.544f,27,RpgUi.Gold);
            merchantDetailName.fontStyle=FontStyles.Bold;
            merchantDetailEffect=ShopText(panel,"Description",.54f,.332f,.96f,.49f,20,RpgUi.Ivory);
            repairRail=GearPanel(panel,"Durability",.58f,.31f,.92f,.332f,RpgUi.Deep);
            RpgUi.Frame(repairRail,Brass);
            repairFill=GearPanel(repairRail,"Condition",0,.1f,1,.9f,new Color32(81,188,163,255));
            fewer=AddButton("−",panel,.579f,.643f,()=>ChangeQuantity(-1),.27f,.328f);
            more=AddButton("+",panel,.857f,.921f,()=>ChangeQuantity(1),.27f,.328f);
            shopQuantity=ShopText(panel,"Quantity",.65f,.27f,.85f,.328f,20,RpgUi.Ivory);
            shopReason=ShopText(panel,"Restrictions",.528f,.213f,.975f,.27f,19,Highlight);
            merchantTrade=AddButton("Trade",panel,.57f,.93f,TradeMerchantSelection,.135f,.209f);
            RpgUi.StyleButton(merchantTrade,true);
            merchantTradeLabel=merchantTrade.GetComponentInChildren<TMP_Text>();
            shopCapacity=ShopText(panel,"Capacity",.03f,.018f,.341f,.097f,19,RpgUi.Ivory,TextAlignmentOptions.Left);
            merchantMessage=ShopText(panel,"Welcome",.35f,.014f,.682f,.104f,18,RpgUi.Gold);
            merchantMessage.fontStyle=FontStyles.Italic;
            merchantBack=AddButton("Back to Waystation",panel,.705f,.97f,CloseMerchant,.025f,.094f);
            merchantBack.GetComponentInChildren<TMP_Text>().fontSizeMax=22;
        }

        private void SelectTradeTab(TradeTab tab,string feedback="")
        {
            if(MenuIsOpen || !merchantPanel.activeSelf)return;
            saleSlot=-1;confirmGear=false;
            tradeTab=tab;awaitingSaleSelection=false;
            merchantSelection=null;
            repairIndex=0;
            sellCount=1;
            shopScroll.StopMovement();
            shopContent.anchoredPosition=Vector2.zero;
            RefreshMerchant(feedback);
            EventSystem.current?.SetSelectedGameObject(tradeTabs[(int)tab].gameObject);
        }

        private void InspectMerchantItem(int slot,bool buying)
        {
            awaitingSaleSelection=false;
            var items=buying?merchantRows:merchantHeld;
            if(MenuIsOpen || !merchantPanel.activeSelf || slot<0)return;
            saleSlot=-1;confirmGear=false;
            if(slot>=items.Count)
            {
                if(buying || tradeTab!=TradeTab.Sell || slot-items.Count>=saleSlots.Count)return;
                saleSlot=saleSlots[slot-items.Count];
                salePiece=gear.Storage.At(saleSlot).Value;
                merchantSelection=null;
                RefreshMerchant("");
                return;
            }
            tradeTab=buying?TradeTab.Buy:TradeTab.Sell;
            merchantSelection=items[slot];
            sellCount=1;
            RefreshMerchant("");
        }

        private void ChangeQuantity(int delta)
        {
            if(tradeTab!=TradeTab.Sell || merchantSelection is not Treasure item || MenuIsOpen)return;
            sellCount=Mathf.Clamp(sellCount+delta,1,SaleLimit(item));
            RefreshMerchant("");
        }

        private int SaleLimit(Treasure item)=>TreasureInventory.IsTreasure(item)?1:treasures.Count(item);
        private string BuyRestriction(Treasure item)
        {
            if(!merchantStock.Contains(item))return "Out of stock";
            if(treasures.OwnsArtifact(item,gear.Storage))return "Already owned";
            if(treasures.Count(item)>=TreasureInventory.StackLimit(item))return "Stack full";
            if(!treasures.CanAddSupply(item))return TreasureInventory.IsTreasure(item)?"Treasure capacity full":"Pouch full";
            return campaignLoot.Silver<CampaignLoot.BuyPrice(item)?"Not enough silver":"";
        }

        private void TradeMerchantSelection()
        {
            if(MenuIsOpen || !merchantPanel.activeSelf)return;
            if(tradeTab==TradeTab.Repair)
            {
                if(repairIndex>=shopArmor.Count)return;
                int slot=shopArmor[repairIndex];
                int restored=TryRepairPiece(slot);
                RefreshMerchant(restored>0?$"Restored {restored} durability.":"");
                return;
            }
            if(tradeTab==TradeTab.Sell && saleSlot>=0)
            {
                if(!confirmGear){confirmGear=true;RefreshMerchant("");return;}
                bool soldPiece=campaignLoot.TrySellGear(ref gear,saleSlot,salePiece);
                saleSlot=-1;confirmGear=false;awaitingSaleSelection=true;
                RefreshMerchant(soldPiece?$"Sold {GearName(salePiece)} for {CampaignLoot.GearSalePrice(salePiece)} silver.":"Gear changed. Select again.");
                return;
            }
            if(merchantSelection is not Treasure item)return;
            if(tradeTab==TradeTab.Sell)
            {
                if(!merchantHeld.Contains(item) || sellCount<1 || sellCount>SaleLimit(item))return;
                int sold=0;
                while(sold<sellCount && campaignLoot.TrySell(item,treasures))sold++;
                sellCount=1;
                RefreshMerchant($"Sold {sold} for {sold*CampaignLoot.SellPrice(item)} silver.");
                return;
            }
            if(BuyRestriction(item)!="" || !campaignLoot.TryBuy(item,treasures)){RefreshMerchant("");return;}
            if(visitingSanctuary || item is not (Treasure.RepairKit or Treasure.Remedy or Treasure.PilgrimsSalve))
                merchantStock.Remove(item);
            RefreshMerchant("May the Lord keep you on your journey.");
        }

        private void DrawOffer(int index,string name,string price,bool selected,Treasure? item,GearPiece armor)
        {
            if(offers.Count<=index)
            {
                int slot=index;
                var button=AddButton("Inspect",shopContent,0,1,()=>{
                    if(MenuIsOpen)return;
                    if(tradeTab==TradeTab.Repair){repairIndex=slot;RefreshMerchant("");}
                    else InspectMerchantItem(slot,tradeTab==TradeTab.Buy);
                },1,1);
                var box=(RectTransform)button.transform;
                box.pivot=Vector2.up;
                box.sizeDelta=new Vector2(0,83);
                box.anchoredPosition=new Vector2(0,-90*slot);
                var label=button.GetComponentInChildren<TMP_Text>();
                RpgUi.Place(label.rectTransform,.18f,.04f,.78f,.96f);
                label.fontSizeMax=22;
                label.alignment=TextAlignmentOptions.Left;
                var cost=ShopText(box,"Price",.855f,.04f,.967f,.96f,21,RpgUi.Ivory,TextAlignmentOptions.Right);
                var coin=PouchIcon(box,.825f,.5f,27);
                MerchantArt(coin,0);
                var rim=RpgUi.Frame(box,Highlight);
                offers.Add((button,PouchIcon(box,.09f,.5f,66),label,cost,rim));
            }
            var offer=offers[index];
            offer.Button.gameObject.SetActive(true);
            offer.Border.enabled=selected;
            offer.Button.image.color=selected?new Color32(121,76,35,255):new Color32(51,34,23,255);
            offer.Name.text=name;
            offer.Price.text=price;
            if(item.HasValue)SupplyArt(offer.Art,item.Value);
            else {offer.Art.texture=Resources.Load<Texture2D>("GearAtlas");offer.Art.uvRect=GearUV(armor);}
            if(selected)
            {
                shopArt.texture=offer.Art.texture;
                shopArt.uvRect=offer.Art.uvRect;
                float offset=shopContent.anchoredPosition.y;
                float height=shopScroll.viewport.rect.height;
                if(height>0 && (index*90<offset || index*90+83>offset+height))
                {
                    shopScroll.StopMovement();
                    shopContent.anchoredPosition=Vector2.up*Mathf.Max(0,Mathf.Clamp(offset,index*90+83-height,index*90));
                }
            }
        }

        private void RefreshMerchant(string feedback)
        {
            bool repair=tradeTab==TradeTab.Repair,buying=tradeTab==TradeTab.Buy;
            merchantRows.Clear();
            foreach(var item in merchantStock)
                if(!treasures.OwnsArtifact(item,gear.Storage) && !merchantRows.Contains(item))merchantRows.Add(item);
            merchantHeld.Clear();
            foreach(var item in TreasureInventory.Pool)
                if(item!=Treasure.Fieldstone && treasures.Count(item)>0)merchantHeld.Add(item);
            ListRepairable(shopArmor,visitingSanctuary);
            for(int i=0;i<3;i++)RpgUi.StyleButton(tradeTabs[i],i==(int)tradeTab);
            merchantBalance.text=$"{campaignLoot.Silver:N0} Silver";
            shopCapacity.text=$"Items  {treasures.ItemCount}/{treasures.ItemCapacity}      Treasures  {treasures.TreasureCount}/{treasures.TreasureCapacity}";
            var items=buying?merchantRows:merchantHeld;
            saleSlots.Clear();
            if(tradeTab==TradeTab.Sell)
                for(int i=0;i<GearStorage.CarryCapacity;i++)
                    if(gear.Storage.At(i).HasValue)saleSlots.Add(i);
            int count=repair?shopArmor.Count:items.Count+saleSlots.Count;
            shopContent.sizeDelta=new Vector2(0,Mathf.Max(0,count*90-7));
            for(int i=count;i<offers.Count;i++)offers[i].Button.gameObject.SetActive(false);
            bool empty=count==0;
            shopArt.enabled=!empty;
            merchantTrade.gameObject.SetActive(!empty);
            repairRail.gameObject.SetActive(repair && !empty);
            merchantMessage.text=feedback;
            shopReason.text="";
            merchantDetailEffect.text="";
            fewer.gameObject.SetActive(false);
            more.gameObject.SetActive(false);
            shopQuantity.gameObject.SetActive(false);
            if(empty)
            {
                merchantSelection=null;
                merchantDetailName.text=buying?"The shelves are empty":"Nothing to sell";
                return;
            }
            if(repair)
            {
                repairIndex=Mathf.Clamp(repairIndex,0,count-1);
                for(int i=0;i<count;i++)
                {
                    int slot=shopArmor[i];
                    var piece=RepairTarget(slot);
                    string where=slot==-2?"Equipped":slot<0?"Carried":"Vault";
                    DrawOffer(i,$"{GearName(piece)}\n<size=80%>{where}   ·   {piece.HP}/{piece.MaxHP}</size>",piece.wear>0?"1":"–",repairIndex==i,null,piece);
                }
                var armor=RepairTarget(shopArmor[repairIndex]);
                int add=Mathf.Min(2,armor.wear);
                repairFill.anchorMax=new Vector2(Mathf.Clamp01((float)armor.HP/Mathf.Max(1,armor.MaxHP)),.9f);
                merchantDetailName.text=GearName(armor);
                merchantDetailEffect.text=$"Durability   {armor.HP}/{armor.MaxHP}\nRepair   +{add}   ·   Cost   {(add>0?1:0)} silver\nAfter repair   {armor.HP+add}/{armor.MaxHP}";
                shopReason.text=add==0?"Fully repaired":campaignLoot.Silver<1?"Not enough silver":"";
                merchantTradeLabel.text=add==0?"Repair":"Repair for 1 Silver";
            }
            else
            {
                if(saleSlot>=0 && (!saleSlots.Contains(saleSlot) || !salePiece.Equals(gear.Storage.At(saleSlot).Value)))
                {saleSlot=-1;confirmGear=false;}
                if(!awaitingSaleSelection && items.Count>0 && saleSlot<0 && (!merchantSelection.HasValue || !items.Contains(merchantSelection.Value)))
                {merchantSelection=items[0];sellCount=1;}
                for(int i=0;i<items.Count;i++)
                {
                    var item=items[i];
                    int copies=buying?merchantStock.FindAll(x=>x==item).Count:treasures.Count(item);
                    string suffix=buying?(copies>1?$"  ×{copies}":""):"  "+TreasureInventory.Quantity(item,copies);
                    DrawOffer(i,TreasureInventory.Name(item)+suffix,(buying?CampaignLoot.BuyPrice(item):CampaignLoot.SellPrice(item)).ToString(),item==merchantSelection,item,default);
                }
                for(int i=0;i<saleSlots.Count;i++)
                {
                    int slot=saleSlots[i];
                    var piece=gear.Storage.At(slot).Value;
                    string condition=piece.weapon?"Weapon":$"Armor {piece.HP}/{piece.MaxHP}";
                    DrawOffer(items.Count+i,$"{GearName(piece)}\n<size=80%>Slot {slot+1}   ·   {condition}</size>",
                        CampaignLoot.GearSalePrice(piece).ToString(),slot==saleSlot,null,piece);
                }
                if(saleSlot>=0)
                {
                    int price=CampaignLoot.GearSalePrice(salePiece);
                    merchantDetailName.text=GearName(salePiece);
                    merchantDetailEffect.text=$"Carried slot {saleSlot+1}\n"+(salePiece.weapon?$"Weapon bonus +{salePiece.rank}":
                        $"Durability {salePiece.HP}/{salePiece.MaxHP}   ·   Resistance {salePiece.resistance}");
                    shopReason.text=confirmGear?"This sale is permanent. Select another row to cancel.":"";
                    merchantTradeLabel.text=(confirmGear?"Confirm sale":"Sell")+$" for {price} Silver";
                    merchantTrade.interactable=true;
                    return;
                }
                if(!merchantSelection.HasValue)
                {
                    shopArt.enabled=false;
                    merchantDetailName.text="Select an item or gear";
                    merchantTrade.gameObject.SetActive(false);
                    return;
                }
                var entry=merchantSelection.Value;
                merchantDetailName.text=TreasureInventory.Name(entry);
                merchantDetailEffect.text=$"<color=#91DED1>{PouchContext(entry)}   ·   Faith {PouchCost(entry)}   ·   Owned {treasures.Count(entry)}</color>\n{TreasureInventory.Description(entry)}";
                if(buying)
                {
                    shopReason.text=BuyRestriction(entry);
                    merchantTradeLabel.text=$"Buy for {CampaignLoot.BuyPrice(entry)} Silver";
                }
                else
                {
                    int limit=SaleLimit(entry);
                    sellCount=Mathf.Clamp(sellCount,1,limit);
                    fewer.gameObject.SetActive(limit>1);
                    more.gameObject.SetActive(limit>1);
                    shopQuantity.gameObject.SetActive(limit>1);
                    fewer.interactable=sellCount>1;
                    more.interactable=sellCount<limit;
                    shopQuantity.text=$"Quantity   {sellCount}";
                    if(TreasureInventory.IsTreasure(entry))shopReason.text="Sells the treasure with all charges";
                    merchantTradeLabel.text=$"Sell for {CampaignLoot.SellPrice(entry)*sellCount} Silver";
                }
            }
            merchantTrade.interactable=tradeTab==TradeTab.Sell || shopReason.text=="";
            if(shopReason.text=="Not enough silver" && feedback=="")merchantMessage.text="Perhaps something a little less costly?";
        }
    }
}
