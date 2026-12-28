using System;
using System.Collections.Generic;
using System.Linq;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        private bool josephWard, usedJoseph, usedSeamless, usedGirdle, girdleReady, piercingSpear;
        private int bleedQuestions;
        internal int EnemyBleedRemaining => bleedQuestions;
        internal int PoulticeRemaining => poulticeRemaining;
        internal int FirstStrikeBonus { get; set; }
        internal Func<bool> LethalTreasure { get; set; }
        internal bool StatusWard { get; set; }
        private bool apronWard;
        private bool RejectStatus => StatusWard || apronWard;

        internal bool CanReactWithApron(BoardRun run) => !ItemsDisabled && !RejectStatus && !IsAngelTrial && Faith >= 6 &&
            GiftFearCost(ArmedSpecial) <= AvailableFear(run) &&
            ArmedSpecial is FearSpecial.Shaken or FearSpecial.EmberBrand or FearSpecial.VenomArrow or FearSpecial.VenomThorns or FearSpecial.PitchMark or
                FearSpecial.FalseTestimony or FearSpecial.Confusion or FearSpecial.Urgency or FearSpecial.Pressure or
                FearSpecial.DirtyTricks or FearSpecial.CounterfeitReward or FearSpecial.WordsOfDoubt or FearSpecial.PlayerStunFaith or FearSpecial.PlayerStunItems or
                FearSpecial.LoadedChoice or FearSpecial.CutTheSeconds or FearSpecial.CinderHaste or FearSpecial.DreadCry;

        internal void ReactWithApron()
        {
            PayFaith(6);
            apronWard = true;
        }

        internal sealed partial class Tactical
        {
            internal bool CanOfferApron=>Defense&&Book!=null&&!Book.ItemsDisabled&&!Book.RejectStatus&&Faith>=6&&
                Pending.Any(foe=>foe.Plan is Move.Curse or Move.Taunt or Move.Haste||
                    foe.Card.IsPickpocket&&PilfererDisruption(foe.Power));
        }

        internal int WeakenBeforeFight(int amount)
        {
            int damage = Math.Max(0, Math.Min(EnemyHealth - 1, amount));
            EnemyHealth -= damage;
            SpendTreasureFaith(6);
            return damage;
        }
        internal bool BlessedAttacks { get; private set; }
        internal bool GroveSpirit { get; set; }
        internal int SpiritResisted { get; private set; }
        internal bool JosephWard => josephWard;
        internal bool PiercingSpear => piercingSpear;
        internal double BonusTreasureSeconds => girdleReady ? 10 : 0;

        internal List<(string Name, Action Clear)> HarmfulStatuses(BoardRun run)
        {
            var statuses = new List<(string, Action)>();
            if(PilfererEffect!=FearSpecial.None)statuses.Add((PilfererStatus,()=>PilfererEffect=FearSpecial.None));
            if(statusFormation?.Taunter!=null)statuses.Add(("Taunted",statusFormation.ClearTaunt));
            if(statusFormation?.Hero.Curse>0)statuses.Add(("Cursed",()=>statusFormation.Hero.Curse=0));
            if (ShockRank > 0) statuses.Add(("Shocked", () => ShockRank = 0));
            if (ChillRate > 0) statuses.Add(("Chilled", () => ChillRate = 0));
            if (Netted) statuses.Add(("Cargo net", () => Netted = false));
            if (AshCovered) statuses.Add(("Ash", () => AshCovered = false));
            if (WorldSlowed) statuses.Add(("Slowed", () => WorldSlowed = false));
            if (HasExposure) statuses.Add(("Environmental exposure", () => CleanseExposure(true)));
            if (ShakenQuestions > 0) statuses.Add(("Shaken", () => ShakenQuestions = 0));
            if (Burning) statuses.Add(("Burning", () => Burning = false));
            if (Poisoned) statuses.Add(("Poisoned", () => Poisoned = false));
            if (!PitchSuppressed && run?.PitchMarked == true) statuses.Add(("Pitch Mark", () => PitchSuppressed = true));
            if (QuestionEffect != FearSpecial.None)
                statuses.Add((FearSpecials.Name(QuestionEffect), () => QuestionEffect = FearSpecial.None));
            if (LockedFaithAbility != null)
                statuses.Add(($"Locked {LockedFaithAbility}", () => LockedFaithAbility = null));
            return statuses;
        }

        internal void ReceiveTreasureHealing(int hp) =>
            WarriorHealth = Math.Min(HeroMaxHealth, WarriorHealth + hp);

        internal void SpendTreasureFaith(int cost, bool reservation = false)
        {
            if (reservation) Faith -= cost;
            else PayFaith(cost);
            immediateFaithSpent += cost;
            if (CommittedFaith == 0)
                Turn = NextTurn();
        }

        private bool CanUseNewTreasure(Treasure item, BoardRun run) => !IsAngelTrial && (item switch
        {
            Treasure.HolyOil => !BlessedAttacks,
            Treasure.ElishaOil => !BlessedAttacks || Faith < MaxFaith,
            Treasure.BrassSerpent => Faith >= 4 && HasCloakTarget(run),
            Treasure.PaulHandkerchief => Faith >= 6 && HasCloakTarget(run),
            Treasure.SeamlessCoat => Faith >= 14 && !usedSeamless,
            Treasure.JosephCoat => josephWard || Faith >= 14 && !usedJoseph,
            Treasure.ElijahGirdle => Faith >= 14 && !usedGirdle && !TimeTreasureReady,
            Treasure.GoliathSword => Faith >= 10 && bleedQuestions == 0,
            Treasure.PiercingSpear => !piercingSpear && !EnemyAction && CommittedFaith==0,
            _ => false
        });

        private void UseNewTreasure(Treasure item, BoardRun run, Random random, int? healingRoll)
        {
            switch (item)
            {
                case Treasure.HolyOil:
                case Treasure.ElishaOil:
                    BlessedAttacks = true;
                    if (item == Treasure.ElishaOil) Faith = MaxFaith;
                    if (CommittedFaith == 0) Turn = NextTurn();
                    break;
                case Treasure.BrassSerpent:
                    var serpentTargets = HarmfulStatuses(run);
                    serpentTargets[HasExposure ? serpentTargets.FindIndex(s => s.Name == "Environmental exposure") : random.Next(serpentTargets.Count)].Clear();
                    SpendTreasureFaith(4);
                    break;
                case Treasure.PaulHandkerchief:
                    var handkerchiefTargets = HarmfulStatuses(run);
                    for (int i = 0; i < Math.Min(2, handkerchiefTargets.Count); i++)
                        handkerchiefTargets[i].Clear();
                    ReceiveTreasureHealing(healingRoll ?? random.Next(1, 7));
                    SpendTreasureFaith(6);
                    break;
                case Treasure.SeamlessCoat:
                    TemporaryHealth = Math.Max(TemporaryHealth, 10);
                    usedSeamless = true;
                    SpendTreasureFaith(14);
                    break;
                case Treasure.JosephCoat:
                    josephWard = !josephWard;
                    if (josephWard)
                    {
                        usedJoseph = true;
                        SpendTreasureFaith(14);
                    }
                    break;
                case Treasure.ElijahGirdle:
                    usedGirdle = girdleReady = true;
                    SpendTreasureFaith(14);
                    break;
                case Treasure.GoliathSword:
                    bleedQuestions = 4;
                    SpendTreasureFaith(10);
                    break;
                case Treasure.PiercingSpear:
                    piercingSpear = true;
                    break;
            }
        }

        internal IEnumerable<(string Name, string Detail)> DescribeHeroEffects()
        {
            if (ShakenQuestions > 0) yield return ("Shaken", $"Faith drains into enemy Fear for {ShakenQuestions} more questions.");
            if (Burning) yield return ("Burning", $"Lose {activeBurnDamage} HP on a round when it stays lit. A correct {(BurningTier == QuestionDifficulty.VeryHard ? "Very Hard" : BurningTier.ToString())} or higher answer can extinguish it.");
            if (Poisoned) yield return ("Poisoned", $"Adds {PoisonDamage} HP of damage on a miss. A status cure can remove it.");
            if (LockedFaithAbility != null) yield return ("Faith ability locked", $"{LockedFaithAbility} is locked for the current turn.");
            if (QuestionEffect != FearSpecial.None)
                yield return (FearSpecials.Name(QuestionEffect), "Enemy Fear effect affecting the current or next question.");
            if (TimerPenalty != 0)
                yield return ("Question timer modifier", $"{-TimerPenalty:+0;-0}s to the question timer.");
            if (TemporaryHealth > 0) yield return ("Temporary health", $"{TemporaryHealth} HP remaining. Expires when combat ends.");
            if (PendingDamage > 0) yield return ("Incoming hit", $"{PendingDamage} HP awaiting the defense decision.");
            if (CommittedFaith > 0) yield return ("Faith committed", $"{CommittedFaith} Faith spent on the current attack.");
            if (DoubleStrikeActive) yield return ("Double Strike", "Reserves 8 maximum Faith until it triggers or combat ends.");
            if (FieldcraftActive) yield return (FieldcraftImproved ? "Improved Fieldcraft" : "Fieldcraft",
                $"Reserves {(FieldcraftImproved ? 9 : 3)} maximum Faith until destroyed or combat ends.");
            if (InterventionActive) yield return ("Divine Intervention", "Reserves 4 maximum Faith. Lasts until a lethal hit or combat ends.");
            if (hedgeReady) yield return ("Hedge of Protection", "Blocks up to 1 HP on the next eligible hit.");
            if (stoneReady) yield return ("David’s Smooth Stone", "Adds 2 damage on the next correct answer.");
            if (bookmarkReady) yield return ("Scribe’s Bookmark", "Hides one incorrect choice on the next question.");
            if (HalvesChoices) yield return ("Discernment II", "Leaves two choices on the next question.");
            if (FirstStrikeBonus > 0) yield return ("Samson’s Jawbone", $"+{FirstStrikeBonus} damage on the first successful hit.");
            if (josephWard) yield return ("Joseph’s Coat", "Absorbs one damage event. Faith gain is suspended until it triggers or is turned off.");
            if (piercingSpear) yield return ("Piercing spear", "One-use charge: +2 Strike and bypass Guard, soak and protective wards on the next offensive attack. Incorrect answers consume the charge. No Faith reservation.");
            if (girdleReady) yield return ("Elijah’s Girdle", "Adds 10 seconds to the next question.");
            if (poulticeRemaining > 0) yield return ("Lump of Figs", $"{poulticeRemaining} HP remaining. Restores health over up to four questions and pays out any remaining HP on victory.");
            if (bleedQuestions > 0) yield return ("Goliath’s Sword", $"Enemy takes 1 unblockable damage for {bleedQuestions} more questions.");
        }

        private void ResolveTreasureQuestion()
        {
            girdleReady = false;
            apronWard = false;
            if (bleedQuestions > 0 && WarriorHealth > 0)
            {
                bleedQuestions--;
                EnemyHealth = Math.Max(0, EnemyHealth - 1);
            }
            ResolvePoultice();
        }

        internal int ApplyTacticalTreasureProtection(int damage)
        {
            if(damage<=0)return damage;
            if(josephWard){josephWard=false;return 0;}
            if(hedgeReady){hedgeReady=false;damage--;}
            int absorbed=Math.Min(damage,TemporaryHealth);
            TemporaryHealth-=absorbed;
            return damage-absorbed;
        }
    }
}
