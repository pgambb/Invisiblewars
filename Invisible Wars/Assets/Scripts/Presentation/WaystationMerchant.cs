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
        private readonly Button[] merchantBuyButtons = new Button[8];
        private readonly Button[] merchantSellButtons = new Button[TreasureInventory.ExpandedMaxUnique + TreasureInventory.MaxTreasures];
        private List<Treasure> merchantStock;
        private readonly List<Treasure> merchantHeld = new List<Treasure>();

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
            MerchantText("Buy Heading", panel, new Vector2(0.05f, 0.79f), new Vector2(0.55f, 0.86f), "Buy", 21, RpgUi.Gold);
            MerchantText("Sell Heading", panel, new Vector2(0.61f, 0.79f), new Vector2(0.96f, 0.86f), "Sell one", 21, RpgUi.Gold);

            for (int i = 0; i < merchantBuyButtons.Length; i++)
            {
                int slot = i;
                float top = 0.78f - i * 0.073f;
                merchantBuyButtons[i] = AddButton("Buy item", panel, 0.05f, 0.56f, () => BuyMerchantItem(slot), top - 0.062f, top);
            }
            for (int i = 0; i < merchantSellButtons.Length; i++)
            {
                int slot = i;
                float top = 0.78f - i * 0.073f;
                merchantSellButtons[i] = AddButton("Sell item", panel, 0.61f, 0.96f, () => SellMerchantItem(slot), top - 0.062f, top);
            }
            merchantMessage = MerchantText("Shop Feedback", panel, new Vector2(0.05f, 0.025f), new Vector2(0.64f, 0.168f),
                "", 17, RpgUi.Ivory);
            merchantBack = AddButton("Back to Waystation", panel, 0.67f, 0.96f, CloseMerchant, 0.036f, 0.145f);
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
            RefreshMerchant("Buy supplies or sell a spare item.");
        }

        private void CloseMerchant()
        {
            if (!merchantPanel.activeSelf)
                return;
            merchantPanel.SetActive(false);
            innPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(merchantDoor.gameObject);
        }

        private void BuyMerchantItem(int slot)
        {
            if (MenuIsOpen || !merchantPanel.activeSelf || slot >= merchantStock.Count)
                return;

            var item = merchantStock[slot];
            if (!campaignLoot.TryBuy(item, treasures))
            {
                RefreshMerchant(campaignLoot.Silver < CampaignLoot.BuyPrice(item)
                    ? "You need more silver." : "There is no room for this item. Sell one first.");
                return;
            }
            merchantStock.RemoveAt(slot);
            RefreshMerchant($"Bought {TreasureInventory.Name(item)}.");
        }

        private void SellMerchantItem(int slot)
        {
            if (MenuIsOpen || !merchantPanel.activeSelf || slot >= merchantHeld.Count)
                return;
            var item = merchantHeld[slot];
            if (campaignLoot.TrySell(item, treasures))
                RefreshMerchant($"Sold one {TreasureInventory.Name(item)}.");
        }

        private void RefreshMerchant(string feedback)
        {
            merchantBalance.text = $"{campaignLoot.Silver} silver\nItems {treasures.ItemCount}/{treasures.ItemCapacity} · Treasures {treasures.TreasureCount}/{TreasureInventory.MaxTreasures}";
            merchantMessage.text = merchantStock.Count == 0 ? feedback + " The shelves are empty." : feedback;
            merchantHeld.Clear();
            foreach (var item in TreasureInventory.Pool)
                if (treasures.Count(item) > 0)
                    merchantHeld.Add(item);

            UpdateMerchantRows(merchantBuyButtons, merchantStock, buying: true);
            UpdateMerchantRows(merchantSellButtons, merchantHeld, buying: false);
            var selected = EventSystem.current?.currentSelectedGameObject;
            if (selected == null || !selected.activeInHierarchy || !selected.transform.IsChildOf(merchantPanel.transform))
            {
                var first = System.Array.Find(merchantBuyButtons, button => button.gameObject.activeSelf);
                EventSystem.current?.SetSelectedGameObject((first ?? merchantBack).gameObject);
            }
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
                label.text = buying
                    ? $"{TreasureInventory.Name(item)} | {CampaignLoot.BuyPrice(item)} silver"
                    : $"{TreasureInventory.Name(item)} x{treasures.Count(item)} | +{CampaignLoot.SellPrice(item)} silver";
            }
        }
    }
}
