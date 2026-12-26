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
        private Image shopSeal;
        private Button fewer, more;
        private readonly System.Collections.Generic.List<int> saleSlots=new();
        private int saleSlot=-1;
        private bool awaitingSaleSelection;
        private GearPiece salePiece;
        private bool confirmGear;
        private int sellCount=1, repairIndex;
        private readonly ManuscriptButton[] tradeTabs = new ManuscriptButton[3];
        private readonly List<int> shopArmor=new();
        private readonly List<(ManuscriptButton Button, RawImage Art, TMP_Text Name, TMP_Text Price)> offers=new();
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

        private const int OfferPitch = 84, OfferHeight = 78;

        private void BuildShop(RectTransform overlay)
        {
            merchantWindow = AddPanel("Merchant Window", overlay, Vector2.zero, Vector2.one);
            DrawShop(merchantWindow, false);
        }

        private void DrawShop(RectTransform page, bool preview)
        {
            ManuscriptPage(page, preview);
            var title = PageTitle(page, "Waystation Merchant", .046f, .85f, .703f, .958f);
            MerchantArt(PouchIcon(page, .743f, .905f, 46), 0);
            var balance = ShopText(page, "35 Silver", .775f, .863f, .945f, .951f, 25, PageInk, TextAlignmentOptions.Left);
            balance.fontStyle = FontStyles.Bold;
            for (int i = 0; i < tradeTabs.Length; i++)
            {
                var tab = (TradeTab)i;
                float x = .058f + i * .302f;
                var button = Ribbon(page, tab.ToString(), x, .739f, x+.282f, .849f,
                    () => SelectTradeTab(tab), preview, i == 0);
                if (!preview) tradeTabs[i] = button;
            }
            GearPanel(page, "Divider", .517f, .15f, .519f, .713f, Brass);
            GearPanel(page, "Footer rule", .052f, .134f, .948f, .137f, Brass);
            var list = GearPanel(page, "Stock", .046f, .15f, .505f, .72f, Color.clear);
            var viewport = GearPanel(list, "Browse", 0, 0, .945f, 1, Color.clear);
            viewport.gameObject.AddComponent<RectMask2D>();
            var content = GearPanel(viewport, "Rows", 0, 1, 1, 1, Color.clear);
            content.pivot = Vector2.up;
            var rail = GearPanel(list, "Scroll", .961f, 0, .993f, 1, PageInk);
            var thumb = GearPanel(rail, "Thumb", 0, 0, 1, 1, RpgUi.Gold);
            var seal = InkArt(page, "medallion", .645f, .507f, .825f, .727f);
            seal.preserveAspect = true;
            var art = PouchIcon(page, .735f, .617f, 132);
            var name = ShopText(page, "", .532f, .444f, .939f, .507f, 26, PageInk);
            name.fontStyle = FontStyles.Bold;
            var detail = ShopText(page, "", .539f, .333f, .935f, .442f, 20, PageInk);
            var action = Ribbon(page, "Trade", .56f, .145f, .917f, .244f, TradeMerchantSelection, preview, true, 23);
            var capacity = ShopText(page, "Items  6/6      Treasures  3/3", .057f, .046f, .322f, .124f, 19, PageInk, TextAlignmentOptions.Left);
            var message = ShopText(page, "Welcome, traveler. The road ahead is a dangerous one.", .327f, .042f, .661f, .125f, 18, Rubric);
            message.fontStyle = FontStyles.Italic;
            var back = Ribbon(page, "Back to Waystation", .665f, .033f, .954f, .129f, CloseMerchant, preview, size:21);
            if (preview)
            {
                // No ScrollRect or active buttons to intercept Arrange UI drags.
                thumb.anchorMin = new Vector2(0, .5f);
                var stock = new[]{Treasure.RepairKit, Treasure.Remedy, Treasure.PilgrimsSalve, Treasure.OilAndWine, Treasure.CakeAndWater};
                for (int i=0; i<stock.Length; i++)
                {
                    var row = CreateOffer(content, i, true);
                    row.Name.text = TreasureInventory.Name(stock[i]);
                    row.Price.text = CampaignLoot.BuyPrice(stock[i]).ToString();
                    SupplyArt(row.Art, stock[i]);
                }
                SupplyArt(art, stock[0]);
                name.text = TreasureInventory.Name(stock[0]);
                detail.text = SupplyDetails(stock[0], 2);
                action.GetComponentInChildren<TMP_Text>(true).text = $"Buy for {CampaignLoot.BuyPrice(stock[0])} Silver";
                return;
            }

            merchantTitle = title;
            merchantBalance = balance;
            shopCapacity = capacity;
            merchantMessage = message;
            merchantBack = back;
            shopContent = content;
            shopScroll = list.gameObject.AddComponent<ScrollRect>();
            shopScroll.horizontal = false;
            shopScroll.movementType = ScrollRect.MovementType.Clamped;
            shopScroll.scrollSensitivity = 48;
            shopScroll.viewport = viewport;
            shopScroll.content = content;
            list.GetComponent<Image>().raycastTarget = true;
            rail.GetComponent<Image>().raycastTarget = true;
            var bar = rail.gameObject.AddComponent<Scrollbar>();
            bar.direction = Scrollbar.Direction.BottomToTop;
            bar.handleRect = thumb;
            bar.targetGraphic = thumb.GetComponent<Image>();
            bar.targetGraphic.raycastTarget = true;
            shopScroll.verticalScrollbar = bar;
            shopScroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            shopSeal = seal;
            shopArt = art;
            merchantDetailName = name;
            merchantDetailEffect = detail;
            merchantTrade = action;
            merchantTradeLabel = action.GetComponentInChildren<TMP_Text>(true);
            repairRail = GearPanel(page, "Durability", .579f, .302f, .893f, .326f, PageInk);
            RpgUi.Frame(repairRail, Brass);
            repairFill = GearPanel(repairRail, "Condition", 0, .12f, 1, .88f, new Color32(31,148,140,255));
            fewer = Ribbon(page, "−", .567f, .273f, .663f, .338f, () => ChangeQuantity(-1), false);
            more = Ribbon(page, "+", .811f, .273f, .907f, .338f, () => ChangeQuantity(1), false);
            shopQuantity = ShopText(page, "", .664f, .273f, .81f, .338f, 19, PageInk);
            shopReason = ShopText(page, "", .535f, .231f, .938f, .28f, 18, Rubric);
        }

        private string SupplyDetails(Treasure item, int owned) =>
            $"<color=#135956>{PouchContext(item)}   ·   Faith {PouchCost(item)}   ·   Owned {owned}</color>\n{TreasureInventory.Description(item)}";

        private (ManuscriptButton Button, RawImage Art, TMP_Text Name, TMP_Text Price) CreateOffer(RectTransform parent, int slot, bool preview)
        {
            var button = InkButton(parent, "Inspect", 0, 1, 1, 1, () => {
                if (preview || MenuIsOpen) return;
                if (tradeTab == TradeTab.Repair) { repairIndex = slot; RefreshMerchant(""); }
                else InspectMerchantItem(slot, tradeTab == TradeTab.Buy);
            });
            var box = (RectTransform)button.transform;
            box.pivot = Vector2.up;
            box.sizeDelta = new Vector2(0, OfferHeight);
            box.anchoredPosition = Vector2.down * (OfferPitch * slot);
            var icon = PouchIcon(box, .111f, .5f, 60);
            var label = ShopText(box, "", .196f, .093f, .734f, .918f, 21, Parchment, TextAlignmentOptions.Left);
            MerchantArt(PouchIcon(box, .784f, .5f, 28), 0);
            var price = ShopText(box, "", .818f, .1f, .901f, .91f, 21, Parchment);
            price.fontStyle = FontStyles.Bold;
            button.Bind(InkSprite("row"), InkSprite("row-selected"), label, price, null, null);
            if (preview)
            {
                button.enabled = false;
                button.image.raycastTarget = false;
                button.Refresh(slot == 0);
            }
            return (button, icon, label, price);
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
            if (offers.Count <= index) offers.Add(CreateOffer(shopContent, index, false));
            var offer = offers[index];
            offer.Button.gameObject.SetActive(true);
            offer.Button.Refresh(selected);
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
                if(height>0 && (index*OfferPitch<offset || index*OfferPitch+OfferHeight>offset+height))
                {
                    shopScroll.StopMovement();
                    shopContent.anchoredPosition=Vector2.up*Mathf.Max(0,Mathf.Clamp(offset,index*OfferPitch+OfferHeight-height,index*OfferPitch));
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
            for(int i=0;i<3;i++)tradeTabs[i].Refresh(i==(int)tradeTab);
            merchantBalance.text=$"{campaignLoot.Silver:N0} Silver";
            shopCapacity.text=$"Items  {treasures.ItemCount}/{treasures.ItemCapacity}      Treasures  {treasures.TreasureCount}/{treasures.TreasureCapacity}";
            var items=buying?merchantRows:merchantHeld;
            saleSlots.Clear();
            if(tradeTab==TradeTab.Sell)
                for(int i=0;i<GearStorage.CarryCapacity;i++)
                    if(gear.Storage.At(i).HasValue)saleSlots.Add(i);
            int count=repair?shopArmor.Count:items.Count+saleSlots.Count;
            shopContent.sizeDelta=new Vector2(0,Mathf.Max(0,(count-1)*OfferPitch+OfferHeight));
            for(int i=count;i<offers.Count;i++)offers[i].Button.gameObject.SetActive(false);
            bool empty=count==0;
            shopSeal.enabled=shopArt.enabled=!empty;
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
                merchantDetailName.text=buying?"The shelves are empty":repair?"Nothing to repair":"Nothing to sell";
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
                        $"Durability {salePiece.HP}/{salePiece.MaxHP}   ·   {salePiece.Trait}");
                    shopReason.text=confirmGear?"This sale is permanent. Select another row to cancel.":"";
                    merchantTradeLabel.text=(confirmGear?"Confirm sale":"Sell")+$" for {price} Silver";
                    merchantTrade.interactable=true;
                    return;
                }
                if(!merchantSelection.HasValue)
                {
                    shopSeal.enabled=shopArt.enabled=false;
                    merchantDetailName.text="Select an item or gear";
                    merchantTrade.gameObject.SetActive(false);
                    return;
                }
                var entry=merchantSelection.Value;
                merchantDetailName.text=TreasureInventory.Name(entry);
                merchantDetailEffect.text=SupplyDetails(entry,treasures.Count(entry));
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
