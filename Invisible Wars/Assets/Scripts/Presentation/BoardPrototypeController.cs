using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed class BoardPrototypeController : MonoBehaviour
    {
        [SerializeField] private Transform hero;
        [SerializeField] private Transform[] spaces;
        [SerializeField] private TMP_FontAsset font;

        private BoardRun run = new BoardRun();
        private TMP_Text message;
        private Button rollButton;
        private Button upperButton;
        private Button lowerButton;
        private Button resetButton;
        private bool moving;

        public void Configure(Transform heroMarker, Transform[] boardSpaces, TMP_FontAsset boardFont)
        {
            hero = heroMarker;
            spaces = boardSpaces;
            font = boardFont;
        }

        private void Start()
        {
            CreateControls();
            ResetBoard();
        }

        private void RollDie()
        {
            if (moving || !run.CanRoll)
                return;

            int result = Random.Range(1, 7);
            if (run.TryRoll(result))
                StartCoroutine(Walk($"Rolled {result}. "));
        }

        private void ChooseRoute(BoardSpace route)
        {
            if (!moving && run.TryChooseRoute(route))
                StartCoroutine(Walk(string.Empty));
        }

        private IEnumerator Walk(string rollMessage)
        {
            moving = true;
            message.text = rollMessage + "Moving…";
            UpdateControls();

            while (run.TryStep(out BoardSpace destination))
            {
                Vector3 start = hero.position;
                Vector3 finish = spaces[(int)destination].position;
                const float stepSeconds = 0.24f;
                for (float elapsed = 0f; elapsed < stepSeconds; elapsed += Time.unscaledDeltaTime)
                {
                    hero.position = Vector3.Lerp(start, finish, elapsed / stepSeconds);
                    yield return null;
                }

                hero.position = finish;
            }

            moving = false;
            if (run.NeedsRoute)
            {
                message.text = $"{rollMessage}Choose a route. Moves left: {run.RemainingSteps}.";
            }
            else
            {
                message.text = rollMessage + (run.Position switch
                {
                    BoardSpace.Fork => "At the fork. Roll again to choose a route.",
                    BoardSpace.UpperRoute => "Upper route. You found a treasure space.",
                    BoardSpace.LowerRoute => "Lower route. You reached an encounter space.",
                    BoardSpace.Rejoin => "The routes rejoin at a resting space.",
                    _ => "You reached the boss space. Reset to try another route."
                });
            }

            UpdateControls();
        }

        private void ResetBoard()
        {
            if (moving)
                return;

            run = new BoardRun();
            hero.position = spaces[(int)BoardSpace.Start].position;
            message.text = "Roll the die to begin.";
            UpdateControls();
        }

        private void UpdateControls()
        {
            rollButton.gameObject.SetActive(!run.NeedsRoute);
            rollButton.interactable = !moving && run.CanRoll;
            upperButton.gameObject.SetActive(!moving && run.NeedsRoute);
            lowerButton.gameObject.SetActive(!moving && run.NeedsRoute);
            resetButton.interactable = !moving;
        }

        private void CreateControls()
        {
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var input = new GameObject("Board Input", typeof(EventSystem), typeof(InputSystemUIInputModule));
                input.transform.SetParent(transform, false);
                input.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            }

            var screen = new GameObject("Board Controls", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            SceneManager.MoveGameObjectToScene(screen, gameObject.scene);
            screen.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = screen.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);

            var panel = new GameObject("Controls Panel", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)panel.transform;
            rect.SetParent(screen.transform, false);
            rect.anchorMin = new Vector2(0.08f, 0.03f);
            rect.anchorMax = new Vector2(0.92f, 0.21f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            panel.GetComponent<Image>().color = new Color32(20, 28, 42, 245);

            message = AddText("Board Status", rect, new Vector2(0.03f, 0.51f), new Vector2(0.97f, 0.98f));
            rollButton = AddButton("Roll d6", rect, 0.07f, 0.62f, RollDie);
            upperButton = AddButton("Upper route", rect, 0.07f, 0.33f, () => ChooseRoute(BoardSpace.UpperRoute));
            lowerButton = AddButton("Lower route", rect, 0.35f, 0.62f, () => ChooseRoute(BoardSpace.LowerRoute));
            resetButton = AddButton("Reset", rect, 0.68f, 0.93f, ResetBoard);
        }

        private Button AddButton(string label, RectTransform parent, float left, float right,
            UnityEngine.Events.UnityAction onClick)
        {
            var buttonObject = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            var rect = (RectTransform)buttonObject.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(left, 0.12f);
            rect.anchorMax = new Vector2(right, 0.48f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var image = buttonObject.GetComponent<Image>();
            image.color = new Color32(67, 88, 118, 255);
            var button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);
            AddText(label, rect, Vector2.zero, Vector2.one).text = label;
            return button;
        }

        private TMP_Text AddText(string objectName, RectTransform parent, Vector2 min, Vector2 max)
        {
            var label = new GameObject(objectName).AddComponent<TextMeshProUGUI>();
            label.rectTransform.SetParent(parent, false);
            label.rectTransform.anchorMin = min;
            label.rectTransform.anchorMax = max;
            label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
            label.font = font;
            label.color = Color.white;
            label.alignment = TextAlignmentOptions.Center;
            label.enableAutoSizing = true;
            label.fontSizeMin = 14f;
            label.fontSizeMax = 26f;
            label.raycastTarget = false;
            return label;
        }
    }
}
