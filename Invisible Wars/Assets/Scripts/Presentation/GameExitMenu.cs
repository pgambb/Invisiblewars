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
        private Button cancelResetButton;
        private GameObject menuOptions;
        private GameObject resetConfirmation;
        private Button titleButton;
        private Button quitButton;
        private Button defeatTitleButton;
        private Button defeatQuitButton;
        private InputAction exitShortcut;
        private GameObject preMenuSelection;
        private double menuOpenedAt;
        private double timeInExitMenu;

        private bool MenuIsOpen => exitMenu != null && exitMenu.activeSelf;
        private double TriviaClock => (MenuIsOpen ? menuOpenedAt : Time.unscaledTimeAsDouble) - timeInExitMenu;

        private void CreateExitMenu(RectTransform screen)
        {
            exitButton = AddButton("Menu", screen, 0.912f, 0.977f, OpenExitMenu, 0.938f, 0.978f);
            var overlay = AddPanel("Exit Menu", screen, Vector2.zero, Vector2.one);
            overlay.GetComponent<Image>().color = new Color32(14, 10, 9, 135);
            exitMenu = overlay.gameObject;

            var panel = AddPanel("Exit Options", overlay, Vector2.one * 0.5f, Vector2.one * 0.5f);
            panel.sizeDelta = new Vector2(360f, 274f);
            RpgUi.Frame(panel, RpgUi.Gold);
            menuOptions = panel.gameObject;
            var title = AddText("Exit Title", panel, new Vector2(0.07f, 0.79f), new Vector2(0.93f, 0.97f));
            title.text = "Game menu";
            title.fontStyle = FontStyles.Bold;
            title.fontSizeMax = 26f;
            exitMessage = AddText("Exit Message", panel, new Vector2(0.07f, 0.65f), new Vector2(0.93f, 0.78f));
            exitMessage.fontSizeMax = 15f;

            resumeButton = AddButton("Keep playing", panel, 0.12f, 0.88f, CloseExitMenu, 0.49f, 0.63f);
            RpgUi.StyleButton(resumeButton, primary: true);
            menuResetButton = AddButton("Reset board", panel, 0.12f, 0.88f, ShowResetConfirmation, 0.33f, 0.47f);
            titleButton = AddButton("Return to title", panel, 0.12f, 0.88f, ReturnToTitle, 0.17f, 0.31f);
            quitButton = AddButton("Quit to desktop", panel, 0.12f, 0.88f, QuitGame, 0.03f, 0.15f);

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
            exitShortcut.performed += _ =>
            {
                if (MenuIsOpen && resetConfirmation.activeSelf)
                    CancelReset();
                else if (MenuIsOpen)
                    CloseExitMenu();
                else
                    OpenExitMenu();
            };
            exitShortcut.Enable();
        }

        private static void SetExitNavigation(Button button, Button up, Button down)
        {
            button.navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnUp = up,
                selectOnDown = down
            };
        }

        private void OpenExitMenu()
        {
            if (MenuIsOpen)
                return;
            bool atTitle = occupationBackdrop != null && occupationBackdrop.activeSelf;
            exitMessage.text = atTitle ? string.Empty
                : "Loading a save resumes at the last saved board start.";
            titleButton.gameObject.SetActive(!atTitle);
            bool resetAvailable = !atTitle && ((boardPanel.activeInHierarchy && !moving && battle == null && innStay == null) ||
                (battlePanel != null && battlePanel.activeInHierarchy && (battle?.IsFinished == true || NeedsQuestions)));
            menuResetButton.gameObject.SetActive(resetAvailable);
            menuOptions.SetActive(true);
            resetConfirmation.SetActive(false);
            SetExitNavigation(resumeButton, quitButton, resetAvailable ? menuResetButton : atTitle ? quitButton : titleButton);
            SetExitNavigation(menuResetButton, resumeButton, titleButton);
            SetExitNavigation(titleButton, resetAvailable ? menuResetButton : resumeButton, quitButton);
            SetExitNavigation(quitButton, atTitle ? resumeButton : titleButton, resumeButton);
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
            if (selected == null || !selected.transform.IsChildOf(exitMenu.transform))
            {
                if (selected != null)
                    preMenuSelection = selected;
                EventSystem.current.SetSelectedGameObject((resetConfirmation.activeSelf ? cancelResetButton : resumeButton).gameObject);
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
            ResetBoard();
            EventSystem.current?.SetSelectedGameObject(rollButton.gameObject);
        }

        private void CloseExitMenu()
        {
            if (!MenuIsOpen)
                return;
            BlockStoryInputForFrame();
            timeInExitMenu += Time.unscaledTimeAsDouble - menuOpenedAt;
            exitMenu.SetActive(false);
            var target = preMenuSelection != null && preMenuSelection.activeInHierarchy
                ? preMenuSelection : exitButton.gameObject;
            EventSystem.current?.SetSelectedGameObject(target);
            preMenuSelection = null;
        }

        private void ReturnToTitle()
        {
            SceneManager.LoadScene("GeneratedBoardPrototype");
        }

        private static void QuitGame()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
}
