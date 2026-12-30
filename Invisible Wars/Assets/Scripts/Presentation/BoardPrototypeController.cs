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
            public TriviaBattle.SkillResistance[] skillResistances;
        }

        [SerializeField] private Transform hero;
        [SerializeField] private Transform[] spaces;
        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private BibleQuestionBank questionBank;
        [SerializeField] private BoardChapter chapter;
        private HashSet<string> usedQuestions;

        private BoardRun run;
        private BoardPathTiles boardPath;
        private LivingBoard livingBoard;
        private EdenWildlife edenWildlife;
        private AdventureScenery adventureScenery;
        private bool sceneryMovePending;

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (spaces == null || spaces.Length != BoardRun.SpaceCount(chapter))
                return;
            Gizmos.color = new Color(1f, .75f, .38f, .85f);
            for (int i = 0; i < spaces.Length; i++)
            {
                if (spaces[i] == null)
                    continue;
                Gizmos.DrawWireSphere(spaces[i].position, .36f);
                foreach (var exit in BoardRun.Exits((BoardSpace)i, chapter))
                    if (spaces[(int)exit] != null)
                        Gizmos.DrawLine(spaces[i].position, spaces[(int)exit].position);
            }
        }
#endif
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
        private TMP_Text questionClock;
        private Button oilClockButton, girdleClockButton;
        private TMP_Text questionPoints;
        private InputActionMap answerKeys;
        private readonly TMP_Text[] doubtLabels = new TMP_Text[7];
        private readonly Vector2[] doubtRest = new Vector2[7];
        private Button[] answerButtons;
        private TMP_Text battleVitals;
        private TMP_Text enemyHealthLabel, mantleBadge;
        private TMP_Text heroHealthLabel;
        private RectTransform combatFaithFill;
        private TMP_Text faithChange;
        private TriviaBattle displayedBattle;
        private int displayedFaith;
        private float faithCueSeconds;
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
        private Button saveFaithButton;
        private Button battleResetButton;
        private Button continueBoardButton;
        private Button shieldButton;
        private Button takeHitButton;
        private TriviaBattle battle;
        private TriviaBattle warnedEncounter;
        private int warnedRound;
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
        private BibleQuestion[] boardFallbackQuestions;
        private QuestionDeck boardFallbackDeck;
        private readonly AnswerChoice[] displayedChoices = new AnswerChoice[7];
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
        private Button classActionsTab, classPassivesTab, classBioTab;
        private ScrollRect classSkillScroll;
        private enum ClassPreview { Actions, Passives, Bio }
        private ClassPreview classPreview;
        private RawImage occupationPortrait;
        private Button pouchButton;
        private GameObject pouchPanel;
        private Button boardPouchButton;
        private Button safePassageButton;
        private GameObject lootPanel;
        private TMP_Text lootMessage;
        private Button[] replaceButtons;
        private Treasure? offeredLoot;
        private System.Action<string> lootContinuation;
        private bool healingScroll;
        private double questionTime;
        private bool timedCounter;
        private double counterElapsed;
        private double AnswerClock => constructFighting ? 0 : counterElapsed;
        private int litTimerDots;

        public void Configure(Transform heroMarker, Transform[] boardSpaces, TMP_FontAsset boardFont,
            BoardChapter boardChapter = BoardChapter.Genesis)
        {
            hero = heroMarker;
            spaces = boardSpaces;
            font = boardFont;
            chapter = boardChapter;
        }

        [Header("Cinematic title")]
        [SerializeField] string titleTagline="The battle is unseen. The consequences are eternal.";
        [SerializeField] ThresholdAudio.Levels titleMix=new();
        StartupLoadingView titleGate;
        // History upgrades and the crossing must see the same catalog and ordering.
        private BibleQuestionBank[] adventureBanks;
        private BibleQuestionBank[] AdventureBanks => adventureBanks ??= Resources.LoadAll<BibleQuestionBank>(string.Empty);
        private bool initializationComplete;
        private IEnumerator Start()
        {
            bool prepared=false;
            StartupLoadingView loading=null;
            try
            {
                if(chapter==BoardChapter.Genesis&&nextChapterEntry==null&&!resumeCheckpoint&&!constructFighting)
                {
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
                    if(!ConstructPlayer)
#endif
                    {
                        titleGate=loading=StartupLoadingView.Create(transform,font,titleTagline,reduceStoryMotion,titleMix);
                        var requests=loading.LoadArtwork();
                        while(requests.MoveNext())yield return requests.Current;
                        loading.SetStatus("adventure content");
                    }
                }
#if UNITY_EDITOR
            var startupWatch=System.Diagnostics.Stopwatch.StartNew();
            void StartupSample(string phase){Debug.Log($"Genesis startup phase {phase}: {startupWatch.Elapsed.TotalMilliseconds:F1} ms");startupWatch.Restart();}
#endif
            boardCamera = Camera.main;
            var bank = questionBank != null ? questionBank : Resources.Load<BibleQuestionBank>(ChapterQuestionBank(chapter));
            if (bank == null && chapter == BoardChapter.Joseph)
                bank = Resources.Load<BibleQuestionBank>("Jacob Questions");
            questions = bank != null ? bank.GetReviewedQuestions() : System.Array.Empty<BibleQuestion>();
            var broaderBank = Resources.Load<BibleQuestionBank>("Bible-wide Item Questions");
            itemQuestions = broaderBank != null ? broaderBank.GetReviewedQuestions() : System.Array.Empty<BibleQuestion>();
            var fallbackBank = Resources.Load<BibleQuestionBank>("Bible-wide Fallback Questions");
            boardFallbackQuestions = (fallbackBank?.GetReviewedQuestions() ?? System.Array.Empty<BibleQuestion>())
                .Concat(itemQuestions).ToArray();
            if(loading)adventureBanks=loading.TakeBanks();
            var allBanks=AdventureBanks;
            chapterFormats = questions.Where(q => q.Format != QuestionFormat.MultipleChoice).ToArray();
            generalFormats = boardFallbackQuestions.Where(q => q.Format != QuestionFormat.MultipleChoice).ToArray();
            questions = questions.Where(q => q.Format == QuestionFormat.MultipleChoice).ToArray();
            itemQuestions = itemQuestions.Where(q => q.Format == QuestionFormat.MultipleChoice).ToArray();
            boardFallbackQuestions = boardFallbackQuestions.Where(q => q.Format == QuestionFormat.MultipleChoice).ToArray();
            archiveQuestions = allBanks.Where(b => b.name != "Crossing Reserve Questions")
                .SelectMany(b => b.GetReviewedQuestions()).Where(q => q.Format == QuestionFormat.MultipleChoice).ToArray();
            if (chapter is BoardChapter.Abraham or BoardChapter.Jacob)
                LoadAbrahamReview(Resources.Load<BibleQuestionBank>(ChapterQuestionBank(BoardChapter.Genesis)));
            itemQuestions = allBanks.SelectMany(b => b.GetReviewedQuestions())
                .Where(q => q.Format == QuestionFormat.MultipleChoice).ToArray();
            InitializeStoryPool(allBanks);
#if UNITY_EDITOR
            StartupSample("content");
#endif
            if(loading){loading.SetStatus("campaign audio");yield return null;}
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
            encounterSeed = UseFixtureSeed ? 33 + fixtureSeedIndex : chapterEntry?.EncounterSeed ?? Random.Range(0, int.MaxValue);
            prototypeAudio = gameObject.AddComponent<PrototypeAudio>();
            prototypeAudio.Initialize(chapter);
            if(loading)loading.Bind(prototypeAudio);
#if UNITY_EDITOR
            StartupSample("audio");
#endif
            if(loading){loading.SetStatus("the campaign menus");yield return null;}
#if NOAH_WEAPON_TRIAL
            if (chapter == BoardChapter.Noah) occupation = trialHero;
#endif
            {
                var roads=gameObject.AddComponent<AdventureRoads>();roads.Initialize(spaces,chapter);
                gameObject.AddComponent<AdventureEnvironment>().Initialize(roads);
                adventureScenery=gameObject.AddComponent<AdventureScenery>();adventureScenery.Initialize(roads,spaces);
                if(chapter==BoardChapter.Wilderness)
                    adventureScenery.ApplyTerrain(transform.Find("Illustrated Board Terrain").GetComponent<SpriteRenderer>());
            }
            var controls=CreateControls(loading!=null);
            while(controls.MoveNext())yield return controls.Current;
#if UNITY_EDITOR
            StartupSample("scenery-and-controls");
#endif
            if(loading){loading.SetStatus("the adventure map");yield return null;}
            if (BoardRun.UsesExploration(chapter)) InitializeEdenMap();
            boardPath = GetComponent<BoardPathTiles>() ?? gameObject.AddComponent<BoardPathTiles>();
            boardPath.Initialize(spaces, chapter);
            boardActors = gameObject.AddComponent<BoardActors>();
            boardActors.Initialize(hero, spaces, font, chapter, () => MenuIsOpen, () => reduceStoryMotion);
            boardActors.SetOccupation(occupation, EquippedCombatClip);
#if UNITY_EDITOR
            StartupSample("map-and-actors");
#endif
            ResetBoard();
            initializationComplete=true;
            prepared=!loading;
            if (constructFighting) { StartConstructBattle(); yield break; }
            if (!loaded && (chapterEntry != null || chapter == BoardChapter.Wilderness))
                SaveBoardStart();
            if (loaded && chapter == BoardChapter.Joseph && josephProgress.revealed)
                ShowJosephHousehold();
            else if (loaded)
                EventSystem.current?.SetSelectedGameObject(rollButton.gameObject);
            else if (chapter == BoardChapter.Genesis)
            {
                if(loading)
                {
                    boardPanel.SetActive(false);
                    HideBoardRenderers();
                    prepared=true;
                    loading.Complete(()=>
                    {
                        ShowTitle();
                        titleGate.PlaceBehind(occupationBackdrop,mainTitleMenu);
                    });
                }
                else ShowTitle();
            }
            else
            {
                boardPanel.SetActive(false);
                HideBoardRenderers();
                StartStory(epilogue: false);
            }
#if NOAH_WEAPON_TRIAL
            if (chapter == BoardChapter.Noah) StartCoroutine(OpenWeaponTrial());
#endif
#if UNITY_EDITOR
            StartupSample("reset-and-menu");
#endif
            }
            finally{if(loading&&!prepared)loading.Failed();}
        }

        private void LateUpdate()
        {
            if(!initializationComplete||titleGate&&titleGate.Blocking)return;
            UpdateItemsShortcut();
            TickElior();
            TickAngels();
            UpdateIdolAtmosphere();
            if(tactics!=null){TacticalTick();return;}
            if (boardCamera != null && boardCamera.orthographic &&
                (edenTiles == null || !boardPanel.activeInHierarchy || storyRunning || onBattleStage))
                boardCamera.orthographicSize = chapter == BoardChapter.Wilderness ? Mathf.Max(3.65f,5.6f/boardCamera.aspect) : Mathf.Max(5f, 8.15f / boardCamera.aspect);
            prototypeAudio?.SetBoardMap(!storyRunning && !betweenBoards && !seaSequence &&
                (occupationBackdrop == null || !occupationBackdrop.activeSelf) &&
                (innBackdrop == null || !innBackdrop.activeSelf) && !creditsPanel.activeSelf, seaSequence);
            UpdateLayoutSettings();
            MaintainExitMenuFocus();
            MaintainAdvancementFocus();
            AnnouncePendingAdvancement();
            RefreshSiege();
            UpdateEffectRows();
            UpdateHeldRoll();
            RefreshMapActions();
            UpdateCombatTooltip();
            if (battleStage != null)
            {
                if (onBattleStage && battle?.ScanActive == true && !battle.IsFinished)
                    battleStage.ShowScanLock(reduceStoryMotion);
                else
                    battleStage.ClearScanLock();
            }
            UpdateHedgeVisual();
            UpdateVitalsCues();
            UpdateMapPointer();
            UpdateRoutePresentation();
            AnimateMapEffect();
            PositionTrapMarkers();
            UpdateMosesScene();
            if (race != null) UpdateWildView();
            if (edenTiles != null) UpdateEdenMap();
            if (run != null && nightTerrain != null)
            {
                if (sceneryMovePending && !moving && battle?.IsPickpocket != true && run.RemainingSteps == 0)
                {
                    run.CompleteBoardMove();
                    boardActors.ShowNightWatch(run.Encounters);
                    sceneryMovePending = false;
                }
                UpdateNightLight();
                if(battle==null&&!onBattleStage&&!moving&&!storyRunning&&!MenuIsOpen&&!AdvancementOpen&&trivia==null&&
                    (pouchPanel==null||!pouchPanel.activeSelf)&&(boardEffectPrompt==null||!boardEffectPrompt.activeSelf)&&boardPanel.activeInHierarchy){
                    if(run.ResolveDarknessTurn())boardActors.ShowNightWatch(run.Encounters);
                }
                UpdateThiefChase();
                edenWildlife?.Tick(boardPanel.activeInHierarchy && !onBattleStage, MenuIsOpen || storyRunning || AdvancementOpen || (pouchPanel != null && pouchPanel.activeSelf), reduceStoryMotion, nightTerrain.color, Time.deltaTime, Camera.main);
                livingBoard?.Tick(boardPanel.activeInHierarchy && !MenuIsOpen && !storyRunning && !AdvancementOpen &&
                    (pouchPanel == null || !pouchPanel.activeSelf), reduceStoryMotion, hero.position,
                    Time.deltaTime, prototypeAudio.MusicMuted ? 0f : prototypeAudio.MusicVolume);
            }
            if (storyRunning && storyPanel.activeInHierarchy)
            {
                RefreshStoryLayout();
                TickStoryScan();
            }
        }

        private void RollDie()
        {
            if (BeginHeldRoll())
                CommitHeldRoll();
        }

        private IEnumerator RollThenWalk(int result) => RollThenWalkExtended(result, 0);

        private IEnumerator RollThenWalkExtended(int result, int bonus, int heldSecond = 0, bool? previewSlowed = null,
            float? heldSeconds = null)
        {
            if (race != null)
            {
                yield return RunWilderness(result, bonus, heldSeconds);
                yield break;
            }
            moving = true;
            message.text = "Rolling…";
            UpdateControls();
            yield return CheckBoardFear();
            while (MenuIsOpen) yield return null;
            int first = result;
            int second = 0;
            if (boardEffects.Bane == BoardBane.Slowed && (previewSlowed ?? Random.Range(0, 100) < run.WorldChance(30)))
            {
                second = heldSecond > 0 ? heldSecond : Random.Range(1, 7);
                result = Mathf.Min(first, second);
            }
            result += bonus;
            hornMoving = bonus > 0;
            if (!run.TryRoll(result, freezeNextPatrols, extended: hornMoving))
            {
                prototypeArt.EndDiceShake();
                moving = false;
                UpdateControls();
                yield break;
            }
            freezeNextPatrols = false;
            sceneryMovePending = true;
            if (chapter == BoardChapter.Moses) mosesMovePending = true;
            string note = second > 0 ? $"Slowed · dice {first} and {second}. Using {Mathf.Min(first, second)}. "
                : $"Rolled {first}. ";
            if (bonus > 0)
                note += $"With +{bonus}, move {result} spaces. ";
            yield return prototypeArt.RollDice(first, second, reduceStoryMotion, () => message.text = note.TrimEnd(),
                heldSeconds);
            if (!BoardRun.UsesExploration(chapter)) yield return PresentPatrolMove();
            if (run.BearerAtHero)
            {
                run.FinishMovement();
                moving = false;
                StartBattle(run.Idol.Bearer);
                yield break;
            }
            if (BoardRun.UsesExploration(chapter) && run.Encounters.At(run.Position) is BoardEncounter interceptor)
            {
                run.FinishMovement();
                moving = false;
                StartBattle(interceptor);
                yield break;
            }
            if (chapter == BoardChapter.Moses)
            {
                var chariot = run.Encounters.At(run.Position);
                if (chariot?.IsPatrol == true)
                {
                    run.FinishMovement();
                    mosesMovePending = false;
                    moving = false;
                    StartBattle(chariot);
                    yield break;
                }
                PlanMosesVolley();
            }
            yield return Walk(note);
        }

        private void ChooseRoute(BoardSpace route)
        {
            if (!moving && !MenuIsOpen && !AdvancementOpen && boardPanel.activeInHierarchy && run.TryChooseRoute(route))
            {
                if (run.RemainingSteps > 0) StartCoroutine(Walk(string.Empty));
                else ResumeBoard("Route chosen. Roll to continue.");
            }
        }

        private void ChooseRouteAt(int index)
        {
            if (edenChestOffer) { ResolveEdenChestChoice(index == 0); return; }
            if (race != null && wildChoosing) { wildChoice = index; return; }
            if (run.NeedsRoute)
                ChooseRoute(run.TravelOptions[index]);
        }

        private void UpdateRoutePresentation()
        {
            if (boardPath == null || moving || run == null || edenChestOffer)
                return;
            bool choosing = run.NeedsRoute && boardPanel.activeInHierarchy && !MenuIsOpen && !AdvancementOpen;
            if (BoardRun.UsesExploration(chapter))
            {
                UpdateEdenPlanner(choosing && !storyRunning && !onBattleStage && !pouchPanel.activeSelf && trivia == null);
                return;
            }
            int focus = -1, tile = -1;
            if (choosing)
            {
                var selection = EventSystem.current?.currentSelectedGameObject;
                focus = selection == upperButton.gameObject ? 0 : selection == lowerButton.gameObject ? 1 : -1;
                var mouse = Mouse.current;
                if (mouse != null && boardCamera != null)
                {
                    Vector2 pointer = mouse.position.ReadValue();
                    if (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)upperButton.transform, pointer))
                        focus = 0;
                    else if (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)lowerButton.transform, pointer))
                        focus = 1;
                    else if (EventSystem.current?.IsPointerOverGameObject() != true)
                    {
                        var exits = run.TravelOptions;
                        Vector2 world = boardCamera.ScreenToWorldPoint(pointer);
                        for (int i = 0; i < exits.Count; i++)
                            if (boardPath.Contains(exits[i], world))
                                focus = tile = i;
                    }
                }
                if (tile >= 0 && mapClickReleased)
                {
                    ChooseRouteAt(tile);
                    return;
                }
            }
            boardPath.SetRoute(run.Position, choosing, focus, choosing ? run.TravelOptions : null);
        }

        private IEnumerator Walk(string rollMessage, BoardSpace[] route = null)
        {
            moving = true;
            message.text = rollMessage + "Moving…";
            UpdateControls();
            boardPath.SetRoute(run.Position, false, -1);

            int routeIndex = 0;
            while (run.RemainingSteps > 0)
            {
                if (route != null)
                {
                    if (routeIndex >= route.Length || !run.TryChooseRoute(route[routeIndex])) break;
                    routeIndex++;
                }
                bool passing = route != null && routeIndex < route.Length;
                if (!run.TryStep(out BoardSpace destination, mosesArmed, run.Explores)) break;
                declinedEdenChest = false;
                SyncAltar();
                yield return boardActors.MoveHero(spaces[(int)destination].position);
                if (run.Explores)
                {
                    run.AdvanceEdenTime(60);
                    run.RevealEdenArrival();
                    var occupant = run.Encounters.At(destination);
                    if (occupant?.IsPatrol != true && destination != BoardSpace.Boss && !(chapter == BoardChapter.Moses && ExodusRoute.Protected(destination)))
                    {
                        if (firstEdenTravelHour)
                        {
                            run.Encounters.EdenMoves.Clear();
                            run.Encounters.ChariotMoves.Clear();
                            if (run.EdenMinutes / 60 % 2 == 0)
                                run.Encounters.WanderEden(destination, run.ChestSpaces, run.AltarStages > 0 ? run.AltarSpace : (BoardSpace?)null, run.AtNight);
                        }
                        else run.MoveEdenHour(false);
                        yield return PresentPatrolMove();
                    }
                    firstEdenTravelHour = false;
                    if (run.Encounters.At(destination)?.IsPatrol == true) run.FinishMovement();
                }
                boardPath.SetRoute(destination, false, -1);
                while (MenuIsOpen) yield return null;
                livingBoard?.Arrive(destination);
                ShowLocation(destination);
                if (!ApplyBoardStep(destination)) yield break;
                if (recoveryLabel && run.AtNight && destination == recoverySpace)
                    yield return RecoverNightItem();
                if (VolleyDue)
                {
                    yield return FireMosesVolley();
                    if (InMosesQuiz) yield break;
                }
                if (BeginNightTheft(destination))
                    yield break;
                if (chapter is BoardChapter.Abraham or BoardChapter.Jacob)
                    yield return ShowAbrahamClue(destination);
                if (chapter == BoardChapter.Jacob && destination == BoardSpace.JabbokBank && !angelTrialAttempted)
                {
                    moving = false;
                    OfferAngelTrial();
                    yield break;
                }
                if (chapter == BoardChapter.Moses && HandleMosesArrival(destination))
                    yield break;
                var encounter = run.Encounters.At(destination);
                if (run.BearerAtHero && run.Idol.Standing) { encounter = run.Idol.Bearer; run.FinishMovement(); }
                if (encounter != null && mosesArmed && !(run.BearerAtHero && run.Idol.Standing))
                {
                    yield return SweepEnemy(encounter);
                    encounter = null;
                }
                if (encounter != null && jawboneArmed)
                {
                    jawboneArmed = false;
                    if (warriorFaith >= 8)
                    {
                        PayBoardFaith(8);
                        jawboneHit = true;
                        run.FinishMovement();
                        if (VolleyDue)
                        {
                            yield return FireMosesVolley();
                            if (InMosesQuiz) { jawboneHit = false; yield break; }
                        }
                    }
                }
                bool ambushed = !BoardRun.UsesExploration(chapter) && boardEffects.Bane == BoardBane.Fear && encounter != null &&
                    run.RemainingSteps > 0 && Random.Range(0, 100) < run.WorldChance(20);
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

                if (run.SiegeReady && encounter == null && destination != BoardSpace.Boss)
                {
                    moving = false;
                    OpenSiege();
                    yield break;
                }
                if (destination == BoardSpace.Boss || (encounter != null && run.RemainingSteps == 0))
                {
                    moving = false;
                    mosesArmed = hornMoving = jawboneArmed = false;
                    FinishMosesMove();
                    StartBattle(encounter);
                    yield break;
                }
                if (BoardRun.UsesExploration(chapter) && destination == BoardSpace.Inn && encounter == null)
                {
                    moving = false;
                    edenPausedRoute = passing ? route.Skip(routeIndex).ToArray() : null;
                    PromptEdenInn();
                    yield break;
                }
                if (run.EdenChestAvailable && encounter == null)
                {
                    moving = false;
                    edenPausedRoute = passing ? route.Skip(routeIndex).ToArray() : null;
                    PromptEdenChest();
                    yield break;
                }
            }

            moving = false;
            if (run.RemainingSteps == 0)
            {
                mosesArmed = hornMoving = jawboneArmed = false;
                FinishMosesMove();
            }
            if (BoardRun.UsesExploration(chapter) && run.NeedsRoute)
            {
                message.text = $"{rollMessage}Plan a route or double-click a space to travel there. Moves left: {run.RemainingSteps}.";
                UpdateControls();
                yield break;
            }
            if (TryResolveLandmark(rollMessage))
                yield break;
            if (run.NeedsRoute)
            {
                message.text = run.RemainingSteps == 0 ? "Choose a road for your next roll." : $"{rollMessage}Choose a route. Moves left: {run.RemainingSteps}.";
            }
            else
            {
                message.text = rollMessage + (run.IsJunction && !BoardRun.UsesExploration(chapter) ? "At a fork. Roll again to choose a route." : "Roll the die to continue.");
            }

            UpdateControls();
            if (run.NeedsRoute)
                EventSystem.current?.SetSelectedGameObject(upperButton.gameObject);
        }

        private CampaignLoot campaignLoot;
        private bool bossRewardResolved;

        private bool TryResolveLandmark(string arrival)
        {
            if (TryLandOnTrap())
                return true;
            if (chapter == BoardChapter.Joseph && TryJosephConversation())
                return true;
            if (run.TryResolveDeception())
            {
                StartCoroutine(ResolveDeception());
                return true;
            }
            if (BoardRun.UsesExploration(chapter) && run.Position == BoardSpace.Inn)
            {
                PromptEdenInn();
                return true;
            }
            if (run.Position == BoardSpace.Inn && run.LandedExactly)
            {
                PromptEdenInn();
                return true;
            }
            if (run.EdenChestAvailable && !declinedEdenChest)
            {
                PromptEdenChest();
                return true;
            }
            if (!BoardRun.UsesExploration(chapter) && run.TryClaimCache())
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
            if (run != null && !TryRestartQuestionHistory()) return;
            if(tactics!=null)ClearFormation();
            StopItemRecovery();
            CancelHeldRoll();
            CancelMapGesture();
            mapCameraCenter = null;
            slowedPreview = null;

            battle = null;
            if (battlePanel != null)
            {
                battlePanel.SetActive(false);
                battleVitals.transform.parent.gameObject.SetActive(false);
                CloseBattleView();
            }

            boardPanel.SetActive(true);
            edenPlan.Clear();
            edenPreparedRoll = -1;
            edenRecoveryRoll = -1;
            edenPausedRoute = null;
            declinedEdenChest = false;
            edenChestOffer = chestTrapReward = false;
            edenZoom = EdenZoomLevels.Length-1;
            run = new BoardRun(encounterSeed, chapter, chapterEntry?.Score ?? 0,
                BoardRun.UsesExploration(chapter) ? (int?)Random.Range(0, int.MaxValue) : null);
            prayer ??= chapterEntry?.Prayer ?? new PrayerProgress();
            attemptFaith = 0;
            RestoreJosephDialogue();
            campaignLoot = new CampaignLoot(occupation, chapterEntry?.LootProgress ?? default);
            bossRewardResolved = false;
            victoryRolled = victoryClaimed = false;
            if (clearPanel) clearPanel.SetActive(false);
            ResetBoardEffects();
            merchantStock = sanctuaryStock = waystationStock = null;
            campArmorBought = false;
            visitingSanctuary = false;
            if (sanctuary) sanctuary.SetActive(false);
            usedQuestions = new HashSet<string>(System.StringComparer.Ordinal);
            if (chapterEntry != null)
                usedQuestions.UnionWith(chapterEntry.UsedQuestions);
            RestoreQuestionHistory();
            questionDeck = new QuestionDeck(questions, new System.Random(Random.Range(0, int.MaxValue)), usedQuestions);
            ResetAbrahamReview();
            var themedIds = new HashSet<string>(questions.Concat(abrahamReviewQuestions ?? System.Array.Empty<BibleQuestion>())
                .Select(question => question.Id), System.StringComparer.Ordinal);
            boardFallbackDeck = new QuestionDeck(boardFallbackQuestions.Where(question => !themedIds.Contains(question.Id)),
                new System.Random(Random.Range(0, int.MaxValue)), usedQuestions);
            ResetFormatDecks(themedIds);
            itemQuestionDeck = new QuestionDeck(itemQuestions,
                new System.Random(Random.Range(0, int.MaxValue)), usedQuestions);
            treasures = chapterEntry?.Inventory.Copy() ?? new TreasureInventory();
            treasures.Configure(run.HeroLevel, occupation);
            gear = chapterEntry?.Gear ?? default(HeroGear).WithLoadout(gear.Loadout);
            if (occupation is HeroOccupation.ProdigalSon or HeroOccupation.FutureWarrior or HeroOccupation.Psalmist or HeroOccupation.Watchman) boardActors?.SetOccupation(occupation, EquippedCombatClip);
            skillPulsePending = giftPulsePending = false;
            firstAdvancedSkill = chapterEntry?.FirstAdvancedSkill ?? AdvancedSkill.None;
            if(occupation==HeroOccupation.ProdigalSon)run.Angels=(chapterEntry?.Angels??new AngelCheckpoint()).Restore(run.HeroLevel);
            spiritGift = chapterEntry?.SpiritGift ?? SpiritGift.None;
            locationLabel.text = string.Empty;
            ShowLocation(BoardSpace.Start);
            leadershipVictories.Clear();
            if (chapterEntry?.LeadershipVictories != null) leadershipVictories.UnionWith(chapterEntry.LeadershipVictories);
            faithBlessing = chapterEntry?.FaithBlessing ?? 0;
            hipInjury = chapterEntry?.HipInjury ?? false;
            pendingTrialHealth = 0;
            angelTrialAttempted = faithBlessing > 0;
            warriorHealth = chapterEntry?.Health ?? HeroMaxHealth;
            warriorFaith = chapterEntry?.Faith ?? (occupation == HeroOccupation.Watchman ? 5 : occupation == HeroOccupation.Psalmist ? 6 : occupation == HeroOccupation.ProdigalSon ? 1 : 0);
            LogGenesis("board-start", $"silver={campaignLoot.Silver}");
#if NOAH_WEAPON_TRIAL
            if (chapter == BoardChapter.Noah) PrepareEquipmentTrial();
#endif
            prototypeArt.ResetBoard();
            if (BoardRun.UsesExploration(chapter)) prototypeArt.PlaceExplorationChests(run,spaces);
            edenPaidStay = edenTimeOnlyStay = false;
            hero.position = spaces[(int)BoardSpace.Start].position;
            boardActors.Reset(run.Encounters);
            boardPath.ResetRoute();
            ResetMoses();
            sceneryMovePending = false;
            ResetNightBoard();
            if (TravelingIdol.BaseChance(chapter) > 0) PrepareIdolLandscape(nightTerrain);
            if (edenWildlife != null)
            {
                edenWildlife.gameObject.SetActive(false);
                Destroy(edenWildlife.gameObject);
                edenWildlife = null;
            }
            if (BoardRun.UsesExploration(chapter))
            {
                var wildlife = new GameObject("Eden habitat wildlife");
                wildlife.transform.SetParent(transform, false);
                edenWildlife = wildlife.AddComponent<EdenWildlife>();
                edenWildlife.Initialize(GetComponent<AdventureEnvironment>(), encounterSeed);
            }
            if (livingBoard != null)
            {
                livingBoard.gameObject.SetActive(false);
                Destroy(livingBoard.gameObject);
            }
            if (chapter == BoardChapter.Wilderness) ResetWilderness();
            else if (chapter != BoardChapter.Moses)
            {
                var ground = nightTerrain;
                ground.color = Color.white;
                var scenery = new GameObject("Living board scenery");
                scenery.transform.SetParent(transform, false);
                livingBoard = scenery.AddComponent<LivingBoard>();
                livingBoard.Setup(chapter, spaces, encounterSeed);
            }
            message.text = RestoreIdolPlaytest() ? "Idol UI test: the idol is active. Roll to approach its bearer." : "Roll the die to begin.";
            UpdateControls();
        }

        private void UpdateControls()
        {
            UpdateBoardDock();
            RefreshEdenPlanButtons();
            RefreshBoardAdvancement();
            if (edenChestOffer)
            {
                rollButton.gameObject.SetActive(false);
                boardPouchButton.gameObject.SetActive(false);
                upperButton.gameObject.SetActive(true);
                lowerButton.gameObject.SetActive(true);
                upperButton.interactable = lowerButton.interactable = true;
                upperButton.GetComponentInChildren<TMP_Text>(true).text = "Stop and search";
                lowerButton.GetComponentInChildren<TMP_Text>(true).text = "Keep walking";
                return;
            }
            if (boardPouchButton != null)
                boardPouchButton.gameObject.SetActive(!moving && run.CanRoll);
            rollButton.gameObject.SetActive(!run.NeedsRoute);
            rollButton.interactable = !moving && run.CanRoll && EdenPatrolReady;
            bool showDirections = !BoardRun.UsesExploration(chapter) && !moving && run.NeedsRoute;
            upperButton.gameObject.SetActive(showDirections);
            lowerButton.gameObject.SetActive(showDirections);
            if (run.NeedsRoute && chapter == BoardChapter.Noah)
            {
                bool atStream = run.Position == BoardSpace.BrokenCrossing;
                upperButton.GetComponentInChildren<TMP_Text>(true).text = atStream ? "Follow the bank" : "Stream Path · Longer";
                lowerButton.GetComponentInChildren<TMP_Text>(true).text = atStream ? "Check the cache" : "Pitch Store · Dangerous";
            }
            UpdateAbrahamControls();
            UpdateFieldActions();
            UpdateJosephTalk();
            if (run.NeedsRoute && chapter == BoardChapter.Jacob)
            {
                upperButton.GetComponentInChildren<TMP_Text>(true).text = "Riverside Pasture";
                lowerButton.GetComponentInChildren<TMP_Text>(true).text = "Guarded Ravine";
            }
            if (run.NeedsRoute && chapter == BoardChapter.Moses)
            {
                upperButton.GetComponentInChildren<TMP_Text>(true).text = "Rocky Ridge | Shorter, exposed";
                lowerButton.GetComponentInChildren<TMP_Text>(true).text = "Reed Road | Longer, sheltered";
            }
            if (race != null) WildControls();
            if (run.NeedsRoute && chapter == BoardChapter.Joseph)
            {
                upperButton.GetComponentInChildren<TMP_Text>(true).text = "Exposed Fields · Rest";
                lowerButton.GetComponentInChildren<TMP_Text>(true).text = "Rocky Ravine · Treasure";
            }
        }

        private IEnumerator CreateControls(bool staged)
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
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = .5f;

            CreateBoardDock(screen.transform);
            if(staged)yield return null;
            var rect = (RectTransform)boardPanel.transform;
            if (chapter == BoardChapter.Genesis)
                CreateOccupationPanel(screen.transform);
            if (TravelingIdol.BaseChance(chapter) > 0) CreateIdolPresentation(screen.transform);
            CreateStoryPanel(screen.transform);
            CreateCredits(screen.transform);
            if(staged)yield return null;
            CreateCampaignControls(screen.transform, rect);
            CreateJosephDialogue(screen.transform, rect);

            if (questions.Length > 0 || archiveQuestions.Length > 0 || boardFallbackQuestions.Length > 0)
            {
                CreateQuestionPanel(screen.transform);
                CreateBattlePanel(screen.transform);
                if (chapter == BoardChapter.Moses) journeyPanel = CampaignPage(screen.transform, LayoutPart.Journey);
                if(staged)yield return null;
                CreateCombatReview(screen.transform);
                CreatePouch(screen.transform);
                if(staged)yield return null;
                CreateLootPanel(screen.transform);
                CreateRewardPanel(screen.transform);
                CreateClearPanel(screen.transform);
                CreateBoardEffects(screen.transform);
                CreateFieldActions(screen.transform, rect);
                boardPouchButton = AddButton("Items [I]", rect, 0.632f, 0.746f, ShowPouch, DockButtonBottom, DockButtonTop);
                RpgUi.Icon(boardPouchButton, "pouch");
                CreateEnemyIntro(screen.transform);
                if(staged)yield return null;
                CreateInnPanel(screen.transform);
                if (chapter == BoardChapter.Jacob)
                    CreateAngelOffer(screen.transform);
                battleStage = gameObject.AddComponent<BattleStage>();
                battleStage.Initialize(screen.transform, prototypeAudio, () => MenuIsOpen);
                if(staged)yield return null;
            }

            prototypeArt = gameObject.AddComponent<PrototypeArt>();
            prototypeArt.Initialize(spaces[(int)BoardSpace.Treasure], spaces[(int)BoardSpace.Inn], prototypeAudio, () => MenuIsOpen);
            if(staged)yield return null;
            if (questionPanel != null)
            {
                CreateSkillAndGiftControls(screen.transform, rect);
                CreateMapActions(rect);
                CreateTrapControls(screen.transform);
            }
            CreateItemPresentation(screen.transform);
            CreateDamageCues(screen.transform);
            CreateExitMenu((RectTransform)screen.transform);
        }

        private void CreateOccupationPanel(Transform screen)
        {
            var cover = AddPanel("Title Background", screen, Vector2.zero, Vector2.one);
            occupationBackdrop = cover.gameObject;

#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
            if (ConstructPlayer)
            {
                SetStoryImage(AddStoryImage(cover), Resources.Load<Texture2D>("Threshold/Prologue"));
                CreateConstructMenu(cover);
                occupationBackdrop.SetActive(false);
                return;
            }
#endif
            var panel = AddPanel("Hero Classes", cover, new Vector2(0.11f, 0.07f), new Vector2(0.89f, 0.80f));
            AddText("Choose Class", panel, new Vector2(0.05f, 0.85f), new Vector2(0.34f, 0.97f)).text = "Choose your class";
            occupationChoices = new Button[System.Enum.GetValues(typeof(HeroOccupation)).Length];
            foreach (HeroOccupation heroClass in new[]{HeroOccupation.FutureWarrior,HeroOccupation.BibleScholar,HeroOccupation.Archaeologist,HeroOccupation.Minister,HeroOccupation.ProdigalSon,HeroOccupation.Psalmist,HeroOccupation.Watchman})
            {
                float top = 0.84f - (int)heroClass * 0.092f;
                occupationChoices[(int)heroClass] = AddButton(HeroOccupations.Name(heroClass), panel,
                    0.05f, 0.34f, () => PreviewOccupation(heroClass), top - 0.081f, top);
            }
            var details = AddPanel("Class details", panel, new Vector2(0.38f, 0.20f), new Vector2(0.95f, 0.95f));
            details.GetComponent<Image>().color = RpgUi.Deep;
            RpgUi.Frame(details, new Color32(166, 122, 72, 155));
            occupationSummary = AddText("Class summary", details, new Vector2(0.05f, 0.81f), new Vector2(0.75f, 0.98f));
            occupationSummary.alignment = TextAlignmentOptions.MidlineLeft;
            classActionsTab = AddButton("Actions", details, .05f, .25f, () => SetClassPreview(ClassPreview.Actions), .68f, .80f);
            classPassivesTab = AddButton("Passives & Growth", details, .27f, .66f, () => SetClassPreview(ClassPreview.Passives), .68f, .80f);
            classBioTab = AddButton("Bio", details, .72f, .95f, () => SetClassPreview(ClassPreview.Bio), .68f, .80f);
            CreateClassSkillScroll(details);
            var portraitFrame = new GameObject("Class sprite frame", typeof(RectTransform)).GetComponent<RectTransform>();
            portraitFrame.SetParent(details, false);
            portraitFrame.anchorMin = new Vector2(0.67f, 0.16f);
            portraitFrame.anchorMax = new Vector2(0.99f, 0.65f);
            portraitFrame.offsetMin = portraitFrame.offsetMax = Vector2.zero;
            occupationPortrait = new GameObject("Class sprite", typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter))
                .GetComponent<RawImage>();
            occupationPortrait.transform.SetParent(portraitFrame, false);
            occupationPortrait.GetComponent<AspectRatioFitter>().aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            occupationPortrait.raycastTarget = false;
            previewOriginButton = AddButton("Watch origin", details, .674f, .97f, PreviewHeroStory, .035f, .153f);
            AddButton("Begin story", panel, 0.60f, 0.95f, () => SelectOccupation(previewOccupation), 0.04f, 0.15f);
            CreateSaveControls(panel, cover);
            occupationBackdrop.SetActive(false);
        }

        private void PreviewOccupation(HeroOccupation heroClass)
        {
            previewOccupation = heroClass;
            occupationSummary.text = $"<b>{HeroOccupations.Name(heroClass)}</b>\n{HeroOccupations.MaxHealth(heroClass)} HP | {HeroOccupations.MaxFaith(heroClass)} Faith";
            if (heroClass == HeroOccupation.Watchman) occupationSummary.text = "<b>Drubles  ·  The Watchman</b>\n17 HP  |  5/8 Faith  |  10 Armor";
            if (heroClass == HeroOccupation.Psalmist) occupationSummary.text = "<b>Selah Bennett  ·  The Psalmist</b>\n11 HP  |  6/12 Faith  |  10 Armor";
            if (heroClass == HeroOccupation.ProdigalSon)
                occupationSummary.text += "\nCalled by God to leave his old life and lead.";
            string portraitName = heroClass == HeroOccupation.FutureWarrior
                ? "FutureWarriorPortrait" : PrototypeArt.HeroPrefix(heroClass).Substring("Board".Length) + "Portrait";
            occupationPortrait.texture = heroClass==HeroOccupation.Watchman?WatchAssets.Actor("WatchmanPortrait"):Resources.Load<Texture2D>("PrototypeArt/" + portraitName);
            SetClassPreview(classPreview);
            for (int i = 0; i < occupationChoices.Length; i++)
                occupationChoices[i].GetComponent<Image>().color = i == (int)heroClass
                    ? new Color32(97, 69, 43, 255) : new Color32(65, 51, 40, 255);
        }

        private void SetClassPreview(ClassPreview view)
        {
            classPreview = view;
            var activeTabColor = new Color32(114, 76, 40, 255);
            classActionsTab.GetComponent<Image>().color = view == ClassPreview.Actions ? activeTabColor : RpgUi.Deep;
            classPassivesTab.GetComponent<Image>().color = view == ClassPreview.Passives ? activeTabColor : RpgUi.Deep;
            classBioTab.GetComponent<Image>().color = view == ClassPreview.Bio ? activeTabColor : RpgUi.Deep;
            occupationSkills.text = view == ClassPreview.Bio ? HeroBiographies.For(previewOccupation) :
                view == ClassPreview.Passives ? ClassPassives(previewOccupation) : ClassActions(previewOccupation);
            Canvas.ForceUpdateCanvases();
            var content = classSkillScroll.content;
            float height = occupationSkills.GetPreferredValues(occupationSkills.text, content.rect.width, 0f).y;
            content.sizeDelta = new Vector2(0, Mathf.Max(classSkillScroll.viewport.rect.height, Mathf.Ceil(height) + 8f));
            classSkillScroll.StopMovement();
            classSkillScroll.verticalNormalizedPosition = 1f;
        }

        private void CreateClassSkillScroll(RectTransform details)
        {
            var frame = AddPanel("Class skill list", details, new Vector2(.05f, .07f), new Vector2(.66f, .65f));
            frame.GetComponent<Image>().color = Color.clear;
            classSkillScroll = frame.gameObject.AddComponent<ScrollRect>();
            classSkillScroll.horizontal = false;
            classSkillScroll.movementType = ScrollRect.MovementType.Clamped;
            classSkillScroll.scrollSensitivity = 29f;
            var viewport = AddPanel("Class skills viewport", frame, Vector2.zero, new Vector2(.94f, 1f));
            viewport.GetComponent<Image>().color = Color.clear;
            viewport.gameObject.AddComponent<RectMask2D>();
            classSkillScroll.viewport = viewport;

            var content = new GameObject("Class skills content", typeof(RectTransform)).GetComponent<RectTransform>();
            content.SetParent(viewport, false);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = Vector2.one;
            content.pivot = new Vector2(.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            classSkillScroll.content = content;
            occupationSkills = AddText("Class skills", content, Vector2.zero, Vector2.one);
            occupationSkills.alignment = TextAlignmentOptions.TopLeft;
            occupationSkills.enableAutoSizing = false;
            occupationSkills.fontSize = 16f;

            var bar = AddPanel("Class skills scrollbar", frame, new Vector2(.958f, 0f), new Vector2(1f, 1f));
            bar.GetComponent<Image>().color = RpgUi.Deep;
            var scrollbar = bar.gameObject.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            var handle = AddPanel("Scroll handle", bar, new Vector2(.18f, 0f), new Vector2(.82f, 1f));
            RpgUi.Skin(handle.GetComponent<Image>(), RpgUi.Gold);
            scrollbar.handleRect = handle;
            scrollbar.targetGraphic = handle.GetComponent<Image>();
            classSkillScroll.verticalScrollbar = scrollbar;
            SetExitNavigation(classActionsTab, null, scrollbar, null, classPassivesTab);
            SetExitNavigation(classPassivesTab, null, scrollbar, classActionsTab, classBioTab);
            SetExitNavigation(classBioTab, null, scrollbar, classPassivesTab, null);
            SetExitNavigation(scrollbar, classPassivesTab, null, null, null);
        }

        private static string ClassActions(HeroOccupation heroClass)
        {
            if (heroClass == HeroOccupation.Watchman) return WatchAssets.Actions;
            if (heroClass == HeroOccupation.Psalmist) return Psalmist.Actions;
            var skills = new System.Text.StringBuilder();
            skills.AppendLine(heroClass switch
            {
                HeroOccupation.ProdigalSon => "Melee Parry. Choose Press the Attack first for Disrupting Blow at 5 and Breaking Strike at 8, or Hold the Line for Redirect at 5. Both paths open at 10.",
                HeroOccupation.FutureWarrior => "Level 5 unlocks Brace and Sword of Truth II.",
                HeroOccupation.Archaeologist => "Disarm powered melee attacks. Level 5 unlocks Whip Guard and Shattering Lash.",
                HeroOccupation.Minister => "Shield of Faith costs 1 Faith. Greater Shield unlocks at 5 and Prayers of the Righteous at 10.",
                _ => "Steady Mind strengthens Staff Block. Level 5 unlocks Word of Power."
            });
            for (int slot = 1; slot <= HeroOccupations.ActionCount(heroClass); slot++)
            {
                var ability = HeroOccupations.Action(heroClass, slot);
                skills.AppendLine($"<b>{ability.Name}</b> · {ability.Cost} Faith\n{ability.Description}\n");
                if (heroClass == HeroOccupation.Minister && slot == 1)
                {
                    var prayer = HeroOccupations.Action(heroClass, slot, 3);
                    skills.AppendLine($"Level 3: {prayer.Cost} Faith · {prayer.Description}\n");
                }
            }
            if (heroClass == HeroOccupation.ProdigalSon) return skills.ToString() + "\nShamar guards Daniel and Azriel strikes independently. Fallen companions recover in spirit form with correct answers and travel. Use Orders to direct them.\nTeam Up at level 2, Triple Team Up at level 4.";
            var defense = HeroOccupations.Defense(heroClass);
            string type = heroClass is HeroOccupation.FutureWarrior or HeroOccupation.BibleScholar ? "Reaction" : "Sustained";
            skills.AppendLine($"<b>{defense.Name}</b> · {defense.Cost} Faith · {type}\n{defense.Description}");
            var master = HeroOccupations.MasterAbility(heroClass);
            if(heroClass==HeroOccupation.BibleScholar)skills.Append("\nDiscernment may remove a wrong choice or place one book on Hard and Very Hard combat questions. Level 7 leaves two choices or places two books.");
            else skills.Append($"\n<b>Level 3 · {master.Name}</b> · {master.Cost} Faith\n{master.Description}");
            if (HeroOccupations.ActionCount(heroClass, 4) > HeroOccupations.ActionCount(heroClass))
            {
                var unlock = HeroOccupations.Action(heroClass, 3, 4);
                skills.Append($"\n\n<b>Level 4 · {unlock.Name}</b> · {unlock.Cost} Faith\n{unlock.Description}");
            }
            return skills.ToString();
        }

        private static string ClassPassives(HeroOccupation heroClass)
        {
            if (heroClass == HeroOccupation.Watchman) return WatchAssets.Passives;
            if (heroClass == HeroOccupation.Psalmist) return Psalmist.Passives;
            var skills = new System.Text.StringBuilder();
            int hpGrowth = HeroOccupations.MaxHealth(heroClass, 2) - HeroOccupations.MaxHealth(heroClass);
            int faithGrowth = HeroOccupations.MaxFaith(heroClass, 2) - HeroOccupations.MaxFaith(heroClass);
            skills.AppendLine(heroClass == HeroOccupation.ProdigalSon
                ? "<b>Class traits</b> Level 2 grants +4 HP and +3 Faith capacity. Later levels grant +3 HP and +1 capacity."
                : $"<b>Class traits</b> · +{hpGrowth} HP and +{faithGrowth} max Faith per level");
            skills.AppendLine($"Base loot {CampaignLoot.FightBase(heroClass)}% · Base search {CampaignLoot.SearchBase(heroClass)}%");
            switch (heroClass)
            {
                case HeroOccupation.ProdigalSon:
                    skills.AppendLine("Start with 1/1 Faith. First three distinct victories each grant +1 capacity. Level 6 Steadfast raises call chance for correct Medium, Hard and Very Hard answers.");
                    break;
                case HeroOccupation.FutureWarrior:
                    AddSustained(CombatTechnique.DoubleStrike, 2, "Reserves 8 max Faith until triggered or combat ends.");
                    skills.AppendLine("Level 3 upgrades Sword of Truth and Shield of Faith.");
                    break;
                case HeroOccupation.BibleScholar:
                    skills.AppendLine("\nLevel 2 upgrades Steady Mind to block 2 HP for 3 Faith. Level 4 increases Scriptural Rebuke to +3 damage.");
                    break;
                case HeroOccupation.Archaeologist:
                    AddSustained(CombatTechnique.Fieldcraft, 1, "Reserves 3 max Faith until disabled or combat ends.");
                    AddSustained(CombatTechnique.ImprovedFieldcraft, 4, "Requires Fieldcraft and reserves 6 additional max Faith.");
                    break;
                case HeroOccupation.Minister:
                    AddSustained(CombatTechnique.DivineIntervention, 1, "Reserves 4 max Faith until triggered or combat ends.");
                    break;
            }
            var pair = AdvancedSkills.For(heroClass);
            skills.AppendLine("\n<b>Advanced skills</b> · Choose one at level 2. Learn the other at level 4.");
            skills.AppendLine($"<b>{AdvancedSkills.Name(pair.First)}</b> · {AdvancedSkills.Description(pair.First)}");
            skills.Append($"<b>{AdvancedSkills.Name(pair.Second)}</b> · {AdvancedSkills.Description(pair.Second)}");
            return skills.ToString();

            void AddSustained(CombatTechnique technique, int level, string upkeep)
            {
                var ability = HeroOccupations.SustainedAbility(technique);
                skills.AppendLine($"\n<b>{ability.Name}</b> · Level {level} · {ability.Cost} Faith to activate");
                skills.AppendLine($"{ability.Description}. {upkeep}");
            }
        }


        private void ShowTitle()
        {
            occupationBackdrop.SetActive(true);
            boardPanel.SetActive(false);
            HideBoardRenderers();
            previewOccupation = occupation;
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
            if (ConstructPlayer)
            {
                OpenConstructMenu();
                Debug.Log("The Construct battle setup opened.");
                return;
            }
#endif
            ShowTitleMenu();
            Debug.Log("Invisible Wars campaign title opened.");
        }

        private void SelectOccupation(HeroOccupation heroClass)
        {
            if (!occupationBackdrop.activeSelf || !classMenu.activeSelf || saveId == null)
                return;
            occupation = heroClass;
            if (chapter == BoardChapter.Genesis)
            {
                treasures.Configure(run.HeroLevel, occupation);
                treasures.GrantGenesisSupplies();
                warriorFaith = occupation==HeroOccupation.Watchman ? 5 : occupation==HeroOccupation.Psalmist ? 6 : BaseBoardFaith;
            }
            else warriorFaith = heroClass == HeroOccupation.Watchman ? 5 : heroClass == HeroOccupation.Psalmist ? 6 : heroClass == HeroOccupation.ProdigalSon ? 1 : 0;
            warriorHealth = HeroOccupations.MaxHealth(occupation);
            campaignLoot = new CampaignLoot(occupation, campaignLoot.Progress);
            boardActors.SetOccupation(occupation, EquippedCombatClip);
            message.text = "Roll the die to begin.";
            occupationBackdrop.SetActive(false);
            UpdateControls();
            StartOpeningStory();
        }

        private void CreateQuestionPanel(Transform screen)
        {
            var rect = AddPanel("Question Panel", screen, new Vector2(0.19f, 0.15f), new Vector2(0.81f, 0.87f));
            rect.GetComponent<Image>().color = Color.clear;
            rect.GetComponent<Image>().raycastTarget = false;
            questionPlate = AddPanel("Question backing", rect, Vector2.zero, Vector2.one);
            ManuscriptPage(questionPlate);
            questionPanel = rect.gameObject;

            questionHeading = AddText("Question Difficulty", rect, new Vector2(0.05f, 0.89f), new Vector2(0.67f, 0.98f));
            questionHeading.fontStyle = FontStyles.Bold;
            questionHeading.color = RpgUi.Gold;
            questionHeading.alignment = TextAlignmentOptions.MidlineLeft;
            var pointsPanel = AddPanel("Points Panel", rect, new Vector2(0.685f, 0.895f), new Vector2(0.813f, 0.97f));
            pointsPanel.GetComponent<Image>().color = Color.clear;
            questionPoints = AddText("Potential Points", pointsPanel, Vector2.zero, Vector2.one);
            questionPoints.color = RpgUi.Gold;
            questionPoints.fontSizeMax = 15f;

            questionPrompt = AddText("Question Prompt", rect, new Vector2(0.05f, 0.685f), new Vector2(0.95f, 0.845f));
            questionPrompt.alignment = TextAlignmentOptions.MidlineLeft;
            questionPrompt.color = PageInk;
            questionPrompt.fontStyle = FontStyles.Bold;

            answerButtons = new Button[7];
            answerKeys = new InputActionMap("Trivia Answers");
            for (int i = 0; i < answerButtons.Length; i++)
            {
                int choiceIndex = i;
                float left = i % 2 == 0 ? 0.05f : 0.49f;
                float bottom = 0.546f - i / 2 * 0.136f;
                var button = PageButton($"Answer {i + 1}", rect, left, left + 0.42f,
                    () => SubmitAnswer(choiceIndex), bottom, bottom + 0.119f);
                var label = button.GetComponentInChildren<TMP_Text>();
                label.alignment = TextAlignmentOptions.MidlineLeft;
                label.rectTransform.anchorMin = new Vector2(0.06f, 0.06f);
                label.rectTransform.anchorMax = new Vector2(0.94f, 0.94f);
                doubtLabels[i] = label;
                doubtRest[i] = label.rectTransform.anchoredPosition;
                answerButtons[i] = button;
                var key = answerKeys.AddAction($"Answer {i + 1}", InputActionType.Button, $"<Keyboard>/{i + 1}");
                key.AddBinding($"<Keyboard>/numpad{i + 1}");
                key.performed += _ => SubmitAnswer(choiceIndex);
            }

            CreateVerseControls(rect);
            questionTimerFill = Meter(rect, "Question timer", 0.05f, 0.86f, 0.95f, 0.877f, RpgUi.Faith);
            questionClock = AddText("Question Countdown", rect, new Vector2(0.83f, 0.89f), new Vector2(0.95f, 0.97f));
            oilClockButton = PageButton("Lamp Oil +3s", rect, .395f, .536f, () => UseTimeTreasure(Treasure.LampOil), .895f, .97f);
            girdleClockButton = PageButton("Girdle +10s (14 Faith)", rect, .54f, .681f, () => UseTimeTreasure(Treasure.ElijahGirdle), .895f, .97f);
            questionClock.fontSizeMax = 24f;
            questionClock.color = RpgUi.Ivory;
            questionPanel.SetActive(false);
        }

        private void OnDestroy()
        {
            ReleaseAngelArt();
            if (idolMist != null) Destroy(idolMist);
            foreach (var simulated in simulatedQuestions) if (simulated != null) Destroy(simulated);
            if (cheapShotFace != null) Destroy(cheapShotFace.texture);
            if (recoveryGlow != null) Destroy(recoveryGlow);
            if (tetrahedronFace != null) Destroy(tetrahedronFace);
            if (cubeFace != null) Destroy(cubeFace);
            exitShortcut?.Dispose();
            answerKeys?.Dispose();
            storySpace?.Dispose();
        }

        private void OpenQuestion(BibleQuestion selectedQuestion)
        {
            // Includes forced openings such as the Night Pilferer, which bypass the tier buttons.
            if(tactics!=null&&tagLayer){CloseFlyout();OnlyPlates();}
            if (onBattleStage && (battle == null || innStay != null || trapQuestion != null || InMosesQuiz))
                SetBattleStageLayout(false);
            if (!preserveQuestionOpening)
            {
                wisdomOriginalTier = null;
                wisdomAddedSeconds = 0;
            }
            preserveQuestionOpening = false;
            prophecyEliminated = null;
            ResetDoubtLabels();
            if (constructFighting && !RealConstructQuestions) selectedQuestion = SimulatedQuestion(selectedQuestion.Difficulty);
            if (battle?.Tabletop == true)
                LogGenesis("question", $"{battle.RoundNumber} | {(battle.CounterCommitted ? "counterattack" : battle.EnemyAction ? "defense" : "attack")} | {battle.TableMove} | {selectedQuestion.Difficulty} | {selectedQuestion.Id}");
            RecordPresentedQuestion(selectedQuestion);
            LogTriviaCoverage("shown", selectedQuestion);
            activeQuestion = selectedQuestion;
            timedCounter = !constructFighting && battle?.CounterCommitted == true;
            counterElapsed = 0;
            questionTime = trapQuestion != null ? (threatenedItem.HasValue ? theftSeconds : TrapQuestionSeconds) :
                nextQuestionSeconds ?? ((selectedQuestion.IsOrdered ? 30d : TriviaAttempt.TimeLimitSeconds) - (battle?.TimerPenalty ?? 0) -
                    BoardQuestionPenalty() + (battle?.BonusTreasureSeconds ?? 0) + (battle?.ConsumeGiftTime() ?? 0));
            nextQuestionSeconds = null;
            trivia = new TriviaAttempt(activeQuestion, questionTime, 1d + Mathf.Max(battle?.TimerAcceleration ?? 0, battle?.Rushed == true ? 20 : 0) / 100d);
            battleStage.SetConfusion(battle?.ScramblesAnswers == true, reduceStoryMotion);
            displayedChoiceCount = activeQuestion.Format != QuestionFormat.MultipleChoice ? activeQuestion.Choices.Count : battle?.ExpandsChoices == true ? activeQuestion.Choices.Count : TriviaAttempt.ChoiceCount;
            if (terrainProvision.HasValue)
            {
                var options = activeQuestion.Choices.Where(c => c.Id != activeQuestion.CorrectAnswerId)
                    .OrderBy(_ => Random.value).Take(2).Append(activeQuestion.Choices.First(c => c.Id == activeQuestion.CorrectAnswerId)).ToArray();
                displayedChoiceCount = options.Length;
                options.CopyTo(displayedChoices, 0);
            }
            else
                for (int i = 0; i < displayedChoiceCount; i++)
                    displayedChoices[i] = activeQuestion.Choices[i];
            for (int i = displayedChoiceCount - 1; (terrainProvision.HasValue || activeQuestion.Format != QuestionFormat.TrueFalse) && i > 0; i--)
            {
                int other = Random.Range(0, i + 1);
                (displayedChoices[i], displayedChoices[other]) = (displayedChoices[other], displayedChoices[i]);
            }

            string difficulty = activeQuestion.Difficulty == QuestionDifficulty.VeryHard
                ? "Very Hard" : activeQuestion.Difficulty.ToString();
            questionHeading.text = innStay != null
                ? $"{(healingScroll ? "Healing scroll" : betweenBoards ? "Waystation" : chapter == BoardChapter.Noah ? "Supply shelter" : "Inn")} {innStay.Answered + 1}/{InnStay.QuestionCount}  ·  {difficulty}"
                : $"{(battle?.Defending == true ? "Defend question" : "Attack question")}  ·  {difficulty}";
            if (altarQuestion) questionHeading.text = run.AltarStanding ? $"Repair altar · {difficulty}" : $"Building the altar · Day {run.AltarStages + 1}/4 · {difficulty}";
            if (InMosesQuiz)
                questionHeading.text = MosesQuestionTitle + "  |  " + difficulty;
            if (terrainProvision.HasValue)
                questionHeading.text = (terrainProvision.Value ? "Wilderness provision" : "Serpent trail") + "  |  " + difficulty;
            questionPoints.transform.parent.gameObject.SetActive(!terrainProvision.HasValue);
            if (trapQuestion != null)
                questionHeading.text = threatenedItem.HasValue ? $"Stop the pickpocket  |  {difficulty}" : $"Patrol trap · {difficulty}";
            if (mosesQuiz == TriviaBattle.JourneyQuiz.Crossing)
                questionHeading.text += $" | {crossingCorrect} correct | {crossingAnswered}/24 answered";
            if (battle != null && !InMosesQuiz)
            {
                questionHeading.text += battle.ArmedSpecial == FearSpecial.Renewal
                    ? "  |  Renewal" : $"  |  Risk {battle.IncomingRisk(wisdomOriginalTier ?? activeQuestion.Difficulty, run)} HP";
                if (battle.ArmedSpecial != FearSpecial.None)
                    questionHeading.text += $"  ·  {FearSpecials.Name(battle.ArmedSpecial)} ready";
                if (battle.ScramblesAnswers)
                    questionHeading.text += "  ·  Answers move at halfway";
                if (battle.ExpandsChoices && displayedChoiceCount == TriviaAttempt.ExpandedChoiceCount)
                    questionHeading.text += "  ·  False Testimony added two choices";
            }
            if (battle?.IsAngelTrial == true)
                questionHeading.text = $"Wrestle the Angel  |  {5 - battle.EnemyHealth}/4  |  Very Hard";
            if (battle?.Rushed == true) questionHeading.text += "  |  Rushed: timer +20%";
            questionPrompt.text = activeQuestion.Prompt;
            for (int i = 0; i < answerButtons.Length; i++)
            {
                answerButtons[i].interactable = false;
            }
            bool verse = activeQuestion.IsOrdered;
            int insight=battle?.RollInsight(trivia,activeQuestion.Difficulty,displayedChoiceCount,
                battle.Tabletop && !swapChoiceLimit.HasValue &&
                (activeQuestion.Format is QuestionFormat.MultipleChoice or QuestionFormat.BookOrder))??0;
            int shownChoices = verse ? OpenVerse(insight) : ShowAnswerChoices(swapChoiceLimit);
            swapChoiceLimit = null;
            SetVerseVisible(verse);
            if (activeQuestion.Format == QuestionFormat.TrueFalse && battle != null && !InMosesQuiz)
                questionHeading.text = $"Twisted Words | {battle.PaidTwistedFear} Fear | {difficulty}" +
                    (battle.BookmarkReady ? " | Bookmark saved" : "");
            if (battle != null && activeQuestion.Format != QuestionFormat.TrueFalse && battle.BookmarkReady &&
                (activeQuestion.Format==QuestionFormat.CompleteVerse || !battle.HalvesChoices && shownChoices < displayedChoiceCount)) battle.ApplyBookmark();
            if (wisdomButton != null)
                wisdomButton.gameObject.SetActive(battle?.WisdomAvailable == true && activeQuestion.Difficulty > QuestionDifficulty.Easy &&
                    WisdomCount((QuestionDifficulty)((int)activeQuestion.Difficulty - 1)) > 0);
            if (IsCombatFallback(activeQuestion)) questionHeading.text = "Bible-wide | " + questionHeading.text;
            if (!terrainProvision.HasValue) boardPanel.SetActive(false);
            RefreshTimeTreasures(false);
            UpdateQuestionClock(questionTime);
            combatView = CombatView.Question;
            LayoutCombatAnswers(shownChoices, verse);
            questionPanel.SetActive(true);
            if(insight>0)InsightCue(insight);
            if (constructFighting)
            {
                questionHeading.text = "The Construct  |  " + difficulty;
                questionClock.text = "";
                questionTimerFill.parent.gameObject.SetActive(false);
                trivia.StartTimer(0);
                StartFieldClock(trivia);
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
                if (battle.CanSwapQuestion(run))
                    StartCoroutine(ConstructCheapShot(trivia));
                if (battle.PaidTwistedFear > 0 && battle.ConstructTwisted)
                    questionHeading.text += "  |  Twisted Words";
#endif
                foreach (var button in answerButtons) button.interactable = true;
                answerKeys.Enable();
                EventSystem.current?.SetSelectedGameObject(answerButtons[0].gameObject);
            }
            else StartCoroutine(RunQuestionCountdown(trivia));
        }

        private IEnumerator RunQuestionCountdown(TriviaAttempt attempt)
        {
            // Let the question and all four choices render before starting the clock.
            yield return null;
            if (trivia != attempt)
                yield break;

            if (trapQuestion == null && innStay == null && battle != null && battle.TimerPenalty > 0)
            {
                questionClock.text = $"-{battle.TimerPenalty}s";
                double cueEnd = TriviaClock + .5;
                while (trivia == attempt && TriviaClock < cueEnd)
                    yield return null;
                if (trivia != attempt || attempt.IsFinished) yield break;
            }
            while (trivia == attempt && (MenuIsOpen || combatView != CombatView.Question || !questionPanel.activeInHierarchy))
                yield return null;
            if (trivia != attempt || attempt.IsFinished) yield break;
            double started = AnswerClock;
            double previousFrame = TriviaClock;
            if (timedCounter && GenesisPlaytest)
                LogGenesis("counter-clock", $"{activeQuestion.Id} | {questionTime:0.###} seconds | input ready");
            attempt.StartTimer(started);
            StartFieldClock(attempt);
            RefreshTimeTreasures(true);
            for (int i = 0; i < answerButtons.Length; i++)
                answerButtons[i].interactable = !FixedBook(i);
            answerKeys.Enable();
            var firstChoice = System.Array.Find(answerButtons, button => button.gameObject.activeSelf && button.interactable);
            if (!MenuIsOpen && firstChoice != null)
                EventSystem.current?.SetSelectedGameObject(firstChoice.gameObject);

            bool trySwap = activeQuestion.Format == QuestionFormat.MultipleChoice && trapQuestion == null &&
                innStay == null && !InMosesQuiz && battle?.CanSwapQuestion(run) == true;
            bool scramble = activeQuestion.Format == QuestionFormat.MultipleChoice && battle?.ScramblesAnswers == true;
            while (trivia == attempt && !attempt.IsFinished)
            {
                double frame = TriviaClock;
                if (!MenuIsOpen && combatView == CombatView.Question && questionPanel.activeInHierarchy)
                    counterElapsed += System.Math.Clamp(frame - previousFrame, 0d, Time.maximumDeltaTime);
                previousFrame = frame;
                if (MenuIsOpen || combatView != CombatView.Question || !questionPanel.activeInHierarchy)
                {
                    yield return null;
                    continue;
                }
                double now = AnswerClock;
                if (battle?.QuestionEffect == FearSpecial.WordsOfDoubt)
                    UpdateDoubtLabels((float)(now - started));
                UpdateQuestionClock(attempt.SecondsRemaining(now), playTick: true);
                if (attempt.TryExpire(now))
                {
                    ShowQuestionResult(attempt);
                    yield break;
                }
                if (trySwap && now - started >= 2)
                {
                    trySwap = false;
                    if (battle.CanSwapQuestion(run))
                    {
                        var replacement = DrawCheapShotReplacement();
                        if (replacement != null && battle.SpendCheapShot(run))
                        {
                            yield return SwapCheapShotQuestion(attempt, replacement);
                            yield break;
                        }
                    }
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
                    {
                        UpdateAnswerLabel(slot);
                        answerButtons[slot].interactable = displayedChoices[slot].Id != prophecyEliminated;
                    }
                    var visible = System.Array.Find(answerButtons, button => button.gameObject.activeSelf && button.interactable);
                    EventSystem.current?.SetSelectedGameObject(visible.gameObject);
                    scramble = false;
                }

                yield return null;
            }
        }

        private void ResetDoubtLabels()
        {
            for (int i = 0; i < doubtLabels.Length; i++)
            {
                doubtLabels[i].rectTransform.anchoredPosition = doubtRest[i];
                doubtLabels[i].fontStyle &= ~FontStyles.Italic;
            }
        }

        private void UpdateDoubtLabels(float elapsed)
        {
            var mouse = Mouse.current;
            var focused = EventSystem.current?.currentSelectedGameObject;
            for (int i = 0; i < answerButtons.Length; i++)
            {
                var button = answerButtons[i];
                if (!button.gameObject.activeSelf) continue;
                var rect = (RectTransform)button.transform;
                Vector2 pointer = Vector2.zero;
                bool near = mouse != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rect, mouse.position.ReadValue(), null, out pointer) && rect.rect.Contains(pointer);
                bool recoil = elapsed < 3 && (near || button.gameObject == focused);
                var label = doubtLabels[i];
                if (recoil && reduceStoryMotion) label.fontStyle |= FontStyles.Italic;
                else label.fontStyle &= ~FontStyles.Italic;
                float offset = recoil && !reduceStoryMotion ? (near && pointer.x > rect.rect.center.x ? -1 : 1) * 9f : 0;
                label.rectTransform.anchoredPosition = elapsed >= 3 ? doubtRest[i] : Vector2.MoveTowards(
                    label.rectTransform.anchoredPosition, doubtRest[i] + Vector2.right * offset, 90 * Time.unscaledDeltaTime);
            }
        }

        private int ShowAnswerChoices(int? visibleLimit = null)
        {
            int shown = 0;
            int wrongRemaining = activeQuestion.Format == QuestionFormat.TrueFalse ? 1 : battle?.HalvesChoices == true ? 1
                : Mathf.Max(1, displayedChoiceCount - 1 - (battle?.WrongChoicesToRemove ?? 0));
            if (visibleLimit.HasValue) wrongRemaining = Mathf.Min(wrongRemaining, visibleLimit.Value - 1);
            var retained = battle?.Insight > 0 ? Enumerable.Range(0,displayedChoiceCount)
                .Where(i=>displayedChoices[i].Id!=activeQuestion.CorrectAnswerId)
                .OrderBy(_=>System.Guid.NewGuid()).Take(wrongRemaining).ToArray() : null;
            for (int i = 0; i < answerButtons.Length; i++)
            {
                bool visible = i < displayedChoiceCount &&
                    (displayedChoices[i].Id == activeQuestion.CorrectAnswerId || (retained!=null?retained.Contains(i):wrongRemaining-- > 0));
                answerButtons[i].gameObject.SetActive(visible);
                if (!visible)
                    continue;
                ((ManuscriptButton)answerButtons[i]).AnswerState(false);
                var rect = (RectTransform)answerButtons[i].transform;
                int cell=battle?.Insight>0?i:shown;
                float bottom = 0.546f - cell / 2 * 0.136f;
                float left = cell % 2 == 0 ? 0.05f : 0.51f;
                RpgUi.Place(rect, left, bottom, left + 0.44f, bottom + 0.119f);
                shown++;
                UpdateAnswerLabel(i);
            }
            return shown;
        }

        private void UpdateAnswerLabel(int slot)
        {
            string answer = displayedChoices[slot].Id == prophecyEliminated
                ? $"<s>{displayedChoices[slot].Text}</s> · Eliminated" : displayedChoices[slot].Text;
            answerButtons[slot].GetComponentInChildren<TMP_Text>(true).text =
                $"<b>{slot + 1}</b>   {answer}";
        }

        private void RefreshTimeTreasures(bool running)
        {
            bool eligible = running && battle != null && !battle.TimeTreasureReady && trapQuestion == null && innStay == null;
            bool CanUse(Treasure item) => eligible && treasures.Count(item) > 0 && battle.CanUseTreasure(item, run);
            bool oil = CanUse(Treasure.LampOil), girdle = CanUse(Treasure.ElijahGirdle);
            oilClockButton.gameObject.SetActive(oil);
            girdleClockButton.gameObject.SetActive(girdle);
            float first = oil && girdle ? .395f : .505f;
            if (oil) RpgUi.Place((RectTransform)oilClockButton.transform, first, .895f, girdle ? .536f : .681f, .97f);
            if (girdle) RpgUi.Place((RectTransform)girdleClockButton.transform, oil ? .54f : first, .895f, .681f, .97f);
            RpgUi.Place(questionHeading.rectTransform, .05f, .89f, oil || girdle ? first - .012f : .67f, .98f);
        }

        private void UseTimeTreasure(Treasure item)
        {
            double now = AnswerClock;
            if (MenuIsOpen || !questionPanel.activeInHierarchy || trivia == null || !trivia.TimerRunning(now) ||
                battle == null || !battle.TryUseLiveTimeTreasure(item, treasures, run)) return;
            int seconds = item == Treasure.LampOil ? 3 : 10;
            trivia.AddTime(seconds);
            questionTime += seconds;
            UpdateQuestionClock(trivia.SecondsRemaining(now));
            RefreshTimeTreasures(false);
            UpdateBattleVitals();
        }

        private void UpdateQuestionClock(double secondsRemaining, bool playTick = false)
        {
            questionClock.text = $"{Mathf.CeilToInt((float)secondsRemaining)}s";
            int points = BoardRun.PotentialAnswerScore(activeQuestion.Difficulty,
                secondsRemaining > 0 ? System.Math.Max(.001, secondsRemaining - wisdomAddedSeconds) : 0);
            questionPoints.text = battle?.Frogs != null ? "Altar siege" : $"<b>{points:N0}</b> pts";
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

            double now = AnswerClock;
            if (activeQuestion.IsOrdered) { SelectVerseWord(choiceIndex); return; }
            if (activeQuestion.Format != QuestionFormat.TrueFalse && battle?.ProphecyReady == true && displayedChoices[choiceIndex].Id != activeQuestion.CorrectAnswerId &&
                trivia.SecondsRemaining(now) > 0 && battle.TryUseProphecy())
            {
                if(tactics!=null)InstantCue(tactics.Hero,"Prophecy · Try again",CombatTechnique.SteadyMind,"Discernment");
                prophecyEliminated = displayedChoices[choiceIndex].Id;
                answerButtons[choiceIndex].interactable = false;
                UpdateAnswerLabel(choiceIndex);
                var first = System.Array.Find(answerButtons, button => button.gameObject.activeSelf && button.interactable);
                EventSystem.current?.SetSelectedGameObject(first.gameObject);
                return;
            }
            if (trivia.TrySubmit(displayedChoices[choiceIndex].Id, now) || trivia.HasTimedOut)
            {
                UpdateQuestionClock(trivia.SecondsAtAnswer, playTick: trivia.HasTimedOut);
                ShowQuestionResult(trivia);
            }
        }

        private void ShowQuestionResult(TriviaAttempt attempt, bool apronResolved = false, bool? followUp = null, bool aidChecked = false)
        {
            if (attempt != trivia || !attempt.IsFinished || (combatView != CombatView.Question && !apronResolved)) return;
            FinishFieldClock(attempt);
            combatView = CombatView.Confirmation;
            EventSystem.current?.SetSelectedGameObject(null);
            battleStage.SetConfusion(false, reduceStoryMotion);
            RpgUi.Place(questionPlate, 0f, 0f, 1f, 1f);
            RefreshTimeTreasures(false);
            answerKeys.Disable();
            SetVerseVisible(false);
            wisdomButton?.gameObject.SetActive(false);
            foreach (var button in answerButtons)
                button.interactable = false;

            ResetDoubtLabels();
            HighlightResolvedAnswers(attempt);

            if(!apronResolved&&!attempt.IsCorrect&&tactics?.CanOfferApron==true&&treasures.Count(Treasure.PaulApron)>0)
            {
                OpenBoardConfirmation("Spend 6 Faith to ward off the incoming harmful status with Paul’s Work Apron?",
                    ()=>{battle.ReactWithApron();ShowQuestionResult(attempt,apronResolved:true);},
                    ()=>ShowQuestionResult(attempt,apronResolved:true));
                return;
            }

            if (tactics==null && battle != null && !attempt.IsCorrect)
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

            if (tactics==null && !aidChecked && battle?.Tabletop == true && battle.OfferAidRescue(attempt.IsCorrect, wisdomOriginalTier ?? activeQuestion.Difficulty))
            {
                OpenRescueAidOffer(() => ShowQuestionResult(attempt, true, followUp, true));
                return;
            }

            if (onBattleStage && !battle.PiercingSpear && attempt.IsCorrect && !followUp.HasValue && battle.ReadiedThrow is Treasure item && !battle.ThrowBlocked((int)(wisdomOriginalTier??activeQuestion.Difficulty)+1) && battle.EnemyHealth > Mathf.Max(0, 3 - battle.RampartHealth))
            {
                StartCoroutine(OfferWhipFollowUp(attempt, item));
                return;
            }

            string result = attempt.HasTimedOut ? "Time’s up" : attempt.IsCorrect ? "Correct" : "Incorrect";
            if (battle?.Frogs == null && !constructFighting && attempt.IsCorrect && !terrainProvision.HasValue)
            {
                int previousLevel = run.HeroLevel;
                int awarded = run.AddResolvedAnswerScore(attempt.IsCorrect, activeQuestion.Difficulty,
                    System.Math.Max(.001, attempt.SecondsAtAnswer - wisdomAddedSeconds));
                questionPoints.text = $"<b>+{awarded:N0}</b> pts";
                result += $" · +{awarded:N0} score";
                result += ApplyPromotion(previousLevel);
            }
            else
                questionPoints.text = "<b>0</b> pts";
            LogTriviaCoverage("resolved", activeQuestion, $"{(attempt.HasTimedOut ? "timeout" : attempt.IsCorrect ? "correct" : "wrong")} | {questionPoints.text}");
            CaptureLearning(activeQuestion, attempt);
            if(tactics!=null)
            {
                ResolveFormationAnswer(attempt,result);
                return;
            }
            trapCorrect = trapQuestion != null && attempt.IsCorrect;
            int priorHeroHp = battle?.WarriorHealth ?? 0;
            int priorEnemyHp = battle?.EnemyHealth ?? 0;
            string effect = altarQuestion ? RecordAltarAnswer(attempt.IsCorrect) : terrainProvision.HasValue ? ResolveTerrainAnswer(terrainProvision.Value, attempt.IsCorrect)
                : trapQuestion != null ? string.Empty
                : InMosesQuiz ? ResolveMosesQuestion(attempt.IsCorrect)
                : innStay != null ? ResolveInnQuestion(attempt.IsCorrect) : ResolveBattleQuestion(attempt.IsCorrect, followUp);
            if (battle != null && !battle.IsAngelTrial && !InMosesQuiz)
                questionHeading.text = $"{(battle.LastDefended ? "Defend question" : "Attack question")}  |  {DifficultyName(wisdomOriginalTier ?? activeQuestion.Difficulty)}";
            if (battle?.IsPickpocket == true && (!constructFighting || !battle.Tabletop))
                effect += ResolvePickpocket(attempt.IsCorrect);
            void PresentResolved()
            {
            resolvedEffect = effect.Trim();
            if (onBattleStage)
            {
                // Invocation playback owns the staff and opponent for the entire cast.
                var action = battle.Tabletop && (battle.Serpent!=null||battle.FireAttempt||battle.PrayerAttempt)
                    ? PresentCombatResult(attempt,followUp)
                    : battle.Tabletop ? battleStage.Strike(!battle.LastTableDefense, battle.LastTableAvoided, battle.LastTableDefense ? battle.WarriorHealth == 0 : battle.EnemyHealth == 0, () =>
                    {
                        UpdateBattleVitals();
                        battleStage.BreakRebuke(reduceStoryMotion);
                        if(battle.LastDecoyLoss>0 && dummy)
                        {
                            dummy.Strike(battle.FieldHealth,battle.LastDecoyLoss,battle.LastDecoyCritical);
                            return;
                        }
                        int lost = battle.LastTableDefense ? priorHeroHp - battle.WarriorHealth : priorEnemyHp - ChapterEnemyHP;
                        if (lost > 0) ShowDamageCue(lost, enemy: !battle.LastTableDefense);
                        else FloatCombatText(battle.LastTableDefense ? (battle.LastTableParried ? "Parried" : battle.LastTableDodged && battle.LastTableAvoided ? "Dodged" : "0 HP") :
                            battle.LastPilfererDodge ? "Dodged" : battle.LastTableAvoided ? "Miss" : "0 HP", battle.LastTableDefense ? 2 : 1, RpgUi.Ivory);
                        if (battle.LastDisarmed) FloatCombatText("Disarmed", 1, RpgUi.Gold);
                        if (battle.LastTableCritical) FloatCombatText("Critical Hit", 1, RpgUi.Gold);
                    },
                    special: battle.LastDisarmed ? FearSpecial.None : battle.LastTableMove, technique: battle.LastTableDefense ? (occupation switch {
                        HeroOccupation.Minister when battle.LastShieldCast => CombatTechnique.ShieldOfFaith,
                        HeroOccupation.Archaeologist => CombatTechnique.Fieldcraft,
                        _ => CombatTechnique.None }) : battle.LastTableAvoided ? CombatTechnique.None : battle.LastAttackTechnique,
                    multiplier: battle.LastTableDefense || battle.LastTableAvoided ? 1 : battle.LastAttackMultiplier,
                    teamSize: battle.LastTableDefense || battle.LastTableAvoided ? 0 : battle.LastTeamSize,
                    allyResponds: battle.LastTableDefense ? battle.LastTableBearer : !battle.LastTableAvoided && battle.AllyFollowedUp,
                    reduced: reduceStoryMotion, stance: battle.LastTableDefense && !battle.LastTableDodged && !battle.LastTableParryAttempt,
                    stanceBlocked: battle.LastTableDefense && battle.LastTableBlockAbsorbed > 0, scanDodge: battle.LastTableDodged && battle.LastTableAvoided,decoyHit:battle.LastDecoyLoss>0,enemyDodged:battle.LastPilfererDodge,
                    dodgeAttempt:battle.LastTableDodged,dodgeCorrect:attempt.IsCorrect,dodgeDamaged:battle.LastHeroHitDamage>0,rangedDefense:battle.IncomingAttackKind==TableAttackKind.Projectile)
                    : battle.IsAngelTrial ? NoCombatAnimation() : PresentCombatResult(attempt, followUp);
                if(battle.SpearResolved && spearCinematic)action=ChapterSpearResult(priorEnemyHp);
                if (battle.Frogs != null && battle.LastTableDefense) action = SwarmVolley();
                if (battle.LastGather && battle.EnemyHealth > 0) action = DrawDread(action);
                if (battle.Tabletop) action = WithVenom(PresentParryCounter(action));
                StartCoroutine(PlayThenReview(battle.IsPickpocket && (!constructFighting || !battle.Tabletop) ? PresentThiefRound(action) : action));
            }
            else StartCoroutine(ReviewBoardAnswer(attempt));
            }
            if (battle?.AttackAidPending == true)
            {
                OpenAttackAidOffer(result => { effect += result; LogGenesis("aid", effect); PresentResolved(); });
            }
            else PresentResolved();
        }

        private static IEnumerator NoCombatAnimation() { yield break; }

        private IEnumerator OfferWhipFollowUp(TriviaAttempt attempt, Treasure item)
        {
            var encounter = battle;
            questionPanel.SetActive(false);
            int throwDamage = Mathf.Max(0, 3 - encounter.RampartHealth);
            yield return battleStage.Strike(true, false, false, () =>
            {
                battleStage.SetRampart(Mathf.Max(0, encounter.RampartHealth - 3), reduceStoryMotion);
                FloatCombatText($"{throwDamage} Blessed", 1, RpgUi.Gold);
                enemyHealthNumber.text = $"{encounter.EnemyHealth - throwDamage} / {encounter.EnemyMaxHealth} HP";
                SetBarFill(enemyHealthFill, (float)(encounter.EnemyHealth - throwDamage) / encounter.EnemyMaxHealth);
            }, reduced: reduceStoryMotion, improvisedItem: item);
            if (encounter != battle || attempt != trivia) yield break;
            string risk = encounter.ArmedSpecial == FearSpecial.StormField ? " The whip can trigger Storm Field." :
                encounter.MantleHot ? " Your whip is safe against Ember Mantle." : "";
            OpenBoardConfirmation($"Your throw landed for {throwDamage} Blessed damage." + risk,
                () => ShowQuestionResult(attempt, true, true), () => ShowQuestionResult(attempt, true, false),
                "Follow up", "Stay back");
        }

        private IEnumerator PresentCombatResult(TriviaAttempt attempt, bool? followUp)
        {
            if(battle.PrayerAttempt){
                questionPanel.SetActive(false);
                if(attempt.IsCorrect){
                    prototypeAudio.PlayTechnique(CombatTechnique.DivineIntervention);
                    FloatCombatText("+"+battle.PrayerGain+" HP",1,RpgUi.Faith);
                    yield return new WaitForSecondsRealtime(.5f);
                }
                UpdateBattleVitals();
                yield break;
            }
            if(battle.Serpent!=null){
                questionPanel.SetActive(false);
                yield return SerpentCast(false);
                UpdateBattleVitals();
                if(battle.LastBurnExtinguished||battle.LastBurnDamage>0)yield return PresentBurnDamage();
                yield break;
            }
            if(battle.FireAttempt){
                questionPanel.SetActive(false);
                yield return RainFire(false);
                UpdateBattleVitals();
                if(battle.LastBurnExtinguished||battle.LastBurnDamage>0)yield return PresentBurnDamage();
                yield break;
            }
            if (battle.LastSpecialUsed == FearSpecial.Flamethrower)
            {
                yield return battleStage.ShowPitchCast(true, reduceStoryMotion);
                battleStage.SetPitchWall(false, reduceStoryMotion);
            }
            if (battle.LastSpecialUsed == FearSpecial.Flamethrower && battle.PendingDamage == 0)
            {
                ShowDamageCue(battle.LastHeroHitDamage, battle.LastTemporaryHealthSpent, poison: battle.LastPoisonHurt);
                UpdateBattleVitals();
                if (battle.LastBurnExtinguished || battle.LastBurnDamage > 0) yield return PresentBurnDamage();
                yield break;
            }
            if (battle.LastFireQuenched) battleStage.SetPitchWeapon(false, false, reduceStoryMotion);
            if (!attempt.IsCorrect) yield return battleStage.ReleaseRebuke(reduceStoryMotion);
            bool shieldPinned = occupation == HeroOccupation.FutureWarrior && battle.LastSpecialUsed == FearSpecial.ShieldPin &&
                battle.QuestionEffect == FearSpecial.ShieldPin;
            if (shieldPinned || battle.LastShakenTransfer > 0 || battle.LastSpecialUsed == FearSpecial.PinningShot && battle.QuestionEffect == FearSpecial.PinningShot)
            {
                questionPanel.SetActive(false);
                if (shieldPinned) yield return battleStage.ShowShieldPin(reduceStoryMotion);
                if (battle.LastShakenTransfer > 0)
                {
                    fighterFaith.text = $"-{battle.LastShakenTransfer} Faith";
                    fighterFear.text = $"+{battle.LastShakenTransfer} enemy Fear";
                    yield return battleStage.ShowFaithSiphon(reduceStoryMotion);
                    UpdateBattleVitals();
                }
                if (battle.LastSpecialUsed == FearSpecial.PinningShot && battle.QuestionEffect == FearSpecial.PinningShot)
                    yield return battleStage.ShowPinningWeb(reduceStoryMotion);
            }
            if (attempt.IsCorrect && !battle.LastDefended || battle.PendingDamage == 0)
            {
                bool blocked = attempt.IsCorrect ? battle.LastGuardBlocked > 0
                    : battle.LastAllyBlock > 0 && battle.LastHeroHitDamage == 0 || (battle.LastArmorBlocked > 0 || battle.LastPassiveBlocked > 0) &&
                        (battle.LastIncomingDamage <= battle.LastPassiveBlocked || battle.LastPassiveTechnique == CombatTechnique.DivineIntervention);
                yield return PresentBattleQuestion(attempt.IsCorrect && !battle.LastDefended, blocked || battle.LastDefended && attempt.IsCorrect && battle.LastHeroHitDamage == 0, followUp);
                yield break;
            }

        }

        private IEnumerator PresentBattleQuestion(bool playerAttacked, bool blocked, bool? followUp = null)
        {
            if (battle.LastSpecialUsed == FearSpecial.EarthRampart)
                battleStage.SetRampart(battle.RampartHealth + battle.LastRampartBlock, reduceStoryMotion);
            if (FearSpecials.IsPitchWall(battle.LastSpecialUsed))
                battleStage.SetPitchWall(true, reduceStoryMotion);
            if (battle.LastSpecialUsed == FearSpecial.GatherDread)
                battleStage.SetDreadGuard(true, reduceStoryMotion);
            bool allyResponds = playerAttacked ? battle.AllyFollowedUp : battle.LastAllyBlock > 0;
            if (playerAttacked && battle.LastSpecialUsed == FearSpecial.FalseTruce && battle.LastGuardBlocked > 0)
                yield return battleStage.ShowTruceFlag(reduceStoryMotion);
            if (playerAttacked && battle.ActivatedAdvancedSkill != AdvancedSkill.None)
                yield return battleStage.AdvancedActivation(battle.ActivatedAdvancedSkill, reduceStoryMotion);
            if (playerAttacked || battle.LastSpecialUsed != FearSpecial.Renewal &&
                (battle.LastFaithStolen == 0 || battle.LastIncomingDamage > 0))
            {
                var special = playerAttacked && !blocked ? FearSpecial.None : battle.LastSpecialUsed;
                bool skipMelee = followUp == false;
                if (playerAttacked && !followUp.HasValue && battle.LastImprovisedItem.HasValue)
                {
                    int melee = battle.LastEnemyHitDamage - battle.LastThrowDamage;
                    skipMelee = battle.ThrowDefeatedEnemy;
                    yield return battleStage.Strike(true, false, skipMelee, () =>
                    {
                        FloatCombatText($"{battle.LastThrowDamage} Blessed", 1, RpgUi.Gold);
                        int remaining = battle.EnemyHealth + melee;
                        enemyHealthNumber.text = $"{remaining} / {battle.EnemyMaxHealth} HP";
                        SetBarFill(enemyHealthFill, (float)remaining / battle.EnemyMaxHealth);
                    }, reduced: reduceStoryMotion, improvisedItem: battle.LastImprovisedItem);

                }
                if (!skipMelee) yield return battleStage.Strike(playerAttacked, blocked,
                    playerAttacked ? battle.EnemyHealth == 0 : battle.WarriorHealth == 0, () =>
                    {
                        if (playerAttacked && battle.LastRebukeHeld) battleStage.BreakRebuke(reduceStoryMotion);
                        if (playerAttacked && battle.LastRampartBlock > 0)
                        {
                            battleStage.SetRampart(battle.RampartHealth, reduceStoryMotion);
                            FloatCombatText($"Stone blocked {battle.LastRampartBlock}", 1, RpgUi.Gold);
                        }
                        if (blocked) FloatCombatText("Blocked", playerAttacked ? 1 : 2, RpgUi.Gold);
                        if (!playerAttacked && special == FearSpecial.CriticalShot) FloatCombatText("Critical shot", 2, RpgUi.Gold);
                        if (playerAttacked)
                            ShowDamageCue(battle.LastEnemyHitDamage - battle.LastThrowDamage, enemy: true);
                        else
                            ShowDamageCue(battle.LastHeroHitDamage, battle.LastTemporaryHealthSpent, poison: battle.LastPoisonHurt);
                        UpdateBattleVitals();
                    },
                    special, playerAttacked ? battle.LastAttackTechnique : battle.LastPassiveTechnique,
                    battle.LastAttackMultiplier, allyResponds, reduceStoryMotion, battle.LastTeamSize,
                    stance: !playerAttacked && battle.LastDefended && (battle.LastDefendBlock > 0 || FearSpecials.IsOverhead(special) || occupation == HeroOccupation.Archaeologist), stanceBlocked: battle.LastDefendBlock > 0,
                    scanDodge: battle.LastScanDodge, improvedCover: battle.FieldcraftImproved);
            }
            if (playerAttacked && battle.LastSpecialUsed == FearSpecial.BrineMist)
                yield return battleStage.Strike(false, false, false, () => FloatCombatText("Waterlogged", 0, RpgUi.Gold), FearSpecial.BrineMist, reduced: reduceStoryMotion);
            if (playerAttacked && (battle.LastSpecialDamage > 0 || FearSpecials.IsOverhead(battle.LastSpecialUsed)) && battle.PendingDamage == 0)
                yield return battleStage.Strike(false, battle.LastPassiveBlocked > 0 && battle.LastIncomingDamage <= battle.LastPassiveBlocked,
                    battle.WarriorHealth == 0, () =>
                    {
                        ShowDamageCue(battle.LastHeroHitDamage, battle.LastTemporaryHealthSpent, poison: battle.LastPoisonHurt);
                        UpdateBattleVitals();
                    }, battle.LastSpecialUsed, battle.LastPassiveTechnique, reduced: reduceStoryMotion);
            if (battle.LastPoisonHurt) yield return battleStage.ShowPoisonDrop(reduceStoryMotion);
            if (battle.LastEnemyHealing > 0)
                yield return battleStage.ShowEnemyHealing(UpdateBattleVitals);
            if (battle.LastMiracleDamage > 0)
                yield return battleStage.Strike(true, false, battle.EnemyHealth == 0, PresentMiracleImpact);
            if (battle.LastBurnExtinguished || battle.LastBurnDamage > 0)
                yield return PresentBurnDamage();
            battleStage.ClearPowerUp();
            battleStage.ClearFear();
            UpdateBattleVitals();
            PlayItemRecovery(battle.LastPoulticeHealing + battle.LastGiftHealing, 0, inBattle: true);
            while (recoveryAnimation != null) yield return null;
        }

        private void PresentMiracleImpact()
        {
            ShowDamageCue(battle.LastMiracleDamage, enemy: true);
            UpdateBattleVitals();
        }

        private IEnumerator PresentBurnDamage()
        {
            ShowDamageCue(battle.LastBurnDamage);
            yield return battleStage.ShowBurnResolution(battle.LastBurnExtinguished);
        }

        private void CloseQuestion()
        {
            if (MenuIsOpen || trivia == null || !trivia.IsFinished ||
                combatView != CombatView.Review)
                return;

            combatView = CombatView.Commands;
            reviewDock.gameObject.SetActive(false);
            trivia = null;
            activeQuestion = null;
            questionPanel.SetActive(false);
            if (altarQuestion)
            {
                altarQuestion = false;
                StartCoroutine(FinishAltarDay());
                return;
            }
            if (terrainProvision.HasValue)
            {
                terrainProvision = null;
                return;
            }
            if (InMosesQuiz)
            {
                ContinueMosesQuestion();
                return;
            }
            if (trapQuestion != null)
            {
                FinishTrapQuestion();
                return;
            }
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
            if (battle.Frogs != null)
            {
                run.Swarm = null;
                LeaveRegularEncounter();
                SyncAltar();
                ResumeBoard(run.AltarStanding ? $"Spirits scattered. Altar {run.AltarHp}/12 HP." : "The altar fell.");
                return;
            }
            if (battle.IsAngelTrial)
            {
                StartCoroutine(FinishAngelTrial());
                return;
            }

            if (battle.GroveSpirit)
            {
                StartCoroutine(FinishGrove());
                return;
            }
            if (battle.IsPickpocket && stolenItem.HasValue)
            {
                Treasure recovered = stolenItem.Value;
                stolenItem = null;
                OfferLoot(recovered, "The thief dropped your item.", text => ContinueAfterVictory());
                return;
            }
            var opponent = activeEncounter;
            if (opponent == null)
                return;

            if (race != null) wildWon = true;
            int level = opponent.Level;
            if (crossingSpirit >= 0)
            {
                LeaveRegularEncounter();
                exodus.DismissSpirit(crossingSpirit);
                crossingSpirit = -1;
                spiritsDefeated++;
                int oldLevel = run.HeroLevel;
                run.AddVictoryScore(level);
                ApplyPromotion(oldLevel);
                AdvanceCrossing();
                return;
            }
            bool capacityGained = occupation == HeroOccupation.ProdigalSon && leadershipVictories.Count < 3 &&
                leadershipVictories.Add($"{chapter}/{opponent.Origin}");
            bool idolVictory = run.Idol?.Standing == true && opponent == run.Idol.Bearer;
            LeaveRegularEncounter();
            RecordJosephRescue(opponent);
            int previousLevel = run.HeroLevel;
            run.AdvanceEdenTime(30);
            run.AddVictoryScore(level);
            string promotion = ApplyPromotion(previousLevel);
            int silverBefore = campaignLoot.Silver;
            int qualifyingAttackers = race != null || opponent.IsPatrol ? 0 : opponent.StartingAttackers;
            var result = campaignLoot.RollVictory(level, false, Random.Range(0, 100), startingAttackers: qualifyingAttackers);
            string source = race != null ? "runner" : opponent.IsPatrol ? "patrol" : "contact";
            int silverEarned = campaignLoot.Silver - silverBefore;
            int formationBonus = CampaignLoot.SilverAward(level, false, qualifyingAttackers) - CampaignLoot.SilverAward(level, false);
            LogSilverChange(source, silverBefore,
                $"origin={opponent.Origin} enemy={opponent.Enemy} level={level} attackers={opponent.StartingAttackers} formationBonus={formationBonus}");
            string bonusNote = formationBonus > 0 && silverEarned > CampaignLoot.SilverAward(level, false) ? " (includes formation bonus)" : "";
            string summary = $"+{CampaignLoot.VictoryPoints(level)} victory score | +{silverEarned} silver{bonusNote}" + promotion;
            if (capacityGained) summary += $"\nFaith capacity increased to {BoardMaxFaith}.";
            string loot = result.Found ? $"Loot found at {result.Chance}%." :
                $"No loot at {result.Chance}%. Voucher carried forward.";
            Treasure? drop = result.Found ? CampaignLoot.DrawRegularEnemy(chapter, level, Random.Range(0, 100), Random.Range(0, 100), treasures) : null;
            if (drop is Treasure rolled && treasures.OwnsArtifact(rolled)) loot = "";
            ShowVictoryRewards(drop, $"{summary}\n{loot}", DropUpgradeChance, idolVictory ? ReturnAfterBearer : ResumeAfterOrdinaryVictory);
        }

        private void ResumeAfterOrdinaryVictory(string result)
        {
            if (run.Explores && run.CanRoll)
                // The next roll ends this recovery window, even if patrols had already moved.
                edenRecoveryRoll = run.RollNumber;
            ResumeAfterEncounter(result);
        }

        private void ResumeAfterEncounter(string result)
        {
            LogGenesis("post-victory", $"{run.Position} | {run.RemainingSteps} moves | {result}");
            if (race != null) { FinishWildEncounter(result); return; }
            if (!TryResolveLandmark(result))
                ResumeBoard(result);
        }

        private void LeaveRegularEncounter()
        {
            if (battle.IsPickpocket) { pendingThief = null; threatenedItem = null; battleStage.SetThiefItem(null); }
            altarDefense = false;
            warriorHealth = battle.WarriorHealth;
            warriorFaith = battle.Faith;
            // Encounter cures leave the map source intact.
            CloseBattleView();
            if (race == null && battle.Frogs == null)
            {
                boardActors.Remove(activeEncounter);
                activeEncounter?.Defeat();
            }
            activeEncounter = null;
            battle = null;
            battlePanel.SetActive(false);
            battleVitals.transform.parent.gameObject.SetActive(false);
        }

        private void ResumeBoard(string result)
        {
            if (chestTrapReward)
            {
                chestTrapReward = false;
                AwardExplorationChest(result);
                return;
            }
            boardPanel.SetActive(true);
            if (run.RemainingSteps > 0)
            {
                StartCoroutine(Walk(result + " "));
                return;
            }

            message.text = string.IsNullOrWhiteSpace(result) ? "Roll the die to continue." : result;
            if (EdenRecoveryPending)
                message.text += "\nPatrols hold. Open Items to repair or swap armor before rolling.";
            UpdateControls();

            LogGenesis("board-resumed", $"{run.Position} | can roll {run.CanRoll} | patrol ready {EdenPatrolReady}");
            EventSystem.current?.SetSelectedGameObject(run.NeedsRoute ? upperButton.gameObject : rollButton.gameObject);
        }

        private void StartInnStay()
        {
            if (run.InnWaitMinutes > 0)
            {
                ResumeBoard(InnWaitMessage);
                return;
            }
            bool wounded = CanBenefitFromRest;
            bool hasQuiz = HasRestQuestions(itemQuestionDeck);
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
            innStay = !offerQuiz ? null : new InnStay(warriorHealth, HeroMaxHealth, warriorFaith, BoardMaxFaith);
            boardPanel.SetActive(false);
            skipWaystationButton.gameObject.SetActive(false);
            innBackdrop.SetActive(true);
            if (edenPaidStay && offerQuiz && !betweenBoards && treasures.Count(Treasure.FishCoin) == 0)
                OpenInnQuestion();
            else
                StartCoroutine(RevealInnkeeper());
        }

        private void OpenInnQuestion()
        {
            var tier = (QuestionDifficulty)innStay.Answered;
            var card = itemQuestionDeck.Draw(tier);
            if (card == null)
            {
                innStay = null;
                LogGenesis("inn-unavailable", tier.ToString());
                if (healingScroll)
                {
                    healingScroll = false;
                    ResumeBoard("No unused question remains for this scroll.");
                    return;
                }
                ShowInnPanel("No unused question remains. No silver charged.", RestContinueLabel);
                return;
            }
            OpenQuestion(card);
            LogGenesis("inn-question", $"{tier} | {card.Id}");
        }

        private IEnumerator WaitWhilePlaying(float seconds)
        {
            for (float elapsed = 0f; elapsed < seconds; elapsed += MenuIsOpen ? 0f : Time.unscaledDeltaTime)
                yield return null;
        }

        private bool churchPrayerReceived;
        private IEnumerator RevealInnkeeper()
        {
            yield return WaitWhilePlaying(0.35f);
            innkeeperPortrait.SetActive(false);
            string keeper = betweenBoards ? "Pastor Silas Ward" : "Keeper of the refuge";
            if (betweenBoards && !churchPrayerReceived)
            {
                churchPrayerReceived = true;
                int gift = Mathf.Clamp(BoardMaxFaith - warriorFaith, 0, 4);
                warriorFaith += gift;
                if (innStay != null)
                    innStay = CanBenefitFromRest
                        ? new InnStay(warriorHealth, HeroMaxHealth, warriorFaith, BoardMaxFaith) : null;
                run.RemoveWorldFear(gift);
                keeper += $" · Church prayer +{gift} Faith";
            }
            if (innStay == null)
            {
                string greetingLine = warriorHealth >= HeroMaxHealth
                    ? "You’re in good health. Take these words with you on the road."
                    : edenPaidStay ? "No healing quiz is available. Use a Fish Coin to recover, or leave with your 4 silver."
                    : "The gate is ready. Take these words with you on the road.";
                ShowInnPanel($"{keeper}\n{greetingLine}\n{PickRestScripture()}", RestContinueLabel);
                yield break;
            }
            string rule = "\nEach correct answer restores 25% of maximum HP and Faith.";
            string greeting = betweenBoards
                ? "Welcome to the church. Rest here is free between chapters, even if you stayed at a map inn today. Try four questions to recover HP and Faith, or travel onward."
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

            if (!healingScroll)
                return $"\nRest earned so far: {innStay.Healing} HP and {innStay.FaithRecovered} Faith.";
            return innStay.Healing > previousHealing ? "\nEarned 1 HP of rest." : "\nYour health is already full.";
        }

        private void ShowInnResult()
        {
            if (betweenBoards)
            {
                string outcome = $"You recovered {innStay.Healing} HP and {innStay.FaithRecovered} Faith.";
                ShowInnPanel($"Pastor Silas Ward\n{outcome}", RestContinueLabel);
                return;
            }
            string result = !innStay.CanStay ? "Rest denied\nYou need at least one correct answer to stay."
                : $"Rest granted\nYou recovered {innStay.Healing} HP and {innStay.FaithRecovered} Faith.";
            ShowInnPanel(result, "Continue on board");
        }

        private string RestContinueLabel => betweenBoards ? NextChapterLabel : "Continue on board";

        private void ShowInnPanel(string text, string buttonLabel, bool allowTravel = false)
        {
            innMessage.rectTransform.anchorMax = new Vector2(.94f, .95f);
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
            if (chapterLoading) return;
            if (betweenBoards && NextChapter is BoardChapter next &&
                !Application.CanStreamedLevelBeLoaded(ChapterScene(next)))
            {
                ShowInnPanel($"The game could not load {ChapterScene(next)}. Check that the full game folder was extracted together, then retry.", RestContinueLabel, allowTravel: true);
                return;
            }
            int hpBefore = warriorHealth, faithBefore = warriorFaith, silverBefore = campaignLoot.Silver;
            bool granted = innPaidWithCoin || (innStay?.CanStay ?? (edenPaidStay && edenTimeOnlyStay));
            bool stayed = false;
            if (!betweenBoards && granted && (!edenPaidStay || campaignLoot.Silver >= EdenInnPrice))
            {
                stayed = run.TryCompleteInnStay();
                if (stayed && edenPaidStay) campaignLoot.TrySpendSilver(EdenInnPrice);
            }
            if (betweenBoards || stayed)
            {
                warriorHealth += innStay?.Healing ?? 0;
                warriorFaith += innStay?.FaithRecovered ?? 0;
            }
            if (stayed)
                LogSilverChange("inn", silverBefore, $"timeOnly={edenTimeOnlyStay}");
            if (betweenBoards || stayed)
                LogEconomyRecovery(betweenBoards ? "waystation" : "inn", warriorHealth - hpBefore,
                    warriorFaith - faithBefore, $"coin={innPaidWithCoin} timeOnly={edenTimeOnlyStay}");
            string result = stayed
                ? "You rested camouflaged at the inn for 8 hours. You can stay again in 16 hours."
                : "No stay. No silver charged.";
            if (!betweenBoards)
            {
                LogGenesis("inn-finish", $"stayed={stayed} questions={innStay?.Answered ?? 0} correct={innStay?.CorrectAnswers ?? 0} coin={innPaidWithCoin} timeOnly={edenTimeOnlyStay} silver={campaignLoot.Silver}");
                edenPaidStay = edenTimeOnlyStay = false;
            }
            innStay = null;
            innPanel.SetActive(false);
            if (!betweenBoards) innBackdrop.SetActive(false);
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

            battleThanks = JosephFreedLine(activeEncounter);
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

        private void ApplyBattleGear()
        {
            battle.WeaponUpgrade = gear.Weapon;
            battle.AbsorbArmor = AbsorbWithArmor;
            battle.EmergencyArmorRepair = commit => ApplyFieldArmorRepair(true, commit);
            battle.HasLightweightArmor = () => gear.Worn(false).Lightweight;
            battle.PreviewArmor = damage => gear.Worn(false).Protection(damage, ChestResistance.None);
            battle.ArmorUpgrade = gear.Armor;
            battle.Resistance = gear.Storage.chestResistance;
        }

        private void StartBattle(BoardEncounter encounter)
        {
            if (BoardRun.UsesExploration(chapter) && encounter != null && encounter == run.Encounters.NightThief && pendingThief == null && BeginNightTheft(run.Position)) return;
            bool foundDuringRest = restInterception;
            restInterception = false;
            if (questions.Length == 0 && archiveDeck.Count + boardFallbackDeck.Count == 0)
            {
                message.text = "The encounter needs a reviewed question bank. Reset to try again.";
                UpdateControls();
                return;
            }

            if (encounter == null && run.Idol?.Standing == true && !groveSummoned)
            {
                StartCoroutine(SummonGrove());
                return;
            }
            bool spirit = groveSummoned && encounter == groveOpponent;
            bool lieutenant = constructFighting && constructOpponent == "Idol Bearer" || encounter != null && run.Idol?.Standing == true && encounter == run.Idol.Bearer;
            finalBlow = null;
            activeEncounter = encounter;
            nightOpponent = encounter != null && run.AtNight && (encounter == run.Encounters.NightShadow || encounter == run.Encounters.NightThief);
            firstBattleQuestion = true;
            bool isBoss = encounter == null;
            battleOpponent = encounter?.Enemy;
            bool cinderHerald = isBoss && chapter == BoardChapter.Noah;
            bool falseWitness = isBoss && chapter == BoardChapter.Abraham;
            bool sower = isBoss && chapter == BoardChapter.Jacob;
            bool griefBearer = isBoss && chapter == BoardChapter.Joseph;
            bool mosesCamp = isBoss && chapter == BoardChapter.Moses;
            string encounterId = mosesCamp ? "MosesCommander" : chapter == BoardChapter.Moses && encounter != null
                ? BoardEncounters.EgyptEncounterId(encounter.Enemy, encounter.IsPatrol) : isBoss ? (griefBearer ? "GriefBearer" : sower ? "SowerOfStrife" : falseWitness ? "FalseWitness" : cinderHerald ? "CinderHerald" : "FallenAngel") : encounter.Enemy.ToString();
            if (spirit) encounterId = "FallenAngel";
            var source = Resources.Load<TextAsset>($"Encounters/{encounterId}");
            var intro = source == null ? null : JsonUtility.FromJson<EnemyIntro>(source.text);
            battleThanksOptions = intro?.thanks;
            battleThanks = null;
            encounter?.RevealProfile();
            int level = encounter?.Level ?? 1;
            string displayName = intro?.displayName ?? (isBoss ? "Fallen Angel" : encounterId);
            if (displayName.StartsWith("Level 1 "))
                displayName = displayName.Substring("Level 1 ".Length);
            battleEnemyName = race != null ? (isBoss ? "The Accuser of Nebo" : WildName(wildEnemy) + (wildEnemy == 1 && level == 5 ? " (Lieutenant)" : "")) : isBoss ? displayName : $"Level {level} {displayName}";
            bool siege = encounter != null && encounter == swarmOpponent;
            if (siege) battleEnemyName = "Unclean Spirits";
            if(encounter?.Darkness!=null)battleEnemyName=encounter.Darkness=="RoaringLion"?"Roaring Lion":"Unclean Spirit";
            int enemyHealth = siege ? 12 : isBoss ? (intro?.health > 0 ? intro.health : TriviaBattle.BossStartingHealth)
                : OrdinaryHealth(intro, encounter, !constructFighting || constructRules == PlaytestRules, !spirit && !lieutenant && encounter != pendingThief && race == null && crossingSpirit < 0);
            if (isBoss && chapter is not (BoardChapter.Genesis or BoardChapter.Moses))
                enemyHealth += new System.Random(encounterSeed).Next(1, 7);
            bool seaSpirit = crossingSpirit >= 0 && encounter != null;
            if (seaSpirit) { enemyHealth = 22 + 4 * crossingSpirit; battleEnemyName = SpiritNames[crossingSpirit]; }
            bool captors = race != null && wildEnemy == 0 && !isBoss && !spirit && !lieutenant;
            bool rankedLieutenant = spirit || lieutenant || (!isBoss && race != null && wildEnemy == 1 && level == 5);
            var rank = rankedLieutenant ? TriviaBattle.FearRank.Lieutenant : isBoss ? TriviaBattle.FearRank.ChapterBoss :
                captors || seaSpirit ? TriviaBattle.FearRank.SubBoss : TriviaBattle.FearRank.Minion;
            if (race != null) enemyHealth = isBoss ? 54 : captors ? (level >= 10 ? 40 : 34) : wildEnemy == 1 && level == 5 ? 22 : wildEnemy is >= 1 and <= 4 ? 16 + 2*race.Pieces : 7;
            if (spirit || lieutenant)
            {
                enemyHealth = spirit ? 15 : enemyHealth + 4;
                battleEnemyName = spirit ? "Spirit of the Grove" : "Idol Bearer";
            }
            if (rank == TriviaBattle.FearRank.Minion && level >= 8)
                enemyHealth = Mathf.Min(enemyHealth, level >= 13 ? 28 : 22);
            bool thiefFight = encounter != null && (encounter == pendingThief || nightOpponent && encounter == run.Encounters.NightThief);
            if (thiefFight)
            {
                enemyHealth = 8 + Mathf.Min(2, level - 1);
                battleEnemyName = "Night Pilferer";
                battleOpponent = BasicEnemy.RopeCutter;
            }
            int bossLevel = 5 + (int)chapter;
            if (constructFighting && isBoss)
            {
                enemyHealth = Mathf.Max(1, enemyHealth + 2 * (constructEnemyLevel - bossLevel));
                bossLevel = constructEnemyLevel;
            }
            // Ordinary campaign encounters use the released tabletop rules. Construct keeps its selectable profiles.
            bool playtest = !constructFighting || constructRules == PlaytestRules;
            if (playtest && captors && level == 4) enemyHealth = 28;
            fearCheckedForQuestion = false;
            battle = seaSpirit ? new TriviaBattle(false, enemyHealth, warriorHealth, warriorFaith, occupation, level,
                crossingSpirit == 0 ? FearSpecial.WaterWave : crossingSpirit == 1 ? FearSpecial.Undertow : FearSpecial.BrineMist,
                FearSpecial.BrineMist, FearSpecial.Undertow, FearSpecial.WaterWave, FearSpecial.DarkGuard, FearSpecial.Pressure, FearSpecial.Renewal) : captors ? new TriviaBattle(false,enemyHealth,warriorHealth,warriorFaith,occupation,level,FearSpecial.PincerStrike,FearSpecial.CoveringGuard) : sower
                ? new TriviaBattle(true, enemyHealth, warriorHealth, warriorFaith, occupation, bossLevel,
                    FearSpecial.VenomThorns, FearSpecial.DreadBlade, FearSpecial.DarkGuard, FearSpecial.Urgency, FearSpecial.CounterfeitReward,
                    FearSpecial.PlayerStunFaith, FearSpecial.PlayerStunItems)
                : falseWitness
                ? new TriviaBattle(true, enemyHealth, warriorHealth, warriorFaith, occupation, bossLevel,
                    FearSpecial.AccusingVoice, FearSpecial.FalseTestimony, FearSpecial.BorrowedFace, FearSpecial.Pressure)
                : cinderHerald
                ? new TriviaBattle(true, enemyHealth, warriorHealth, warriorFaith, occupation, bossLevel,
                    FearSpecial.EmberBrand, FearSpecial.CinderWave, FearSpecial.AshMantle, FearSpecial.CinderHaste)
                : isBoss && (griefBearer || chapter == BoardChapter.Wilderness)
                ? new TriviaBattle(true, enemyHealth, warriorHealth, warriorFaith, occupation, bossLevel,
                    griefBearer ? FearSpecial.FrostGale : FearSpecial.StormField, FearSpecial.DreadBlade,
                    FearSpecial.DarkGuard, FearSpecial.Renewal, FearSpecial.DreadCry)
                : isBoss && chapter == BoardChapter.Genesis
                ? new TriviaBattle(true, enemyHealth, warriorHealth, warriorFaith, occupation, bossLevel,
                    FearSpecial.EarthRampart, FearSpecial.DreadBlade, FearSpecial.DarkGuard, FearSpecial.Renewal, FearSpecial.DreadCry)
                : isBoss
                ? new TriviaBattle(true, enemyHealth, warriorHealth, warriorFaith, occupation, bossLevel,
                    FearSpecial.DreadBlade, FearSpecial.DarkGuard, FearSpecial.Renewal, FearSpecial.DreadCry)
                : new TriviaBattle(false, enemyHealth, warriorHealth, warriorFaith, occupation,
                    level, encounter.Special, FearSpecials.Followups(encounter.Enemy, encounter.Special, level));
            battle.ImmuneToPoison=TriviaBattle.PoisonProof(encounterId);
            battle.SkillResistances = intro?.skillResistances;
            battle.ConfigureFearRank(rank, rank == TriviaBattle.FearRank.Lieutenant && !spirit ? FearSpecial.ChainSnare :
                isBoss && chapter == BoardChapter.Wilderness ? FearSpecial.WaterWave : FearSpecial.None,
                charges: rank != TriviaBattle.FearRank.Minion && !spirit);
            battle.AssignFearMoves(encounter?.Enemy ?? BasicEnemy.Warrior, chapter, EnemyLoadoutSeed(encounter, bossLevel));
            if (thiefFight) battle.MakePickpocket();
            battle.TwinCaptors = captors;
            battle.GroveSpirit = spirit;
            battle.HasEmberMantle = cinderHerald;
            battle.BurnStrength = cinderHerald ? 2 : 1;
            battle.Inventory = treasures;
            if (UseFixtureSeed)
            {
                var fixtureRolls = new System.Random(encounterSeed);
                battle.RandomIndex = fixtureRolls.Next;
            }
            else battle.RandomIndex = max => UnityEngine.Random.Range(0, max);
            if (!constructFighting) battle.FaithPaid = RecordFaithPaid;
            battle.IntroductoryCall = leadershipVictories.Count == 0 && chapter == BoardChapter.Genesis && !battle.IsBoss;
            battle.ConfigureHero(run.HeroLevel, FaithCapacityBonus, hipInjury, pendingTrialHealth);
            battle.FirstAdvancedSkill = firstAdvancedSkill;
            battle.ChosenGift = spiritGift;
            battle.ConsumeImprovisedItem = item => treasures.TryConsume(item);
            battle.ScanMatchup = !isBoss ? ScanMatchup.Neutral
                : cinderHerald ? ScanMatchup.Weak : falseWitness ? ScanMatchup.Resistant : sower ? ScanMatchup.Immune : ScanMatchup.Neutral;
            battle.EnterPoisoned(boardPoison || boardEffects.Bane == BoardBane.PoisonCloud);
            battle.WorldSlowed = boardEffects.Bane == BoardBane.Slowed;
            battle.MapFaithReservation = BoardFaithReservation;
            battle.LethalTreasure = () => treasures.TryConsume(Treasure.ScarletCord);
            battle.StatusWard = robeActive;
            battle.FirstStrikeBonus = jawboneHit ? 4 : 0;
            jawboneHit = enemyWeakened = false;
            pendingTrialHealth = 0;
            ApplyBattleGear();
            if (siege) battle.StartSiege();
            if (isBoss && run.Waves > 0) battle.DeductSummons(run.Waves);
            if (siege || !constructFighting || constructRules != 0)
                battle.StartTabletop(!constructFighting || constructRules != 2, run, playtest, playtest && griefBearer && isBoss && bossLevel == 9);
            LogGenesis(isBoss ? "boss-contact" : "encounter-start", encounterId);
            UpdateBattleVitals();
            boardPanel.SetActive(false);
            prototypeAudio.PlayEncounter(isBoss || spirit);
            if (siege || thiefFight || constructFighting || intro == null)
            {
                EnterCampaignBattle();
                return;
            }

            encounterBadge.text = mosesCamp ? "Sub-boss encounter" : isBoss ? "Boss encounter" : $"Enemy level {level}";
            enemyIntroName.text = race == null ? displayName : battleEnemyName;
            enemyTaunt.text = intro.taunts != null && intro.taunts.Length > 0
                ? intro.taunts[Random.Range(0, intro.taunts.Length)] : intro.taunt;
            enemyTaunt.text = JosephAttackerLine(encounter) ?? enemyTaunt.text;
            if (captors) {encounterBadge.text="Mini-boss encounter";enemyTaunt.text="The shield covers the spear. Disable either captor to break their teamwork. Defeat both to free Moses.";}
            if (race != null && isBoss) enemyTaunt.text = "After forty years, do you still trust the One who led you?";
            if (encounter?.IsPatrol == true)
                enemyTaunt.text = (foundDuringRest
                    ? altarDefense ? "A patrol found the altar. Defeat it to hold this ground." : "A patrol found you before you could recover. The rest attempt was spent."
                    : "A roaming enemy blocks your path. Your roll ends here.") + "\n\n" + enemyTaunt.text;
            if (encounter != null && encounter == run.Idol?.Bearer)
                enemyTaunt.text = (run.Idol.Standing ? "Defeat the idol bearer to break the idol." : "Defeat the builder to stop the idol.") + "\n\n" + enemyTaunt.text;
            safePassageButton.gameObject.SetActive(!altarDefense && !run.BearerAtHero && !isBoss && treasures.Count(Treasure.SafePassage) > 0);
            UpdateEscapeChoices(!altarDefense && !isBoss && !spirit && !run.BearerAtHero);
            aaronIntroButton.gameObject.SetActive(!isBoss && treasures.Count(Treasure.AaronSerpentRod) > 0 && warriorFaith >= 6);
            if (spirit || lieutenant)
            {
                encounterBadge.text = "Lieutenant";
                enemyIntroName.text = battleEnemyName;
                if (spirit) enemyTaunt.text = "The idol anchors this spirit. Ordinary blows deal half damage, rounded up. Blessed attacks pierce its guard.";
                safePassageButton.gameObject.SetActive(false);
            }
            if (seaSpirit)
            {
                enemyIntroName.text = battleEnemyName;
                enemyTaunt.text = "A spirit blocks the passage through the Red Sea.";
                enemyPortrait.texture = PrototypeArt.ReadTexture(SpiritArt[crossingSpirit]);
            }
            else if (race != null && isBoss) enemyPortrait.texture = BattleStage.CelestialArt(chapter,"Idle",0);
            else enemyPortrait.texture = race != null && encounter != null ? PrototypeArt.ReadTexture(WildRunnerArt(encounter.Enemy)) : Resources.Load<Texture2D>(intro.portrait);
            if (enemyPortrait.texture != null)
                enemyPortrait.GetComponent<AspectRatioFitter>().aspectRatio =
                    (float)enemyPortrait.texture.width / enemyPortrait.texture.height;
            enemyPortrait.gameObject.SetActive(enemyPortrait.texture != null);
            beginBattleButton.GetComponentInChildren<TMP_Text>(true).text=CanFightFormation && FormationSize>1?$"Begin Battle ({FormationSize})":"Begin Battle";
            bool passage = safePassageButton.gameObject.activeSelf;
            RpgUi.Place((RectTransform)beginBattleButton.transform, passage ? .46f : .315f, .058f, passage ? .85f : .685f, .219f);
            enemyIntroPanel.SetActive(true);
            if (battle.ScanMatchup != ScanMatchup.Neutral)
                enemyTaunt.text += $"\n{(battle.ScanMatchup == ScanMatchup.Weak ? "Vulnerable to" : battle.ScanMatchup == ScanMatchup.Resistant ? "Resistant to" : "Immune to")} Scan Weakness.";
            EventSystem.current?.SetSelectedGameObject(beginBattleButton.gameObject);
        }

        private void BeginBattle()
        {
            if (ItemRollInProgress || !enemyIntroPanel.activeSelf || battle == null)
                return;

            enemyIntroPanel.SetActive(false);
            EnterCampaignBattle();
        }

        private void EnterCampaignBattle()
        {
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
            if(constructFighting)
            {
                CreateConstructControls();
                if(battle.Tabletop&&occupation==HeroOccupation.BibleScholar&&battle.Frogs==null&&!battle.IsAngelTrial&&!battle.IsPickpocket)
                {
                    battle.Elior=run.Companion(run.HeroLevel);
                    battle.Elior.StartFight();
                }
                PrepareSimulationStage();
                ShowBattleTurn();
                return;
            }
#endif
            BeginFormation();
        }

        private void UseSafePassage()
        {
            if (altarDefense || run.BearerAtHero || ItemRollInProgress || !enemyIntroPanel.activeSelf || battle == null || battle.IsBoss ||
                !treasures.TryConsume(Treasure.SafePassage))
                return;
            enemyIntroPanel.SetActive(false);
            LeaveRegularEncounter();
            ResumeAfterEncounter("Safe Passage cleared the encounter.");
        }

#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
        private void PrepareSimulationStage()
        {
            if (activeEncounter != null) activeEncounter.Fought = true;
            HideBoardRenderers();
            battleStage.Show(run.Position, occupation, battleOpponent, chapter, battle.IsAngelTrial, activeEncounter?.IsPatrol == true, activeEncounter?.Level ?? 1, gear.Weapon, EquippedCombatClip, battle.GroveSpirit, crossingSpirit);
            bool pilfererFight=battle.IsPickpocket || nightOpponent && activeEncounter==run.Encounters.NightThief;
            if(pilfererFight)battleStage.UsePilferer();
            battleStage.SetField(chapter,run.AtNight);
            battle.EnemyUsesRangedWeapon = battleStage.EnemyUsesRangedWeapon;
            battle.NormalizeTableReaction();
            if (nightOpponent && !pilfererFight) battleStage.ShadeNightEnemy();
            if (battle.IsPickpocket) battleStage.SetThiefItem(null);
            prototypeAudio.SetCombat(true, battle.IsBoss || battle.GroveSpirit, crossingSpirit >= 0);
            SetBattleStageLayout(true);
            battleVitals.transform.parent.gameObject.SetActive(true);
        }
#endif

        private void CloseBattleView()
        {
            ClearDamageCues();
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
            if (!visible && dummy)Destroy(dummy.gameObject);
            onBattleStage = visible;
            if (visible) RefreshBattleFrames();
            else
            {
                questionRect.localScale = Vector3.one;
                battlePanel.transform.localScale = Vector3.one;
            }
            playbackInputShield.SetActive(false);
            combatView = CombatView.Commands;
            reviewDock.gameObject.SetActive(false);
            if (!visible)
            {
                RpgUi.Place(questionRect,.19f,.15f,.81f,.87f);
                RpgUi.Place(questionPrompt.rectTransform,.05f,.685f,.95f,.845f);
                for(int i=0;i<verseBlanks.Length;i++)
                    RpgUi.Place((RectTransform)verseBlanks[i].transform,.04f+.23f*i,.56f,.26f+.23f*i,.67f);
                RpgUi.Place((RectTransform)verseSubmit.transform,.33f,.19f,.67f,.285f);
                if (wisdomButton != null) RpgUi.Place((RectTransform)wisdomButton.transform,.035f,.014f,.53f,.084f);
            }
        }

        private bool throwingPitch;
        private IEnumerator ThrowPitchThenAsk(BibleQuestion question)
        {
            throwingPitch = true;
            var encounter = battle;
            try
            {
                yield return battleStage.ShowPitchCast(false, reduceStoryMotion);
                if (battle == encounter)
                {
                    battleStage.SetTarCoat(battle.PitchQuestions > 0 && !battle.Waterlogged);
                    OpenQuestion(question);
                }
            }
            finally { throwingPitch = false; }
        }

        private Button tabletopReaction, tabletopClassReaction, tabletopCounter;
        private Button tabletopDodge, tabletopParry, tabletopPower, tabletopDetails;
        private IEnumerator BeginTableCounter()
        {
            var encounter = battle;
            if (combatView != CombatView.Commands || trivia != null || MenuIsOpen) yield break;
            bool miss = encounter.HarmlessStrike;
            int previousHp = encounter.WarriorHealth;
            int previousTemporary = encounter.TemporaryHealth;
            if (!encounter.TakeStrikeToCounter(out string impact)) yield break;
            battleStage.EndVeil();
            int lost = Mathf.Max(0, previousHp - encounter.WarriorHealth);
            if (!constructFighting) run.RecordWarriorDamage(lost);
            int temporaryLost = previousTemporary - encounter.TemporaryHealth;
            LogGenesis("counter-incoming", $"{encounter.RoundNumber} | {encounter.TableMove} | {impact} | {encounter.Turn}");
            battlePanel.SetActive(false);
            combatView = CombatView.Playback;
            reviewDock.gameObject.SetActive(false);
            playbackInputShield.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(null);
            if (miss)
            {
                battleStage.ClearFear();
                FloatCombatText("Miss", 1, RpgUi.Health);
                UpdateBattleVitals();
            }
            else
            {
                yield return battleStage.Strike(false, false, encounter.IsFinished, () => {
                    UpdateBattleVitals();
                    ShowDamageCue(lost, temporaryLost);
                },
                    special: encounter.TableMove, reduced: reduceStoryMotion);
            }
            playbackInputShield.SetActive(false);
            if (battle != encounter || !onBattleStage) yield break;
            combatView = CombatView.Commands;
            ShowBattleTurn();
        }
        private void ShowTabletopOptions()
        {
            battle.NormalizeTableReaction();
            bool reaction = battle.EnemyAction && !battle.CounterCommitted;
            var order = battle.Order;
            string first = order.HeroFirst ? "hero first" : "enemy first";
            string header = $"Round {battle.RoundNumber} | {first} | Roll in round {order.NextRoll}" +
                (order.Parry>0 ? $" (Parry +{order.Parry})" : "");
            int minimum = Mathf.Max(1, battle.TableGuard - battle.HitBonus);
            var allowed = System.Linq.Enumerable.Range(0,4).Where(i => TierAvailable((QuestionDifficulty)i)).ToArray();
            string threshold = allowed.Any(i => i + 1 >= minimum) ? $"Hit on {DifficultyName((QuestionDifficulty)(minimum - 1))}+" : "No available tier can hit";
            string attackName = battle.Frogs != null ? (battle.Protecting ? "Protect altar" : "Defend self") : battle.TableMove == FearSpecial.None ? "Weapon strike" : FearSpecials.Name(battle.TableMove);
            battlePrompt.text = reaction ? $"Incoming \u00b7 {attackName} \u00b7 {battle.IncomingWeapon} HP"
                : $"Your turn \u00b7 Round {battle.RoundNumber}";
            string breakdown = $"{header} | Hero Strike +{battle.HitBonus} vs {battle.EnemyDefenseLabel} {battle.TableGuard} | Enemy Soak {battle.EnemySoak}";
            if (reaction)
            {
                breakdown += $" | Incoming Strike {battle.EnemyStrike} | Dodge +{battle.DodgeBonus}";
                if (battle.CanTableParry) breakdown += $" | {battle.ParryLabel} {battle.ReactionChance}% after a correct answer";
            }
            else breakdown += $" | {threshold}";
            if (!tabletopDetails)
                tabletopDetails = AddButton("Details", (RectTransform)battlePanel.transform, .86f,.98f,
                    () => { pointerTooltips = false; tabletopDetails.Select(); }, .81f,.98f);
            tabletopDetails.gameObject.SetActive(true);
            if (battle.VeiledDefense) battlePrompt.text += " | Bible-wide question";
            RpgUi.Place(battlePrompt.rectTransform,.025f,.81f,.85f,.98f);
            if (battle.Gathering) battlePrompt.text = "Gather Dread · Attack while the boss charges";
            else if (reaction) battlePrompt.text += $" | {battle.IncomingAttackKind}";
            string moveName = FearSpecials.Name(battle.TableMove);
            if (reaction && !battle.Gathering && battle.TableMove != FearSpecial.None &&
                (warnedEncounter != battle || warnedRound != battle.RoundNumber))
            {
                warnedEncounter = battle;
                warnedRound = battle.RoundNumber;
                battleStage.ReadyFear(battle.TableMove, reduceStoryMotion);
            }
            if (reaction && battle.Frogs == null && !battle.Gathering)
                battleStage.WarnIncoming(battle.TableMove, battle.IncomingAttackKind, battle.IncomingWeapon, reduceStoryMotion);
            else battleStage.EndWarning();
            tabletopHelp.Clear();
            tabletopHelp[tabletopDetails] = battle.Gathering
                ? breakdown + "\nAttack during the charge. A correct answer limits the draw to 4, 2, 1 or 0 Fear from Easy through Very Hard."
                : breakdown;
            if (battle.CounterCommitted) battlePrompt.text = $"Counterattack \u00b7 Round {battle.RoundNumber}";
            saveFaithButton.gameObject.SetActive(false);
            commandReminder.gameObject.SetActive(false);

            if (tabletopReaction == null)
                tabletopReaction = AddButton("Block", (RectTransform)battlePanel.transform, 0,.2f, () => SelectTableDefense(false));
            if (!tabletopDodge)
                tabletopDodge = AddButton("Dodge", (RectTransform)battlePanel.transform, 0,.2f, () => SelectTableDefense(true));
            tabletopReaction.gameObject.SetActive(reaction && battle.CanTableBlock);
            tabletopDodge.gameObject.SetActive(reaction && !battle.Gathering);
            tabletopDodge.interactable = battle.CanTableDodge && !battle.ClassReactionCommitted;
            if (!tabletopParry)
                tabletopParry = AddButton("Parry", (RectTransform)battlePanel.transform, 0, 1, SelectParry);
            tabletopParry.gameObject.SetActive(reaction && !battle.Gathering && occupation != HeroOccupation.Minister &&
                (!battle.Disarming || battle.CanTableParry));
            tabletopParry.interactable = battle.CanTableParry && !battle.ClassReactionCommitted;
            tabletopDodge.GetComponentInChildren<TMP_Text>().text = battle.CanTableDodge ? "Dodge" : "Dodge\nNo projectiles";
            tabletopParry.GetComponentInChildren<TMP_Text>().text = battle.CanTableParry ? battle.ParryLabel : "Parry\nMelee only";
            tabletopHelp[tabletopParry] = battle.Disarming
                ? "A correct answer can reduce a powered melee attack to an ordinary hit. No counter damage."
                : "Parry a melee hit to reduce damage and roll to counter. Hard and Very Hard counters improve next initiative.";
            if (!tabletopPower)
                tabletopPower = AddButton("Defense", (RectTransform)battlePanel.transform, 0, 1, () =>
                {
                    if (MenuIsOpen || trivia != null || battle == null || !battle.TryPowerDefense()) return;
                    LogGenesis("reaction", battle.PowerDefense.Name);
                    UpdateBattleVitals();
                    ShowTabletopOptions();
                });
            tabletopPower.gameObject.SetActive(reaction && battle.OffersPowerDefense);
            tabletopPower.interactable = battle.CanPowerDefend;
            tabletopPower.GetComponentInChildren<TMP_Text>().text = $"{battle.PowerDefense.Name}\n{battle.PowerDefense.Cost} Faith";
            tabletopHelp[tabletopPower] = battle.PowerDefense.Description;
            if (!constructFighting)
            {
                RpgUi.Place((RectTransform)tabletopReaction.transform, .025f, .04f, .27f, .34f);
                if (tabletopCounter == null)
                    tabletopCounter = AddButton("Counterattack", (RectTransform)battlePanel.transform, .28f, .515f,
                        () => StartCoroutine(BeginTableCounter()), .04f, .34f);
                tabletopCounter.gameObject.SetActive(reaction && battle.CanCounter);
                if (battle.CanCounter)
                    tabletopCounter.GetComponentInChildren<TMP_Text>().text = $"Counter\nTake {battle.CounterHpAtRisk} HP to counter";
                tabletopHelp[tabletopCounter] = $"The enemy strikes first. Up to {battle.CounterHpAtRisk} HP is at risk after protection. If you survive, choose your attack question.";
            }
            tabletopReaction.interactable = battle.CanTableBlock && !battle.ClassReactionCommitted;
            tabletopReaction.GetComponentInChildren<TMP_Text>().text = battle.BasicBlockName + "\n0 Faith";
            if (tabletopClassReaction == null)
                tabletopClassReaction = AddButton("Class reaction", (RectTransform)battlePanel.transform, .46f, .82f, () => {
                    string announced = battle.TableMove.ToString();
                    if (!battle.TryTableClassReaction()) return;
                    LogGenesis("reaction", $"{announced} | {battle.ReactionStatus}");
                    UpdateBattleVitals();
                    if (occupation == HeroOccupation.BibleScholar)
                    {
                        battlePanel.SetActive(false);
                        StartCoroutine(PresentTableRebuke());
                    }
                    else ShowTabletopOptions();
                }, .04f, .34f);
            if (!constructFighting)
                RpgUi.Place((RectTransform)tabletopClassReaction.transform, .525f, .04f, .82f, .34f);
            tabletopClassReaction.gameObject.SetActive(reaction && !battle.PowerDefenseCommitted && (battle.CanTableClassReaction || battle.ClassReactionCommitted));
            tabletopClassReaction.interactable = battle.CanTableClassReaction;
            if (tabletopClassReaction.gameObject.activeSelf)
                tabletopClassReaction.GetComponentInChildren<TMP_Text>().text = battle.ClassReactionCommitted ? battle.ReactionStatus : battle.ClassReactionCaption;
            tabletopHelp[tabletopClassReaction] = battle.ClassReactionCommitted ? battle.ReactionStatus :
                occupation == HeroOccupation.BibleScholar
                ? $"{battle.ClassReactionOffer}. Success cancels {moveName}. On resistance the move continues. The remaining attack still follows its melee/projectile reaction rules."
                : battle.ClassReactionOffer;
            tabletopHelp[tabletopReaction] = occupation == HeroOccupation.Minister ? "Take the strike with ordinary armor only." : $"{battle.BasicBlockName}: free. Correct answers absorb 1 to {battle.BasicBlockCapacity} damage according to your tier and enemy Strike. Armor applies afterward. Paid class protection is separate.";
            tabletopHelp[tabletopDodge] = battle.CanTableDodge ? $"Dodge +{battle.DodgeBonus}. Meet Strike to avoid all damage."
                : "Projectiles cannot be dodged. Block, use class protection, or accept the hit to Counterattack.";
            if (reaction && tabletopClassReaction.gameObject.activeSelf && occupation == HeroOccupation.Minister)
                tabletopHelp[tabletopClassReaction] = battle.LightShieldOffer;
            if (reaction) LayoutTableReactions();
            if (reaction && battle.Playtest && battle.TableMove is (FearSpecial.LightningStorm or FearSpecial.LightningStormII))
            {
                if (battle.OrdinaryStormBlock) battlePrompt.text += "\nLightning can shock through a block, even at 0 damage.";
                else if (battle.TableDodge) battlePrompt.text += "\nA successful dodge avoids shock.";
            }
            for (int i = 0; i < difficultyButtons.Length; i++)
            {
                var tier = (QuestionDifficulty)i;
                var button = difficultyButtons[i];
                button.gameObject.SetActive(true);
                button.interactable = TierAvailable(tier);
                interruptGlows[i].gameObject.SetActive(false);

                bool canHit = i + 1 >= minimum;
                bool crit = battle.PredictTableCritical(tier);
                string preview;
                if (reaction)
                {
                    // Never forecast protection or payment on a defense choice.
                    preview = "";
                }
                else
                {
                    string damage = battle.TableBaseDamage(tier).ToString();
                    int faith = battle.TableReward(tier);
                    string hit = crit ? (battle.TableDoubleStrikePrimed ? "Conditional Crit" : "Crit") : "Hit";
                    string aid = battle.CalledAllyBonus > 0 ? $" · Aid +{battle.CalledAllyBonus} before soak" : "";
                    preview = canHit ? $"{hit}  \u00b7  {damage} base DMG{aid}\n+{faith} Faith" : "Cannot Hit  \u00b7  0 DMG\n+0 Faith";
                }
                bool fire=!reaction&&battle.CommittedTechnique==CombatTechnique.CallFireDown;
                bool snake=!reaction&&battle.CommittedTechnique==CombatTechnique.WhiteSerpent;
                if(!reaction&&battle.PrayerReady)preview="Heal "+battle.PrayerPreview(i+1)+" HP";
                if(snake)preview=battle.SnakePreview(i+1).Forecast;
                if(fire)preview=battle.FireForecast(i+1);
                button.image.color = reaction ? new Color32(65,51,40,255) : !canHit ? RpgUi.Deep :
                    crit ? new Color32(104,77,38,255) : new Color32(66,80,64,255);
                button.GetComponentInChildren<TMP_Text>().text = DifficultyName(tier) + (preview.Length > 0 ? "\n" + preview : "");
            }
            RefreshNativeBattleMenu();
        }

        private IEnumerator PresentTableRebuke()
        {
            bool held = battle.TableMove == FearSpecial.None;
            if (held)
            {
                battleStage.EndVeil();
                battleStage.ClearFear();
                if (battle.HasEmberMantle) battleStage.SetPitchWeapon(false, false, reduceStoryMotion);
            }
            yield return battleStage.CastRebuke(held, reduceStoryMotion);
            // A held hand shatters at the incoming strike. A resisted cast shatters during casting.
            ShowBattleTurn();
        }

        private void ChooseAttackDifficulty(QuestionDifficulty difficulty)
        {
            if (battle?.Tabletop == true)
            {
                if (MenuIsOpen || combatView == CombatView.Playback || trivia != null || battle.IsFinished || !TierAvailable(difficulty)) return;
                if (battle.Turn == BattleTurn.ChooseAction && !battle.TryCommitFaith(0)) return;
                battlePanel.SetActive(false);
                var tableQuestion = constructFighting && !RealConstructQuestions
                    ? SimulatedQuestion(difficulty) : DrawCombatQuestion(difficulty);
                if (tableQuestion == null) { ShowBattleTurn(); return; }
                if (!battle.CommitTableDefense()) { ShowBattleTurn(); return; }
                OpenQuestion(tableQuestion);
                string label = battle.CounterCommitted ? "Counterattack" : battle.ClassReactionCommitted ? battle.ReactionName :
                    battle.EnemyAction ? battle.TableReactionName : battle.PowerCommitted ? battle.CommittedPowerName : "Strike";
                questionHeading.text = $"{label} | {DifficultyName(difficulty)}";
                return;
            }
            if (throwingPitch) return;
            if (InMosesQuiz) return;
            if (battle?.Turn == BattleTurn.ChooseAction && trivia == null && !MenuIsOpen && !AdvancementOpen && TierAvailable(difficulty)) CommitFaith(0);
            if (battle?.Turn != BattleTurn.AttackQuestion || trivia != null || AdvancementOpen || !TierAvailable(difficulty))
                return;

            PrepareEnemySpecial();
            var actual = battle.PickDifficulty(difficulty, TierAvailable, Random.Range(0, 100));
            if (constructFighting) battle.ApplyTwistedQuestion();
            var question = constructFighting ? SimulatedQuestion(actual) : DrawCombatQuestion(actual);
            if (question == null)
                return;

            battlePanel.SetActive(false);
            if (battle.ThrowStickyPitch(run)) StartCoroutine(ThrowPitchThenAsk(question));
            else OpenQuestion(question);
        }

        private bool TierAvailable(QuestionDifficulty difficulty)
        {
            if (InMosesQuiz)
                return MosesQuizHasTier(difficulty);
            if (battle.IsAngelTrial)
                return difficulty == QuestionDifficulty.VeryHard && BoardQuestionCountAt(difficulty) > 0;
            if (constructFighting) return (!RealConstructQuestions || CombatCountAt(difficulty) > 0) && battle.CanChooseAdvancedTier(difficulty) && !battle.LocksTier(difficulty, QuestionDifficulty.VeryHard);
            if (CombatCountAt(difficulty) == 0 || !battle.CanChooseAdvancedTier(difficulty))
                return false;

            var highest = QuestionDifficulty.Easy;
            for (int i = (int)QuestionDifficulty.VeryHard; i >= 0; i--)
            {
                if (CombatCountAt((QuestionDifficulty)i) == 0)
                    continue;
                highest = (QuestionDifficulty)i;
                break;
            }
            if (!battle.LocksTier(difficulty, highest))
                return true;

            for (int i = 0; i <= (int)QuestionDifficulty.VeryHard; i++)
            {
                var other = (QuestionDifficulty)i;
                if (CombatCountAt(other) > 0 && !battle.LocksTier(other, highest))
                    return false;
            }
            return difficulty == highest;
        }

        private string ResolveBattleQuestion(bool correct, bool? followUp)
        {
            if (battle.Tabletop)
            {
                var tier = wisdomOriginalTier ?? activeQuestion.Difficulty;
                string action = battle.CounterCommitted ? "Counterattack" : battle.EnemyAction ? battle.ClassReactionCommitted ? battle.ReactionName :
                    battle.TableReactionName : battle.CommittedTechnique.ToString();
                int round = battle.RoundNumber;
                battleStage.EndVeil();
                int hpBefore = battle.WarriorHealth, armorBefore = gear.Worn(false).HP;
                HoldSiegeVisuals();
                string result = battle.ResolveTabletop(correct, tier, run);
                LogArmorWear(armorBefore, action);
                if(battle.Elior!=null&&soloElior&&battle.GuardianEvent!=null&&battle.CompanionRoll==null)
                    StartCoroutine(EliorMove(soloElior,battle.GuardianCaught?"Catch":battle.GuardianEvent.StartsWith("Staff")?"Strike":"Pray"));
                if (!constructFighting) run.RecordWarriorDamage(hpBefore - battle.WarriorHealth);
                if (battle.Elior != null && battle.CompanionRoll is { } guardianRoll)
                    LogGenesis("companion-roll", $"Elior | {action} | {guardianRoll.LogDetails} | damage={battle.GuardianStrikeDamage}");
                LogGenesis("answer", $"{round} | {action} | {tier} | {activeQuestion.Id} | {(trivia.HasTimedOut ? "timeout" : correct ? "correct" : "wrong")} | {result} | {battle.Turn} | HP lost {hpBefore-battle.WarriorHealth} | bearer {battle.LastTableBearer}");
                return result;
            }
            if (battle.IsFinished && battle.WarriorHealth == 0 && battle.FieldResult != null) return battle.FieldResult;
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
            const int stunRoll = 1;
            battle.TryResolveQuestion(correct, wisdomOriginalTier ?? activeQuestion.Difficulty, run,
                Random.Range(0, 100), Random.Range(0, 100), Random.Range(0, 100), stunRoll, Random.Range(0, 100),
                Random.Range(1, 5), activeQuestion.Difficulty, followUp ?? true);
            battleStage.ShowField(battle, reduceStoryMotion);
            if (battle.LastSpecialUsed == FearSpecial.None)
                battleStage.ClearFear();
            int damageTaken = Mathf.Max(0, previousHealth - battle.WarriorHealth);
            run.RecordWarriorDamage(damageTaken);

            if (correct)
            {
                if (battle.LastDefended)
                    return $"{(battle.LastFireQuenched ? "Flames extinguished. " : "")}{(battle.LastGuardCritical ? "Critical hit! " : "")}{battle.DefenseName}: blocked {battle.LastDefendBlock} HP. Faith spent {battle.LastDefenseFaithSpent}, gained {battle.LastDefenseFaithEarned}." + EnemySpecialFeedback();
                string guardFeedback = battle.LastGuardBlocked > 0 ? $" Enemy guard blocked {battle.LastGuardBlocked} HP." : string.Empty;
                if (battle.LastRampartBlock > 0) guardFeedback += $" Stone blocked {battle.LastRampartBlock}. " + (battle.RampartHealth == 0 ? "Rampart shattered." : $"{battle.RampartHealth} stone HP left.");
                if (battle.LastSpecialAvoided != FearSpecial.None)
                    guardFeedback += $"\nYou avoided {FearSpecials.Name(battle.LastSpecialAvoided)}.";
                if (battle.LastTeamSize > 0)
                    guardFeedback += " " + HeroOccupations.Action(occupation, battle.LastTeamSize - 1, run.HeroLevel).Name + " landed.";
                if (battle.LastAllyDamage > 0)
                    guardFeedback += $" Ally strike: {battle.LastAllyDamage} damage.";
                if (battle.LeadershipCombat && run.HeroLevel >= 6)
                    guardFeedback += $" Next call: {battle.CallChance}%.";
                guardFeedback += EnemySpecialFeedback();
                if (battle.LastAttackMultiplier > 1)
                    guardFeedback += $"\n{TechniqueName(battle.LastAttackTechnique)} dealt {battle.LastAttackMultiplier}x damage.";
                if (battle.LastWeaponBonus > 0)
                    guardFeedback += $"\nWeapon upgrade added {battle.LastWeaponBonus} damage.";
                if (battle.WarriorHealth > previousHealth)
                    guardFeedback += $" Recovered {battle.WarriorHealth - previousHealth} HP.";
                return $"\n{battleEnemyName} loses {previousEnemyHealth - battle.EnemyHealth + battle.LastEnemyHealing} HP. " +
                    $"Faith gained: {battle.Faith - previousFaith + battle.LastFaithStolen}.{guardFeedback}";
            }

            int incoming = battle.LastIncomingDamage;
            string special = EnemySpecialFeedback();
            if (battle.LastAllyBlock > 0) special += $" Ally shield blocked {battle.LastAllyBlock} HP.";
            if (battle.LastPassiveTechnique == CombatTechnique.DivineIntervention)
                special += "\nDivine Intervention saved you at 1 HP.";
            else if (battle.LastPassiveBlocked > 0)
                special += $"\nFieldcraft blocked {battle.LastPassiveBlocked} HP.";
            if (battle.LastArmorBlocked > 0)
                special += $"\nArmor upgrade blocked {battle.LastArmorBlocked} HP.";
            if (battle.LastTemporaryHealthSpent > 0)
                special += $"\nBlessed absorbed {battle.LastTemporaryHealthSpent} HP.";
            if (battle.LastSpecialUsed == FearSpecial.Renewal || battle.LastFaithStolen > 0 && incoming == 0)
                return special;
            return special + (battle.PendingDamage > 0 ? $"\nIncoming hit: {incoming} HP."
                : $"\nEnemy hit: {incoming} HP. Hero lost {damageTaken} HP.");
        }

        private void ResolveDefense(bool useShield)
        {
            if (battle?.Turn != BattleTurn.ChooseDefense)
                return;

            bool sacrificing = useShield && battle.BackpackDefense;
            int previousHealth = battle.WarriorHealth;
            if (!battle.TryResolveDefense(useShield, useShield && occupation == HeroOccupation.FutureWarrior ? Random.Range(0, 100) : 0,
                Random.Range(0, 100)))
                return;

            int damageTaken = Mathf.Max(0, previousHealth - battle.WarriorHealth);
            run.RecordWarriorDamage(damageTaken);
            int blocked = battle.LastDefenseBlocked;
            string result = !useShield || sacrificing ? string.Empty : blocked > 0
                ? $"{HeroOccupations.Defense(occupation, run.HeroLevel).Name} blocked {blocked} HP. "
                : $"{HeroOccupations.Defense(occupation, run.HeroLevel).Name} failed. ";
            result += $"Hero lost {damageTaken} HP.";
            if (battle.LastMiracleDamage > 0)
                result += $" Working of Miracles reflected {battle.LastMiracleDamage} HP.";
            if (battle.LastBurnDamage > 0)
                result += $" Burning dealt {battle.LastBurnDamage} HP.";
            if (InMosesQuiz)
            {
                if (blocked > 0) prototypeAudio.PlayDefense(occupation);
                ShowDamageCue(damageTaken, onBoard: true);
                ContinueMosesQuestion();
                return;
            }
            battlePanel.SetActive(false);
            var action = PresentBattleDefense(useShield && !sacrificing, blocked > 0, result);
            if (onBattleStage && combatView == CombatView.Defense)
            {
                resolvedEffect += "\n" + result;
                StartCoroutine(PlayThenReview(action, resolvingDefense: true));
            }
            else StartCoroutine(action);
        }

        private IEnumerator PresentBattleDefense(bool usedAbility, bool blocked, string feedback)
        {
            var technique = usedAbility ? (occupation == HeroOccupation.FutureWarrior
                ? CombatTechnique.ShieldOfFaith : CombatTechnique.SteadyMind) : battle.LastPassiveTechnique;
            if (usedAbility)
                yield return battleStage.PowerUp(defense: true, technique);
            yield return battleStage.Strike(false, blocked, battle.IsFinished, () =>
            {
                battleStage.ClearPowerUp();
                battleStage.ClearFear();
                if (blocked) FloatCombatText("Blocked", 2, RpgUi.Gold);
                ShowDamageCue(battle.LastHeroHitDamage, battle.LastTemporaryHealthSpent, poison: battle.LastPoisonHurt);
                UpdateBattleVitals();
            }, battle.LastSpecialUsed, technique, reduced: reduceStoryMotion, stance: battle.LastDefended && (battle.LastDefendBlock > 0 || occupation == HeroOccupation.Archaeologist),
                stanceBlocked: battle.LastDefendBlock > 0, scanDodge: battle.LastScanDodge, improvedCover: battle.FieldcraftImproved);
            if (battle.LastPoisonHurt) yield return battleStage.ShowPoisonDrop(reduceStoryMotion);
            if (battle.LastBurnDamage > 0)
                yield return PresentBurnDamage();
            if (battle.LastMiracleDamage > 0)
                yield return battleStage.Strike(true, false, battle.EnemyHealth == 0, PresentMiracleImpact);
            PlayItemRecovery(battle.LastPoulticeHealing, 0, inBattle: true);
            while (recoveryAnimation != null) yield return null;
            if (combatView != CombatView.Playback) ShowBattleTurn(feedback);
        }

        private void CommitFaith(int amount) => CommitAttack(amount, false);

        private void CommitAttack(int amount, bool enhanced)
        {
            if (battle != null && battle.TryCommitFaith(amount, enhanced))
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

        private void ReactWithRebuke()
        {
            if (!battle.TryReactWithRebuke()) return;
            UpdateBattleVitals();
            battlePanel.SetActive(false);
            StartCoroutine(PresentRebukeReaction());
        }

        private IEnumerator PresentRebukeReaction()
        {
            if (battle.RebukeHeld) battleStage.ClearFear();
            yield return battleStage.CastRebuke(battle.RebukeHeld, reduceStoryMotion);
            ShowBattleTurn();
        }

        private IEnumerator ChargeAttackAbility()
        {
            if (battle.PowerCommitted)
                yield return battleStage.ClassActivation(occupation, 2, reduceStoryMotion);
            else if (battle.CommittedTechnique == CombatTechnique.ScripturalRebuke)
                yield return battleStage.CastRebuke(battle.RebukeHeld, reduceStoryMotion);
            else if (battle.CommittedTechnique == CombatTechnique.None)
                yield return battleStage.ClassActivation(occupation, battle.CommittedActionSlot, reduceStoryMotion);
            else
                yield return battleStage.PowerUp(defense: false, battle.CommittedTechnique);
            ShowBattleTurn();
        }

        private bool NeedsQuestions => (battle?.Turn is BattleTurn.AttackQuestion or BattleTurn.ChooseAction) &&
            (StoryEnemy ? (!constructFighting || RealConstructQuestions) &&
                !Enumerable.Range(0,4).Any(i => EnemyQuestions((QuestionDifficulty)i).HasRegular((QuestionDifficulty)i))
            : questionDeck.Count + (abrahamReviewDeck?.Count ?? 0) + boardFallbackDeck.Count + archiveDeck.Count +
                (battle.IsAngelTrial ? 0 : chapterVerse.Count + generalVerse.Count) == 0);

        private void ShowBattleTurn(string defenseResult = null)
        {
            if(battle.Tabletop && battle.FieldcraftActive && !battle.IsFinished)
                SyncField(battleStage.DecoyStage,battle.FieldHealth,battle.FieldcraftImproved);
            if (constructFighting && battle.Turn == BattleTurn.Victory) { FinishConstructBattle(); return; }
            if (battle.GroveSpirit && battle.Turn == BattleTurn.Victory) { ContinueAfterVictory(); return; }
            if (HandleCombatSurvival(() => ShowBattleTurn(defenseResult))) return;
            if (constructFighting && battle.IsFinished) { FinishConstructBattle(); return; }
            if (battle.Turn == BattleTurn.Defeat)
            {
                if (TryCampaignMiracle("battle-" + battleEnemyName)) return;
                EndFailedBoardAttempt();
                ShowDefeat(battleEnemyName, true);
                return;
            }
            if (battle.SecondStrikePending)
            {
                if (battle.Faith >= 8 && battle.WarriorHealth > 0 && battle.EnemyHealth > 0 && !battle.IsFaithAbilityLocked("Double Strike"))
                {
                    OpenBoardConfirmation("Spend 8 Faith for a second strike?", () =>
                    {
                        if (battle.ResolveSecondStrike(true)) StartCoroutine(PlaySecondStrike());
                        else ShowBattleTurn();
                    }, () => { battle.ResolveSecondStrike(false); ShowBattleTurn(); });
                    return;
                }
                battle.ResolveSecondStrike(false);
            }
            if (battle.IsPickpocket && battle.ThiefAction == ThiefMove.Fled && battle.EnemyHealth > 0 &&
                battle.PendingDamage == 0 && battle.WarriorHealth > 0)
            {
                StartCoroutine(EscapeToBoard());
                return;
            }
            UpdateBattleVitals();
            if (InMosesQuiz) { ShowJourneyTurn(); return; }
            bool outOfQuestions = NeedsQuestions;
            bool choosingDifficulty = !outOfQuestions && battle.Turn == BattleTurn.AttackQuestion;
            bool choosingAction = !outOfQuestions && battle.Turn == BattleTurn.ChooseAction;
            LayoutCombatDock(choosingDifficulty || choosingAction);
            if ((choosingDifficulty || choosingAction) && !(battle.Tabletop && battle.EnemyAction)) battle.PrepareReadiness();
            if (!battle.Tabletop && (choosingDifficulty || choosingAction && battle.NeedsEarlyFear) && !InMosesQuiz)
                PrepareEnemySpecial();
            battleStage.SetDreadGuard(battle.ChargingQuestions > 0 && !battle.IsFinished, reduceStoryMotion);
            battleStage.SetRampart(battle.RampartHealth, reduceStoryMotion);
            battleStage.SetPitchWall(battle.PitchWallTurns > 0 && !battle.IsFinished, reduceStoryMotion);
            battleStage.SetTarCoat(battle.PitchQuestions > 0 && !battle.Waterlogged && !battle.IsFinished);
            bool cinderWindup = battle.Playtest && battle.HasEmberMantle && battle.EnemyAction && !battle.CounterCommitted &&
                battle.TableMove is (FearSpecial.FirebrandCharge or FearSpecial.CinderWave);
            battleStage.SetPitchWeapon((battle.CurseTurns > 0 || cinderWindup) && !battle.IsFinished,
                battle.CursePrimed || (cinderWindup && battle.TableMove == FearSpecial.CinderWave), reduceStoryMotion);
            battleStage.SetEmberMantle(battle.MantleHot && !battle.IsFinished, reduceStoryMotion);
            bool choosingDefense = battle.Turn == BattleTurn.ChooseDefense;
            if (!battle.Tabletop && onBattleStage && !InMosesQuiz && !battle.IsFinished &&
                (choosingDefense || battle.ArmedSpecial != FearSpecial.None))
            {
                var move = battle.ArmedSpecial;
                battleStage.WarnIncoming(move, TriviaBattle.AttackKindFor(move, battleStage.EnemyUsesRangedWeapon),
                    battle.PendingDamage, reduceStoryMotion, !choosingDefense && FearSpecials.GuardAmount(move)>0);
            }
            else if (battle.IsFinished || !battle.Tabletop) battleStage.EndWarning();
            bool regularVictory = battle.Turn == BattleTurn.Victory && !battle.IsBoss;
            bool bossVictory = battle.Turn == BattleTurn.Victory && battle.IsBoss;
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
                    BoardChapter.Joseph => "Victory\nThe false witnesses scatter. The road to Israel is open.",
                    BoardChapter.Noah => "Victory\nThe Cinder Herald retreats. The ark stands.",
                    _ => "Victory\nThe Fallen Angel’s ambush has failed."
                }
                    : battle.IsAngelTrial ? "Trial complete" : $"Villager freed\n\u201C{GetVillagerThanks()}\u201D",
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
                if (battle.IsPickpocket) battlePrompt.text += battle.HasStolenItem
                    ? $"\nHolding {TreasureInventory.Name(stolenItem.Value)}. Escape {battle.EscapeChance}% (2 Fear)."
                    : $"\nSteal {battle.StealChance}% on a miss." + (battle.Rushed ? " Rushed: next timer +20%." : "");
                if (battle.RebukeAttempted)
                    battlePrompt.text += battle.RebukeHeld ? "\nRebuke held. Fear silenced." : $"\n{battleEnemyName} resisted the Rebuke.";
                if(battle.PilfererEffect!=FearSpecial.None)battlePrompt.text+="\n"+battle.PilfererStatus;
                if (battle.WorldSlowed || battle.SkyCondition.Length > 0 || battle.HasExposure || battle.Believing || battle.ShelterPoints > 0) battlePrompt.text += "\n" + battle.FieldStatus;
                battleStage.ShowField(battle, reduceStoryMotion);
                if (battle.ChargingQuestions > 0) battlePrompt.text += $"\nGather Dread: guards 2 damage and gathers +2 local Fear per question ({battle.ChargingQuestions} remaining).";
                if (battle.RampartHealth > 0) battlePrompt.text += $"\nEarth Rampart: {battle.RampartHealth} stone HP. Excess damage hits the angel.";
                if (battle.CurseTurns > 0)
                    battlePrompt.text += battle.CursePrimed ? "\nFlaming smash! Defend and answer correctly to extinguish the +3 fire. Attacking risks a counterstrike." : "\nFire's Curse: flaming weapon (+3 damage). A correct answer sets up a smash.";
                if (battle.WallFollowUpReady) battlePrompt.text += "\nMiss now and the wall can become a Flamethrower (3 damage).";
                if (battle.PitchWallTurns > 0)
                    battlePrompt.text += $"\n{FearSpecials.Name(battle.ActivePitchWall)}: {battle.PitchWallTurns} turns. Douse with Traveler's Cloak (4 Faith). Crossing risks Burning ({battle.WallIgnitionChance}%).";
                if (battle.HasEmberMantle)
                    battlePrompt.text += battle.MantleHot ? (battle.ReachAttack ? "\nMantle hot: your whip is safe." :
                        battle.RangedAttack || battle.Defending ? "\nMantle hot: you are outside contact range." : $"\nMantle hot: contact risks Burning ({battle.EnemyChance(25)}%).")
                        : "\nEmber Mantle is cool: melee is safe.";
                if (battle.LeadershipCombat&&battle.EscortFight==null) battlePrompt.text += $"\nCall for Aid | {battle.CallChance}%";
                if (battle.QuestionEffect != FearSpecial.None)
                    battlePrompt.text += "\n" + FearSpecials.Name(battle.QuestionEffect) + " affects the next question.";
                if (battle.ArmedSpecial != FearSpecial.None)
                    battlePrompt.text += "\n" + EnemyTelegraph();
                if (battle.LockedFaithAbility != null)
                    battlePrompt.text += $"\n{(battle.ChainSnared ? "Chain Snare" : "False Testimony")} locked {battle.LockedFaithAbility} this turn.";
                if (battle.Burning)
                    battlePrompt.text += $"\nBurning: a correct {DifficultyName(battle.BurningTier)} or higher answer douses it.";
            }
            for (int i = 0; i < difficultyButtons.Length; i++)
            {
                var difficulty = (QuestionDifficulty)i;
                difficultyButtons[i].gameObject.SetActive(choosingDifficulty || choosingAction);
                int available = CombatCountAt(difficulty);
                difficultyButtons[i].interactable = choosingDifficulty && TierAvailable(difficulty);
                interruptGlows[i].gameObject.SetActive(false);
                bool lockedByEffect = choosingDifficulty && available > 0 && !difficultyButtons[i].interactable;
                difficultyLocks[i].SetLocked(lockedByEffect,
                    lockedByEffect ? $"Locked by {FearSpecials.Name(battle.QuestionEffect)}" : null, reduceStoryMotion);
                if (choosingDifficulty && battle.IsAngelTrial)
                {
                    difficultyButtons[i].gameObject.SetActive(difficulty == QuestionDifficulty.VeryHard);
                    if (difficulty == QuestionDifficulty.VeryHard)
                        difficultyButtons[i].GetComponentInChildren<TMP_Text>(true).text = "Very Hard\nBegin question";
                }
                else if (choosingDifficulty || choosingAction)
                {
                    var effective = battle.PickDifficulty(difficulty, TierAvailable, 99);
                    var alternative = battle.PickDifficulty(difficulty, TierAvailable, 0);
                    bool countersMove = difficultyButtons[i].interactable &&
                        battle.CanInterruptArmedSpecial(effective) && battle.CanInterruptArmedSpecial(alternative);
                    interruptGlows[i].gameObject.SetActive(countersMove);
                    int risk = battle.IncomingRisk(effective, run);
                    int faith = battle.HitFaith(effective);
                    string label = difficulty == QuestionDifficulty.VeryHard ? "Very Hard" : difficulty.ToString();
                    difficultyButtons[i].GetComponentInChildren<TMP_Text>(true).text = available == 0
                        ? $"{label}\nAll questions used"
                        : lockedByEffect ? label
                        : battle.Defending ? $"{label}\n{battle.DefensePreview(effective)}\n+{faith} Faith on correct"
                        : alternative != effective ? $"{label}\n{DifficultyName(effective)} or {DifficultyName(alternative)}\n{FearSpecials.Name(battle.QuestionEffect)}"
                        : $"{label}{(effective != difficulty ? $" → {DifficultyName(effective)}" : "")}\nHit {battle.HitDamage(effective)} HP · Risk {risk} HP\n{faith} Faith on a hit" + EnemyInterruptHint(effective);
                }
            }

            commandDetails.text = string.Empty;
            commandReminder.gameObject.SetActive(choosingAction);
            RefreshCombatBar(choosingAction, choosingDifficulty);
            saveFaithButton.gameObject.SetActive(choosingAction);
            shieldButton.gameObject.SetActive(choosingDefense);
            var defense = HeroOccupations.Defense(occupation, run.HeroLevel);
            string defenseDescription = occupation == HeroOccupation.FutureWarrior && choosingDefense
                ? $"{battle.CurrentShieldChance}% chance to block {battle.ShieldReduction(battle.PendingDamage)} HP"
                : defense.Description;

            if (battle.BackpackDefense) SetCommand(shieldButton, "Sacrifice", "Lose a random backpack item to avoid this hit", "ward");
            else SetCommand(shieldButton, $"{defense.Name}  |  {defense.Cost} Faith", defenseDescription, "ward");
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
            battleResetButton.gameObject.SetActive(outOfQuestions);
            pouchButton.GetComponentInChildren<TMP_Text>(true).text = PouchLabel;
            pouchButton.gameObject.SetActive((choosingAction || choosingDifficulty) && !battle.ItemsDisabled);
            battlePanel.SetActive(true);
            if (!outOfQuestions && !constructFighting && battle.CanCounter && battle.HarmlessStrike)
            {
                StartCoroutine(BeginTableCounter());
                return;
            }
            if (!outOfQuestions && battle.Tabletop && !battle.IsFinished) ShowTabletopOptions();
            else
            {
                tabletopReaction?.gameObject.SetActive(false);
                tabletopDodge?.gameObject.SetActive(false);
                tabletopParry?.gameObject.SetActive(false);
                tabletopPower?.gameObject.SetActive(false);
                tabletopDetails?.gameObject.SetActive(false);
                tabletopClassReaction?.gameObject.SetActive(false);
                tabletopCounter?.gameObject.SetActive(false);
            }
            if (!battle.Tabletop || battle.IsFinished) RefreshCommandSizing();
            ApplyCommandLayout(choosingAction || choosingDifficulty);
            var selectedButton = (choosingDifficulty || choosingAction) ? System.Array.Find(difficultyButtons, button => button.interactable)
                : choosingAction ? saveFaithButton
                : choosingDefense ? shieldButton
                : regularVictory ? continueBoardButton : bossVictory ? storyEndingButton
                : battleResetButton;
            EventSystem.current?.SetSelectedGameObject(selectedButton != null ? selectedButton.gameObject : null);
        }

        private static string DifficultyName(QuestionDifficulty difficulty) =>
            difficulty == QuestionDifficulty.VeryHard ? "Very Hard" : difficulty.ToString();

        private void UpdateBattleVitals()
        {
            if(battleStage)battleStage.SetStunPresentation(battle!=null&&battle.EnemyStunTurns>0&&!battle.IsFinished);
            if (onBattleStage && displayedBattle == battle && combatView == CombatView.Playback &&
                battle.WarriorHealth > presentedHeroHp && battle.LastPoulticeHealing + battle.LastGiftHealing == 0)
                FloatCombatText($"+{battle.WarriorHealth-presentedHeroHp} HP", 2, RpgUi.Faith);
            presentedHeroHp = battle.WarriorHealth;
            heroHealthLabel.text = $"{HeroOccupations.Name(occupation)} · Lv {run.HeroLevel}";
            enemyHealthLabel.text = battleEnemyName;
            bool showMantle = battle.HasEmberMantle && !battle.IsFinished;
            mantleBadge.gameObject.SetActive(showMantle);
            RpgUi.Place(enemyHealthLabel.rectTransform, .05f, .13f, showMantle ? .62f : .95f, .195f);
            if (showMantle)
            {
                mantleBadge.text = battle.MantleHot ? "MANTLE HOT" : "MANTLE COOL";
                mantleBadge.color = battle.MantleHot ? new Color32(255,168,76,255) : new Color32(139,215,239,255);
            }
            enemyHealthFill.parent.gameObject.SetActive(true);
            heroHealthNumber.text = $"{battle.WarriorHealth} / {battle.HeroMaxHealth} HP" +
                (battle.TemporaryHealth > 0 ? $"  +{battle.TemporaryHealth} temp" : "");
            enemyHealthNumber.text = battle.IsAngelTrial ? $"{battle.TrialCorrect} correct" : $"{ChapterEnemyHP} / {battle.EnemyMaxHealth} HP";
            if (battle.IsAngelTrial)
                enemyHealthFill.parent.gameObject.SetActive(false);
            if (displayedBattle != battle)
            {
                displayedBattle = battle;
                displayedFaith = battle.Faith;
                faithCueSeconds = 0f;
                faithChange.gameObject.SetActive(false);
                RpgUi.Place(heroHealthLabel.rectTransform, .05f, .13f, .95f, .195f);
            }
            if(UsesCombatFrames) PlaceCombatFrame((RectTransform)heroHealthLabel.transform.parent,LayoutPart.Hero);
            battleStage.SetChainSnare(battle.ChainSnared, reduceStoryMotion);
            battleStage.heroShocked = battle.ShockRank > 0;
            battleStage.heroChilled = battle.ChillRate > 0;
            battleStage.SetHeroConditions(battle.Burning, battle.Poisoned, !battle.PitchSuppressed && run.PitchMarked, reduceStoryMotion);
            battleStage.SetConfusion(battle.ScramblesAnswers && (trivia == null || !trivia.IsFinished), reduceStoryMotion);
            SetBarFill(enemyHealthFill, (float)ChapterEnemyHP / battle.EnemyMaxHealth);
            SetBarFill(warriorHealthFill, (float)battle.WarriorHealth / battle.HeroMaxHealth);
            RefreshCombatFaith();
            fighterFear.text = battle.EnemyStunTurns > 0
                ? $"Stunned · {battle.EnemyStunTurns} left"
                : battle.Frogs != null ? $"World Fear {run.Fear}" : race!=null && wildEnemy==0 ? $"Shared Fear  {battle.AvailableFear(run)}" : $"Fear {battle.AvailableFear(run)}  /  World {run.Fear}";
            battleVitals.text = $"Score  {run.Score:N0}" +
                $"   |   Gear {TriviaBattle.UpgradeChance(run.HeroLevel, battle.Faith)}%   |   Armor {gear.Worn(false).HP}/{gear.Worn(false).MaxHP}" +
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
                new Vector2(.025f,.853f), new Vector2(.31f,1.43f), RpgUi.Health);
            (enemyHealthLabel, enemyHealthNumber, enemyHealthFill) = AddFighterStatus("Enemy", banner,
                new Vector2(.66f,.853f), new Vector2(.90f,1.43f), RpgUi.Health);
            var enemyCard = (RectTransform)enemyHealthLabel.transform.parent;
            mantleBadge = DockText("Ember Mantle phase", enemyCard, .63f, .13f, .96f, .195f, 16f, RpgUi.Gold);
            mantleBadge.alignment = TextAlignmentOptions.MidlineRight;
            mantleBadge.fontStyle = FontStyles.Bold;
            mantleBadge.gameObject.SetActive(false);
            var heroCard = (RectTransform)heroHealthLabel.transform.parent;
            RpgUi.Place((RectTransform)warriorHealthFill.parent, .05f, .09f, .48f, .12f);
            combatFaithFill = Meter(heroCard, "Combat Faith meter", .54f, .09f, .95f, .12f, RpgUi.Faith);
            faithChange = DockText("Faith change", heroCard, .66f, .13f, .95f, .195f, 15f, RpgUi.Ivory);
            faithChange.alignment = TextAlignmentOptions.MidlineRight;
            faithChange.gameObject.SetActive(false);
            fighterFaith = DockText("Combat Faith", (RectTransform)heroHealthLabel.transform.parent,
                0.54f, 0.02f, 0.95f, 0.079f, 13f, RpgUi.Faith);
            fighterFear = DockText("Combat Fear", (RectTransform)enemyHealthLabel.transform.parent,
                0.54f, 0.02f, 0.95f, 0.079f, 13f, RpgUi.Fear);
            battleVitals = AddText("Battle Vitals", banner, new Vector2(.32f,.95f), new Vector2(.65f,.99f));
            battleVitals.fontSizeMax = 17f;
            battleVitals.outlineWidth=.26f;
            battleVitals.outlineColor=Color.black;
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
                    () => ChooseAttackDifficulty(difficulty), 0.402f, 0.648f);
                var card = (RectTransform)difficultyButtons[i].transform;
                interruptGlows[i] = RpgUi.InterruptGlow(card);
                difficultyLocks[i] = card.gameObject.AddComponent<DifficultyLockArt>();
                var reason = DockText("Difficulty lock reason", card, 0.04f, 0.02f, 0.96f, 0.29f, 13f, RpgUi.Muted);
                reason.alignment = TextAlignmentOptions.Midline;
                difficultyLocks[i].Initialize(difficultyButtons[i], reason);
            }

            saveFaithButton = AddButton("Save Faith", panel, .778f, .875f, () => CommitFaith(0), .045f, .34f);
            SetCommand(saveFaithButton, "Save Faith", "Attack without spending Faith.");
            battleResetButton = AddButton("Reset board", panel, 0.10f, 0.35f, OpenResetFromBattle, 0.17f, 0.40f);
            continueBoardButton = AddButton("Continue on board", panel, 0.30f, 0.70f, ContinueAfterVictory, 0.17f, 0.40f);
            storyEndingButton = AddButton("See what happens next", panel, 0.30f, 0.70f, ShowChapterEpilogue, 0.17f, 0.40f);
            shieldButton = AddButton("Shield of Faith", panel, 0.08f, 0.47f, () => ResolveDefense(true), 0.19f, 0.44f);
            takeHitButton = AddButton("Take the hit", panel, 0.53f, 0.92f, () => ResolveDefense(false), 0.19f, 0.44f);
            takeHitButton.GetComponentInChildren<TMP_Text>().text = "Take the hit\nKeep your Faith";
            pouchButton = AddButton("Treasure pouch", panel, .886f, .976f, ShowPouch, .045f, .34f);
            SetCommand(pouchButton, "Items", "Open the treasure pouch [I].", "pouch");

