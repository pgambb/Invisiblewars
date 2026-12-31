using System.Collections.Generic;
using System.Linq;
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
            public string speaker;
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
            public PrayerProgress Prayer;
            public int Health;
            public int Faith;
            public int Score;
            public LootProgress LootProgress;
            public TreasureInventory Inventory;
            public HashSet<string> UsedQuestions;
            public QuestionHistoryRecord[] QuestionHistory;
            public string SaveId;
            public string SaveName;
            public int? EncounterSeed;
            public bool IdolPlaytest;
            public HeroGear Gear;
            public int FaithBlessing;
            public string[] LeadershipVictories;
            public bool HipInjury;
            public JosephDialogueProgress JosephProgress;
            public AdvancedSkill FirstAdvancedSkill;
            public AngelCheckpoint Angels;
            public SpiritGift SpiritGift;
        }

        private static ChapterEntry nextChapterEntry;
        private ChapterEntry chapterEntry;
        private GameObject occupationBackdrop;
        private Button storyEndingButton;
        private GameObject storyPanel;
        private ChapterStory story;
        private StoryPage[] storyPages;
        private int storyIndex;
        private bool storyIsEpilogue;
        private bool storyRunning;
        private int storyInputBlockedFrame = -1;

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

        private System.Action afterStory;

        private void StartStory(bool epilogue, StoryPage[] pages = null, System.Action finished = null)
        {
            CloseChapterComic();
            storyIsEpilogue = epilogue;
            if (chapter == BoardChapter.Wilderness && epilogue) prototypeAudio.SetNeboFarewell(true);
            afterStory = finished;
            storyPages = pages ?? (epilogue ? story?.epilogue : story?.prologue);
            storyRunning = true;
            if (storyPages == null || storyPages.Length == 0)
            {
                FinishStory();
                return;
            }

            storyIndex = 0;
            PrepareChapterNarration();
            compiledStory.Clear();
            displayedArt = null;
            prototypeAudio?.SetIntroStory(chapter == BoardChapter.Genesis && !epilogue);
            storyPanel.SetActive(true);
            storySkip.gameObject.SetActive(!epilogue || breadPlaying);
            storySpace.Enable();
            BlockStoryInputForFrame();
            Canvas.ForceUpdateCanvases();
            RefreshStoryLayout(force: true);
            FadeStoryPanel();
            EventSystem.current?.SetSelectedGameObject(storyContinue.gameObject);
        }

        private bool CanAcceptStoryInput() =>
            storyRunning && !breadTransition && !MenuIsOpen && Time.frameCount != storyInputBlockedFrame;

        private void BlockStoryInputForFrame()
        {
            if (storyRunning)
                storyInputBlockedFrame = Time.frameCount;
        }

        private void AdvanceStory()
        {
            if (!CanAcceptStoryInput())
                return;
            BlockStoryInputForFrame();
            scanningStory = false;
            if (breadPlaying && BeginBreadTransition()) return;
            if (++storyIndex >= compiledStory.Count)
                FinishStory();
            else
            {
                ShowStoryPage();
                FadeStoryPanel();
            }
        }

        private void SkipStory()
        {
            if ((!storyIsEpilogue || breadPlaying) && CanAcceptStoryInput())
                FinishStory();
        }

        private void FinishStory()
        {
            if (!storyRunning)
                return;
            storyRunning = false;
            scanningStory = storyPaused = false;
            prototypeAudio?.HoldStoryAudio(false);
            if (breadPlaying) EndBreadPlayback();
            CloseChapterComic();
            if(chapter==BoardChapter.Wilderness && storyIsEpilogue)prototypeAudio.SetNeboFarewell(false);
            prototypeAudio?.SetIntroStory(false);
            storySpace.Disable();
            StopStoryFade();
            storyPanel.SetActive(false);
            if (afterStory != null)
            {
                var done = afterStory;
                afterStory = null;
                done();
                return;
            }
            if (storyIsEpilogue)
            {
                if (chapter == BoardChapter.Joseph)
                    FinishJosephRevelation();
                else if (chapter == BoardChapter.Moses)
                    StartCoroutine(FinishExodusStory());
                else if (NextChapter.HasValue)
                    StartWaystation();
                else
                    ShowCredits();
                return;
            }
            BeginStoryBoard();
        }

        private void StartWaystation()
        {
            if (betweenBoards || !NextChapter.HasValue) return;
            if (battle != null)
            {
                warriorHealth = battle.WarriorHealth;
                warriorFaith = battle.Faith;
                battle = null;
            }
            betweenBoards = true;
            visitingSanctuary = false;
            waystationRestUsed = false;
            waystationPrayerFaith = Mathf.Clamp(BoardMaxFaith - warriorFaith, 0, 4);
            warriorFaith += waystationPrayerFaith;
            run.RemoveWorldFear(waystationPrayerFaith);

            var illustration = Resources.Load<Texture2D>("Story/FutureChurch");
            if (illustration != null)
                SetStoryImage(innBackdrop.GetComponent<RawImage>(), illustration);

            boardPanel.SetActive(false);
            innBackdrop.SetActive(true);
            RefreshSanctuary();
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
            BoardChapter.Abraham => BoardChapter.Jacob,
            BoardChapter.Jacob => BoardChapter.Joseph,
            BoardChapter.Moses => BoardChapter.Wilderness,
            BoardChapter.Joseph => BoardChapter.Moses,
            _ => null
        };

        private string NextChapterLabel => chapter switch
        {
            BoardChapter.Genesis => "Travel to Noah’s Valley",
            BoardChapter.Noah => "Travel to Abram’s camp",
            BoardChapter.Jacob => "Travel to the road through Canaan",
            BoardChapter.Moses => "Enter the wilderness",
            BoardChapter.Joseph => "Travel to Egypt",
            _ => "Travel to Jacob’s camp"
        };

        private bool chapterLoading;
        private void TravelToNextChapter()
        {
            if (chapterLoading) return;
            chapterLoading = true;
            // Keep the church artwork over the cleared board through scene activation.
            var veil = new GameObject("Chapter travel",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            var canvas=veil.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=32000;
            var scaler=veil.GetComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            var background=AddPanel("Waystation",veil.transform,Vector2.zero,Vector2.one);
            background.GetComponent<Image>().color=RpgUi.Deep;
            var art=GearImage(background,"Church");
            RpgUi.Place(art.rectTransform,0,0,1,1);
            art.texture=innBackdrop.GetComponent<RawImage>().texture;
            art.enabled=art.texture!=null;
            if(art.texture)
            {
                var fit=art.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent;
                fit.aspectRatio=(float)art.texture.width/art.texture.height;
            }
            var band=GearPanel(background,"Journey",0,0,1,.12f,RpgUi.Leather);
            string destination = NextChapter == BoardChapter.Noah ? "Noah’s Valley" :
                NextChapterLabel.Replace("Travel to ", "").Replace("Enter ", "");
            var status = ShopText(band, $"Loading {destination}…", .05f, .3f, .95f, .91f, 32, RpgUi.Gold);
            var track = GearPanel(band, "Loading track", .18f, .17f, .82f, .24f, RpgUi.Deep);
            var progress = GearPanel(track, "Loading progress", 0, 0, 0, 1, RpgUi.Gold);
            DontDestroyOnLoad(veil);
            StartCoroutine(Depart(veil, destination, status, progress));
        }

        private System.Collections.IEnumerator Depart(GameObject veil, string destination, TMP_Text status, RectTransform progress)
        {
            // Render the loading panel before asking Unity to begin scene work.
            yield return null;
            yield return null;
            if (NextChapter is not BoardChapter next)
            {
                Destroy(veil);
                chapterLoading = false;
                RefreshSanctuary();
                yield break;
            }
            FinishBoardBoon();
            LogGenesis("economy-exit", $"silver={campaignLoot.Silver} next={next}");
            nextChapterEntry = new ChapterEntry
            {
                FirstAdvancedSkill = firstAdvancedSkill,
                Angels = AngelCheckpoint.Capture(run.Angels),
                SpiritGift = spiritGift,
                Occupation = occupation,
                Health = warriorHealth,
                Faith = warriorFaith,
                Score = run.Score,
                LootProgress = campaignLoot.Progress,
                Prayer = prayer.NextChapter(),
                Inventory = treasures.Copy(),
                UsedQuestions = new HashSet<string>(usedQuestions, System.StringComparer.Ordinal),
                QuestionHistory = questionHistory.ToArray(),
                SaveId = saveId,
                SaveName = saveName,
                Gear = gear,
                FaithBlessing = faithBlessing,
                LeadershipVictories = leadershipVictories.ToArray(),
                HipInjury = hipInjury
            };
            var loading = SceneManager.LoadSceneAsync(ChapterScene(next));
            loading.allowSceneActivation = false;
            loading.completed += _ => Destroy(veil, .15f);
            while (loading.progress < .9f)
            {
                progress.anchorMax = new Vector2(Mathf.Clamp01(loading.progress / .9f), 1);
                yield return null;
            }
            progress.anchorMax = Vector2.one;
            status.text = $"Preparing {destination}…";
            yield return null;
            loading.allowSceneActivation = true;
        }

        private void ShowChapterEpilogue()
        {
            if (battle?.Turn != BattleTurn.Victory || !battle.IsBoss || bossRewardResolved)
                return;
            if (chapter == BoardChapter.Moses)
            {
                warriorHealth = battle.WarriorHealth;
                warriorFaith = battle.Faith;
                boardPoison |= battle.Poisoned;
                battlePanel.SetActive(false);
                battleVitals.transform.parent.gameObject.SetActive(false);
                CloseBattleView();
                battle = null;
                run.LastCampCleared = true;
                boardActors.ClearLastCamp();
                ResumeBoard("Last Camp is clear. Reach the Red Sea shore.");
                return;
            }
            bossRewardResolved = true;
            LogGenesis("boss-defeated", "");
            if (activeBoonItem == Treasure.BoardManna) FinishBoardBoon();
            battlePanel.SetActive(false);
            battleVitals.transform.parent.gameObject.SetActive(false);
            CloseBattleView();
            ShowClearReward();
        }
    }
}
