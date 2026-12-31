#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using T = InvisibleWars.TriviaBattle.Tactical;
using S = InvisibleWars.TriviaBattle.Tactical.Skill;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private IEnumerator CheckConstructCampaignUi()
        {
            static void Check(bool condition, string detail)
            {
                if (!condition) throw new InvalidOperationException("Construct UI: " + detail);
            }

            void Setup(HeroOccupation hero, int level, SpiritGift gift = SpiritGift.None, bool real = false)
            {
                constructHero = hero;
                constructLevel = level;
                constructChapter = BoardChapter.Genesis;
                giftIndex = (int)gift;
                playtestQuestions = real;
                readyFixture = false;
                escortMode = 0;
                constructStart.onClick.Invoke();
                Check(planner && planner.gameObject.activeSelf, "setup always enters the tactical planner");
                if (theater) theater.gameObject.SetActive(false);
                ClearFormation();
                battle = null;
                cardQuestion = null;
                trivia = null;
                testHealth = -1;
                testFaith = HeroOccupations.MaxFaith(hero, level);
                squad = new[] { new T.Spec(BasicEnemy.Warrior, level, 0, T.Role.Brute),
                    new T.Spec(BasicEnemy.FalseProphet, level, 0, T.Role.Brute) };
                testSeed = Enumerable.Range(1, 32).First(seed =>
                    !new T(hero, level, chapter, squad, testTier, seed, ruleset).Defense);
                constructFighting = true;
                StartConstructBattle();
                Check(tactics != null && !tactics.Defense && tactics.Book == battle &&
                    ConstructUsesCampaignCombat && control.gameObject.activeSelf && categories.ContainsKey("Gifts"),
                    "current combat dock and book bind for " + hero);
            }

            bool Label(string caption) => flyout.GetComponentsInChildren<TMP_Text>()
                .Any(text => text.text == caption);
            Button Skill(string label) => flyout.GetComponentsInChildren<Button>().Single(button => button.name == label);

            Check(constructMenu && constructStart && !constructMenu.GetComponentsInChildren<TMP_Text>()
                .Any(text => text.text.StartsWith("Rules:")), "retired rule picker is absent");
            Check(constructRules == TacticalRules, "only the current combat mode opens");
            yield return "construct-setup";

            foreach (var hero in Enum.GetValues(typeof(HeroOccupation)).Cast<HeroOccupation>())
            foreach (int level in new[] { 1, 5, 15 })
            {
                Setup(hero, level);
                yield return null;
                categories["Skills"].onClick.Invoke();
                Check(flyout && flyout.gameObject.activeSelf, "offense list opens for " + hero);
                bool hasCore = hero switch
                {
                    HeroOccupation.FutureWarrior => Label(tactics.Label(S.Cleave)) && Label(tactics.Label(S.Truth)),
                    HeroOccupation.ProdigalSon => Label(tactics.Label(S.Flurry)),
                    HeroOccupation.Archaeologist => Label(tactics.Label(S.Trap)),
                    HeroOccupation.BibleScholar => Label(tactics.Label(S.Serpent)) &&
                        Label(tactics.Label(S.Fire)) == (level >= 4),
                    HeroOccupation.Minister => Label(tactics.Label(S.Darkness)),
                    HeroOccupation.Psalmist => Label("Song of Refuge") && Label("Song of Judgment") &&
                        Label("Let Everything That Hath Breath") == (level == 15),
                    HeroOccupation.Watchman => Label("Wrecking Ball") == (level >= 7),
                    _ => false
                };
                Check(hasCore, $"class menu includes the expected moves for {hero} at level {level}");
                CloseFlyout();
            }
            Debug.Log("PASS Construct seven hero skill menus at levels 1, 5 and 15.");

            Setup(HeroOccupation.ProdigalSon, 1);
            yield return null;
            categories["Skills"].onClick.Invoke();
            var flurry = Skill(tactics.Label(S.Flurry));
            Check(!flurry.interactable && Choices("Skills").Single(choice => choice.Preview == S.Flurry).Reason
                .Contains("Requires 2 Faith. Available: 1."), "level 1 Flurry remains visible with its Faith shortfall");

            Setup(HeroOccupation.ProdigalSon, 2);
            yield return null;
            categories["Skills"].onClick.Invoke();
            flurry = Skill(tactics.Label(S.Flurry));
            Check(flurry.interactable, "Flurry can be selected at level 2 with sufficient Faith");
            flurry.onClick.Invoke();
            SelectUnit(tactics.Foes[1]);
            Check(tactic == S.Flurry && tactics.Second == tactics.Foes[1], "split Flurry targets the two foes");
            yield return "construct-flurry-controls";
            int spent = tactics.Spent;
            int[] hp = tactics.Foes.Select(foe => foe.HP).ToArray();
            AskTactics(4);
            Check(questionPanel.activeSelf && questionPlate.gameObject.activeSelf && trivia != null &&
                !questionTimerFill.parent.gameObject.activeSelf && activeQuestion.Translation == "Simulation",
                "simulated answers use the campaign question panel with no countdown");
            yield return "construct-simulated";
            SubmitAnswer(Array.FindIndex(displayedChoices, choice => choice.Id == activeQuestion.CorrectAnswerId));
            double finish = Time.realtimeSinceStartupAsDouble + 15;
            while (playingMoves && Time.realtimeSinceStartupAsDouble < finish) yield return null;
            Check(!playingMoves && reviewing && tactics.Correct && tactics.Usage.ContainsKey(S.Flurry) &&
                tactics.Spent == spent + tactics.Cost(S.Flurry) &&
                tactics.Foes[0].HP < hp[0] && tactics.Foes[1].HP < hp[1] && currentLearning == null,
                "Flurry charges once, damages both targets and displays its combat result");
            yield return "construct-flurry-result";
            Debug.Log("PASS level-2 Prodigal Son split Flurry through the shared simulated question panel.");

            Setup(HeroOccupation.FutureWarrior, 5, SpiritGift.Prophecy, real: true);
            var sources = new[] { chapterCards, reviewCards, fallbackCards };
            var random = new System.Random(42);
            battleChapters = sources.Select(cards => new StoryQuestionPool(
                cards.Where(card => card.Format == QuestionFormat.MultipleChoice).ToArray(),
                Array.Empty<BibleQuestion>(), usedQuestions, random)).ToArray();
            yield return null;
            categories["Gifts"].onClick.Invoke();
            Skill("Prophecy").onClick.Invoke();
            AskTactics(3);
            Check(questionPanel.activeSelf && questionTimerFill.parent.gameObject.activeSelf &&
                trivia != null && activeQuestion.Difficulty == QuestionDifficulty.Hard &&
                activeQuestion.Translation == "KJV", "real Construct uses the timed campaign question");
            double readyBy = Time.realtimeSinceStartupAsDouble + 10;
            while (!trivia.TimerRunning(AnswerClock) && Time.realtimeSinceStartupAsDouble < readyBy) yield return null;
            Check(trivia.TimerRunning(AnswerClock), "the real question countdown starts");
            var attempt = trivia;
            SubmitAnswer(Array.FindIndex(displayedChoices, 0, displayedChoiceCount,
                choice => choice.Id != activeQuestion.CorrectAnswerId));
            Check(!attempt.IsFinished && !battle.ProphecyReady, "Prophecy removes one answer and keeps the open attempt");
            yield return "construct-prophecy";
            SubmitAnswer(Array.FindIndex(displayedChoices, 0, displayedChoiceCount, choice => choice.Id == activeQuestion.CorrectAnswerId));
            finish = Time.realtimeSinceStartupAsDouble + 15;
            while (playingMoves && Time.realtimeSinceStartupAsDouble < finish) yield return null;
            Check(!playingMoves && attempt.IsCorrect && reviewing && currentLearning != null &&
                run.Score == 0 && tactics.Initiative.Answers == 1, "the real retry resolves once and shows Scripture review without campaign progression");
            yield return "construct-real-result";
            Debug.Log("PASS Construct real question, Prophecy retry, timer and Scripture review.");

            foreach (var board in Enum.GetValues(typeof(BoardChapter)).Cast<BoardChapter>())
            {
                constructChapter = board;
                OpenTacticalSetup();
                Check(planner.GetComponentsInChildren<Button>().Any(button => button.name == "Begin encounter" && button.interactable),
                    "tactical planner can launch " + board);
            }
            Debug.Log("PASS all seven developed chapter settings open the tactical planner.");
        }

#if INVISIBLE_WARS_CONSTRUCT && !UNITY_EDITOR
        private IEnumerator RunConstructUiSmoke()
        {
            var check = CheckConstructCampaignUi();
            using var fixture = check as IDisposable;
            while (true)
            {
                bool running;
                try { running = check.MoveNext(); }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                    Application.Quit(1);
                    yield break;
                }
                if (!running) break;
                yield return null;
            }
            Application.Quit(0);
        }
#endif
    }
}
#endif
