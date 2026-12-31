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
        private float storyMeasuredScale, storyMeasureHeight;
        private ScrollRect shoreScroll;
        private RawImage shoreHero;
        private TMP_Text shoreText;
        private bool FarShoreDialogue => chapter == BoardChapter.Moses && storyIsEpilogue;
        private const float ScrollGutter = 20f;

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
            InstallStoryControls();
            storySpace = new InputAction("Advance cutscene with Space", InputActionType.Button, "<Keyboard>/space");
            storySpace.performed += _ =>
            {
                var selected = EventSystem.current?.currentSelectedGameObject;
                if (!CanAcceptStoryInput())
                    return;
                if (selected == storySkip.gameObject && storySkip.isActiveAndEnabled)
                    SkipStory();
                else if (selected == storyBack.gameObject) StepBackStory();
                else if (selected == storyPause.gameObject) PauseStory();
                else if (selected == storyScan.gameObject) FastStory();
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
            bool shore = FarShoreDialogue || breadPlaying || ChapterNarrated;
            float panelWidth = shore ? Mathf.Min(1050f, storyRoot.rect.width * .92f)
                : Mathf.Min(880f, storyRoot.rect.width * .86f);
            float textWidth = Mathf.Max(100f, panelWidth - 2 * StoryPadding);
            float scale = storyTextScale * (shore ? layout.size switch { 1 => 1.2f, 2 => 1.4f, _ => 1f } : 1f);
            if (shore && shoreScroll && shoreScroll.vertical && !MenuIsOpen)
            {
                var keyboard = Keyboard.current;
                var pad = Gamepad.current;
                bool down = keyboard?.downArrowKey.isPressed == true || pad?.dpad.down.isPressed == true;
                bool up = keyboard?.upArrowKey.isPressed == true || pad?.dpad.up.isPressed == true;
                if (down != up)
                {
                    float travel = Mathf.Max(1f, shoreText.rectTransform.rect.height - shoreScroll.viewport.rect.height);
                    shoreScroll.verticalNormalizedPosition = Mathf.Clamp01(shoreScroll.verticalNormalizedPosition
                        + (up ? 1f : -1f) * 230f * Time.unscaledDeltaTime / travel);
                }
            }
            if (!force && Mathf.Abs(storyMeasureWidth - textWidth) < 1f &&
                Mathf.Approximately(storyMeasuredScale, scale) && Mathf.Abs(storyRoot.rect.height - storyMeasureHeight) < 1f)
                return;

            StorySlice current = compiledStory.Count > 0 ? compiledStory[storyIndex] : default;
            storyMeasureWidth = textWidth;
            storyMeasuredScale = scale;
            storyMeasureHeight = storyRoot.rect.height;
            storyNarration.fontSize = StoryFontSize * scale;
            storyHeading.fontSizeMax = 25f * scale;
            float lineBudget = storyNarration.GetPreferredValues("Mg\nMg\nMg", textWidth, 0f).y + 1f;
            compiledStory.Clear();
            for (int i = 0; i < storyPages.Length; i++)
            {
                string narration = storyPages[i].narration ?? "";
                if (shore) compiledStory.Add(new StorySlice(i, 0, narration.Replace("\n\n", "\n")));
                else PaginateStoryScene(i, narration, lineBudget);
            }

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
            storyHeading.text = breadPlaying ? page.heading + "  ·  " + page.speaker : page.heading;
            float titleWidth = storyHeading.GetPreferredValues(storyHeading.text).x + 32f;
            storyTitlePlate.sizeDelta = new Vector2(Mathf.Min(titleWidth, storyRoot.rect.width * 0.68f),
                Mathf.Max(42f, storyHeading.fontSizeMax + 14f));
            if (displayedArt != page.scene)
            {
                if(page.scene!=null&&page.scene.StartsWith("WatchShot")&&int.TryParse(page.scene.Substring(9),out int panelIndex)){
                    SetStoryImage(storyImage,Resources.Load<Texture2D>("Story/WatchSequence"+(1+panelIndex/4)));
                    storyImage.uvRect=WatchAssets.Cell(panelIndex);
                }else{
                    storyImage.uvRect=new Rect(0,0,1,1);
                    SetStoryImage(storyImage, Resources.Load<Texture2D>(page.scene == "Threshold" ? "Threshold/Prologue" : "Story/" + page.scene));
                }
                displayedArt = page.scene;
                if (storyIsEpilogue && chapter == BoardChapter.Wilderness && page.scene == "WildernessNeboFarewell")
                    prototypeAudio.PlayNeboRefrain();
                prototypeAudio?.PlayIntroSceneCue(page.scene);
            }

            if (breadPlaying) PlayBreadPassage(slice.Scene, page.scene);
            if (FarShoreDialogue || breadPlaying || ChapterNarrated)
                ShowFarShorePassage(slice.Text, page.scene);
            else
            {
                if (shoreScroll) shoreScroll.transform.parent.gameObject.SetActive(false);
                if (shoreHero) shoreHero.gameObject.SetActive(false);
                storyNarration.gameObject.SetActive(true);
                storyNarration.text = slice.Text;
                storyDialogue.sizeDelta = new Vector2(storyDialogue.sizeDelta.x,
                    Mathf.Max(StoryMinimumHeight, NarrationHeight(slice.Text) + StoryFooter + 22f));
            }
            PaintChapterStory(slice.Scene);
            storyPageNumber.gameObject.SetActive(compiledStory.Count > 1);
            storyPageNumber.text = $"{storyIndex + 1} / {compiledStory.Count}";

            bool final = storyIndex == compiledStory.Count - 1;
            storyContinue.GetComponentInChildren<TMP_Text>(true).text = !final ? "Continue"
                : campaignPrelude ? "Enter Genesis"
                : breadPlaying ? "Continue to Eden briefing"
                : afterStory != null && chapter == BoardChapter.Genesis && page.scene != "FirstGarden" ? "Continue to your story"
                : afterStory != null && chapter == BoardChapter.Moses ? "Continue to the shore"
                : storyIsEpilogue ? (NextChapter.HasValue ? "Return to the church" : chapter == BoardChapter.Joseph ? "Hear from the household" : "View credits")
                : (chapter == BoardChapter.Genesis ? "Enter Genesis" : chapter == BoardChapter.Abraham ? "Begin the search" :
                    chapter == BoardChapter.Jacob ? "Follow the messengers" : chapter == BoardChapter.Joseph ? "Follow the rumors" : chapter == BoardChapter.Moses ? "Leave Egypt" : chapter == BoardChapter.Wilderness ? "Follow the fallen staff" : "Enter the Valley");
            SyncStoryControls();
        }

        private void ShowFarShorePassage(string text, string shot)
        {
            if (!shoreScroll)
            {
                var body = AddPanel("Far shore reading area", storyDialogue, Vector2.zero, Vector2.one);
                body.GetComponent<Image>().enabled = false;
                body.offsetMin = new Vector2(StoryPadding, StoryFooter);
                body.offsetMax = new Vector2(-StoryPadding, -17f);
                var view = AddPanel("Passage viewport", body, Vector2.zero, Vector2.one);
                view.GetComponent<Image>().color = Color.clear;
                view.gameObject.AddComponent<RectMask2D>();
                shoreScroll = view.gameObject.AddComponent<ScrollRect>();
                shoreScroll.viewport = view;
                shoreScroll.horizontal = false;
                shoreScroll.movementType = ScrollRect.MovementType.Clamped;
                shoreScroll.scrollSensitivity = 36f;
                shoreText = Instantiate(storyNarration, view);
                shoreText.rectTransform.anchorMin = Vector2.up;
                shoreText.rectTransform.anchorMax = Vector2.one;
                shoreText.rectTransform.pivot = Vector2.up;
                shoreText.rectTransform.offsetMin = shoreText.rectTransform.offsetMax = Vector2.zero;
                shoreScroll.content = shoreText.rectTransform;
                var track = AddPanel("Passage scrollbar", body, Vector2.right, Vector2.one);
                track.offsetMin = new Vector2(-14, 0);
                var handle = AddPanel("Thumb", track, Vector2.zero, Vector2.one);
                handle.GetComponent<Image>().color = RpgUi.Gold;
                var bar = track.gameObject.AddComponent<Scrollbar>();
                bar.handleRect = handle;
                bar.targetGraphic = handle.GetComponent<Image>();
                bar.direction = Scrollbar.Direction.BottomToTop;
                bar.navigation = new Navigation { mode = Navigation.Mode.None };
                shoreScroll.verticalScrollbar = bar;

                var portrait = new GameObject("Hero at the far shore", typeof(RectTransform), typeof(RawImage));
                shoreHero = portrait.GetComponent<RawImage>();
                var rect = shoreHero.rectTransform;
                rect.SetParent(storyRoot, false);
                rect.SetSiblingIndex(storyImage.transform.parent.GetSiblingIndex() + 1);
                rect.anchorMin = rect.anchorMax = new Vector2(.035f, 0f);
                rect.pivot = Vector2.zero;
                shoreHero.color = new Color(.67f,.62f,.65f,1f);
                shoreHero.raycastTarget = false;
            }

            storyNarration.gameObject.SetActive(false);
            shoreScroll.transform.parent.gameObject.SetActive(true);
            shoreText.text = text;
            shoreText.fontSize = storyNarration.fontSize;
            float maxTextHeight = Mathf.Max(60f, storyRoot.rect.height * .41f - StoryFooter - 20f);
            float contentHeight = shoreText.GetPreferredValues(text, storyMeasureWidth, 0f).y + 3f;
            bool overflow = contentHeight > maxTextHeight;
            shoreScroll.viewport.offsetMax = new Vector2(overflow ? -ScrollGutter : 0, 0);
            if (overflow)
                contentHeight = shoreText.GetPreferredValues(text, storyMeasureWidth - ScrollGutter, 0f).y + 3f;
            storyDialogue.sizeDelta = new Vector2(storyDialogue.sizeDelta.x, Mathf.Max(StoryMinimumHeight,
                Mathf.Min(contentHeight, maxTextHeight) + StoryFooter + 20f));
            shoreText.rectTransform.sizeDelta = new Vector2(0,contentHeight);
            shoreScroll.vertical = overflow;
            shoreScroll.verticalScrollbar.gameObject.SetActive(overflow);
            shoreScroll.StopMovement();
            shoreText.rectTransform.anchoredPosition = Vector2.zero;
            shoreScroll.verticalNormalizedPosition = 1f;

            bool reverse = shot == "FarShoreRefusal";
            shoreHero.gameObject.SetActive(reverse);
            if (reverse)
            {
                shoreHero.texture = Resources.Load<Texture2D>("Story/FarShoreHero" + occupation);
                shoreHero.rectTransform.sizeDelta = Vector2.one * Mathf.Min(storyRoot.rect.height * .79f, storyRoot.rect.width * .43f);
            }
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
