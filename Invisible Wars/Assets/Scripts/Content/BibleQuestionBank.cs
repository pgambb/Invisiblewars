using System;
using System.Linq;
using UnityEngine;

namespace InvisibleWars
{
    [CreateAssetMenu(menuName = "Invisible Wars/Question Bank")]
    public sealed class BibleQuestionBank : ScriptableObject
    {
        public const string PrototypeResourceName = "Genesis Prototype Questions";

        [SerializeField] private BibleQuestion[] questions = Array.Empty<BibleQuestion>();

        public BibleQuestion[] GetReviewedQuestions()
        {
            return questions
                .Where(question => question != null && question.Review == QuestionReview.Reviewed
                    && !string.IsNullOrWhiteSpace(question.Id))
                .GroupBy(question => question.Id, StringComparer.Ordinal)
                .Select(versions => versions.First())
                .ToArray();
        }
    }
}
