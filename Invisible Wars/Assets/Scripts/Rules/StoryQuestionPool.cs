using System;
using System.Collections.Generic;
using System.Linq;

namespace InvisibleWars
{
    // Enemy questions unlock by authored story bank. The global used IDs survive board transitions.
    internal sealed class StoryQuestionPool
    {
        private readonly BibleQuestion[] cards;
        private readonly HashSet<string> local;
        private readonly HashSet<string> used;
        private readonly System.Random random;
        private readonly Dictionary<string, int> lastShown = new();
        private int sequence;

        internal StoryQuestionPool(BibleQuestion[] current, BibleQuestion[] earlier, HashSet<string> used, System.Random random)
        {
            cards = current.Concat(earlier).GroupBy(q => q.Id).Select(group => group.First()).ToArray();
            local = current.Select(q => q.Id).ToHashSet();
            this.used = used;
            this.random = random;
        }

        internal int Count(QuestionDifficulty tier, QuestionFormat format) =>
            cards.Count(q => q.Difficulty == tier && q.Format == format);

        internal bool HasExpanded => cards.Any(q => q.Format == QuestionFormat.MultipleChoice &&
            q.Choices.Count == TriviaAttempt.ExpandedChoiceCount);

        internal bool HasFresh(QuestionDifficulty tier, QuestionFormat format) =>
            cards.Any(q => q.Difficulty == tier && q.Format == format && !used.Contains(q.Id));

        internal BibleQuestion Draw(QuestionDifficulty tier, QuestionFormat format, bool expanded = false, BibleQuestion different = null)
        {
            var eligible = cards.Where(q => q.Difficulty == tier && q.Format == format &&
                (!expanded || q.Choices.Count == TriviaAttempt.ExpandedChoiceCount) &&
                (different == null || (q.Id != different.Id &&
                !string.Equals(q.Prompt.Trim(), different.Prompt.Trim(), StringComparison.OrdinalIgnoreCase)))).ToArray();
            if (eligible.Length == 0) return null;
            // Exhaust fresh local material, then fresh earlier stories. Review the least recently seen
            // questions only when that tier and format run dry, without clearing campaign history.
            int Priority(BibleQuestion q) => !used.Contains(q.Id) ? (local.Contains(q.Id) ? -2 : -1)
                : lastShown.TryGetValue(q.Id, out int order) ? order : 0;
            int best = eligible.Min(Priority);
            var choices = eligible.Where(q => Priority(q) == best).ToArray();
            var chosen = choices[random.Next(choices.Length)];
            used.Add(chosen.Id);
            lastShown[chosen.Id] = ++sequence;
            return chosen;
        }
    }
}
