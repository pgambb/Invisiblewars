using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private GameObject clearPanel;
        private TMP_Text clearTitle, clearMessage;
        private RectTransform clearDetails;
        private TMP_Text clearDetailName, clearDetailCategory, clearDetailEffect, clearDetailStack, clearPageLabel;
        private Button clearPrevious, clearNext, clearConfirm;
        private readonly Button[] clearRows = new Button[6];
        private readonly Button[] clearNames = new Button[6];
        private readonly TMP_Text[] clearRowTags = new TMP_Text[6];
        private readonly Image[] clearInspectBorders = new Image[6];
        private readonly int[] clearAvailable = new int[TreasureInventory.Pool.Length];
        private readonly int[] clearOffers = new int[TreasureInventory.Pool.Length];
        private TreasureInventory clearKeeping;
        private Treasure[] clearItems;
        private Treasure? inspectedClearItem;
        private int clearPage;
        private string clearSummary;

        private void CreateClearPanel(Transform screen)
        {
            var overlay = AddPanel("Board-clear rewards", screen, Vector2.zero, Vector2.one);
            overlay.GetComponent<Image>().color = new Color32(15, 11, 9, 185);
            clearPanel = overlay.gameObject;
            var panel = AddPanel("Rewards", overlay, new Vector2(.09f, .1f), new Vector2(.91f, .9f));
            RpgUi.Frame(panel, RpgUi.Gold);
            clearTitle = AddText("Board-clear summary", panel, new Vector2(.06f, .87f), new Vector2(.94f, .98f));
            clearMessage = AddText("Inventory selection", panel, new Vector2(.05f, .75f), new Vector2(.95f, .86f));
            for (int i = 0; i < clearRows.Length; i++)
            {
                int row = i;
                float top = .73f - .092f * row;
                clearRows[row] = AddButton("Keep or leave stack", panel, .04f, .145f, () => ToggleClearItem(row), top - .08f, top);
                clearNames[row] = AddButton("Inspect stack", panel, .155f, .59f, () => InspectClearItem(row), top - .08f, top);
                var name = clearNames[row].GetComponentInChildren<TMP_Text>(true);
                name.alignment = TextAlignmentOptions.MidlineLeft;
                name.fontSizeMax = 17f;
                RpgUi.Place(name.rectTransform, .035f, .42f, .97f, .99f);
                clearRowTags[row] = AddText("Item type and location", (RectTransform)clearNames[row].transform,
                    new Vector2(.035f, .03f), new Vector2(.97f, .46f));
                clearRowTags[row].alignment = TextAlignmentOptions.MidlineLeft;
                clearRowTags[row].fontSizeMax = 13f;
                clearInspectBorders[row] = RpgUi.Frame((RectTransform)clearNames[row].transform, RpgUi.Gold);
            }
            clearDetails = AddPanel("Selected item details", panel, new Vector2(.61f, .19f), new Vector2(.96f, .73f));
            clearDetails.GetComponent<Image>().color = RpgUi.Deep;
            RpgUi.Frame(clearDetails, RpgUi.Gold);
            clearDetailName = AddText("Inspected item name", clearDetails, new Vector2(.07f, .74f), new Vector2(.93f, .95f));
            clearDetailName.fontSizeMax = 24f;
            clearDetailName.alignment = TextAlignmentOptions.MidlineLeft;
            clearDetailCategory = AddText("Inspected type and location", clearDetails, new Vector2(.07f, .60f), new Vector2(.93f, .73f));
            clearDetailCategory.fontSizeMax = 16f;
            clearDetailCategory.alignment = TextAlignmentOptions.MidlineLeft;
            clearDetailEffect = AddText("Inspected effect", clearDetails, new Vector2(.07f, .18f), new Vector2(.93f, .57f));
            clearDetailEffect.alignment = TextAlignmentOptions.TopLeft;
            clearDetailEffect.fontSizeMax = 19f;
            clearDetailStack = AddText("Inspected stack size", clearDetails, new Vector2(.07f, .05f), new Vector2(.93f, .16f));
            clearDetailStack.alignment = TextAlignmentOptions.MidlineLeft;
            clearDetailStack.fontSizeMax = 15f;
            clearDetailStack.color = RpgUi.Muted;
            clearPrevious = AddButton("Previous", panel, .04f, .20f, () => ChangeClearPage(-1), .045f, .13f);
            clearNext = AddButton("Next", panel, .43f, .59f, () => ChangeClearPage(1), .045f, .13f);
            clearPageLabel = AddText("Reward page", panel, new Vector2(.21f, .045f), new Vector2(.42f, .13f));
            clearPageLabel.color = RpgUi.Muted;
            clearConfirm = AddButton("Keep selected", panel, .61f, .96f, FinishClearReward, .045f, .13f);
            RpgUi.StyleButton(clearConfirm, primary: true);
            clearPanel.SetActive(false);
        }

        private void ShowClearReward()
        {
            Array.Clear(clearAvailable, 0, clearAvailable.Length);
            Array.Clear(clearOffers, 0, clearOffers.Length);
            clearKeeping = new TreasureInventory { LastConsumed = treasures.LastConsumed };
            clearKeeping.Configure(run.HeroLevel, occupation);
            if (treasures.Expanded)
                clearKeeping.Expand();
            foreach (var item in TreasureInventory.Pool)
                clearAvailable[(int)item] = treasures.Count(item);

            int untouched = 0;
            int avoidanceScore = 0;
            var byLevel = new int[4];
            var boss = campaignLoot.RollVictory(0, true, Random.Range(0, 100));
            if (boss.Found)
                AddClearOffer(CampaignLoot.Draw(LootSource.Enemy, Random.Range(0, 100), Random.Range(0, 100)));
            foreach (var enemy in run.Encounters.All)
            {
                if (!enemy.Untouched)
                    continue;
                enemy.Rewarded = true;
                untouched++;
                byLevel[enemy.Level - 1]++;
                avoidanceScore += CampaignLoot.AvoidanceScore(enemy.Level);
                if (campaignLoot.RollVictory(enemy.Level, false, Random.Range(0, 100), awardSilver: false).Found)
                    AddClearOffer(CampaignLoot.DrawRegularEnemy(chapter, enemy.Level, Random.Range(0, 100), Random.Range(0, 100)));
            }
            int previous = run.HeroLevel;
            run.AddScore(avoidanceScore);
            string promotion = ApplyPromotion(previous);
            clearKeeping.Configure(run.HeroLevel, occupation);
            string breakdown = string.Join("  ·  ", Enumerable.Range(1, byLevel.Length).Where(level => byLevel[level - 1] > 0)
                .Select(level => $"{byLevel[level - 1]} Lv {level} × {CampaignLoot.AvoidanceScore(level)}"));
            clearSummary = $"Board cleared | {untouched} foes avoided · +{avoidanceScore} score · +4 silver" +
                (untouched > 0 ? $"\n{breakdown}" : "") + promotion;
            clearItems = TreasureInventory.Pool.Where(item => clearAvailable[(int)item] > 0).ToArray();
            foreach (var item in clearItems.OrderByDescending(item => treasures.Count(item) > 0))
                clearKeeping.TryRestoreStack(item, clearAvailable[(int)item], treasures.Count(item) > 0 ? treasures.InBackpack(item) : (bool?)null);
            if (clearOffers.Any(count => count > 0)) SignalDiscovery();
            clearPage = 0;
            inspectedClearItem = null;
            clearPanel.SetActive(true);
            RefreshClear();
            EventSystem.current?.SetSelectedGameObject((clearItems.Length > 0 ? clearNames[0] : clearConfirm).gameObject);

            void AddClearOffer(Treasure item)
            {
                clearOffers[(int)item]++;
                clearAvailable[(int)item] = Math.Min(TreasureInventory.StackLimit(item), clearAvailable[(int)item] + TreasureInventory.StartingCharges(item));
            }
        }

        private void ToggleClearItem(int row)
        {
            int index = clearPage * clearRows.Length + row;
            if (MenuIsOpen || index >= clearItems.Length)
                return;
            var item = clearItems[index];
            int count = clearKeeping.Count(item);
            if (count == 0)
            {
                if (!clearKeeping.TryRestoreStack(item, clearAvailable[(int)item]))
                {
                    string type = TreasureInventory.IsTreasure(item) ? "treasure" : "item";
                    RefreshClear($"Free a {type} slot before keeping this stack.");
                    return;
                }
            }
            else
                while (clearKeeping.RemoveCopy(item, track: false)) { }
            RefreshClear();
        }

        private void ChangeClearPage(int direction)
        {
            int next = clearPage + direction;
            if (MenuIsOpen || next < 0 || next * clearRows.Length >= clearItems.Length)
                return;
            clearPage = next;
            inspectedClearItem = null;
            RefreshClear();
            EventSystem.current?.SetSelectedGameObject(clearNames[0].gameObject);
        }

        private void InspectClearItem(int row)
        {
            int index = clearPage * clearRows.Length + row;
            if (MenuIsOpen || index >= clearItems.Length)
                return;
            inspectedClearItem = clearItems[index];
            RefreshClear();
        }

        private void RefreshClear(string notice = null)
        {
            clearTitle.text = clearSummary;
            clearMessage.text = $"Items {clearKeeping.ItemCount}/{clearKeeping.ItemCapacity}  |  " +
                $"Treasures {clearKeeping.TreasureCount}/{clearKeeping.TreasureCapacity}\n" +
                (notice ?? (clearItems.Length == 0 ? "No items to collect." : "Select a name to inspect it. Toggle Keeping or Leaving to choose your stacks."));
            int first = clearPage * clearRows.Length;
            if (first < clearItems.Length)
                inspectedClearItem ??= clearItems[first];
            clearDetails.gameObject.SetActive(inspectedClearItem.HasValue);
            for (int row = 0; row < clearRows.Length; row++)
            {
                int index = first + row;
                clearNames[row].gameObject.SetActive(index < clearItems.Length);
                clearRows[row].gameObject.SetActive(index < clearItems.Length);
                if (index >= clearItems.Length)
                    continue;
                var item = clearItems[index];
                bool keeping = clearKeeping.Count(item) > 0;
                var toggle = clearRows[row].GetComponentInChildren<TMP_Text>();
                toggle.text = keeping ? clearKeeping.InBackpack(item) ? "Backpack" : "Keeping" : "Leaving";
                toggle.color = keeping ? RpgUi.Ivory : RpgUi.Muted;
                clearNames[row].GetComponentInChildren<TMP_Text>().text =
                    $"{TreasureInventory.Name(item)} ×{clearAvailable[(int)item]}";
                var (category, tint) = ClearItemCategory(item);
                int found = clearOffers[(int)item];
                clearRowTags[row].text = found > 0 ? $"{category}  ·  Found {found}" : category;
                clearRowTags[row].color = tint;
                clearInspectBorders[row].gameObject.SetActive(item == inspectedClearItem);
            }

            if (inspectedClearItem is Treasure selected)
            {
                var (category, tint) = ClearItemCategory(selected);
                clearDetailName.text = TreasureInventory.Name(selected);
                clearDetailCategory.text = category;
                clearDetailCategory.color = tint;
                clearDetailEffect.text = TreasureInventory.Description(selected);
                int found = clearOffers[(int)selected];
                clearDetailStack.text = $"Stack ×{clearAvailable[(int)selected]}" + (found > 0 ? $"  ·  Found {found}" : "");
            }
            clearPrevious.interactable = clearPage > 0;
            clearNext.interactable = (clearPage + 1) * clearRows.Length < clearItems.Length;
            int pages = (clearItems.Length + clearRows.Length - 1) / clearRows.Length;
            clearPageLabel.gameObject.SetActive(pages > 1);
            clearPageLabel.text = $"{clearPage + 1} / {pages}";
        }

        private static (string Label, Color Tint) ClearItemCategory(Treasure item) =>
            ($"{(TreasureInventory.IsTreasure(item) ? "Treasure" : "Item")}  ·  {TreasureInventory.UseLocation(item)}",
                TreasureInventory.IsTreasure(item) ? RpgUi.Gold : RpgUi.Muted);

        private void FinishClearReward()
        {
            if (MenuIsOpen || !clearPanel.activeSelf)
                return;
            treasures = clearKeeping;
            clearPanel.SetActive(false);
            HideBoardRenderers();
            StartStory(epilogue: true);
        }
    }
}
