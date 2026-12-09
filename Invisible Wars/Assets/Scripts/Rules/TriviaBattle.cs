using System;

namespace InvisibleWars
{
    public enum BattleTurn { AttackQuestion, ChooseAction, ChooseDefense, Victory, Defeat }

    public sealed class TriviaBattle
    {
        public const int WarriorStartingHealth = 12;
        public const int BossStartingHealth = 24;
        public const int FaithLimit = 8;

        private readonly int level;
        private FearSpecial special;
        private readonly System.Collections.Generic.Queue<FearSpecial> remainingSpecials;
        private int localFear;
        private bool armed;
        private bool spent;
        private int guard;
        private int action;
        private bool stoneReady;
        private bool defensePinned;
        private bool hedgeReady;
        private bool lampReady;
        private bool cloakReady;

        public HeroOccupation Occupation { get; }
        public int HeroMaxHealth => HeroOccupations.MaxHealth(Occupation);
        public int WarriorHealth { get; private set; }
        public int EnemyHealth { get; private set; }
        public int EnemyMaxHealth { get; }
        public int Faith { get; private set; }
        public int CommittedFaith { get; private set; }
        public int PendingDamage { get; private set; }
        public int LastIncomingDamage { get; private set; }
        public int LastGuardBlocked { get; private set; }
        public int LastDefenseBlocked { get; private set; }
        public bool Poisoned { get; private set; }
        public bool IsBoss { get; }
        public bool IsFinished => Turn is BattleTurn.Victory or BattleTurn.Defeat;
        public BattleTurn Turn { get; private set; }
        public FearSpecial ArmedSpecial => armed ? special : FearSpecial.None;
        public FearSpecial LastSpecialUsed { get; private set; }
        public FearSpecial QuestionEffect { get; private set; }
        public bool CanDefend => Turn == BattleTurn.ChooseDefense && !defensePinned && CanProtect(PendingDamage);
        public bool NarrowsChoices => Occupation == HeroOccupation.BibleScholar && action == 1;
        public bool ScramblesAnswers => QuestionEffect is FearSpecial.FalseCounsel or FearSpecial.VeilOfDoubt;
        public int TimerPenalty => (QuestionEffect switch
        {
            FearSpecial.PinningShot or FearSpecial.Intimidation or FearSpecial.Ambush or FearSpecial.CutTheSeconds => 2,
            FearSpecial.DreadCry or FearSpecial.CinderHaste => 3,
            _ => 0
        }) - (lampReady ? 3 : 0);
        public bool HedgeReady => hedgeReady;
        public bool CloakReady => cloakReady;

        public TriviaBattle(bool isBoss, int enemyHealth, int warriorHealth, int faith,
            HeroOccupation occupation = HeroOccupation.FutureWarrior, int level = 1, FearSpecial special = FearSpecial.None,
            params FearSpecial[] followingSpecials)
        {
            IsBoss = isBoss;
            Occupation = occupation;
            this.level = level;
            this.special = isBoss && special == FearSpecial.None ? FearSpecial.DarkGuard : special;
            remainingSpecials = new System.Collections.Generic.Queue<FearSpecial>(followingSpecials);
            localFear = isBoss ? 1 : level - 1;
            EnemyHealth = EnemyMaxHealth = enemyHealth;
            WarriorHealth = warriorHealth;
            Faith = faith;
            Turn = NextTurn();
        }

        public static int QuestionDamage(QuestionDifficulty difficulty) => (int)difficulty + 1;

        public static int FaithReward(QuestionDifficulty difficulty) => (int)difficulty;

        public int HitFaith(QuestionDifficulty difficulty) =>
            Math.Max(0, FaithReward(difficulty) -
                (QuestionEffect is FearSpecial.CounterfeitReward or FearSpecial.VeilOfDoubt ? 1 : 0));

        private bool BypassesGuard => Occupation == HeroOccupation.Archaeologist && action == 2;
        private int RawDamage(QuestionDifficulty difficulty) => QuestionDamage(difficulty) + (stoneReady ? 2 : 0) +
            (Occupation == HeroOccupation.FutureWarrior ? CommittedFaith : action == 2 ? 2 : 0);

        public int HitDamage(QuestionDifficulty difficulty) =>
            Math.Max(0, RawDamage(difficulty) - (BypassesGuard ? 0 : guard));

        public int IncomingRisk(QuestionDifficulty difficulty, BoardRun run = null) => QuestionDamage(difficulty) +
            (Poisoned ? 1 : 0) + (armed ? FearDamage(QuestionDamage(difficulty), run) : 0) - (hedgeReady ? 1 : 0);

        public bool LocksTier(QuestionDifficulty difficulty, QuestionDifficulty highest) => QuestionEffect switch
        {
            FearSpecial.DirtyTricks => difficulty == QuestionDifficulty.Easy,
            FearSpecial.WordsOfDoubt => difficulty <= QuestionDifficulty.Medium,
            FearSpecial.LoadedChoice => difficulty == highest,
            _ => false
        };

