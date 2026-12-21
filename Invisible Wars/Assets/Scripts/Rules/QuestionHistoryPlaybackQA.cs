#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace InvisibleWars
{
    [InitializeOnLoad]
    public static class QuestionHistoryPlaybackQA
    {
        private const string Session = "IWQuestionPlayback";
        private const BindingFlags F = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        private static double started;
        private static int step;
        private static int pendingController;
        private static CampaignCheckpoint pendingSave;
        private static string firstId, noahId, wildernessId;
        static QuestionHistoryPlaybackQA()
        {
            string folder = SessionState.GetString(Session, "");
            if (folder.Length > 0)
            {
                BoardPrototypeController.QuestionHistoryTestDirectory = folder;
                Directory.CreateDirectory(folder);
                typeof(BoardPrototypeController).GetField("triviaCoverageFile", BindingFlags.Static | BindingFlags.NonPublic)
                    .SetValue(null, Path.Combine(folder, "coverage.tsv"));
            }
            EditorApplication.update += Tick;
        }
        public static void Run()
        {
            string folder = Path.Combine(Path.GetTempPath(), "IW-QuestionPlayback-QA", Guid.NewGuid().ToString("N"));
            SessionState.SetString(Session, folder);
            // This project disables domain reload, so initialize here as well as in the reload hook.
            BoardPrototypeController.QuestionHistoryTestDirectory = folder;
            Directory.CreateDirectory(folder);
            typeof(BoardPrototypeController).GetField("triviaCoverageFile", BindingFlags.Static | BindingFlags.NonPublic)
                .SetValue(null, Path.Combine(folder, "coverage.tsv"));
            EditorSceneManager.OpenScene("Assets/Scenes/GeneratedBoardPrototype.unity");
            EditorApplication.EnterPlaymode();
        }
        private static void Check(bool condition, string message) { if (!condition) throw new Exception(message); }
        private static void Tick()
        {
            string folder = SessionState.GetString(Session, "");
            if (folder.Length == 0 || !EditorApplication.isPlaying) return;
            try
            {
                if (started == 0) started = EditorApplication.timeSinceStartup;
                if (EditorApplication.timeSinceStartup - started > 180) throw new Exception("Question playback timeout at " + step);
                var c = UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
                if (!c || c.GetInstanceID() == pendingController) return;
                pendingController = 0;
                var t = c.GetType();
                object Get(string name) => t.GetField(name, F).GetValue(c);
                void Set(string name, object value) => t.GetField(name, F).SetValue(c, value);
                object Call(string name, params object[] args) => t.GetMethod(name, F).Invoke(c, args);
                if (Get("run") == null || Get("boardActors") == null || (bool)Get("moving")) return;
                var store = new CampaignSaveStore(folder);
                var used = (HashSet<string>)Get("usedQuestions");
                BibleQuestion Draw()
                {
                    var pool = (StoryQuestionPool)Get("storyPool");
                    return pool.Draw(QuestionDifficulty.Easy, QuestionFormat.MultipleChoice);
                }
                void Load(CampaignCheckpoint checkpoint)
                {
                    // Later boards expose Load through the title scene, as the player does.
                    if (Get("loadMenu") == null)
                    {
                        pendingSave = checkpoint; pendingController = c.GetInstanceID();
                        SceneManager.LoadScene("GeneratedBoardPrototype");
                        return;
                    }
                    Set("savedCampaigns", new List<CampaignCheckpoint> { checkpoint });
                    Set("selectedSave", 0); ((GameObject)Get("loadMenu")).SetActive(true);
                    pendingController = c.GetInstanceID();
                    Call("LoadSelectedSave");
                }
                if (pendingSave != null)
                {
                    var checkpoint = pendingSave; pendingSave = null; Load(checkpoint); return;
                }
                switch (step)
                {
                    case 0:
                        Set("saveId", Guid.NewGuid().ToString("N")); Set("saveName", "Playback QA");
                        Set("occupation", HeroOccupation.Minister); Set("warriorHealth", HeroOccupations.MaxHealth(HeroOccupation.Minister, 1));
                        Call("WriteBoardCheckpoint", false);
                        var first = Draw(); Check(first != null, "Genesis question available"); firstId = first.Id;
                        Call("OpenQuestion", first);
                        var saved = store.List(out var skipped).Single();
                        Check(!skipped && saved.questionHistory.Any(r => r.questionId == firstId), "Actual question display persisted");
                        step = 1; Load(saved); break;
                    case 1:
                        Check(!used.Contains(firstId) && store.List(out _).Single().questionHistory.Length == 0, "Interrupted Genesis cleared on load");
                        Call("OpenQuestion", Resources.Load<BibleQuestionBank>(BibleQuestionBank.PrototypeResourceName).GetReviewedQuestions().First(x => x.Id == firstId));
                        Set("trivia", null);
                        Call("ConfirmBoardReset");
                        used = (HashSet<string>)Get("usedQuestions");
                        Check(!used.Contains(firstId) && store.List(out _).Single().questionHistory.Length == 0, "Actual explicit Genesis restart clears history");
                        var q = Resources.Load<BibleQuestionBank>(BibleQuestionBank.PrototypeResourceName).GetReviewedQuestions().First(x => x.Id == firstId);
                        Call("OpenQuestion", q); Set("trivia", null);
                        step = 2; pendingController = c.GetInstanceID(); Call("EnterNextChapter", (object)null); break;
                    case 2:
                        Check(SceneManager.GetActiveScene().name == "NoahValley" && used.Contains(firstId), "Actual chapter transition protects Genesis history");
                        var noah = Draw(); Check(noah != null && noah.Id != firstId, "Noah draws unseen question"); noahId = noah.Id;
                        Call("OpenQuestion", noah);
                        step = 3; Load(store.List(out _).Single()); break;
                    case 3:
                        Check(used.Contains(firstId) && !used.Contains(noahId) && store.List(out _).Single().questionHistory.Single().questionId == firstId,
                            "Noah reload clears only Noah on disk and in memory");
                        Call("ConfirmBoardReset"); used = (HashSet<string>)Get("usedQuestions");
                        Check(used.Contains(firstId) && !used.Contains(noahId), "Actual Noah restart keeps Genesis history");
                        // Enter the special Wilderness reset path using an isolated checkpoint.
                        var wilderness = store.List(out _).Single(); wilderness.chapter = "Wilderness"; store.Write(wilderness);
                        step = 4; Load(wilderness); break;
                    case 4:
                        Check(SceneManager.GetActiveScene().name == "WildernessPursuit", "Wilderness checkpoint loaded");
                        var w = Draw(); Check(w != null, "Wilderness question available"); wildernessId = w.Id;
                        Call("OpenQuestion", w); Set("trivia", null);
                        step = 5; pendingController = c.GetInstanceID(); Call("ConfirmBoardReset"); break;
                    case 5:
                        Check(used.Contains(firstId) && !used.Contains(wildernessId), "Wilderness scene-reload restart clears only current board");
                        var final = store.List(out _).Single();
                        Check(final.questionHistory.Any(r => r.questionId == firstId) && !final.questionHistory.Any(r => r.board == "Wilderness"), "Wilderness reset persisted to disk");
                        store.Delete(final.id); Check(store.List(out _).Count == 0, "Playback save and tracker deleted");
                        Debug.Log("PASS QUESTION PLAYBACK: actual display, load/Awake, explicit Genesis/Noah resets, chapter transition, Wilderness scene reset, deletion. Isolated saves/logs: " + folder);
                        Finish(0); break;
                }
            }
            catch (Exception ex) { Debug.LogException(ex); Finish(1); }
        }
        private static void Finish(int code)
        {
            SessionState.EraseString(Session);
            BoardPrototypeController.QuestionHistoryTestDirectory = null;
            EditorApplication.Exit(code);
        }
    }
}
#endif
