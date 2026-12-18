using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private const float DockButtonBottom = 0.07f;
        private const float DockButtonTop = 0.33f;
        private RawImage boardHeroPortrait;
        private TMP_Text boardHeroIdentity;
        private TMP_Text boardHealthText;
        private TMP_Text boardFaithText;
        private TMP_Text boardFear;
        private TMP_Text boardInventory;
        private RectTransform boardHealthFill;
        private RectTransform boardFaithFill;
        private HeroOccupation? portraitOccupation;
        private TMP_Text commandDetails;
        private TMP_Text commandReminder;
        private TMP_Text fighterFaith;
        private TMP_Text fighterFear;
        private RectTransform questionTimerFill;
        private RectTransform questionPlate;
        private TMP_Text encounterBadge;

        private void CreateBoardDock(Transform screen)
        {
            var dock = AddPanel("Controls Panel", screen, new Vector2(0.075f, 0f), new Vector2(0.925f, 0f));
            dock.pivot = new Vector2(0.5f, 0f);
            dock.sizeDelta = new Vector2(0f, 92f);
            dock.anchoredPosition = new Vector2(0f, 12f);
            boardPanel = dock.gameObject;
            RpgUi.Frame(dock, new Color32(177, 137, 79, 190));

            var portraitFrame = AddPanel("Hero portrait frame", dock, new Vector2(0.011f, 0.10f), new Vector2(0.070f, 0.90f));
            portraitFrame.GetComponent<Image>().color = RpgUi.Deep;
            RpgUi.Frame(portraitFrame, new Color32(145, 109, 65, 185));
            boardHeroPortrait = new GameObject("Hero portrait", typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter))
                .GetComponent<RawImage>();
            boardHeroPortrait.transform.SetParent(portraitFrame, false);
            RpgUi.Place(boardHeroPortrait.rectTransform, 0.06f, 0.03f, 0.94f, 0.97f);
            boardHeroPortrait.raycastTarget = false;
            boardHeroPortrait.GetComponent<AspectRatioFitter>().aspectMode = AspectRatioFitter.AspectMode.FitInParent;

            boardHeroIdentity = DockText("Hero and level", dock, 0.084f, 0.67f, 0.305f, 0.94f, 18f, RpgUi.Ivory);
            boardHealthText = DockText("Board HP", dock, 0.085f, 0.41f, 0.182f, 0.65f, 14f, RpgUi.Ivory);
            boardFaithText = DockText("Board Faith", dock, 0.085f, 0.16f, 0.182f, 0.40f, 14f, RpgUi.Ivory);
            boardHealthFill = Meter(dock, "Board health meter", 0.183f, 0.47f, 0.295f, 0.56f, RpgUi.Health);
            boardFaithFill = Meter(dock, "Board Faith meter", 0.183f, 0.23f, 0.295f, 0.32f, RpgUi.Faith);

            CreateLocationDisplay(dock);
            message = DockText("Board Status", dock, 0.325f, 0.36f, 0.756f, 0.74f, 13f, RpgUi.Muted);
            message.fontSizeMin = 10f;
            message.overflowMode = TextOverflowModes.Ellipsis;
            message.alignment = TextAlignmentOptions.Midline;
            var holdButton = (HoldRollButton)AddButton("Roll Die", dock, 0.326f, 0.476f, RollDie,
                DockButtonBottom, DockButtonTop, typeof(HoldRollButton));
            holdButton.BeginHold = BeginHeldRoll;
            holdButton.ReleaseHold = CommitHeldRoll;
            holdButton.CancelHold = CancelHeldRoll;
            rollButton = holdButton;
            RpgUi.StyleButton(rollButton, primary: true);
            RpgUi.Icon(rollButton, "die");
            upperButton = AddButton(chapter == BoardChapter.Noah ? "Stream Path" : "Pine Trail (Inn)",
                dock, 0.325f, 0.525f, () => ChooseRouteAt(0), DockButtonBottom, DockButtonTop);
            lowerButton = AddButton(chapter == BoardChapter.Noah ? "Pitch Store" : "Ravine Trail (Chest)",
                dock, 0.539f, 0.743f, () => ChooseRouteAt(1), DockButtonBottom, DockButtonTop);
            boardFear = DockText("World Fear", dock, 0.780f, 0.70f, 0.982f, 0.94f, 16f, RpgUi.Fear);
            boardVitals = DockText("Board Vitals", dock, 0.780f, 0.35f, 0.982f, 0.68f, 13f, RpgUi.Muted);
            boardInventory = DockText("Board Inventory", dock, 0.780f, DockButtonBottom, 0.982f, DockButtonTop, 13f, RpgUi.Muted);
            boardFear.alignment = boardVitals.alignment = boardInventory.alignment = TextAlignmentOptions.MidlineRight;
            foreach (float x in new[] { 0.312f, 0.766f })
            {
                var divider = AddPanel("Dock divider", dock, new Vector2(x, 0.18f), new Vector2(x, 0.82f));
                divider.sizeDelta = new Vector2(1f, 0f);
                divider.GetComponent<Image>().color = new Color32(156, 117, 69, 110);
                divider.GetComponent<Image>().raycastTarget = false;
            }
        }

        private void UpdateBoardDock()
        {
            if (portraitOccupation != occupation)
            {
                string portrait = occupation == HeroOccupation.FutureWarrior ? "FutureWarriorPortrait"
                    : PrototypeArt.HeroPrefix(occupation).Substring("Board".Length) + "Portrait";
                boardHeroPortrait.texture = Resources.Load<Texture2D>("PrototypeArt/" + portrait);
                if (boardHeroPortrait.texture != null)
                    boardHeroPortrait.GetComponent<AspectRatioFitter>().aspectRatio =
                        (float)boardHeroPortrait.texture.width / boardHeroPortrait.texture.height;
                portraitOccupation = occupation;
            }
            int maxFaith = BoardMaxFaith;
            boardHeroIdentity.text = $"{HeroOccupations.Name(occupation)}  |  Lv {run.HeroLevel}";
            boardHealthText.text = $"HP {warriorHealth}/{HeroMaxHealth}" + (pendingTrialHealth > 0 ? $" +{pendingTrialHealth}" : "");
            boardFaithText.text = $"Faith {warriorFaith}/{maxFaith}";
            SetBarFill(boardHealthFill, (float)warriorHealth / HeroMaxHealth);
            SetBarFill(boardFaithFill, (float)warriorFaith / maxFaith);
            boardFear.text = $"{run.BoardTime}  |  World Fear {run.Fear}";
            boardVitals.text = $"Score {run.Score:N0}  ·  Silver {campaignLoot.Silver}" + (run.PitchMarked ? "\nPitch-marked" : "");
            boardInventory.text = $"Items {treasures.ItemCount}/{treasures.ItemCapacity}  ·  Treasures {treasures.TreasureCount}/{treasures.TreasureCapacity}";
        }

        private TMP_Text DockText(string name, RectTransform parent, float left, float bottom, float right, float top,
            float fontSize, Color tint)
        {
            var text = AddText(name, parent, new Vector2(left, bottom), new Vector2(right, top));
            text.fontSizeMin = 11f;
            text.fontSizeMax = fontSize;
            text.color = tint;
            text.alignment = TextAlignmentOptions.MidlineLeft;
            return text;
        }

        private static RectTransform Meter(RectTransform parent, string name, float left, float bottom, float right, float top, Color tint)
        {
            var track = AddPanel(name, parent, new Vector2(left, bottom), new Vector2(right, top));
            track.GetComponent<Image>().color = new Color32(65, 57, 53, 255);
            track.GetComponent<Image>().raycastTarget = false;
            var fill = AddPanel("Fill", track, Vector2.zero, Vector2.one);
            fill.GetComponent<Image>().color = tint;
            fill.GetComponent<Image>().raycastTarget = false;
            return fill;
        }

        private void RefreshCombatFaith()
        {
            int delta = battle.Faith - displayedFaith;
            displayedFaith = battle.Faith;
            SetBarFill(combatFaithFill, battle.MaxFaith > 0 ? (float)battle.Faith / battle.MaxFaith : 0f);
            fighterFaith.text = $"Faith {battle.Faith}/{battle.MaxFaith}";
            if (delta == 0) return;
            RpgUi.Place(heroHealthLabel.rectTransform, .05f, .13f, .65f, .195f);
            if (onBattleStage && combatView == CombatView.Playback) FloatCombatText($"{delta:+0;-0} Faith", 2, RpgUi.Faith);
            faithChange.text = $"{delta:+0;-0} Faith";
            faithChange.color = delta < 0 ? new Color32(255, 181, 123, 255) : new Color32(150, 231, 211, 255);
            faithChange.gameObject.SetActive(true);
            faithCueSeconds = 2f;
        }

        private void RefreshHeroStatusPanel()
        {
            var names = new System.Collections.Generic.List<string>();
            var lines = new System.Collections.Generic.List<string>();
            void Add(string name, string detail)
            {
                names.Add(name);
                lines.Add(string.IsNullOrEmpty(detail) ? name : $"{name}  {detail}");
            }

            if (battle.ShakenQuestions > 0) Add("Shaken", $"{battle.ShakenQuestions} questions left");
            if (battle.Burning) Add("Burning", $"Douse: {DifficultyName(battle.BurningTier)}+");
            if (battle.Poisoned) Add("Poisoned", $"+{battle.PoisonDamage} damage on a miss");
            if (run.PitchMarked) Add("Pitch Mark", "+1 damage on next fire hit");
            if (battle.LockedFaithAbility != null) Add(battle.LockedFaithAbility + " locked", "1 question");
            if (battle.FaithSkillsDisabled) Add("Faith skills stunned", QuestionsLeft(battle.FaithLockTurns));
            if (battle.ItemsDisabled) Add("Items stunned", QuestionsLeft(battle.ItemLockTurns));
            if (battle.BlessedAttacks) Add("Blessed attacks", "+1 damage · pierces spirit resistance");
            if (battle.ScanActive) Add("Scan active", battle.ScholarScan ? $"1.5x damage for {battle.ScanPrepaid} more actions" : $"{battle.ScanPrepaid} prepaid · −{battle.ScanRequirement} max Faith");
            if (battle.QuestionEffect != FearSpecial.None)
                Add(FearSpecials.Name(battle.QuestionEffect), battle.TimerPenalty > 0
                    ? $"-{battle.TimerPenalty}s, 1 question" : "1 question");

            heroStatusPlate.gameObject.SetActive(names.Count > 0);
            if (UsesCombatFrames && names.Count == 0) PlaceCombatFrame((RectTransform)heroHealthLabel.transform.parent, LayoutPart.Hero);
            var added = names.FindAll(name => !activeStatusNames.Contains(name));
            activeStatusNames.Clear();
            activeStatusNames.UnionWith(names);
            if (names.Count == 0)
            {
                statusCueSeconds = 0f;
                return;
            }
            if (added.Count > 0)
            {
                heroStatusHeading.text = "Applied: " + string.Join(", ", added);
                statusCueSeconds = 2.5f;
            }
            else if (statusCueSeconds <= 0f || heroStatusList.text != string.Join("\n", lines))
            {
                heroStatusHeading.text = "Active effects";
                statusCueSeconds = 0f;
            }
            heroStatusList.text = string.Join("\n", lines);
            float rows = names.Count + 1f;
            RpgUi.Place(heroStatusPlate, 0f, -.052f * rows, 1f, 0f);
            if (UsesCombatFrames) PlaceCombatFrame((RectTransform)heroHealthLabel.transform.parent, LayoutPart.Hero);
            RpgUi.Place(heroStatusHeading.rectTransform, .04f, 1f - 1f / rows, .96f, .98f);
            RpgUi.Place(heroStatusList.rectTransform, .04f, .02f, .96f, 1f - 1f / rows);

            static string QuestionsLeft(int count) => count == 1 ? "1 question" : $"{count} questions";
        }

        private void UpdateVitalsCues()
        {
            if (MenuIsOpen || battle == null || !battleVitals.gameObject.activeInHierarchy) return;
            if (faithCueSeconds > 0f && (faithCueSeconds -= Time.unscaledDeltaTime) <= 0f)
            {
                faithChange.gameObject.SetActive(false);
                RpgUi.Place(heroHealthLabel.rectTransform, .05f, .13f, .95f, .195f);
            }
            if (statusCueSeconds > 0f && (statusCueSeconds -= Time.unscaledDeltaTime) <= 0f)
                heroStatusHeading.text = "Active effects";
        }

        private void LayoutCombatDock(bool choosingDifficulty)
        {
            var dock = (RectTransform)battlePanel.transform;
            // The difficulty cards need a third line for Faith and sometimes a fourth for an interrupt.
            largeCommandDock = choosingDifficulty;
            if (UsesCombatFrames) PlaceCombatFrame(dock,LayoutPart.Commands);
            else RpgUi.Place(dock,.025f,.018f,.975f,choosingDifficulty ? .35f : .31f);
            if (choosingDifficulty)
            {
                RpgUi.Place(battlePrompt.rectTransform, 0.04f, 0.70f, 0.96f, 0.97f);
                RpgUi.Place(commandDetails.rectTransform, 0.04f, 0.65f, 0.96f, 0.705f);
            }
            else
            {
                RpgUi.Place(battlePrompt.rectTransform, 0.04f, 0.66f, 0.64f, 0.97f);
                RpgUi.Place(commandDetails.rectTransform, 0.04f, 0.52f, 0.96f, 0.66f);
            }
        }

        private const string ActionReminder = "Committed Faith is spent even if you miss.";

        private void SetCommand(Button button, string label, string detail, string icon = "faith")
        {
            var text = button.GetComponentInChildren<TMP_Text>(true);
            text.text = label;
            text.fontSizeMax = 18f;
            text.fontSizeMin = 11f;
            RpgUi.Icon(button, icon);
            button.GetComponent<RpgButtonFeedback>().Describe(commandDetails, detail, string.Empty);
        }

        private string AbilityDetails(HeroAbility ability, bool available)
        {
            if (available)
                return ability.Description;
            if (battle.IsFaithAbilityLocked(ability.Name))
                return ability.Description + " | Locked by False Testimony.";
            if (battle.Faith < ability.Cost)
                return ability.Description + $" | Needs {ability.Cost} Faith. You have {battle.Faith}.";
            return ability.Description + " | Unavailable this turn.";
        }
    }
}
