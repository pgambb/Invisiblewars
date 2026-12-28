using System;

namespace InvisibleWars
{
    public enum BattleTurn { AttackQuestion, ChooseAction, ChooseDefense, Victory, Defeat }

    public sealed partial class TriviaBattle
    {
        public const int WarriorStartingHealth = 12;
        public const int BossStartingHealth = 24;

        private readonly int level;
        private FearSpecial special;
        private readonly System.Collections.Generic.Queue<FearSpecial> remainingSpecials;
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
        private int constructFearBalance;
        private int localFear
        {
            get => UnlimitedEnemyFear ? Math.Max(32, fearCapacity) : constructFearBalance;
            set { if (!UnlimitedEnemyFear) constructFearBalance = value; }
        }
#else
        private int localFear;
#endif
        internal enum FearRank { Minion, Lieutenant, SubBoss, ChapterBoss }
        private FearRank? fearRank;
        private int fearCapacity, fearQuestions, nextDirectQuestion;
        internal int ChargingQuestions { get; private set; }
        internal int LastChargeBlock { get; private set; }
        internal bool NeedsEarlyFear => fearRank.HasValue;
        private int idleFearRolls;
        private readonly System.Collections.Generic.Dictionary<FearSpecial, int> lastReadiedAt = new();
        internal void ConfigureFearRank(FearRank rank, FearSpecial signature = FearSpecial.None, bool charges = false)
        {
            fearRank = rank;
            int band = FearAbilityRank - 1;
            fearCapacity = rank switch { FearRank.ChapterBoss => 16+4*band, FearRank.SubBoss => 10+3*band,
                FearRank.Lieutenant => 6+2*band, _ => 3+band };
            localFear = rank == FearRank.Minion ? 2 : fearCapacity;
            if (signature != FearSpecial.None)
            {
                remainingSpecials.Enqueue(special);
                special = signature;
            }
            if (charges) remainingSpecials.Enqueue(FearSpecial.GatherDread);
        }

        private void RecoverEnemyFear()
        {
            if (Tabletop || !fearRank.HasValue || EnemyHealth <= 0) return;
            fearQuestions++;
            int interval = fearRank switch { FearRank.ChapterBoss => 1, FearRank.SubBoss => 2, FearRank.Lieutenant => 3, _ => 0 };
            if (Journey != JourneyQuiz.None || IsAngelTrial) return;
            int gain = interval > 0 && fearQuestions % interval == 0 ? 1 : 0;
            if (ChargingQuestions > 0) { ChargingQuestions--; gain += 2; }
            localFear = Math.Min(fearCapacity, localFear + gain);
        }
        internal int PersonalFear => localFear;
        internal int BossFearCapacity => fearCapacity;
        internal int BossLevel => level;
        internal float FearIntensity => (float)localFear / Math.Max(1, fearCapacity);
        private bool TableMinion => Tabletop && fearRank == FearRank.Minion;
        internal int AvailableFear(BoardRun run) => Tabletop ? localFear : localFear + run.Fear;
        private bool armed;
        private int action;
        private int committedHealing;
        internal bool PrayerReady=>committedHealing>0;
        internal int PrayerPreview(int tier)=>Math.Min(HeroMaxHealth-WarriorHealth,HeroOccupations.HealingPrayerRecovery(heroLevel,HeroMaxHealth,tier));
        private int committedDamageBonus;
        private int fieldcraftRank;
        private int fieldRound, brokenFieldRound=-10;
        internal int FieldHealth {get;private set;}
        internal int FieldWait=>Math.Max(0,brokenFieldRound+3-RoundNumber);
        internal bool OfferPlate=>FieldcraftActive && heroLevel>=4 && RoundNumber>fieldRound;
        internal static int DecoyLoss(int damage,bool plate)=>damage<=0?0:Math.Max(1,damage-(plate?1:0));
        private QuestionDifficulty incomingDifficulty;
        private bool interventionUsed;
        private bool stoneReady;
        private bool defensePinned;
        private bool hedgeReady;
        private bool lampReady;
        private bool bookmarkReady, binaryQuestion;
        internal int PaidTwistedFear { get; private set; }
        internal bool BookmarkReady => bookmarkReady && Inventory?.Count(Treasure.ScribesBookmark) > 0;
        internal void ApplyBookmark()
        {
            if (bookmarkReady) Inventory?.TryConsume(Treasure.ScribesBookmark);
            bookmarkReady = false;
        }

        internal bool TryReadyTwist(BoardRun run)
        {
            if (CurseTurns > 0 || WallFollowUpReady || IsPickpocket || !HasFearMove(FearSpecial.TwistedWords)) return false;
            if (Turn != BattleTurn.AttackQuestion || Journey != JourneyQuiz.None || IsAngelTrial ||
                armed || ChargingQuestions > 0 || faithGiftActive && !IsBoss || QuestionEffect != FearSpecial.None || EnemyStunTurns > 0 ||
                blockedMove == FearSpecial.TwistedWords || RebukeHeld || AvailableFear(run) < GiftFearCost(FearSpecial.TwistedWords)) return false;
            sharedCounter = FearSpecial.TwistedWords;
            armed = true;
            return true;
        }

        internal bool ApplyTwistedQuestion()
        {
            if (QuestionEffect != FearSpecial.TwistedWords) return false;
            QuestionEffect = FearSpecial.None;
            binaryQuestion = true;
            if (Occupation == HeroOccupation.BibleScholar && action == 4) encounterAbilityUsed = false;
            return true;
        }
        public const int CloakFaithCost = 4;
        public string LastCloakStatus { get; private set; }
        private bool encounterAbilityUsed;
        private int heroLevel = 1;
        private int immediateFaithSpent;
        private int faithBlessing;
        private bool hipInjury;
        public bool IsAngelTrial { get; private set; }
        public int TrialCorrect { get; private set; }
        public int TrialBonusHealth { get; private set; }

        internal void ConfigureHero(int level, int blessing, bool injured, int startingTemporaryHealth)
        {
            SetHeroLevel(level);
            faithBlessing = blessing;
            hipInjury = injured;
            TemporaryHealth = startingTemporaryHealth;
            Turn = NextTurn();
        }

        internal void BeginAngelTrial()
        {
            IsAngelTrial = true;
            Turn = NextTurn();
        }

        public HeroOccupation Occupation { get; }
        public int HeroMaxHealth => HeroOccupations.MaxHealth(Occupation, heroLevel) - (hipInjury ? 2 : 0);
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
        public int MaxFaith => UnlimitedFaith ? Math.Max(32, NormalFaithCapacity) : NormalFaithCapacity;
#else
        public int MaxFaith => NormalFaithCapacity;
#endif
        internal int WindReservation;
        private int NormalFaithCapacity => Math.Max(Occupation == HeroOccupation.ProdigalSon ? faithBalance : 0, HeroOccupations.MaxFaith(Occupation, heroLevel) + faithBlessing - (Believing ? 8 : 0) - MapFaithReservation - WindReservation
            - (scanActive && !ScholarScan ? ScanRequirement : 0) - (DoubleStrikeActive ? HeroOccupations.DoubleStrikeCost : 0)
            - (InterventionActive ? HeroOccupations.InterventionCost : 0)
            - (fieldcraftRank > 0 ? HeroOccupations.FieldcraftCost : 0)
            - (fieldcraftRank == 2 ? HeroOccupations.FieldcraftUpgradeCost : 0) - (miracleActive ? 12 : 0));
        public bool DoubleStrikeActive { get; private set; }
        public bool InterventionActive { get; private set; }
        public bool InterventionUsed => interventionUsed;
        public bool FieldcraftActive => fieldcraftRank > 0;
        public bool FieldcraftImproved => fieldcraftRank == 2;
        public CombatTechnique CommittedTechnique => HeroOccupations.ActionTechnique(Occupation, action);
        public CombatTechnique LastAttackTechnique { get; private set; }
        public CombatTechnique LastPassiveTechnique { get; private set; }
        public int LastAttackMultiplier { get; private set; } = 1;
        public int LastPassiveBlocked { get; private set; }
        public int CurrentShieldChance => HeroOccupations.ShieldChance(incomingDifficulty) == 100 ? 100 : HeroChance("Shield", HeroOccupations.ShieldChance(incomingDifficulty));
        public int ShieldReduction(int damage) => heroLevel >= 3 ? damage - damage / 3 : Math.Max(1, damage / 2);
        internal int WeaponUpgrade { get; set; }
        internal Func<int, ChestResistance, int> AbsorbArmor;
        internal int ArmorUpgrade { get; set; }
        public int LastWeaponBonus { get; private set; }
        public int LastArmorBlocked { get; private set; }
        public FearSpecial LastSpecialAvoided { get; private set; }
        public int TemporaryHealth { get; private set; }
        public int LastTemporaryHealthSpent { get; private set; }
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
        private int warriorHealthBalance;
        public int WarriorHealth
        {
            get => UnlimitedHeroHp ? HeroMaxHealth : warriorHealthBalance;
            private set { if (!UnlimitedHeroHp) warriorHealthBalance = value; }
        }
#else
        public int WarriorHealth { get; private set; }
#endif
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
        private int enemyHealthBalance;
        public int EnemyHealth
        {
            get => UnlimitedEnemyHp ? EnemyMaxHealth : enemyHealthBalance;
            private set { if (!UnlimitedEnemyHp) enemyHealthBalance = FocusDamage(enemyHealthBalance, value); }
        }
#else
        private int hpBalance;
        public int EnemyHealth { get => hpBalance; private set => hpBalance = FocusDamage(hpBalance, value); }
#endif
        public int EnemyMaxHealth { get; }
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
        private int faithBalance;
        public int Faith
        {
            get => UnlimitedFaith ? Math.Max(0, MaxFaith) : faithBalance;
            private set { if (!UnlimitedFaith) faithBalance = value; }
        }
#else
        private int faithBalance;
        public int Faith { get => faithBalance; private set => faithBalance = value; }
#endif
        public int CommittedFaith { get; private set; }
        public int PendingDamage { get; private set; }
        public int LastIncomingDamage { get; private set; }
        internal int LastHeroHitDamage { get; private set; }
        internal int LastEnemyHitDamage { get; private set; }
        internal int CommittedActionSlot => action;
        public int LastGuardBlocked { get; private set; }
        public int LastDefenseBlocked { get; private set; }
        private bool incomingIncludesPoison;
        public bool LastPoisonHurt { get; private set; }
        public bool Poisoned { get; private set; }
        private int poulticeRemaining, poulticeTicks;
        internal int MapFaithReservation { get; set; }
        internal int LastPoulticeHealing { get; private set; }
        internal void EnterPoisoned(bool poisoned) => Poisoned = poisoned;