#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
            CreateCommandTabs(panel);
#endif
            BuildNativeBattleLayout();
            battlePanel.SetActive(false);
        }

        private void UseTreasure(Treasure item)
        {
            if(tactics!=null&&!FormationSupply(item))return;
            if (arranging && !MenuIsOpen && battle == null)
            {
                if (swapSource.HasValue) { treasures.MoveStack(swapSource.Value, item); swapSource = null; }
                else if (!treasures.MoveStack(item)) swapSource = item;
                ShowPouch();
                return;
            }
            if (MenuIsOpen || ItemRollInProgress || battle?.ItemsDisabled == true || boardEffectPrompt.activeSelf || statusPicker.activeSelf ||
                (battle == null ? UseBoardTreasure(item) : TryUseBattleCure(item))) return;
            if (battle == null)
            {
                if (item == Treasure.TravelersCloak && run.PitchMarked && warriorFaith >= TriviaBattle.CloakFaithCost &&
                    treasures.Count(item) > 0)
                {
                    PayBoardFaith(TriviaBattle.CloakFaithCost);
                    run.PitchMarked = false;
                    ReportBoardEffect("Traveler's Cloak removed Pitch Mark.");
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
            int sides = item == Treasure.PaulHandkerchief ? 6 : TreasureInventory.RecoveryDie(item);
            if (sides > 0)
            {
                if (treasures.Count(item) > 0 && battle.CanUseTreasure(item, run))
                    RollItemDice(item, sides, 1, roll => ApplyBattleTreasure(item, roll));
                return;
            }
            ApplyBattleTreasure(item);
        }

        private void ApplyBattleTreasure(Treasure item, int? healingRoll = null)
        {
            int oldHp = battle.WarriorHealth;
            int oldFaith = battle.Faith;
            int oldEnemyHp = battle.EnemyHealth;
            int oldStatusCount = battle.HarmfulStatuses(run).Count;
            bool wasTaunted=tactics?.Taunter!=null;
            bool doused = item == Treasure.TravelersCloak && battle.Burning;
            if (!treasures.TryUse(item, battle, run, healingRoll))
                return;
            if(item==Treasure.PiercingSpear){ClosePouch();StartCoroutine(SummonSpear());return;}
            if(tactics!=null)
            {
                tactics.Hero.HP=battle.WarriorHealth;
                tactics.Faith=battle.Faith;
                bool spentAttack = battle.CostsAttack(item);
                LogGenesis("item-used", $"{item} | HP {battle.WarriorHealth - oldHp} | spent attack {spentAttack} | Faith {battle.Faith - oldFaith} | formation");
                if(spentAttack)SpendSupplyPhase(wasTaunted&&tactics.Taunter==null);
                ClosePouch();
                return;
            }
            if (battle.HarmfulStatuses(run).Count < oldStatusCount)
                battle.NoteStatusCured();
            if (doused && !battle.Burning)
            {
                pouchPanel.SetActive(false);
                StartCoroutine(DouseWithCloak());
                return;
            }
            if (item == Treasure.TravelersCloak && !battle.CostsAttack(item))
            {
                battleStage.SetPitchWall(battle.PitchWallTurns > 0, reduceStoryMotion);
                RefreshUsedPouch($"Traveler's Cloak removed {battle.LastCloakStatus}.");
                return;
            }
            LogGenesis("item-used", $"{item} | HP {battle.WarriorHealth-oldHp} | spent attack {battle.CostsAttack(item)} | Faith {battle.Faith - oldFaith} | encounter");
            if (battle.CostsAttack(item) || battle.IsFinished || battle.Turn == BattleTurn.ChooseDefense) ClosePouch();
            else RefreshUsedPouch($"{TreasureInventory.Name(item)} used.  HP {battle.WarriorHealth - oldHp:+0;-0;0}  ·  Faith {battle.Faith - oldFaith:+0;-0;0}");
            UpdateBattleVitals();
            ShowDamageCue(oldEnemyHp - battle.EnemyHealth, enemy: true);
            PlayItemRecovery(battle.WarriorHealth - oldHp, battle.Faith - oldFaith, inBattle: true);
        }

        private IEnumerator DouseWithCloak()
        {
            yield return battleStage.ShowBurnResolution(true);
            ShowBattleTurn("Traveler's Cloak extinguished the flame.");
        }

        private void ClosePouch()
        {
            CancelGearDrag();
            characterWindow.SetActive(false);
            openedFromItems=false;
            arranging = false; swapSource = null;
            pouchPanel.SetActive(false);
            if(tactics!=null){NewPhase();return;}
            if (battle != null)
                ShowBattleTurn();
            else
            {
                boardPanel.SetActive(true);
                UpdateControls();
                EventSystem.current?.SetSelectedGameObject(rollButton.gameObject);
            }
        }



        private bool CanUseHealingScroll()
        {
            if (!run.CanRoll || moving || innStay != null || warriorHealth >= HeroMaxHealth)
                return false;
            return HasRestQuestions(itemQuestionDeck);
        }

        private RectTransform lootWindow;
        private Treasure? outgoingLoot;
        private Button confirmLoot;
        private TMP_Text incomingName,outgoingName,incomingInfo,outgoingInfo,lootCapacity;
        private RawImage incomingArt,outgoingArt;

        private void CreateLootPanel(Transform screen)
        {
            var shade=AddPanel("Inventory Full",screen,Vector2.zero,Vector2.one);
            shade.GetComponent<Image>().color=new Color32(14,8,4,115);
            lootPanel=shade.gameObject;
            var panel=lootWindow=AddPanel("Compare loot",shade,Vector2.zero,Vector2.one);
            VictoryFrame(panel,true);
            ShopText(panel,"New discovery",.035f,.853f,.46f,.97f,48,Highlight).fontStyle=FontStyles.Bold;
            lootCapacity=ShopText(panel,"",.04f,.762f,.46f,.852f,24,Parchment);
            ShopText(panel,"Choose a stack to replace",.47f,.905f,.96f,.977f,25,RpgUi.Gold);
            GearPanel(panel,"Divider",.499f,.23f,.501f,.71f,Brass);
            void Card(float x,string title,out RawImage art,out TMP_Text name,out TMP_Text info)
            {
                ShopText(panel,title,x,.65f,x+.44f,.728f,28,Highlight).fontStyle=FontStyles.Bold;
                art=PouchIcon(panel,x+.22f,.55f,147);
                name=ShopText(panel,"",x,.374f,x+.44f,.46f,30,Parchment);
                name.fontStyle=FontStyles.Bold;
                info=ShopText(panel,"",x,.22f,x+.44f,.373f,23,Parchment);
            }
            Card(.031f,"Take",out incomingArt,out incomingName,out incomingInfo);
            Card(.529f,"Leave behind",out outgoingArt,out outgoingName,out outgoingInfo);
            replaceButtons=new Button[TreasureInventory.Pool.Length];
            foreach(Treasure held in TreasureInventory.Pool)
            {
                var button=replaceButtons[(int)held]=AddButton("",panel,0,1,()=>InspectReplacement(held));
                var art=PouchIcon((RectTransform)button.transform,.5f,.5f,76);
                art.raycastTarget=false;
                SupplyArt(art,held);
                button.gameObject.SetActive(false);
            }
            lootMessage=ShopText(panel,"",.033f,.124f,.967f,.198f,23,RpgUi.Gold);
            AddButton("Keep current pouch",panel,.102f,.473f,()=>FinishLoot("You left the item behind."),.031f,.118f);
            confirmLoot=AddButton("Confirm swap",panel,.527f,.898f,()=>{
                if(!MenuIsOpen && outgoingLoot is Treasure selected)ReplaceLoot(selected);
            },.031f,.118f);
            RpgUi.StyleButton(confirmLoot,true);
            lootPanel.SetActive(false);
        }

        private string LootInfo(Treasure item,int count)
        {
            string description=TreasureInventory.Description(item);
            string prefix=$"{PouchCost(item)} Faith · ";
            if(description.StartsWith(prefix,System.StringComparison.Ordinal))description=description.Substring(prefix.Length);
            return $"<color=#91DED1>{PouchContext(item)}   ·   {TreasureInventory.Quantity(item,count)}   ·   {PouchCost(item)} Faith</color>\n{description}";
        }

        private void InspectReplacement(Treasure held)
        {
            if(offeredLoot is not Treasure found || !replaceButtons[(int)held].gameObject.activeSelf)return;
            outgoingLoot=held;
            foreach(var button in replaceButtons)
                if(button.gameObject.activeSelf)RpgUi.StyleButton(button,button==replaceButtons[(int)held]);
            outgoingName.text=TreasureInventory.Name(held);
            outgoingInfo.text=LootInfo(held,treasures.Count(held));
            SupplyArt(outgoingArt,held);
            lootMessage.text=$"Leave {VictoryDraft.Stack(held,treasures.Count(held))} and take {VictoryDraft.Stack(found,TreasureInventory.StartingCharges(found))}?";
        }

        private void OfferLoot(Treasure item, string source, System.Action<string> continueAfterLoot = null, bool announced = false)
        {
            var next = continueAfterLoot ?? ResumeBoard;
            if (ConvertDuplicate(item, out var reward)) { next($"{source} {reward}"); return; }
            if (!announced) SignalDiscovery();
            string name = TreasureInventory.Name(item);
            if (TreasureInventory.IsBackpackUpgrade(item))
            {
                if (treasures.TryAdd(item))
                {
                    LogGenesis("backpack-upgraded", $"{item} | slots {treasures.BackpackItemSlots} | {run.Position}");
                    next($"{source} Equipped the {name.ToLowerInvariant()}.");
                }
                else next($"{source} You already have this pack or a larger one.");
                return;
            }
            if (treasures.TryAdd(item))
            {
                LogGenesis("item-received", $"{item} | quantity {treasures.Count(item)} | {run.Position}");
                next($"{source} Found {name}.");
                return;
            }
            if (treasures.Count(item) > 0)
            {
                next($"{source} Your {name} stack is full. You left the extra copy behind.");
                return;
            }

            LogGenesis("item-replacement-choice", $"{item} | {run.Position}");
            offeredLoot = item;
            lootContinuation = next;
            bool rare=TreasureInventory.IsTreasure(item);
            lootCapacity.text=rare?$"Treasures   {treasures.TreasureCount}/{treasures.TreasureCapacity}":$"Items   {treasures.ItemCount}/{treasures.ItemCapacity}";
            incomingName.text=name;
            incomingInfo.text=LootInfo(item,TreasureInventory.StartingCharges(item));
            SupplyArt(incomingArt,item);
            var candidates=TreasureInventory.Pool.Where(x=>x!=Treasure.Fieldstone && treasures.Count(x)>0 &&
                TreasureInventory.IsTreasure(x)==rare).ToArray();
            foreach(var button in replaceButtons)button.gameObject.SetActive(false);
            float width=Mathf.Min(.105f,.49f/Mathf.Max(1,candidates.Length));
            for(int i=0;i<candidates.Length;i++)
            {
                var button=replaceButtons[(int)candidates[i]];
                button.gameObject.SetActive(true);
                float left=.715f+(i-candidates.Length*.5f)*width;
                RpgUi.Place((RectTransform)button.transform,left+.002f,.766f,left+width-.002f,.896f);
                button.GetComponentInChildren<RawImage>().rectTransform.sizeDelta=Vector2.one*Mathf.Min(76,width*1010);
            }
            boardPanel.SetActive(false);
            lootPanel.SetActive(true);
            PlaceCombatFrame(lootWindow,LayoutPart.Victory);
            confirmLoot.interactable=candidates.Length>0;
            if(candidates.Length>0)
            {
                InspectReplacement(candidates[0]);
                EventSystem.current?.SetSelectedGameObject(replaceButtons[(int)candidates[0]].gameObject);
            }
            else
            {
                outgoingName.text=outgoingInfo.text="";
                outgoingArt.texture=null;
                lootMessage.text="No compatible stack available.";
            }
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
            outgoingLoot=null;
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
            image.texture = Resources.Load<Texture2D>(chapter == BoardChapter.Moses || chapter == BoardChapter.Joseph
                ? "Story/DeltaRefuge" : "Story/PastoralRefuge");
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
            CreateSanctuary(screen);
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

        private void CreateEnemyIntro(Transform screen) => enemyIntroPanel = CampaignPage(screen, LayoutPart.Encounter);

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
            UnityEngine.Events.UnityAction onClick, float bottom = 0.12f, float top = 0.48f, System.Type buttonType = null)
        {
            var buttonObject = new GameObject(label, typeof(RectTransform), typeof(Image), buttonType ?? typeof(Button));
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
