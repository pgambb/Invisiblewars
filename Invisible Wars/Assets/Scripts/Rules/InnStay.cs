using System;

namespace InvisibleWars
{
    public sealed class InnStay
    {
        public const int QuestionCount = 4;

        private readonly int missingHealth, missingFaith, healthCap, faithCap;
        private int Recovery(int cap) => (cap * CorrectAnswers + QuestionCount / 2) / QuestionCount;
        public int FaithRecovered => Math.Min(missingFaith, Recovery(faithCap));

        // Map inns only. Scrolls and the between-board church retain their own rules.
        public InnStay(int health, int maxHealth, int faith, int maxFaith) : this(health, maxHealth)
        {
            healthCap = maxHealth;
            faithCap = Math.Max(0, maxFaith);
            missingFaith = Math.Max(0, faithCap - faith);
        }
        public int Answered { get; private set; }
        public int CorrectAnswers { get; private set; }
        public bool IsComplete => Answered == QuestionCount;
        public int Healing => Math.Min(healthCap > 0 ? Recovery(healthCap) : CorrectAnswers, missingHealth);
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