        public QuestionDifficulty PickDifficulty(QuestionDifficulty selected, Func<QuestionDifficulty, bool> available, int roll)
        {
            int tier = (int)selected;
            if (Occupation == HeroOccupation.Archaeologist && action == 1 && tier > 0 &&
                available((QuestionDifficulty)(tier - 1)))
                tier--;

            if (QuestionEffect != FearSpecial.FerociousTaunt)
                return (QuestionDifficulty)tier;
            if (tier + 2 <= (int)QuestionDifficulty.VeryHard && roll < 25 && available((QuestionDifficulty)(tier + 2)))
                return (QuestionDifficulty)(tier + 2);
            if (tier + 1 <= (int)QuestionDifficulty.VeryHard && available((QuestionDifficulty)(tier + 1)))
                return (QuestionDifficulty)(tier + 1);
            return (QuestionDifficulty)tier;
        }

        public int ActivationChance(BoardRun run) => Math.Min(85, run.FearBonus + (IsBoss
            ? 30 + 5 * CommittedFaith + (EnemyMaxHealth - EnemyHealth) * 35 / Math.Max(1, EnemyMaxHealth)
            : 10 + 3 * (level - 1) + (5 + 3 * (level - 1)) * CommittedFaith));

        public bool TryReadyFear(BoardRun run, int roll)
        {
            if (Turn != BattleTurn.AttackQuestion || armed || spent || special == FearSpecial.None
                || (Occupation == HeroOccupation.BibleScholar && action == 2)
                || FearSpecials.Cost(special) > localFear + run.Fear || roll < 0 || roll >= ActivationChance(run))
                return false;
            armed = true;
            return true;
        }

        public bool TryResolveQuestion(bool correct, QuestionDifficulty difficulty, BoardRun run = null)
        {
            if (Turn != BattleTurn.AttackQuestion)
                return false;

            LastGuardBlocked = LastIncomingDamage = 0;
            LastSpecialUsed = FearSpecial.None;
            if (correct)
            {
                Faith = Math.Min(FaithLimit, Faith + HitFaith(difficulty));
                LastGuardBlocked = BypassesGuard ? 0 : Math.Min(guard, RawDamage(difficulty));
                EnemyHealth = Math.Max(0, EnemyHealth - HitDamage(difficulty));
                guard = 0;
                if (Occupation == HeroOccupation.Minister && action == 1)
                    WarriorHealth = Math.Min(HeroMaxHealth, WarriorHealth + 2);
                QuestionEffect = FearSpecial.None;
                if (EnemyHealth == 0)
                    armed = false;
            }
            else
            {
                defensePinned = QuestionEffect == FearSpecial.ShieldPin && Occupation == HeroOccupation.FutureWarrior;
                QuestionEffect = FearSpecial.None;
                int baseDamage = QuestionDamage(difficulty);
                int damage = baseDamage + (Poisoned ? 1 : 0) + ReleaseFear(run, baseDamage);
                if (hedgeReady)
                {
                    damage = Math.Max(0, damage - 1);
                    hedgeReady = false;
                }
                LastIncomingDamage = damage;
                defensePinned |= LastSpecialUsed == FearSpecial.SplinteringBlow && Occupation == HeroOccupation.FutureWarrior;
                if (damage > 0 && !defensePinned && CanProtect(damage))
                    PendingDamage = damage;
                else
                    WarriorHealth = Math.Max(0, WarriorHealth - damage);
            }

            action = CommittedFaith = 0;
            stoneReady = false;
            lampReady = false;
            Turn = NextTurn();
            return true;
        }

        private int ReleaseFear(BoardRun run, int baseDamage)
        {
            if (!armed || run == null)
                return 0;

            int cost = FearSpecials.Cost(special);
            int local = Math.Min(cost, localFear);
            if (!run.TrySpendFear(cost - local, cost))
                return 0;
            localFear -= local;
            armed = false;
            spent = true;
            LastSpecialUsed = special;
            if (cloakReady && special is (FearSpecial.VenomArrow or FearSpecial.DirtyTricks or
                FearSpecial.LoadedChoice or FearSpecial.WordsOfDoubt))
            {
                cloakReady = false;
                return 0;
            }

            switch (special)
            {
                case FearSpecial.RangingShot:
                case FearSpecial.CounterStrike:
                case FearSpecial.CheapShot:
                case FearSpecial.CriticalShot:
                case FearSpecial.FallenBlade:
                case FearSpecial.SplinteringBlow:
                case FearSpecial.FallingDebris:
                case FearSpecial.FirebrandCharge:
                case FearSpecial.CinderWave: break;
                case FearSpecial.ShieldParry:
                case FearSpecial.DarkGuard: guard = 1; break;
                case FearSpecial.FalseTruce: guard = 2; break;
                case FearSpecial.VenomArrow: Poisoned = true; break;
                case FearSpecial.Shakedown: Faith = Math.Max(0, Faith - 1); break;
                case FearSpecial.PitchMark: run.PitchMarked = true; break;
                case FearSpecial.RallySaboteurs: run.RallySaboteurs(); break;
                default: QuestionEffect = special; break;
            }
            int damage = FearDamage(baseDamage, run);
            if (IsFire(special))
                run.PitchMarked = false;
            if (remainingSpecials.Count > 0)
            {
                special = remainingSpecials.Dequeue();
                spent = false;
            }
            return damage;
        }

