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
        private Button vaultDoor, vaultDeposit, vaultBack, retireParcel;
        private bool confirmRetire;
        private readonly Button[] vaultExchanges = new Button[6];
        private TMP_Text vaultInfo;
        private readonly Button[] vaultSlots = new Button[6];
        private bool VaultRented => gear.Storage.rentalChapter == (int)chapter + 1;

        private void CreateGearVault(Transform screen, RectTransform inn)
        {
            vaultDoor = AddButton("Gear vault", inn, .76f, .97f, OpenGearVault, .70f, .95f);
            var panel = AddPanel("Inn gear vault", screen, new Vector2(.22f,.11f), new Vector2(.78f,.89f));
            RpgUi.Frame(panel, RpgUi.Gold);
            gearVault = panel.gameObject;
            vaultInfo = AddText("Vault summary", panel, new Vector2(.06f,.76f), new Vector2(.94f,.97f));
            for (int i = 0; i < vaultSlots.Length; i++)
            {
                int index = i;
                float top = .74f - .081f * i;
                vaultSlots[i] = AddButton("Equip stored piece", panel, .08f, .68f, () => EquipFromVault(index), top-.07f, top);
                vaultExchanges[i] = AddButton("Swap parcel", panel, .70f, .94f, () => ExchangeParcel(index), top-.07f, top);
            }
            retireParcel = AddButton("Leave parcel", panel, .06f,.41f, () => {
                var storage = gear.Storage;
                if (MenuIsOpen || !gearVault.activeSelf || !storage.carrying) return;
                if (confirmRetire) { storage.carrying = false; gear = gear.WithStorage(storage); }
                confirmRetire = !confirmRetire && storage.carrying;
                RefreshVault();
            }, .207f,.274f);
            vaultDeposit = AddButton("Deposit parcel", panel, .06f,.67f, UseVault, .07f,.19f);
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
            vaultInfo.text = $"Inn gear vault  {count}/{vaultSlots.Length}  |  {campaignLoot.Silver} silver\n" +
                (storage.carrying ? "Parcel: " + storage.parcel.Label(occupation) : "Your parcel is empty.");
            vaultDeposit.GetComponentInChildren<TMP_Text>().text = VaultRented ? "Deposit parcel" : $"Rent for this board ({VaultRent} silver)";
            vaultDeposit.interactable = VaultRented ? storage.carrying && count < vaultSlots.Length : campaignLoot.Silver >= VaultRent;
            for (int i = 0; i < vaultSlots.Length; i++)
            {
                var button = vaultSlots[i];
                button.gameObject.SetActive(i < count);
                vaultExchanges[i].gameObject.SetActive(storage.carrying && i < count && VaultRented);
                if (i >= count) continue;
                button.GetComponentInChildren<TMP_Text>().text = "Equip " + storage.vault[i].Label(occupation);
                button.interactable = VaultRented;
            }
        }

        private void UseVault()
        {
            if (MenuIsOpen || !gearVault.activeSelf) return;
            var storage = gear.Storage;
            if (!VaultRented)
            {
                if (!campaignLoot.TryPayVaultRent(VaultRent)) return;
                storage.rentalChapter = (int)chapter + 1;
            }
            else
            {
                if (!storage.carrying || (storage.vault?.Length ?? 0) >= vaultSlots.Length) return;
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
            if (old.rank == 0) pieces.RemoveAt(index);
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

            MerchantText("Shop Title", panel, new Vector2(0.05f, 0.87f), new Vector2(0.66f, 0.98f), "Waystation Merchant", 32, RpgUi.Gold);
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
            merchantStock.RemoveAt(slot);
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
