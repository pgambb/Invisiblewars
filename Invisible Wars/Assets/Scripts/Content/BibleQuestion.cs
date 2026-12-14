using System;
using System.Collections.Generic;
using UnityEngine;

namespace InvisibleWars
{
    public enum QuestionDifficulty { Easy, Medium, Hard, VeryHard }
    public enum QuestionFormat { MultipleChoice, TrueFalse, CompleteVerse }
    public enum QuestionReview { Draft, Reviewed }

    [Serializable]
    public struct AnswerChoice
    {
        [SerializeField] private string id;
        [SerializeField] private string text;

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
        public QuestionFormat Format => format;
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
