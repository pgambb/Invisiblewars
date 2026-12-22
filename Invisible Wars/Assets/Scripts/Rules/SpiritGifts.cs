using System;
using System.Collections.Generic;
using System.Linq;

namespace InvisibleWars
{
    public enum SpiritGift
    {
        None = 0, WordOfWisdom = 1, WordOfKnowledge = 2, Faith = 3, GiftOfHealing = 4, WorkingOfMiracles = 5,
        Prophecy = 6, DiscerningSpirits = 7, DiversKindsOfTongues = 8, InterpretationOfTongues = 9
    }

    public static class SpiritGifts
    {
        public static string Name(SpiritGift gift) => gift switch
        {
            SpiritGift.WordOfWisdom => "Word of Wisdom", SpiritGift.WordOfKnowledge => "Word of Knowledge",
            SpiritGift.GiftOfHealing => "Gift of Healing", SpiritGift.WorkingOfMiracles => "Working of Miracles",
            SpiritGift.DiscerningSpirits => "Discerning Spirits", SpiritGift.DiversKindsOfTongues => "Divers Kinds of Tongues",
            SpiritGift.InterpretationOfTongues => "Interpretation of Tongues", _ => gift.ToString()
        };

        public static int Cost(SpiritGift gift) => gift is SpiritGift.WordOfWisdom or SpiritGift.InterpretationOfTongues ? 10 : gift == SpiritGift.None ? 0 : 12;

        public static string Description(SpiritGift gift) => gift switch
        {
            SpiritGift.WordOfWisdom => "Replace an open question with one a tier easier. Damage keeps the original tier. Add your level in seconds to the remaining time.",
            SpiritGift.WordOfKnowledge => "Remove one wrong answer on each of the next four questions.",
            SpiritGift.Faith => "For this encounter, bosses pay double Fear. Regular enemies cannot use offensive Fear but can still guard.",
            SpiritGift.GiftOfHealing => "For four questions, your attack damage restores the same amount of HP.",
            SpiritGift.WorkingOfMiracles => "Reflect the next direct damage that gets through your defenses. Reserve 12 maximum Faith until used or dismissed. Once per encounter.",
            SpiritGift.Prophecy => "On the next question, cross out one incorrect choice and try again before time expires.",
            SpiritGift.DiscerningSpirits => "Reveal the enemy's Fear moves and block one for this fight. Carry a basic Scan Weakness, or improve the Scholar's scan.",
            SpiritGift.DiversKindsOfTongues => "Capture a readied Fear move for the next question, once per encounter. The captured effect works in your favor.",
            SpiritGift.InterpretationOfTongues => "Receive one of four effects: tier-based healing, 50/50, Double Strike, or Guided Survey.",
            _ => string.Empty
        };
    }

    public sealed partial class TriviaBattle
    {
        internal SpiritGift ChosenGift { get; set; }
        private int knowledgeTurns, healingTurns, interpretation, captureTimeCredit;
        private bool faithGiftActive, miracleActive, miracleUsed, prophecyReady, capturedOnce;
        private FearSpecial capturedMove, blockedMove;
        private bool capturedBoss, wisdomUsed, answeredAny;
        private int consecutiveTierCount;
        private QuestionDifficulty lastTier;
        private FearSpecial sharedCounter;
        private readonly HashSet<FearSpecial> sharedSpent = new();
        private int itemLockTurns, faithLockTurns;
        public bool ItemsDisabled => itemLockTurns > 0;
        public bool FaithSkillsDisabled => faithLockTurns > 0 || PilfererPressureActive && PilfererEffect==FearSpecial.PlayerStunFaith;
        public int ItemLockTurns => itemLockTurns;
        public int FaithLockTurns => Math.Max(faithLockTurns,PilfererEffect==FearSpecial.PlayerStunFaith?1:0);
        public bool WisdomAvailable => ChosenGift == SpiritGift.WordOfWisdom && !IsAngelTrial && !FaithSkillsDisabled &&
            Turn == BattleTurn.AttackQuestion && !wisdomUsed && Faith >= SpiritGifts.Cost(ChosenGift);
        public bool ProphecyReady => prophecyReady;
        public bool MiracleActive => miracleActive;
        internal string GiftActiveCue => ChosenGift switch
        {
            SpiritGift.WordOfKnowledge when knowledgeTurns > 0 => $"{knowledgeTurns} left",
            SpiritGift.GiftOfHealing when healingTurns > 0 => $"{healingTurns} left",
            SpiritGift.Faith when faithGiftActive => "Active",
            SpiritGift.WorkingOfMiracles when miracleActive => "Armed",
            SpiritGift.WorkingOfMiracles when miracleUsed => "Used",
            SpiritGift.Prophecy when prophecyReady => "Armed",
            SpiritGift.DiscerningSpirits when blockedMove != FearSpecial.None => "Active",
            SpiritGift.DiversKindsOfTongues when capturedMove != FearSpecial.None => "Captured",
            SpiritGift.DiversKindsOfTongues when capturedOnce => "Used",
            SpiritGift.InterpretationOfTongues when interpretation != 0 => "Active",
            _ => null
        };
        public int LastGiftHealing { get; private set; }
        public int LastMiracleDamage { get; private set; }
        public bool GiftRemovesChoice => knowledgeTurns > 0 || capturedMove is FearSpecial.FalseCounsel or FearSpecial.Confusion ||
            capturedMove == FearSpecial.FalseTestimony && capturedBoss;
        public bool GiftHalvesChoices => interpretation == 2 || capturedMove == FearSpecial.FalseTestimony && !capturedBoss;
        public int FearAbilityRank => level >= 11 ? 3 : level >= 6 ? 2 : 1;
        public QuestionDifficulty FearCounterTier => (QuestionDifficulty)FearAbilityRank;

