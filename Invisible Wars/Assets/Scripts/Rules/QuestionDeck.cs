using System;
using System.Collections.Generic;
using System.Linq;

namespace InvisibleWars
{
    // IDs preserve old saves; normalized text also catches copies imported under new IDs.
    internal static class QuestionHistory
    {
        [Serializable] internal sealed class RepeatGroup { public string identity; public string[] questionIds; }
        [Serializable] internal sealed class RepeatCatalog { public RepeatGroup[] groups; }
        private static Dictionary<string, string> aliases;
        internal static RepeatGroup[] ReadGroups()
        {
            var asset = UnityEngine.Resources.Load<UnityEngine.TextAsset>("QuestionRepeatGroups");
            return asset == null ? Array.Empty<RepeatGroup>() :
                UnityEngine.JsonUtility.FromJson<RepeatCatalog>(asset.text).groups ?? Array.Empty<RepeatGroup>();
        }
        internal static string Key(BibleQuestion q)
        {
            if (aliases == null)
            {
                aliases = new Dictionary<string, string>(StringComparer.Ordinal);
                foreach (var group in ReadGroups())
                    foreach (string id in group.questionIds) aliases.Add(id, "repeat:" + group.identity);
            }
            return q.Id != null && aliases.TryGetValue(q.Id, out string identity) ? identity : PromptKey(q);
        }
        internal static string PromptKey(BibleQuestion q) => q.Format==QuestionFormat.BookOrder ? "book-order:"+string.Join("|",q.Choices.Select(c=>c.Text).OrderBy(n=>n,StringComparer.Ordinal)) : "content:" +
            System.Text.RegularExpressions.Regex.Replace((q.Prompt ?? "").Normalize().ToLowerInvariant(), @"[^\p{L}\p{N}]+", " ").Trim();
        internal static bool Seen(HashSet<string> history, BibleQuestion q) => history.Contains(q.Id) || history.Contains(Key(q)) || history.Contains(PromptKey(q));
        internal static void Record(HashSet<string> history, BibleQuestion q) { history.Add(q.Id); history.Add(Key(q)); history.Add(PromptKey(q)); }
        internal static void Upgrade(HashSet<string> history, IEnumerable<BibleQuestion> cards)
        {
            foreach (var q in cards) if (history.Contains(q.Id) || history.Contains(PromptKey(q)))
            { history.Add(Key(q)); history.Add(PromptKey(q)); }
        }
    }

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
            questions = questions.ToArray();
            QuestionHistory.Upgrade(this.used, questions);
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

        private IEnumerable<BibleQuestion> AvailableAt(QuestionDifficulty difficulty) =>
            (remaining.TryGetValue(difficulty, out var tier)
                ? tier.Where(question => !QuestionHistory.Seen(used, question)) : Enumerable.Empty<BibleQuestion>())
            .Concat(reserve?.AvailableAt(difficulty) ?? Enumerable.Empty<BibleQuestion>());

        public int CountAt(QuestionDifficulty difficulty) =>
            AvailableAt(difficulty).Select(QuestionHistory.Key).Distinct().Count();

        public bool HasExpandedQuestions =>
            remaining.Values.Any(tier => tier.Any(question => !QuestionHistory.Seen(used, question) &&
                question.Choices.Count == TriviaAttempt.ExpandedChoiceCount)) || reserve?.HasExpandedQuestions == true;

        public BibleQuestion Draw(QuestionDifficulty difficulty, bool expandedOnly = false, BibleQuestion differentFrom = null)
        {
            if (!remaining.TryGetValue(difficulty, out var tier))
                return reserve?.Draw(difficulty, expandedOnly, differentFrom);

            tier.RemoveAll(question => QuestionHistory.Seen(used, question));
            if (tier.Count == 0)
                return reserve?.Draw(difficulty, expandedOnly, differentFrom);
            var eligible = differentFrom == null ? tier : tier.Where(q => q.Format == QuestionFormat.MultipleChoice &&
                q.Id != differentFrom.Id && !string.Equals(q.Prompt.Trim(), differentFrom.Prompt.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
            var pool = expandedOnly ? eligible.Where(q => q.Choices.Count == TriviaAttempt.ExpandedChoiceCount).ToList() : eligible;
            if (pool.Count == 0)
                return reserve?.Draw(difficulty, expandedOnly, differentFrom);
            BibleQuestion question = pool[random.Next(pool.Count)];
            tier.Remove(question);
            QuestionHistory.Record(used, question);
            return question;
        }
    }
}
