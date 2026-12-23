using System;
using System.Collections.Generic;
using UnityEngine;

namespace InvisibleWars
{
    public enum QuestionDifficulty { Easy, Medium, Hard, VeryHard }
    public enum QuestionFormat { MultipleChoice, TrueFalse, CompleteVerse, BookOrder }
    public enum QuestionReview { Draft, Reviewed }

    [Serializable]
    public struct AnswerChoice
    {
        [SerializeField] private string id;
        [SerializeField] private string text;

        internal AnswerChoice(string key, string label) { id = key; text = label; }
        public string Id => id;
        public string Text => text;
    }

    [CreateAssetMenu(menuName = "Invisible Wars/Bible Question")]
    public sealed class BibleQuestion : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField, TextArea] private string prompt;
        [SerializeField] private QuestionDifficulty difficulty;
        [SerializeField] private AnswerChoice[] choices = Array.Empty<AnswerChoice>();
        [SerializeField] private string correctAnswerId;
        [SerializeField] private string scriptureReference;
        [SerializeField] private string translation;
        [SerializeField, TextArea] private string explanation;
        [SerializeField] private QuestionReview review;

        public string Id => id;
        [SerializeField] private QuestionFormat format;
        [SerializeField] private string[] wordOrder = Array.Empty<string>();
        internal static BibleQuestion ConstructOutcome(QuestionDifficulty tier)
        {
            var q = CreateInstance<BibleQuestion>();
            q.difficulty = tier;
            q.review = QuestionReview.Reviewed;
            q.format = QuestionFormat.TrueFalse;
            q.prompt = "Choose the outcome of this turn.";
            q.correctAnswerId = "true";
            q.choices = new[] { new AnswerChoice("true", "Simulate correct"), new AnswerChoice("false", "Simulate incorrect") };
            q.scriptureReference = "The Construct";
            q.translation = "Simulation";
            q.explanation = "The selected outcome was applied to this mock battle.";
            return q;
        }
        public QuestionFormat Format => format;
        public bool IsOrdered => format is QuestionFormat.CompleteVerse or QuestionFormat.BookOrder;
        public IReadOnlyList<string> WordOrder => wordOrder;
        public string Prompt => prompt;
        public QuestionDifficulty Difficulty => difficulty;
        public IReadOnlyList<AnswerChoice> Choices => choices;
        public string CorrectAnswerId => correctAnswerId;
        public string ScriptureReference => scriptureReference;
        public string Translation => translation;
        public string Explanation => explanation;
        public QuestionReview Review => review;
    }
}

namespace InvisibleWars
{
    internal static class BibleBookOrder
    {
        internal const string Reference = "KJV book order";
        internal static readonly string[] Books = new[] { "Genesis", "Exodus", "Leviticus", "Numbers", "Deuteronomy", "Joshua", "Judges", "Ruth", "1 Samuel", "2 Samuel", "1 Kings", "2 Kings", "1 Chronicles", "2 Chronicles", "Ezra", "Nehemiah", "Esther", "Job", "Psalms", "Proverbs", "Ecclesiastes", "Song of Solomon", "Isaiah", "Jeremiah", "Lamentations", "Ezekiel", "Daniel", "Hosea", "Joel", "Amos", "Obadiah", "Jonah", "Micah", "Nahum", "Habakkuk", "Zephaniah", "Haggai", "Zechariah", "Malachi", "Matthew", "Mark", "Luke", "John", "Acts", "Romans", "1 Corinthians", "2 Corinthians", "Galatians", "Ephesians", "Philippians", "Colossians", "1 Thessalonians", "2 Thessalonians", "1 Timothy", "2 Timothy", "Titus", "Philemon", "Hebrews", "James", "1 Peter", "2 Peter", "1 John", "2 John", "3 John", "Jude", "Revelation" };
        internal static bool Valid(BibleQuestion q)
        {
            if(q.ScriptureReference!=Reference || q.Translation!="KJV")return false;
            int previous=-1;
            foreach(string id in q.WordOrder){
                int index=-1;
                foreach(var choice in q.Choices)if(choice.Id==id)index=Array.IndexOf(Books,choice.Text);
                if(index<=previous)return false;
                previous=index;
            }
            return previous>=0;
        }
    }
}
