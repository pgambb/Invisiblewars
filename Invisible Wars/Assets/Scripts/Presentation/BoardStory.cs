using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        [System.Serializable]
        private sealed class StoryPage
        {
            public string heading;
            public string scene;
            public string narration;
        }

        [System.Serializable]
        private sealed class ChapterStory
        {
            public StoryPage[] prologue;
            public StoryPage[] epilogue;
        }

        [System.Serializable]
        private sealed class RestScripture
        {
            public string reference;
            public string text;
        }

        [System.Serializable]
        private sealed class RestScriptureCollection
        {
            public RestScripture[] passages;
        }

        private sealed class ChapterEntry
        {
            public HeroOccupation Occupation;
            public int Health;
            public int Faith;
            public int Score;
            public TreasureInventory Inventory;
            public HashSet<string> UsedQuestions;
            public string SaveId;
            public string SaveName;
            public int? EncounterSeed;
            public HeroGear Gear;
        }

        private static ChapterEntry nextChapterEntry;
        private ChapterEntry chapterEntry;
        private GameObject occupationBackdrop;
        private Button storyEndingButton;
        private GameObject storyPanel;
        private RawImage storyImage;
        private TMP_Text storyHeading;
        private TMP_Text storyNarration;
        private RectTransform storyWindow;
        private Button storyContinue;
        private Button storyPause;
        private Button storySkip;
        private Coroutine storyScroll;
        private ChapterStory story;
        private StoryPage[] storyPages;
        private int storyIndex;
        private bool storyPaused;
        private bool storyIsEpilogue;

        private void CreateStoryPanel(Transform screen)
        {
            var resource = Resources.Load<TextAsset>($"Story/{chapter}");
            if (resource != null)
                story = JsonUtility.FromJson<ChapterStory>(resource.text);

            var root = AddPanel("Story", screen, Vector2.zero, Vector2.one);
            storyPanel = root.gameObject;
            root.GetComponent<Image>().color = new Color32(14, 19, 29, 255);
            storyImage = AddStoryImage(root);
            storyImage.color = Color.white;
            var heading = AddPanel("Story heading", root, new Vector2(0.04f, 0.84f), new Vector2(0.60f, 0.96f));
            heading.GetComponent<Image>().color = new Color32(12, 19, 30, 225);
            storyHeading = AddText("Chapter title", heading, new Vector2(0.05f, 0.03f), new Vector2(0.96f, 0.97f));
            storyHeading.alignment = TextAlignmentOptions.MidlineLeft;
            storyHeading.fontSizeMax = 36;
            storyHeading.color = new Color32(254, 218, 143, 255);
            storyHeading.fontStyle = FontStyles.Bold;

            var caption = AddPanel("Story caption", root, new Vector2(0.10f, 0.11f), new Vector2(0.90f, 0.40f));
            caption.GetComponent<Image>().color = new Color32(12, 19, 30, 242);
            storyWindow = AddPanel("Scrolling text window", caption, new Vector2(0.05f, 0.09f), new Vector2(0.95f, 0.94f));
            storyWindow.GetComponent<Image>().enabled = false;
            storyWindow.gameObject.AddComponent<RectMask2D>();
            storyNarration = AddText("Narration", storyWindow, Vector2.zero, Vector2.right);
            storyNarration.rectTransform.pivot = new Vector2(0.5f, 1f);
            storyNarration.enableAutoSizing = false;
            storyNarration.fontSize = 26;
            storyNarration.lineSpacing = 9f;
            storyNarration.alignment = TextAlignmentOptions.TopLeft;
            storyPause = AddButton("Pause", root, 0.10f, 0.26f, ToggleStoryPause, 0.025f, 0.095f);
            storySkip = AddButton("Skip prologue", root, 0.54f, 0.70f, FinishStory, 0.025f, 0.095f);
            storyContinue = AddButton("Next scene", root, 0.72f, 0.90f, AdvanceStory, 0.025f, 0.095f);
            storyPanel.SetActive(false);
        }

        private static RawImage AddStoryImage(RectTransform parent)
        {
            var mask = new GameObject("Illustration bounds", typeof(RectTransform), typeof(RectMask2D));
            var rect = (RectTransform)mask.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var image = new GameObject("Story Illustration", typeof(RectTransform), typeof(RawImage),
                typeof(AspectRatioFitter)).GetComponent<RawImage>();
            image.transform.SetParent(rect, false);
            image.GetComponent<AspectRatioFitter>().aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            image.raycastTarget = false;
            image.color = new Color32(112, 135, 165, 255);
            return image;
        }

        private static void SetStoryImage(RawImage image, Texture2D texture)
        {
            image.texture = texture;
            image.enabled = texture != null;
            if (texture != null)
                image.GetComponent<AspectRatioFitter>().aspectRatio = (float)texture.width / texture.height;
        }

        private void StartStory(bool epilogue)
        {
            storyIsEpilogue = epilogue;
            storyPages = epilogue ? story?.epilogue : story?.prologue;
            if (storyPages == null || storyPages.Length == 0)
            {
                FinishStory();
                return;
            }

            storyIndex = 0;
            storyPanel.SetActive(true);
            storySkip.gameObject.SetActive(!epilogue);
            ShowStoryPage();
        }

        private void ShowStoryPage()
        {
            var page = storyPages[storyIndex];
            storyHeading.text = page.heading;
            storyNarration.text = page.narration;
            SetStoryImage(storyImage, Resources.Load<Texture2D>("Story/" + page.scene));
            bool final = storyIndex == storyPages.Length - 1;
            storyContinue.GetComponentInChildren<TMP_Text>().text = !final ? "Next scene"
                : storyIsEpilogue ? (NextChapter.HasValue ? "Visit the waystation" : "View credits")
                : (chapter == BoardChapter.Genesis ? "Enter Genesis" : chapter == BoardChapter.Abraham ? "Begin the search" : "Enter the Valley");
            storyPaused = false;
            storyPause.GetComponentInChildren<TMP_Text>().text = "Pause";
            Canvas.ForceUpdateCanvases();
            storyScroll = StartCoroutine(ScrollStory());
            EventSystem.current?.SetSelectedGameObject(storyContinue.gameObject);
        }

        private IEnumerator ScrollStory()
        {
            var rect = storyNarration.rectTransform;
            float height = storyNarration.GetPreferredValues(storyNarration.text, storyWindow.rect.width, 0f).y + 10f;
            rect.sizeDelta = new Vector2(0f, height);
            float distance = Mathf.Max(storyWindow.rect.height, height + 34f);
            for (float offset = 36f; offset < distance; )
            {
                rect.anchoredPosition = new Vector2(0f, offset);
                yield return null;
                if (!storyPaused && !MenuIsOpen)
                    offset += Time.unscaledDeltaTime * 16f;
            }
            rect.anchoredPosition = new Vector2(0f, distance);
            float linger = 0f;
            while (linger < 7f)
            {
                yield return null;
                if (!storyPaused && !MenuIsOpen)
                    linger += Time.unscaledDeltaTime;
            }
            storyScroll = null;
            if (storyIndex + 1 < storyPages.Length)
                AdvanceStory();
        }

        private void ToggleStoryPause()
        {
            storyPaused = !storyPaused;
            storyPause.GetComponentInChildren<TMP_Text>().text = storyPaused ? "Resume" : "Pause";
        }

        private void AdvanceStory()
        {
            StopStoryScroll();
            if (++storyIndex >= storyPages.Length)
                FinishStory();
            else
                ShowStoryPage();
        }

        private void StopStoryScroll()
        {
            if (storyScroll != null)
            {
                StopCoroutine(storyScroll);
                storyScroll = null;
            }
        }

        private void FinishStory()
        {
            StopStoryScroll();
            storyPanel.SetActive(false);
            if (storyIsEpilogue)
            {
                if (NextChapter.HasValue)
                    StartWaystation();
                else
                    ShowCredits();
                return;
            }
            RestoreBoardRenderers();
            boardPanel.SetActive(true);
            SaveBoardStart();
            EventSystem.current?.SetSelectedGameObject(rollButton.gameObject);
        }

        private void StartWaystation()
        {
            warriorHealth = battle.WarriorHealth;
            warriorFaith = battle.Faith;
            battle = null;
            betweenBoards = true;

            var illustration = Resources.Load<Texture2D>("Encounters/FutureWaystation");
            if (illustration != null)
                SetStoryImage(innBackdrop.GetComponent<RawImage>(), illustration);

            bool wounded = warriorHealth < HeroMaxHealth;
            OpenRestStop(wounded && HasRestQuestions(itemQuestionDeck));
        }

        private string PickRestScripture()
        {
            if (restScriptures == null || restScriptures.Length == 0)
                return "Take heart on the road ahead.";

            bool excludePrevious = lastRestScripture >= 0 && restScriptures.Length > 1;
            int next = Random.Range(0, restScriptures.Length - (excludePrevious ? 1 : 0));
            if (excludePrevious && next >= lastRestScripture)
                next++;
            lastRestScripture = next;
            var verse = restScriptures[next];
            return $"“{verse.text}”\n{verse.reference} (KJV)";
        }

        private BoardChapter? NextChapter => chapter switch
        {
            BoardChapter.Genesis => BoardChapter.Noah,
            BoardChapter.Noah => BoardChapter.Abraham,
            _ => null
        };

        private string NextChapterLabel => chapter == BoardChapter.Genesis ? "Travel to Noah’s Valley" : "Travel to Abraham’s camp";

        private void TravelToNextChapter()
        {
            if (NextChapter is not BoardChapter next)
                return;
            nextChapterEntry = new ChapterEntry
            {
                Occupation = occupation,
                Health = warriorHealth,
                Faith = warriorFaith,
                Score = run.Score,
                Inventory = treasures.Copy(),
                UsedQuestions = new HashSet<string>(usedQuestions, System.StringComparer.Ordinal),
                SaveId = saveId,
                SaveName = saveName,
                Gear = gear
            };
            SceneManager.LoadScene(ChapterScene(next));
        }

        private void ShowChapterEpilogue()
        {
            if (battle?.Turn != BattleTurn.Victory || !battle.IsBoss)
                return;
            battlePanel.SetActive(false);
            battleVitals.transform.parent.gameObject.SetActive(false);
            battleStage.Hide();
            prototypeAudio.SetCombat(false);
            StartStory(epilogue: true);
        }
    }
}
