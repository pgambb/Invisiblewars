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
        [SerializeField] private BibleQuestionBank questionBank;

        private BoardRun run = new BoardRun();
        private TMP_Text message;
        private Button rollButton;
        private Button upperButton;
        private Button lowerButton;
        private Button resetButton;
        private GameObject boardPanel;
        private GameObject questionPanel;
        private TMP_Text questionHeading;
        private TMP_Text questionPrompt;
        private TMP_Text questionResult;
        private TMP_Text questionClock;
        private RectTransform timerFill;
        private Button[] answerButtons;
        private Button continueButton;
        private BibleQuestion[] questions;
        private BibleQuestion activeQuestion;
        private int nextQuestion;
        private TriviaAttempt trivia;
        private bool moving;

        public void Configure(Transform heroMarker, Transform[] boardSpaces, TMP_FontAsset boardFont)
        {
            hero = heroMarker;
            spaces = boardSpaces;
            font = boardFont;
        }

        private void Start()
        {
            questions = questionBank != null ? questionBank.GetReviewedQuestions() : System.Array.Empty<BibleQuestion>();
            CreateControls();
            ResetBoard();
        }

        private void RollDie()
        {
            if (moving || trivia != null || !run.CanRoll)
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
                if (destination == BoardSpace.LowerRoute && questions.Length > 0)
                {
                    moving = false;
                    OpenQuestion();
                    yield break;
                }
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
            if (moving || trivia != null)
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

            var rect = AddPanel("Controls Panel", screen.transform, new Vector2(0.08f, 0.03f),
                new Vector2(0.92f, 0.21f));
            boardPanel = rect.gameObject;

            message = AddText("Board Status", rect, new Vector2(0.03f, 0.51f), new Vector2(0.97f, 0.98f));
            rollButton = AddButton("Roll d6", rect, 0.07f, 0.62f, RollDie);
            upperButton = AddButton("Upper route", rect, 0.07f, 0.33f, () => ChooseRoute(BoardSpace.UpperRoute));
            lowerButton = AddButton("Lower route", rect, 0.35f, 0.62f, () => ChooseRoute(BoardSpace.LowerRoute));
            resetButton = AddButton("Reset", rect, 0.68f, 0.93f, ResetBoard);

            if (questions.Length > 0)
            {
                lowerButton.GetComponentInChildren<TMP_Text>().text = "Lower route (trivia)";
                CreateQuestionPanel(screen.transform);
            }
        }

        private void CreateQuestionPanel(Transform screen)
        {
            var rect = AddPanel("Question Panel", screen, new Vector2(0.12f, 0.10f), new Vector2(0.88f, 0.90f));
            questionPanel = rect.gameObject;

            questionHeading = AddText("Question Difficulty", rect, new Vector2(0.08f, 0.92f), new Vector2(0.72f, 0.99f));
            questionHeading.alignment = TextAlignmentOptions.MidlineLeft;
            questionClock = AddText("Question Countdown", rect, new Vector2(0.74f, 0.92f), new Vector2(0.92f, 0.99f));
            questionClock.alignment = TextAlignmentOptions.MidlineRight;

            var track = AddPanel("Timer Track", rect, new Vector2(0.08f, 0.88f), new Vector2(0.92f, 0.90f));
            var trackImage = track.GetComponent<Image>();
            trackImage.color = new Color32(67, 88, 118, 255);
            trackImage.raycastTarget = false;
            timerFill = AddPanel("Timer Fill", track, Vector2.zero, Vector2.one);
            var fillImage = timerFill.GetComponent<Image>();
            fillImage.color = new Color32(247, 208, 108, 255);
            fillImage.raycastTarget = false;

            questionPrompt = AddText("Question Prompt", rect, new Vector2(0.05f, 0.75f), new Vector2(0.95f, 0.87f));
            questionPrompt.fontSizeMax = 36f;

            answerButtons = new Button[TriviaAttempt.ChoiceCount];
            for (int i = 0; i < answerButtons.Length; i++)
            {
                int choiceIndex = i;
                float bottom = 0.64f - i * 0.105f;
                answerButtons[i] = AddButton($"Answer {i + 1}", rect, 0.15f, 0.85f, () => SubmitAnswer(choiceIndex),
                    bottom, bottom + 0.085f);
            }

            questionResult = AddText("Question Result", rect, new Vector2(0.05f, 0.15f), new Vector2(0.95f, 0.31f));
            continueButton = AddButton("Continue", rect, 0.32f, 0.68f, CloseQuestion, 0.04f, 0.14f);
            questionPanel.SetActive(false);
        }

        private void OpenQuestion()
        {
            activeQuestion = questions[nextQuestion];
            trivia = new TriviaAttempt(activeQuestion);
            nextQuestion = (nextQuestion + 1) % questions.Length;

            string difficulty = activeQuestion.Difficulty == QuestionDifficulty.VeryHard
                ? "Very Hard" : activeQuestion.Difficulty.ToString();
            questionHeading.text = $"Bible question  ·  {difficulty}";
            questionPrompt.text = activeQuestion.Prompt;
            questionResult.text = string.Empty;
            for (int i = 0; i < answerButtons.Length; i++)
            {
                answerButtons[i].GetComponentInChildren<TMP_Text>().text = activeQuestion.Choices[i].Text;
                answerButtons[i].interactable = false;
            }
            continueButton.gameObject.SetActive(false);
            boardPanel.SetActive(false);
            UpdateQuestionClock(TriviaAttempt.TimeLimitSeconds);
            questionPanel.SetActive(true);
            StartCoroutine(RunQuestionCountdown(trivia));
        }

        private IEnumerator RunQuestionCountdown(TriviaAttempt attempt)
        {
            // Let the question and all four choices render before starting the clock.
            yield return null;

            attempt.StartTimer(Time.unscaledTimeAsDouble);
            foreach (var button in answerButtons)
                button.interactable = true;
            EventSystem.current?.SetSelectedGameObject(answerButtons[0].gameObject);

            while (!attempt.IsFinished)
            {
                double now = Time.unscaledTimeAsDouble;
                UpdateQuestionClock(attempt.SecondsRemaining(now));
                if (attempt.TryExpire(now))
                {
                    ShowQuestionResult(attempt);
                    yield break;
                }

                yield return null;
            }
        }

        private void UpdateQuestionClock(double secondsRemaining)
        {
            questionClock.text = $"{Mathf.CeilToInt((float)secondsRemaining)}s";
            timerFill.anchorMax = new Vector2((float)(secondsRemaining / TriviaAttempt.TimeLimitSeconds), 1f);
        }

        private void SubmitAnswer(int choiceIndex)
        {
            if (trivia == null || trivia.IsFinished)
                return;

            double now = Time.unscaledTimeAsDouble;
            if (trivia.TrySubmit(activeQuestion.Choices[choiceIndex].Id, now) || trivia.HasTimedOut)
            {
                UpdateQuestionClock(trivia.SecondsRemaining(now));
                ShowQuestionResult(trivia);
            }
        }

        private void ShowQuestionResult(TriviaAttempt attempt)
        {
            foreach (var button in answerButtons)
                button.interactable = false;

            string result = attempt.HasTimedOut ? "Time’s up" : attempt.IsCorrect ? "Correct" : "Incorrect";
            questionResult.text = $"{result}\n{activeQuestion.ScriptureReference} ({activeQuestion.Translation})\n" +
                activeQuestion.Explanation;
            continueButton.gameObject.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(continueButton.gameObject);
        }

        private void CloseQuestion()
        {
            if (trivia == null || !trivia.IsFinished)
                return;

            trivia = null;
            activeQuestion = null;
            questionPanel.SetActive(false);
            boardPanel.SetActive(true);
            if (run.RemainingSteps > 0)
            {
                StartCoroutine(Walk("Encounter resolved. "));
                return;
            }

            message.text = "Encounter resolved. Roll the die to continue.";
            UpdateControls();
            EventSystem.current?.SetSelectedGameObject(rollButton.gameObject);
        }

        private static RectTransform AddPanel(string panelName, Transform parent, Vector2 min, Vector2 max)
        {
            var panel = new GameObject(panelName, typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)panel.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            panel.GetComponent<Image>().color = new Color32(20, 28, 42, 250);
            return rect;
        }

        private Button AddButton(string label, RectTransform parent, float left, float right,
            UnityEngine.Events.UnityAction onClick, float bottom = 0.12f, float top = 0.48f)
        {
            var buttonObject = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            var rect = (RectTransform)buttonObject.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(left, bottom);
            rect.anchorMax = new Vector2(right, top);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var image = buttonObject.GetComponent<Image>();
            image.color = new Color32(67, 88, 118, 255);
            var button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);
            AddText("Label", rect, Vector2.zero, Vector2.one).text = label;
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
