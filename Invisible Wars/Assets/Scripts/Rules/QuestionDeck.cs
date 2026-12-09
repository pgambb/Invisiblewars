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

        public BibleQuestion Draw(QuestionDifficulty difficulty)
        {
            if (!remaining.TryGetValue(difficulty, out var tier))
                return reserve?.Draw(difficulty);

            tier.RemoveAll(question => used.Contains(question.Id));
            if (tier.Count == 0)
                return reserve?.Draw(difficulty);
            int index = random.Next(tier.Count);
            BibleQuestion question = tier[index];
            tier.RemoveAt(index);
            used.Add(question.Id);
            return question;
        }
    }
}