        private static bool IsFire(FearSpecial move) => move is FearSpecial.FirebrandCharge or FearSpecial.CinderWave;

        private int FearDamage(int baseDamage, BoardRun run) => (special switch
        {
            FearSpecial.RangingShot or FearSpecial.CounterStrike or FearSpecial.Ambush => 1,
            FearSpecial.CheapShot => CommittedFaith > 0 ? 2 : 1,
            FearSpecial.CriticalShot => Math.Min(2, baseDamage),
            FearSpecial.FallenBlade or FearSpecial.FallingDebris or FearSpecial.FirebrandCharge => 2,
            FearSpecial.SplinteringBlow => 1,
            FearSpecial.CinderWave => 3,
            _ => 0
        }) + (run?.PitchMarked == true && IsFire(special) ? 1 : 0);

        private bool CanProtect(int damage) => Faith >= HeroOccupations.Defense(Occupation).Cost &&
            (Occupation != HeroOccupation.Minister || damage >= WarriorHealth);

        public bool TryResolveDefense(bool useShield, int roll)
        {
            if (Turn != BattleTurn.ChooseDefense || (useShield && (!CanDefend || roll < 0 || roll >= 100)))
                return false;

            int damage = PendingDamage;
            if (useShield)
            {
                Faith -= HeroOccupations.Defense(Occupation).Cost;
                damage = Occupation switch
                {
                    HeroOccupation.FutureWarrior when roll < HeroOccupations.WarriorBlockChance => Math.Max(0, damage - 2),
                    HeroOccupation.FutureWarrior => damage,
                    HeroOccupation.Archaeologist => Math.Max(0, damage - 2),
                    HeroOccupation.Minister => WarriorHealth - 1,
                    _ => Math.Max(0, damage - 1)
                };
            }

            LastDefenseBlocked = PendingDamage - damage;
            WarriorHealth = Math.Max(0, WarriorHealth - damage);
            PendingDamage = 0;
            Turn = NextTurn();
            return true;
        }

        public bool CanAffordAction(int slot) => slot > 0 && slot <= HeroOccupations.ActionCount(Occupation)
            && Faith >= HeroOccupations.Action(Occupation, slot).Cost;

        public bool TryCommitFaith(int slot)
        {
            if (Turn != BattleTurn.ChooseAction || (slot != 0 && !CanAffordAction(slot)))
                return false;

            action = slot;
            CommittedFaith = slot == 0 ? 0 : HeroOccupations.Action(Occupation, slot).Cost;
            Faith -= CommittedFaith;
            Turn = BattleTurn.AttackQuestion;
            return true;
        }

        public bool CanUseTreasure(Treasure item) => (Turn is BattleTurn.ChooseAction or BattleTurn.AttackQuestion) &&
            (item switch
            {
                Treasure.BronzeSerpent => Poisoned,
                Treasure.JordanStone => QuestionEffect is FearSpecial.DirtyTricks or FearSpecial.WordsOfDoubt or FearSpecial.LoadedChoice,
                Treasure.OilAndWine => WarriorHealth < HeroMaxHealth,
                Treasure.MannaJar => Faith < FaithLimit,
                Treasure.SmoothStone => !stoneReady,
                Treasure.HedgeOfProtection => !hedgeReady,
                Treasure.LampOil => !lampReady,
                Treasure.TravelersCloak => !cloakReady,
                _ => false
            });

        public bool TryUseTreasure(Treasure item)
        {
            if (!CanUseTreasure(item))
                return false;
            switch (item)
            {
                case Treasure.BronzeSerpent: Poisoned = false; break;
                case Treasure.JordanStone: QuestionEffect = FearSpecial.None; break;
                case Treasure.OilAndWine: WarriorHealth = Math.Min(HeroMaxHealth, WarriorHealth + 3); break;
                case Treasure.MannaJar:
                    Faith = Math.Min(FaithLimit, Faith + 2);
                    if (CommittedFaith == 0)
                        Turn = NextTurn();
                    break;
                case Treasure.SmoothStone: stoneReady = true; break;
                case Treasure.HedgeOfProtection: hedgeReady = true; break;
                case Treasure.LampOil: lampReady = true; break;
                case Treasure.TravelersCloak: cloakReady = true; break;
            }
            return true;
        }

        private BattleTurn NextTurn() => EnemyHealth == 0 ? BattleTurn.Victory
            : WarriorHealth == 0 ? BattleTurn.Defeat
            : PendingDamage > 0 ? BattleTurn.ChooseDefense
            : CanAffordAction(1) || CanAffordAction(2) ? BattleTurn.ChooseAction : BattleTurn.AttackQuestion;
    }
}
