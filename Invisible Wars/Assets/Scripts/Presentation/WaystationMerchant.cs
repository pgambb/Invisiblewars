using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private GameObject merchantPanel;
        private Button merchantDoor;
        private Button merchantBack;
        private TMP_Text merchantBalance;
        private TMP_Text merchantMessage;
        private TMP_Text merchantDetailName, merchantDetailEffect, merchantTradeLabel;
        private Button merchantTrade;
        private Treasure? merchantSelection;
        private bool merchantBuying;
        private readonly Button[] merchantBuyButtons = new Button[8];
        private readonly Button[] merchantSellButtons = new Button[12];
        private List<Treasure> merchantStock;
        private readonly List<Treasure> merchantHeld = new List<Treasure>();

        private const int VaultRent = 2;
        private GameObject gearVault;
        private RectTransform vaultWindow;
        private Button vaultDoor, vaultDeposit, vaultBack, retireParcel;
        private bool confirmRetire, pouchVaultTab;
        private int vaultPage;
        private Button vaultTab, vaultPrev, vaultNext;
        private readonly List<Treasure> vaultPouch = new();
        private int VaultIndex(int row) => vaultPage * vaultSlots.Length + row;
        private Button vaultPrimary, vaultSecondary, wornTab;
        private TMP_Text vaultDetail;
        private RawImage vaultIcon;
        private int vaultSelected;
        private bool viewingWorn;
        private TMP_Text vaultInfo;
        private readonly Button[] vaultSlots = new Button[6];
        private bool VaultRented => gear.Storage.rentalChapter == (int)chapter + 1;

        private void CreateGearVault(Transform screen, RectTransform inn)
        {
            vaultDoor = AddButton("Gear vault", inn, .76f, .97f, OpenGearVault, .70f, .95f);
            var overlay = AddPanel("Vault backdrop", screen, Vector2.zero, Vector2.one);
            overlay.GetComponent<Image>().color = new Color(0,0,0,.24f);
            var panel = vaultWindow = AddPanel("Inn gear vault", overlay, Vector2.zero, Vector2.one);
            RpgUi.Frame(panel, RpgUi.Gold);
            gearVault = overlay.gameObject;
            vaultInfo = DockText("Vault summary",panel,.05f,.86f,.92f,.97f,24,RpgUi.Gold);
            var details = AddPanel("Inspect selection", panel, new Vector2(.53f,.32f),new Vector2(.96f,.84f));
            RpgUi.Frame(details,RpgUi.Gold);
            vaultIcon = PouchIcon(details,.13f,.84f,42);
            vaultDetail = DockText("Description",details,.07f,.06f,.94f,.69f,19,RpgUi.Ivory);
            vaultDetail.alignment = TextAlignmentOptions.TopLeft;
            for (int i = 0; i < vaultSlots.Length; i++)
            {
                int slot = i;
                float top = .83f - .083f * i;
                vaultSlots[i] = AddButton("Inspect",panel,.04f,.51f, () => {
                    vaultSelected = VaultIndex(slot);
                    confirmRetire = false;
                    RefreshVault();
                },top-.077f,top);
            }
            vaultPrimary = AddButton("Equip",panel,.53f,.74f,ActivateVaultSelection,.215f,.305f);
            vaultSecondary = AddButton("Exchange",panel,.75f,.96f,() => UseVaultRow(vaultSelected,true),.215f,.305f);
            vaultTab = AddButton("Pouch",panel,.04f,.20f,() => SetVaultView(viewingWorn || !pouchVaultTab,false),.215f,.305f);
            wornTab = AddButton("Worn",panel,.21f,.36f,() => SetVaultView(false,!viewingWorn),.215f,.305f);
            vaultPrev = AddButton("<",panel,.37f,.43f,() => {vaultSelected = --vaultPage * vaultSlots.Length; RefreshVault();},.215f,.305f);
            vaultNext = AddButton(">",panel,.44f,.51f,() => {vaultSelected = ++vaultPage * vaultSlots.Length; RefreshVault();},.215f,.305f);
            retireParcel = AddButton("Leave parcel", panel, .04f,.29f, () => {
                var storage = gear.Storage;
                if (MenuIsOpen || !gearVault.activeSelf || !storage.carrying) return;
                if (confirmRetire) { storage.carrying = false; gear = gear.WithStorage(storage); }
                confirmRetire = !confirmRetire && storage.carrying;
                RefreshVault();
            }, .06f,.16f);
            vaultDeposit = AddButton("Deposit parcel", panel, .30f,.69f, UseVault, .07f,.19f);
            vaultBack = AddButton("Back",panel,.70f,.95f, () => {
                gearVault.SetActive(false);
                innPanel.SetActive(true);
                EventSystem.current?.SetSelectedGameObject(vaultDoor.gameObject);
            }, .07f,.19f);
            gearVault.SetActive(false);
        }

        private void OpenGearVault()
        {
            if (MenuIsOpen || healingScroll || !innPanel.activeSelf) return;
            innPanel.SetActive(false);
            gearVault.SetActive(true);
            PlaceCombatFrame(vaultWindow, LayoutPart.Pouch);
            viewingWorn = pouchVaultTab = false; vaultSelected = vaultPage = 0;
            confirmRetire = false;
            RefreshVault();
            EventSystem.current?.SetSelectedGameObject(vaultBack.gameObject);
        }

        private void RefreshVault()
        {
            var storage = gear.Storage;
            int count = storage.vault?.Length ?? 0;
            retireParcel.gameObject.SetActive(storage.carrying);
            retireParcel.GetComponentInChildren<TMP_Text>().text = confirmRetire ? "Confirm discard" : "Discard parcel";
            vaultPouch.Clear();
            foreach (var item in TreasureInventory.Pool)
                if (treasures.Count(item) > 0) vaultPouch.Add(item);
            int rows = viewingWorn ? 2 : pouchVaultTab ? vaultPouch.Count : storage.Count;
            vaultSelected = Mathf.Clamp(vaultSelected,0,Mathf.Max(0,rows - 1));
            vaultPage = vaultSelected / vaultSlots.Length;
            vaultPrev.interactable = vaultPage > 0;
            vaultNext.interactable = VaultIndex(vaultSlots.Length) < rows;
            vaultTab.GetComponentInChildren<TMP_Text>().text = pouchVaultTab ? "Stored" : "Pouch";
            wornTab.GetComponentInChildren<TMP_Text>().text = viewingWorn ? "Stored" : "Equipped";
            string view = viewingWorn ? "Equipped" : pouchVaultTab ? "Pouch" : "Stored";
            vaultInfo.text = $"Inn vault  {storage.Count}/{GearStorage.Capacity}  |  {campaignLoot.Silver} silver  |  {view}";
            vaultDeposit.GetComponentInChildren<TMP_Text>().text = VaultRented ? "Deposit parcel" : $"Rent ({VaultRent} silver)";
            vaultDeposit.interactable = VaultRented ? storage.carrying && storage.Count < GearStorage.Capacity : campaignLoot.Silver >= VaultRent;
            vaultDetail.text = rows == 0 ? $"The {view.ToLowerInvariant()} list is empty." : "";
            if (storage.carrying) vaultDeposit.GetComponentInChildren<TMP_Text>().text += "\n" + storage.parcel.Label(occupation);
            vaultPrimary.gameObject.SetActive(rows > 0);
            vaultSecondary.gameObject.SetActive(false);
            vaultIcon.enabled = false;
            for (int i = 0; i < vaultSlots.Length; i++)
            {
                int index = VaultIndex(i);
                var button = vaultSlots[i];
                button.gameObject.SetActive(index < rows);
                if (index >= rows) continue;
                bool selected = index == vaultSelected;
                string label;
                if (viewingWorn || (!pouchVaultTab && index < count))
                {
                    var piece = viewingWorn ? gear.Worn(index == 0) : storage.vault[index];
                    label = piece.Label(occupation);
                    if (selected)
                    {
                        vaultDetail.text = $"{label}\n\n" + (piece.weapon ? $"Weapon bonus +{piece.rank}" :
                            $"Chest armor  |  {piece.HP}/{piece.MaxHP} HP\nResistance: {piece.resistance}") +
                            (viewingWorn ? "\n\nCurrently equipped." : "\n\nReplaces " + gear.Worn(piece.weapon).Label(occupation));
                        SetVaultAction(vaultPrimary,viewingWorn ? "Unequip to vault" : CanStoreWorn(gear.Worn(piece.weapon)) ? "Swap equipped" : "Equip", VaultRented &&
                            (!viewingWorn || (CanStoreWorn(piece) && storage.Count < GearStorage.Capacity)));
                        if (!viewingWorn && storage.carrying) SetVaultAction(vaultSecondary,"Swap parcel",VaultRented);
                    }
                }
                else
                {
                    var item = pouchVaultTab ? vaultPouch[index] : storage.supplies[index-count].item;
                    int qty = pouchVaultTab ? treasures.Count(item) : storage.supplies[index-count].count;
                    label = $"{TreasureInventory.Name(item)}  x{qty}";
                    if (selected)
                    {
                        vaultDetail.text = $"{label}\n{(TreasureInventory.IsTreasure(item) ? "Treasure" : "Item")}  |  {PouchContext(item)}\n\n{TreasureInventory.Description(item)}\n\nFaith cost: {PouchCost(item)}";
                        vaultIcon.texture = pouchRows[(int)item].GetComponentInChildren<RawImage>(true)?.texture;
                        vaultIcon.enabled = vaultIcon.texture != null;
                        SetVaultAction(vaultPrimary,pouchVaultTab ? "Deposit stack" : "Withdraw stack",
                            VaultRented && (pouchVaultTab ? storage.Count < GearStorage.Capacity : treasures.Copy().AcceptStack(item,qty)));
                        if (!pouchVaultTab && item != Treasure.Fieldstone)
                            SetVaultAction(vaultSecondary,$"Sell one (+{CampaignLoot.SellPrice(item)})",VaultRented);
                    }
                }
                button.GetComponentInChildren<TMP_Text>().text = (selected ? ">  " : "") + label;
            }
        }

        private static void SetVaultAction(Button button,string label,bool available)
        {
            button.gameObject.SetActive(true);
            button.GetComponentInChildren<TMP_Text>().text = label;
            button.interactable = available;
        }

        private void SetVaultView(bool pouch,bool worn)
        {
            pouchVaultTab = pouch;
            viewingWorn = worn;
            vaultSelected = 0;
            confirmRetire = false;
            RefreshVault();
        }

        private static bool CanStoreWorn(GearPiece piece) => piece.rank > 0 || piece.resistance != ChestResistance.None;

        private void ActivateVaultSelection()
        {
            if (!viewingWorn) { UseVaultRow(vaultSelected,false); return; }
            if (MenuIsOpen || !gearVault.activeSelf || !VaultRented) return;
            var storage = gear.Storage;
            var piece = gear.Worn(vaultSelected == 0);
            if (!CanStoreWorn(piece) || storage.Count >= GearStorage.Capacity) return;
            var pieces = new List<GearPiece>(storage.vault ?? System.Array.Empty<GearPiece>()) { piece };
            storage.vault = pieces.ToArray();
            gear = gear.WithStorage(storage).Equip(new GearPiece { weapon = piece.weapon });
            if (occupation == HeroOccupation.ProdigalSon) boardActors?.SetOccupation(occupation, EquippedCombatClip);
            RefreshVault();
        }

        private void UseVaultRow(int index, bool secondary)
        {
            if (MenuIsOpen || !gearVault.activeSelf || !VaultRented || index < 0) return;
            var storage = gear.Storage;
            var supplies = new List<StoredSupply>(storage.supplies ?? System.Array.Empty<StoredSupply>());
            int pieces = storage.vault?.Length ?? 0;
            if (pouchVaultTab)
            {
                if (secondary || index >= vaultPouch.Count || storage.Count >= GearStorage.Capacity) return;
                var item = vaultPouch[index];
                int count = treasures.RemoveStack(item);
                if (count == 0) return;
                supplies.Add(new StoredSupply { item = item, count = count });
            }
            else if (index < pieces)
            {
                if (secondary) ExchangeParcel(index); else EquipFromVault(index);
                return;
            }
            else
            {
                int slot = index - pieces;
                if (slot >= supplies.Count) return;
                var entry = supplies[slot];
                if (secondary)
                {
                    if (entry.item == Treasure.Fieldstone) return;
                    campaignLoot.ChangeSilver(CampaignLoot.SellPrice(entry.item));
                    if (--entry.count == 0) supplies.RemoveAt(slot); else supplies[slot] = entry;
                }
                else
                {
                    if (!treasures.AcceptStack(entry.item,entry.count)) return;
                    supplies.RemoveAt(slot);
                }
            }
            storage.supplies = supplies.ToArray();
            gear = gear.WithStorage(storage);
            RefreshVault();
        }

        private void UseVault()
        {
            if (MenuIsOpen || !gearVault.activeSelf) return;
            var storage = gear.Storage;
            if (!VaultRented)
            {
                if (!campaignLoot.TrySpendSilver(VaultRent)) return;
                storage.rentalChapter = (int)chapter + 1;
            }
            else
            {
                if (!storage.carrying || storage.Count >= GearStorage.Capacity) return;
                var pieces = new List<GearPiece>(storage.vault ?? System.Array.Empty<GearPiece>()) { storage.parcel };
                storage.vault = pieces.ToArray();
                storage.carrying = false;
            }
            gear = gear.WithStorage(storage);
            RefreshVault();
        }

        private void ExchangeParcel(int index)
        {
            var storage = gear.Storage;
            if (MenuIsOpen || !gearVault.activeSelf || !VaultRented || !storage.carrying ||
                storage.vault == null || index < 0 || index >= storage.vault.Length) return;
            confirmRetire = false;
            storage.vault = (GearPiece[])storage.vault.Clone();
            (storage.parcel, storage.vault[index]) = (storage.vault[index], storage.parcel);
            gear = gear.WithStorage(storage);
            RefreshVault();
        }

        private void EquipFromVault(int index)
        {
            var storage = gear.Storage;
            if (MenuIsOpen || !gearVault.activeSelf || !VaultRented || storage.vault == null ||
                index < 0 || index >= storage.vault.Length) return;
            var pieces = new List<GearPiece>(storage.vault);
            var piece = pieces[index];
            var old = gear.Worn(piece.weapon);
            if (!CanStoreWorn(old) && old.wear == 0) pieces.RemoveAt(index);
            else pieces[index] = old;
            storage.vault = pieces.ToArray();
            gear = gear.WithStorage(storage).Equip(piece);
            if (occupation == HeroOccupation.ProdigalSon) boardActors?.SetOccupation(occupation, EquippedCombatClip);
            RefreshVault();
        }

        private bool HasWaystationMerchant => betweenBoards && NextChapter.HasValue && ((int)chapter + 1) % 2 == 0;

        private void CreateWaystationMerchant(Transform screen, RectTransform innControls)
        {
            merchantDoor = AddButton("Visit Merchant", innControls, 0.65f, 0.93f, OpenMerchant, 0.08f, 0.38f);
            merchantDoor.gameObject.SetActive(false);
            var overlay = AddPanel("Waystation Merchant", screen, Vector2.zero, Vector2.one);
            overlay.GetComponent<Image>().color = new Color32(14, 10, 9, 148);
            merchantPanel = overlay.gameObject;
            var panel = AddPanel("Merchant Counter", overlay, new Vector2(0.14f, 0.12f), new Vector2(0.86f, 0.88f));
            RpgUi.Frame(panel, RpgUi.Gold);

            MerchantText("Shop Title", panel, new Vector2(0.05f, 0.87f), new Vector2(0.33f, 0.98f), "Waystation Merchant", 32, RpgUi.Gold);
            AddButton("Repair 2 HP (1 silver)",panel,.34f,.64f, () =>
            {
                if (MenuIsOpen || !merchantPanel.activeSelf || gear.Storage.armorWear == 0 || !campaignLoot.TrySpendSilver(1)) return;
                int hp = RepairArmor(2);
                RefreshMerchant($"Restored {hp} Armor HP.");
            },.895f,.967f);
            merchantBalance = MerchantText("Shop Balance", panel, new Vector2(0.67f, 0.87f), new Vector2(0.96f, 0.98f), "", 20, RpgUi.Ivory);
            MerchantText("Buy Heading", panel, new Vector2(0.05f, 0.82f), new Vector2(0.55f, 0.87f), "Buy", 21, RpgUi.Gold);
            MerchantText("Sell Heading", panel, new Vector2(0.61f, 0.82f), new Vector2(0.96f, 0.87f), "Sell one", 21, RpgUi.Gold);

            for (int i = 0; i < merchantBuyButtons.Length; i++)
            {
                int slot = i;
                float top = 0.81f - i * 0.062f;
                merchantBuyButtons[i] = AddButton("Buy item", panel, 0.05f, 0.56f, () => InspectMerchantItem(slot, true), top - 0.054f, top);
            }
            for (int i = 0; i < merchantSellButtons.Length; i++)
            {
                int slot = i;
                float top = 0.81f - i * 0.062f;
                merchantSellButtons[i] = AddButton("Sell item", panel, 0.61f, 0.96f, () => InspectMerchantItem(slot, false), top - 0.054f, top);
            }
            var details = AddPanel("Merchant Item Details", panel, new Vector2(.05f, .133f), new Vector2(.96f, .30f));
            details.GetComponent<Image>().color = RpgUi.Deep;
            RpgUi.Frame(details, RpgUi.Gold);
            merchantDetailName = MerchantText("Item Name and Use", details, new Vector2(.028f, .59f), new Vector2(.972f, .96f),
                "", 18, RpgUi.Gold);
            merchantDetailEffect = MerchantText("Item Effect", details, new Vector2(.028f, .07f), new Vector2(.972f, .56f),
                "", 17, RpgUi.Ivory);
            merchantMessage = MerchantText("Shop Feedback", panel, new Vector2(.05f, .027f), new Vector2(.43f, .12f),
                "", 16, RpgUi.Ivory);
            merchantTrade = AddButton("Buy item", panel, .46f, .71f, TradeMerchantSelection, .035f, .111f);
            RpgUi.StyleButton(merchantTrade, primary: true);
            merchantTradeLabel = merchantTrade.GetComponentInChildren<TMP_Text>();
            merchantBack = AddButton("Back to Waystation", panel, .73f, .96f, CloseMerchant, .035f, .111f);
            merchantPanel.SetActive(false);
        }

        private TMP_Text MerchantText(string objectName, RectTransform parent, Vector2 min, Vector2 max,
            string text, float maxSize, Color color)
        {
            var label = AddText(objectName, parent, min, max);
            label.alignment = TextAlignmentOptions.MidlineLeft;
            label.fontSizeMax = maxSize;
            label.color = color;
            label.text = text;
            return label;
        }

        private void OpenMerchant()
        {
            if (MenuIsOpen || !HasWaystationMerchant || !innPanel.activeSelf)
                return;

            merchantStock ??= CampaignLoot.MerchantStock(encounterSeed ^ 17341);
            innPanel.SetActive(false);
            merchantPanel.SetActive(true);
            merchantSelection = null;
            RefreshMerchant("", selectFirst: true);
        }

        private void CloseMerchant()
        {
            if (!merchantPanel.activeSelf)
                return;
            merchantPanel.SetActive(false);
            innPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(merchantDoor.gameObject);
        }

        private void InspectMerchantItem(int slot, bool buying)
        {
            var items = buying ? merchantStock : merchantHeld;
            if (MenuIsOpen || !merchantPanel.activeSelf || slot < 0 || slot >= items.Count)
                return;
            merchantBuying = buying;
            merchantSelection = items[slot];
            RefreshMerchant("");
        }

        private void TradeMerchantSelection()
        {
            if (MenuIsOpen || !merchantPanel.activeSelf || merchantSelection is not Treasure item)
                return;
            if (!merchantBuying)
            {
                if (campaignLoot.TrySell(item, treasures))
                    RefreshMerchant($"Sold one {TreasureInventory.Name(item)}.");
                return;
            }

            int slot = merchantStock.IndexOf(item);
            if (slot < 0)
                return;
            if (!campaignLoot.TryBuy(item, treasures))
            {
                RefreshMerchant(campaignLoot.Silver < CampaignLoot.BuyPrice(item)
                    ? "You need more silver." : "There is no room for this item. Sell one first.");
                return;
            }
            if (item is not (Treasure.RepairKit or Treasure.Remedy or Treasure.PilgrimsSalve)) merchantStock.RemoveAt(slot);
            RefreshMerchant($"Bought {TreasureInventory.Name(item)}.");
        }

        private void RefreshMerchant(string feedback, bool selectFirst = false)
        {
            merchantBalance.text = $"{campaignLoot.Silver} silver\nItems {treasures.ItemCount}/{treasures.ItemCapacity} · Treasures {treasures.TreasureCount}/{treasures.TreasureCapacity}";
            merchantMessage.text = merchantStock.Count == 0 ? feedback + " The shelves are empty." : feedback;
            merchantHeld.Clear();
            foreach (var item in TreasureInventory.Pool)
                if (item != Treasure.Fieldstone && treasures.Count(item) > 0)
                    merchantHeld.Add(item);

            if (merchantSelection is not Treasure selectedItem ||
                !(merchantBuying ? merchantStock : merchantHeld).Contains(selectedItem))
            {
                merchantSelection = null;
                if (selectFirst)
                {
                    merchantBuying = merchantStock.Count > 0;
                    var items = merchantBuying ? merchantStock : merchantHeld;
                    if (items.Count > 0)
                        merchantSelection = items[0];
                }
            }
            UpdateMerchantDetails();
            UpdateMerchantRows(merchantBuyButtons, merchantStock, buying: true);
            UpdateMerchantRows(merchantSellButtons, merchantHeld, buying: false);
            var selected = EventSystem.current?.currentSelectedGameObject;
            if (selected == null || !selected.activeInHierarchy || !selected.transform.IsChildOf(merchantPanel.transform))
            {
                var first = System.Array.Find(merchantBuyButtons, button => button.gameObject.activeSelf);
                var firstOwned = System.Array.Find(merchantSellButtons, button => button.gameObject.activeSelf);
                EventSystem.current?.SetSelectedGameObject((first ?? firstOwned ?? merchantBack).gameObject);
            }
        }

        private void UpdateMerchantDetails()
        {
            merchantTrade.gameObject.SetActive(merchantSelection.HasValue);
            if (merchantSelection is not Treasure item)
            {
                merchantDetailName.text = merchantStock.Count + merchantHeld.Count == 0
                    ? "No items to inspect" : "Select an item to inspect it";
                merchantDetailEffect.text = "";
                return;
            }
            string kind = TreasureInventory.IsTreasure(item) ? "Treasure" : "Item";
            merchantDetailName.text = $"{TreasureInventory.Name(item)}  ·  {kind}  ·  {TreasureInventory.UseLocation(item)}";
            merchantDetailEffect.text = TreasureInventory.Description(item);
            merchantTradeLabel.text = merchantBuying
                ? $"Buy · {CampaignLoot.BuyPrice(item)} silver" : $"Sell one · +{CampaignLoot.SellPrice(item)} silver";
        }

        private void UpdateMerchantRows(Button[] buttons, List<Treasure> items, bool buying)
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                var button = buttons[i];
                button.gameObject.SetActive(i < items.Count);
                if (!button.gameObject.activeSelf)
                    continue;
                var item = items[i];
                var label = button.GetComponentInChildren<TMP_Text>();
                label.fontSizeMax = 17f;
                string row = buying
                    ? $"{TreasureInventory.Name(item)} | {CampaignLoot.BuyPrice(item)} silver"
                    : $"{TreasureInventory.Name(item)} x{treasures.Count(item)} | +{CampaignLoot.SellPrice(item)} silver";
                label.text = merchantBuying == buying && merchantSelection == item ? $"> {row}" : row;
            }
        }
    }
}
