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

        internal static BibleQuestion BookOrderFixture()
        {
            var q=ScriptableObject.CreateInstance<BibleQuestion>();
            JsonUtility.FromJsonOverwrite("{\"id\":\"qa.book-order\",\"prompt\":\"Put these five books in KJV Bible order.\",\"scriptureReference\":\"KJV book order\",\"translation\":\"KJV\",\"explanation\":\"Order follows the 66-book KJV contents.\",\"difficulty\":2,\"format\":3,\"review\":1,\"correctAnswerId\":\"\",\"choices\":[{\"id\":\"a\",\"text\":\"Galatians\"},{\"id\":\"b\",\"text\":\"Ephesians\"},{\"id\":\"c\",\"text\":\"Philippians\"},{\"id\":\"d\",\"text\":\"Colossians\"},{\"id\":\"e\",\"text\":\"1 Thessalonians\"}],\"wordOrder\":[\"a\",\"b\",\"c\",\"d\",\"e\"]}",q);
            return q;
        }
        public static void CheckBookOrder()
        {
            var q=BookOrderFixture();
            try{
                var a=new TriviaAttempt(q,30);a.StartTimer(0);
                Check(!a.TrySubmitWords(new[]{"a","a","c","d","e"},1),"Duplicate book accepted");
                Check(!a.TrySubmitWords(new[]{"a","b","c","d"},1),"Partial order accepted");
                Check(a.TrySubmitWords(q.WordOrder.ToArray(),1)&&a.IsCorrect,"Correct book sequence rejected");
                a=new TriviaAttempt(q,30);a.StartTimer(0);Check(a.TrySubmitWords(q.WordOrder.Reverse().ToArray(),1)&&!a.IsCorrect,"Reverse order accepted as correct");
                a=new TriviaAttempt(q,30);a.StartTimer(0);Check(!a.TrySubmitWords(q.WordOrder.ToArray(),30)&&a.HasTimedOut,"Late order accepted");
                var history=new HashSet<string>();QuestionHistory.Record(history,q);
                JsonUtility.FromJsonOverwrite("{\"id\":\"qa.book-order-copy\",\"prompt\":\"Different wording\"}",q);
                Check(QuestionHistory.Seen(history,q),"Same book set repeats under a new ID");
                JsonUtility.FromJsonOverwrite("{\"wordOrder\":[\"e\",\"d\",\"c\",\"b\",\"a\"]}",q);
                bool rejected=false;try{new TriviaAttempt(q,30);}catch(ArgumentException){rejected=true;}
                Check(rejected,"Noncanonical authored answer accepted");
                Debug.Log("PASS BookOrder: canonical key, five unique books, grading, timeout and no-repeat identity");
            }finally{UnityEngine.Object.DestroyImmediate(q);}
        }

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
                .Where(q => q != null && q.Review == QuestionReview.Reviewed).Concat(membership.Keys).Distinct().ToArray();
            foreach (var q in cards)
            {
                Check(!string.IsNullOrWhiteSpace(q.Id) && !string.IsNullOrWhiteSpace(q.Prompt), "Blank ID/prompt: " + q.name);
                Check(q.IsOrdered ? q.WordOrder.Count > 0 : q.Choices.Any(c => c.Id == q.CorrectAnswerId), "Missing correct answer: " + q.Id);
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
                answer = q.IsOrdered ? string.Join(" ", q.WordOrder) : q.Choices.First(c => c.Id == q.CorrectAnswerId).Text,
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

        [Serializable] private sealed class HistorySeed { public string[] ids; }
        public static void VerifyTriviaRelease()
        {
            ScriptureReadingQA.Run();
            CheckBattleReserve();
            TabletopCombatQA.Run();
        }
        public static void CheckBattleReserve()
        {
            var banks = Resources.LoadAll<BibleQuestionBank>(string.Empty);
            var genesis = banks.Single(b=>b.name==BibleQuestionBank.PrototypeResourceName).GetReviewedQuestions();
            var fallback = banks.Single(b=>b.name=="Bible-wide Fallback Questions").GetReviewedQuestions();
            var noah = banks.Single(b=>b.name=="Noah Questions").GetReviewedQuestions();
            var added = genesis.Where(q=>q.Id.StartsWith("eden.reserve.")).ToArray();
            Check(added.Length==48 && added.All(q=>q.Choices.Count==4 &&
                q.Choices.Select(a=>a.Id).Distinct().Count()==4 && q.Choices.Any(a=>a.Id==q.CorrectAnswerId)),
                "New Genesis answers");
            var go=new GameObject("Isolated combat reserve"); go.SetActive(false);
            var c=go.AddComponent<BoardPrototypeController>();
            var type=c.GetType();
            void Set(string name,object value)=>type.GetField(name,Flags).SetValue(c,value);
            object Call(string name,params object[] args)=>type.GetMethod(name,Flags).Invoke(c,args);
            var mode=type.GetField("constructFighting",BindingFlags.Static|BindingFlags.NonPublic);
            var previousMode=mode.GetValue(null);
            try
            {
                mode.SetValue(null,true); // suppress campaign logging
                Set("battle",new TriviaBattle(false,10,11,6,HeroOccupation.Minister));
                foreach(var key in new[]{"itemQuestions","boardFallbackQuestions","archiveQuestions","chapterFormats","generalFormats"})
                    Set(key,Array.Empty<BibleQuestion>());
                var ids=genesis.Where(q=>!added.Contains(q)&&q.Format!=QuestionFormat.TrueFalse &&
                    q.Difficulty>=QuestionDifficulty.Hard).Select(q=>q.Id).ToArray();
                string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../work/sanctuary-tier-ids.txt"));
                if(File.Exists(path)) ids=File.ReadAllLines(path);
                foreach(var chapter in new[]{BoardChapter.Genesis,BoardChapter.Noah,BoardChapter.Abraham,BoardChapter.Jacob})
                foreach(var tier in new[]{QuestionDifficulty.Hard,QuestionDifficulty.VeryHard})
                {
                    var historyPath=Path.GetFullPath(Path.Combine(Application.dataPath,"../../work/question-library/jacob-used-question-qa.json"));
                    var seedIds=chapter==BoardChapter.Jacob && File.Exists(historyPath)
                        ? JsonUtility.FromJson<HistorySeed>("{\"ids\":"+File.ReadAllText(historyPath)+"}").ids : ids;
                    var used=new HashSet<string>(seedIds);
                    Set("chapter",chapter);
                    Set("usedQuestions",used);
                    Call("InitializeStoryPool",(object)banks);
                    Call("ResetFormatDecks",new HashSet<string>());
                    var names=new[]{BibleQuestionBank.PrototypeResourceName,"Noah Questions","Abraham Questions","Jacob Questions"};
                    var stages=new[]{banks.Single(b=>b.name==names[(int)chapter]).GetReviewedQuestions().ToArray(), Enumerable.Range(0,(int)chapter).SelectMany(i=>banks.Single(b=>b.name==names[i]).GetReviewedQuestions()).ToArray(), fallback.ToArray()};
                    int draws=0;
                    foreach(var stage in stages)
                    {
                        var eligible=stage.Where(q=>q.Difficulty==tier && q.Format!=QuestionFormat.TrueFalse &&
                            !QuestionHistory.Seen(used,q)).Select(QuestionHistory.Key).ToHashSet();
                        if(eligible.Count==0)continue;
                        int count=eligible.Count;
                        while(eligible.Count>0)
                        {
                            Check((int)Call("CombatCountAt",tier)>0,"tier lost too soon");
                            var q=(BibleQuestion)Call("DrawCombatQuestion",tier);
                            Check(q!=null && stage.Contains(q) && eligible.Remove(QuestionHistory.Key(q)) &&
                                q.Difficulty==tier && !seedIds.Contains(q.Id),"priority, tier and no repeats");
                            Check((bool)Call("IsCombatFallback",q)==(stage==stages[2]),"fallback marker");
                            if(++draws%10==0) Call("ResetFormatDecks",new HashSet<string>());
                        }
                        Debug.Log($"PASS reserve {chapter} {tier} {stage[0].name} {count} fresh questions");
                    }
                    Check((int)Call("CombatCountAt",tier)==0,"no recycling at exhaustion");
                    if(chapter==BoardChapter.Jacob && File.Exists(historyPath))Check(draws>=(tier==QuestionDifficulty.Hard?130:60),"Insufficient Jacob save reserve: "+tier+" "+draws);
                }
            }
            finally { mode.SetValue(null,previousMode); UnityEngine.Object.DestroyImmediate(go); }
            Run();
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
                Check(QuestionHistory.Seen(History(), q), "Active attempt tracks presented question");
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
                Check(QuestionHistory.Seen(History(), q) && QuestionHistory.Seen(History(), n), "Active Noah attempt tracks both boards");
                Call("EndFailedBoardAttempt");
                Check(!QuestionHistory.Seen(History(), n) && QuestionHistory.Seen(History(), q), "Final defeat releases only Noah immediately");
                Call("EndFailedBoardAttempt"); // A second UI refresh must not clear anything else.
                reset = store.List(out _).Single(); Load(reset);
                Check(QuestionHistory.Seen(History(), q) && !QuestionHistory.Seen(History(), n), "Next-board restart retains previous board only");
                Check(reset.questionHistory.Single().board == "Genesis", "Only current-board ledger rows deleted");
                var interrupted = new CampaignCheckpoint { chapter = "Noah", questionHistory = new[] {
                    QuestionHistoryRecord.Presented(BoardChapter.Genesis, q),
                    QuestionHistoryRecord.Presented(BoardChapter.Noah, n)
                } };
                Check(interrupted.ResetAttemptQuestions() && interrupted.questionHistory.Single().questionId == q.Id,
                    "Interrupted attempt only clears Noah");
                Check(!interrupted.ResetAttemptQuestions(), "Repeat load is idempotent");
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