        private void ResolvePoultice()
        {
            LastPoulticeHealing = 0;
            if (poulticeRemaining == 0 || WarriorHealth == 0)
                return;
            int heal = EnemyHealth == 0 ? poulticeRemaining : (poulticeRemaining + poulticeTicks - 1) / poulticeTicks;
            poulticeTicks--;
            poulticeRemaining -= heal;
            LastPoulticeHealing = Math.Min(HeroMaxHealth - WarriorHealth, heal);
            WarriorHealth += LastPoulticeHealing;
        }
        internal enum JourneyQuiz { None, Shore, Crossing, Volley }
        internal JourneyQuiz Journey { get; private set; }
        internal void UseJourneyRules(JourneyQuiz kind)
        {
            Journey = kind;
            Turn = NextTurn();
        }
        internal void ResumeCrossingStop(int health, int faith)
        {
            WarriorHealth = Math.Min(HeroMaxHealth, health);
            Faith = Math.Min(MaxFaith, faith);
            Turn = NextTurn();
        }

        public bool IsBoss { get; }
        public bool IsFinished => Turn is BattleTurn.Victory or BattleTurn.Defeat;
        public BattleTurn Turn { get; private set; }
        public FearSpecial ArmedSpecial => armed ? sharedCounter != FearSpecial.None ? sharedCounter : special : FearSpecial.None;
        public int LastFearCost { get; private set; }
        public FearSpecial LastSpecialUsed { get; private set; }
        public FearSpecial QuestionEffect { get; private set; }
        public bool CanDefend => Turn == BattleTurn.ChooseDefense && !defensePinned && CanProtect(PendingDamage);
        public int WrongChoicesToRemove => (Insight==1?1:0) +
            (BookmarkReady ? 1 : 0) + (GiftRemovesChoice ? 1 : 0) + (Elior?.Counsel==true?1:0);
        public bool NarrowsChoices => WrongChoicesToRemove > 0;
        public bool HalvesChoices => Insight==2 || GiftHalvesChoices;
        public bool ExpandsChoices => QuestionEffect == FearSpecial.FalseTestimony;
        public bool ScramblesAnswers => (EnemyAction && Frogs != null && Frogs[2].Charged) || QuestionEffect is FearSpecial.FalseCounsel or FearSpecial.VeilOfDoubt or FearSpecial.Confusion;
        public int TimerPenalty => (QuestionEffect switch
        {
            FearSpecial.PinningShot or FearSpecial.Intimidation or FearSpecial.Ambush or FearSpecial.CutTheSeconds => 2,
            FearSpecial.DreadCry or FearSpecial.CinderHaste or FearSpecial.Urgency => 3,
            _ => 0
        }) + braceDelay - (lampReady ? 3 : 0);
        internal bool TimeTreasureReady => lampReady || girdleReady;
        internal bool TryUseLiveTimeTreasure(Treasure item, TreasureInventory inventory, BoardRun run)
        {
            if (Turn != BattleTurn.AttackQuestion || item is not (Treasure.LampOil or Treasure.ElijahGirdle) ||
                !inventory.TryUse(item, this, run)) return false;
            Turn = BattleTurn.AttackQuestion;
            return true;
        }

        public bool HedgeReady => hedgeReady;


        public TriviaBattle(bool isBoss, int enemyHealth, int warriorHealth, int faith,
            HeroOccupation occupation = HeroOccupation.FutureWarrior, int level = 1, FearSpecial special = FearSpecial.None,
            params FearSpecial[] followingSpecials)
        {
            IsBoss = isBoss;
            Occupation = occupation;
            this.level = level;
            this.special = isBoss && special == FearSpecial.None ? FearSpecial.DarkGuard : special;
            remainingSpecials = new System.Collections.Generic.Queue<FearSpecial>(followingSpecials);
            localFear = special==FearSpecial.PincerStrike ? 6 : isBoss ? (level >= 5 ? level : 1) : level - 1;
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
            int oldMax = HeroMaxHealth, oldFaithMax = MaxFaith;
            heroLevel = level;
            WarriorHealth += HeroMaxHealth - oldMax;
            Faith += Math.Max(0, MaxFaith - oldFaithMax);
            Elior?.SetLevel(level);
        }

        internal void SetHeroLevel(int level) => heroLevel = level;

