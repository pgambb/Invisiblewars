using System;
using System.Collections.Generic;
using System.Linq;

namespace InvisibleWars
{
    public sealed class TriviaAttempt
    {
        public const double TimeLimitSeconds = 15d;
        public const int ChoiceCount = 4;
        public const int ExpandedChoiceCount = 6;

        private readonly HashSet<string> validAnswers = new HashSet<string>(StringComparer.Ordinal);
        private readonly string correctAnswerId;
        internal double Allowance { get; private set; }
        private double? deadline;
        private readonly double clockSpeed;

        public TriviaAttempt(BibleQuestion question, double timeLimit = TimeLimitSeconds, double clockSpeed = 1d)
        {
            this.clockSpeed = Math.Max(1d, clockSpeed);
            Allowance = timeLimit;
            if (question == null || question.Review != QuestionReview.Reviewed ||
                !(question.Format switch { QuestionFormat.TrueFalse => question.Choices.Count == 2,
                    QuestionFormat.BookOrder => question.Choices.Count == 5 && question.WordOrder.Count == 5 && BibleBookOrder.Valid(question),
                    QuestionFormat.CompleteVerse => question.WordOrder.Count is >= 2 and <= 4 &&
                        question.Choices.Count > question.WordOrder.Count && question.Choices.Count <= question.WordOrder.Count + 3,
                    _ => question.Choices.Count is ChoiceCount or ExpandedChoiceCount }))
                throw new ArgumentException("Question format and answer count must agree.", nameof(question));

            foreach (var choice in question.Choices)
            {
                if (string.IsNullOrWhiteSpace(choice.Id) || !validAnswers.Add(choice.Id))
                    throw new ArgumentException("Answer IDs must be unique and nonempty.", nameof(question));
            }

            if (question.IsOrdered)
            {
                if (question.WordOrder.Distinct().Count() != question.WordOrder.Count || !question.WordOrder.All(validAnswers.Contains))
                    throw new ArgumentException("The verse needs distinct word IDs from its bank.");
                wordCount = question.WordOrder.Count;
                correctAnswerId = string.Join("|", question.WordOrder);
                return;
            }
            if (!validAnswers.Contains(question.CorrectAnswerId))
                throw new ArgumentException("The correct answer ID must identify one of the choices.", nameof(question));

            correctAnswerId = question.CorrectAnswerId;
        }

        private readonly int wordCount;
        internal IReadOnlyList<string> SubmittedWords { get; private set; }

        public bool TrySubmitWords(string[] words, double now)
        {
            if (wordCount == 0 || words == null || words.Length != wordCount ||
                !words.All(validAnswers.Contains) || words.Distinct().Count() != wordCount) return false;
            if (!Finish(string.Join("|", words), now)) return false;
            // A later rearrangement or retry must not change the graded order in history.
            SubmittedWords = Array.AsReadOnly((string[])words.Clone());
            return true;
        }

        public string AnswerId { get; private set; }
        public bool IsAnswered => AnswerId != null;
        public bool IsCorrect => IsAnswered && AnswerId == correctAnswerId;
        public bool HasTimedOut { get; private set; }
        public bool IsFinished => IsAnswered || HasTimedOut;
        public double SecondsAtAnswer { get; private set; }

        public void StartTimer(double now)
        {
            deadline ??= now + Allowance / clockSpeed;
        }

        public double SecondsRemaining(double now) => deadline.HasValue
            ? Math.Max(0d, (deadline.Value - now) * clockSpeed)
            : Allowance;

        internal bool TimerRunning(double now) => !IsFinished && deadline.HasValue && now < deadline.Value;

        internal void AddTime(double seconds)
        {
            if(!deadline.HasValue||IsFinished)return;
            deadline+=seconds/clockSpeed;
            Allowance+=seconds;
        }

        public bool TryExpire(double now)
        {
            if (IsFinished || !deadline.HasValue || now < deadline.Value)
                return false;

            HasTimedOut = true;
            return true;
        }

        public bool TrySubmit(string answerId, double now)
        {
            return wordCount == 0 && validAnswers.Contains(answerId) && Finish(answerId, now);
        }

        private bool Finish(string answerId, double now)
        {
            if (IsFinished || !deadline.HasValue || TryExpire(now))
                return false;

            AnswerId = answerId;
            SecondsAtAnswer = SecondsRemaining(now);
            return true;
        }
    }
}