        public int GiftFearCost(FearSpecial move)
        {
            if (move == FearSpecial.None) return 0;
            int baseCost = !IsBoss && move is (FearSpecial.PlayerStunFaith or FearSpecial.PlayerStunItems)
                ? 3 : FearSpecials.Cost(move);
            // Authored Fear prices are final; level still controls eligibility and interruption.
            int cost = baseCost;
            if (move == FearSpecial.TwistedWords && Occupation == HeroOccupation.BibleScholar && action is 1 or 4)
                cost += CommittedFaith;
            return cost * (faithGiftActive && IsBoss ? 2 : 1);
        }

        public IReadOnlyList<FearSpecial> GiftFearChoices() =>
            new[] { ArmedSpecial, special, FearSpecial.TwistedWords }.Concat(remainingSpecials)
                .Concat(new[] { FearSpecial.ReadTheRhythm, FearSpecial.CoverWeakSpot, FearSpecial.BreakConcentration }
                    .Where(move => !sharedSpent.Contains(move)))
                .Where(move => move != FearSpecial.None && move != blockedMove && HasFearMove(move)).Distinct().ToArray();

        public bool CanUseGift => CanUseCombatUtility && ChosenGift != SpiritGift.None &&
            (miracleActive || !FaithSkillsDisabled && Faith >= SpiritGifts.Cost(ChosenGift) && (ChosenGift switch
            {
                SpiritGift.WordOfWisdom => false,
                SpiritGift.WordOfKnowledge => knowledgeTurns == 0,
                SpiritGift.Faith => !faithGiftActive,
                SpiritGift.GiftOfHealing => healingTurns == 0,
                SpiritGift.WorkingOfMiracles => !miracleUsed,
                SpiritGift.Prophecy => !prophecyReady,
                SpiritGift.DiscerningSpirits => blockedMove == FearSpecial.None && GiftFearChoices().Count > 0,
                SpiritGift.DiversKindsOfTongues => !capturedOnce && CanCapture(ArmedSpecial),
                SpiritGift.InterpretationOfTongues => interpretation == 0,
                _ => false
            }));

        public bool TryUseWisdom()
        {
            if (!WisdomAvailable) return false;
            wisdomUsed = true;
            PayFaith(SpiritGifts.Cost(ChosenGift));
            return true;
        }

        public bool TryUseProphecy()
        {
            if (!prophecyReady) return false;
            prophecyReady = false;
            return true;
        }

        public string UseGift(int interpretationRoll = 1, FearSpecial block = FearSpecial.None)
        {
            if (!CanUseGift)
                return null;
            if (ChosenGift == SpiritGift.DiscerningSpirits && !GiftFearChoices().Contains(block))
                return null;
            if (miracleActive)
            {
                miracleActive = false;
                return "Miracles dismissed. Maximum Faith restored.";
            }
            int cost = SpiritGifts.Cost(ChosenGift);
            SpendTreasureFaith(cost, reservation: ChosenGift == SpiritGift.WorkingOfMiracles);
            switch (ChosenGift)
            {
                case SpiritGift.WordOfKnowledge: knowledgeTurns = 4; break;
                case SpiritGift.Faith:
                    faithGiftActive = true;
                    if (!IsBoss && ArmedSpecial != FearSpecial.None && !IsGuard(ArmedSpecial))
                        ClearUnresolvedSpecial();
                    break;
                case SpiritGift.GiftOfHealing: healingTurns = 4; break;
                case SpiritGift.WorkingOfMiracles:
                    miracleActive = miracleUsed = true;
                    Faith = Math.Min(Faith, MaxFaith);
                    break;
                case SpiritGift.Prophecy: prophecyReady = true; break;
                case SpiritGift.DiscerningSpirits:
                    blockedMove = block;
                    if (ArmedSpecial == block)
                        ClearUnresolvedSpecial();
                    return $"{FearSpecials.Name(block)} blocked for this encounter.";
                case SpiritGift.DiversKindsOfTongues:
                    capturedOnce = true;
                    capturedMove = ArmedSpecial;
                    capturedBoss = IsBoss;
                    if (capturedMove == FearSpecial.BorrowedFace)
                        TemporaryHealth += 2;
                    ClearUnresolvedSpecial();
                    return $"Captured {FearSpecials.Name(capturedMove)} for the next question.";
                case SpiritGift.InterpretationOfTongues:
                    interpretation = Math.Clamp(interpretationRoll, 1, 4);
                    return $"Received {new[] { "tier-based healing", "50/50", "Double Strike", "Guided Survey" }[interpretation - 1]}.";
            }
            return $"{SpiritGifts.Name(ChosenGift)} active.";
        }

