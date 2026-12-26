using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        // Preview pages never install live controls or read the player's save files.
        private readonly RectTransform[] campaignPages = new RectTransform[(int)LayoutPart.Defeat - (int)LayoutPart.LoadGame + 1];

        private GameObject CampaignPage(Transform owner, LayoutPart part)
        {
            var overlay = AddPanel(PartNames[(int)part] + " curtain", owner, Vector2.zero, Vector2.one);
            var shade = overlay.GetComponent<Image>();
            shade.sprite = null;
            shade.color = part == LayoutPart.Journey ? Color.clear : new Color32(4, 10, 27, 99);
            overlay.gameObject.SetActive(false);
            var page = AddPanel(PartNames[(int)part], overlay, Vector2.zero, Vector2.one);
            campaignPages[part - LayoutPart.LoadGame] = page;
            DrawCampaignPage(page, part, false);
            PlaceCombatFrame(page, part);
            return overlay.gameObject;
        }

        private void DrawCampaignPage(RectTransform page, LayoutPart part, bool preview)
        {
            ManuscriptPage(page, preview);
            switch (part)
            {
                case LayoutPart.LoadGame: DrawLoadGame(page, preview); break;
                case LayoutPart.NameSave: DrawNameSave(page, preview); break;
                case LayoutPart.DeleteSave: DrawDeleteSave(page, preview); break;
                case LayoutPart.Found: DrawDiscovery(page, preview); break;
                case LayoutPart.Encounter: DrawEncounter(page, preview); break;
                case LayoutPart.Journey: DrawJourney(page, preview); break;
                case LayoutPart.Defeat: DrawDefeat(page, preview); break;
            }
        }

        private TMP_Text PageTitle(RectTransform page, string heading, float x, float y, float right, float top)
        {
            var band = InkArt(page, "row", x, y, right, top).rectTransform;
            InkArt(band, "star", .046f, .13f, .166f, .87f).preserveAspect = true;
            var text = ShopText(band, heading, .183f, .1f, .864f, .91f, 32, RpgUi.Gold);
            text.fontStyle = FontStyles.Bold;
            return text;
        }

        private ManuscriptButton Ribbon(RectTransform page, string label, float x, float y, float right,
            float top, Action run, bool preview, bool primary = false, int size = 25)
        {
            var button = InkButton(page, label, x, y, right, top, run);
            var text = ShopText((RectTransform)button.transform, label, .115f, .2f, .853f, .86f, size, Parchment);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.fontStyle = FontStyles.Bold;
            button.Bind(InkSprite("tab"), InkSprite("tab-selected"), text, null, null, null);
            if (preview)
            {
                button.enabled = false;
                button.image.raycastTarget = false;
                button.Refresh(primary);
            }
            return button;
        }

        private TMP_Text defeatReason, defeatDetails;
        private Button defeatRetry, defeatTitleButton, defeatMenu;
        private bool combatDefeat;
        private string finalBlow;

        private void DrawDefeat(RectTransform page, bool preview)
        {
            PageTitle(page, "Defeat", .20f, .715f, .865f, .925f);
            var reason = ShopText(page, "The Accuser of Nebo", .072f, .48f, .928f, .71f, 32, PageInk);
            reason.fontStyle = FontStyles.Bold;
            var details = ShopText(page, "Final blow   ·   Roaring Lion   ·   Devour", .072f, .317f, .928f, .48f, 24, Rubric);
            var retry = Ribbon(page, "Retry board", .042f, .086f, .332f, .294f, RetryAfterDefeat, preview, true);
            var title = Ribbon(page, "Return to title", .342f, .086f, .657f, .294f, ReturnToTitle, preview);
            var menu = Ribbon(page, "Menu", .668f, .086f, .958f, .294f, OpenExitMenu, preview);
            if (preview) return;
            defeatReason = reason;
            defeatDetails = details;
            defeatRetry = retry;
            defeatTitleButton = title;
            defeatMenu = menu;
        }

        private void RetryAfterDefeat()
        {
            if (combatDefeat) OpenResetFromBattle();
            else ResetBoard();
        }

        private void ShowDefeat(string reason, bool combat = false)
        {
            combatDefeat = combat;
            boardPanel.SetActive(false);
            battlePanel.SetActive(false);
            battleVitals.transform.parent.gameObject.SetActive(false);
            if (journeyPanel) journeyPanel.SetActive(false);
            defeatReason.text = reason;
            defeatDetails.text = combat && !string.IsNullOrEmpty(finalBlow) ? finalBlow : "Retry from the start of this board.";
            defeatTitleButton.gameObject.SetActive(combat);
            defeatMenu.gameObject.SetActive(combat);
            RpgUi.Place((RectTransform)defeatRetry.transform, combat ? .042f : .335f, .086f, combat ? .332f : .665f, .294f);
            boardDefeatPanel.SetActive(true);
            UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject((combat ? defeatTitleButton : defeatRetry).gameObject);
        }

        private sealed class SaveCard
        {
            internal TMP_Text Name, Class, Chapter, Stats, Index, Empty;
            internal RectTransform Contents, Seal;
            internal HeroOccupation? Shown;
        }
        private SaveCard loadCard;

        private void DrawLoadGame(RectTransform page, bool preview)
        {
            PageTitle(page, "Load game", .295f, .789f, .735f, .94f);
            var previous = Ribbon(page, "Previous", .059f, .775f, .288f, .93f, () => ChangeSave(-1), preview);
            var next = Ribbon(page, "Next", .716f, .775f, .94f, .93f, () => ChangeSave(1), preview);
            var card = new SaveCard();
            card.Contents = GearPanel(page, "Checkpoint", 0, 0, 1, 1, Color.clear);
            card.Index = ShopText(card.Contents, "", .35f, .712f, .65f, .794f, 21, Rubric);
            card.Name = ShopText(card.Contents, "", .368f, .59f, .927f, .712f, 38, PageInk, TextAlignmentOptions.Left);
            card.Name.richText = false;
            card.Name.fontStyle = FontStyles.Bold;
            card.Class = ShopText(card.Contents, "", .37f, .51f, .93f, .6f, 24, Rubric, TextAlignmentOptions.Left);
            card.Chapter = ShopText(card.Contents, "", .37f, .403f, .93f, .508f, 27, PageInk, TextAlignmentOptions.Left);
            card.Chapter.fontStyle = FontStyles.Bold;
            GearPanel(card.Contents, "Rule", .37f, .395f, .916f, .399f, Brass);
            card.Stats = ShopText(card.Contents, "", .37f, .298f, .93f, .392f, 23, PageInk, TextAlignmentOptions.Left);
            card.Empty = ShopText(page, "No saved campaigns found.", .08f, .39f, .92f, .62f, 29, PageInk);
            var status = ShopText(page, "", .08f, .226f, .92f, .304f, 20, Rubric);
            var back = Ribbon(page, "Back", .059f, .066f, .309f, .226f, CloseLoadMenu, preview);
            var delete = Ribbon(page, "Delete save", .339f, .066f, .616f, .226f, AskToDeleteSave, preview);
            var confirm = Ribbon(page, "Load board", .645f, .066f, .94f, .226f, LoadSelectedSave, preview, true);
            if (preview)
            {
                DisplaySave(card, "Knight", BoardChapter.Moses, HeroOccupation.FutureWarrior, 26, 123506, 1, 6);
                return;
            }
            loadCard = card;
            loadPrevious = previous;
            loadNext = next;
            loadStatus = status;
            loadBack = back;
            loadDelete = delete;
            loadConfirm = confirm;
        }

        private void DisplaySave(SaveCard card, string name, BoardChapter board, HeroOccupation hero,
            int health, int score, int number, int count)
        {
            card.Empty.gameObject.SetActive(false);
            card.Contents.gameObject.SetActive(true);
            if (card.Shown != hero)
            {
                if (card.Seal) { card.Seal.gameObject.SetActive(false); Destroy(card.Seal.gameObject); }
                card.Seal = GearPanel(card.Contents, "Portrait", .074f, .29f, .33f, .738f, Color.clear);
                DrawHeroSeal(card.Seal, hero);
                card.Shown = hero;
            }
            card.Index.text = $"{number} of {count}";
            card.Name.text = name;
            card.Class.text = HeroOccupations.Name(hero);
            card.Chapter.text = ChapterDisplayName(board);
            card.Stats.text = $"HP  {health}     ·     Score  {score:N0}";
        }

        private void DrawDeleteSave(RectTransform page, bool preview)
        {
            PageTitle(page, "Delete save?", .189f, .715f, .84f, .91f);
            var prompt = ShopText(page, "", .09f, .346f, .91f, .695f, 27, Rubric);
            prompt.richText = false;
            var cancel = Ribbon(page, "Cancel", .09f, .09f, .431f, .316f, CancelDeleteSave, preview, true);
            Ribbon(page, "Delete permanently", .466f, .09f, .919f, .316f, DeleteSelectedSave, preview);
            if (preview) prompt.text = DeletionText("Knight");
            else { deleteSavePrompt = prompt; deleteSaveCancel = cancel; }
        }

        private static string DeletionText(string name) => $"“{name}”\nThis permanently removes the campaign checkpoint.";

        private void DrawNameSave(RectTransform page, bool preview)
        {
            PageTitle(page, "Name your save", .154f, .727f, .876f, .91f);
            var field = InkArt(page, "row", .102f, .51f, .93f, .691f);
            var viewport = GearPanel(field.transform, "Text viewport", .06f, .08f, .88f, .92f, Color.clear);
            viewport.gameObject.AddComponent<RectMask2D>();
            var placeholder = AddSaveInputText("Name placeholder", viewport);
            placeholder.color = RpgUi.Muted;
            placeholder.text = "Save name";
            var status = ShopText(page, "Enter a unique name for this adventure.", .08f, .33f, .92f, .479f, 23, Rubric);
            Ribbon(page, "Cancel", .1f, .095f, .436f, .31f, ShowTitleMenu, preview);
            Ribbon(page, "Choose class", .47f, .095f, .9f, .31f, ConfirmSaveName, preview, true);
            if (preview) return;
            field.raycastTarget = true;
            saveNameStatus = status;
            var text = AddSaveInputText("Name text", viewport);
            saveNameInput = field.gameObject.AddComponent<TMP_InputField>();
            saveNameInput.targetGraphic = field;
            saveNameInput.textViewport = viewport;
            saveNameInput.textComponent = text;
            saveNameInput.placeholder = placeholder;
            saveNameInput.characterLimit = CampaignSaveStore.MaxNameLength;
            saveNameInput.lineType = TMP_InputField.LineType.SingleLine;
            saveNameInput.onValueChanged.AddListener(_ => saveNameStatus.text = string.Empty);
            saveNameInput.onSubmit.AddListener(_ => ConfirmSaveName());
        }

        private TMP_Text discoveryName, discoveryCapacity;
        private RawImage discoveryIcon;

        private void DrawDiscovery(RectTransform page, bool preview)
        {
            var heading = PageTitle(page, "Item found", .21f, .754f, .826f, .93f);
            var seal = GearPanel(page, "Item", .079f, .29f, .335f, .755f, Color.clear);
            InkArt(seal, "medallion", 0, 0, 1, 1);
            var art = PouchIcon(seal, .5f, .5f, 170);
            var name = ShopText(page, "", .365f, .602f, .925f, .749f, 32, PageInk, TextAlignmentOptions.Left);
            name.fontStyle = FontStyles.Bold;
            var details = ShopText(page, "", .365f, .37f, .926f, .6f, 23, PageInk, TextAlignmentOptions.Left);
            var capacity = ShopText(page, "", .365f, .27f, .926f, .366f, 21, Rubric, TextAlignmentOptions.Left);
            var equip = Ribbon(page, "Equip", .06f, .071f, .332f, .245f, () => AcceptGear(true), preview);
            var carry = Ribbon(page, "Carry", .36f, .071f, .637f, .245f, () => AcceptGear(false), preview);
            var proceed = Ribbon(page, "Continue", .323f, .071f, .677f, .245f, ContinueReward, preview, true);
            if (preview)
            {
                equip.gameObject.SetActive(false);
                carry.gameObject.SetActive(false);
                SupplyArt(art, Treasure.TravelersCloak);
                name.text = TreasureInventory.Name(Treasure.TravelersCloak);
                details.text = "Correct answer. You escaped the trap.";
                capacity.text = "Items 4/6   ·   Treasures 3/3";
                return;
            }
            discoveryIcon = art;
            discoveryName = name;
            discoveryCapacity = capacity;
            rewardHeadline = heading;
            rewardDetails = details;
            equipWeapon = equip;
            keepForInn = carry;
            rewardContinue = proceed;
        }

        private GameObject journeyPanel;
        private TMP_Text journeyTitle, journeyHint, journeyHero, journeyHp, journeyFaith, journeyStats;
        private RectTransform journeySeal, journeyHealthFill, journeyFaithFill;
        private HeroOccupation? journeyPortrait;
        private Button journeyItems, journeyBegin, journeyGuard, journeyTakeHit, journeyReset;

        private void DrawJourney(RectTransform page, bool preview)
        {
            var seal = GearPanel(page, "Hero", .038f, .243f, .19f, .815f, Color.clear);
            var heroName = ShopText(page, "", .201f, .614f, .46f, .83f, 24, PageInk, TextAlignmentOptions.Left);
            heroName.fontStyle = FontStyles.Bold;
            TMP_Text MeterLabel(string kind, float bottom, out RectTransform fill)
            {
                var track = InkArt(page, kind + "-track", .191f, bottom, .46f, bottom + .195f).rectTransform;
                var lane = GearPanel(track, "Fill bounds", .073f, .095f, .927f, .266f, Color.clear);
                fill = InkArt(lane, kind + "-fill", 0, 0, 1, 1).rectTransform;
                return ShopText(track, "", .106f, .302f, .895f, .949f, 22, Parchment, TextAlignmentOptions.Left);
            }
            var hp = MeterLabel("hp", .442f, out var healthBar);
            var faith = MeterLabel("faith", .24f, out var faithBar);
            var title = PageTitle(page, "Arrow volley", .453f, .668f, .97f, .9f);
            title.fontSizeMax = 27;
            var hint = ShopText(page, "", .465f, .443f, .938f, .68f, 21, PageInk);
            var items = Ribbon(page, "Items", .459f, .192f, .646f, .443f, OpenJourneyItems, preview);
            var begin = Ribbon(page, "Begin question", .659f, .192f, .944f, .443f, BeginJourneyQuestion, preview, true);
            var stats = ShopText(page, "", .065f, .056f, .935f, .204f, 19, Rubric);
            if (preview)
            {
                DrawHeroSeal(seal, occupation);
                heroName.text = HeroOccupations.Name(occupation) + " · Lv 9";
                hp.text = "HP 50 / 50";
                faith.text = "Faith 18 / 18";
                title.text = "Arrow volley  ·  3/4";
                hint.text = "Answer to defend · 10 seconds per question · Arrows deal +1 damage.";
                stats.text = "Score 130,264   ·   Gear 50%   ·   Armor 25/26   ·   Fear 45 / World 45";
                return;
            }
            journeySeal = seal;
            journeyHero = heroName;
            journeyHealthFill = healthBar;
            journeyFaithFill = faithBar;
            journeyHp = hp;
            journeyFaith = faith;
            journeyTitle = title;
            journeyHint = hint;
            journeyStats = stats;
            journeyItems = items;
            journeyBegin = begin;
            journeyGuard = Ribbon(page, "Defend", .45f, .192f, .739f, .443f, () => ResolveDefense(true), false);
            journeyTakeHit = Ribbon(page, "Take the hit", .743f, .192f, .957f, .443f, () => ResolveDefense(false), false);
            journeyReset = Ribbon(page, "Reset board", .55f, .192f, .852f, .443f, OpenResetFromBattle, false);
        }

        private void OpenJourneyItems()
        {
            if (!InMosesQuiz || MenuIsOpen || battle.ItemsDisabled) return;
            ShowPouch();
            if (pouchPanel.activeSelf) journeyPanel.SetActive(false);
        }

        private void BeginJourneyQuestion()
        {
            if (!InMosesQuiz || MenuIsOpen || trivia != null || AdvancementOpen || !journeyPanel.activeSelf) return;
            // A crossing can have enough Faith to start in ChooseAction. Begin is the free option.
            if (battle.Turn == BattleTurn.ChooseAction && !battle.TryCommitFaith(0)) return;
            if (battle.Turn == BattleTurn.AttackQuestion) OpenMosesQuestion();
        }

        private void ShowJourneyTurn()
        {
            if (journeyPortrait != occupation)
            {
                foreach (Transform layer in journeySeal) Destroy(layer.gameObject);
                DrawHeroSeal(journeySeal, occupation);
                journeyPortrait = occupation;
            }
            if (battle.Turn == BattleTurn.AttackQuestion) battle.PrepareReadiness();
            SetBarFill(journeyHealthFill, (float)battle.WarriorHealth / battle.HeroMaxHealth);
            SetBarFill(journeyFaithFill, (float)battle.Faith / Mathf.Max(1, battle.MaxFaith));
            journeyHero.text = heroHealthLabel.text;
            journeyHp.text = heroHealthNumber.text;
            journeyFaith.text = fighterFaith.text;
            journeyTitle.text = MosesQuestionTitle;
            journeyStats.text = battleVitals.text + "   |   " + fighterFear.text;
            bool defending = battle.Turn == BattleTurn.ChooseDefense;
            journeyHint.text = MosesQuestionStatus;
            if (defending)
            {
                var defense = HeroOccupations.Defense(occupation, run.HeroLevel);
                journeyHint.text = $"Incoming damage: {battle.PendingDamage} HP. " + (battle.BackpackDefense
                    ? "Sacrifice a random backpack item to avoid the hit."
                    : occupation == HeroOccupation.FutureWarrior
                        ? $"{battle.CurrentShieldChance}% chance to block {battle.ShieldReduction(battle.PendingDamage)} HP."
                        : defense.Description);
                journeyGuard.GetComponentInChildren<TMP_Text>(true).text = battle.BackpackDefense
                    ? "Sacrifice" : $"{defense.Name} · {defense.Cost} Faith";
                journeyGuard.interactable = battle.BackpackDefense || battle.CanDefend;
            }
            journeyGuard.gameObject.SetActive(defending);
            journeyTakeHit.gameObject.SetActive(defending);
            journeyItems.gameObject.SetActive(!defending && !battle.ItemsDisabled);
            journeyBegin.gameObject.SetActive(!defending);
            journeyReset.gameObject.SetActive(false);
            journeyPanel.SetActive(true);
            var focus = !defending ? journeyBegin : journeyGuard.interactable ? journeyGuard : journeyTakeHit;
            UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(focus.gameObject);
        }

        private void JourneyExhausted(string reason)
        {
            journeyHint.text = reason;
            journeyItems.gameObject.SetActive(false);
            journeyBegin.gameObject.SetActive(false);
            journeyReset.gameObject.SetActive(true);
            UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(journeyReset.gameObject);
        }

        private void DrawEncounter(RectTransform page, bool preview)
        {
            var badge = PageTitle(page, "Enemy level 7", .36f, .774f, .926f, .915f);
            badge.fontSizeMax = 25;
            var backing = GearPanel(page, "Encounter portrait", .066f, .291f, .351f, .868f, Color.clear);
            InkArt(backing, "medallion", 0, 0, 1, 1).preserveAspect = true;
            var image = PouchIcon(backing, .5f, .5f, 240);
            image.name = "Enemy portrait";
            var fitter = image.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            var name = ShopText(page, "", .375f, .63f, .933f, .773f, 35, PageInk, TextAlignmentOptions.Left);
            name.fontStyle = FontStyles.Bold;
            var taunt = ShopText(page, "", .375f, .368f, .936f, .624f, 22, PageInk, TextAlignmentOptions.Left);
            var rod = Ribbon(page, "Serpent Rod · 6 Faith", .056f, .221f, .405f, .359f, WeakenEnemy, preview, size:21);
            var net = Ribbon(page, "Fishing Net", .419f, .221f, .656f, .359f, () => TryEscape(false), preview, size:21);
            var shoes = Ribbon(page, "Run · 8 Faith", .675f, .221f, .939f, .359f, () => TryEscape(true), preview, size:21);
            var start = Ribbon(page, "Begin Battle", .46f, .058f, .85f, .219f, BeginBattle, preview, true);
            var pass = Ribbon(page, "Safe Passage", .137f, .058f, .45f, .219f, UseSafePassage, preview);
            if (preview)
            {
                image.texture = Resources.Load<Texture2D>("Story/MosesChariot");
                if (image.texture) fitter.aspectRatio = (float)image.texture.width / image.texture.height;
                name.text = "Egyptian Chariot";
                taunt.text = "A roaming enemy blocks your path. Your roll ends here.\n\nThe wheels are faster than your feet.";
                return;
            }
            enemyPortrait = image;
            encounterBadge = badge;
            enemyIntroName = name;
            enemyTaunt = taunt;
            aaronIntroButton = rod;
            netIntroButton = net;
            shoesIntroButton = shoes;
            safePassageButton = pass;
            beginBattleButton = start;
        }
    }
}
