using System;
using System.Collections.Generic;
using System.Linq;

namespace InvisibleWars
{
    public sealed class QuestionDeck
    {
        private readonly Dictionary<QuestionDifficulty, List<BibleQuestion>> remaining =
            new Dictionary<QuestionDifficulty, List<BibleQuestion>>();
        private readonly Random random;
        private readonly HashSet<string> used;
        private readonly QuestionDeck reserve;

        public int Count => CountAt(QuestionDifficulty.Easy) + CountAt(QuestionDifficulty.Medium) +
            CountAt(QuestionDifficulty.Hard) + CountAt(QuestionDifficulty.VeryHard);

        public QuestionDeck(IEnumerable<BibleQuestion> questions, Random random, HashSet<string> used = null,
            IEnumerable<BibleQuestion> reserveQuestions = null)
        {
            this.random = random;
            this.used = used ?? new HashSet<string>(StringComparer.Ordinal);
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var question in questions)
            {
                if (!ids.Add(question.Id))
                    continue;

                if (!remaining.TryGetValue(question.Difficulty, out var tier))
                {
                    tier = new List<BibleQuestion>();
                    remaining.Add(question.Difficulty, tier);
                }

                tier.Add(question);
            }
            if (reserveQuestions != null)
                reserve = new QuestionDeck(reserveQuestions.Where(question => !ids.Contains(question.Id)), random, this.used);
        }

        public int CountAt(QuestionDifficulty difficulty) =>
            (remaining.TryGetValue(difficulty, out var tier) ? tier.Count(question => !used.Contains(question.Id)) : 0)
            + (reserve?.CountAt(difficulty) ?? 0);

        public bool HasExpandedQuestions =>
            remaining.Values.Any(tier => tier.Any(question => !used.Contains(question.Id) &&
                question.Choices.Count == TriviaAttempt.ExpandedChoiceCount)) || reserve?.HasExpandedQuestions == true;

        public BibleQuestion Draw(QuestionDifficulty difficulty, bool expandedOnly = false, BibleQuestion differentFrom = null)
        {
            if (!remaining.TryGetValue(difficulty, out var tier))
                return reserve?.Draw(difficulty, expandedOnly, differentFrom);

            tier.RemoveAll(question => used.Contains(question.Id));
            if (tier.Count == 0)
                return reserve?.Draw(difficulty, expandedOnly, differentFrom);
            var eligible = differentFrom == null ? tier : tier.Where(q => q.Format == QuestionFormat.MultipleChoice &&
                q.Id != differentFrom.Id && !string.Equals(q.Prompt.Trim(), differentFrom.Prompt.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
            var pool = expandedOnly ? eligible.Where(q => q.Choices.Count == TriviaAttempt.ExpandedChoiceCount).ToList() : eligible;
            if (pool.Count == 0)
                return reserve?.Draw(difficulty, expandedOnly, differentFrom);
            BibleQuestion question = pool[random.Next(pool.Count)];
            tier.Remove(question);
            used.Add(question.Id);
            return question;
        }
    }
}
