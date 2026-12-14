using UnityEngine;

namespace InvisibleWars
{
    internal readonly struct AttackFrameTiming
    {
        private readonly int[] durations;
        public readonly float Impact;
        public readonly float Release;
        public readonly float Duration;

        public AttackFrameTiming(int impactMs, int releaseMs, params int[] durations)
        {
            this.durations = durations;
            Impact = impactMs / 1000f;
            Release = releaseMs / 1000f;
            int total = 0;
            foreach (int value in durations)
                total += value;
            Duration = total / 1000f;
        }

        public int Frame(float elapsed)
        {
            float milliseconds = elapsed * 1000f;
            for (int frame = 0; frame < durations.Length - 1; frame++)
            {
                milliseconds -= durations[frame];
                if (milliseconds < 0f)
                    return frame;
            }
            return durations.Length - 1;
        }

        private static readonly AttackFrameTiming Warrior = new(215, 0, 55, 105, 55, 28, 52, 65);
        private static readonly AttackFrameTiming Scholar = new(160, 0, 55, 105, 40, 90);
        private static readonly AttackFrameTiming Whip = new(115, 0, 40, 75, 32, 75);
        private static readonly AttackFrameTiming Minister = new(1145, 1015, 90,110,120,110,115,115,115,110,130,160,110,110,110,90);
        private static readonly AttackFrameTiming Bowman = new(275, 167, 62, 105, 35, 105, 46, 60);
        private static readonly AttackFrameTiming FastEnemy = new(154, 0, 42, 70, 42, 26, 42, 58);
        private static readonly AttackFrameTiming HeavyEnemy = new(257, 0, 62, 95, 100, 33, 68, 82);
        private static readonly AttackFrameTiming Caster = new(218, 0, 60, 90, 68, 36, 58, 68);
        private static readonly AttackFrameTiming Angel = new(277, 0, 72, 93, 112, 36, 72, 100);
        private static readonly AttackFrameTiming Cinder = new(295, 0, 70, 100, 125, 38, 74, 96);
        private static readonly AttackFrameTiming Witness = new(241, 0, 57, 88, 96, 33, 66, 83);

        public static AttackFrameTiming ForHero(HeroOccupation occupation) => occupation switch
        {
            HeroOccupation.BibleScholar or HeroOccupation.ProdigalSon => Scholar,
            HeroOccupation.Archaeologist => Whip,
            HeroOccupation.Minister => Minister,
            _ => Warrior
        };

        public static AttackFrameTiming ForEnemy(BasicEnemy? enemy, BoardChapter chapter) => enemy switch
        {
            BasicEnemy.Bowman => Bowman,
            BasicEnemy.Hewer or BasicEnemy.ScaffoldWrecker or BasicEnemy.RavineAmbusher or BasicEnemy.Warrior => HeavyEnemy,
            BasicEnemy.FalseProphet or BasicEnemy.FalseGuide or BasicEnemy.Overseer or
                BasicEnemy.PitchBearer or BasicEnemy.Firebrand => Caster,
            null when chapter == BoardChapter.Noah => Cinder,
            null when chapter == BoardChapter.Abraham => Witness,
            null when chapter == BoardChapter.Jacob => Cinder,
            null => Angel,
            _ => FastEnemy
        };
    }
}
