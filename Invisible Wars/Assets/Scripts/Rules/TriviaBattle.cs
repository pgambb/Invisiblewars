using System;

namespace InvisibleWars
{
    public enum BattleTurn { AttackQuestion, ChooseAction, ChooseDefense, Victory, Defeat }

    public sealed class TriviaBattle
    {
        public const int WarriorStartingHealth = 12;
        public const int BossStartingHealth = 24;

        private readonly int level;
        private FearSpecial special;
        private readonly System.Collections.Generic.Queue<FearSpecial> remainingSpecials;
        private int localFear;
        private bool armed;
        private int guard;
        private int action;
        private bool stoneReady;
        private bool defensePinned;
        private bool hedgeReady;
        private bool lampReady;
        private bool cloakReady;
        private bool encounterAbilityUsed;
        private int heroLevel = 1;
        private int immediateFaithSpent;

        public HeroOccupation Occupation { get; }
        public int HeroMaxHealth => HeroOccupations.MaxHealth(Occupation, heroLevel);
        public int MaxFaith => HeroOccupations.MaxFaith(Occupation, heroLevel);
        internal int WeaponUpgrade { get; set; }
        internal int ArmorUpgrade { get; set; }
        public int LastWeaponBonus { get; private set; }
        public int LastArmorBlocked { get; private set; }
        public FearSpecial LastSpecialAvoided { get; private set; }
        public int TemporaryHealth { get; private set; }
        public int LastTemporaryHealthSpent { get; private set; }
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
        public bool HalvesChoices => Occupation == HeroOccupation.BibleScholar && action == 3;
        public bool ExpandsChoices => QuestionEffect == FearSpecial.FalseTestimony;
        public bool ScramblesAnswers => QuestionEffect is FearSpecial.FalseCounsel or FearSpecial.VeilOfDoubt or FearSpecial.Confusion;
        public int TimerPenalty => (QuestionEffect switch
        {
            FearSpecial.PinningShot or FearSpecial.Intimidation or FearSpecial.Ambush or FearSpecial.CutTheSeconds => 2,
            FearSpecial.DreadCry or FearSpecial.CinderHaste or FearSpecial.Urgency => 3,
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

        public void PromoteHero(int level)
        {
            if (level <= heroLevel)
                return;
            int oldMax = HeroMaxHealth;
            heroLevel = level;
            WarriorHealth += HeroMaxHealth - oldMax;
        }

        internal void SetHeroLevel(int level) => heroLevel = level;

        public bool CanUseMasterAbility(BoardRun run) =>
            run.HeroLevel >= 3 && Faith >= HeroOccupations.MasterAbilityCost &&
            Turn is (BattleTurn.ChooseAction or BattleTurn.AttackQuestion) && (Occupation switch
            {
                HeroOccupation.FutureWarrior => !run.BoardAbilityUsed && WarriorHealth < HeroMaxHealth,
                HeroOccupation.Archaeologist => !run.BoardAbilityUsed,
                _ => !encounterAbilityUsed
            });

        public bool TryUseMasterAbility(BoardRun run)
        {
            if (!CanUseMasterAbility(run))
                return false;
            Faith -= HeroOccupations.MasterAbilityCost;
            if (Occupation != HeroOccupation.BibleScholar)
                immediateFaithSpent = HeroOccupations.MasterAbilityCost;
            switch (Occupation)
            {
                case HeroOccupation.FutureWarrior:
                    run.TryUseBoardAbility();
                    WarriorHealth = Math.Min(HeroMaxHealth, WarriorHealth + 4);
                    break;
                case HeroOccupation.Archaeologist:
                    run.TryUseBoardAbility();
                    break;
                case HeroOccupation.Minister:
                    encounterAbilityUsed = true;
                    TemporaryHealth = 4;
                    break;
                case HeroOccupation.BibleScholar:
                    encounterAbilityUsed = true;
                    action = 3;
                    CommittedFaith = HeroOccupations.MasterAbilityCost;
                    break;
            }
            Turn = BattleTurn.AttackQuestion;
            return true;
        }

        public int HitFaith(QuestionDifficulty difficulty) =>
            Math.Max(0, FaithReward(difficulty) -
                (QuestionEffect is FearSpecial.CounterfeitReward or FearSpecial.VeilOfDoubt ? 1 : 0));

        private bool BypassesGuard => Occupation == HeroOccupation.Archaeologist && action == 2;
        private int RawDamage(QuestionDifficulty difficulty) => QuestionDamage(difficulty) + (stoneReady ? 2 : 0) +
            (Occupation == HeroOccupation.FutureWarrior ? CommittedFaith : action == 2 ? 2 : 0);

        public int HitDamage(QuestionDifficulty difficulty) =>
            Math.Max(0, RawDamage(difficulty) - (BypassesGuard ? 0 : guard));

        public int IncomingRisk(QuestionDifficulty difficulty, BoardRun run = null) => Math.Max(0, QuestionDamage(difficulty) +
            (Poisoned ? 1 : 0) + (armed ? FearDamage(QuestionDamage(difficulty), run) : 0) - (hedgeReady ? 1 : 0) - TemporaryHealth);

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

        public int ActivationChance(BoardRun run)
        {
            int totalFaith = CommittedFaith + immediateFaithSpent;
            return Math.Min(85, run.FearBonus + (run.Chapter == BoardChapter.Abraham ? 10 : 0) + (IsBoss
                ? 30 + 5 * totalFaith + (EnemyMaxHealth - EnemyHealth) * 35 / Math.Max(1, EnemyMaxHealth)
                : 10 + 3 * (level - 1) + (5 + 3 * (level - 1)) * totalFaith));
        }

        public bool TryReadyFear(BoardRun run, int roll)
        {
            if (Turn != BattleTurn.AttackQuestion || armed || special == FearSpecial.None
                || (Occupation == HeroOccupation.BibleScholar && action == 2)
                || roll < 0 || roll >= ActivationChance(run))
                return false;
            int available = localFear + run.Fear;
            int options = remainingSpecials.Count + 1;
            for (int i = 0; i < options && FearSpecials.Cost(special) > available; i++)
                AdvanceSpecial(reschedule: true);
            if (FearSpecials.Cost(special) > available)
                return false;
            armed = true;
            return true;
        }

        public static int UpgradeChance(int level, int currentFaith) => Math.Min(100, 5 * level + 3 * currentFaith);

        public bool TryResolveQuestion(bool correct, QuestionDifficulty difficulty, BoardRun run = null, int upgradeRoll = 100)
        {
            if (Turn != BattleTurn.AttackQuestion)
                return false;

            LastGuardBlocked = LastIncomingDamage = LastTemporaryHealthSpent = 0;
            LastSpecialUsed = LastSpecialAvoided = FearSpecial.None;
            LastWeaponBonus = LastArmorBlocked = 0;
            bool upgradeTriggered = upgradeRoll >= 0 && upgradeRoll < UpgradeChance(heroLevel, Faith);
            if (correct)
            {
                if (armed)
                {
                    LastSpecialAvoided = special;
                    AdvanceSpecial(reschedule: true);
                }
                Faith = Math.Min(MaxFaith, Faith + HitFaith(difficulty));
                LastWeaponBonus = upgradeTriggered ? WeaponUpgrade : 0;
                int hit = RawDamage(difficulty) + LastWeaponBonus;
                LastGuardBlocked = BypassesGuard ? 0 : Math.Min(guard, hit);
                EnemyHealth = Math.Max(0, EnemyHealth - (hit - LastGuardBlocked));
                guard = 0;
                if (Occupation == HeroOccupation.Minister && action == 1)
                    WarriorHealth = Math.Min(HeroMaxHealth, WarriorHealth + 2);
                QuestionEffect = FearSpecial.None;
                if (EnemyHealth == 0)
                {
                    armed = false;
                    TemporaryHealth = 0;
                }
            }
            else
            {
                defensePinned = QuestionEffect == FearSpecial.ShieldPin && Occupation == HeroOccupation.FutureWarrior;
                QuestionEffect = FearSpecial.None;
                int baseDamage = QuestionDamage(difficulty);
                int damage = baseDamage + (Poisoned ? 1 : 0) + ReleaseFear(run, baseDamage);
                LastArmorBlocked = upgradeTriggered ? Math.Min(damage, ArmorUpgrade) : 0;
                damage -= LastArmorBlocked;
                if (hedgeReady)
                {
                    damage = Math.Max(0, damage - 1);
                    hedgeReady = false;
                }
                LastIncomingDamage = damage;
                LastTemporaryHealthSpent = Math.Min(damage, TemporaryHealth);
                TemporaryHealth -= LastTemporaryHealthSpent;
                damage -= LastTemporaryHealthSpent;
                defensePinned |= LastSpecialUsed == FearSpecial.SplinteringBlow && Occupation == HeroOccupation.FutureWarrior;
                if (damage > 0 && !defensePinned && CanProtect(damage))
                    PendingDamage = damage;
                else
                    WarriorHealth = Math.Max(0, WarriorHealth - damage);
            }

            action = CommittedFaith = immediateFaithSpent = 0;
            stoneReady = false;
            lampReady = false;
            Turn = NextTurn();
            return true;
        }

        private int ReleaseFear(BoardRun run, int baseDamage)
        {
            if (!armed)
                return 0;
            if (run == null || (cloakReady && special is (FearSpecial.VenomArrow or FearSpecial.DirtyTricks or
                FearSpecial.LoadedChoice or FearSpecial.WordsOfDoubt)))
            {
                if (run != null)
                    cloakReady = false;
                AdvanceSpecial(reschedule: true);
                return 0;
            }

            int cost = FearSpecials.Cost(special);
            int local = Math.Min(cost, localFear);
            if (!run.TrySpendFear(cost - local, cost))
            {
                AdvanceSpecial(reschedule: true);
                return 0;
            }
            localFear -= local;
            LastSpecialUsed = special;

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
                case FearSpecial.AccusingVoice:
                case FearSpecial.BorrowedFace: break;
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
            AdvanceSpecial(reschedule: false);
            return damage;
        }

        private void AdvanceSpecial(bool reschedule)
        {
            armed = false;
            if (reschedule)
                remainingSpecials.Enqueue(special);
            special = remainingSpecials.Count > 0 ? remainingSpecials.Dequeue() : FearSpecial.None;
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
            FearSpecial.AccusingVoice => 3,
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
                Treasure.MannaJar => Faith < MaxFaith,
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
                    Faith = Math.Min(MaxFaith, Faith + 2);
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
