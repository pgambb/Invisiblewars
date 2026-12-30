using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private const string ChurchOfBeginnings = "The Church of Beginnings";
        private const string BackToChurch = "Back to the church";
        private GameObject merchantPanel;
        private Button merchantBack;
        private TMP_Text merchantBalance, merchantTitle;
        private TMP_Text merchantMessage;
        private TMP_Text merchantDetailName, merchantDetailEffect, merchantTradeLabel;
        private Button merchantTrade;
        private Treasure? merchantSelection;
        private List<Treasure> merchantStock, sanctuaryStock, waystationStock;
        private readonly List<Treasure> merchantRows = new();
        private GameObject sanctuary;
        private RectTransform settlementWindow;
        private TMP_Text sanctuaryTitle, sanctuaryBalance, sanctuaryDetails;
        private Button sanctuaryRest, sanctuaryShop, sanctuaryLeave;
        private bool visitingSanctuary, stoppedAtSettlement, waystationRestUsed;
        private int waystationPrayerFaith;
        private int restockAt;

        private void CreateSanctuary(Transform screen)
        {
            var overlay = AddPanel("Sanctuary", screen, Vector2.zero, Vector2.one);
            sanctuary = overlay.gameObject;
            overlay.GetComponent<Image>().color = new Color(0, 0, 0, .45f);
            settlementWindow = AddPanel("Settlement services", overlay, Vector2.zero, Vector2.one);
            DrawSettlement(settlementWindow, false);
            sanctuary.SetActive(false);
        }

        private void DrawSettlement(RectTransform page, bool preview)
        {
            ManuscriptPage(page, preview);
            var title = PageTitle(page, "Settlement", .065f, .79f, .69f, .945f);
            title.textWrappingMode = TextWrappingModes.NoWrap;
            MerchantArt(PouchIcon(page, .755f, .87f, 35), 0);
            var balance = ShopText(page, "12 silver", .79f, .79f, .95f, .945f, 24, PageInk);
            var details = ShopText(page, "Using a service ends this roll.", .09f, .65f, .91f, .77f, 23, PageInk);
            var rest = Ribbon(page, "Rest", .09f, .45f, .48f, .60f, () => LeaveSanctuary(true), preview);
            var shop = Ribbon(page, "Provisions", .52f, .45f, .91f, .60f, OpenMerchant, preview, true);
            Ribbon(page, "Equipment", .09f, .26f, .48f, .41f, () => StopForMerchant(TradeTab.Sell), preview);
            Ribbon(page, "Armor repair", .52f, .26f, .91f, .41f, () => StopForMerchant(TradeTab.Repair), preview);
            GearPanel(page, "Footer rule", .07f, .20f, .93f, .204f, Brass);
            var leave = Ribbon(page, "Pass through", .20f, .045f, .80f, .18f, () => LeaveSanctuary(false), preview);
            if (preview) return;
            sanctuaryTitle = title;
            sanctuaryBalance = balance;
            sanctuaryDetails = details;
            sanctuaryRest = rest;
            sanctuaryShop = shop;
            sanctuaryLeave = leave;
        }

        private void PromptEdenInn()
        {
            boardPanel.SetActive(false);
            visitingSanctuary = true;
            stoppedAtSettlement = false;
            RefreshSanctuary();
        }

        private void StartSettlementService(System.Action service)
        {
            if (MenuIsOpen || moving || !sanctuary.activeSelf) return;
            sanctuary.SetActive(false);
            visitingSanctuary = false;
            if (betweenBoards || stoppedAtSettlement)
            {
                service();
                return;
            }

            stoppedAtSettlement = true;
            edenPausedRoute = null;
            run.FinishMovement();
            void OpenService()
            {
                FinishSettlementRoll();
                service();
            }
            if (!DeferForVolley(OpenService)) OpenService();
        }

        private void FinishSettlementRoll()
        {
            mosesArmed = hornMoving = jawboneArmed = false;
            FinishMosesMove();
        }

        private void LeaveSanctuary(bool rest)
        {
            if (MenuIsOpen || !sanctuary.activeSelf) return;
            if (rest)
            {
                if (betweenBoards && waystationRestUsed) return;
                StartSettlementService(() =>
                {
                    if (betweenBoards) OpenRestStop(CanBenefitFromRest && HasRestQuestions(itemQuestionDeck));
                    else if (BoardRun.UsesExploration(chapter)) OfferSanctuaryRest();
                    else StartInnStay();
                });
                return;
            }
            if (betweenBoards)
            {
                if (NextChapter is not BoardChapter next || chapterLoading) return;
                if (!Application.CanStreamedLevelBeLoaded(ChapterScene(next)))
                {
                    sanctuaryDetails.text = "The next board could not load. Check that the full game folder was extracted, then retry.";
                    return;
                }
                sanctuary.SetActive(false);
                TravelToNextChapter();
                return;
            }

            visitingSanctuary = false;
            sanctuary.SetActive(false);
            if (run.RemainingSteps == 0) FinishSettlementRoll();
            PassEdenStop(stoppedAtSettlement ? "Left the settlement. Roll again to continue." : "Passed the settlement.");
        }

        private GearPiece? RepairTarget(int index) => index == HeroGear.ArmorSlot ? gear.Worn(false) :
            gear.Storage.At(-3 - index);

        private void RefreshSanctuary()
        {
            bool opening = !sanctuary.activeSelf;
            sanctuary.SetActive(true);
            PlaceCombatFrame(settlementWindow, LayoutPart.Settlement);
            sanctuaryTitle.text = betweenBoards ? ChurchOfBeginnings : chapter == BoardChapter.Genesis ? "Genesis Camp" : "Settlement";
            sanctuaryBalance.text = $"{campaignLoot.Silver:N0} silver";
            sanctuaryRest.interactable = !betweenBoards || !waystationRestUsed;
            var leave = sanctuaryLeave.GetComponentInChildren<TMP_Text>(true);
            if (betweenBoards)
            {
                string blessing = waystationPrayerFaith > 0 ? $"Pastor Silas Ward's prayer restored {waystationPrayerFaith} Faith.\n" : "";
                sanctuaryDetails.text = waystationRestUsed ? "Rest completed. Prepare for your next adventure." : blessing + "Rest is free.";
                leave.text = NextChapterLabel;
            }
            else
            {
                bool passing = run.RemainingSteps > 0;
                string rest = run.InnWaitMinutes > 0 ? InnWaitMessage : "Rest costs 4 silver.";
                sanctuaryDetails.text = passing ? "Choosing a service ends this roll. " + rest : rest;
                leave.text = passing ? "Pass through" : "Leave";
            }
            if (opening) EventSystem.current?.SetSelectedGameObject(sanctuaryShop.gameObject);
        }

        private void ListRepairable(List<int> slots)
        {
            slots.Clear();
            slots.Add(-2);
            for(int i=0;i<GearStorage.CarryCapacity;i++)
                if(gear.Storage.At(i) is GearPiece carried && !carried.weapon)slots.Add(-3-i);
        }

        private string MerchantSite => visitingSanctuary ? "settlement" : "waystation";

        private bool TryRepairPiece(int slot, GearPiece quotedArmor)
        {
            int silverBefore = campaignLoot.Silver;
            if (RepairTarget(slot) is not GearPiece piece || !piece.Equals(quotedArmor) ||
                piece.weapon || piece.wear <= 0 || !campaignLoot.TrySpendSilver(piece.FullRepairPrice))
                return false;

            int cost = piece.FullRepairPrice;
            int restored = piece.wear;
            piece.wear = 0;
            if (slot == HeroGear.ArmorSlot) gear = gear.WithWear(0);
            else
            {
                var storage = gear.Storage;
                storage.Put(-3 - slot, piece);
                gear = gear.WithStorage(storage);
            }

            LogSilverChange("repair", silverBefore, $"site={MerchantSite} slot={slot} rank={piece.rank} durability={restored}");
            RefreshArmorReminder();
            LogGenesis("armor-repair", $"{MerchantSite} | {GearName(piece)} | restored {restored} durability | spent {cost} silver | balance {campaignLoot.Silver}");
            return true;
        }

        private readonly List<Treasure> merchantHeld = new List<Treasure>();

        private void CreateMerchant(Transform screen)
        {
            var overlay = AddPanel("Waystation Merchant", screen, Vector2.zero, Vector2.one);
            overlay.GetComponent<Image>().color = new Color32(14, 10, 9, 46);
            merchantPanel = overlay.gameObject;
            BuildShop(overlay);
            shopFarewell=ShopText((RectTransform)screen,"Go in peace, friend.",.29f,.87f,.71f,.945f,25,RpgUi.Ivory);
            shopFarewell.outlineWidth=.3f;
            shopFarewell.outlineColor=Color.black;
            shopFarewell.gameObject.SetActive(false);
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

        private void OpenMerchant() => StopForMerchant(TradeTab.Buy);

        private void StopForMerchant(TradeTab tab) => StartSettlementService(() =>
        {
            visitingSanctuary = !betweenBoards;
            ShowMerchant(tab);
        });

        private void ShowMerchant(TradeTab tab)
        {
            if (MenuIsOpen) return;
            if (visitingSanctuary)
            {
                if (sanctuaryStock == null || run.EdenMinutes >= restockAt)
                {
                    restockAt = run.EdenMinutes + 1440;
                    sanctuaryStock = CampaignLoot.SanctuaryStock(encounterSeed ^ restockAt, chapter);
                }
                merchantStock = sanctuaryStock;
            }
            else
            {
                if (!betweenBoards || !NextChapter.HasValue) return;
                merchantStock = waystationStock ??= CampaignLoot.MerchantStock(encounterSeed ^ 17341, chapter);
            }
            merchantTitle.text = visitingSanctuary ? "Settlement Merchant" : ChurchOfBeginnings;
            merchantBack.GetComponentInChildren<TMP_Text>(true).text = visitingSanctuary ? "Settlement" : BackToChurch;
            shopFarewell.gameObject.SetActive(false);
            merchantPanel.SetActive(true);
            PlaceCombatFrame(merchantWindow,LayoutPart.Merchant);
            SelectTradeTab(tab, "Welcome, traveler.");
            if (GenesisLogging)
            {
                string stock = string.Join(",", merchantStock.GroupBy(item => item).Select(group => $"{group.Key}:{group.Count()}"));
                LogGenesis("economy-visit", $"site={MerchantSite} silver={campaignLoot.Silver} minute={run.EdenMinutes} " +
                    $"restock={(visitingSanctuary ? restockAt : 0)} campArmor={HasCampArmorOffer} pack={treasures.Backpack} | stock={stock}");
            }
        }

        private void CloseMerchant()
        {
            if (!merchantPanel.activeSelf)
                return;
            merchantPanel.SetActive(false);
            if(isActiveAndEnabled)StartCoroutine(Farewell());
            RefreshSanctuary();
        }

    }
}