        public bool CanUseMasterAbility(BoardRun run) =>
            Occupation is not (HeroOccupation.ProdigalSon or HeroOccupation.BibleScholar) && run.HeroLevel >= 3 && Faith >= HeroOccupations.MasterAbilityCost &&
            !IsFaithAbilityLocked(HeroOccupations.MasterAbility(Occupation).Name) &&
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
            PayFaith(HeroOccupations.MasterAbilityCost);
            if (Occupation != HeroOccupation.BibleScholar)
                immediateFaithSpent += HeroOccupations.MasterAbilityCost;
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
                    TemporaryHealth += 4;
                    break;
                case HeroOccupation.BibleScholar:
                    encounterAbilityUsed = true;
                    action = 4;
                    CommittedFaith = HeroOccupations.MasterAbilityCost;
                    break;
            }
            Turn = BattleTurn.AttackQuestion;
            return true;
        }

        private bool CanManageSustainedAbilities => Turn is BattleTurn.ChooseAction or BattleTurn.AttackQuestion;

        public bool CanActivateSustained(CombatTechnique technique)
        {
            if (!CanManageSustainedAbilities || CommittedFaith != 0)
                return false;

            bool unlocked = technique switch
            {
                CombatTechnique.DoubleStrike => Occupation == HeroOccupation.FutureWarrior && heroLevel >= 2 && heroLevel < 6 && !DoubleStrikeActive,
                CombatTechnique.Fieldcraft => Occupation == HeroOccupation.Archaeologist && !FieldcraftActive && (formationActive || FieldWait==0),
                CombatTechnique.ImprovedFieldcraft => Occupation == HeroOccupation.Archaeologist && heroLevel >= 4 &&
                    FieldcraftActive && !FieldcraftImproved && (formationActive || OfferPlate),
                CombatTechnique.DivineIntervention => Occupation == HeroOccupation.Minister && !InterventionActive && !interventionUsed,
                _ => false
            };
            return unlocked && !IsFaithAbilityLocked(HeroOccupations.SustainedAbility(technique).Name) &&
                Faith >= HeroOccupations.SustainedAbility(technique).Cost;
        }

        public bool TryActivateSustained(CombatTechnique technique)
        {
            if (!CanActivateSustained(technique))
                return false;
            int cost = HeroOccupations.SustainedAbility(technique).Cost;
            Faith -= cost;
            immediateFaithSpent += cost;
            switch (technique)
            {
                case CombatTechnique.DoubleStrike: DoubleStrikeActive = true; break;
                case CombatTechnique.DivineIntervention: InterventionActive = true; break;
                case CombatTechnique.Fieldcraft: fieldcraftRank = 1; fieldRound=RoundNumber; FieldHealth=6; break;
                case CombatTechnique.ImprovedFieldcraft: fieldcraftRank = 2; break;
            }
            Turn = NextTurn();
            return true;
        }

        public bool TryDeactivateFieldcraft()
        {
            if (!CanManageSustainedAbilities || !FieldcraftActive)
                return false;
            fieldcraftRank = 0;
            if (CommittedFaith == 0)
                Turn = NextTurn();
            return true;
        }

        public int HitFaith(QuestionDifficulty difficulty) =>
            josephWard ? 0 : Math.Max(0, FaithReward(difficulty) -
                (QuestionEffect is FearSpecial.CounterfeitReward or FearSpecial.VeilOfDoubt ? 1 : 0));

        private bool BypassesGuard => Occupation == HeroOccupation.Archaeologist && action == 2;
        internal static int TrainingAt(int level) => level >= 13 ? 2 : level >= 9 ? 1 : 0;
        private int AttackTrainingBonus => Journey != JourneyQuiz.None || IsAngelTrial ? 0 : TrainingAt(heroLevel);

        private int RawDamage(QuestionDifficulty difficulty) =>
            QuestionDamage(difficulty) + (stoneReady ? 2 : 0) + committedDamageBonus + FirstStrikeBonus;

        private bool SpiritResists => GroveSpirit && !BlessedAttacks && Occupation != HeroOccupation.Minister &&
            CommittedTechnique != CombatTechnique.SwordOfTruth && !(Occupation == HeroOccupation.BibleScholar && scanActive) && !FieldcraftActive;

        internal bool ReachAttack => Occupation == HeroOccupation.Archaeologist;
        internal bool RebukeHeld { get; private set; }
        internal bool RebukeAttempted { get; private set; }
        internal bool LastRebukeHeld { get; private set; }
        internal bool CanReactWithRebuke => Occupation == HeroOccupation.BibleScholar &&
            Turn == BattleTurn.AttackQuestion && ArmedSpecial != FearSpecial.None &&
            !Defending && !RebukeAttempted && CanAffordAction(2);

        internal bool TryReactWithRebuke()
        {
            if (!CanReactWithRebuke) return false;
            int cost = HeroOccupations.Action(Occupation, 2, heroLevel).Cost;
            PayFaith(cost);
            immediateFaithSpent += cost;
            RollRebuke();
            return true;
        }

        private bool RebukeSucceeds() => (RandomIndex?.Invoke(100) ?? new Random().Next(100)) < RebukeChance;

        private void RollRebuke()
        {
            RebukeAttempted = true;
            committedDamageBonus += HeroOccupations.ActionDamageBonus(Occupation, 2, heroLevel);
            if (Tabletop)
            {
                // The paid staff bonus belongs to the attack. Only an announced Fear move rolls resistance.
                bool interruptible = FearSpecials.CanInterrupt(ArmedSpecial);
                RebukeHeld = !interruptible || RebukeSucceeds();
                if (interruptible && RebukeHeld) ClearUnresolvedSpecial();
                return;
            }
            RebukeHeld = RebukeSucceeds();
            if (!RebukeHeld) return;
            ClearUnresolvedSpecial();
        }

        [Serializable]
        public sealed class SkillResistance
        {
            public string skill;
            public int points;
        }

        internal SkillResistance[] SkillResistances { get; set; }
        private int MatchupLevel => IsBoss && enemyChapter.HasValue ? IntendedHeroLevel : level;

        internal static int SkillOdds(int basis, int mastery, int opponentGap, int growth, int cap, int resistance = 0)
        {
            int trained = basis + Math.Max(0, mastery) * growth;
            int opposed = trained + 3 * opponentGap;
            return Math.Max(0, Math.Clamp(opposed, 5, cap) - Math.Clamp(resistance, 0, 100));
        }

        internal int EnemyChance(int basis, int cap = 95, int growth = 2) =>
            SkillOdds(basis, level - 1, MatchupLevel - heroLevel, growth, cap);

        internal int HeroChance(string skill, int basis, int growth = 2, int learned = 1, int cap = 95) =>
            SkillOdds(basis, heroLevel - learned, heroLevel - MatchupLevel, growth, cap, ResistanceTo(skill));

        private int ResistanceTo(string skill)
        {
            int resistance = 0;
            if (SkillResistances != null)
                foreach (var entry in SkillResistances)
                    if (entry != null && string.Equals(entry.skill, skill, StringComparison.OrdinalIgnoreCase))
                        resistance = Math.Max(resistance, entry.points);
            if (HardenedResolve && string.Equals(skill, "ScripturalRebuke", StringComparison.OrdinalIgnoreCase))
                resistance = Math.Max(resistance, 8);
            return Math.Clamp(resistance, 0, 100);
        }

        internal bool HardenedResolve { get; private set; }
        internal int RebukeChance
        {
            get
            {
                var rank = fearRank ?? (IsBoss ? FearRank.ChapterBoss : FearRank.Minion);
                double mastery = 60 + 2.5 * (Math.Clamp(heroLevel, 1, 15) - 1);
                int opposition = Math.Max(0, level - 1) + 5 * (int)rank + ResistanceTo("ScripturalRebuke");
                return Math.Clamp((int)Math.Round(mastery - opposition, MidpointRounding.AwayFromZero), 0, 95);
            }
        }
        internal bool RangedAttack => Occupation is HeroOccupation.Minister or HeroOccupation.Psalmist ||
            CommittedTechnique == CombatTechnique.CallFireDown;
        internal Treasure? ReadiedThrow => committedAdvanced == AdvancedSkill.ImprovisedWeapon ? committedItem : null;
        internal bool Defending { get; private set; }
        private int defenseFaithBudget;
        internal int LastDefenseFaithSpent { get; private set; }
        internal int LastDefenseFaithEarned { get; private set; }
        internal bool LastScanDodge { get; private set; }
        internal string DefenseName => Occupation switch
        {
            HeroOccupation.Archaeologist => "Take Cover",
            HeroOccupation.Minister => "Shield of Faith",
            HeroOccupation.BibleScholar => "Dodge",
            HeroOccupation.ProdigalSon => "Shield Bearer",
            _ => "Defend"
        };
        private int DefenseBudget(int faith) => Occupation switch
        {
            HeroOccupation.Minister => Math.Min(3, (faith + 3) / 4),
            HeroOccupation.BibleScholar => Math.Min(2, faith),
            _ => 0
        };
        private int DefenseBase(int tier) => Occupation switch
        {
            HeroOccupation.Minister => (tier + 1) / 2,
            HeroOccupation.BibleScholar => (tier + 1) / 2 + (scanActive ? 2 : 0),
            HeroOccupation.ProdigalSon => 1 + tier / 2,
            HeroOccupation.Archaeologist => FieldcraftImproved ? 3 : 2,
            _ => tier
        };
        internal string DefensePreview(QuestionDifficulty tier)
        {
            if (FearSpecials.IsDirect(ArmedSpecial) && tier >= FearCounterTier) return "Avoid entire strike";
            int amount = DefenseBase(QuestionDamage(tier));
            int budget = Defending ? Math.Min(Faith, defenseFaithBudget) : DefenseBudget(Faith);
            if (FearSpecials.IsDirect(ArmedSpecial)) return $"Extra 2 block + {DefenseName}";
            if (Occupation == HeroOccupation.Archaeologist) return $"65% to block {amount}";
            return budget > 0 ? $"Block {amount} + up to {budget} Faith" : $"Block {amount} HP";
        }
        internal bool LastDefended { get; private set; }
        internal bool LastFireQuenched { get; private set; }
        public int TruceRetaliationChance => EnemyChance(20, 75, 4);
        private bool RollEnemyCritical() => RandomIndex?.Invoke(100) < GuardCriticalChance;
        internal bool LastGuardCritical { get; private set; }
        internal int GuardCriticalChance => EnemyChance(IsBoss ? 15 : 10);
        internal int LastDefendBlock { get; private set; }
        internal bool CanDefendQuestion => !IsAngelTrial && Journey == JourneyQuiz.None &&
            (Occupation != HeroOccupation.Minister || Faith >= 1 || FearSpecials.IsDirect(ArmedSpecial)) &&
            Turn is (BattleTurn.ChooseAction or BattleTurn.AttackQuestion) && action == 0 &&
            committedAdvanced == AdvancedSkill.None && !aidCalled && !Defending;
        internal bool TryDefendQuestion()
        {
            if (!CanDefendQuestion) return false;
            defenseFaithBudget = DefenseBudget(Faith);
            Defending = true;
            Turn = BattleTurn.AttackQuestion;
            return true;
        }

        public bool ThrowDefeatedEnemy { get; private set; }
        public int LastThrowDamage { get; private set; }

        public int HitDamage(QuestionDifficulty difficulty)
        {
            if(CommittedTechnique==CombatTechnique.WhiteSerpent)return SnakePreview((int)difficulty+1).Direct;
            if(CommittedTechnique==CombatTechnique.CallFireDown)return FirePreview((int)difficulty+1);
            int hit = Math.Max(ArmedSpecial==FearSpecial.CoveringGuard ? 1 : 0,
                RawDamage(difficulty) +
                AttackTrainingBonus + (BlessedAttacks ? 1 : 0) - (BypassesGuard || piercingSpear || CanInterruptArmedSpecial(difficulty) ? 0 : FearSpecials.GuardAmount(ArmedSpecial)));
            int combined = (SpiritResists ? (hit + 1) / 2 : hit) + (committedAdvanced == AdvancedSkill.ImprovisedWeapon ? 3 : 0);
            return ChargingQuestions > 0 && !BypassesGuard && !piercingSpear ? Math.Max(0,combined-2) : combined;
        }

        public int IncomingRisk(QuestionDifficulty difficulty, BoardRun run = null)
        {
            if (ArmedSpecial == FearSpecial.Renewal)
                return 0;
            int strike = FearSpecials.StrikeAmount(ArmedSpecial);
            if (FearSpecials.IsDirect(ArmedSpecial)) strike = Math.Max(strike,QuestionDamage(difficulty));
            return Math.Max(0, (strike > 0 ? strike + (ArmedSpecial==FearSpecial.PincerStrike ? QuestionDamage(difficulty) : 0) + PitchBonus(ArmedSpecial, run) : QuestionDamage(difficulty)) +
                PoisonDamage + DrivingRisk - (hedgeReady ? 1 : 0) - TemporaryHealth);
        }

        public bool LocksTier(QuestionDifficulty difficulty, QuestionDifficulty highest) =>
            PilfererPressureActive && PilfererEffect==FearSpecial.WordsOfDoubt && difficulty<=QuestionDifficulty.Medium || (QuestionEffect switch
        {
            FearSpecial.DirtyTricks => difficulty == QuestionDifficulty.Easy,
            FearSpecial.WordsOfDoubt or FearSpecial.Pressure => difficulty <= QuestionDifficulty.Medium,
            FearSpecial.LoadedChoice => difficulty == highest,
            _ => false
        });

        public QuestionDifficulty PickDifficulty(QuestionDifficulty selected, Func<QuestionDifficulty, bool> available, int roll)
        {
            int tier = (int)selected;
            if (!IsAngelTrial && (Occupation == HeroOccupation.Archaeologist && action == 1 || interpretation == 4) && tier > 0 &&
                CanChooseAdvancedTier((QuestionDifficulty)(tier - 1)) && available((QuestionDifficulty)(tier - 1)))
                tier--;

            if (QuestionEffect != FearSpecial.FerociousTaunt)
                return (QuestionDifficulty)tier;
            if (tier + 2 <= (int)QuestionDifficulty.VeryHard && roll < EnemyChance(25) && available((QuestionDifficulty)(tier + 2)))
                return (QuestionDifficulty)(tier + 2);
            if (tier + 1 <= (int)QuestionDifficulty.VeryHard && available((QuestionDifficulty)(tier + 1)))
                return (QuestionDifficulty)(tier + 1);
            return (QuestionDifficulty)tier;
        }

        private static int FearChanceCap(BoardRun run) => 85 + Math.Clamp((run.Fear - 10) / 2, 0, 10);

        public int ActivationChance(BoardRun run)
        {
            int totalFaith = CommittedFaith + immediateFaithSpent;
            if (fearRank.HasValue)
            {
                int chance = fearRank switch { FearRank.ChapterBoss => 65, FearRank.SubBoss => 55, FearRank.Lieutenant => 40, _ => 25 };
                int pressure = fearRank == FearRank.ChapterBoss ? (EnemyMaxHealth-EnemyHealth)*15/Math.Max(1,EnemyMaxHealth) : 0;
                return EnemyChance(chance + pressure + run.FearBonus + Math.Min(5, totalFaith), FearChanceCap(run));
            }
            return EnemyChance(run.FearBonus + (run.Chapter == BoardChapter.Abraham ? 10 : 0) + (IsBoss
                ? 30 + 5 * totalFaith + (EnemyMaxHealth - EnemyHealth) * 35 / Math.Max(1, EnemyMaxHealth)
                : 10 + 3 * (level - 1) + (5 + 3 * (level - 1)) * totalFaith), FearChanceCap(run), IsBoss ? 2 : 0);
        }

        public bool TryReadyFear(BoardRun run, int roll, int counterRoll = -1,
            Func<QuestionDifficulty, bool> hasTierAtLeast = null, Func<bool> hasExpandedQuestion = null, bool beforeCommit = false)
        {
            if (CurseTurns > 0 || WallFollowUpReady || IsPickpocket || (Turn != BattleTurn.AttackQuestion && !(Turn == BattleTurn.ChooseAction && NeedsEarlyFear)) ||
                Journey != JourneyQuiz.None || armed || ChargingQuestions > 0 || EnemyStunTurns > 0 || IsAngelTrial ||
                RebukeHeld)
                return false;

            bool openingWard = !FearSpecials.CanInterrupt(special) && special != FearSpecial.None && fearQuestions <= 2;
            if (fearRank.HasValue && !openingWard && roll >= ActivationChance(run) + 15 * idleFearRolls)
            {
                idleFearRolls++;
                return false;
            }
            int available = AvailableFear(run);
            int counter = counterRoll < 0 ? roll : counterRoll;
            int counterChance = EnemyChance(20 + 3 * (level - 1) + run.FearBonus +
                (run.Chapter == BoardChapter.Abraham ? 10 : 0) +
                (5 + 3 * (level - 1)) * (CommittedFaith + immediateFaithSpent), FearChanceCap(run), 0);
            if (!openingWard && special is not (FearSpecial.PincerStrike or FearSpecial.CoveringGuard) && !FearSpecials.IsDirect(special) && counter >= 0 && (fearRank.HasValue || counter < (IsBoss ? ActivationChance(run) : counterChance)))
            {
                var candidate = scanActive && scanPrepaid > 0 && !sharedSpent.Contains(FearSpecial.BreakConcentration)
                    && roll % 2 == 0 ? FearSpecial.BreakConcentration
                    : scanActive && !sharedSpent.Contains(FearSpecial.CoverWeakSpot) ? FearSpecial.CoverWeakSpot
                    : consecutiveTierCount >= 2 && !sharedSpent.Contains(FearSpecial.ReadTheRhythm)
                        ? FearSpecial.ReadTheRhythm : FearSpecial.None;
                if (candidate != FearSpecial.None && HasFearMove(candidate) && candidate != blockedMove && available >= GiftFearCost(candidate) &&
                    (!faithGiftActive || IsBoss || IsGuard(candidate)) &&
                    (!FearSpecials.CanInterrupt(candidate) || hasTierAtLeast?.Invoke(FearCounterTier) != false))
                {
                    armed = true;
                    idleFearRolls = 0;
                    sharedCounter = candidate;
                    armedFaithTarget = null;
                    return true;
                }
            }
            if (special == FearSpecial.None)
                return false;
            bool PickMove(bool counterOnly)
            {
                int options = remainingSpecials.Count + 1;
                for (int i = 0; i < options; i++)
                {
                    if ((!FearSpecials.IsDirect(special) || beforeCommit) && FitsFearRoll(special, counterOnly, available, hasTierAtLeast, hasExpandedQuestion))
                    {
                        return ArmFearMove(run, special);
                    }
                    AdvanceSpecial(reschedule: true);
                }
                return false;
            }

            if (fearRank.HasValue && assignedFear != null)
            {
                // Ties follow encounter order. Recently telegraphed moves yield to other options.
                var best = FearSpecial.None;
                int bestPriority = int.MinValue;
                foreach (var move in assignedFear)
                {
                    if (FearSpecials.IsDirect(move) && !beforeCommit ||
                        !FitsFearRoll(move, false, available, hasTierAtLeast, hasExpandedQuestion)) continue;
                    int priority = 0;
                    if (fearQuestions == 0 && move == assignedFear[0]) priority = 10;
                    else if (IsField(move)) priority = 8;
                    else if (move is FearSpecial.FireCurse or FearSpecial.EarthRampart || FearSpecials.IsPitchWall(move) && !RangedAttack && !ReachAttack) priority = 6;
                    else if (move == FearSpecial.Renewal && EnemyHealth * 2 <= EnemyMaxHealth) priority = 6;
                    else if (FearSpecials.IsDirect(move)) priority = 3;
                    if (lastReadiedAt.TryGetValue(move, out int when))
                        priority -= Math.Max(0, 12 - (fearQuestions - when) * 2);
                    if (priority <= bestPriority) continue;
                    best = move;
                    bestPriority = priority;
                }
                if (best == FearSpecial.None) return false;
                while (special != best) AdvanceSpecial(reschedule: true);
                idleFearRolls = 0;
                lastReadiedAt[best] = fearQuestions;
                return ArmFearMove(run, best);
            }
            if (fearRank.HasValue) return PickMove(counterOnly: false);
            return (!IsBoss && counter >= 0 && counter < counterChance && PickMove(counterOnly: true)) ||
                (roll >= 0 && roll < ActivationChance(run) && PickMove(counterOnly: false));
        }

        private bool ArmFearMove(BoardRun run, FearSpecial move, string forcedTarget = null)
        {
            armed = true;
            if (FearSpecials.IsPitchWall(move) || move == FearSpecial.FireCurse)
            {
                if (!PayForSpecial(run)) { armed = false; return false; }
                if (move == FearSpecial.FireCurse) { CurseTurns = 2; CursePrimed = false; }
                else { ActivePitchWall = move; PitchWallTurns = FearSpecials.WallTurns(move); }
                return true;
            }
            if (FearSpecials.IsDirect(move))
            {
                armedFaithTarget = move == FearSpecial.ChainSnare ? forcedTarget ?? ChainTarget() : null;
                nextDirectQuestion = fearQuestions + (move == FearSpecial.ChainSnare ? 3 : 2);
                return true;
            }
            armedFaithTarget = IsBoss && move == FearSpecial.FalseTestimony ? FindFaithTarget() : null;
            return true;
        }

        public static int UpgradeChance(int level, int currentFaith) => Math.Min(50, 25 + level + currentFaith);

        public bool TryResolveQuestion(bool correct, QuestionDifficulty difficulty, BoardRun run = null,
            int upgradeRoll = 100, int techniqueRoll = 100, int burnRoll = 100, int stunRoll = 1,
            int skillRoll = 100, int lockRoll = 1, QuestionDifficulty? rewardTier = null, bool followUp = true)
        {
            if (Turn != BattleTurn.AttackQuestion)
                return false;
            if (IsAngelTrial)
            {
                if (difficulty != QuestionDifficulty.VeryHard)
                    return false;
                if (correct)
                {
                    TrialCorrect++;
                    Faith = Math.Min(MaxFaith, Faith + HitFaith(difficulty));
                    WarriorHealth = Math.Min(HeroMaxHealth, WarriorHealth + committedHealing);
                    if (WarriorHealth == HeroMaxHealth)
                        TrialBonusHealth++;
                    else
                        WarriorHealth++;
                }
                EnemyHealth--;
                ClearCommittedAction();
                Turn = NextTurn();
                EndSustainedOnFinish();
                return true;
            }

            if(!Tabletop)BeginSpearAttack(!Defending&&!PrayerReady,correct);
            Serpent=null;
            if(!Defending&&CommittedTechnique==CombatTechnique.WhiteSerpent){
                CoilTarget=Frogs==null?0:Target;
                Serpent=SnakePreview((int)difficulty+1);Serpent.Success=correct;
                nextSerpent=RoundNumber+3;
            }
            FireAttempt=!Defending&&CommittedTechnique==CombatTechnique.CallFireDown;
            FireSucceeded=FireAttempt&&correct;
            Array.Clear(FireLoss,0,FireLoss.Length);
            if(FireAttempt)nextFire=RoundNumber+Brimstone.Rules.cooldown+1;
            SpiritResisted = 0;
            LastAllyDamage = LastAllyBlock = 0;
            AllyFollowedUp = false;
            bool strikeReady = Readied && Occupation == HeroOccupation.FutureWarrior && !IsFaithAbilityLocked("Double Strike");
            readinessRolled = Readied = false;
            scanRollMade = scanReady = false;
            LastGuardBlocked = LastIncomingDamage = LastTemporaryHealthSpent = 0;
            LastPoisonHurt = incomingIncludesPoison = false;
            LastPoisonResisted = LastBurnResisted = 0;
            LastHeroHitDamage = LastEnemyHitDamage = 0;
            LastSpecialUsed = LastSpecialAvoided = FearSpecial.None;
            defensePinned = false;
            LastWeaponBonus = LastArmorBlocked = LastPassiveBlocked = 0;
            LastAttackTechnique = LastPassiveTechnique = CombatTechnique.None;
            LastTeamSize = 0;
            LastAttackMultiplier = 1;
            LastSpecialDamage = LastEnemyHealing = LastBurnDamage = 0;
            LastPoulticeHealing = 0;
            LastBurnExtinguished = false;
            LastFaithLock = null;
            LastEnemyStunRoll = 0;
            LastAdvancedEffect = null;
            ActivatedAdvancedSkill = AdvancedSkill.None;
            ThrowDefeatedEnemy = false;
            LastThrowDamage = 0;
            LastImprovisedItem = correct && committedAdvanced == AdvancedSkill.ImprovisedWeapon ? committedItem : null;
            LastGiftHealing = LastMiracleDamage = LastFearCost = 0;
            LastFaithStolen = 0;
            if (scanActive && scanPrepaid == 0 && Faith == 0)
                StopScan();
            bool coldWasActive = EnvironmentMove == FearSpecial.DeepFreeze;
            ThrowStickyPitch(run);
            bool pitchWasActive = PitchQuestions > 0;
            bool burningAtStart = Burning;
            bool shakenAtStart = ShakenQuestions > 0;
            bool upgradeTriggered = upgradeRoll >= 0 && upgradeRoll < UpgradeChance(heroLevel, Faith);
            var counterTier = rewardTier ?? difficulty;
            int faithAtAnswer = Faith;
            bool ashOnAttack = AshCovered, netOnAttack = Netted;
            ShockRank = ChillRate = pendingShock = 0;
            AshCovered = Netted = false;
            LastDefended = Defending;
            LastDefendBlock = LastRampartBlock = LastChargeBlock = 0;
            LastFireQuenched = LastGuardCritical = LastScanDodge = false;
            LastDefenseFaithEarned = LastDefenseFaithSpent = 0;
            bool blockedThrow = ReadiedThrow.HasValue&&ThrowBlocked((int)difficulty+1);
            bool throwOnly = correct && ReadiedThrow.HasValue && (!followUp||blockedThrow);
            var readied = ArmedSpecial;
            if (correct && !FearSpecials.IsDirect(readied) && CanInterruptArmedSpecial(counterTier))
                ClearUnresolvedSpecial();
            else if (readied is FearSpecial.EarthRampart or FearSpecial.GatherDread)
            {
                if (PayForSpecial(run))
                {
                    if (readied == FearSpecial.EarthRampart) RampartHealth = LastFearCost;
                    else ChargingQuestions = 2;
                }
                else ClearUnresolvedSpecial();
            }
            if (correct && Defending)
            {
                int defendReward = HitFaith(counterTier);
                QuestionEffect = FearSpecial.None;
                var incomingMove = ArmedSpecial;
                bool direct = FearSpecials.IsDirect(incomingMove);
                ResolveArmedSpecial(run, counterTier, true, lockRoll, faithAtAnswer);
                int incoming = LastSpecialDamage > 0 ? LastSpecialDamage : QuestionDamage(difficulty);
                if (direct) incoming = LastSpecialUsed == incomingMove ? LastSpecialDamage : 0;
                LastGuardCritical = !direct && RollEnemyCritical();
                if (LastGuardCritical) incoming++;
                LastFireQuenched = CursePrimed;
                LastScanDodge = Occupation == HeroOccupation.BibleScholar && scanActive;
                bool covered = Occupation != HeroOccupation.Archaeologist ||
                    techniqueRoll >= 0 && techniqueRoll < HeroChance("Fieldcraft", HeroOccupations.FieldcraftChance + 20);
                LastDefendBlock = covered ? Math.Min(incoming, DefenseBase(QuestionDamage(difficulty))) : 0;
                if (direct) LastDefendBlock = counterTier >= FearCounterTier
                    ? incoming : Math.Min(incoming,LastDefendBlock+2);
                LastDefenseFaithSpent = Math.Min(incoming - LastDefendBlock, Math.Min(Faith, defenseFaithBudget));
                PayFaith(LastDefenseFaithSpent);
                LastDefendBlock += LastDefenseFaithSpent;
                LastDefenseFaithEarned = Math.Min(MaxFaith - Faith, defendReward);
                Faith += LastDefenseFaithEarned;
                if (incoming > LastDefendBlock)
                    ResolveIncomingHit(incoming - LastDefendBlock, difficulty, upgradeTriggered, techniqueRoll, stanceResolved: true);
                ClearUnresolvedSpecial();
            }
            else if(PrayerReady)
            {
                if(correct)
                {
                    PrayerGain=PrayerPreview((int)difficulty+1);
                    WarriorHealth+=PrayerGain;
                    if(!ashOnAttack)Faith=Math.Min(MaxFaith,Faith+(Tabletop?TableReward(difficulty):HitFaith(difficulty)));
                }
                QuestionEffect=FearSpecial.None;
            }
            else if (correct && Journey is JourneyQuiz.Volley or JourneyQuiz.Shore)
            {
                Faith = Math.Min(MaxFaith, Faith + HitFaith(counterTier));
            }
            else if (correct)
            {
                LastAttackTechnique = CommittedTechnique;
                if (Serpent==null && !FireAttempt && (DoubleStrikeActive || interpretation == 3) && techniqueRoll >= 0 && techniqueRoll < HeroChance("DoubleStrike", HeroOccupations.DoubleStrikeChance))
                {
                    LastAttackTechnique = CombatTechnique.DoubleStrike;
                    LastAttackMultiplier = 2;
                    DoubleStrikeActive = false;
                    if (interpretation == 3)
                        interpretation = 0;
                }
                int award = Math.Clamp(CaptureFaith(HitFaith(rewardTier ?? difficulty)), 0, Math.Max(0, MaxFaith - Faith));
                int bonus = AdvancedAttackBonus(difficulty, skillRoll, run, ref award);
                if (Tabletop) award = TableReward(difficulty);
                if (ashOnAttack) award = 0;
                Faith += award;
                LastWeaponBonus = upgradeTriggered ? WeaponUpgrade : 0;
                LastTeamSize = CommittedTeamSize;
                int teamBonus = LastTeamSize > 0 ? committedDamageBonus : 0;
                int rebukeAfterCrit = LastTableCritical && TableRebukeStrike &&
                    LastAttackTechnique is (CombatTechnique.None or CombatTechnique.ScripturalRebuke) && LastAttackMultiplier == 1 ? committedDamageBonus : 0;
                int hit = (RawDamage(difficulty) - QuestionDamage(difficulty) + (Tabletop ? 2 : CaptureBaseDamage(difficulty, skillRoll))
                    - teamBonus - rebukeAfterCrit) * LastAttackMultiplier + LastWeaponBonus + teamBonus + bonus + CaptureFlatDamage(difficulty);
                hit += AttackTrainingBonus;
                if (BlessedAttacks) hit++;
                if (Serpent==null && !FireAttempt && ScholarScan && scanActive)
                {
                    if (ArmedSpecial == FearSpecial.CoverWeakSpot && PayForSpecial(run))
                        LastAdvancedEffect = "The enemy covered its scanned weak spot.";
                    else
                        hit += (hit + 1) / 2;
                }
                FirstStrikeBonus = 0;
                if (LastImprovisedItem.HasValue)
                {
                    LastThrowDamage = Math.Min(ThroughRampart(blockedThrow?0:3,true), EnemyHealth);
                    LastAdvancedEffect = $"Improvised Weapon dealt {LastThrowDamage} Blessed damage.";
                    EnemyHealth -= LastThrowDamage;
                    ThrowDefeatedEnemy = EnemyHealth == 0;
                }
                if (netOnAttack && !ReachAttack && !RangedAttack) hit = 0;
                if (throwOnly) hit = LastWeaponBonus = 0;
                int guard = FearSpecials.GuardAmount(ArmedSpecial);
                if (Serpent==null && !FireAttempt && EnemyHealth > 0 && !BypassesGuard && !piercingSpear && guard > 0 && hit > 0 && PayForSpecial(run))
                    LastGuardBlocked = Math.Min(LastSpecialUsed == FearSpecial.CoveringGuard ? Math.Max(0,hit-1) : hit, guard);
                int heroHit = hit - LastGuardBlocked;
                AllyFollowedUp = aidCalled && LastTeamSize == 0 && heroHit > 0;
                if (AllyFollowedUp)
                    LastAllyDamage = Math.Min(Math.Max(0, EnemyHealth - heroHit),
                        CalledAllyBonus);
                int combined = heroHit + LastAllyDamage;
                if (!FireAttempt && EnemyHealth > 0 && SpiritResists)
                {
                    SpiritResisted = combined / 2;
                    combined -= SpiritResisted;
                    LastAllyDamage = Math.Min(LastAllyDamage, combined);
                }
                // The ally's contribution and a later paid second strike retain ordinary damage.
                LastTableCritical &= LastAttackTechnique is (CombatTechnique.None or CombatTechnique.ScripturalRebuke) && LastAttackMultiplier == 1;
                int criticalExtra = LastTableCritical
                    ? Math.Max(0, combined - LastAllyDamage - (SpiritResists ? teamBonus - teamBonus / 2 : teamBonus)) * (Math.Max(1, HeroCriticalMultiplier) - 1) : 0;
                int afterSoak = Math.Max(0, combined + criticalExtra + (throwOnly || (netOnAttack && !ReachAttack && !RangedAttack) ? 0 : rebukeAfterCrit) + (Tabletop ? StrikePower(difficulty) - StrikeSoak : 0));
                int dealt;
                if(Serpent!=null){LastGuardBlocked=LastWeaponBonus=0;dealt=ApplyCoil();}
                else if(FireAttempt){
                    LastGuardBlocked=LastWeaponBonus=0;
                    dealt=ApplyFire(FirePower(1+(int)difficulty),1+(int)difficulty);
                }else{
                    dealt=Math.Min(EnemyHealth,ThroughRampart(afterSoak,true));
                    EnemyHealth-=dealt;
                }
                LastEnemyHitDamage = dealt + LastThrowDamage;
                SecondStrikePending = strikeReady && dealt > 0 && EnemyHealth > 0;
                if (Tabletop && SecondStrikePending)
                    secondStrikeBaseDamage = Math.Max(0, LastEnemyHitDamage - criticalExtra);
                ResolveGiftHit(run, difficulty, dealt);
                QuestionEffect = FearSpecial.None;
                if (EnemyHealth > 0 && !Tabletop)
                {
                    if (CursePrimed)
                    {
                        LastSpecialUsed = FearSpecial.FireCurse;
                        LastGuardCritical = RollEnemyCritical();
                        LastSpecialDamage = QuestionDamage(difficulty) + 3 + (LastGuardCritical ? 1 : 0);
                        ResolveIncomingHit(LastSpecialDamage, difficulty, upgradeTriggered, techniqueRoll);
                    }
                    else if (LastSpecialUsed == FearSpecial.FalseTruce && LastGuardBlocked > 0 &&
                        (RandomIndex?.Invoke(100) ?? new Random().Next(100)) < TruceRetaliationChance)
                    {
                        LastSpecialDamage = 2;
                        ResolveIncomingHit(2, difficulty, upgradeTriggered, techniqueRoll);
                    }
                    else if (armed && (!throwOnly || ArmedSpecial != FearSpecial.StormField) && ResolveArmedSpecial(run, counterTier, correct: true, lockRoll, faithAtAnswer) && LastSpecialDamage > 0)
                        ResolveIncomingHit(LastSpecialDamage, difficulty, upgradeTriggered, techniqueRoll);
                }
                else if (EnemyHealth <= 0)
                    TemporaryHealth = 0;
                ClearUnresolvedSpecial();
            }
            else if (!Tabletop)
            {
                crossTiers = scanStreak = 0;
                defensePinned = QuestionEffect == FearSpecial.ShieldPin && Occupation == HeroOccupation.FutureWarrior;
                QuestionEffect = FearSpecial.None;
                int damage = Journey switch
                {
                    JourneyQuiz.Shore or JourneyQuiz.Crossing => 0,
                    JourneyQuiz.Volley => QuestionDamage(difficulty) + 1,
                    _ => ResolveMiss(difficulty, run, lockRoll)
                };
                if (CurseTurns > 0)
                {
                    LastGuardCritical = CursePrimed && RollEnemyCritical();
                    damage += 3 + (LastGuardCritical ? 1 : 0);
                    LastSpecialUsed = FearSpecial.FireCurse;
                }
                if (WallFollowUpReady && TrySpendEnemyFear(run, FearSpecials.Cost(FearSpecial.Flamethrower)))
                {
                    LastSpecialUsed = FearSpecial.Flamethrower;
                    LastFearCost = FearSpecials.Cost(LastSpecialUsed);
                    damage = 3;
                    LastSpecialDamage = damage;
                    PitchWallTurns = 0;
                }
                if (aidCalled)
                {
                    LastAllyBlock = Math.Min(damage, AllyShield + (aidOrder == AdvancedSkill.HoldTheLine ? 1 : 0));
                    damage -= LastAllyBlock;
                }
                if (damage > 0)
                    ResolveIncomingHit(damage, difficulty, upgradeTriggered, techniqueRoll);
            }
            if (correct && !scanUsed)
                scanStreak = Math.Min(55, scanStreak + 2 * (int)(rewardTier ?? difficulty));
            if (correct && LeadershipCombat && heroLevel >= 6)
                steadfast = Math.Min(15, steadfast + 2 * (int)(rewardTier ?? difficulty));
            aidCalled = false;
            aidOrder = AdvancedSkill.None;
            CompleteScanTurn();
            CompleteGiftQuestion(difficulty);
            committedAdvanced = AdvancedSkill.None;

            ResolveShakenTick(shakenAtStart);
            QueueBurn(burningAtStart, correct, counterTier, burnRoll);
            bool landedContact = correct && LastEnemyHitDamage > LastThrowDamage && !ReachAttack && !RangedAttack;
            ResolveEmberMantle(landedContact, burningAtStart);
            if (CurseTurns > 0) { CurseTurns--; CursePrimed = CurseTurns > 0 && correct; }
            ResolvePitchCrossing(correct && !LastDefended && !throwOnly && !ReachAttack && !RangedAttack, burningAtStart);
            if (PendingDamage == 0)
            {
                FinishQuestionEffects();
                ResolveTreasureQuestion();
            }
            if (!Tabletop) EnemyStunTurns = Math.Max(0, EnemyStunTurns - 1);
            ResolveEnvironment(coldWasActive, pitchWasActive);
            RecoverEnemyFear();
            lastSpentSpecial = LastSpecialUsed;
            Defending = false;
            ClearCommittedAction();
            Turn = NextTurn();
            if(!Tabletop)EndSpearAttack();
            EndSustainedOnFinish();
            return true;
        }

        private void ClearCommittedAction()
        {
            action = CommittedFaith = immediateFaithSpent = committedHealing = committedDamageBonus = 0;
            LastRebukeHeld = RebukeHeld;
            RebukeAttempted = RebukeHeld = false;
            stoneReady = false;
            lampReady = false;
            binaryQuestion = false;
        }

        private void ResolveIncomingHit(int damage, QuestionDifficulty difficulty, bool upgradeTriggered, int techniqueRoll, bool stanceResolved = false)
        {
            if (damage > 0 && josephWard)
            {
                josephWard = false;
                LastArmorBlocked = damage;
                return;
            }
            incomingDifficulty = difficulty;
            LastArmorBlocked = AbsorbArmor == null && upgradeTriggered ? Math.Min(damage, ArmorUpgrade) : 0;
            damage -= LastArmorBlocked;
            if (hedgeReady)
            {
                damage = Math.Max(0, damage - 1);
                hedgeReady = false;
            }
            LastIncomingDamage = damage;
            if (damage > 0 && !stanceResolved && FieldcraftActive && techniqueRoll >= 0 && techniqueRoll < HeroChance("Fieldcraft", HeroOccupations.FieldcraftChance))
            {
                LastPassiveTechnique = FieldcraftImproved ? CombatTechnique.ImprovedFieldcraft : CombatTechnique.Fieldcraft;
                LastPassiveBlocked = Math.Min(damage, FieldcraftImproved ? 3 : 2);
                damage -= LastPassiveBlocked;
            }
            LastTemporaryHealthSpent = Math.Min(damage, TemporaryHealth);
            TemporaryHealth -= LastTemporaryHealthSpent;
            damage -= LastTemporaryHealthSpent;
            defensePinned |= LastSpecialUsed == FearSpecial.SplinteringBlow && Occupation == HeroOccupation.FutureWarrior;
            if (damage > 0 && Occupation == HeroOccupation.BibleScholar && heroLevel >= 6)
            {
                if (!stanceResolved && RandomIndex?.Invoke(100) < HeroChance("BackpackDodge", 23, 4, 6))
                {
                    SurvivalEffect = "Dodge";
                    return;
                }
                BackpackDefense = (defensePinned || !CanProtect(damage)) && !ItemsDisabled && Inventory != null &&
                    Array.Exists(TreasureInventory.Pool, Inventory.InBackpack);
            }
            if (damage > 0 && (BackpackDefense || !defensePinned && CanProtect(damage)))
                PendingDamage = damage;
            else
                TakeDamage(damage);
        }

        private int ResolveMiss(QuestionDifficulty difficulty, BoardRun run, int lockRoll)
        {
            incomingIncludesPoison = PoisonDamage > 0;
            LastPoisonResisted = Poisoned && Resistance == ChestResistance.Poison ? 1 : 0;
            int damage = Math.Max(0, QuestionDamage(difficulty) + PoisonDamage + DrivingRisk
                - (capturedMove == FearSpecial.WordsOfDoubt ? 1 : 0));
            if (!armed)
                return damage;

            if (!ResolveArmedSpecial(run, difficulty, correct: false, lockRoll, Faith))
            {
                ClearUnresolvedSpecial();
                return damage;
            }

            if (FearSpecials.IsDirect(LastSpecialUsed)) return Math.Max(damage,LastSpecialDamage+PoisonDamage+DrivingRisk);
            if (LastSpecialUsed == FearSpecial.PincerStrike) return damage + LastSpecialDamage;
            if (LastSpecialUsed == FearSpecial.Renewal)
            {
                LastPoisonResisted = 0;
                return 0;
            }
            if (LastSpecialUsed == FearSpecial.Shakedown)
                return PoisonDamage;
            if (LastSpecialDamage > 0) incomingIncludesPoison = PoisonDamage > 0;
            return LastSpecialDamage > 0 ? LastSpecialDamage + PoisonDamage + DrivingRisk : damage;
        }


        private void AdvanceSpecial(bool reschedule)
        {
            armed = false;
            if (sharedCounter != FearSpecial.None)
            {
                sharedCounter = FearSpecial.None;
                return;
            }
            if (reschedule)
                remainingSpecials.Enqueue(special);
            special = remainingSpecials.Count > 0 ? remainingSpecials.Dequeue() : FearSpecial.None;
        }

        private static bool IsFire(FearSpecial move) => move is FearSpecial.FirebrandCharge or FearSpecial.CinderWave;

        internal bool PitchSuppressed;
        private int PitchBonus(FearSpecial move, BoardRun run) =>
            !PitchSuppressed && run?.PitchMarked == true && IsFire(move) ? 1 : 0;

        private bool CanProtect(int damage) => damage > 0 &&
            Occupation is (HeroOccupation.FutureWarrior or HeroOccupation.BibleScholar) &&
            !IsFaithAbilityLocked(HeroOccupations.Defense(Occupation, heroLevel).Name) &&
            Faith >= HeroOccupations.Defense(Occupation, heroLevel).Cost;

        private int ShockChance => EnemyChance(25, 60, 3);
        private void TakeDamage(int damage, bool ongoing = false)
        {
            int before = WarriorHealth;
            ApplyDamageToHealth(damage, ongoing);
            if (!ongoing && pendingShock > 0)
            {
                if (WarriorHealth < before && (RandomIndex?.Invoke(100) ?? new Random().Next(100)) < ShockChance)
                    ShockRank = pendingShock;
                pendingShock = 0;
            }
            if (!ongoing && incomingIncludesPoison && damage > 0 && before - WarriorHealth == damage)
                LastPoisonHurt = true;
            if (!ongoing)
                LastHeroHitDamage += Math.Max(0, before - WarriorHealth);
        }

        private void ApplyDamageToHealth(int damage, bool ongoing)
        {
            if (damage > 0 && josephWard)
            {
                josephWard = false;
                return;
            }
            if (!ongoing && damage > 0 && miracleActive)
            {
                miracleActive = false;
                LastMiracleDamage = Math.Min(EnemyHealth, damage);
                EnemyHealth -= LastMiracleDamage;
                return;
            }
            if (!Tabletop && !ongoing && AbsorbArmor != null && damage > 0)
            {
                int poison = incomingIncludesPoison ? Math.Min(damage, PoisonDamage) : 0;
                LastPoisonResisted = AbsorbArmor(poison, ChestResistance.Poison);
                int blocked = LastPoisonResisted > 0 ? 0 : AbsorbArmor(damage - poison, ChestResistance.None);
                LastArmorBlocked += blocked + LastPoisonResisted;
                damage -= blocked + LastPoisonResisted;
            }
            if (damage >= WarriorHealth && InterventionActive)
            {
                LastPassiveTechnique = CombatTechnique.DivineIntervention;
                LastPassiveBlocked = damage - (WarriorHealth - 1);
                InterventionActive = false;
                interventionUsed = true;
                WarriorHealth = 1;
                return;
            }
            if (WarriorHealth > 0 && damage >= WarriorHealth && heroLevel >= 6 && Occupation == HeroOccupation.Minister &&
                !resurrectionAttempted && Inventory != null)
            {
                resurrectionAttempted = true;
                int chance = HeroChance("Resurrection", Inventory.ResurrectionChance(ChosenGift), learned: 6, cap: 100);
                if (RandomIndex?.Invoke(100) < chance)
                {
                    Inventory.LoseInventory();
                    WarriorHealth = HeroMaxHealth;
                    Faith = 0;
                    SurvivalEffect = "Resurrection";
                    return;
                }
            }
            if (!ItemsDisabled && !ongoing && WarriorHealth > 0 && damage >= WarriorHealth && Faith >= 6 && LethalTreasure?.Invoke() == true)
            {
                PayFaith(6);
                WarriorHealth = 1;
                LastPassiveBlocked = damage - 1;
                return;
            }
            WarriorHealth = Math.Max(0, WarriorHealth - damage);
        }

        private void EndSustainedOnFinish()
        {
            if (!IsFinished)
                return;
            piercingSpear = false;
            Believing = false;
            DoubleStrikeActive = InterventionActive = false;
            fieldcraftRank = 0;
            EnemyStunTurns = 0;
            miracleActive = false;
            StopScan();
        }

        public bool TryResolveDefense(bool useShield, int roll, int skillRoll = 100)
        {
            if (Turn != BattleTurn.ChooseDefense || (useShield && !BackpackDefense && (!CanDefend || roll < 0 || roll >= 100)))
                return false;

            int damage = PendingDamage;
            if (useShield && BackpackDefense)
            {
                var items = Array.FindAll(TreasureInventory.Pool, Inventory.InBackpack);
                if (items.Length == 0) return false;
                var item = items[RandomIndex(items.Length)];
                Inventory.TryConsume(item);
                SurvivalEffect = "Sacrificed " + TreasureInventory.Name(item);
                damage = 0;
            }
            else if (useShield)
            {
                PayFaith(HeroOccupations.Defense(Occupation, heroLevel).Cost);
                if (incomingIncludesPoison && Occupation == HeroOccupation.FutureWarrior && roll < CurrentShieldChance)
                {
                    int withoutPoison = Math.Max(0, damage - PoisonDamage);
                    incomingIncludesPoison = damage - ShieldReduction(damage) >
                        Math.Max(0, withoutPoison - ShieldReduction(withoutPoison));
                }
                damage = Occupation == HeroOccupation.FutureWarrior
                    ? (roll < CurrentShieldChance ? damage - ShieldReduction(damage) : damage)
                    : Math.Max(0, damage - (heroLevel >= 2 ? 2 : 1));
            }

            LastDefenseBlocked = PendingDamage - damage;
            if (useShield && !BackpackDefense)
                NoteShieldBlock(LastDefenseBlocked, skillRoll);
            TakeDamage(damage);
            BackpackDefense = false;
            PendingDamage = 0;
            FinishQuestionEffects();
            ResolveTreasureQuestion();
            Turn = NextTurn();
            EndSustainedOnFinish();
            return true;
        }

        public bool CanAffordAction(int slot) => (Occupation != HeroOccupation.ProdigalSon || LeadershipCombat && (EscortFight==null||EscortFight.Sword.Alive&&EscortFight.Sword.Stun==0&&(slot!=2||EscortFight.Shield.Alive&&EscortFight.Shield.Stun==0))) && Journey is not (JourneyQuiz.Volley or JourneyQuiz.Shore) && (!IsAngelTrial || Occupation != HeroOccupation.Archaeologist || slot != 1) && slot > 0 && slot <= HeroOccupations.ActionCount(Occupation, heroLevel)
            && !(Occupation==HeroOccupation.BibleScholar&&slot==1&&(SerpentWait>0||IsAngelTrial))
            && !(Occupation==HeroOccupation.BibleScholar&&slot==3&&(FireWait>0||IsAngelTrial))
            && !IsFaithAbilityLocked(HeroOccupations.Action(Occupation, slot, heroLevel).Name)
            && Faith >= HeroOccupations.Action(Occupation, slot, heroLevel).Cost;

        internal TreasureInventory Inventory { get; set; }
        internal Func<int,int> RandomIndex { get; set; }
        internal Action<int> FaithPaid { get; set; }
        private void PayFaith(int amount)
        {
            Faith -= amount;
            if (amount > 0) FaithPaid?.Invoke(amount);
        }

        private bool aidCalled;
        private AdvancedSkill aidOrder;
        private int steadfast;
        internal bool IntroductoryCall { get; set; }
        internal bool LeadershipCombat => Occupation == HeroOccupation.ProdigalSon && !IsAngelTrial && Journey == JourneyQuiz.None;
        internal static int BaseCallChance(int level) => 15 + 20 * (Math.Clamp(level, 1, 15) - 1) / 14;
        internal int CallChance => Math.Min(35, BaseCallChance(heroLevel) + steadfast);
        internal int AllyDamage => AllyPower(heroLevel)-1;
        internal int CalledAllyBonus => aidCalled && CommittedTeamSize == 0
            ? AllyDamage + (aidOrder == AdvancedSkill.PressTheAttack ? 1 : 0) : 0;
        internal int AllyShield => 2;
        private int CommittedTeamSize => Occupation == HeroOccupation.ProdigalSon && action is 1 or 2 ? action + 1 : 0;
        internal int LastTeamSize { get; private set; }
        internal bool AllyFollowedUp { get; private set; }
        internal int LastAllyDamage { get; private set; }
        internal int LastAllyBlock { get; private set; }
        internal bool AidCalled => aidCalled;
        internal AdvancedSkill AidOrder => aidOrder;
        internal bool CanCallAid => !Tabletop && LeadershipCombat && CanUseCombatUtility && Readied && !aidCalled &&
            Faith >= 1 && !IsFaithAbilityLocked("Call for Aid");
        internal bool TryCallAid()
        {
            if (!CanCallAid) return false;
            SpendTreasureFaith(1);
            aidCalled = true;
            return true;
        }
        internal bool CanGiveOrder(AdvancedSkill order) => !Tabletop && LeadershipCombat && CanUseCombatUtility &&
            order is (AdvancedSkill.PressTheAttack or AdvancedSkill.HoldTheLine) && Knows(order) &&
            aidCalled && (order != AdvancedSkill.PressTheAttack || CommittedTeamSize == 0) && aidOrder == AdvancedSkill.None && Faith >= 1 && !IsFaithAbilityLocked(AdvancedSkills.Name(order));
        internal bool TryGiveOrder(AdvancedSkill order)
        {
            if (!CanGiveOrder(order)) return false;
            SpendTreasureFaith(1);
            aidOrder = order;
            return true;
        }

        internal bool Readied { get; private set; }
        private bool readinessRolled, resurrectionAttempted;
        internal bool SecondStrikePending { get; private set; }
        internal bool BackpackDefense { get; private set; }
        internal string SurvivalEffect { get; set; }

        internal void PrepareReadiness()
        {
            PrepareScanReadiness();
            if (LeadershipCombat)
            {
                if (Tabletop) return; // Passive offers roll at the resolved outcome, not before a question.
                if (!readinessRolled)
                {
                    readinessRolled = true;
                    Readied = IntroductoryCall && !answeredAny || RandomIndex?.Invoke(100) < CallChance;
                }
                return;
            }
            if (readinessRolled || heroLevel < 6 || IsAngelTrial || Journey != JourneyQuiz.None ||
                Occupation is not (HeroOccupation.FutureWarrior or HeroOccupation.Archaeologist)) return;
            readinessRolled = true;
            int chance = HeroChance(Occupation == HeroOccupation.Archaeologist ? "ExposeWeakness" : "DoubleStrike", 35, 3, 6);
            Readied = RandomIndex?.Invoke(100) < chance;
        }

        internal bool ResolveSecondStrike(bool accept)
        {
            if (!SecondStrikePending) return false;
            SecondStrikePending = false;
            if (!accept || Faith < 8 || WarriorHealth == 0 || EnemyHealth == 0 || FaithSkillsDisabled) return false;
            PayFaith(8);
            EnemyHealth = Math.Max(0, EnemyHealth - ThroughRampart(Tabletop ? secondStrikeBaseDamage : LastEnemyHitDamage));
            Turn = NextTurn();
            EndSustainedOnFinish();
            return true;
        }

        public bool TryCommitFaith(int slot, bool enhanced = false)
        {
            if (Turn != BattleTurn.ChooseAction || (slot != 0 && !CanAffordAction(slot)))
                return false;

            if (enhanced && (slot != 2 || Occupation != HeroOccupation.Archaeologist || !Readied || Faith < 5)) return false;
            action = slot;
            CommittedFaith = slot == 0 ? 0 : HeroOccupations.Action(Occupation, slot, heroLevel).Cost;
            committedDamageBonus = HeroOccupations.ActionDamageBonus(Occupation, slot, heroLevel);
            committedHealing = Occupation == HeroOccupation.Minister && slot == 1
                ? 1 : 0;
            if (enhanced) { CommittedFaith = 5; committedDamageBonus = 4; }
            PayFaith(CommittedFaith);
            if (CommittedTechnique == CombatTechnique.ScripturalRebuke)
            {
                committedDamageBonus = 0;
                RollRebuke();
            }
            Turn = BattleTurn.AttackQuestion;
            return true;
        }

        internal Func<bool, int> EmergencyArmorRepair;

        internal bool CostsAttack(Treasure item) => Tabletop &&
            item is not (Treasure.LampOil or Treasure.ElijahGirdle or Treasure.ScribesBookmark or Treasure.PiercingSpear);
        internal bool CanSpendItemAction(Treasure item) => !CostsAttack(item) ||
            (!EnemyAction && Turn == BattleTurn.ChooseAction && !IsFinished);

        internal void FinishItemAction(Treasure item, BoardRun run)
        {
            if (!CostsAttack(item) || IsFinished) return;
            FinishSpentItemAction(run);
        }

        private void FinishSpentItemAction(BoardRun run)
        {
            if (Gathering)
            {
                // Spending the opening on an item leaves the draw uncontested.
                LastGather = true;
                ResolveGather(run, false, QuestionDifficulty.Easy);
                AdvanceTableAction(run);
                return;
            }
            if (--actionsLeft == 0) BeginTableRound(run);
            else { EnemyAction = true; PrepareTableAction(run); }
        }

        public bool CanUseTreasure(Treasure item, BoardRun run = null) => CanSpendItemAction(item) && Journey != JourneyQuiz.Shore &&
            (Journey != JourneyQuiz.Volley || item is Treasure.HedgeOfProtection or Treasure.JosephCoat or Treasure.SeamlessCoat
                or Treasure.ScarletCord or Treasure.ElijahGirdle) && !ItemsDisabled && (Turn is BattleTurn.ChooseAction or BattleTurn.AttackQuestion) &&
            (item switch
            {
                Treasure.BronzeSerpent => Poisoned,
                Treasure.RepairKit => Tabletop && !IsAngelTrial && EmergencyArmorRepair?.Invoke(false) > 0,
                Treasure.FigPoultice => !IsAngelTrial && poulticeRemaining == 0 && WarriorHealth < HeroMaxHealth,
                Treasure.JordanStone => HasExposure || PilfererEffect==FearSpecial.WordsOfDoubt || QuestionEffect is FearSpecial.DirtyTricks or FearSpecial.WordsOfDoubt
                    or FearSpecial.LoadedChoice or FearSpecial.Pressure,
                _ when TreasureInventory.BattleRecoverySupply(item) => CanRecoverWithSupply(item),
                Treasure.SmoothStone => !stoneReady,
                Treasure.HedgeOfProtection => !hedgeReady,
                Treasure.LampOil => !TimeTreasureReady,
                Treasure.ScribesBookmark => !BookmarkReady && !HalvesChoices,
                Treasure.TravelersCloak => Faith >= CloakFaithCost && (PitchWallTurns > 0 || HasCloakTarget(run)),
                _ => CanUseNewTreasure(item, run)
            });

        private bool CanRecoverWithSupply(Treasure item)
        {
            var recovery = TreasureInventory.SupplyRecovery(item, HeroMaxHealth, MaxFaith);
            return recovery.HP > 0 && WarriorHealth < HeroMaxHealth || recovery.Faith > 0 && Faith < MaxFaith;
        }

        public bool TryUseTreasure(Treasure item, BoardRun run = null, System.Random random = null, int? healingRoll = null)
        {
            if (!CanUseTreasure(item, run) || healingRoll is < 1 or > 6)
                return false;
            var previousTurn = Turn;
            switch (item)
            {
                case Treasure.FigPoultice:
                    poulticeRemaining = TreasureInventory.SupplyRecovery(item, HeroMaxHealth, MaxFaith).HP;
                    poulticeTicks = 4;
                    break;
                case var supply when TreasureInventory.BattleRecoverySupply(supply):
                    int sides = TreasureInventory.RecoveryDie(supply);
                    if (sides > 0 && healingRoll > sides) return false;
                    int roll = sides == 0 ? 1 : healingRoll ?? (random ?? new System.Random()).Next(1, sides + 1);
                    var recovery = TreasureInventory.SupplyRecovery(supply, HeroMaxHealth, MaxFaith, roll);
                    if (recovery.HP > 0 && WarriorHealth < HeroMaxHealth)
                        WarriorHealth = Math.Min(HeroMaxHealth, WarriorHealth + recovery.HP);
                    if (recovery.Faith > 0 && Faith < MaxFaith)
                        Faith = Math.Min(MaxFaith, Faith + recovery.Faith);
                    if (supply == Treasure.MannaJar && !Tabletop && CommittedFaith == 0)
                        Turn = NextTurn();
                    break;
                case Treasure.BronzeSerpent: Poisoned = false; break;
                case Treasure.RepairKit:
                    if (EmergencyArmorRepair?.Invoke(true) is not > 0) return false;
                    break;
                case Treasure.JordanStone: CleanseExposure(false); QuestionEffect = FearSpecial.None;
                    if(PilfererEffect==FearSpecial.WordsOfDoubt)PilfererEffect=FearSpecial.None;
                    break;
                case Treasure.SmoothStone: stoneReady = true; break;
                case Treasure.HedgeOfProtection: hedgeReady = true; break;
                case Treasure.LampOil: lampReady = true; break;
                case Treasure.ScribesBookmark: bookmarkReady = true; break;
                case Treasure.TravelersCloak:
                    if (PitchWallTurns > 0)
                    {
                        PitchWallTurns = 0;
                        PayFaith(CloakFaithCost);
                        immediateFaithSpent += CloakFaithCost;
                        LastCloakStatus = "Pitch Wall";
                        break;
                    }
                    UseCloak(run, random ?? new System.Random());
                    break;
                default: UseNewTreasure(item, run, random ?? new System.Random(), healingRoll); break;
            }
            if (Tabletop && !CostsAttack(item)) Turn = previousTurn;
            if(!formationActive)FinishItemAction(item, run);
            return true;
        }

        private bool HasCloakTarget(BoardRun run) =>
            HarmfulStatuses(run).Count > 0;

        private void UseCloak(BoardRun run, System.Random random)
        {
            var eligible = HarmfulStatuses(run);
            var condition = eligible[random.Next(eligible.Count)];
            PayFaith(CloakFaithCost);
            immediateFaithSpent += CloakFaithCost;
            LastCloakStatus = condition.Name;
            condition.Clear();
            if (CommittedFaith == 0)
                Turn = NextTurn();
        }

        private BattleTurn NextTurn() => EnemyHealth == 0 ? BattleTurn.Victory
            : WarriorHealth == 0 ? BattleTurn.Defeat
            : PendingDamage > 0 ? BattleTurn.ChooseDefense
            : CanAffordAction(1) || CanAffordAction(2) || CanAffordAction(3) ? BattleTurn.ChooseAction : BattleTurn.AttackQuestion;
    }
}
