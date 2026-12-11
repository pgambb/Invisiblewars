using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController : MonoBehaviour
    {
        [System.Serializable]
        private sealed class EnemyIntro
        {
            public string displayName;
            public int health;
            public string portrait;
            public string taunt;
            public string[] taunts;
            public string[] thanks;
        }

        [SerializeField] private Transform hero;
        [SerializeField] private Transform[] spaces;
        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private BibleQuestionBank questionBank;
        [SerializeField] private BoardChapter chapter;
        private HashSet<string> usedQuestions;

        private BoardRun run;
        private TMP_Text message;
        private TMP_Text boardVitals;
        private Camera boardCamera;
        private Button rollButton;
        private Button upperButton;
        private Button lowerButton;
        private GameObject boardPanel;
        private GameObject questionPanel;
        private TMP_Text questionHeading;
        private TMP_Text questionPrompt;
        private TMP_Text questionResult;
        private TMP_Text questionClock;
        private TMP_Text questionPoints;
        private InputActionMap answerKeys;
        private Button[] answerButtons;
        private Button continueButton;
        private TMP_Text battleVitals;
        private TMP_Text enemyHealthLabel;
        private TMP_Text heroHealthLabel;
        private TMP_Text burningBadge;
        private TMP_Text heroHealthNumber;
        private TMP_Text enemyHealthNumber;
        private RectTransform enemyHealthFill;
        private RectTransform warriorHealthFill;
        private InnStay innStay;
        private GameObject innBackdrop;
        private GameObject innkeeperPortrait;
        private GameObject innPanel;
        private TMP_Text innMessage;
        private TMP_Text innButtonLabel;
        private Button innButton;
        private Button skipWaystationButton;
        private bool betweenBoards;
        private RestScripture[] restScriptures;
        private int lastRestScripture = -1;
        private GameObject enemyIntroPanel;
        private RawImage enemyPortrait;
        private TMP_Text enemyIntroName;
        private TMP_Text enemyTaunt;
        private Button beginBattleButton;
        private GameObject battlePanel;
        private TMP_Text battlePrompt;
        private Button[] difficultyButtons;
        private Image[] interruptGlows;
        private DifficultyLockArt[] difficultyLocks;
        private Button[] swordButtons;
        private Button saveFaithButton;
        private Button battleResetButton;
        private Button continueBoardButton;
        private Button shieldButton;
        private Button takeHitButton;
        private TriviaBattle battle;
        private PrototypeArt prototypeArt;
        private BoardActors boardActors;
        private BattleStage battleStage;
        private PrototypeAudio prototypeAudio;
        private BasicEnemy? battleOpponent;
        private readonly List<Renderer> hiddenBoardRenderers = new List<Renderer>();
        private string battleEnemyName;
        private string[] battleThanksOptions;
        private string battleThanks;
        private string previousVillagerThanks;
        private int warriorHealth;
        private int warriorFaith;
        private BibleQuestion[] questions;
        private QuestionDeck questionDeck;
        private QuestionDeck itemQuestionDeck;
        private BibleQuestion[] itemQuestions;
        private BibleQuestion[] noahReserveQuestions;
        private readonly AnswerChoice[] displayedChoices = new AnswerChoice[TriviaAttempt.ExpandedChoiceCount];
        private int displayedChoiceCount;
        private BibleQuestion activeQuestion;
        private TriviaAttempt trivia;
        private bool moving;
        private HeroOccupation occupation;
        private TreasureInventory treasures;
        private HeroOccupation previewOccupation;
        private Button[] occupationChoices;
        private TMP_Text occupationSummary;
        private TMP_Text occupationSkills;
        private RawImage occupationPortrait;
        private Button pouchButton;
        private GameObject pouchPanel;
        private Button[] treasureButtons;
        private Button pouchBackButton;
        private Button boardPouchButton;
        private Button safePassageButton;
        private GameObject lootPanel;
        private TMP_Text lootMessage;
        private Button[] replaceButtons;
        private Treasure? offeredLoot;
        private System.Action<string> lootContinuation;
        private bool healingScroll;
        private double questionTime;
        private int litTimerDots;

        public void Configure(Transform heroMarker, Transform[] boardSpaces, TMP_FontAsset boardFont,
            BoardChapter boardChapter = BoardChapter.Genesis)
        {
            hero = heroMarker;
            spaces = boardSpaces;
            font = boardFont;
            chapter = boardChapter;
        }

        private void Start()
        {
            boardCamera = Camera.main;
            var bank = questionBank != null ? questionBank : Resources.Load<BibleQuestionBank>(ChapterQuestionBank);
            questions = bank != null ? bank.GetReviewedQuestions() : System.Array.Empty<BibleQuestion>();
            var broaderBank = Resources.Load<BibleQuestionBank>("Bible-wide Item Questions");
            itemQuestions = broaderBank != null ? broaderBank.GetReviewedQuestions() : System.Array.Empty<BibleQuestion>();
            if (chapter == BoardChapter.Genesis)
            {
                var noahBank = Resources.Load<BibleQuestionBank>("Noah Questions");
                if (noahBank != null)
                    itemQuestions = itemQuestions.Concat(noahBank.GetReviewedQuestions()).ToArray();
            }
            else
            {
                if (chapter == BoardChapter.Noah)
                    noahReserveQuestions = itemQuestions.Where(question =>
                        question.Difficulty is QuestionDifficulty.Medium or QuestionDifficulty.Hard).ToArray();
                var genesisBank = Resources.Load<BibleQuestionBank>(BibleQuestionBank.PrototypeResourceName);
                if (genesisBank != null)
                    itemQuestions = itemQuestions.Concat(genesisBank.GetReviewedQuestions()).ToArray();
                if (chapter == BoardChapter.Jacob)
                {
                    noahReserveQuestions = itemQuestions;
                    var previousBank = Resources.Load<BibleQuestionBank>("Abraham Questions");
                    if (previousBank != null)
                        itemQuestions = itemQuestions.Concat(previousBank.GetReviewedQuestions()).ToArray();
                }
                if (chapter is BoardChapter.Abraham or BoardChapter.Jacob)
                    LoadAbrahamReview(genesisBank);
            }
            chapterEntry = nextChapterEntry;
            nextChapterEntry = null;
            bool loaded = resumeCheckpoint;
            resumeCheckpoint = false;
            if (chapterEntry != null)
            {
                occupation = chapterEntry.Occupation;
                saveId = chapterEntry.SaveId;
                saveName = chapterEntry.SaveName;
            }
            encounterSeed = chapterEntry?.EncounterSeed ?? Random.Range(0, int.MaxValue);
            prototypeAudio = gameObject.AddComponent<PrototypeAudio>();
            prototypeAudio.Initialize(chapter);
            CreateControls();
            gameObject.AddComponent<BoardPathTiles>().Initialize(spaces, chapter);
            boardActors = gameObject.AddComponent<BoardActors>();
            boardActors.Initialize(hero, spaces, font, chapter, () => MenuIsOpen);
            boardActors.SetOccupation(occupation);
            ResetBoard();
            if (loaded)
                EventSystem.current?.SetSelectedGameObject(rollButton.gameObject);
            else if (chapter == BoardChapter.Genesis)
                ShowTitle();
            else
            {
                boardPanel.SetActive(false);
                HideBoardRenderers();
                StartStory(epilogue: false);
            }
        }

        private void LateUpdate()
        {
            if (boardCamera != null && boardCamera.orthographic)
                boardCamera.orthographicSize = Mathf.Max(5f, 8.15f / boardCamera.aspect);
            prototypeAudio?.SetBoardMap(!storyRunning && !betweenBoards &&
                (occupationBackdrop == null || !occupationBackdrop.activeSelf) &&
                (innBackdrop == null || !innBackdrop.activeSelf) && !creditsPanel.activeSelf);
            MaintainExitMenuFocus();
            AnimateMapEffect();
            if (storyRunning && storyPanel.activeInHierarchy)
                RefreshStoryLayout();
        }

        private void RollDie()
        {
            if (moving || trivia != null || !run.CanRoll || MenuIsOpen || ItemRollInProgress || !boardPanel.activeInHierarchy || slingTargets != null && slingTargets.gameObject.activeSelf)
                return;

            StartCoroutine(RollThenWalk(Random.Range(1, 7)));
        }

        private IEnumerator RollThenWalk(int result) => RollThenWalkExtended(result, 0);

        private IEnumerator RollThenWalkExtended(int result, int bonus)
        {
            moving = true;
            message.text = "Rolling…";
            UpdateControls();
            yield return CheckBoardFear();
            while (MenuIsOpen) yield return null;
            int first = result;
            int second = 0;
            if (boardEffects.Bane == BoardBane.Slowed && Random.Range(0, 100) < 30)
            {
                second = Random.Range(1, 7);
                result = Mathf.Min(first, second);
            }
            result += bonus;
            hornMoving = bonus > 0;
            if (!run.TryRoll(result, freezeNextPatrols, extended: hornMoving))
            {
                moving = false;
                UpdateControls();
                yield break;
            }
            freezeNextPatrols = false;
            string note = second > 0 ? $"Slowed · dice {first} and {second}. Moving {result}. " : $"Rolled {result}. ";
            yield return prototypeArt.RollDie(first);
            if (second > 0) yield return prototypeArt.RollDie(second);
            yield return boardActors.MovePatrols();
            yield return Walk(note);
        }

        private void ChooseRoute(BoardSpace route)
        {
            if (!moving && run.TryChooseRoute(route))
                StartCoroutine(Walk(string.Empty));
        }

        private void ChooseRouteAt(int index)
        {
            if (run.NeedsRoute)
                ChooseRoute(BoardRun.Exits(run.Position, chapter)[index]);
        }

        private IEnumerator Walk(string rollMessage)
        {
            moving = true;
            message.text = rollMessage + "Moving…";
            UpdateControls();

            while (run.TryStep(out BoardSpace destination, mosesArmed))
            {
                yield return boardActors.MoveHero(spaces[(int)destination].position);
                while (MenuIsOpen) yield return null;
                ShowLocation(destination);
                if (!ApplyBoardStep(destination)) yield break;
                if (chapter is BoardChapter.Abraham or BoardChapter.Jacob)
                    yield return ShowAbrahamClue(destination);
                if (chapter == BoardChapter.Jacob && destination == BoardSpace.JabbokBank && !angelTrialAttempted)
                {
                    moving = false;
                    OfferAngelTrial();
                    yield break;
                }
                var encounter = run.Encounters.At(destination);
                if (encounter != null && mosesArmed)
                {
                    yield return SweepEnemy(encounter);
                    encounter = null;
                }
                if (encounter != null && jawboneArmed)
                {
                    jawboneArmed = false;
                    if (warriorFaith >= 8)
                    {
                        warriorFaith -= 8;
                        jawboneHit = true;
                        run.FinishMovement();
                    }
                }
                bool ambushed = boardEffects.Bane == BoardBane.Fear && encounter != null &&
                    run.RemainingSteps > 0 && Random.Range(0, 100) < 20;
                if (ambushed)
                {
                    run.FinishMovement();
                    prototypeAudio.PlayFearCharge();
                }
                if (hornMoving && encounter != null && run.RemainingSteps > 0 && warriorHealth < HeroMaxHealth)
                {
                    warriorHealth++;
                    PlayItemRecovery(1, 0);
                }
                if (destination == BoardSpace.Boss || (encounter != null && run.RemainingSteps == 0))
                {
                    moving = false;
                    mosesArmed = hornMoving = jawboneArmed = false;
                    StartBattle(encounter);
                    yield break;
                }
            }

            moving = false;
            if (run.RemainingSteps == 0) mosesArmed = hornMoving = jawboneArmed = false;
            if (TryResolveLandmark(rollMessage))
                yield break;
            if (run.NeedsRoute)
            {
                message.text = $"{rollMessage}Choose a route. Moves left: {run.RemainingSteps}.";
            }
            else
            {
                message.text = rollMessage + (run.IsJunction ? "At a fork. Roll again to choose a route." : "Roll the die to continue.");
            }

            UpdateControls();
        }

        private CampaignLoot campaignLoot;
        private bool bossRewardResolved;

        private bool TryResolveLandmark(string arrival)
        {
            if (run.TryResolveDeception())
            {
                StartCoroutine(ResolveDeception());
                return true;
            }
            if (run.Position == BoardSpace.Inn && run.LandedExactly)
            {
                StartInnStay();
                return true;
            }
            if (run.TryClaimCache())
            {
                bool streamCache = run.Position == BoardSpace.StreamCache;
                if (!streamCache)
                    prototypeArt.OpenTreasure();
                ShowVictoryRewards(
                    CampaignLoot.Draw(LootSource.Cache, Random.Range(0, 100), Random.Range(0, 100)),
                    (arrival + (streamCache ? " Searched the stream cache." : " Opened the chest.")).Trim(),
                    CacheUpgradeChance,
                    ResumeBoard);
                return true;
            }
            return false;
        }

        private void ResetBoard()
        {
            if (moving || ItemRollInProgress || trivia != null || innStay != null || (battle != null && !battle.IsFinished && !NeedsQuestions))
                return;
            StopItemRecovery();

            battle = null;
            if (battlePanel != null)
            {
                battlePanel.SetActive(false);
                battleVitals.transform.parent.gameObject.SetActive(false);
                CloseBattleView();
            }

            boardPanel.SetActive(true);
            run = new BoardRun(encounterSeed, chapter, chapterEntry?.Score ?? 0);
            campaignLoot = new CampaignLoot(occupation, chapterEntry?.LootProgress ?? default);
            bossRewardResolved = false;
            ResetBoardEffects();
            merchantStock = null;
            usedQuestions = new HashSet<string>(System.StringComparer.Ordinal);
            if (chapterEntry != null)
                usedQuestions.UnionWith(chapterEntry.UsedQuestions);
            questionDeck = new QuestionDeck(questions, new System.Random(Random.Range(0, int.MaxValue)), usedQuestions,
                noahReserveQuestions);
            ResetAbrahamReview();
            itemQuestionDeck = new QuestionDeck(System.Linq.Enumerable.Concat(questions, itemQuestions),
                new System.Random(Random.Range(0, int.MaxValue)), usedQuestions);
            treasures = chapterEntry?.Inventory.Copy() ?? new TreasureInventory();
            gear = chapterEntry?.Gear ?? default;
            locationLabel.text = string.Empty;
            ShowLocation(BoardSpace.Start);
            faithBlessing = chapterEntry?.FaithBlessing ?? 0;
            hipInjury = chapterEntry?.HipInjury ?? false;
            pendingTrialHealth = 0;
            angelTrialAttempted = false;
            warriorHealth = chapterEntry?.Health ?? HeroMaxHealth;
            warriorFaith = chapterEntry?.Faith ?? 0;
            prototypeArt.ResetBoard();
            hero.position = spaces[(int)BoardSpace.Start].position;
            boardActors.Reset(run.Encounters);
            message.text = "Roll the die to begin.";
            UpdateControls();
        }

        private void UpdateControls()
        {
            UpdateBoardDock();
            if (boardPouchButton != null)
                boardPouchButton.gameObject.SetActive(!moving && run.CanRoll);
            rollButton.gameObject.SetActive(!run.NeedsRoute);
            rollButton.interactable = !moving && run.CanRoll;
            upperButton.gameObject.SetActive(!moving && run.NeedsRoute);
            lowerButton.gameObject.SetActive(!moving && run.NeedsRoute);
            if (run.NeedsRoute && chapter == BoardChapter.Noah)
            {
                bool atStream = run.Position == BoardSpace.BrokenCrossing;
                upperButton.GetComponentInChildren<TMP_Text>(true).text = atStream ? "Follow the bank" : "Stream Path · Longer";
                lowerButton.GetComponentInChildren<TMP_Text>(true).text = atStream ? "Check the cache" : "Pitch Store · Dangerous";
            }
            UpdateAbrahamControls();
            UpdateFieldActions();
            if (run.NeedsRoute && chapter == BoardChapter.Jacob)
            {
                upperButton.GetComponentInChildren<TMP_Text>(true).text = "Riverside Pasture";
                lowerButton.GetComponentInChildren<TMP_Text>(true).text = "Guarded Ravine";
            }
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
            var canvas = screen.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = screen.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 1f;

            CreateBoardDock(screen.transform);
            var rect = (RectTransform)boardPanel.transform;
            if (chapter == BoardChapter.Genesis)
                CreateOccupationPanel(screen.transform);
            CreateStoryPanel(screen.transform);
            CreateCredits(screen.transform);
            CreateCampaignControls(screen.transform, rect);

            if (questions.Length > 0)
            {
                CreateQuestionPanel(screen.transform);
                CreateBattlePanel(screen.transform);
                CreatePouch(screen.transform);
                CreateLootPanel(screen.transform);
                CreateRewardPanel(screen.transform);
                CreateClearPanel(screen.transform);
                CreateBoardEffects(screen.transform);
                CreateFieldActions(screen.transform, rect);
                boardPouchButton = AddButton("Pouch", rect, 0.532f, 0.628f, ShowPouch, DockButtonBottom, DockButtonTop);
                RpgUi.Icon(boardPouchButton, "pouch");
                CreateEnemyIntro(screen.transform);
                CreateInnPanel(screen.transform);
                if (chapter == BoardChapter.Jacob)
                    CreateAngelOffer(screen.transform);
                battleStage = gameObject.AddComponent<BattleStage>();
                battleStage.Initialize(screen.transform, prototypeAudio, () => MenuIsOpen);
            }

            prototypeArt = gameObject.AddComponent<PrototypeArt>();
            prototypeArt.Initialize(spaces[(int)BoardSpace.Treasure], spaces[(int)BoardSpace.Inn], prototypeAudio, () => MenuIsOpen);
            CreateItemPresentation(screen.transform);
            CreateExitMenu((RectTransform)screen.transform);
        }

        private void CreateOccupationPanel(Transform screen)
        {
            var cover = AddPanel("Title Background", screen, Vector2.zero, Vector2.one);
            occupationBackdrop = cover.gameObject;
            SetStoryImage(AddStoryImage(cover), Resources.Load<Texture2D>("Story/Threshold"));
            var title = AddText("Game Title", cover, new Vector2(0.13f, 0.79f), new Vector2(0.87f, 0.98f));
            title.text = "INVISIBLE WARS";
            title.fontStyle = FontStyles.Bold;
            title.fontSizeMax = 60f;
            title.color = new Color32(254, 218, 143, 255);
            var panel = AddPanel("Hero Classes", cover, new Vector2(0.11f, 0.07f), new Vector2(0.89f, 0.80f));
            AddText("Choose Class", panel, new Vector2(0.05f, 0.85f), new Vector2(0.34f, 0.97f)).text = "Choose your class";
            occupationChoices = new Button[System.Enum.GetValues(typeof(HeroOccupation)).Length];
            foreach (HeroOccupation heroClass in System.Enum.GetValues(typeof(HeroOccupation)))
            {
                float top = 0.82f - (int)heroClass * 0.15f;
                occupationChoices[(int)heroClass] = AddButton(HeroOccupations.Name(heroClass), panel,
                    0.05f, 0.34f, () => PreviewOccupation(heroClass), top - 0.12f, top);
            }
            var details = AddPanel("Class details", panel, new Vector2(0.38f, 0.20f), new Vector2(0.95f, 0.95f));
            details.GetComponent<Image>().color = RpgUi.Deep;
            RpgUi.Frame(details, new Color32(166, 122, 72, 155));
            occupationSummary = AddText("Class summary", details, new Vector2(0.05f, 0.81f), new Vector2(0.75f, 0.98f));
            occupationSummary.alignment = TextAlignmentOptions.MidlineLeft;
            occupationSkills = AddText("Class skills", details, new Vector2(0.05f, 0.07f), new Vector2(0.66f, 0.77f));
            occupationSkills.alignment = TextAlignmentOptions.TopLeft;
            occupationSkills.fontSizeMax = 21;
            var portraitFrame = new GameObject("Class sprite frame", typeof(RectTransform)).GetComponent<RectTransform>();
            portraitFrame.SetParent(details, false);
            portraitFrame.anchorMin = new Vector2(0.67f, 0.16f);
            portraitFrame.anchorMax = new Vector2(0.99f, 0.95f);
            portraitFrame.offsetMin = portraitFrame.offsetMax = Vector2.zero;
            occupationPortrait = new GameObject("Class sprite", typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter))
                .GetComponent<RawImage>();
            occupationPortrait.transform.SetParent(portraitFrame, false);
            occupationPortrait.GetComponent<AspectRatioFitter>().aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            occupationPortrait.raycastTarget = false;
            AddButton("Begin story", panel, 0.60f, 0.95f, () => SelectOccupation(previewOccupation), 0.04f, 0.15f);
            CreateSaveControls(panel, cover);
            occupationBackdrop.SetActive(false);
        }

        private void PreviewOccupation(HeroOccupation heroClass)
        {
            previewOccupation = heroClass;
            occupationSummary.text = $"<b>{HeroOccupations.Name(heroClass)}</b>\n{HeroOccupations.MaxHealth(heroClass)} starting HP";
            string portraitName = heroClass == HeroOccupation.FutureWarrior
                ? "FutureWarriorPortrait" : PrototypeArt.HeroPrefix(heroClass).Substring("Board".Length) + "Portrait";
            occupationPortrait.texture = Resources.Load<Texture2D>("PrototypeArt/" + portraitName);
            var skills = new System.Text.StringBuilder();
            for (int slot = 1; slot <= HeroOccupations.ActionCount(heroClass); slot++)
            {
                var ability = HeroOccupations.Action(heroClass, slot);
                skills.AppendLine($"<b>{ability.Name}</b> · {ability.Cost} Faith");
                skills.AppendLine(ability.Description + "\n");
                if (heroClass == HeroOccupation.Minister && slot == 1)
                {
                    var upgradedPrayer = HeroOccupations.Action(heroClass, slot, 3);
                    skills.AppendLine($"Level 3: {upgradedPrayer.Cost} Faith \u00b7 {upgradedPrayer.Description}\n");
                }
            }
            var defense = HeroOccupations.Defense(heroClass);
            string growth = heroClass switch
            {
                HeroOccupation.FutureWarrior => "\nLv 2: Double Strike (8 Faith).\nLv 3: Sword +3; shield leaves one-third damage.",
                HeroOccupation.BibleScholar => "\nLv 2: Steady Mind blocks 2 HP (3 Faith).\nLv 4: Rebuke +3; Call Fire Down (8 Faith).",
                HeroOccupation.Archaeologist => "\nLv 4: Upgrade Fieldcraft to block 3 HP (6 more Faith).",
                _ => "\nActivate in advance. Reserves 4 maximum Faith until used."
            };
            string defenseType = heroClass is HeroOccupation.Archaeologist or HeroOccupation.Minister ? "Sustained" : "Reaction";
            skills.Append($"<b>{defense.Name}</b> · {defense.Cost} Faith \u00b7 {defenseType}\n{defense.Description}{growth}");
            var master = HeroOccupations.MasterAbility(heroClass);
            skills.Append($"\n\n<b>Level 3 · {master.Name}</b> · {master.Cost} Faith\n{master.Description}");
            occupationSkills.text = skills.ToString();

            for (int i = 0; i < occupationChoices.Length; i++)
                occupationChoices[i].GetComponent<Image>().color = i == (int)heroClass
                    ? new Color32(97, 69, 43, 255) : new Color32(65, 51, 40, 255);
        }

        private void ShowTitle()
        {
            occupationBackdrop.SetActive(true);
            boardPanel.SetActive(false);
            HideBoardRenderers();
            previewOccupation = occupation;
            ShowTitleMenu();
        }

        private void SelectOccupation(HeroOccupation heroClass)
        {
            if (!occupationBackdrop.activeSelf || !classMenu.activeSelf || saveId == null)
                return;
            occupation = heroClass;
            warriorHealth = HeroOccupations.MaxHealth(occupation);
            boardActors.SetOccupation(occupation);
            message.text = "Roll the die to begin.";
            occupationBackdrop.SetActive(false);
            UpdateControls();
            StartStory(epilogue: false);
        }

        private void CreateQuestionPanel(Transform screen)
        {
            var rect = AddPanel("Question Panel", screen, new Vector2(0.19f, 0.15f), new Vector2(0.81f, 0.87f));
            rect.GetComponent<Image>().color = Color.clear;
            rect.GetComponent<Image>().raycastTarget = false;
            questionPlate = AddPanel("Question backing", rect, Vector2.zero, Vector2.one);
            questionPlate.GetComponent<Image>().color = RpgUi.Deep;
            RpgUi.Frame(questionPlate, RpgUi.Gold);
            questionPanel = rect.gameObject;

            questionHeading = AddText("Question Difficulty", rect, new Vector2(0.05f, 0.89f), new Vector2(0.67f, 0.98f));
            questionHeading.fontSizeMax = 17f;
            questionHeading.alignment = TextAlignmentOptions.MidlineLeft;
            var pointsPanel = AddPanel("Points Panel", rect, new Vector2(0.685f, 0.895f), new Vector2(0.813f, 0.97f));
            pointsPanel.GetComponent<Image>().color = new Color32(55, 45, 34, 255);
            questionPoints = AddText("Potential Points", pointsPanel, Vector2.zero, Vector2.one);
            questionPoints.color = RpgUi.Gold;
            questionPoints.fontSizeMax = 15f;

            questionPrompt = AddText("Question Prompt", rect, new Vector2(0.05f, 0.685f), new Vector2(0.95f, 0.845f));
            questionPrompt.alignment = TextAlignmentOptions.MidlineLeft;
            questionPrompt.fontSizeMax = 26f;
            questionPrompt.fontStyle = FontStyles.Bold;

            answerButtons = new Button[TriviaAttempt.ExpandedChoiceCount];
            answerKeys = new InputActionMap("Trivia Answers");
            for (int i = 0; i < answerButtons.Length; i++)
            {
                int choiceIndex = i;
                float left = i % 2 == 0 ? 0.05f : 0.49f;
                float bottom = 0.546f - i / 2 * 0.136f;
                var button = AddButton($"Answer {i + 1}", rect, left, left + 0.42f,
                    () => SubmitAnswer(choiceIndex), bottom, bottom + 0.119f);
                button.GetComponent<Image>().color = new Color32(62, 49, 40, 255);
                var label = button.GetComponentInChildren<TMP_Text>();
                label.alignment = TextAlignmentOptions.MidlineLeft;
                label.rectTransform.anchorMin = new Vector2(0.06f, 0.06f);
                label.rectTransform.anchorMax = new Vector2(0.94f, 0.94f);
                answerButtons[i] = button;
                var key = answerKeys.AddAction($"Answer {i + 1}", InputActionType.Button, $"<Keyboard>/{i + 1}");
                key.AddBinding($"<Keyboard>/numpad{i + 1}");
                key.performed += _ => SubmitAnswer(choiceIndex);
            }

            questionTimerFill = Meter(rect, "Question timer", 0.05f, 0.86f, 0.95f, 0.877f, RpgUi.Faith);
            questionClock = AddText("Question Countdown", rect, new Vector2(0.83f, 0.89f), new Vector2(0.95f, 0.97f));
            questionClock.fontSizeMax = 24f;
            questionClock.color = RpgUi.Ivory;
            questionResult = AddText("Question Result", rect, new Vector2(0.05f, 0.088f), new Vector2(0.95f, 0.252f));
            questionResult.alignment = TextAlignmentOptions.TopLeft;
            questionResult.fontSizeMax = 19;
            continueButton = AddButton("Continue", rect, 0.66f, 0.95f, CloseQuestion, 0.014f, 0.084f);
            questionPanel.SetActive(false);
        }

        private void OnDestroy()
        {
            if (recoveryGlow != null) Destroy(recoveryGlow);
            if (tetrahedronFace != null) Destroy(tetrahedronFace);
            if (cubeFace != null) Destroy(cubeFace);
            exitShortcut?.Dispose();
            answerKeys?.Dispose();
            storySpace?.Dispose();
        }

        private void OpenQuestion(BibleQuestion selectedQuestion)
        {
            activeQuestion = selectedQuestion;
            questionTime = TriviaAttempt.TimeLimitSeconds - (battle?.TimerPenalty ?? 0) - BoardQuestionPenalty() + (battle?.BonusTreasureSeconds ?? 0);
            trivia = new TriviaAttempt(activeQuestion, questionTime);
            displayedChoiceCount = battle?.ExpandsChoices == true ? activeQuestion.Choices.Count : TriviaAttempt.ChoiceCount;
            for (int i = 0; i < displayedChoiceCount; i++)
                displayedChoices[i] = activeQuestion.Choices[i];
            for (int i = displayedChoiceCount - 1; i > 0; i--)
            {
                int other = Random.Range(0, i + 1);
                (displayedChoices[i], displayedChoices[other]) = (displayedChoices[other], displayedChoices[i]);
            }

            string difficulty = activeQuestion.Difficulty == QuestionDifficulty.VeryHard
                ? "Very Hard" : activeQuestion.Difficulty.ToString();
            questionHeading.text = innStay != null
                ? $"{(healingScroll ? "Healing scroll" : betweenBoards ? "Waystation" : chapter == BoardChapter.Noah ? "Supply shelter" : "Inn")} {innStay.Answered + 1}/{InnStay.QuestionCount}  ·  {difficulty}"
                : $"Attack question  ·  {difficulty}";
            if (battle != null)
            {
                questionHeading.text += battle.ArmedSpecial == FearSpecial.Renewal
                    ? "  |  Renewal" : $"  |  Risk {battle.IncomingRisk(activeQuestion.Difficulty, run)} HP";
                if (battle.ArmedSpecial != FearSpecial.None)
                    questionHeading.text += $"  ·  {FearSpecials.Name(battle.ArmedSpecial)} ready";
                if (battle.ScramblesAnswers)
                    questionHeading.text += "  ·  Answers move at halfway";
                if (battle.ExpandsChoices && displayedChoiceCount == TriviaAttempt.ExpandedChoiceCount)
                    questionHeading.text += "  ·  False Testimony added two choices";
            }
            if (battle?.IsAngelTrial == true)
                questionHeading.text = $"Wrestle the Angel  |  {5 - battle.EnemyHealth}/4  |  Very Hard";
            questionPrompt.text = activeQuestion.Prompt;
            questionResult.text = string.Empty;
            for (int i = 0; i < answerButtons.Length; i++)
            {
                answerButtons[i].interactable = false;
            }
            int shownChoices = ShowAnswerChoices();
            float plateBottom = 0.523f - (shownChoices - 1) / 2 * 0.136f;
            RpgUi.Place(questionPlate, 0f, plateBottom, 1f, 1f);
            continueButton.gameObject.SetActive(false);
            boardPanel.SetActive(false);
            UpdateQuestionClock(questionTime);
            questionPanel.SetActive(true);
            StartCoroutine(RunQuestionCountdown(trivia));
        }

        private IEnumerator RunQuestionCountdown(TriviaAttempt attempt)
        {
            // Let the question and all four choices render before starting the clock.
            yield return null;

            attempt.StartTimer(TriviaClock);
            foreach (var button in answerButtons)
                button.interactable = true;
            answerKeys.Enable();
            var firstChoice = System.Array.Find(answerButtons, button => button.gameObject.activeSelf);
            if (!MenuIsOpen)
                EventSystem.current?.SetSelectedGameObject(firstChoice.gameObject);

            bool scramble = battle?.ScramblesAnswers == true;
            while (!attempt.IsFinished)
            {
                if (MenuIsOpen)
                {
                    yield return null;
                    continue;
                }
                double now = TriviaClock;
                UpdateQuestionClock(attempt.SecondsRemaining(now), playTick: true);
                if (attempt.TryExpire(now))
                {
                    ShowQuestionResult(attempt);
                    yield break;
                }
                if (scramble && attempt.SecondsRemaining(now) <= questionTime / 2)
                {
                    var visibleSlots = Enumerable.Range(0, displayedChoiceCount)
                        .Where(i => answerButtons[i].gameObject.activeSelf).ToArray();
                    var first = displayedChoices[visibleSlots[0]];
                    for (int i = 0; i < visibleSlots.Length - 1; i++)
                        displayedChoices[visibleSlots[i]] = displayedChoices[visibleSlots[i + 1]];
                    displayedChoices[visibleSlots[^1]] = first;
                    foreach (int slot in visibleSlots)
                        UpdateAnswerLabel(slot);
                    var visible = System.Array.Find(answerButtons, button => button.gameObject.activeSelf);
                    EventSystem.current?.SetSelectedGameObject(visible.gameObject);
                    scramble = false;
                }

                yield return null;
            }
        }

        private int ShowAnswerChoices()
        {
            int shown = 0;
            int wrongRemaining = battle?.HalvesChoices == true ? 1
                : Mathf.Max(1, displayedChoiceCount - 1 - (battle?.WrongChoicesToRemove ?? 0));
            for (int i = 0; i < answerButtons.Length; i++)
            {
                bool visible = i < displayedChoiceCount &&
                    (displayedChoices[i].Id == activeQuestion.CorrectAnswerId || wrongRemaining-- > 0);
                answerButtons[i].gameObject.SetActive(visible);
                if (!visible)
                    continue;
                var rect = (RectTransform)answerButtons[i].transform;
                float bottom = 0.546f - shown / 2 * 0.136f;
                float left = shown % 2 == 0 ? 0.05f : 0.51f;
                RpgUi.Place(rect, left, bottom, left + 0.44f, bottom + 0.119f);
                shown++;
                UpdateAnswerLabel(i);
            }
            return shown;
        }

        private void UpdateAnswerLabel(int slot) =>
            answerButtons[slot].GetComponentInChildren<TMP_Text>(true).text =
                $"<color=#D9B77F><b>{slot + 1}</b></color>   {displayedChoices[slot].Text}";

        private void UpdateQuestionClock(double secondsRemaining, bool playTick = false)
        {
            questionClock.text = $"{Mathf.CeilToInt((float)secondsRemaining)}s";
            int points = BoardRun.PotentialAnswerScore(activeQuestion.Difficulty, secondsRemaining);
            questionPoints.text = $"<b>{points:N0}</b> pts";
            int lit = Mathf.CeilToInt((float)secondsRemaining);
            if (playTick && lit < litTimerDots)
                prototypeAudio.PlayTimerTick();
            litTimerDots = lit;
            SetBarFill(questionTimerFill, (float)(secondsRemaining / questionTime));
            questionTimerFill.GetComponent<Image>().color = lit <= 4 ? RpgUi.Health : RpgUi.Faith;
        }

        private void SubmitAnswer(int choiceIndex)
        {
            if (MenuIsOpen || trivia == null || trivia.IsFinished || !answerButtons[choiceIndex].gameObject.activeInHierarchy ||
                !answerButtons[choiceIndex].interactable)
                return;

            double now = TriviaClock;
            if (trivia.TrySubmit(displayedChoices[choiceIndex].Id, now) || trivia.HasTimedOut)
            {
                UpdateQuestionClock(trivia.SecondsAtAnswer, playTick: trivia.HasTimedOut);
                ShowQuestionResult(trivia);
            }
        }

        private void ShowQuestionResult(TriviaAttempt attempt, bool apronResolved = false)
        {
            RpgUi.Place(questionPlate, 0f, 0f, 1f, 1f);
            answerKeys.Disable();
            foreach (var button in answerButtons)
                button.interactable = false;

            if (battle != null && !attempt.IsCorrect)
            {
                battleStage.ClearPowerUp();
                if (!apronResolved && treasures.Count(Treasure.PaulApron) > 0 && battle.CanReactWithApron(run))
                {
                    OpenBoardConfirmation($"Spend 6 Faith to stop the harmful status from {FearSpecials.Name(battle.ArmedSpecial)}?",
                        () => { battle.ReactWithApron(); ShowQuestionResult(attempt, apronResolved: true); },
                        () => ShowQuestionResult(attempt, apronResolved: true));
                    return;
                }
            }

            string result = attempt.HasTimedOut ? "Time’s up" : attempt.IsCorrect ? "Correct" : "Incorrect";
            if (attempt.IsCorrect)
            {
                int previousLevel = run.HeroLevel;
                int awarded = run.AddAnswerScore(activeQuestion.Difficulty, attempt.SecondsAtAnswer);
                questionPoints.text = $"<b>+{awarded:N0}</b> pts";
                result += $" · +{awarded:N0} score";
                result += ApplyPromotion(previousLevel);
            }
            else
                questionPoints.text = "<b>0</b> pts";
            string effect = innStay != null ? ResolveInnQuestion(attempt.IsCorrect) : ResolveBattleQuestion(attempt.IsCorrect);
            if (battle != null && !battle.IsAngelTrial)
                questionHeading.text = $"Attack question  |  {DifficultyName(activeQuestion.Difficulty)}";
            string feedback = $"{result}\n{activeQuestion.ScriptureReference} ({activeQuestion.Translation})\n" +
                activeQuestion.Explanation + effect;
            if (battle != null && !battle.IsAngelTrial && (attempt.IsCorrect || battle.PendingDamage == 0))
            {
                bool blocked = attempt.IsCorrect ? battle.LastGuardBlocked > 0
                    : (battle.LastArmorBlocked > 0 || battle.LastPassiveBlocked > 0) &&
                        (battle.LastIncomingDamage <= battle.LastPassiveBlocked || battle.LastPassiveTechnique == CombatTechnique.DivineIntervention);
                StartCoroutine(PresentBattleQuestion(attempt.IsCorrect, blocked, feedback));
                return;
            }

            ShowQuestionFeedback(feedback);
        }

        private IEnumerator PresentBattleQuestion(bool playerAttacked, bool blocked, string feedback)
        {
            if (playerAttacked || battle.LastSpecialUsed != FearSpecial.Renewal)
            {
                var special = playerAttacked && !blocked ? FearSpecial.None : battle.LastSpecialUsed;
                yield return battleStage.Strike(playerAttacked, blocked,
                    playerAttacked ? battle.EnemyHealth == 0 : battle.WarriorHealth == 0, UpdateBattleVitals,
                    special, playerAttacked ? battle.LastAttackTechnique : battle.LastPassiveTechnique,
                    battle.LastAttackMultiplier);
            }
            if (playerAttacked && battle.LastSpecialDamage > 0 && battle.PendingDamage == 0)
                yield return battleStage.Strike(false, battle.LastPassiveBlocked > 0 && battle.LastIncomingDamage <= battle.LastPassiveBlocked,
                    battle.WarriorHealth == 0, UpdateBattleVitals, battle.LastSpecialUsed, battle.LastPassiveTechnique);
            if (battle.LastEnemyHealing > 0)
                yield return battleStage.ShowEnemyHealing(UpdateBattleVitals);
            if (battle.LastBurnExtinguished || battle.LastBurnDamage > 0)
                yield return battleStage.ShowBurnResolution(battle.LastBurnExtinguished);
            battleStage.ClearPowerUp();
            battleStage.ClearFear();
            UpdateBattleVitals();
            PlayItemRecovery(battle.LastPoulticeHealing, 0, inBattle: true);
            ShowQuestionFeedback(feedback);
        }

        private void ShowQuestionFeedback(string feedback)
        {
            questionResult.text = feedback;
            continueButton.gameObject.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(continueButton.gameObject);
        }

        private void CloseQuestion()
        {
            if (trivia == null || !trivia.IsFinished || !continueButton.gameObject.activeSelf)
                return;

            trivia = null;
            activeQuestion = null;
            questionPanel.SetActive(false);
            if (innStay == null)
            {
                fearCheckedForQuestion = false;
                ShowBattleTurn();
            }
            else if (innStay.IsComplete)
            {
                if (healingScroll)
                {
                    int restored = innStay.Healing;
                    warriorHealth += restored;
                    innStay = null;
                    healingScroll = false;
                    ResumeBoard($"The scroll restored {restored} HP.");
                    PlayItemRecovery(restored, 0);
                }
                else
                    ShowInnResult();
            }
            else
                OpenInnQuestion();
        }

        private void ContinueAfterVictory()
        {
            if (battle == null || battle.IsBoss || battle.Turn != BattleTurn.Victory)
                return;
            if (battle.IsAngelTrial)
            {
                StartCoroutine(FinishAngelTrial());
                return;
            }

            var opponent = run.Encounters.At(run.Position);
            if (opponent == null)
                return;

            int level = opponent.Level;
            LeaveRegularEncounter();
            int previousLevel = run.HeroLevel;
            run.AddVictoryScore(level);
            string promotion = ApplyPromotion(previousLevel);
            var result = campaignLoot.RollVictory(level, false, Random.Range(0, 100));
            string summary = $"+{CampaignLoot.VictoryPoints(level)} victory score | +{CampaignLoot.SilverAward(level, false)} silver" + promotion;
            string loot = result.Found ? $"Loot found at {result.Chance}%." :
                $"No loot at {result.Chance}%. Voucher carried forward.";
            Treasure? drop = result.Found ? CampaignLoot.Draw(LootSource.Enemy, Random.Range(0, 100), Random.Range(0, 100)) : null;
            ShowVictoryRewards(drop, $"{summary}\n{loot}", DropUpgradeChance, ResumeAfterEncounter);
        }

        private void ResumeAfterEncounter(string result)
        {
            if (!TryResolveLandmark(result))
                ResumeBoard(result);
        }

        private void LeaveRegularEncounter()
        {
            warriorHealth = battle.WarriorHealth;
            warriorFaith = battle.Faith;
            boardPoison &= battle.Poisoned;
            CloseBattleView();
            boardActors.Remove(run.Encounters.At(run.Position));
            run.DefeatEncounter();
            activeEncounter = null;
            battle = null;
            battlePanel.SetActive(false);
            battleVitals.transform.parent.gameObject.SetActive(false);
        }

        private void ResumeBoard(string result)
        {
            boardPanel.SetActive(true);
            if (run.RemainingSteps > 0)
            {
                StartCoroutine(Walk(result + " "));
                return;
            }

            message.text = string.IsNullOrWhiteSpace(result) ? "Roll the die to continue." : result;
            UpdateControls();
            EventSystem.current?.SetSelectedGameObject(rollButton.gameObject);
        }

        private void StartInnStay()
        {
            bool wounded = warriorHealth < HeroMaxHealth;
            bool hasQuiz = Enumerable.Range(0, InnStay.QuestionCount).All(i => BoardQuestionCountAt((QuestionDifficulty)i) > 0);
            if (wounded && !hasQuiz && treasures.Count(Treasure.FishCoin) == 0)
            {
                ResumeBoard("Rest requires one unused question at each difficulty.");
                return;
            }
            OpenRestStop(wounded && hasQuiz);
        }

        private static bool HasRestQuestions(QuestionDeck deck)
        {
            for (int i = 0; i < InnStay.QuestionCount; i++)
            {
                if (deck.CountAt((QuestionDifficulty)i) == 0)
                    return false;
            }
            return true;
        }

        private void OpenRestStop(bool offerQuiz)
        {
            innPaidWithCoin = false;
            coinRecovery = default;
            innStay = offerQuiz ? new InnStay(warriorHealth, HeroMaxHealth) : null;
            boardPanel.SetActive(false);
            skipWaystationButton.gameObject.SetActive(false);
            innBackdrop.SetActive(true);
            StartCoroutine(RevealInnkeeper());
        }

        private void OpenInnQuestion() => OpenQuestion(
            healingScroll || betweenBoards ? itemQuestionDeck.Draw((QuestionDifficulty)innStay.Answered)
                : DrawBoardQuestion((QuestionDifficulty)innStay.Answered));

        private IEnumerator WaitWhilePlaying(float seconds)
        {
            for (float elapsed = 0f; elapsed < seconds; elapsed += MenuIsOpen ? 0f : Time.unscaledDeltaTime)
                yield return null;
        }

        private IEnumerator RevealInnkeeper()
        {
            yield return WaitWhilePlaying(0.35f);
            innkeeperPortrait.SetActive(!betweenBoards);
            string keeper = betweenBoards ? "Future Innkeeper" : chapter == BoardChapter.Noah ? "Supply Keeper" : "Innkeeper";
            if (innStay == null)
            {
                string greetingLine = warriorHealth >= HeroMaxHealth
                    ? "You’re in good health. Take these words with you on the road."
                    : "The gate is ready. Take these words with you on the road.";
                ShowInnPanel($"{keeper}\n{greetingLine}\n{PickRestScripture()}", RestContinueLabel);
                yield break;
            }
            const string rule = "\nEach correct answer restores up to 1 HP.";
            string greeting = betweenBoards
                ? "The next gate is ready. If you need to catch your breath, try four questions before you go."
                : chapter == BoardChapter.Noah
                    ? "There is shade and water here. Answer four questions for me. Get at least one right and you may rest."
                    : "Looking for a bed, traveler? Answer four questions for me. Get at least one right, and the room is yours.";
            ShowInnPanel($"{keeper}\n“{greeting}”{rule}", "Begin questions", allowTravel: betweenBoards);
        }

        private string ResolveInnQuestion(bool correct)
        {
            int previousHealing = innStay.Healing;
            innStay.TryRecordAnswer(correct);
            if (!correct)
                return string.Empty;

            return innStay.Healing > previousHealing ? "\nEarned 1 HP of rest." : "\nYour health is already full.";
        }

        private void ShowInnResult()
        {
            if (betweenBoards)
            {
                string outcome = innStay.Healing > 0 ? $"You recovered {innStay.Healing} HP."
                    : "You recovered no HP. The gate is ready when you are.";
                ShowInnPanel($"Future Innkeeper\n{outcome}", RestContinueLabel);
                return;
            }
            string result = !innStay.CanStay ? "Rest denied\nYou need at least one correct answer to stay."
                : innStay.Healing == 0 ? "Rest granted\nYour health was already full."
                : $"Rest granted\nYou recovered {innStay.Healing} HP.";
            ShowInnPanel(result, "Continue on board");
        }

        private string RestContinueLabel => betweenBoards ? NextChapterLabel : "Continue on board";

        private void ShowInnPanel(string text, string buttonLabel, bool allowTravel = false)
        {
            innMessage.text = text;
            innButtonLabel.text = buttonLabel;
            var buttonRect = (RectTransform)innButton.transform;
            buttonRect.anchorMin = new Vector2(allowTravel ? 0.15f : 0.27f, buttonRect.anchorMin.y);
            buttonRect.anchorMax = new Vector2(allowTravel ? 0.48f : 0.73f, buttonRect.anchorMax.y);
            skipWaystationButton.gameObject.SetActive(allowTravel);
            bool useCoin = !betweenBoards && !healingScroll && !innPaidWithCoin && treasures.Count(Treasure.FishCoin) > 0 &&
                (warriorHealth < HeroMaxHealth || warriorFaith < BoardMaxFaith);
            innCoinButton.gameObject.SetActive(useCoin);
            if (useCoin)
            {
                buttonRect.anchorMin = new Vector2(.05f, buttonRect.anchorMin.y);
                buttonRect.anchorMax = new Vector2(.47f, buttonRect.anchorMax.y);
            }
            bool shopAvailable = HasWaystationMerchant;
            merchantDoor.gameObject.SetActive(shopAvailable);
            if (shopAvailable)
            {
                buttonRect.anchorMin = new Vector2(allowTravel ? 0.06f : 0.15f, buttonRect.anchorMin.y);
                buttonRect.anchorMax = new Vector2(allowTravel ? 0.33f : 0.58f, buttonRect.anchorMax.y);
                var skip = (RectTransform)skipWaystationButton.transform;
                skip.anchorMin = new Vector2(0.36f, skip.anchorMin.y);
                skip.anchorMax = new Vector2(0.62f, skip.anchorMax.y);
            }
            innPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(innButton.gameObject);
        }

        private void AdvanceInn()
        {
            if (!innPanel.activeSelf)
                return;

            innPanel.SetActive(false);
            if (innStay != null && !innStay.IsComplete)
            {
                innkeeperPortrait.SetActive(false);
                OpenInnQuestion();
                return;
            }

            FinishRestStop();
        }

        private void FinishRestStop()
        {
            warriorHealth += innStay?.Healing ?? 0;
            string result = innPaidWithCoin ? "You rested at the inn." : innStay == null ? "The keeper shared a passage of Scripture."
                : innStay.CanStay ? "You rested." : "The keeper turned you away.";
            innStay = null;
            innPanel.SetActive(false);
            innBackdrop.SetActive(false);
            innkeeperPortrait.SetActive(false);
            if (betweenBoards)
                TravelToNextChapter();
            else
            {
                ResumeBoard(result);
                if (innPaidWithCoin)
                    PlayItemRecovery(coinRecovery.Hp, coinRecovery.Faith);
            }
        }

        private string GetVillagerThanks()
        {
            if (battleThanks != null)
                return battleThanks;

            if (battleThanksOptions == null || battleThanksOptions.Length == 0)
                battleThanks = "The voice is gone. Thank you for bringing me back.";
            else
            {
                int previousIndex = System.Array.IndexOf(battleThanksOptions, previousVillagerThanks);
                int count = battleThanksOptions.Length;
                bool skipPrevious = count > 1 && previousIndex >= 0;
                int index = Random.Range(0, skipPrevious ? count - 1 : count);
                if (skipPrevious && index >= previousIndex)
                    index++;
                battleThanks = battleThanksOptions[index];
            }
            previousVillagerThanks = battleThanks;
            return battleThanks;
        }

        private void StartBattle(BoardEncounter encounter)
        {
            bool foundDuringRest = restInterception;
            restInterception = false;
            if (questions.Length == 0)
            {
                message.text = "The encounter needs a reviewed question bank. Reset to try again.";
                UpdateControls();
                return;
            }

            activeEncounter = encounter;
            firstBattleQuestion = true;
            bool isBoss = encounter == null;
            battleOpponent = encounter?.Enemy;
            bool cinderHerald = isBoss && chapter == BoardChapter.Noah;
            bool falseWitness = isBoss && chapter == BoardChapter.Abraham;
            bool sower = isBoss && chapter == BoardChapter.Jacob;
            string encounterId = isBoss ? (sower ? "SowerOfStrife" : falseWitness ? "FalseWitness" : cinderHerald ? "CinderHerald" : "FallenAngel") : encounter.Enemy.ToString();
            var source = Resources.Load<TextAsset>($"Encounters/{encounterId}");
            var intro = source == null ? null : JsonUtility.FromJson<EnemyIntro>(source.text);
            battleThanksOptions = intro?.thanks;
            battleThanks = null;
            int level = encounter?.Level ?? 1;
            string displayName = intro?.displayName ?? (isBoss ? "Fallen Angel" : encounterId);
            if (displayName.StartsWith("Level 1 "))
                displayName = displayName.Substring("Level 1 ".Length);
            battleEnemyName = isBoss ? displayName : $"Level {level} {displayName}";
            int enemyHealth = isBoss ? (intro?.health > 0 ? intro.health : TriviaBattle.BossStartingHealth)
                : (intro?.health ?? 12) + 2 * (level - 1);
            if (isBoss && chapter != BoardChapter.Genesis)
                enemyHealth += new System.Random(encounterSeed).Next(1, 7);
            int bossLevel = 5 + (int)chapter;
            fearCheckedForQuestion = false;
            battle = sower
                ? new TriviaBattle(true, enemyHealth, warriorHealth, warriorFaith, occupation, bossLevel,
                    FearSpecial.DreadBlade, FearSpecial.DarkGuard, FearSpecial.Urgency, FearSpecial.CounterfeitReward)
                : falseWitness
                ? new TriviaBattle(true, enemyHealth, warriorHealth, warriorFaith, occupation, bossLevel,
                    FearSpecial.AccusingVoice, FearSpecial.FalseTestimony, FearSpecial.BorrowedFace, FearSpecial.Pressure)
                : cinderHerald
                ? new TriviaBattle(true, enemyHealth, warriorHealth, warriorFaith, occupation, bossLevel,
                    FearSpecial.EmberBrand, FearSpecial.CinderWave, FearSpecial.AshMantle, FearSpecial.CinderHaste)
                : isBoss
                ? new TriviaBattle(true, enemyHealth, warriorHealth, warriorFaith, occupation, bossLevel,
                    FearSpecial.DreadBlade, FearSpecial.DarkGuard, FearSpecial.Renewal, FearSpecial.DreadCry)
                : new TriviaBattle(false, enemyHealth, warriorHealth, warriorFaith, occupation,
                    level, encounter.Special, FearSpecials.Followups(encounter.Enemy, encounter.Special));
            battle.ConfigureHero(run.HeroLevel, faithBlessing, hipInjury, pendingTrialHealth);
            battle.EnterPoisoned(boardPoison);
            battle.MapFaithReservation = BoardFaithReservation;
            battle.LethalTreasure = () => treasures.TryConsume(Treasure.ScarletCord);
            battle.StatusWard = robeActive;
            battle.FirstStrikeBonus = jawboneHit ? 4 : 0;
            jawboneHit = enemyWeakened = false;
            pendingTrialHealth = 0;
            battle.WeaponUpgrade = gear.Weapon;
            battle.ArmorUpgrade = gear.Armor;
            UpdateBattleVitals();
            boardPanel.SetActive(false);
            if (intro == null)
            {
                OpenBattleView();
                return;
            }

            encounterBadge.text = isBoss ? "Boss encounter" : $"Enemy level {level}";
            enemyIntroName.text = displayName;
            enemyTaunt.text = intro.taunts != null && intro.taunts.Length > 0
                ? intro.taunts[Random.Range(0, intro.taunts.Length)] : intro.taunt;
            if (encounter?.IsPatrol == true)
                enemyTaunt.text = (foundDuringRest
                    ? "A patrol found you before you could recover. The rest attempt was spent."
                    : "A roaming enemy blocks your path. Your roll ends here.") + "\n\n" + enemyTaunt.text;
            safePassageButton.gameObject.SetActive(!isBoss && treasures.Count(Treasure.SafePassage) > 0);
            UpdateEscapeChoices(!isBoss);
            aaronIntroButton.gameObject.SetActive(!isBoss && treasures.Count(Treasure.AaronSerpentRod) > 0 && warriorFaith >= 6);
            enemyPortrait.texture = Resources.Load<Texture2D>(intro.portrait);
            if (enemyPortrait.texture != null)
                enemyPortrait.GetComponent<AspectRatioFitter>().aspectRatio =
                    (float)enemyPortrait.texture.width / enemyPortrait.texture.height;
            enemyPortrait.gameObject.SetActive(enemyPortrait.texture != null);
            enemyIntroPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(beginBattleButton.gameObject);
        }

        private void BeginBattle()
        {
            if (ItemRollInProgress || !enemyIntroPanel.activeSelf || battle == null)
                return;

            enemyIntroPanel.SetActive(false);
            OpenBattleView();
        }

        private void UseSafePassage()
        {
            if (ItemRollInProgress || !enemyIntroPanel.activeSelf || battle == null || battle.IsBoss ||
                !treasures.TryConsume(Treasure.SafePassage))
                return;
            enemyIntroPanel.SetActive(false);
            LeaveRegularEncounter();
            ResumeAfterEncounter("Safe Passage cleared the encounter.");
        }

        private void OpenBattleView()
        {
            if (activeEncounter != null) activeEncounter.Fought = true;
            HideBoardRenderers();
            battleStage.Show(run.Position, occupation, battleOpponent, chapter, battle.IsAngelTrial);
            prototypeAudio.SetCombat(true, battle.IsBoss);
            SetBattleStageLayout(true);
            battleVitals.transform.parent.gameObject.SetActive(true);
            ShowBattleTurn();
        }

        private void CloseBattleView()
        {
            StopItemRecovery();
            battleStage.Hide();
            prototypeAudio.SetCombat(false);
            RestoreBoardRenderers();
            SetBattleStageLayout(false);
        }

        private void HideBoardRenderers()
        {
            foreach (var renderer in GetComponentsInChildren<Renderer>())
            {
                if (!renderer.enabled)
                    continue;

                hiddenBoardRenderers.Add(renderer);
                renderer.enabled = false;
            }
        }

        private void RestoreBoardRenderers()
        {
            foreach (var renderer in hiddenBoardRenderers)
                renderer.enabled = true;
            hiddenBoardRenderers.Clear();
        }

        private void SetBattleStageLayout(bool visible)
        {
            var questionRect = (RectTransform)questionPanel.transform;
            if (visible)
                RpgUi.Place(questionRect, 0.24f, 0.14f, 0.76f, 0.88f);
            else
                RpgUi.Place(questionRect, 0.19f, 0.15f, 0.81f, 0.87f);
        }

        private void ChooseAttackDifficulty(QuestionDifficulty difficulty)
        {
            if (battle?.Turn != BattleTurn.AttackQuestion || trivia != null || !TierAvailable(difficulty))
                return;

            PrepareEnemySpecial();
            var actual = battle.PickDifficulty(difficulty, TierAvailable, Random.Range(0, 100));
            var question = DrawBoardQuestion(actual, battle.ExpandsChoices);
            if (question == null)
                return;

            battlePanel.SetActive(false);
            OpenQuestion(question);
        }

        private bool TierAvailable(QuestionDifficulty difficulty)
        {
            if (battle.IsAngelTrial)
                return difficulty == QuestionDifficulty.VeryHard && BoardQuestionCountAt(difficulty) > 0;
            if (BoardQuestionCountAt(difficulty) == 0)
                return false;

            var highest = QuestionDifficulty.Easy;
            for (int i = (int)QuestionDifficulty.VeryHard; i >= 0; i--)
            {
                if (BoardQuestionCountAt((QuestionDifficulty)i) == 0)
                    continue;
                highest = (QuestionDifficulty)i;
                break;
            }
            if (!battle.LocksTier(difficulty, highest))
                return true;

            for (int i = 0; i <= (int)QuestionDifficulty.VeryHard; i++)
            {
                var other = (QuestionDifficulty)i;
                if (BoardQuestionCountAt(other) > 0 && !battle.LocksTier(other, highest))
                    return false;
            }
            return difficulty == highest;
        }

        private string ResolveBattleQuestion(bool correct)
        {
            int previousFaith = battle.Faith;
            if (battle.IsAngelTrial)
            {
                int health = battle.WarriorHealth;
                int bonus = battle.TrialBonusHealth;
                battle.TryResolveQuestion(correct, activeQuestion.Difficulty);
                battleStage.ClearPowerUp();
                UpdateBattleVitals();
                if (!correct)
                    return "\nThe trial continues. Neither fighter takes damage.";
                string reward = battle.TrialBonusHealth > bonus ? "1 temporary HP for the next fight." :
                    $"{battle.WarriorHealth - health} HP restored.";
                return "\n" + reward;
            }
            int previousHealth = battle.WarriorHealth;
            int previousEnemyHealth = battle.EnemyHealth;
            battle.TryResolveQuestion(correct, activeQuestion.Difficulty, run,
                Random.Range(0, 100), Random.Range(0, 100), Random.Range(0, 100));
            if (battle.LastSpecialUsed == FearSpecial.None)
                battleStage.ClearFear();
            int damageTaken = previousHealth - battle.WarriorHealth;
            run.RecordWarriorDamage(damageTaken);

            if (correct)
            {
                string guardFeedback = battle.LastGuardBlocked > 0 ? $" Enemy guard blocked {battle.LastGuardBlocked} HP." : string.Empty;
                if (battle.LastSpecialAvoided != FearSpecial.None)
                    guardFeedback += $"\nYou avoided {FearSpecials.Name(battle.LastSpecialAvoided)}.";
                guardFeedback += EnemySpecialFeedback();
                if (battle.LastAttackMultiplier > 1)
                    guardFeedback += $"\n{TechniqueName(battle.LastAttackTechnique)} dealt {battle.LastAttackMultiplier}x damage.";
                if (battle.LastWeaponBonus > 0)
                    guardFeedback += $"\nWeapon upgrade added {battle.LastWeaponBonus} damage.";
                if (battle.WarriorHealth > previousHealth)
                    guardFeedback += $" Healing Prayer recovered {battle.WarriorHealth - previousHealth} HP.";
                return $"\n{battleEnemyName} loses {previousEnemyHealth - battle.EnemyHealth + battle.LastEnemyHealing} HP. " +
                    $"Faith gained: {battle.Faith - previousFaith}.{guardFeedback}";
            }

            int incoming = battle.LastIncomingDamage;
            string special = EnemySpecialFeedback();
            if (battle.LastPassiveTechnique == CombatTechnique.DivineIntervention)
                special += "\nDivine Intervention saved you at 1 HP.";
            else if (battle.LastPassiveBlocked > 0)
                special += $"\nFieldcraft blocked {battle.LastPassiveBlocked} HP.";
            if (battle.LastArmorBlocked > 0)
                special += $"\nArmor upgrade blocked {battle.LastArmorBlocked} HP.";
            if (battle.LastTemporaryHealthSpent > 0)
                special += $"\nBlessed absorbed {battle.LastTemporaryHealthSpent} HP.";
            if (battle.LastSpecialUsed == FearSpecial.Renewal)
                return special;
            return special + (battle.PendingDamage > 0 ? $"\nIncoming hit: {incoming} HP."
                : $"\nEnemy hit: {incoming} HP. Hero lost {damageTaken} HP.");
        }

        private void ResolveDefense(bool useShield)
        {
            if (battle?.Turn != BattleTurn.ChooseDefense)
                return;

            int previousHealth = battle.WarriorHealth;
            if (!battle.TryResolveDefense(useShield, useShield && occupation == HeroOccupation.FutureWarrior ? Random.Range(0, 100) : 0))
                return;

            int damageTaken = previousHealth - battle.WarriorHealth;
            run.RecordWarriorDamage(damageTaken);
            int blocked = battle.LastDefenseBlocked;
            string result = !useShield ? string.Empty : blocked > 0
                ? $"{HeroOccupations.Defense(occupation, run.HeroLevel).Name} blocked {blocked} HP. "
                : $"{HeroOccupations.Defense(occupation, run.HeroLevel).Name} failed. ";
            result += $"Hero lost {damageTaken} HP.";
            if (battle.LastBurnDamage > 0)
                result += $" Burning dealt {battle.LastBurnDamage} HP.";
            battlePanel.SetActive(false);
            StartCoroutine(PresentBattleDefense(useShield, blocked > 0, result));
        }

        private IEnumerator PresentBattleDefense(bool usedAbility, bool blocked, string feedback)
        {
            var technique = usedAbility ? (occupation == HeroOccupation.FutureWarrior
                ? CombatTechnique.ShieldOfFaith : CombatTechnique.SteadyMind) : CombatTechnique.None;
            if (usedAbility)
                yield return battleStage.PowerUp(defense: true, technique);
            yield return battleStage.Strike(false, blocked, battle.IsFinished, () =>
            {
                battleStage.ClearPowerUp();
                battleStage.ClearFear();
                UpdateBattleVitals();
            }, battle.LastSpecialUsed, technique);
            if (battle.LastBurnDamage > 0)
                yield return battleStage.ShowBurnResolution(false);
            PlayItemRecovery(battle.LastPoulticeHealing, 0, inBattle: true);
            ShowBattleTurn(feedback);
        }

        private void CommitFaith(int amount)
        {
            if (battle != null && battle.TryCommitFaith(amount))
            {
                UpdateBattleVitals();
                if (battle.CommittedFaith > 0)
                {
                    battlePanel.SetActive(false);
                    StartCoroutine(ChargeAttackAbility());
                }
                else
                    ShowBattleTurn();
            }
        }

        private IEnumerator ChargeAttackAbility()
        {
            yield return battleStage.PowerUp(defense: false, battle.CommittedTechnique);
            ShowBattleTurn();
        }

        private bool NeedsQuestions => questionDeck.Count + (abrahamReviewDeck?.Count ?? 0) == 0 &&
            (battle?.Turn is BattleTurn.AttackQuestion or BattleTurn.ChooseAction);

        private void ShowBattleTurn(string defenseResult = null)
        {
            UpdateBattleVitals();
            bool outOfQuestions = NeedsQuestions;
            bool choosingDifficulty = !outOfQuestions && battle.Turn == BattleTurn.AttackQuestion;
            LayoutCombatDock(choosingDifficulty);
            bool choosingAction = !outOfQuestions && battle.Turn == BattleTurn.ChooseAction;
            if (choosingDifficulty)
                PrepareEnemySpecial();
            bool choosingDefense = battle.Turn == BattleTurn.ChooseDefense;
            bool regularVictory = battle.Turn == BattleTurn.Victory && !battle.IsBoss;
            bool bossVictory = battle.Turn == BattleTurn.Victory && battle.IsBoss;
            bool defeated = battle.Turn == BattleTurn.Defeat;
            bool showMaster = choosingAction && battle.CanUseMasterAbility(run);
            battlePrompt.text = outOfQuestions
                ? "All questions used\nStart a new run to play with a fresh deck."
                : battle.Turn switch
            {
                BattleTurn.AttackQuestion => battle.CommittedFaith > 0
                    ? $"Choose your attack question\n{battle.CommittedFaith} Faith committed."
                    : "Choose your attack question\nA correct answer hits the enemy. A miss hits you.",
                BattleTurn.ChooseDefense => $"Incoming: {battle.PendingDamage} HP\nUse a defense or take the hit.",
                BattleTurn.Victory => bossVictory ? chapter switch
                {
                    BoardChapter.Abraham => "Victory\nThe False Witness falls. Sarai is safe.",
                    BoardChapter.Jacob => "Victory\nThe false company scatters. The ford is clear.",
                    BoardChapter.Noah => "Victory\nThe Cinder Herald retreats. The ark stands.",
                    _ => "Victory\nThe Fallen Angel’s ambush has failed."
                }
                    : battle.IsAngelTrial ? "Trial complete" : $"Villager freed\n\u201C{GetVillagerThanks()}\u201D",
                BattleTurn.Defeat => "Defeat\nYour hero has fallen.",
                _ => "Prepare your next attack"
            };
            if (battle.IsAngelTrial)
                battlePrompt.text = regularVictory
                    ? $"Trial complete | {battle.TrialCorrect}/4 correct"
                    : $"Wrestle the Angel | {5 - battle.EnemyHealth}/4\nVery Hard questions. Neither fighter takes damage.";
            if (defenseResult != null)
                battlePrompt.text += "\n" + defenseResult;
            if (choosingAction || choosingDifficulty)
            {
                if (battle.QuestionEffect != FearSpecial.None)
                    battlePrompt.text += "\n" + FearSpecials.Name(battle.QuestionEffect) + " affects the next question.";
                if (battle.ArmedSpecial != FearSpecial.None)
                    battlePrompt.text += "\n" + EnemyTelegraph();
                if (battle.LockedFaithAbility != null)
                    battlePrompt.text += $"\nFalse Testimony locked {battle.LockedFaithAbility} this turn.";
                if (battle.Burning)
                    battlePrompt.text += $"\nBurning: a correct {DifficultyName(battle.BurningTier)} or higher answer douses it.";
            }
            for (int i = 0; i < difficultyButtons.Length; i++)
            {
                var difficulty = (QuestionDifficulty)i;
                difficultyButtons[i].gameObject.SetActive(choosingDifficulty);
                int available = BoardQuestionCountAt(difficulty);
                difficultyButtons[i].interactable = choosingDifficulty && TierAvailable(difficulty);
                interruptGlows[i].gameObject.SetActive(false);
                bool lockedByEffect = choosingDifficulty && available > 0 && !difficultyButtons[i].interactable;
                difficultyLocks[i].SetLocked(lockedByEffect,
                    lockedByEffect ? $"Locked by {FearSpecials.Name(battle.QuestionEffect)}" : null);
                if (choosingDifficulty && battle.IsAngelTrial)
                {
                    difficultyButtons[i].gameObject.SetActive(difficulty == QuestionDifficulty.VeryHard);
                    if (difficulty == QuestionDifficulty.VeryHard)
                        difficultyButtons[i].GetComponentInChildren<TMP_Text>(true).text = "Very Hard\nBegin question";
                }
                else if (choosingDifficulty)
                {
                    var effective = battle.PickDifficulty(difficulty, TierAvailable, 99);
                    var alternative = battle.PickDifficulty(difficulty, TierAvailable, 0);
                    bool countersMove = difficultyButtons[i].interactable && battle.ArmedEffectAmount(run) > 0 &&
                        battle.RemainingArmedEffect(effective, run) == 0 && battle.RemainingArmedEffect(alternative, run) == 0;
                    interruptGlows[i].gameObject.SetActive(countersMove);
                    int risk = battle.IncomingRisk(effective, run);
                    int faith = battle.HitFaith(effective);
                    string label = difficulty == QuestionDifficulty.VeryHard ? "Very Hard" : difficulty.ToString();
                    difficultyButtons[i].GetComponentInChildren<TMP_Text>(true).text = available == 0
                        ? $"{label}\nAll questions used"
                        : lockedByEffect ? label
                        : alternative != effective ? $"{label}\n{DifficultyName(effective)} or {DifficultyName(alternative)}\n{FearSpecials.Name(battle.QuestionEffect)}"
                        : $"{label}{(effective != difficulty ? $" → {DifficultyName(effective)}" : "")}\nHit {battle.HitDamage(effective)} HP · Risk {risk} HP\n{faith} Faith on a hit" + EnemyInterruptHint(effective);
                }
            }

            commandDetails.text = string.Empty;
            commandReminder.gameObject.SetActive(choosingAction);
            int actionCount = HeroOccupations.ActionCount(occupation, run.HeroLevel);
            int columns = actionCount + (showMaster ? 1 : 0);
            for (int i = 0; i < swordButtons.Length; i++)
            {
                int slot = i + 1;
                bool available = slot <= actionCount;
                swordButtons[i].gameObject.SetActive(choosingAction && available);
                swordButtons[i].interactable = battle.CanAffordAction(slot);
                if (choosingAction && available)
                {
                    var ability = HeroOccupations.Action(occupation, slot, run.HeroLevel);
                    PositionBattleAction(swordButtons[i], i, columns);
                    SetCommand(swordButtons[i], $"{ability.Name}  |  {ability.Cost} Faith",
                        AbilityDetails(ability, swordButtons[i].interactable), slot == 2 ? "strike" : "faith");
                }
            }

            saveFaithButton.gameObject.SetActive(choosingAction);
            battleMasterButton.gameObject.SetActive(showMaster);
            if (showMaster)
            {
                PositionBattleAction(battleMasterButton, actionCount, columns);
                var master = HeroOccupations.MasterAbility(occupation);
                SetCommand(battleMasterButton, $"{master.Name}  |  {master.Cost} Faith", master.Description);
            }
            shieldButton.gameObject.SetActive(choosingDefense);
            var defense = HeroOccupations.Defense(occupation, run.HeroLevel);
            string defenseDescription = occupation == HeroOccupation.FutureWarrior && choosingDefense
                ? $"{battle.CurrentShieldChance}% chance to block {battle.ShieldReduction(battle.PendingDamage)} HP"
                : defense.Description;
            UpdateSustainedControls(choosingAction || choosingDifficulty);
            SetCommand(shieldButton, $"{defense.Name}  |  {defense.Cost} Faith", defenseDescription, "ward");
            takeHitButton.gameObject.SetActive(choosingDefense);
            continueBoardButton.gameObject.SetActive(regularVictory);
            if (regularVictory)
            {
                enemyHealthLabel.text = battle.IsAngelTrial ? "The Angel" : "Freed villager";
                enemyHealthNumber.text = string.Empty;
                enemyHealthFill.parent.gameObject.SetActive(false);
            }
            SetCommand(continueBoardButton, battle.IsAngelTrial ? "Finish trial" : "Return to board", string.Empty);
            storyEndingButton.gameObject.SetActive(bossVictory);
            battleResetButton.gameObject.SetActive(outOfQuestions || defeated);
            if (battleResetButton.gameObject.activeSelf)
                battleResetButton.GetComponentInChildren<TMP_Text>().text = defeated ? "Retry board" : "Reset board";
            defeatTitleButton.gameObject.SetActive(defeated);
            defeatQuitButton.gameObject.SetActive(defeated);
            pouchButton.GetComponentInChildren<TMP_Text>(true).text = PouchLabel;
            pouchButton.gameObject.SetActive(choosingAction || choosingDifficulty);
            battlePanel.SetActive(true);
            var selectedButton = choosingDifficulty ? System.Array.Find(difficultyButtons, button => button.interactable)
                : choosingAction ? System.Array.Find(swordButtons, button => button.gameObject.activeSelf && button.interactable) ?? saveFaithButton
                : choosingDefense ? shieldButton
                : regularVictory ? continueBoardButton : bossVictory ? storyEndingButton
                : defeated ? defeatTitleButton : battleResetButton;
            EventSystem.current?.SetSelectedGameObject(selectedButton != null ? selectedButton.gameObject : null);
        }

        private static string DifficultyName(QuestionDifficulty difficulty) =>
            difficulty == QuestionDifficulty.VeryHard ? "Very Hard" : difficulty.ToString();

        private void UpdateBattleVitals()
        {
            heroHealthLabel.text = $"{HeroOccupations.Name(occupation)} · Lv {run.HeroLevel}";
            enemyHealthLabel.text = battleEnemyName;
            enemyHealthFill.parent.gameObject.SetActive(true);
            heroHealthNumber.text = $"{battle.WarriorHealth} / {battle.HeroMaxHealth} HP" +
                (battle.TemporaryHealth > 0 ? $"  +{battle.TemporaryHealth} temp" : "");
            enemyHealthNumber.text = battle.IsAngelTrial ? $"{battle.TrialCorrect} correct" : $"{battle.EnemyHealth} / {battle.EnemyMaxHealth} HP";
            if (battle.IsAngelTrial)
                enemyHealthFill.parent.gameObject.SetActive(false);
            var statuses = new System.Collections.Generic.List<string>();
            if (battle.Burning)
                statuses.Add($"Burning | Douse {DifficultyName(battle.BurningTier)}+");
            if (battle.Poisoned)
                statuses.Add("Poisoned | +1 HP on miss");
            if (run.PitchMarked)
                statuses.Add("Pitch Mark | Next fire hit +1 HP");
            if (battle.LockedFaithAbility != null)
                statuses.Add($"{battle.LockedFaithAbility} locked");
            if (battle.TimerPenalty > 0)
                statuses.Add($"Timer -{battle.TimerPenalty}s");
            else if (battle.QuestionEffect != FearSpecial.None)
                statuses.Add(FearSpecials.Name(battle.QuestionEffect));
            burningBadge.text = string.Join("\n", statuses);
            burningBadge.gameObject.SetActive(statuses.Count > 0);
            battleStage.SetHeroConditions(battle.Burning, battle.Poisoned, run.PitchMarked, reduceStoryMotion);
            SetBarFill(enemyHealthFill, (float)battle.EnemyHealth / battle.EnemyMaxHealth);
            SetBarFill(warriorHealthFill, (float)battle.WarriorHealth / battle.HeroMaxHealth);
            fighterFaith.text = $"Faith  {battle.Faith}/{battle.MaxFaith}";
            fighterFear.text = $"World Fear  {run.Fear}";
            battleVitals.text = $"Score  {run.Score:N0}" +
                (gear.Weapon + gear.Armor > 0 ? $"   |   Gear {TriviaBattle.UpgradeChance(run.HeroLevel, battle.Faith)}%" : "") +
                (battle.DoubleStrikeActive ? "   |   Double Strike ready" : "") +
                (battle.FieldcraftImproved ? "   |   Fieldcraft upgraded" : battle.FieldcraftActive ? "   |   Fieldcraft active" : "") +
                (battle.InterventionActive ? "   |   Intervention ready" : "") +
                (battle.HedgeReady ? "   |   Hedge ready" : "");
        }

        private void CreateBattlePanel(Transform screen)
        {
            var banner = AddPanel("Boss Battle Status", screen, Vector2.zero, Vector2.one);
            var overlay = banner.GetComponent<Image>();
            overlay.color = Color.clear;
            overlay.raycastTarget = false;
            (heroHealthLabel, heroHealthNumber, warriorHealthFill) = AddFighterStatus("Hero", banner,
                BattleStage.HeroCardMin, BattleStage.HeroCardMax, RpgUi.Faith);
            (enemyHealthLabel, enemyHealthNumber, enemyHealthFill) = AddFighterStatus("Enemy", banner,
                BattleStage.EnemyCardMin, BattleStage.EnemyCardMax, RpgUi.Health);
            fighterFaith = DockText("Combat Faith", (RectTransform)heroHealthLabel.transform.parent,
                0.54f, 0.02f, 0.95f, 0.079f, 13f, RpgUi.Faith);
            fighterFear = DockText("Combat Fear", (RectTransform)enemyHealthLabel.transform.parent,
                0.54f, 0.02f, 0.95f, 0.079f, 13f, RpgUi.Fear);
            burningBadge = AddText("Hero active statuses", (RectTransform)heroHealthLabel.transform.parent,
                new Vector2(0.03f, 0.21f), new Vector2(0.97f, 0.40f));
            burningBadge.color = new Color32(255, 162, 83, 255);
            burningBadge.fontSizeMax = 13f;
            burningBadge.gameObject.SetActive(false);
            battleVitals = AddText("Battle Vitals", banner, new Vector2(0.07f, 0.005f), new Vector2(0.93f, 0.035f));
            battleVitals.fontSizeMax = 17f;
            banner.gameObject.SetActive(false);

            var panel = AddPanel("Boss Battle Actions", screen, new Vector2(0.095f, 0.04f), new Vector2(0.905f, 0.275f));
            RpgUi.Frame(panel, RpgUi.Gold);
            battlePanel = panel.gameObject;
            battlePrompt = DockText("Battle Prompt", panel, 0.04f, 0.66f, 0.64f, 0.97f, 20f, RpgUi.Ivory);
            battlePrompt.fontStyle = FontStyles.Bold;
            commandDetails = DockText("Ability details", panel, 0.04f, 0.52f, 0.96f, 0.66f, 14f, RpgUi.Muted);
            commandReminder = DockText("Faith spending reminder", panel, 0.66f, 0.80f, 0.96f, 0.96f, 13f, RpgUi.Muted);
            commandReminder.alignment = TextAlignmentOptions.MidlineRight;
            commandReminder.text = ActionReminder;
            string[] labels = { "Easy", "Medium", "Hard", "Very Hard" };
            difficultyButtons = new Button[labels.Length];
            interruptGlows = new Image[labels.Length];
            difficultyLocks = new DifficultyLockArt[labels.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                var difficulty = (QuestionDifficulty)i;
                float left = 0.05f + 0.23f * i;
                difficultyButtons[i] = AddButton(labels[i], panel, left, left + 0.21f,
                    () => ChooseAttackDifficulty(difficulty), 0.28f, 0.59f);
                var card = (RectTransform)difficultyButtons[i].transform;
                interruptGlows[i] = RpgUi.InterruptGlow(card);
                difficultyLocks[i] = card.gameObject.AddComponent<DifficultyLockArt>();
                var reason = DockText("Difficulty lock reason", card, 0.04f, 0.02f, 0.96f, 0.29f, 13f, RpgUi.Muted);
                reason.alignment = TextAlignmentOptions.Midline;
                difficultyLocks[i].Initialize(difficultyButtons[i], reason);
            }

            swordButtons = new Button[HeroOccupations.MaxActionCount];
            for (int i = 0; i < swordButtons.Length; i++)
            {
                int cost = i + 1;
                float left = 0.05f + 0.23f * i;
                swordButtons[i] = AddButton($"Spend {cost} Faith", panel, left, left + 0.21f,
                    () => CommitFaith(cost), 0.27f, 0.50f);
            }

            saveFaithButton = AddButton("Save Faith", panel, 0.62f, 0.79f, () => CommitFaith(0), 0.045f, 0.24f);
            SetCommand(saveFaithButton, "Save Faith", "Attack without spending Faith.");
            battleMasterButton = AddButton("Level ability", panel, 0.67f, 0.93f, UseBattleMasterAbility, 0.27f, 0.50f);
            battleResetButton = AddButton("Reset board", panel, 0.10f, 0.35f, OpenResetFromBattle, 0.17f, 0.40f);
            defeatTitleButton = AddButton("Return to title", panel, 0.37f, 0.63f, ReturnToTitle, 0.17f, 0.40f);
            defeatQuitButton = AddButton("Quit", panel, 0.65f, 0.90f, OpenExitMenu, 0.17f, 0.40f);
            continueBoardButton = AddButton("Continue on board", panel, 0.30f, 0.70f, ContinueAfterVictory, 0.17f, 0.40f);
            storyEndingButton = AddButton("See what happens next", panel, 0.30f, 0.70f, ShowChapterEpilogue, 0.17f, 0.40f);
            shieldButton = AddButton("Shield of Faith", panel, 0.08f, 0.47f, () => ResolveDefense(true), 0.19f, 0.44f);
            takeHitButton = AddButton("Take the hit", panel, 0.53f, 0.92f, () => ResolveDefense(false), 0.19f, 0.44f);
            takeHitButton.GetComponentInChildren<TMP_Text>().text = "Take the hit\nKeep your Faith";
            pouchButton = AddButton("Treasure pouch", panel, 0.80f, 0.96f, ShowPouch, 0.045f, 0.24f);
            SetCommand(pouchButton, "Items", "Open the treasure pouch.", "pouch");
            CreateSustainedControls(panel);
            battlePanel.SetActive(false);
        }

        private void CreatePouch(Transform screen)
        {
            var panel = AddPanel("Treasure Pouch", screen, new Vector2(0.27f, 0.5f), new Vector2(0.73f, 0.5f));
            panel.sizeDelta = new Vector2(0f, 320f);
            RpgUi.Frame(panel, RpgUi.Gold);
            pouchPanel = panel.gameObject;
            pouchHeading = AddText("Pouch Heading", panel, new Vector2(0.04f, 0.84f), new Vector2(0.96f, 0.97f));
            treasureButtons = new Button[TreasureInventory.Pool.Length];
            foreach (var item in TreasureInventory.Pool)
            {
                int index = (int)item;
                float top = 0.82f - index * 0.13f;
                treasureButtons[index] = AddButton(item.ToString(), panel, 0.07f, 0.93f,
                    () => UseTreasure(item), top - 0.11f, top);
            }
            pouchBackButton = AddButton("Back", panel, 0.32f, 0.68f, ClosePouch, 0.04f, 0.15f);
            pouchPanel.SetActive(false);
        }

        private string PouchLabel => $"Items {treasures.ItemCount}/{treasures.ItemCapacity}  Treasures {treasures.TreasureCount}/{TreasureInventory.MaxTreasures}";

        private void ShowPouch()
        {
            pouchHeading.text = $"Treasure pouch  |  {PouchLabel}\n" +
                $"{HeroOccupations.WeaponName(occupation)} +{gear.Weapon}  |  {HeroOccupations.ArmorName(occupation)} +{gear.Armor}";
            int slot = 0;
            foreach (var item in TreasureInventory.Pool)
            {
                var button = treasureButtons[(int)item];
                int count = treasures.Count(item);
                button.gameObject.SetActive(count > 0);
                if (count == 0)
                {
                    button.interactable = false;
                    continue;
                }
                PlacePouchRow(button, slot++);
                button.interactable = battle != null ? battle.CanUseTreasure(item, run) || CanUseBattleCure(item) :
                    CanUseBoardTreasure(item) || (item == Treasure.HealingScroll && CanUseHealingScroll()) ||
                    (item == Treasure.CakeAndWater && CanUseCake()) ||
                    (item == Treasure.TravelersCloak && run.PitchMarked && warriorFaith >= TriviaBattle.CloakFaithCost);
                button.GetComponentInChildren<TMP_Text>(true).text = $"{TreasureInventory.Label(item)}  ·  {count} in pouch";
            }
            battlePanel.SetActive(false);
            boardPanel.SetActive(false);
            ((RectTransform)pouchPanel.transform).sizeDelta = new Vector2(0f, Mathf.Min(580f, 360f + slot * 32f));
            pouchPanel.SetActive(true);
            var selected = System.Array.Find(treasureButtons, button => button.interactable) ?? pouchBackButton;
            EventSystem.current?.SetSelectedGameObject(selected.gameObject);
        }

        private void UseTreasure(Treasure item)
        {
            if (MenuIsOpen || ItemRollInProgress || boardEffectPrompt.activeSelf || statusPicker.activeSelf ||
                (battle == null ? UseBoardTreasure(item) : TryUseBattleCure(item))) return;
            if (battle == null)
            {
                if (item == Treasure.TravelersCloak && run.PitchMarked && warriorFaith >= TriviaBattle.CloakFaithCost &&
                    treasures.Count(item) > 0)
                {
                    warriorFaith -= TriviaBattle.CloakFaithCost;
                    run.PitchMarked = false;
                    ClosePouch();
                    message.text = "Traveler's Cloak removed Pitch Mark.";
                    return;
                }
                if (item == Treasure.CakeAndWater && CanUseCake() && treasures.Count(item) > 0)
                {
                    RollItemDice(item, 4, 1, roll => ApplyRecoverySupply(item, roll));
                    return;
                }
                if (item != Treasure.HealingScroll || !CanUseHealingScroll() || !treasures.TryConsume(item))
                    return;
                pouchPanel.SetActive(false);
                healingScroll = true;
                innStay = new InnStay(warriorHealth, HeroMaxHealth);
                OpenInnQuestion();
                return;
            }
            if (item == Treasure.PaulHandkerchief)
            {
                if (treasures.Count(item) > 0 && battle.CanUseTreasure(item, run))
                    RollItemDice(item, 6, 1, roll => ApplyBattleTreasure(item, roll));
                return;
            }
            ApplyBattleTreasure(item);
        }

        private void ApplyBattleTreasure(Treasure item, int? healingRoll = null)
        {
            int oldHp = battle.WarriorHealth;
            int oldFaith = battle.Faith;
            bool doused = item == Treasure.TravelersCloak && battle.Burning;
            if (!treasures.TryUse(item, battle, run, healingRoll))
                return;
            if (doused && !battle.Burning)
            {
                pouchPanel.SetActive(false);
                StartCoroutine(DouseWithCloak());
                return;
            }
            if (item == Treasure.TravelersCloak)
            {
                pouchPanel.SetActive(false);
                ShowBattleTurn($"Traveler's Cloak removed {battle.LastCloakStatus}.");
                return;
            }
            ClosePouch();
            PlayItemRecovery(battle.WarriorHealth - oldHp, battle.Faith - oldFaith, inBattle: true);
        }

        private IEnumerator DouseWithCloak()
        {
            yield return battleStage.ShowBurnResolution(true);
            ShowBattleTurn("Traveler's Cloak extinguished the flame.");
        }

        private void ClosePouch()
        {
            pouchPanel.SetActive(false);
            if (battle != null)
                ShowBattleTurn();
            else
            {
                boardPanel.SetActive(true);
                UpdateControls();
                EventSystem.current?.SetSelectedGameObject(rollButton.gameObject);
            }
        }

        private bool CanUseCake() => run.CanRoll && !moving &&
            (warriorHealth < HeroMaxHealth || warriorFaith < BoardMaxFaith);

        private bool CanUseHealingScroll()
        {
            if (!run.CanRoll || moving || innStay != null || warriorHealth >= HeroMaxHealth)
                return false;
            return HasRestQuestions(itemQuestionDeck);
        }

        private static void PlacePouchRow(Button button, int slot)
        {
            var rect = (RectTransform)button.transform;
            float top = 0.82f - 0.093f * slot;
            rect.anchorMin = new Vector2(0.07f, top - 0.084f);
            rect.anchorMax = new Vector2(0.93f, top);
        }

        private void CreateLootPanel(Transform screen)
        {
            var panel = AddPanel("Inventory Full", screen, new Vector2(0.13f, 0.17f), new Vector2(0.87f, 0.83f));
            lootPanel = panel.gameObject;
            lootMessage = AddText("Loot choice", panel, new Vector2(0.04f, 0.82f), new Vector2(0.96f, 0.98f));
            replaceButtons = new Button[TreasureInventory.Pool.Length];
            foreach (Treasure item in TreasureInventory.Pool)
                replaceButtons[(int)item] = AddButton("Drop " + item, panel, 0.07f, 0.93f, () => ReplaceLoot(item));
            AddButton("Pass", panel, 0.32f, 0.68f, () => FinishLoot("You left the item behind."), 0.04f, 0.15f);
            lootPanel.SetActive(false);
        }

        private void OfferLoot(Treasure item, string source, System.Action<string> continueAfterLoot = null)
        {
            var next = continueAfterLoot ?? ResumeBoard;
            string name = TreasureInventory.Name(item);
            if (treasures.TryAdd(item))
            {
                next($"{source} Found {name}.");
                return;
            }
            if (treasures.Count(item) > 0)
            {
                next($"{source} Your {name} stack is full. You left the extra copy behind.");
                return;
            }

            offeredLoot = item;
            lootContinuation = next;
            lootMessage.text = $"Found {name}. Drop one entire stack or pass.";
            int slot = 0;
            foreach (Treasure held in TreasureInventory.Pool)
            {
                var button = replaceButtons[(int)held];
                int count = TreasureInventory.IsTreasure(held) == TreasureInventory.IsTreasure(item) ? treasures.Count(held) : 0;
                button.gameObject.SetActive(count > 0);
                if (count == 0)
                    continue;
                PlacePouchRow(button, slot++);
                button.GetComponentInChildren<TMP_Text>(true).text = $"Drop {TreasureInventory.Name(held)} ×{count}";
            }
            boardPanel.SetActive(false);
            lootPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(System.Array.Find(replaceButtons, button => button.gameObject.activeSelf).gameObject);
        }

        private void ReplaceLoot(Treasure oldItem)
        {
            if (offeredLoot is Treasure item && treasures.TryReplaceSet(oldItem, item))
                FinishLoot($"You dropped {TreasureInventory.Name(oldItem)} and took {TreasureInventory.Name(item)}.");
        }

        private void FinishLoot(string result)
        {
            var next = lootContinuation;
            lootContinuation = null;
            offeredLoot = null;
            lootPanel.SetActive(false);
            next?.Invoke(result);
        }

        private (TMP_Text Name, TMP_Text Number, RectTransform Fill) AddFighterStatus(
            string name, Transform parent, Vector2 min, Vector2 max, Color color)
        {
            var card = AddPanel(name + " Status", parent, min, max);
            var image = card.GetComponent<Image>();
            image.color = Color.clear;
            image.raycastTarget = false;
            var plate = AddPanel(name + " nameplate", card, new Vector2(0f, 0f), new Vector2(1f, 0.20f));
            plate.GetComponent<Image>().raycastTarget = false;
            RpgUi.Frame(plate, new Color32(159, 122, 75, 180));
            var title = DockText(name + " Health Label", card, 0.05f, 0.13f, 0.95f, 0.195f, 18f, RpgUi.Ivory);
            var number = DockText(name + " HP", card, 0.05f, 0.02f, 0.52f, 0.079f, 13f, RpgUi.Ivory);
            var fill = Meter(card, name + " Health", 0.05f, 0.09f, 0.95f, 0.12f, color);
            return (title, number, fill);
        }

        private static void SetBarFill(RectTransform fill, float fraction) =>
            fill.anchorMax = new Vector2(Mathf.Clamp01(fraction), 1f);

        private void CreateInnPanel(Transform screen)
        {
            var passages = Resources.Load<TextAsset>("Encounters/RestScriptures");
            restScriptures = passages != null ? JsonUtility.FromJson<RestScriptureCollection>(passages.text)?.passages : null;
            innBackdrop = new GameObject("Inn Illustration", typeof(RectTransform), typeof(RawImage),
                typeof(AspectRatioFitter));
            var backdropRect = (RectTransform)innBackdrop.transform;
            backdropRect.SetParent(screen, false);
            backdropRect.SetAsFirstSibling();
            backdropRect.anchorMin = Vector2.zero;
            backdropRect.anchorMax = Vector2.one;
            backdropRect.offsetMin = backdropRect.offsetMax = Vector2.zero;
            var image = innBackdrop.GetComponent<RawImage>();
            image.texture = Resources.Load<Texture2D>(chapter switch
            {
                BoardChapter.Abraham => "Story/AbrahamWilderness",
                BoardChapter.Jacob => "Story/JacobNight",
                BoardChapter.Noah => "Story/NoahValley",
                _ => "Encounters/RoadsideInn"
            });
            image.raycastTarget = false;
            if (image.texture != null)
            {
                var fitter = image.GetComponent<AspectRatioFitter>();
                fitter.aspectRatio = (float)image.texture.width / image.texture.height;
                fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            }

            innkeeperPortrait = CreateInnkeeperPortrait(screen);

            var panel = AddPanel("Roadside Inn", screen, new Vector2(0.15f, 0.05f), new Vector2(0.85f, 0.34f));
            innPanel = panel.gameObject;
            innMessage = AddText("Inn Message", panel, new Vector2(0.06f, 0.43f), new Vector2(0.94f, 0.95f));
            innButton = AddButton("Inn Continue", panel, 0.27f, 0.73f, AdvanceInn, 0.08f, 0.38f);
            skipWaystationButton = AddButton("Travel onward", panel, 0.52f, 0.85f, FinishRestStop, 0.08f, 0.38f);
            skipWaystationButton.gameObject.SetActive(false);
            innButtonLabel = innButton.GetComponentInChildren<TMP_Text>();
            innCoinButton = AddButton("Pay with the Fish’s Coin", panel, .52f, .95f, UseFishCoin, .08f, .38f);
            innCoinButton.gameObject.SetActive(false);
            CreateWaystationMerchant(screen, panel);
            innPanel.SetActive(false);
            innBackdrop.SetActive(false);
        }

        private GameObject CreateInnkeeperPortrait(Transform screen)
        {
            var frame = new GameObject("Innkeeper Frame", typeof(RectTransform));
            var bounds = (RectTransform)frame.transform;
            bounds.SetParent(screen, false);
            bounds.SetSiblingIndex(innBackdrop.transform.GetSiblingIndex() + 1);
            bounds.anchorMin = new Vector2(0.48f, 0.20f);
            bounds.anchorMax = new Vector2(0.97f, 0.94f);
            bounds.offsetMin = bounds.offsetMax = Vector2.zero;

            var portrait = new GameObject("Innkeeper Portrait", typeof(RectTransform), typeof(RawImage),
                typeof(AspectRatioFitter));
            portrait.transform.SetParent(bounds, false);
            var image = portrait.GetComponent<RawImage>();
            image.texture = Resources.Load<Texture2D>(chapter == BoardChapter.Noah
                ? "PrototypeArt/BoardOverseerFreed" : "Encounters/InnkeeperPortrait");
            image.raycastTarget = false;
            if (image.texture != null)
            {
                var fitter = portrait.GetComponent<AspectRatioFitter>();
                fitter.aspectRatio = (float)image.texture.width / image.texture.height;
                fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            }

            portrait.SetActive(image.texture != null);
            frame.SetActive(false);
            return frame;
        }

        private void CreateEnemyIntro(Transform screen)
        {
            var curtain = AddPanel("Encounter dimmer", screen, Vector2.zero, Vector2.one);
            curtain.GetComponent<Image>().color = new Color32(17, 12, 10, 88);
            enemyIntroPanel = curtain.gameObject;
            var panel = AddPanel("Enemy Introduction", curtain, Vector2.one * 0.5f, Vector2.one * 0.5f);
            panel.sizeDelta = new Vector2(480f, 268f);
            RpgUi.Frame(panel, RpgUi.Gold);
            var portraitBacking = AddPanel("Encounter portrait backing", panel, new Vector2(0.031f, 0.08f), new Vector2(0.345f, 0.92f));
            portraitBacking.GetComponent<Image>().color = RpgUi.Deep;
            RpgUi.Frame(portraitBacking, new Color32(159, 119, 67, 175));

            var frame = new GameObject("Portrait Frame", typeof(RectTransform));
            var frameRect = (RectTransform)frame.transform;
            frameRect.SetParent(panel, false);
            frameRect.anchorMin = new Vector2(0.043f, 0.10f);
            frameRect.anchorMax = new Vector2(0.333f, 0.90f);
            frameRect.offsetMin = frameRect.offsetMax = Vector2.zero;

            var image = new GameObject("Enemy Portrait", typeof(RectTransform), typeof(RawImage),
                typeof(AspectRatioFitter));
            image.transform.SetParent(frameRect, false);
            enemyPortrait = image.GetComponent<RawImage>();
            enemyPortrait.raycastTarget = false;
            image.GetComponent<AspectRatioFitter>().aspectMode = AspectRatioFitter.AspectMode.FitInParent;

            var badge = AddPanel("Encounter badge", panel, new Vector2(0.38f, 0.83f), new Vector2(0.65f, 0.92f));
            badge.GetComponent<Image>().color = new Color32(54, 41, 28, 255);
            RpgUi.Frame(badge, new Color32(150, 113, 68, 180));
            encounterBadge = DockText("Enemy level", badge, 0.06f, 0.04f, 0.94f, 0.96f, 14f, RpgUi.Gold);
            encounterBadge.alignment = TextAlignmentOptions.Midline;
            enemyIntroName = DockText("Enemy Name", panel, 0.38f, 0.63f, 0.96f, 0.82f, 25f, RpgUi.Ivory);
            enemyIntroName.fontStyle = FontStyles.Bold;
            enemyTaunt = DockText("Enemy Taunt", panel, 0.38f, 0.37f, 0.95f, 0.59f, 16f, RpgUi.Muted);
            beginBattleButton = AddButton("Begin Battle", panel, 0.38f, 0.65f, BeginBattle, 0.09f, 0.23f);
            RpgUi.StyleButton(beginBattleButton, primary: true);
            aaronIntroButton = AddButton("Serpent Rod · 6 Faith", panel, .38f, .57f, WeakenEnemy, .24f, .35f);
            netIntroButton = AddButton("Fishing Net", panel, .58f, .75f, () => TryEscape(false), .24f, .35f);
            shoesIntroButton = AddButton("Run · 8 Faith", panel, .76f, .96f, () => TryEscape(true), .24f, .35f);
            aaronIntroButton.gameObject.SetActive(false);
            safePassageButton = AddButton("Use Safe Passage", panel, 0.67f, 0.96f, UseSafePassage, 0.09f, 0.23f);
            safePassageButton.GetComponentInChildren<TMP_Text>().text = "Safe Passage";
            enemyIntroPanel.SetActive(false);
        }

        private static RectTransform AddPanel(string panelName, Transform parent, Vector2 min, Vector2 max)
        {
            var panel = new GameObject(panelName, typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)panel.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            RpgUi.Skin(panel.GetComponent<Image>(), RpgUi.Leather);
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
            var button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            RpgUi.StyleButton(button);
            button.onClick.AddListener(onClick);
            AddText("Label", rect, new Vector2(0.04f, 0.02f), new Vector2(0.96f, 0.98f)).text = label;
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
            label.color = RpgUi.Ivory;
            label.alignment = TextAlignmentOptions.Center;
            label.enableAutoSizing = true;
            label.fontSizeMin = 12f;
            label.fontSizeMax = 20f;
            label.raycastTarget = false;
            return label;
        }
    }
}
