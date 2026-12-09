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
            exitButton = AddButton("Exit", screen, 0.90f, 0.985f, OpenExitMenu, 0.945f, 0.992f);
            var overlay = AddPanel("Exit Menu", screen, Vector2.zero, Vector2.one);
            overlay.GetComponent<Image>().color = new Color32(9, 14, 24, 215);
            exitMenu = overlay.gameObject;

            var panel = AddPanel("Exit Options", overlay, new Vector2(0.30f, 0.24f), new Vector2(0.70f, 0.76f));
            var title = AddText("Exit Title", panel, new Vector2(0.07f, 0.79f), new Vector2(0.93f, 0.97f));
            title.text = "Leave Invisible Wars?";
            title.fontStyle = FontStyles.Bold;
            title.fontSizeMax = 34f;
            exitMessage = AddText("Exit Message", panel, new Vector2(0.07f, 0.62f), new Vector2(0.93f, 0.78f));
            exitMessage.fontSizeMax = 19f;

            resumeButton = AddButton("Keep playing", panel, 0.12f, 0.88f, CloseExitMenu, 0.44f, 0.59f);
            titleButton = AddButton("Return to title", panel, 0.12f, 0.88f, ReturnToTitle, 0.26f, 0.41f);
            quitButton = AddButton("Quit to desktop", panel, 0.12f, 0.88f, QuitGame, 0.08f, 0.23f);
            SetExitNavigation(quitButton, titleButton, resumeButton);
            SetExitNavigation(titleButton, resumeButton, quitButton);
            exitMenu.SetActive(false);

            exitShortcut = new InputAction("Exit menu", InputActionType.Button, "<Keyboard>/escape");
            exitShortcut.performed += _ =>
            {
                if (MenuIsOpen)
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
                : "Returning to the title or quitting ends the current run.";
            titleButton.gameObject.SetActive(!atTitle);
            SetExitNavigation(resumeButton, quitButton, atTitle ? quitButton : titleButton);
            SetExitNavigation(quitButton, atTitle ? resumeButton : titleButton, resumeButton);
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
                EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
            }
        }

        private void CloseExitMenu()
        {
            if (!MenuIsOpen)
                return;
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
