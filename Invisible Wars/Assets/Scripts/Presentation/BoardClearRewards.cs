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
        private Button clearPrevious, clearNext, clearConfirm;
        private readonly Button[] clearRows = new Button[6];
        private readonly int[] clearAvailable = new int[TreasureInventory.Pool.Length];
        private readonly int[] clearOffers = new int[TreasureInventory.Pool.Length];
        private TreasureInventory clearKeeping;
        private Treasure[] clearItems;
        private int clearPage;
        private string clearSummary;

        private void CreateClearPanel(Transform screen)
        {
            var overlay = AddPanel("Board-clear rewards", screen, Vector2.zero, Vector2.one);
            overlay.GetComponent<Image>().color = new Color32(15, 11, 9, 185);
            clearPanel = overlay.gameObject;
            var panel = AddPanel("Rewards", overlay, new Vector2(.18f, .1f), new Vector2(.82f, .9f));
            RpgUi.Frame(panel, RpgUi.Gold);
            clearTitle = AddText("Board-clear summary", panel, new Vector2(.06f, .87f), new Vector2(.94f, .98f));
            clearMessage = AddText("Inventory selection", panel, new Vector2(.05f, .75f), new Vector2(.95f, .86f));
            for (int i = 0; i < clearRows.Length; i++)
            {
                int row = i;
                float top = .73f - .092f * row;
                clearRows[row] = AddButton("Loot stack", panel, .08f, .92f, () => ToggleClearItem(row), top - .08f, top);
            }
            clearPrevious = AddButton("Previous", panel, .08f, .27f, () => { clearPage--; RefreshClear(); }, .045f, .13f);
            clearNext = AddButton("Next", panel, .73f, .92f, () => { clearPage++; RefreshClear(); }, .045f, .13f);
            clearConfirm = AddButton("Keep selected", panel, .32f, .68f, FinishClearReward, .045f, .13f);
            clearPanel.SetActive(false);
        }

        private void ShowClearReward()
        {
            Array.Clear(clearAvailable, 0, clearAvailable.Length);
            Array.Clear(clearOffers, 0, clearOffers.Length);
            clearKeeping = new TreasureInventory { LastConsumed = treasures.LastConsumed };
            if (treasures.Expanded)
                clearKeeping.Expand();
            foreach (var item in TreasureInventory.Pool)
                clearAvailable[(int)item] = treasures.Count(item);

            int untouched = 0;
            var boss = campaignLoot.RollVictory(0, true, Random.Range(0, 100));
            if (boss.Found)
                AddClearOffer();
            foreach (var enemy in run.Encounters.All)
            {
                if (!enemy.Untouched)
                    continue;
                enemy.Rewarded = true;
                untouched++;
                if (campaignLoot.RollVictory(enemy.Level, false, Random.Range(0, 100), awardSilver: false).Found)
                    AddClearOffer();
            }
            int previous = run.HeroLevel;
            run.AddScore(100 * untouched);
            string promotion = ApplyPromotion(previous);
            clearSummary = $"Board cleared | {untouched} foes avoided · +{100 * untouched} score · +4 silver{promotion}";
            clearItems = TreasureInventory.Pool.Where(item => clearAvailable[(int)item] > 0).ToArray();
            foreach (var item in clearItems.OrderByDescending(item => treasures.Count(item) > 0))
                clearKeeping.TryRestoreStack(item, clearAvailable[(int)item]);
            clearPage = 0;
            clearPanel.SetActive(true);
            RefreshClear();
            EventSystem.current?.SetSelectedGameObject(clearConfirm.gameObject);

            void AddClearOffer()
            {
                Treasure item = CampaignLoot.Draw(LootSource.Enemy, Random.Range(0, 100), Random.Range(0, 100));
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
                    RefreshClear("Clear a slot of the same type first.");
                    return;
                }
            }
            else
                while (clearKeeping.RemoveCopy(item, track: false)) { }
            RefreshClear();
        }

        private void RefreshClear(string notice = null)
        {
            clearTitle.text = clearSummary;
            clearMessage.text = $"Items {clearKeeping.ItemCount}/{clearKeeping.ItemCapacity}  |  " +
                $"Treasures {clearKeeping.TreasureCount}/{TreasureInventory.MaxTreasures}\n" +
                (notice ?? (clearItems.Length == 0 ? "No items to collect." : "Select stacks to keep. Unselected stacks are left behind."));
            for (int row = 0; row < clearRows.Length; row++)
            {
                int index = clearPage * clearRows.Length + row;
                clearRows[row].gameObject.SetActive(index < clearItems.Length);
                if (index >= clearItems.Length)
                    continue;
                var item = clearItems[index];
                string found = clearOffers[(int)item] > 0 ? $"  ·  Found {clearOffers[(int)item]}" : "";
                clearRows[row].GetComponentInChildren<TMP_Text>().text =
                    $"{(clearKeeping.Count(item) > 0 ? "Keep" : "Leave")}  |  {TreasureInventory.Name(item)} ×{clearAvailable[(int)item]}{found}";
            }
            clearPrevious.interactable = clearPage > 0;
            clearNext.interactable = (clearPage + 1) * clearRows.Length < clearItems.Length;
        }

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