using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private BibleQuestion[] archiveQuestions, chapterFormats, generalFormats;
        private QuestionDeck archiveDeck, chapterVerse, generalVerse, binaryDeck;
        private readonly Button[] verseBlanks = new Button[5];
        private Button verseSubmit;
        private int[] filledWords;
        private int selectedWord = -1;

        private void ResetFormatDecks(HashSet<string> excluded)
        {
            var rng = new System.Random(Random.Range(0, int.MaxValue));
            veilPool = new StoryQuestionPool(itemQuestions.Where(q => q.Choices.Count == TriviaAttempt.ChoiceCount).ToArray(), Array.Empty<BibleQuestion>(), usedQuestions, rng);
            storyPool = new StoryQuestionPool(chapterCards, reviewCards, usedQuestions, rng);
            battleChapters = new[] { chapterCards, reviewCards, fallbackCards }
                .Select(cards => new StoryQuestionPool(cards, Array.Empty<BibleQuestion>(), usedQuestions, rng)).ToArray();
            for (int i=0; i<battleChapters.Length; i++)
            {
                string label = new[] { "current-board", "earlier-board", "bible-wide-fallback" }[i];
                battleChapters[i].Audit = (kind, tier, format, detail) =>
                    LogTriviaCoverage(kind, null, label + " | " + detail, tier, format);
            }
            storyPool.Audit = (kind, tier, format, detail) => LogTriviaCoverage(kind, null, "story pool | " + detail, tier, format);
            veilPool.Audit = (kind, tier, format, detail) => LogTriviaCoverage(kind, null, "veil exception | " + detail, tier, format);
            var covered = new HashSet<string>(excluded);
            covered.UnionWith(boardFallbackQuestions.Select(q => q.Id));
            archiveDeck = new QuestionDeck(archiveQuestions.Where(q => !covered.Contains(q.Id)), rng, usedQuestions);
            chapterVerse = new QuestionDeck(chapterFormats.Where(q => q.IsOrdered), rng, usedQuestions);
            generalVerse = new QuestionDeck(generalFormats.Where(q => q.IsOrdered), rng, usedQuestions);
            binaryDeck = new QuestionDeck(chapterFormats.Where(q => q.Format == QuestionFormat.TrueFalse), rng, usedQuestions,
                generalFormats.Where(q => q.Format == QuestionFormat.TrueFalse));
        }

        private bool StoryEnemy => battle != null && !battle.IsAngelTrial && !InMosesQuiz &&
            innStay == null && !altarQuestion && trapQuestion == null && !terrainProvision.HasValue;
        private BibleQuestion[] chapterCards, reviewCards;
        private StoryQuestionPool storyPool, veilPool;
        private BibleQuestion[] fallbackCards = Array.Empty<BibleQuestion>();
        private StoryQuestionPool[] battleChapters;

        // Select one source for the whole tier before rolling a question format.
        // A missing verse must never bypass a fresh local multiple-choice card.
        private StoryQuestionPool EnemyQuestions(QuestionDifficulty tier)
        {
            if (battle?.VeiledDefense == true) return veilPool;
            return battleChapters.FirstOrDefault(pool => pool.HasRegular(tier)) ?? battleChapters[2];
        }

        private bool IsCombatFallback(BibleQuestion card) => StoryEnemy && !battle.VeiledDefense &&
            card != null && Array.Exists(fallbackCards, q=>q.Id==card.Id);


        private void InitializeStoryPool(BibleQuestionBank[] banks)
        {
            fallbackCards = banks.Where(b => b.name == "Bible-wide Fallback Questions")
                .SelectMany(b => b.GetReviewedQuestions()).ToArray();
            var prior = new HashSet<string>();
            for (int i = 0; i < (int)chapter; i++)
                prior.Add(ChapterQuestionBank((BoardChapter)i));
            chapterCards = banks.Where(b => b.name == ChapterQuestionBank(chapter))
                .SelectMany(b => b.GetReviewedQuestions()).ToArray();
            reviewCards = banks.Where(b => prior.Contains(b.name)).SelectMany(b => b.GetReviewedQuestions()).ToArray();
        }

        private int WisdomCount(QuestionDifficulty tier) => StoryEnemy
            ? EnemyQuestions(tier).Count(tier, activeQuestion.Format) : activeQuestion.Format switch
        {
            QuestionFormat.TrueFalse => binaryDeck.CountAt(tier),
            QuestionFormat.CompleteVerse or QuestionFormat.BookOrder => chapterVerse.CountAt(tier) + generalVerse.CountAt(tier),
            _ => mosesQuiz == TriviaBattle.JourneyQuiz.Crossing
                ? (crossingQuestions.Count >= ExodusRoute.Stops * ExodusRoute.QuestionsPerStop - crossingAnswered
                    ? crossingQuestions.CountAt(tier) : 0)
                : BoardQuestionCountAt(tier)
        };

        private BibleQuestion DrawWisdom(QuestionDifficulty tier) => StoryEnemy
            ? EnemyQuestions(tier).Draw(tier, activeQuestion.Format) : activeQuestion.Format switch
        {
            QuestionFormat.TrueFalse => binaryDeck.Draw(tier),
            QuestionFormat.CompleteVerse or QuestionFormat.BookOrder => chapterVerse.Draw(tier) ?? generalVerse.Draw(tier),
            _ => mosesQuiz == TriviaBattle.JourneyQuiz.Crossing ? crossingQuestions.Draw(tier) : DrawBoardQuestion(tier, battle.ExpandsChoices)
        };

        private int CombatCountAt(QuestionDifficulty tier)
        {
            if (battle?.IsAngelTrial == true) return BoardQuestionCountAt(tier);
            var pool = EnemyQuestions(tier);
            return pool.Count(tier, QuestionFormat.MultipleChoice) + pool.Count(tier, QuestionFormat.CompleteVerse) + pool.Count(tier, QuestionFormat.BookOrder);
        }

        private BibleQuestion DrawCombatQuestion(QuestionDifficulty tier)
        {
            if (battle.VeiledDefense) return veilPool.Draw(tier, QuestionFormat.MultipleChoice);
            if (battle.IsAngelTrial) return DrawBoardQuestion(tier);
            var pool = EnemyQuestions(tier);
            if (pool.Count(tier, QuestionFormat.TrueFalse) > 0 && battle.ApplyTwistedQuestion())
            {
                prototypeAudio.PlayFearCharge();
                return pool.Draw(tier, QuestionFormat.TrueFalse);
            }
            bool canOrder=!battle.ExpandsChoices && !battle.HalvesChoices && battle.WrongChoicesToRemove==0;
            if(canOrder && pool.HasFresh(tier,QuestionFormat.BookOrder) && Random.Range(0,100)<20)
                return pool.Draw(tier,QuestionFormat.BookOrder);
            bool freshChoice = pool.HasFresh(tier, QuestionFormat.MultipleChoice);
            bool freshVerse = pool.HasFresh(tier, QuestionFormat.CompleteVerse);
            bool tryVerse = freshVerse && !freshChoice || (freshVerse || !freshChoice) && Random.Range(0, 100) < 20;
            if (!battle.ExpandsChoices && !battle.HalvesChoices && battle.WrongChoicesToRemove == 0 && tryVerse &&
                pool.Count(tier, QuestionFormat.CompleteVerse) > 0)
                return pool.Draw(tier, QuestionFormat.CompleteVerse);
            return pool.Draw(tier, QuestionFormat.MultipleChoice, expanded: battle.ExpandsChoices)
                ?? pool.Draw(tier, QuestionFormat.MultipleChoice) ?? pool.Draw(tier, QuestionFormat.CompleteVerse) ?? pool.Draw(tier,QuestionFormat.BookOrder);
        }

        private void CreateVerseControls(RectTransform parent)
        {
            for (int i = 0; i < verseBlanks.Length; i++)
            {
                int blank = i;
                var button = AddButton("Verse blank " + (i + 1), parent, .04f + .23f*i, .26f + .23f*i,
                    () => PlaceVerseWord(blank), .56f, .67f);
                verseBlanks[i] = button;
                button.gameObject.AddComponent<VerseDrop>().Place = word =>
                {
                    if (!CanArrangeVerse || fixedBookSlots.Contains(blank) || FixedBook(word)) return;
                    selectedWord = word;
                    PlaceVerseWord(blank);
                };
            }
            for (int i = 0; i < answerButtons.Length; i++)
            {
                var drag = answerButtons[i].gameObject.AddComponent<VerseDrag>();
                drag.Word = i;
                drag.EnabledForQuestion = () => CanArrangeVerse && !FixedBook(drag.Word);
            }
            verseSubmit = AddButton("Submit verse", parent, .33f, .67f, SubmitVerse, .19f, .285f);
            SetVerseVisible(false);
        }

        private bool CanArrangeVerse => activeQuestion?.IsOrdered == true && trivia != null &&
            !trivia.IsFinished && !MenuIsOpen && questionPanel.activeInHierarchy;

        private readonly HashSet<int> fixedBookSlots = new HashSet<int>();

        private bool FixedBook(int word) => activeQuestion?.Format == QuestionFormat.BookOrder &&
            fixedBookSlots.Contains(Array.IndexOf(filledWords, word));

        private int OpenVerse(int insight)
        {
            filledWords = Enumerable.Repeat(-1, activeQuestion.WordOrder.Count).ToArray();
            fixedBookSlots.Clear();
            if (activeQuestion.Format == QuestionFormat.BookOrder && insight > 0)
            {
                var slots = Enumerable.Range(0, filledWords.Length).ToList();
                for (int n = 0; n < insight; n++)
                {
                    int index = Random.Range(0, slots.Count);
                    int slot = slots[index];
                    slots.RemoveAt(index);
                    string id = activeQuestion.WordOrder[slot];
                    filledWords[slot] = Array.FindIndex(displayedChoices, 0, displayedChoiceCount, c => c.Id == id);
                    fixedBookSlots.Add(slot);
                }
            }
            selectedWord = -1;
            questionHeading.text = $"Complete the verse | {activeQuestion.ScriptureReference} ({activeQuestion.Translation})";
            questionHeading.text += " | Drag or select a word, then a blank";
            if(activeQuestion.Format==QuestionFormat.BookOrder)questionHeading.text="KJV Bible order | Drag books into positions 1-5";
            verseSubmit.GetComponentInChildren<TMP_Text>(true).text=activeQuestion.Format==QuestionFormat.BookOrder?"Submit order":"Submit verse";
            int remove = Math.Min(3, battle?.WrongChoicesToRemove ?? 0);
            int shown = 0;
            for (int i = 0; i < answerButtons.Length; i++)
            {
                bool visible = i < displayedChoiceCount;
                if (visible && remove > 0 && !activeQuestion.WordOrder.Contains(displayedChoices[i].Id))
                { visible = false; remove--; }
                var button = answerButtons[i];
                button.gameObject.SetActive(visible);
                if (!visible) continue;
                float x = .04f + (shown % 4)*.23f, top = .535f - (shown / 4)*.114f;
                RpgUi.Place((RectTransform)button.transform, x, top-.105f, x+.22f, top);
                shown++;
            }
            RefreshVerse();
            return shown;
        }

        private void SetVerseVisible(bool visible)
        {
            for (int i=0; i<verseBlanks.Length; i++)
                verseBlanks[i].gameObject.SetActive(visible && i < filledWords.Length);
            verseSubmit.gameObject.SetActive(visible);
        }

        private void SelectVerseWord(int word)
        {
            if (!CanArrangeVerse || FixedBook(word)) return;
            selectedWord = selectedWord == word ? -1 : word;
            RefreshVerse();
            if (selectedWord >= 0)
            {
                int empty = Array.IndexOf(filledWords, -1);
                EventSystem.current?.SetSelectedGameObject(verseBlanks[Math.Max(0,empty)].gameObject);
            }
        }

        private void PlaceVerseWord(int blank)
        {
            if (!CanArrangeVerse || fixedBookSlots.Contains(blank) || (selectedWord >= 0 && FixedBook(selectedWord))) return;
            if (selectedWord >= 0)
            {
                int old = Array.IndexOf(filledWords, selectedWord);
                if (old >= 0) filledWords[old] = filledWords[blank];
                filledWords[blank] = selectedWord;
                selectedWord = -1;
            }
            else filledWords[blank] = -1;
            RefreshVerse();
        }

        private void RefreshVerse()
        {
            string sentence = activeQuestion.Prompt;
            for (int i = 0; i < filledWords.Length; i++)
            {
                int choice = filledWords[i];
                string word = choice < 0 ? "____" : displayedChoices[choice].Text;
                bool fixedSlot = fixedBookSlots.Contains(i);
                verseBlanks[i].interactable = !fixedSlot;
                var label = verseBlanks[i].GetComponentInChildren<TMP_Text>(true);
                label.text = fixedSlot ? $"<color=#FFD675>{i+1}. {word}</color>" : $"{i+1}. {word}";
                if (choice >= 0)
                    sentence = sentence.Replace($"[{i+1}]", word);
            }
            questionPrompt.text = sentence;
            for (int i=0; i<displayedChoiceCount; i++)
            {
                var button = answerButtons[i];
                int placed = Array.IndexOf(filledWords, i);
                button.GetComponentInChildren<TMP_Text>(true).text = displayedChoices[i].Text +
                    (placed >= 0 ? $" ({placed+1})" : "");
                button.image.color = selectedWord == i ? RpgUi.Gold : new Color32(62,49,40,255);
            }
            verseSubmit.interactable = Array.IndexOf(filledWords,-1) < 0;
        }

        private void HighlightResolvedAnswers(TriviaAttempt attempt)
        {
            bool verse = activeQuestion.IsOrdered;
            string sentence = activeQuestion.Prompt;
            for (int i = 0; i < displayedChoiceCount; i++)
            {
                var button = answerButtons[i];
                if (!button.gameObject.activeSelf) continue;

                var choice = displayedChoices[i];
                bool correct = choice.Id == activeQuestion.CorrectAnswerId;
                bool pickedWrong = attempt.AnswerId == choice.Id && !correct;
                string caption = correct ? "Correct" : "Your answer";
                if (verse)
                {
                    int expected = -1;
                    for (int blank = 0; blank < activeQuestion.WordOrder.Count; blank++)
                    {
                        if (activeQuestion.WordOrder[blank] == choice.Id)
                        {
                            expected = blank;
                            break;
                        }
                    }
                    if (expected >= 0)
                        sentence = sentence.Replace($"[{expected + 1}]", $"<color=#99F2B4><b>{choice.Text}</b></color>");
                    int placed = attempt.IsAnswered ? Array.IndexOf(filledWords, i) : -1;
                    pickedWrong = placed >= 0 && placed != expected;
                    correct = expected >= 0 && !pickedWrong;
                    caption = pickedWrong ? $"Your position {placed + 1}" : $"Position {expected + 1}";
                    // Clear any pending word selection when the timer expires.
                    button.image.color = new Color32(62, 49, 40, 255);
                }

                if (!correct && !pickedWrong) continue;
                MarkResolvedChoice(button, choice.Text, correct, caption);
            }
            if (verse) questionPrompt.text = sentence;
        }

        private static void MarkResolvedChoice(Button button, string answer, bool correct, string caption)
        {
            button.image.color = correct ? new Color32(51, 178, 94, 255) : new Color32(218, 74, 70, 255);
            button.GetComponentInChildren<TMP_Text>(true).text = $"<b>{answer}</b>  ({caption})";
        }

        private void SubmitVerse()
        {
            if (!CanArrangeVerse || !verseSubmit.interactable) return;
            if (trivia.TrySubmitWords(filledWords.Select(i => displayedChoices[i].Id).ToArray(), AnswerClock) || trivia.HasTimedOut)
            {
                UpdateQuestionClock(trivia.SecondsAtAnswer);
                ShowQuestionResult(trivia);
            }
        }
    }

    internal sealed class VerseDrop : MonoBehaviour, IDropHandler
    {
        internal Action<int> Place;
        public void OnDrop(PointerEventData e)
        {
            if (e.pointerDrag != null && e.pointerDrag.TryGetComponent<VerseDrag>(out var word) && word.EnabledForQuestion())
                Place(word.Word);
        }
    }

    internal sealed class VerseDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        internal int Word;
        internal Func<bool> EnabledForQuestion;
        private TMP_Text ghost;
        public void OnBeginDrag(PointerEventData e)
        {
            if (!EnabledForQuestion()) return;
            e.eligibleForClick = false;
            ghost = Instantiate(GetComponentInChildren<TMP_Text>(),GetComponentInParent<Canvas>().transform);
            ghost.rectTransform.anchorMin = ghost.rectTransform.anchorMax = Vector2.one*.5f;
            ghost.rectTransform.sizeDelta = new Vector2(150,44);
            ghost.raycastTarget = false;
            ghost.color = RpgUi.Gold;
            OnDrag(e);
        }
        public void OnDrag(PointerEventData e)
        {
            if (ghost != null && RectTransformUtility.ScreenPointToWorldPointInRectangle(
                (RectTransform)ghost.transform.parent, e.position, e.pressEventCamera, out var position))
                ghost.transform.position = position;
        }
        public void OnEndDrag(PointerEventData e) => Clear();
        private void OnDisable() => Clear();
        private void Clear() { if (ghost != null) Destroy(ghost.gameObject); ghost = null; }
    }
}
