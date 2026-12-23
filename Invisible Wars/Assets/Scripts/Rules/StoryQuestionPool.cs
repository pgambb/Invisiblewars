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
        internal Action<string, QuestionDifficulty, QuestionFormat, string> Audit;
        private readonly HashSet<string> reportedEmpty = new();

        internal StoryQuestionPool(BibleQuestion[] current, BibleQuestion[] earlier, HashSet<string> used, System.Random random)
        {
            cards = current.Concat(earlier).GroupBy(q => q.Id).Select(group => group.First()).ToArray();
            local = current.Select(q => q.Id).ToHashSet();
            this.used = used;
            QuestionHistory.Upgrade(used, cards);
            this.random = random;
        }

        internal int Count(QuestionDifficulty tier, QuestionFormat format)
        {
            var all = cards.Where(q => q.Difficulty == tier && q.Format == format).ToArray();
            int fresh = all.Where(q => !QuestionHistory.Seen(used, q)).Select(QuestionHistory.Key).Distinct().Count();
            string key = tier + "/" + format;
            if (fresh == 0 && reportedEmpty.Add(key))
                Audit?.Invoke("pool-exhausted", tier, format, $"records={all.Length}; history-blocked={all.Count(q => QuestionHistory.Seen(used,q))}");
            return fresh;
        }

        internal bool HasRegular(QuestionDifficulty tier) =>
            HasFresh(tier,QuestionFormat.MultipleChoice) || HasFresh(tier,QuestionFormat.CompleteVerse) || HasFresh(tier,QuestionFormat.BookOrder);

        internal bool HasExpanded => cards.Any(q => !QuestionHistory.Seen(used, q) && q.Format == QuestionFormat.MultipleChoice &&
            q.Choices.Count == TriviaAttempt.ExpandedChoiceCount);

        internal bool HasFresh(QuestionDifficulty tier, QuestionFormat format) =>
            cards.Any(q => q.Difficulty == tier && q.Format == format && !QuestionHistory.Seen(used, q));

        internal BibleQuestion Draw(QuestionDifficulty tier, QuestionFormat format, bool expanded = false, BibleQuestion different = null)
        {
            var eligible = cards.Where(q => !QuestionHistory.Seen(used, q) && q.Difficulty == tier && q.Format == format &&
                (!expanded || q.Choices.Count == TriviaAttempt.ExpandedChoiceCount) &&
                (different == null || (q.Id != different.Id &&
                !string.Equals(q.Prompt.Trim(), different.Prompt.Trim(), StringComparison.OrdinalIgnoreCase)))).ToArray();
            if (eligible.Length == 0)
            {
                Audit?.Invoke("draw-unavailable", tier, format, expanded ? "expanded choices required" : "no unseen eligible question");
                return null;
            }
            int duplicateRecords = cards.Count(q => q.Difficulty == tier && q.Format == format &&
                !used.Contains(q.Id) && QuestionHistory.Seen(used,q));
            if (duplicateRecords > 0)
                Audit?.Invoke("duplicate-blocked", tier, format, $"duplicate IDs excluded={duplicateRecords}; snapshot, not additional questions");
            // Never recycle; use current chapter first, then unseen unlocked chapters.
            int Priority(BibleQuestion q) => local.Contains(q.Id) ? 0 : 1;
            int best = eligible.Min(Priority);
            var choices = eligible.Where(q => Priority(q) == best).ToArray();
            var chosen = choices[random.Next(choices.Length)];
            QuestionHistory.Record(used, chosen);
            return chosen;
        }
    }
}
