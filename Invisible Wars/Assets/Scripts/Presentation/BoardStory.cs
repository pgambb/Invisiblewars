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
            public HeroGear Gear;
            public int FaithBlessing;
            public string[] LeadershipVictories;
            public bool HipInjury;
            public JosephDialogueProgress JosephProgress;
            public AdvancedSkill FirstAdvancedSkill;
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
            if (breadPlaying) EndBreadPlayback();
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
            RestoreBoardRenderers();
            boardPanel.SetActive(true);
            SaveBoardStart();
            EventSystem.current?.SetSelectedGameObject(rollButton.gameObject);
        }

        private void StartWaystation()
        {
            if (battle != null)
            {
                warriorHealth = battle.WarriorHealth;
                warriorFaith = battle.Faith;
                battle = null;
            }
            betweenBoards = true;

            var illustration = Resources.Load<Texture2D>("Story/FutureChurch");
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

        private void TravelToNextChapter()
        {
            string flashback = occupation switch
            {
                HeroOccupation.FutureWarrior => "BreadForTheRoad",
                HeroOccupation.BibleScholar => "TheLongRoadToBeginnings",
                HeroOccupation.Archaeologist => "WhatTheEarthCouldNotKeep",
                HeroOccupation.Minister => "WhenTheShepherdMustLeave",
                HeroOccupation.ProdigalSon => "TheOneHeCameLookingFor",
                _ => null
            };
            if (chapter == BoardChapter.Genesis && flashback != null)
            {
                var asset = Resources.Load<TextAsset>("Story/" + flashback);
                var pages = asset ? JsonUtility.FromJson<ChapterStory>(asset.text)?.epilogue : null;
                if (pages != null && pages.Length > 0)
                {
                    breadPlaying = true;
                    breadLine = -1;
                    StartStory(true, pages, EnterNextChapter);
                    return;
                }
            }
            EnterNextChapter();
        }

        private void EnterNextChapter()
        {
            if (NextChapter is not BoardChapter next)
                return;
            FinishBoardBoon();
            nextChapterEntry = new ChapterEntry
            {
                FirstAdvancedSkill = firstAdvancedSkill,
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
            SceneManager.LoadScene(ChapterScene(next));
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
