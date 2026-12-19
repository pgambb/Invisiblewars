#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace InvisibleWars
{
    public static class QuestionHistoryQA
    {
        [Serializable] private sealed class Inventory { public Card[] questions; }
        [Serializable] private sealed class Card
        {
            public string id, prompt, contentKey, reference, answer, format, difficulty, path;
            public string[] banks;
        }
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        private static void Check(bool condition, string message) { if (!condition) throw new Exception(message); }

        [MenuItem("Invisible Wars/QA/Audit question banks")]
        public static void Audit()
        {
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
            var banks = Resources.LoadAll<BibleQuestionBank>(string.Empty);
            // Inspect raw serialized arrays: GetReviewedQuestions intentionally hides duplicate IDs.
            var membership = new Dictionary<BibleQuestion, List<string>>();
            foreach (var bank in banks)
            {
                var array = new SerializedObject(bank).FindProperty("questions");
                var seen = new HashSet<BibleQuestion>();
                for (int i = 0; i < array.arraySize; i++)
                {
                    var q = array.GetArrayElementAtIndex(i).objectReferenceValue as BibleQuestion;
                    Check(q != null, "Missing card in " + bank.name);
                    Check(seen.Add(q), "Duplicate card reference in " + bank.name + ": " + q.Id);
                    if (!membership.TryGetValue(q, out var names)) membership.Add(q, names = new List<string>());
                    names.Add(bank.name);
                }
            }
            var cards = AssetDatabase.FindAssets("t:BibleQuestion", new[] { "Assets" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<BibleQuestion>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(q => q != null).Concat(membership.Keys).Distinct().ToArray();
            foreach (var q in cards)
            {
                Check(!string.IsNullOrWhiteSpace(q.Id) && !string.IsNullOrWhiteSpace(q.Prompt), "Blank ID/prompt: " + q.name);
                Check(q.Format == QuestionFormat.CompleteVerse ? q.WordOrder.Count > 0 : q.Choices.Any(c => c.Id == q.CorrectAnswerId), "Missing correct answer: " + q.Id);
            }
            var knownIds = cards.Select(q => q.Id).ToHashSet();
            var aliasIds = new HashSet<string>();
            foreach (var group in QuestionHistory.ReadGroups())
            {
                Check(!string.IsNullOrWhiteSpace(group.identity) && group.questionIds.Length > 1, "Invalid repeat group");
                foreach (var id in group.questionIds)
                    Check(knownIds.Contains(id) && aliasIds.Add(id), "Missing or multiply grouped question: " + id);
            }
            foreach (var group in cards.GroupBy(QuestionHistory.PromptKey).Where(g => g.Count() > 1))
                Check(group.All(q => aliasIds.Contains(q.Id)) && group.Select(QuestionHistory.Key).Distinct().Count() == 1,
                    "Unreviewed duplicate wording: " + string.Join(", ", group.Select(q => q.Id)));
            var collisions = cards.GroupBy(q => q.Id).Where(g => g.Count() > 1).ToArray();
            var duplicates = cards.GroupBy(QuestionHistory.Key).Where(g => g.Count() > 1).ToArray();
            var inventory = cards.OrderBy(q => q.Id).Select(q => new Card
            {
                id = q.Id, prompt = q.Prompt, contentKey = QuestionHistory.Key(q), reference = q.ScriptureReference,
                answer = q.Format == QuestionFormat.CompleteVerse ? string.Join(" ", q.WordOrder) : q.Choices.First(c => c.Id == q.CorrectAnswerId).Text,
                format = q.Format.ToString(), difficulty = q.Difficulty.ToString(), path = AssetDatabase.GetAssetPath(q),
                banks = membership.TryGetValue(q, out var names) ? names.ToArray() : Array.Empty<string>()
            }).ToArray();
            Directory.CreateDirectory(Path.Combine(root, "work"));
            File.WriteAllText(Path.Combine(root, "work/question-inventory.json"), JsonUtility.ToJson(new Inventory { questions = inventory }, true));
            var report = new StringBuilder("# Question-bank audit\n\n");
            report.AppendLine($"{banks.Length} banks; {cards.Length} question assets; {membership.Count} bank-linked assets; {collisions.Length} duplicate ID groups; {duplicates.Length} duplicate content groups.\n");
            report.AppendLine("Question definitions are Unity ScriptableObject `.asset` files under `Invisible Wars/Assets/Content/Questions` and embedded in some `Assets/Content/Resources/*Questions.asset` banks. Reviewed exact duplicates/paraphrases share identities in `Assets/Content/Resources/QuestionRepeatGroups.json`. The audit fails for new unreviewed exact duplicates, ID collisions, or broken repeat groups. The JSON inventory is a generated audit/export, not a second runtime source.\n");
            report.AppendLine("## Reviewed repeat groups (blocked by shared identity)\n");
            foreach (var group in duplicates)
                report.AppendLine("- " + group.First().Prompt + " -- " + string.Join(", ", group.Select(q => "`" + q.Id + "`")));
            report.AppendLine("\n## Duplicate IDs (must be fixed)\n");
            foreach (var group in collisions) report.AppendLine("- " + group.Key);
            if (collisions.Length == 0) report.AppendLine("None.");
            report.AppendLine("\n## Possible paraphrases for review\n\nSame scripture reference and correct answer can indicate a duplicate fact, but does not prove identical meaning. These are review candidates, not automatic content deletions.\n");
            var suspects = inventory.Where(q => q.format != nameof(QuestionFormat.TrueFalse))
                .GroupBy(q => (q.reference.Trim().ToLowerInvariant(), q.answer.Trim().TrimEnd('.').ToLowerInvariant()))
                .Where(g => g.Select(q => q.contentKey).Distinct().Count() > 1).ToArray();
            foreach (var group in suspects)
            {
                report.AppendLine("- " + group.First().reference + " / " + group.First().answer);
                foreach (var q in group) report.AppendLine("  - `" + q.id + "`: " + q.prompt);
            }
            File.WriteAllText(Path.Combine(root, "planning/Question_Bank_Audit.md"), report.ToString());
            Check(collisions.Length == 0, "Duplicate question IDs; see audit report");
            // Every exact-content group must be blocked across pools after one member is seen.
            foreach (var group in duplicates)
            {
                var history = new HashSet<string> { group.First().Id }; QuestionHistory.Upgrade(history, cards);
                Check(group.All(q => QuestionHistory.Seen(history, q)), "Unblocked duplicate content");
            }
            Debug.Log($"PASS QUESTION AUDIT: {cards.Length} assets, {duplicates.Length} duplicate groups blocked; {suspects.Length} paraphrase candidate groups. Export: work/question-inventory.json");
        }

        [MenuItem("Invisible Wars/QA/Question history persistence")]
        public static void Run()
        {
            Audit();
            var root = Path.Combine(Path.GetTempPath(), "IW-QuestionHistory-QA", Guid.NewGuid().ToString("N"));
            var store = new CampaignSaveStore(root);
            var q = Resources.Load<BibleQuestionBank>(BibleQuestionBank.PrototypeResourceName).GetReviewedQuestions().First();
            var n = Resources.Load<BibleQuestionBank>("Noah Questions").GetReviewedQuestions().First(x => QuestionHistory.Key(x) != QuestionHistory.Key(q));
            var old = Resources.Load<BibleQuestionBank>(BibleQuestionBank.PrototypeResourceName).GetReviewedQuestions().First(x => QuestionHistory.Key(x) != QuestionHistory.Key(q));
            var save = new CampaignCheckpoint
            {
                version = 9, id = Guid.NewGuid().ToString("N"), name = "Isolated history QA", chapter = "Genesis", occupation = "Minister",
                health = HeroOccupations.MaxHealth(HeroOccupation.Minister, 1), usedQuestions = new[] { old.Id }, inventory = Array.Empty<CampaignCheckpoint.ItemStack>()
            };
            store.Write(save);
            Check(store.List(out var skipped).Count == 1 && !skipped, "Legacy save remains readable");
            var go = new GameObject("Isolated question-history test"); go.SetActive(false);
            var controller = go.AddComponent<BoardPrototypeController>(); var type = controller.GetType();
            void Set(string name, object value) => type.GetField(name, Flags).SetValue(controller, value);
            object Call(string name, params object[] args) => type.GetMethod(name, Flags).Invoke(controller, args);
            void Load(CampaignCheckpoint checkpoint)
            {
                var entryType = type.GetNestedType("ChapterEntry", BindingFlags.NonPublic);
                var entry = Activator.CreateInstance(entryType);
                entryType.GetField("UsedQuestions").SetValue(entry, new HashSet<string>(checkpoint.usedQuestions));
                entryType.GetField("QuestionHistory").SetValue(entry, checkpoint.questionHistory);
                Set("chapterEntry", entry); Set("usedQuestions", new HashSet<string>(checkpoint.usedQuestions));
                Set("chapter", Enum.Parse<BoardChapter>(checkpoint.chapter));
                Call("RestoreQuestionHistory");
            }
            HashSet<string> History() => (HashSet<string>)type.GetField("usedQuestions", Flags).GetValue(controller);
            Set("saveStore", store); Set("saveId", save.id); Set("saveName", save.name); Set("occupation", HeroOccupation.Minister);
            // Route audit logs to the isolated test directory as well as the save file.
            var logField = type.GetField("triviaCoverageFile", BindingFlags.Static | BindingFlags.NonPublic);
            var previousLog = logField.GetValue(null); logField.SetValue(null, Path.Combine(root, "coverage.tsv"));
            try
            {
                Load(save);
                Check(QuestionHistory.Seen(History(), old), "ID-only historical records upgraded");
                Call("RecordPresentedQuestion", q); // Recorded before answering: wrong/timeout/abandon all stay used.
                var reloaded = store.List(out skipped).Single();
                Check(!skipped && reloaded.questionHistory.Length == 1 && reloaded.questionHistory[0].board == "Genesis", "Presented question persisted immediately");
                Load(reloaded);
                Check(QuestionHistory.Seen(History(), q), "Current-board reload preserves presented question");
                var story = new StoryQuestionPool(new[] { q }, Array.Empty<BibleQuestion>(), History(), new System.Random(1));
                Check(story.Draw(q.Difficulty, q.Format) == null, "Reloaded story pool cannot repeat");
                Check(new QuestionDeck(new[] { q }, new System.Random(1), History()).Draw(q.Difficulty) == null, "Reloaded special/item deck cannot repeat");
                Check((bool)Call("TryRestartQuestionHistory"), "Explicit board restart succeeds");
                var reset = store.List(out _).Single(); Load(reset);
                Check(!QuestionHistory.Seen(History(), q) && QuestionHistory.Seen(History(), old), "Restart removes only current board, retaining legacy history");
                Call("RecordPresentedQuestion", q);
                reloaded = store.List(out _).Single();
                reloaded.chapter = "Noah"; reloaded.usedQuestions = History().ToArray(); store.Write(reloaded); Load(reloaded);
                Call("RecordPresentedQuestion", n);
                reloaded = store.List(out _).Single(); Load(reloaded);
                Check(QuestionHistory.Seen(History(), q) && QuestionHistory.Seen(History(), n), "Next-board reload retains both boards");
                Check((bool)Call("TryRestartQuestionHistory"), "Next-board restart succeeds");
                reset = store.List(out _).Single(); Load(reset);
                Check(QuestionHistory.Seen(History(), q) && !QuestionHistory.Seen(History(), n), "Next-board restart retains previous board only");
                Check(reset.questionHistory.Single().board == "Genesis", "Only current-board ledger rows deleted");
                string firstId = save.id;
                save.id = Guid.NewGuid().ToString("N"); save.name = "Other hero"; save.occupation = "ProdigalSon"; save.usedQuestions = Array.Empty<string>(); store.Write(save);
                var other = store.List(out _).Single(s => s.id == save.id);
                Check(other.questionHistory == null || other.questionHistory.Length == 0, "Separate saves/classes have separate history");
                store.Delete(firstId);
                Check(!File.Exists(Path.Combine(root, firstId + ".json")) && store.List(out _).Count == 1, "Save deletion removes its embedded tracker only");
                Debug.Log("PASS QUESTION HISTORY: legacy migration, immediate presentation persistence, reload, pool filtering, board transition, explicit restarts, isolated heroes, deletion. Isolated folder: " + root);
            }
            finally { logField.SetValue(null, previousLog); UnityEngine.Object.DestroyImmediate(go); }
            TabletopCombatQA.Run();
        }
    }
}
#endif
