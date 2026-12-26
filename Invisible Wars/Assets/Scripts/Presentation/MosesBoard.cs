using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;
using Quiz = InvisibleWars.TriviaBattle.JourneyQuiz;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        internal static readonly string[] SpiritArt = { "TorrentToad", "RiptideToad", "AbyssToad" };
        private static readonly string[] SpiritNames = { "Torrent Maw", "The Riptide Croaker", "Brine of the Deep" };
        private int crossingSpirit = -1, spiritsDefeated;
        private ExodusSpectacle exodus;
        private Quiz mosesQuiz;
        private QuestionDeck crossingQuestions;
        private TriviaBattle crossingEncounter;
        private int crossingAnswered, crossingCorrect, questionsHere, shoreCorrect;
        private bool seaSequence, mosesMovePending, guidedShoreReview;
        private bool InMosesQuiz => mosesQuiz != Quiz.None;
        private string MosesQuestionTitle => mosesQuiz switch
        {
            Quiz.Shore => "At the Red Sea",
            Quiz.Volley => $"Arrow volley | {Math.Min(questionsHere + 1, 4)}/4",
            _ => $"Sea crossing | Stop {Math.Min(ExodusRoute.Stops, crossingAnswered / 4 + 1)}/{ExodusRoute.Stops}"
        };
        private string MosesQuestionStatus => mosesQuiz switch
        {
            Quiz.Shore => $"{shoreCorrect}/3 correct · The pillar stands between Israel and the army.",
            Quiz.Volley => "Answer to defend · 10 seconds per question · Arrows deal +1 damage.",
            _ => (battle?.TimerPenalty < 0 ? "Lamp Oil ready (+3s) | " : "") + $"{crossingCorrect} correct · {24 - crossingAnswered} questions left · 17 needed"
        };

        private void ResetMoses()
        {
            if (chapter != BoardChapter.Moses) return;
            if (journeyPanel) journeyPanel.SetActive(false);
            mosesQuiz = Quiz.None;
            crossingSpirit = -1;
            spiritsDefeated = 0;
            crossingAnswered = crossingCorrect = questionsHere = shoreCorrect = 0;
            seaSequence = mosesMovePending = guidedShoreReview = false;
            pendingMosesVolley = null;
            boardPath.SetSeaRoute(false);
            crossingQuestions = null;
            crossingEncounter = null;
            exodus ??= gameObject.AddComponent<ExodusSpectacle>();
            exodus.Setup(spaces, () => MenuIsOpen, () => reduceStoryMotion);
        }

        private QuestionDeck CreateCrossingDeck()
        {
            var random = new System.Random(Random.Range(0, int.MaxValue));
            var cards = AdventureBanks
                .SelectMany(bank => bank.GetReviewedQuestions())
                .Where(q => q.Format == QuestionFormat.MultipleChoice)
                .GroupBy(q => q.Id).Select(group => group.First()).ToArray();
            var prompts = new HashSet<string>();
            var facts = new HashSet<string>();
            var chapters = new HashSet<string>();
            var answers = new HashSet<string>();
            string Key(string text) => string.Concat(text.Where(char.IsLetterOrDigit)).ToLowerInvariant();
            string Chapter(BibleQuestion q) => Key(q.ScriptureReference.Split(':')[0]).Replace("psalms", "psalm");
            string Answer(BibleQuestion q) => Key(q.Choices.First(c => c.Id == q.CorrectAnswerId).Text);
            string Fact(BibleQuestion q) => Chapter(q) + "/" + Answer(q);

            foreach (var q in cards.Where(q => QuestionHistory.Seen(usedQuestions, q)))
            {
                prompts.Add(Key(q.Prompt));
                facts.Add(Fact(q));
            }

            var pool = new List<BibleQuestion>();
            foreach (var q in cards.Where(q => !QuestionHistory.Seen(usedQuestions, q)).OrderBy(q => random.Next()))
            {
                string prompt = Key(q.Prompt), chapter = Chapter(q), answer = Answer(q);
                if (facts.Contains(chapter + "/" + answer) || prompts.Contains(prompt) ||
                    chapters.Contains(chapter) || answers.Contains(answer)) continue;
                chapters.Add(chapter);
                answers.Add(answer);
                prompts.Add(prompt);
                pool.Add(q);
            }
            return new QuestionDeck(pool, random, usedQuestions);
        }

        private void AdvanceCrossing()
        {
            boardPanel.SetActive(true);
            ShowLocation(run.Position);
            run.BeginCrossingStep();
            StartCoroutine(Walk(string.Empty));
        }

        // Keep the original roll odds and route origin, but give the planner no markers,
        // encounter changes or field-action hints about the impending volley.
        private List<BoardSpace> pendingMosesVolley;

        private void PlanMosesVolley()
        {
            pendingMosesVolley = null;
            if (!run.SeaOpened && !ExodusRoute.Protected(run.Position) &&
                !ExodusRoute.Reeds.Contains(run.Position) && Random.Range(0, 100) < 35)
            {
                var targets = ExodusRoute.Volley(run.Position, Random.Range(3, 7),
                    new System.Random(Random.Range(0, int.MaxValue)));
                if (targets.Count > 0) pendingMosesVolley = targets;
            }
        }

        private bool VolleyDue => chapter == BoardChapter.Moses && mosesMovePending &&
            pendingMosesVolley != null && run.RemainingSteps == 0;

        private IEnumerator FireMosesVolley()
        {
            if (!VolleyDue) yield break;
            var targets = pendingMosesVolley;
            pendingMosesVolley = null;
            moving = true;
            boardPanel.SetActive(true);
            UpdateControls();
            message.text = "Archers! Take cover.";
            yield return exodus.Volley(targets, () => boardActors.TakeVolleyCover(run.Encounters, targets, reduceStoryMotion));
            while (MenuIsOpen) yield return null;
            if (targets.Contains(run.Position))
            {
                run.BlockVolleyRest();
                mosesArmed = hornMoving = jawboneArmed = false;
                BeginMosesQuiz(Quiz.Volley);
            }
            else
            {
                // The shot is over even if an inn or chest prompt interrupts arrival.
                exodus.ClearVolley();
                boardActors.RestoreVolleyCover();
            }
        }

        // Voluntary stops can end a partial roll without another Walk step.
        private bool DeferForVolley(Action onMiss)
        {
            if (chapter != BoardChapter.Moses || !mosesMovePending || pendingMosesVolley == null || moving)
                return false;
            run.FinishMovement();
            moving = true;
            StartCoroutine(FinishVolleyStop(onMiss));
            return true;
        }

        private IEnumerator FinishVolleyStop(Action onMiss)
        {
            bool field = fieldActionPanel && fieldActionPanel.activeSelf;
            if (field) fieldActionPanel.SetActive(false);
            yield return FireMosesVolley();
            if (InMosesQuiz) yield break;
            FinishMosesMove();
            moving = false;
            if (field) fieldActionPanel.SetActive(true);
            onMiss();
        }

        private void FinishMosesMove()
        {
            if (chapter != BoardChapter.Moses || !mosesMovePending) return;
            mosesMovePending = false;
            run.CompleteBoardMove();
            pendingMosesVolley = null;
            exodus.ClearVolley();
            boardActors.RestoreVolleyCover();
        }

        private void UpdateMosesScene()
        {
            if (exodus == null) return;
            exodus.UpdateLandscape(seaSequence ? 2 : run.LightPhase, seaSequence);
        }

        private bool HandleMosesArrival(BoardSpace destination)
        {
            if (destination == ExodusRoute.LastCamp && !run.LastCampCleared)
            {
                FinishMosesMove();
                moving = false;
                StartBattle(null);
                return true;
            }
            if (destination == ExodusRoute.Shore && !run.SeaOpened)
            {
                FinishMosesMove();
                seaSequence = true;
                StartCoroutine(ReachMosesShore());
                return true;
            }
            if (ExodusRoute.TrialStop(destination))
            {
                if (run.RemainingSteps == 0) FinishMosesMove();
                int index = Array.IndexOf(ExodusRoute.Finale, destination) - 6;
                if (index % 2 == 0 && index / 2 >= spiritsDefeated)
                {
                    crossingSpirit = index / 2;
                    moving = false;
                    StartBattle(new BoardEncounter(destination, BasicEnemy.RavineAmbusher, 6 + crossingSpirit, FearSpecial.WaterWave, false));
                }
                else StartCoroutine(ContinueSeaRoad());
                return true;
            }
            if (destination == BoardSpace.Boss)
            {
                crossingEncounter = null;
                FinishMosesMove();
                StartCoroutine(ResolveMosesFinale());
                return true;
            }
            return false;
        }

        private IEnumerator ContinueSeaRoad()
        {
            moving = true;
            yield return null;
            AdvanceCrossing();
        }

        private IEnumerator ReachMosesShore()
        {
            message.text = "The pillar moves behind the camp. Pharaoh's chariots gather in the dark.";
            frameExodus = true;
            FrameExodus();
            yield return exodus.Shore();
            frameExodus = false;
            boardPanel.SetActive(false);
            StartStory(false, new[] { new StoryPage { heading = "The night watch", scene = "MosesExodus",
                narration = "The pillar moves behind the camp. Fire gives light to Israel while cloud hides the road from the gathering chariots. At the water, Moses waits." } },
                () => BeginMosesQuiz(Quiz.Shore));
        }

        private void BeginMosesQuiz(Quiz kind)
        {
            moving = false;
            mosesQuiz = kind;
            if (kind == Quiz.Crossing) crossingQuestions ??= CreateCrossingDeck();
            questionsHere = 0;
            boardPanel.SetActive(false);
            battleEnemyName = MosesQuestionTitle;
            RefreshBattleFrames();
            battleVitals.transform.parent.gameObject.SetActive(false);
            battlePanel.SetActive(false);
            if (kind == Quiz.Crossing && crossingEncounter != null)
            {
                battle = crossingEncounter;
                battle.ResumeCrossingStop(warriorHealth, warriorFaith);
                ShowBattleTurn();
                return;
            }
            battle = new TriviaBattle(false, 100000, warriorHealth, warriorFaith, occupation);
            battle.Inventory = treasures;
            battle.RandomIndex = max => UnityEngine.Random.Range(0, max);
            battle.FaithPaid = RecordFaithPaid;
            battle.ConfigureHero(run.HeroLevel, FaithCapacityBonus, hipInjury,
                kind == Quiz.Volley ? pendingTrialHealth : 0);
            if (kind == Quiz.Volley) pendingTrialHealth = 0;
            battle.FirstAdvancedSkill = firstAdvancedSkill;
            battle.ChosenGift = spiritGift;
            battle.MapFaithReservation = BoardFaithReservation;
            battle.AbsorbArmor = AbsorbWithArmor;
            battle.ArmorUpgrade = gear.Armor;
            battle.Resistance = gear.Storage.chestResistance;
            battle.WeaponUpgrade = gear.Weapon;
            battle.ConsumeImprovisedItem = item => treasures.TryConsume(item);
            battle.LethalTreasure = () => kind == Quiz.Volley && treasures.TryConsume(Treasure.ScarletCord);
            battle.StatusWard = robeActive;
            battle.UseJourneyRules(kind);
            if (kind == Quiz.Crossing) crossingEncounter = battle;
            ShowBattleTurn();
        }

        private bool MosesQuizHasTier(QuestionDifficulty tier) => mosesQuiz == Quiz.Crossing
            ? crossingQuestions.CountAt(tier) > 0 : BoardQuestionCountAt(tier) > 0;

        private BibleQuestion DrawAnyMosesQuestion()
        {
            if (mosesQuiz == Quiz.Shore)
            {
                var tier = (QuestionDifficulty)shoreCorrect;
                guidedShoreReview = false;
                // Shore challenges share campaign history; never recycle an answered card.
                return DrawBoardQuestion(tier);
            }
            int[] counts = Enumerable.Range(0, 4).Select(i => mosesQuiz == Quiz.Crossing
                ? crossingQuestions.CountAt((QuestionDifficulty)i) : BoardQuestionCountAt((QuestionDifficulty)i)).ToArray();
            if (mosesQuiz == Quiz.Volley)
            {
                var tiers = Enumerable.Range(0, 4).Where(i => counts[i] > 0).ToArray();
                return tiers.Length == 0 ? null : DrawBoardQuestion((QuestionDifficulty)tiers[Random.Range(0, tiers.Length)]);
            }
            int pick = Random.Range(0, counts.Sum());
            for (int i = 0; i < counts.Length; i++)
            {
                if (pick < counts[i])
                    return mosesQuiz == Quiz.Crossing ? crossingQuestions.Draw((QuestionDifficulty)i)
                        : DrawBoardQuestion((QuestionDifficulty)i);
                pick -= counts[i];
            }
            return null;
        }

        private void OpenMosesQuestion()
        {
            var question = DrawAnyMosesQuestion();
            if (question == null)
            {
                if (mosesQuiz == Quiz.Shore)
                {
                    JourneyExhausted("No unused shore questions remain at this difficulty.");
                    return;
                }
                if (mosesQuiz == Quiz.Volley)
                {
                    EndMosesQuiz();
                    FinishMosesMove();
                    ResumeBoard("The volley has ended.");
                    return;
                }
                JourneyExhausted("No unused questions remain for the crossing.");
                return;
            }

            journeyPanel.SetActive(false);
            double seconds = mosesQuiz switch { Quiz.Crossing => 12, Quiz.Volley => 10, _ => 15 };
            nextQuestionSeconds = seconds - battle.TimerPenalty + battle.BonusTreasureSeconds + battle.ConsumeGiftTime();
            OpenQuestion(question);
            if (mosesQuiz == Quiz.Shore && guidedShoreReview)
                questionPrompt.text = $"{question.ScriptureReference} ({question.Translation})\n{question.Explanation}\n\n{question.Prompt}";
        }

        private string ResolveMosesQuestion(bool correct)
        {
            int previousFaith = battle.Faith;
            int before = battle.WarriorHealth;
            battle.TryResolveQuestion(correct, wisdomOriginalTier ?? activeQuestion.Difficulty, run,
                Random.Range(0, 100), Random.Range(0, 100), Random.Range(0, 100), Random.Range(1, 5),
                Random.Range(0, 100), Random.Range(1, 5), activeQuestion.Difficulty);
            questionsHere++;
            if (mosesQuiz == Quiz.Crossing)
            {
                crossingAnswered++;
                if (correct) crossingCorrect++;
                return $"\n{(correct ? $"Faith gained: {battle.Faith - previousFaith}. " : "")}{MosesQuestionStatus}";
            }
            if (mosesQuiz == Quiz.Shore)
            {
                if (correct) shoreCorrect++;
                return "\n" + MosesQuestionStatus;
            }
            int damage = before - battle.WarriorHealth;
            if (damage > 0)
            {
                run.RecordWarriorDamage(damage);
                ShowDamageCue(damage, onBoard: true);
            }
            return correct ? $"\nYou found cover. Faith gained: {battle.Faith - previousFaith}."
                : battle.PendingDamage > 0 ? $"\n{battle.PendingDamage} HP incoming. Prepare to defend."
                : $"\nArrows hit for {Mathf.Max(0, damage)} HP after defenses.";
        }

        private void ContinueMosesQuestion()
        {
            if (HandleCombatSurvival(ContinueMosesQuestion)) return;
            if (battle.Turn == BattleTurn.ChooseDefense)
            {
                ShowBattleTurn();
                return;
            }
            if (battle.WarriorHealth == 0)
            {
                if (TryCampaignMiracle("volley")) return;
                EndMosesQuiz();
                FinishMosesMove();
                ShowMosesDefeat("The volley has overcome your defenses.");
                return;
            }
            if (mosesQuiz == Quiz.Shore && shoreCorrect >= 3)
            {
                StartCoroutine(OpenMosesSea());
                return;
            }
            if (mosesQuiz is Quiz.Crossing or Quiz.Volley && questionsHere >= 4)
            {
                bool volley = mosesQuiz == Quiz.Volley;
                EndMosesQuiz();
                if (volley)
                {
                    FinishMosesMove();
                    ResumeBoard("The arrows fall silent.");
                }
                else AdvanceCrossing();
                return;
            }
            ShowBattleTurn();
        }

        private void EndMosesQuiz()
        {
            warriorHealth = battle.WarriorHealth;
            warriorFaith = battle.Faith;
            journeyPanel.SetActive(false);
            battleVitals.transform.parent.gameObject.SetActive(false);
            battle = null;
            mosesQuiz = Quiz.None;
        }

        private bool frameExodus;
        private void FrameExodus()
        {
            var near = spaces[(int)ExodusRoute.LastCamp].position;
            var far = spaces[(int)BoardSpace.Boss].position;
            var center = (near + far) * .5f;
            float size = Mathf.Max(4.5f, (Mathf.Abs(far.x - near.x) * .5f + 3f) / boardCamera.aspect);
            float shake = exodus.CameraShake;
            FrameInsideMap(center + Vector3.up * (.5f + shake), size + Mathf.Abs(shake)*.35f);
        }

        private IEnumerator OpenMosesSea()
        {
            EndMosesQuiz();
            moving = true;
            frameExodus = true;
            FrameExodus();
            yield return exodus.PartSea();
            yield return exodus.ReleaseSpirits();
            frameExodus = false;
            RevealMosesCrossing();
            moving = false;
            boardPanel.SetActive(true);
            AdvanceCrossing();
        }

        private void RevealMosesCrossing()
        {
            run.SeaOpened = true;
            foreach (var space in ExodusRoute.Finale) run.EdenSeen.Add(space);
            boardPath.SetSeaRoute(true);
            boardPath.RevealEdenPaths(run.EdenSeen);
        }

        private void ShowMosesDefeat(string reason)
        {
            EndFailedBoardAttempt();
            ShowDefeat(reason);
        }

        private IEnumerator FinishExodusStory()
        {
            moving = true;
            RestoreBoardRenderers();
            boardPath.SetSeaRoute(false);
            frameExodus = true;
            FrameExodus();
            yield return exodus.ReturnWaters();
            frameExodus = false;
            moving = false;
            HideBoardRenderers();
            StartWaystation();
        }

        private IEnumerator ResolveMosesFinale()
        {
            boardPanel.SetActive(false);
            bool victory = spiritsDefeated == SpiritArt.Length;
            frameExodus = true;
            FrameExodus();
            yield return exodus.Ambush(victory, hero.position);
            frameExodus = false;
            moving = false;
            if (!victory)
            {
                warriorHealth = 0;
                ShowMosesDefeat("Lucifer strikes Moses. The crossing has fallen.");
                yield break;
            }
            bossRewardResolved = true;
            if (activeBoonItem == Treasure.BoardManna) FinishBoardBoon();
            ShowClearReward();
        }
    }
}
