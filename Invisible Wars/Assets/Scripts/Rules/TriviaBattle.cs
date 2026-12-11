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
        private int localFear;
        private bool armed;
        private int action;
        private int committedHealing;
        private int committedDamageBonus;
        private int fieldcraftRank;
        private QuestionDifficulty incomingDifficulty;
        private bool interventionUsed;
        private bool stoneReady;
        private bool defensePinned;
        private bool hedgeReady;
        private bool lampReady;
        private bool bookmarkReady;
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
        public int MaxFaith => HeroOccupations.MaxFaith(Occupation, heroLevel) + faithBlessing - MapFaithReservation - (piercingSpear ? 10 : 0)
            - (DoubleStrikeActive ? HeroOccupations.DoubleStrikeCost : 0)
            - (InterventionActive ? HeroOccupations.InterventionCost : 0)
            - (fieldcraftRank > 0 ? HeroOccupations.FieldcraftCost : 0)
            - (fieldcraftRank == 2 ? HeroOccupations.FieldcraftUpgradeCost : 0);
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
        public int CurrentShieldChance => HeroOccupations.ShieldChance(incomingDifficulty);
        public int ShieldReduction(int damage) => heroLevel >= 3 ? damage - damage / 3 : Math.Max(1, damage / 2);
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
        private int poulticeQuestions;
        internal int MapFaithReservation { get; set; }
        internal int LastPoulticeHealing { get; private set; }
        internal void EnterPoisoned(bool poisoned) => Poisoned = poisoned;

        private void ResolvePoultice()
        {
            if (poulticeQuestions == 0 || WarriorHealth == 0)
                return;
            int heal = EnemyHealth == 0 ? poulticeQuestions : 1;
            poulticeQuestions -= heal;
            LastPoulticeHealing = Math.Min(HeroMaxHealth - WarriorHealth, heal);
            WarriorHealth += LastPoulticeHealing;
        }
        public bool IsBoss { get; }
        public bool IsFinished => Turn is BattleTurn.Victory or BattleTurn.Defeat;
        public BattleTurn Turn { get; private set; }
        public FearSpecial ArmedSpecial => armed ? special : FearSpecial.None;
        public FearSpecial LastSpecialUsed { get; private set; }
        public FearSpecial QuestionEffect { get; private set; }
        public bool CanDefend => Turn == BattleTurn.ChooseDefense && !defensePinned && CanProtect(PendingDamage);
        public int WrongChoicesToRemove => (Occupation == HeroOccupation.BibleScholar && action == 1 ? 1 : 0) + (bookmarkReady ? 1 : 0);
        public bool NarrowsChoices => WrongChoicesToRemove > 0;
        public bool HalvesChoices => Occupation == HeroOccupation.BibleScholar && action == 4;
        public bool ExpandsChoices => QuestionEffect == FearSpecial.FalseTestimony;
        public bool ScramblesAnswers => QuestionEffect is FearSpecial.FalseCounsel or FearSpecial.VeilOfDoubt or FearSpecial.Confusion;
        public int TimerPenalty => (QuestionEffect switch
        {
            FearSpecial.PinningShot or FearSpecial.Intimidation or FearSpecial.Ambush or FearSpecial.CutTheSeconds => 2,
            FearSpecial.DreadCry or FearSpecial.CinderHaste or FearSpecial.Urgency => 3,
            _ => 0
        }) - (lampReady ? 3 : 0);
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
            localFear = isBoss ? (level >= 5 ? level : 1) : level - 1;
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
            Faith -= HeroOccupations.MasterAbilityCost;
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
                CombatTechnique.DoubleStrike => Occupation == HeroOccupation.FutureWarrior && heroLevel >= 2 && !DoubleStrikeActive,
                CombatTechnique.Fieldcraft => Occupation == HeroOccupation.Archaeologist && !FieldcraftActive,
                CombatTechnique.ImprovedFieldcraft => Occupation == HeroOccupation.Archaeologist && heroLevel >= 4 &&
                    FieldcraftActive && !FieldcraftImproved,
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
                case CombatTechnique.Fieldcraft: fieldcraftRank = 1; break;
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
        private int RawDamage(QuestionDifficulty difficulty) =>
            QuestionDamage(difficulty) + (stoneReady ? 2 : 0) + committedDamageBonus + FirstStrikeBonus;

        public int HitDamage(QuestionDifficulty difficulty) =>
            Math.Max(0, RawDamage(difficulty) * (CommittedTechnique == CombatTechnique.CallFireDown ? 2 : 1) -
                (BypassesGuard || piercingSpear ? 0 : FearSpecials.GuardAmount(ArmedSpecial)));

        public int IncomingRisk(QuestionDifficulty difficulty, BoardRun run = null)
        {
            if (ArmedSpecial == FearSpecial.Renewal)
                return 0;
            int strike = FearSpecials.StrikeAmount(ArmedSpecial);
            return Math.Max(0, (strike > 0 ? strike + PitchBonus(ArmedSpecial, run) : QuestionDamage(difficulty)) +
                (Poisoned ? 1 : 0) - (hedgeReady ? 1 : 0) - TemporaryHealth);
        }

        public bool LocksTier(QuestionDifficulty difficulty, QuestionDifficulty highest) => QuestionEffect switch
        {
            FearSpecial.DirtyTricks => difficulty == QuestionDifficulty.Easy,
            FearSpecial.WordsOfDoubt or FearSpecial.Pressure => difficulty <= QuestionDifficulty.Medium,
            FearSpecial.LoadedChoice => difficulty == highest,
            _ => false
        };

        public QuestionDifficulty PickDifficulty(QuestionDifficulty selected, Func<QuestionDifficulty, bool> available, int roll)
        {
            int tier = (int)selected;
            if (!IsAngelTrial && Occupation == HeroOccupation.Archaeologist && action == 1 && tier > 0 &&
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

        public bool TryReadyFear(BoardRun run, int roll, int counterRoll = -1,
            Func<QuestionDifficulty, bool> hasTierAtLeast = null, Func<bool> hasExpandedQuestion = null)
        {
            if (Turn != BattleTurn.AttackQuestion || armed || special == FearSpecial.None ||
                (Occupation == HeroOccupation.BibleScholar && action == 2))
                return false;

            int available = localFear + run.Fear;
            int counter = counterRoll < 0 ? roll : counterRoll;
            int counterChance = Math.Min(85, 20 + 3 * (level - 1) + run.FearBonus +
                (run.Chapter == BoardChapter.Abraham ? 10 : 0) +
                (5 + 3 * (level - 1)) * (CommittedFaith + immediateFaithSpent));
            bool PickMove(bool counterOnly)
            {
                int options = remainingSpecials.Count + 1;
                for (int i = 0; i < options; i++)
                {
                    if (FitsFearRoll(special, counterOnly, available, hasTierAtLeast, hasExpandedQuestion))
                    {
                        armed = true;
                        armedFaithTarget = IsBoss && special == FearSpecial.FalseTestimony ? FindFaithTarget() : null;
                        return true;
                    }
                    AdvanceSpecial(reschedule: true);
                }
                return false;
            }

            return (!IsBoss && counter >= 0 && counter < counterChance && PickMove(counterOnly: true)) ||
                (roll >= 0 && roll < ActivationChance(run) && PickMove(counterOnly: false));
        }

        public static int UpgradeChance(int level, int currentFaith) => Math.Min(100, 5 * level + 3 * currentFaith);

        public bool TryResolveQuestion(bool correct, QuestionDifficulty difficulty, BoardRun run = null,
            int upgradeRoll = 100, int techniqueRoll = 100, int burnRoll = 100)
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

            LastGuardBlocked = LastIncomingDamage = LastTemporaryHealthSpent = 0;
            LastSpecialUsed = LastSpecialAvoided = FearSpecial.None;
            defensePinned = false;
            LastWeaponBonus = LastArmorBlocked = LastPassiveBlocked = 0;
            LastAttackTechnique = LastPassiveTechnique = CombatTechnique.None;
            LastAttackMultiplier = 1;
            LastSpecialDamage = LastEnemyHealing = LastBurnDamage = 0;
            LastPoulticeHealing = 0;
            LastBurnExtinguished = false;
            LastFaithLock = null;
            bool burningAtStart = Burning;
            bool upgradeTriggered = upgradeRoll >= 0 && upgradeRoll < UpgradeChance(heroLevel, Faith);
            if (correct)
            {
                LastAttackTechnique = CommittedTechnique;
                if (LastAttackTechnique == CombatTechnique.CallFireDown)
                {
                    LastAttackMultiplier = techniqueRoll is >= 0 and < 25 ? 3 : 2;
                }
                else if (DoubleStrikeActive && techniqueRoll is >= 0 and < HeroOccupations.DoubleStrikeChance)
                {
                    LastAttackTechnique = CombatTechnique.DoubleStrike;
                    LastAttackMultiplier = 2;
                    DoubleStrikeActive = false;
                }
                Faith = Math.Min(MaxFaith, Faith + HitFaith(difficulty));
                LastWeaponBonus = upgradeTriggered ? WeaponUpgrade : 0;
                int hit = (RawDamage(difficulty) + LastWeaponBonus) * LastAttackMultiplier;
                FirstStrikeBonus = 0;
                int guard = FearSpecials.GuardAmount(ArmedSpecial);
                if (!BypassesGuard && !piercingSpear && guard > 0 && hit > 0 && PayForSpecial(run))
                    LastGuardBlocked = Math.Min(hit, guard);
                EnemyHealth = Math.Max(0, EnemyHealth - (hit - LastGuardBlocked));
                if (committedHealing > 0)
                    WarriorHealth = Math.Min(HeroMaxHealth, WarriorHealth + committedHealing);
                QuestionEffect = FearSpecial.None;
                if (EnemyHealth > 0)
                {
                    if (armed && ResolveReducedSpecial(difficulty, run) && LastSpecialDamage > 0)
                        ResolveIncomingHit(LastSpecialDamage, difficulty, upgradeTriggered, techniqueRoll);
                }
                else
                    TemporaryHealth = 0;
                ClearUnresolvedSpecial();
            }
            else
            {
                defensePinned = QuestionEffect == FearSpecial.ShieldPin && Occupation == HeroOccupation.FutureWarrior;
                QuestionEffect = FearSpecial.None;
                int damage = ResolveMiss(difficulty, run);
                if (damage > 0)
                    ResolveIncomingHit(damage, difficulty, upgradeTriggered, techniqueRoll);
            }

            QueueBurn(burningAtStart, correct, difficulty, burnRoll);
            if (PendingDamage == 0)
            {
                FinishQuestionEffects();
                ResolveTreasureQuestion();
            }
            lastSpentSpecial = LastSpecialUsed;
            ClearCommittedAction();
            Turn = NextTurn();
            EndSustainedOnFinish();
            return true;
        }

        private void ClearCommittedAction()
        {
            action = CommittedFaith = immediateFaithSpent = committedHealing = committedDamageBonus = 0;
            stoneReady = false;
            lampReady = false;
            bookmarkReady = false;
        }

        private void ResolveIncomingHit(int damage, QuestionDifficulty difficulty, bool upgradeTriggered, int techniqueRoll)
        {
            if (damage > 0 && josephWard)
            {
                josephWard = false;
                LastArmorBlocked = damage;
                return;
            }
            incomingDifficulty = difficulty;
            LastArmorBlocked = upgradeTriggered ? Math.Min(damage, ArmorUpgrade) : 0;
            damage -= LastArmorBlocked;
            if (hedgeReady)
            {
                damage = Math.Max(0, damage - 1);
                hedgeReady = false;
            }
            LastIncomingDamage = damage;
            if (damage > 0 && FieldcraftActive && techniqueRoll is >= 0 and < HeroOccupations.FieldcraftChance)
            {
                LastPassiveTechnique = FieldcraftImproved ? CombatTechnique.ImprovedFieldcraft : CombatTechnique.Fieldcraft;
                LastPassiveBlocked = Math.Min(damage, FieldcraftImproved ? 3 : 2);
                damage -= LastPassiveBlocked;
            }
            LastTemporaryHealthSpent = Math.Min(damage, TemporaryHealth);
            TemporaryHealth -= LastTemporaryHealthSpent;
            damage -= LastTemporaryHealthSpent;
            defensePinned |= LastSpecialUsed == FearSpecial.SplinteringBlow && Occupation == HeroOccupation.FutureWarrior;
            if (damage > 0 && !defensePinned && CanProtect(damage))
                PendingDamage = damage;
            else
                TakeDamage(damage);
        }

        private int ResolveMiss(QuestionDifficulty difficulty, BoardRun run)
        {
            int damage = QuestionDamage(difficulty) + (Poisoned ? 1 : 0);
            if (!armed)
                return damage;
            if (FearSpecials.GuardAmount(special) > 0)
            {
                ClearUnresolvedSpecial();
                return damage;
            }
            if (run == null)
            {
                AdvanceSpecial(reschedule: true);
                return damage;
            }

            int strike = FearSpecials.StrikeAmount(special) + PitchBonus(special, run);
            if (!PayForSpecial(run))
            {
                AdvanceSpecial(reschedule: true);
                return damage;
            }
            var triggered = LastSpecialUsed;

            switch (triggered)
            {
                case FearSpecial.DreadBlade:
                case FearSpecial.RangingShot:
                case FearSpecial.CounterStrike:
                case FearSpecial.CheapShot:
                case FearSpecial.CriticalShot:
                case FearSpecial.FallenBlade:
                case FearSpecial.SplinteringBlow:
                case FearSpecial.FallingDebris:
                case FearSpecial.FirebrandCharge:
                case FearSpecial.CinderWave: break;
                case FearSpecial.AccusingVoice: break;
                case FearSpecial.Renewal: HealEnemy(FearSpecials.RenewalAmount); return 0;
                case FearSpecial.EmberBrand:
                    if (!RejectStatus) Burning = true;
                    BurningTier = FearSpecials.RequiredTier(triggered);
                    break;
                case FearSpecial.FalseTestimony when IsBoss:
                    if (!RejectStatus) queuedFaithLock = armedFaithTarget;
                    LastFaithLock = queuedFaithLock;
                    break;
                case FearSpecial.VenomArrow: if (!RejectStatus) Poisoned = true; break;
                case FearSpecial.Shakedown: Faith = Math.Max(0, Faith - 1); break;
                case FearSpecial.PitchMark: if (!RejectStatus) run.PitchMarked = true; break;
                case FearSpecial.RallySaboteurs: run.RallySaboteurs(); break;
                default: if (!RejectStatus) QuestionEffect = triggered; break;
            }
            if (IsFire(triggered))
                run.PitchMarked = false;
            if (strike > 0)
            {
                LastSpecialDamage = strike;
                return strike + (Poisoned ? 1 : 0);
            }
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

        private static int PitchBonus(FearSpecial move, BoardRun run) =>
            run?.PitchMarked == true && IsFire(move) ? 1 : 0;

        private bool CanProtect(int damage) => damage > 0 &&
            Occupation is (HeroOccupation.FutureWarrior or HeroOccupation.BibleScholar) &&
            !IsFaithAbilityLocked(HeroOccupations.Defense(Occupation, heroLevel).Name) &&
            Faith >= HeroOccupations.Defense(Occupation, heroLevel).Cost;

        private void TakeDamage(int damage, bool ongoing = false)
        {
            if (damage > 0 && josephWard)
            {
                josephWard = false;
                return;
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
            if (!ongoing && WarriorHealth > 0 && damage >= WarriorHealth && Faith >= 6 && LethalTreasure?.Invoke() == true)
            {
                Faith -= 6;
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
            DoubleStrikeActive = InterventionActive = false;
            fieldcraftRank = 0;
        }

        public bool TryResolveDefense(bool useShield, int roll)
        {
            if (Turn != BattleTurn.ChooseDefense || (useShield && (!CanDefend || roll < 0 || roll >= 100)))
                return false;

            int damage = PendingDamage;
            if (useShield)
            {
                Faith -= HeroOccupations.Defense(Occupation, heroLevel).Cost;
                damage = Occupation == HeroOccupation.FutureWarrior
                    ? (roll < CurrentShieldChance ? damage - ShieldReduction(damage) : damage)
                    : Math.Max(0, damage - (heroLevel >= 2 ? 2 : 1));
            }

            LastDefenseBlocked = PendingDamage - damage;
            TakeDamage(damage);
            PendingDamage = 0;
            FinishQuestionEffects();
            ResolveTreasureQuestion();
            Turn = NextTurn();
            EndSustainedOnFinish();
            return true;
        }

        public bool CanAffordAction(int slot) => (!IsAngelTrial || Occupation != HeroOccupation.Archaeologist || slot != 1) && slot > 0 && slot <= HeroOccupations.ActionCount(Occupation, heroLevel)
            && !IsFaithAbilityLocked(HeroOccupations.Action(Occupation, slot, heroLevel).Name)
            && Faith >= HeroOccupations.Action(Occupation, slot, heroLevel).Cost;

        public bool TryCommitFaith(int slot)
        {
            if (Turn != BattleTurn.ChooseAction || (slot != 0 && !CanAffordAction(slot)))
                return false;

            action = slot;
            CommittedFaith = slot == 0 ? 0 : HeroOccupations.Action(Occupation, slot, heroLevel).Cost;
            committedDamageBonus = HeroOccupations.ActionDamageBonus(Occupation, slot, heroLevel);
            committedHealing = Occupation == HeroOccupation.Minister && slot == 1
                ? HeroOccupations.HealingPrayerRecovery(heroLevel) : 0;
            Faith -= CommittedFaith;
            Turn = BattleTurn.AttackQuestion;
            return true;
        }

        public bool CanUseTreasure(Treasure item, BoardRun run = null) => (Turn is BattleTurn.ChooseAction or BattleTurn.AttackQuestion) &&
            (item switch
            {
                Treasure.BronzeSerpent => Poisoned,
                Treasure.FigPoultice => !IsAngelTrial && poulticeQuestions == 0,
                Treasure.JordanStone => QuestionEffect is FearSpecial.DirtyTricks or FearSpecial.WordsOfDoubt
                    or FearSpecial.LoadedChoice or FearSpecial.Pressure,
                Treasure.OilAndWine => WarriorHealth < HeroMaxHealth,
                Treasure.MannaJar => Faith < MaxFaith,
                Treasure.SmoothStone => !stoneReady,
                Treasure.HedgeOfProtection => !hedgeReady,
                Treasure.LampOil => !lampReady,
                Treasure.ScribesBookmark => !bookmarkReady && !HalvesChoices,
                Treasure.TravelersCloak => Faith >= CloakFaithCost && HasCloakTarget(run),
                _ => CanUseNewTreasure(item, run)
            });

        public bool TryUseTreasure(Treasure item, BoardRun run = null, System.Random random = null, int? healingRoll = null)
        {
            if (!CanUseTreasure(item, run) || healingRoll is < 1 or > 6)
                return false;
            switch (item)
            {
                case Treasure.BronzeSerpent: Poisoned = false; break;
                case Treasure.FigPoultice: poulticeQuestions = 4; break;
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
                case Treasure.ScribesBookmark: bookmarkReady = true; break;
                case Treasure.TravelersCloak:
                    UseCloak(run, random ?? new System.Random());
                    break;
                default: UseNewTreasure(item, run, random ?? new System.Random(), healingRoll); break;
            }
            return true;
        }

        private bool HasCloakTarget(BoardRun run) =>
            Burning || Poisoned || run?.PitchMarked == true || QuestionEffect != FearSpecial.None || LockedFaithAbility != null;

        private void UseCloak(BoardRun run, System.Random random)
        {
            var eligible = new System.Collections.Generic.List<(string Label, Action Remove)>();
            if (Burning)
                eligible.Add(("Burning", () => Burning = false));
            if (Poisoned)
                eligible.Add(("Poisoned", () => Poisoned = false));
            if (run?.PitchMarked == true)
                eligible.Add(("Pitch Mark", () => run.PitchMarked = false));
            if (QuestionEffect != FearSpecial.None)
                eligible.Add((FearSpecials.Name(QuestionEffect), () => QuestionEffect = FearSpecial.None));
            if (LockedFaithAbility != null)
                eligible.Add(($"{LockedFaithAbility} lock", () => LockedFaithAbility = null));

            var condition = eligible[random.Next(eligible.Count)];
            Faith -= CloakFaithCost;
            immediateFaithSpent += CloakFaithCost;
            LastCloakStatus = condition.Label;
            condition.Remove();
            if (CommittedFaith == 0)
                Turn = NextTurn();
        }

        private BattleTurn NextTurn() => EnemyHealth == 0 ? BattleTurn.Victory
            : WarriorHealth == 0 ? BattleTurn.Defeat
            : PendingDamage > 0 ? BattleTurn.ChooseDefense
            : CanAffordAction(1) || CanAffordAction(2) || CanAffordAction(3) ? BattleTurn.ChooseAction : BattleTurn.AttackQuestion;
    }
}
