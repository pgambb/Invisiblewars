using System;
using System.Collections.Generic;

namespace InvisibleWars
{
    public sealed class TriviaAttempt
    {
        public const double TimeLimitSeconds = 15d;
        public const int ChoiceCount = 4;
        public const int ExpandedChoiceCount = 6;

        private readonly HashSet<string> validAnswers = new HashSet<string>(StringComparer.Ordinal);
        private readonly string correctAnswerId;
        private readonly double timeLimit;
        private double? deadline;

        public TriviaAttempt(BibleQuestion question, double timeLimit = TimeLimitSeconds)
        {
            if (question == null || question.Review != QuestionReview.Reviewed ||
                question.Choices.Count is not (ChoiceCount or ExpandedChoiceCount))
                throw new ArgumentException("A reviewed question with four or six choices is required.", nameof(question));

            foreach (var choice in question.Choices)
            {
                if (string.IsNullOrWhiteSpace(choice.Id) || !validAnswers.Add(choice.Id))
                    throw new ArgumentException("Answer IDs must be unique and nonempty.", nameof(question));
            }

            if (!validAnswers.Contains(question.CorrectAnswerId))
                throw new ArgumentException("The correct answer ID must identify one of the choices.", nameof(question));

            correctAnswerId = question.CorrectAnswerId;
            this.timeLimit = timeLimit;
        }

        public string AnswerId { get; private set; }
        public bool IsAnswered => AnswerId != null;
        public bool IsCorrect => IsAnswered && AnswerId == correctAnswerId;
        public bool HasTimedOut { get; private set; }
        public bool IsFinished => IsAnswered || HasTimedOut;
        public double SecondsAtAnswer { get; private set; }

        public void StartTimer(double now)
        {
            deadline ??= now + timeLimit;
        }

        public double SecondsRemaining(double now) => deadline.HasValue
            ? Math.Max(0d, deadline.Value - now)
            : timeLimit;

        public bool TryExpire(double now)
        {
            if (IsFinished || !deadline.HasValue || now < deadline.Value)
                return false;

            HasTimedOut = true;
            return true;
        }

        public bool TrySubmit(string answerId, double now)
        {
            if (IsFinished || !deadline.HasValue || TryExpire(now) || !validAnswers.Contains(answerId))
                return false;

            AnswerId = answerId;
            SecondsAtAnswer = SecondsRemaining(now);
            return true;
        }
    }
}
