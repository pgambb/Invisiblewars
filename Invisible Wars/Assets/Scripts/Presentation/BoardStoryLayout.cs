using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        [Header("Cutscene accessibility")]
        [SerializeField, Range(1f, 2f)] private float storyTextScale = 1f;
        [SerializeField] private bool reduceStoryMotion;

        private const float StoryFontSize = 17.5f;
        private const float StoryPadding = 23f;
        private const float StoryFooter = 52f;
        private const float StoryMinimumHeight = 135f;
        private static Sprite chapterTitleGradient;
        private readonly List<StorySlice> compiledStory = new List<StorySlice>();
        private RectTransform storyRoot;
        private RectTransform storyTitlePlate;
        private RectTransform storyDialogue;
        private CanvasGroup storyDialogueFade;
        private RawImage storyImage;
        private TMP_Text storyHeading;
        private TMP_Text storyNarration;
        private TMP_Text storyPageNumber;
        private Button storyContinue;
        private Button storySkip;
        private InputAction storySpace;
        private Coroutine storyFade;
        private string displayedArt;
        private float storyMeasureWidth;
        private float storyMeasuredScale;

        private readonly struct StorySlice
        {
            public readonly int Scene;
            public readonly int Offset;
            public readonly string Text;

            public StorySlice(int scene, int offset, string text)
            {
                Scene = scene;
                Offset = offset;
                Text = text;
            }
        }

        private void CreateStoryPanel(Transform screen)
        {
            var resource = Resources.Load<TextAsset>($"Story/{chapter}");
            if (resource != null)
                story = JsonUtility.FromJson<ChapterStory>(resource.text);

            storyRoot = AddPanel("Story", screen, Vector2.zero, Vector2.one);
            storyPanel = storyRoot.gameObject;
            storyRoot.GetComponent<Image>().color = RpgUi.Deep;
            storyImage = AddStoryImage(storyRoot);
            storyImage.color = Color.white;

            storyTitlePlate = AddPanel("Story heading", storyRoot, new Vector2(0.045f, 1f), new Vector2(0.045f, 1f));
            storyTitlePlate.pivot = new Vector2(0f, 1f);
            storyTitlePlate.anchoredPosition = new Vector2(0f, -25f);
            var titleBacking = storyTitlePlate.GetComponent<Image>();
            chapterTitleGradient ??= MakeChapterTitleGradient();
            titleBacking.sprite = chapterTitleGradient;
            titleBacking.type = Image.Type.Simple;
            titleBacking.color = new Color32(26, 20, 19, 233);
            titleBacking.raycastTarget = false;
            storyHeading = DockText("Chapter title", storyTitlePlate, 0f, 0f, 1f, 1f, 25f, RpgUi.Gold);
            storyHeading.fontStyle = FontStyles.Bold;
            storyHeading.fontSizeMin = 17;
            storyHeading.rectTransform.offsetMin = new Vector2(16f, 3f);
            storyHeading.rectTransform.offsetMax = new Vector2(-16f, -3f);

            storyDialogue = AddPanel("Story caption", storyRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f));
            storyDialogue.pivot = new Vector2(0.5f, 0f);
            storyDialogue.anchoredPosition = new Vector2(0f, 22f);
            storyDialogue.GetComponent<Image>().color = new Color32(27, 22, 21, 228);
            RpgUi.Frame(storyDialogue, new Color32(175, 138, 89, 188));
            storyDialogueFade = storyDialogue.gameObject.AddComponent<CanvasGroup>();
            storyNarration = DockText("Narration", storyDialogue, 0f, 0f, 1f, 1f, StoryFontSize, RpgUi.Ivory);
            storyNarration.rectTransform.offsetMin = new Vector2(StoryPadding, StoryFooter);
            storyNarration.rectTransform.offsetMax = new Vector2(-StoryPadding, -17f);
            storyNarration.alignment = TextAlignmentOptions.TopLeft;
            storyNarration.enableAutoSizing = false;
            storyNarration.fontSize = StoryFontSize;
            storyNarration.lineSpacing = 5f;
            storyNarration.richText = false;

            storyPageNumber = DockText("Story page number", storyDialogue, 0.43f, 0f, 0.57f, 0f, 13f, RpgUi.Muted);
            storyPageNumber.alignment = TextAlignmentOptions.Midline;
            storyPageNumber.rectTransform.offsetMin = new Vector2(0f, 13f);
            storyPageNumber.rectTransform.offsetMax = new Vector2(0f, 39f);

            storySkip = AddButton("Skip prologue", storyDialogue, 0f, 0f, SkipStory);
            AnchorStoryControl(storySkip, right: false, 124f);
            storyContinue = AddButton("Next scene", storyDialogue, 1f, 1f, AdvanceStory);
            AnchorStoryControl(storyContinue, right: true, 177f);
            RpgUi.StyleButton(storyContinue, primary: true);
            storySpace = new InputAction("Advance cutscene with Space", InputActionType.Button, "<Keyboard>/space");
            storySpace.performed += _ =>
            {
                var selected = EventSystem.current?.currentSelectedGameObject;
                if (!CanAcceptStoryInput())
                    return;
                if (selected == storySkip.gameObject && storySkip.isActiveAndEnabled)
                    SkipStory();
                else if (selected == exitButton.gameObject)
                    OpenExitMenu();
                else if (selected == null || selected == storyContinue.gameObject)
                    AdvanceStory();
            };
            storyPanel.SetActive(false);
        }

        private static Sprite MakeChapterTitleGradient()
        {
            const int width = 48;
            var texture = new Texture2D(width, 4, TextureFormat.RGBA32, false)
            {
                name = "Chapter title gradient",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            for (int x = 0; x < width; x++)
            {
                float fade = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.69f, 1f, x / (width - 1f)));
                for (int y = 0; y < 4; y++)
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Lerp(0.89f, 0.21f, fade)));
            }
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0f, 0f, width, 4f), Vector2.one * 0.5f);
        }

        private static void AnchorStoryControl(Button button, bool right, float width)
        {
            var rect = (RectTransform)button.transform;
            float edge = right ? 1f : 0f;
            rect.anchorMin = rect.anchorMax = new Vector2(edge, 0f);
            rect.pivot = new Vector2(edge, 0f);
            rect.anchoredPosition = new Vector2(right ? -StoryPadding : StoryPadding, 13f);
            rect.sizeDelta = new Vector2(width, 31f);
        }

        private void RefreshStoryLayout(bool force = false)
        {
            float panelWidth = Mathf.Min(880f, storyRoot.rect.width * 0.86f);
            float textWidth = Mathf.Max(100f, panelWidth - 2 * StoryPadding);
            float scale = storyTextScale;
            if (!force && Mathf.Abs(storyMeasureWidth - textWidth) < 1f &&
                Mathf.Approximately(storyMeasuredScale, scale))
                return;

            StorySlice current = compiledStory.Count > 0 ? compiledStory[storyIndex] : default;
            storyMeasureWidth = textWidth;
            storyMeasuredScale = scale;
            storyNarration.fontSize = StoryFontSize * scale;
            storyHeading.fontSizeMax = 25f * scale;
            float lineBudget = storyNarration.GetPreferredValues("Mg\nMg\nMg", textWidth, 0f).y + 1f;
            compiledStory.Clear();
            for (int i = 0; i < storyPages.Length; i++)
                PaginateStoryScene(i, storyPages[i].narration ?? "", lineBudget);

            storyIndex = 0;
            for (int i = 0; i < compiledStory.Count; i++)
            {
                var candidate = compiledStory[i];
                if (candidate.Scene == current.Scene && candidate.Offset <= current.Offset)
                    storyIndex = i;
            }
            storyDialogue.sizeDelta = new Vector2(panelWidth, storyDialogue.sizeDelta.y);
            ShowStoryPage();
        }

        private void PaginateStoryScene(int scene, string text, float lineBudget)
        {
            var words = Regex.Matches(text, @"\S+");
            if (words.Count == 0)
            {
                compiledStory.Add(new StorySlice(scene, 0, ""));
                return;
            }

            for (int first = 0; first < words.Count;)
            {
                int offset = words[first].Index;
                int end = first;
                int sentenceEnd = -1;
                for (int i = first; i < words.Count; i++)
                {
                    int length = words[i].Index + words[i].Length - offset;
                    if (NarrationHeight(text.Substring(offset, length)) > lineBudget && i > first)
                        break;
                    end = i;
                    string word = words[i].Value.TrimEnd('"', '\u201d', '\u2019');
                    if (word.EndsWith(".") || word.EndsWith("!") || word.EndsWith("?"))
                        sentenceEnd = i;
                }
                if (end + 1 < words.Count && sentenceEnd >= first && sentenceEnd - first >= (end - first) * 0.60f)
                    end = sentenceEnd;
                int pageEnd = words[end].Index + words[end].Length;
                compiledStory.Add(new StorySlice(scene, offset, text.Substring(offset, pageEnd - offset)));
                first = end + 1;
            }
        }

        private float NarrationHeight(string text) => storyNarration.GetPreferredValues(text, storyMeasureWidth, 0f).y;

        private void ShowStoryPage()
        {
            var slice = compiledStory[storyIndex];
            var page = storyPages[slice.Scene];
            storyHeading.text = page.heading;
            float titleWidth = storyHeading.GetPreferredValues(page.heading).x + 32f;
            storyTitlePlate.sizeDelta = new Vector2(Mathf.Min(titleWidth, storyRoot.rect.width * 0.68f),
                Mathf.Max(42f, storyHeading.fontSizeMax + 14f));
            if (displayedArt != page.scene)
            {
                SetStoryImage(storyImage, Resources.Load<Texture2D>("Story/" + page.scene));
                displayedArt = page.scene;
                if (storyIsEpilogue && chapter == BoardChapter.Wilderness && page.scene == "WildernessNeboFarewell")
                    prototypeAudio.PlayNeboRefrain();
                prototypeAudio?.PlayIntroSceneCue(page.scene);
            }

            storyNarration.text = slice.Text;
            storyDialogue.sizeDelta = new Vector2(storyDialogue.sizeDelta.x,
                Mathf.Max(StoryMinimumHeight, NarrationHeight(slice.Text) + StoryFooter + 22f));
            storyPageNumber.gameObject.SetActive(compiledStory.Count > 1);
            storyPageNumber.text = $"{storyIndex + 1} / {compiledStory.Count}";

            bool final = storyIndex == compiledStory.Count - 1;
            storyContinue.GetComponentInChildren<TMP_Text>(true).text = !final ? "Continue"
                : afterStory != null ? "Continue to the shore"
                : storyIsEpilogue ? (NextChapter.HasValue ? "Visit the Waystation" : chapter == BoardChapter.Joseph ? "Hear from the household" : "View credits")
                : (chapter == BoardChapter.Genesis ? "Enter Genesis" : chapter == BoardChapter.Abraham ? "Begin the search" :
                    chapter == BoardChapter.Jacob ? "Follow the messengers" : chapter == BoardChapter.Joseph ? "Follow the rumors" : chapter == BoardChapter.Moses ? "Leave Egypt" : chapter == BoardChapter.Wilderness ? "Follow the fallen staff" : "Enter the Valley");
        }

        private void FadeStoryPanel()
        {
            StopStoryFade();
            if (!reduceStoryMotion)
                storyFade = StartCoroutine(StoryPanelFade());
        }

        private IEnumerator StoryPanelFade()
        {
            const float duration = 0.14f;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                storyDialogueFade.alpha = Mathf.Lerp(0.79f, 1f, Mathf.SmoothStep(0f, 1f, elapsed / duration));
                yield return null;
            }
            storyDialogueFade.alpha = 1f;
            storyFade = null;
        }

        private void StopStoryFade()
        {
            if (storyFade != null)
            {
                StopCoroutine(storyFade);
                storyFade = null;
            }
            storyDialogueFade.alpha = 1f;
        }
    }
}