        public int ConsumeGiftTime()
        {
            int credit = captureTimeCredit;
            captureTimeCredit = 0;
            return credit + (capturedMove == FearSpecial.Confusion || capturedMove == FearSpecial.FalseTestimony && capturedBoss
                ? 5 : capturedMove == FearSpecial.Ambush ? 2 : 0);
        }

        private static bool CanCapture(FearSpecial move) =>
            move is not (FearSpecial.ChainSnare or FearSpecial.WaterWave or FearSpecial.GatherDread or FearSpecial.None or FearSpecial.PlayerStunFaith or FearSpecial.PlayerStunItems or FearSpecial.CoverWeakSpot or FearSpecial.BreakConcentration);

        private int CaptureBaseDamage(QuestionDifficulty tier, int roll)
        {
            int damage = QuestionDamage(tier);
            return capturedMove == FearSpecial.Pressure ? damage * 2
                : capturedMove == FearSpecial.ShieldPin && roll < HeroChance("CapturedShieldPin", 50) ? (damage * 3 + 1) / 2 : damage;
        }

        private int CaptureFlatDamage(QuestionDifficulty tier) => capturedMove switch
        {
            FearSpecial.CheapShot => 3,
            FearSpecial.DirtyTricks => heroLevel,
            FearSpecial.VenomArrow or FearSpecial.VenomThorns or FearSpecial.EmberBrand => QuestionDamage(tier),
            FearSpecial.FalseTestimony when capturedBoss => 1,
            FearSpecial.BorrowedFace => 0,
            _ => FearSpecials.StrikeAmount(capturedMove) + FearSpecials.GuardAmount(capturedMove)
        };

        private int CaptureFaith(int award) => capturedMove == FearSpecial.LoadedChoice ? 2 * award
            : (capturedMove == FearSpecial.Shaken || capturedMove == FearSpecial.FalseTestimony && capturedBoss) ? award + 1 : award;

        private void ResolveGiftHit(BoardRun run, QuestionDifficulty tier, int actualDamage)
        {
            int recovery = healingTurns > 0 ? actualDamage : interpretation == 1 ? QuestionDamage(tier)
                : capturedMove == FearSpecial.Renewal ? 4 : 0;
            LastGiftHealing = Math.Clamp(HeroMaxHealth - WarriorHealth, 0, recovery);
            WarriorHealth += LastGiftHealing;
            if (run != null)
            {
                int removed = capturedMove switch
                {
                    FearSpecial.FerociousTaunt => 3, FearSpecial.RallySaboteurs => 2,
                    FearSpecial.Shakedown or FearSpecial.CounterfeitReward or FearSpecial.SplinteringBlow => 1, _ => 0
                };
                if (removed > 0) run.RemoveWorldFear(removed);
                if (capturedMove == FearSpecial.PitchMark || IsFire(capturedMove)) run.PitchMarked = false;
            }
            captureTimeCredit = capturedMove switch
            {
                FearSpecial.PinningShot or FearSpecial.Intimidation or FearSpecial.CutTheSeconds => 2,
                FearSpecial.DreadCry or FearSpecial.CinderHaste or FearSpecial.Urgency => 3, _ => 0
            };
        }

        private void CompleteGiftQuestion(QuestionDifficulty tier)
        {
            if (!binaryQuestion) knowledgeTurns = Math.Max(0, knowledgeTurns - 1);
            healingTurns = Math.Max(0, healingTurns - 1);
            if (interpretation != 3 && !(binaryQuestion && interpretation == 2))
                interpretation = 0;
            bool savedChoiceEffect = binaryQuestion && capturedMove is
                (FearSpecial.FalseCounsel or FearSpecial.Confusion or FearSpecial.FalseTestimony);
            if (!savedChoiceEffect) capturedMove = FearSpecial.None;
            wisdomUsed = false;
            if (!binaryQuestion) prophecyReady = false;
            consecutiveTierCount = answeredAny && lastTier == tier ? consecutiveTierCount + 1 : 1;
            lastTier = tier;
            answeredAny = true;
        }

        private int queuedGiftLock;
        private void CompletePlayerLocks()
        {
            faithLockTurns = Math.Max(0, faithLockTurns - 1);
            itemLockTurns = Math.Max(0, itemLockTurns - 1);
            if (queuedGiftLock == 0)
                return;
            if (LastSpecialUsed == FearSpecial.PlayerStunFaith)
                faithLockTurns = queuedGiftLock;
            else
                itemLockTurns = queuedGiftLock;
            queuedGiftLock = 0;
        }

        private bool IsGuard(FearSpecial move) => move == FearSpecial.EarthRampart || FearSpecials.IsPitchWall(move) || FearSpecials.GuardAmount(move) > 0 || move == FearSpecial.CoverWeakSpot;
    }
}
