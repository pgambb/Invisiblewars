using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private GameObject exitMenu;
        private TMP_Text exitMessage;
        private Button exitButton;
        private Button resumeButton;
        private Button menuResetButton;
        private Slider musicVolumeControl;
        private TMP_Text musicVolumeLabel;
        private Button musicMuteButton;
        private Button cancelResetButton;
        private GameObject menuOptions;
        private GameObject resetConfirmation;
        private Button titleButton;
        private Button quitButton;
        private InputAction exitShortcut;
        private GameObject preMenuSelection;
        private double menuOpenedAt;
        private double timeInExitMenu;

        private bool MenuIsOpen => exitMenu != null && exitMenu.activeSelf;
        private double TriviaClock => (MenuIsOpen ? menuOpenedAt : Time.unscaledTimeAsDouble) - timeInExitMenu;

        private void CreateExitMenu(RectTransform screen)
        {
            exitButton = Ribbon(screen, "Menu", .91f, .932f, .985f, .992f, OpenExitMenu, false, size:22);
            var overlay = AddPanel("Exit Menu", screen, Vector2.zero, Vector2.one);
            overlay.GetComponent<Image>().color = new Color32(14, 10, 9, 135);
            exitMenu = overlay.gameObject;

            var panel = AddPanel("Exit Options", overlay, Vector2.one * 0.5f, Vector2.one * 0.5f);
            panel.sizeDelta = new Vector2(392f, 406f);
            RpgUi.Frame(panel, RpgUi.Gold);
            menuOptions = panel.gameObject;
            var title = AddText("Exit Title", panel, new Vector2(0.07f, 0.84f), new Vector2(0.93f, 0.97f));
            title.text = "Game menu";
            if (!constructFighting)
            {
                title.gameObject.SetActive(false);
                var logging = AddButton("Combat log", panel, .12f, .88f, () => {}, .85f, .97f);
                var label = logging.GetComponentInChildren<TMP_Text>();
                label.text = GenesisLoggingLabel;
                logging.onClick.AddListener(() => { ToggleGenesisLogging(); label.text = GenesisLoggingLabel; });
            }
            title.fontStyle = FontStyles.Bold;
            title.fontSizeMax = 26f;
            exitMessage = AddText("Exit Message", panel, new Vector2(0.07f, 0.74f), new Vector2(0.93f, 0.84f));
            exitMessage.fontSizeMax = 15f;

            CreateMusicControls(panel);
            resumeButton = AddButton("Keep playing", panel, 0.12f, 0.88f, CloseExitMenu, 0.43f, 0.53f);
            RpgUi.StyleButton(resumeButton, primary: true);
            menuResetButton = AddButton("Reset board", panel, 0.12f, 0.88f, ShowResetConfirmation, 0.22f, 0.31f);
            titleButton = AddButton("Return to title", panel, 0.12f, 0.88f, ReturnToTitle, 0.12f, 0.21f);
            quitButton = AddButton("Quit to desktop", panel, 0.12f, 0.88f, QuitGame, 0.02f, 0.11f);

            characterButton = AddButton("Character", panel, .12f, .49f, OpenCharacterWindow, .325f, .415f);
            guideMenuButton = AddButton("Game guide", panel, .51f, .88f, OpenGameGuide, .325f, .415f);
            CreateGameGuide(overlay);
            CreateLayoutSettings(screen,panel);
            CreateCharacterWindow(overlay);

            var confirm = AddPanel("Reset Confirmation", overlay, Vector2.one * 0.5f, Vector2.one * 0.5f);
            confirm.sizeDelta = new Vector2(372f, 176f);
            RpgUi.Frame(confirm, RpgUi.Gold);
            resetConfirmation = confirm.gameObject;
            var resetHeading = AddText("Reset title", confirm, new Vector2(0.06f, 0.73f), new Vector2(0.94f, 0.94f));
            resetHeading.text = "Restart this board?";
            resetHeading.fontSizeMax = 24f;
            AddText("Reset message", confirm, new Vector2(0.06f, 0.34f), new Vector2(0.94f, 0.72f))
                .text = "Progress on this board will be lost. Your campaign will restart at this board's entrance.";
            cancelResetButton = AddButton("Cancel reset", confirm, 0.08f, 0.47f, CancelReset, 0.08f, 0.30f);
            AddButton("Confirm reset", confirm, 0.53f, 0.92f, ConfirmBoardReset, 0.08f, 0.30f);
            resetConfirmation.SetActive(false);
            exitMenu.SetActive(false);

            exitShortcut = new InputAction("Exit menu", InputActionType.Button, "<Keyboard>/escape");
            exitShortcut.AddBinding("<Gamepad>/buttonEast");
            exitShortcut.performed += context =>
            {
                if(titleGate&&titleGate.Blocking)return;
                if (creditsPanel != null && creditsPanel.activeSelf) { CloseCredits(); return; }
                if (GuideIsOpen) { CloseGameGuide(); return; }
                if(flyout){CloseFlyout();return;}
                if (context.control.device is Gamepad && !skillsOpen && !(mapDrawer && mapDrawer.gameObject.activeInHierarchy)) return;
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
                if (constructConsole != null && constructConsole.gameObject.activeSelf)
                {
                    CloseConstructControls();
                    return;
                }
#endif
                if (Arranging) CloseLayoutEditor();
                else if (CharacterIsOpen && !openedFromItems)
                    CloseCharacterWindow();
                else if (MenuIsOpen && resetConfirmation.activeSelf)
                    CancelReset();
                else if (MenuIsOpen)
                    CloseExitMenu();
                else if (pouchPanel != null && pouchPanel.activeSelf)
                {
                    if (ItemRollInProgress) return;
                    if (statusPicker.activeSelf) statusPicker.SetActive(false);
                    else if (boardEffectPrompt.activeSelf) FinishBoardConfirmation(false);
                    else { ClosePouch(); return; }
                    ShowPouch();
                }
                else if (AdvancementOpen)
                    BackAdvancement();
                else if (merchantPanel != null && merchantPanel.activeSelf)
                    CloseMerchant();
                else if (sanctuary && sanctuary.activeSelf && !betweenBoards)
                    LeaveSanctuary(false);
                else if (fieldActionPanel != null && fieldActionPanel.activeSelf)
                    CloseFieldActions();
                else if (CloseCommandDrawer()) return;
                else
                    OpenExitMenu();
            };
            exitShortcut.Enable();
        }

        private void CreateMusicControls(RectTransform panel)
        {
            musicVolumeLabel = AddText("Music volume label", panel, new Vector2(0.12f, 0.69f), new Vector2(0.60f, 0.745f));
            musicVolumeLabel.alignment = TextAlignmentOptions.MidlineLeft;
            musicVolumeLabel.fontSizeMax = 17f;
            var bar = new GameObject("Music volume slider", typeof(RectTransform), typeof(Slider));
            var rect = (RectTransform)bar.transform;
            rect.SetParent(panel, false);
            RpgUi.Place(rect, 0.12f, 0.575f, 0.62f, 0.685f);

            var track = AddPanel("Music volume track", rect, new Vector2(0f, 0.38f), new Vector2(1f, 0.62f));
            RpgUi.Skin(track.GetComponent<Image>(), RpgUi.Deep);
            RpgUi.Frame(track, RpgUi.Gold);
            var fill = AddPanel("Music volume fill", track, Vector2.zero, Vector2.one);
            fill.GetComponent<Image>().color = RpgUi.Gold;
            fill.GetComponent<Image>().raycastTarget = false;
            var thumbArea = new GameObject("Thumb area", typeof(RectTransform)).GetComponent<RectTransform>();
            thumbArea.SetParent(rect, false);
            RpgUi.Place(thumbArea, 0.03f, 0f, 0.97f, 1f);
            var thumb = AddPanel("Music volume thumb", thumbArea, new Vector2(0f, 0.18f), new Vector2(0f, 0.82f));
            thumb.sizeDelta = new Vector2(13f, 0f);
            RpgUi.Skin(thumb.GetComponent<Image>(), RpgUi.Ivory);

            musicVolumeControl = bar.GetComponent<Slider>();
            musicVolumeControl.fillRect = fill;
            musicVolumeControl.handleRect = thumb;
            musicVolumeControl.targetGraphic = thumb.GetComponent<Image>();
            musicVolumeControl.maxValue = 100f;
            musicVolumeControl.wholeNumbers = true;
            var tint = musicVolumeControl.colors;
            tint.highlightedColor = new Color(1f, 0.83f, 0.52f);
            tint.selectedColor = tint.highlightedColor;
            musicVolumeControl.colors = tint;
            musicVolumeControl.onValueChanged.AddListener(value =>
            {
                prototypeAudio.SetMusicVolume(value / 100f);
                RefreshMusicSettings();
            });

            musicMuteButton = AddButton("Mute music", panel, 0.66f, 0.88f, ToggleMusic, 0.575f, 0.705f);
            RefreshMusicSettings();
        }

        private void ToggleMusic()
        {
            prototypeAudio.SetMusicMuted(!prototypeAudio.MusicMuted);
            RefreshMusicSettings();
        }

        private void RefreshMusicSettings()
        {
            float percent = prototypeAudio.MusicVolume * 100f;
            musicVolumeControl.SetValueWithoutNotify(percent);
            musicVolumeLabel.text = $"Music volume  {percent:0}%";
            musicMuteButton.GetComponentInChildren<TMP_Text>(true).text =
                prototypeAudio.MusicMuted ? "Unmute" : "Mute";
        }

        private static void SetExitNavigation(Selectable control, Selectable up, Selectable down,
            Selectable left = null, Selectable right = null)
        {
            control.navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnUp = up,
                selectOnDown = down,
                selectOnLeft = left,
                selectOnRight = right
            };
        }

        private void OpenExitMenu()
        {
            CancelHeldRoll();
            if (MenuIsOpen)
                return;
            bool atTitle = previewingOrigin || (occupationBackdrop != null && occupationBackdrop.activeSelf);
            exitMessage.text = atTitle ? string.Empty
                : "Loading a save resumes at the last saved board start.";
            titleButton.gameObject.SetActive(!atTitle);
            if (constructFighting) titleButton.GetComponentInChildren<TMP_Text>().text = "Return to Construct";
            characterButton.gameObject.SetActive(!atTitle && run != null);
            bool resetAvailable = !constructFighting && !atTitle && (chapter == BoardChapter.Wilderness ||
                (combatDefeat && boardDefeatPanel && boardDefeatPanel.activeInHierarchy) ||
                tactics!=null && !playingMoves && !reviewing && trivia==null && NeedsQuestions ||
                !ItemRollInProgress && ((boardPanel.activeInHierarchy && !moving && battle == null && innStay == null) ||
                (battlePanel != null && battlePanel.activeInHierarchy && (battle?.IsFinished == true || NeedsQuestions))));
            menuResetButton.gameObject.SetActive(resetAvailable);
            menuOptions.SetActive(true);
            resetConfirmation.SetActive(false);
            RefreshMusicSettings();
            SetExitNavigation(musicVolumeControl, quitButton, resumeButton);
            SetExitNavigation(musicMuteButton, quitButton, resumeButton, musicVolumeControl);
            SetExitNavigation(resumeButton, musicMuteButton, characterButton.gameObject.activeSelf ? characterButton : quitButton);
            var belowArrange = characterButton.gameObject.activeSelf ? characterButton : guideMenuButton;
            SetExitNavigation(resumeButton,musicVolumeControl,belowArrange,null,arrangeButton);
            SetExitNavigation(arrangeButton,musicMuteButton,guideMenuButton,resumeButton,null);
            SetExitNavigation(characterButton, resumeButton, resetAvailable ? menuResetButton : titleButton, null, guideMenuButton);
            SetExitNavigation(guideMenuButton, arrangeButton, resetAvailable ? menuResetButton :
                atTitle ? quitButton : titleButton, characterButton.gameObject.activeSelf ? characterButton : null);
            SetExitNavigation(menuResetButton, characterButton, titleButton);
            SetExitNavigation(titleButton, resetAvailable ? menuResetButton : characterButton, quitButton);
            SetExitNavigation(quitButton, atTitle ? guideMenuButton : titleButton, musicVolumeControl);
            BlockStoryInputForFrame();
            preMenuSelection = EventSystem.current?.currentSelectedGameObject;
            menuOpenedAt = Time.unscaledTimeAsDouble;
            exitMenu.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(resumeButton.gameObject);
        }

        private void MaintainExitMenuFocus()
        {
            if (!MenuIsOpen || EventSystem.current == null)
                return;
            var selected = EventSystem.current.currentSelectedGameObject;
            var activeWindow = Arranging ? layoutEditor.gameObject : GuideIsOpen ? gameGuide.gameObject : CharacterIsOpen && !openedFromItems ? characterWindow : exitMenu;
            if (selected == null || !selected.activeInHierarchy || !selected.transform.IsChildOf(activeWindow.transform))
            {
                if (selected != null && selected.activeInHierarchy && !selected.transform.IsChildOf(exitMenu.transform))
                    preMenuSelection = selected;
                EventSystem.current.SetSelectedGameObject((Arranging ? lockButton : GuideIsOpen ? guideSections[guideSection] : CharacterIsOpen && !openedFromItems ? characterTabs[characterTab] : resetConfirmation.activeSelf ? cancelResetButton : resumeButton).gameObject);
            }
        }

        private void OpenResetFromBattle()
        {
            OpenExitMenu();
            ShowResetConfirmation();
        }

        private void ShowResetConfirmation()
        {
            if (!menuResetButton.gameObject.activeSelf)
                return;
            menuOptions.SetActive(false);
            resetConfirmation.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(cancelResetButton.gameObject);
        }

        private void CancelReset()
        {
            resetConfirmation.SetActive(false);
            menuOptions.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(menuResetButton.gameObject);
        }

        private void ConfirmBoardReset()
        {
            CloseExitMenu();
            if (chapter == BoardChapter.Wilderness)
            {
                if (!TryRestartQuestionHistory()) return;
                // A fresh scene also cancels any pending fork, battle, or terrain question.
                nextChapterEntry = chapterEntry;
                if (nextChapterEntry != null)
                {
                    nextChapterEntry.Prayer = prayer;
                    nextChapterEntry.EncounterSeed = encounterSeed;
                }
                resumeCheckpoint = true;
                SceneManager.LoadScene(ChapterScene(chapter));
                return;
            }
            ResetBoard();
            EventSystem.current?.SetSelectedGameObject(rollButton.gameObject);
        }

        private void CloseExitMenu()
        {
            if (GuideIsOpen)
            {
                CloseGameGuide();
                return;
            }
            if (CharacterIsOpen && !openedFromItems)
            {
                CloseCharacterWindow();
                return;
            }
            if (!MenuIsOpen)
                return;
            BlockStoryInputForFrame();
            timeInExitMenu += Time.unscaledTimeAsDouble - menuOpenedAt;
            PlayerPrefs.Save();
            exitMenu.SetActive(false);
            var target = preMenuSelection != null && preMenuSelection.activeInHierarchy
                ? preMenuSelection : exitButton.gameObject;
            EventSystem.current?.SetSelectedGameObject(target);
            preMenuSelection = null;
        }

        private void ReturnToTitle()
        {
            if (constructFighting) { ReturnToConstruct(); return; }
            PlayerPrefs.Save();
            SceneManager.LoadScene("GeneratedBoardPrototype");
        }

        private static void QuitGame()
        {
            PlayerPrefs.Save();
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
}
