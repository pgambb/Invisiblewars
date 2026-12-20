using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace InvisibleWars
{
    [Serializable]
    internal sealed class QuestionHistoryRecord
    {
        public string board;
        public string questionId;
        public string contentKey;
        public long shownUtcTicks;

        internal static QuestionHistoryRecord Presented(BoardChapter board, BibleQuestion question) => new()
        {
            board = board.ToString(), questionId = question.Id,
            contentKey = QuestionHistory.Key(question), shownUtcTicks = DateTime.UtcNow.Ticks
        };
    }

    internal static class LegacyDefeatHistory
    {
        // Before the defeat hook, a chapter checkpoint could carry several attempts.
        // Require a fatal answer from this exact save, hero and board plus a matching
        // presented card. Do not infer a restart from level, score or a normal load.
        internal static int Recover(CampaignCheckpoint save, string directory)
        {
            if (save.defeatHistoryTracked || save.prayer?.used == true ||
                save.questionHistory == null || save.questionHistory.Length == 0 ||
                !Directory.Exists(directory)) return 0;
            var presented = save.questionHistory.Where(r => r.board == save.chapter && r.shownUtcTicks > 0)
                .ToLookup(r => r.questionId);
            if (presented.Count == 0) return 0;
            long cutoff = 0;
            try
            {
                foreach (string path in Directory.EnumerateFiles(directory, "CampaignCombat-*.tsv"))
                foreach (var line in File.ReadLines(path))
                {
                    if (!line.Contains(" | Defeat | ") || !line.Contains(save.id)) continue;
                    var fields = line.Split('\t');
                    if (fields.Length != 18 || fields[1] != "answer" || fields[2] != save.id ||
                        fields[3] != save.occupation || fields[8] != "0" || fields[14] != save.chapter ||
                        !DateTimeOffset.TryParseExact(fields[0], "O", System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out var stamp)) continue;
                    var parts = fields[17].Split(new[] {" | "}, StringSplitOptions.None);
                    long ticks = stamp.UtcDateTime.Ticks;
                    if (parts.Length < 8 || !parts.Contains("Defeat") || ticks <= cutoff ||
                        !parts.Skip(3).Take(2).Any(id => presented[id].Any(r => r.shownUtcTicks <= ticks &&
                                ticks - r.shownUtcTicks < TimeSpan.TicksPerHour))) continue;
                    cutoff = ticks;
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning("Skipped legacy question history recovery. " + ex.Message);
                return 0;
            }
            if (cutoff == 0) return 0;
            int count = save.questionHistory.Length;
            save.questionHistory = save.questionHistory.Where(r => r.board != save.chapter ||
                r.shownUtcTicks <= 0 || r.shownUtcTicks > cutoff).ToArray();
            save.defeatHistoryTracked = true;
            return count - save.questionHistory.Length;
        }
    }

    public sealed partial class BoardPrototypeController
    {
        private List<QuestionHistoryRecord> questionHistory = new();

        private void RestoreQuestionHistory()
        {
            questionHistory = new List<QuestionHistoryRecord>(chapterEntry?.QuestionHistory ?? Array.Empty<QuestionHistoryRecord>());
            foreach (var row in questionHistory)
            {
                usedQuestions.Add(row.questionId);
                usedQuestions.Add(row.contentKey);
            }
            // Upgrade old ID-only checkpoints against ALL banks before any pool filters its cards.
            QuestionHistory.Upgrade(usedQuestions, Resources.LoadAll<BibleQuestionBank>(string.Empty)
                .SelectMany(bank => bank.GetReviewedQuestions()));
        }

        private void RecordPresentedQuestion(BibleQuestion question)
        {
            if (constructFighting) return;
            QuestionHistory.Record(usedQuestions, question);
            if (questionHistory.Any(row => row.questionId == question.Id || row.contentKey == QuestionHistory.Key(question)))
            {
                LogTriviaCoverage("repeat-detected", question, "Previously presented in this campaign attempt");
                Debug.LogError("Previously presented question reached the screen: " + question.Id);
                return;
            }
            questionHistory.Add(QuestionHistoryRecord.Presented(chapter, question));
            if (chapterEntry != null) chapterEntry.QuestionHistory = questionHistory.ToArray();
            PersistQuestionHistory(questionHistory.ToArray());
        }

        private bool PersistQuestionHistory(QuestionHistoryRecord[] records)
        {
            if (constructFighting || string.IsNullOrEmpty(saveId)) return true;
            try
            {
                SaveStore.UpdateQuestionHistory(saveId, chapter, occupation, records);
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                Debug.LogError("Could not save question history: " + ex.Message);
                LogTriviaCoverage("history-save-failed", null, ex.Message);
                if (message != null) message.text = "Could not save question history. Check disk space and save-folder access.";
                return false;
            }
        }

        // Call only after survival items and resurrection have been ruled out.
        private void EndFailedBoardAttempt()
        {
            if (constructFighting || !questionHistory.Any(row => row.board == chapter.ToString())) return;
            if (TryRestartQuestionHistory())
                LogGenesis("board-defeat", "Released this board's questions for the next attempt");
        }

        // Explicit resets and terminal defeats share the same board-scoped cleanup.
        private bool TryRestartQuestionHistory()
        {
            if (constructFighting) return true;
            var retained = questionHistory.Where(row => row.board != chapter.ToString()).ToArray();
            if (!PersistQuestionHistory(retained)) return false;
            questionHistory = retained.ToList();
            usedQuestions.Clear();
            if (chapterEntry?.UsedQuestions != null) usedQuestions.UnionWith(chapterEntry.UsedQuestions);
            foreach (var row in retained)
            {
                usedQuestions.Add(row.questionId);
                usedQuestions.Add(row.contentKey);
            }
            if (chapterEntry != null) chapterEntry.QuestionHistory = retained;
            LogTriviaCoverage("board-restart", null, "Cleared this board's question history; retained earlier boards");
            triviaRun = Guid.NewGuid().ToString("N");
            return true;
        }
    }
}
