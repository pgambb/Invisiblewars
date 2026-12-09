using System;

namespace InvisibleWars
{
    public sealed class InnStay
    {
        public const int QuestionCount = 4;

        private readonly int missingHealth;
        public int Answered { get; private set; }
        public int CorrectAnswers { get; private set; }
        public bool IsComplete => Answered == QuestionCount;
        public int Healing => Math.Min(CorrectAnswers, missingHealth);
        public bool CanStay => IsComplete && CorrectAnswers > 0;

        public InnStay(int health, int maxHealth)
        {
            missingHealth = Math.Max(0, maxHealth - health);
        }

        public bool TryRecordAnswer(bool correct)
        {
            if (IsComplete)
                return false;

            Answered++;
            if (correct)
                CorrectAnswers++;
            return true;
        }
    }
}
