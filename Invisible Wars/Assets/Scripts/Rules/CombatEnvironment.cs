using System;
using System.Collections.Generic;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal FearSpecial EnvironmentMove { get; private set; }
        private readonly HashSet<FearSpecial> dispelledFields = new();
        internal int ColdPercent { get; private set; }
        internal int PitchQuestions { get; private set; }
        internal int ShelterQuestions { get; private set; }
        internal int ShelterPoints { get; private set; }
        internal bool Believing { get; private set; }
        private double heat;
        private bool furnaceTick;
        internal string FieldResult { get; private set; }
        internal bool WorldSlowed, Netted, AshCovered;
        internal int ShockRank, ChillRate;
        private int pendingShock;
        internal string SkyCondition => ShockRank > 0 ? (ShockRank == 2 ? "Shocked: Hard and Very Hard locked" : "Shocked: Very Hard locked") :
            ChillRate > 0 ? $"Chilled: timer +{ChillRate}%" : Netted ? "Netted: next close attack held" : AshCovered ? "Ash: next attack earns no Faith" : "";

        internal int TimerAcceleration => Math.Max(Math.Max(Math.Max(ChillRate,PilfererPressureActive && PilfererEffect==FearSpecial.CutTheSeconds?20:0), WorldSlowed || PitchQuestions > 0 ? 20 : 0),
            ColdPercent >= 100 ? 30 : ColdPercent >= 75 ? 20 : ColdPercent >= 50 ? 10 : 0);
        internal string WeatherDefense => Occupation switch {
            HeroOccupation.Minister => "I Believe", HeroOccupation.BibleScholar => "Adapt",
            HeroOccupation.FutureWarrior => "Quench", HeroOccupation.ProdigalSon => "Endure", _ => "Prayer Shawl" };
        internal int WeatherCost => Occupation switch {
            HeroOccupation.Minister => 8, HeroOccupation.BibleScholar or HeroOccupation.FutureWarrior => 4, _ => 3 };
        internal bool CanWeatherDefense => heroLevel >= 8 && CanUseCombatUtility && Journey == JourneyQuiz.None &&
            (Believing || !FaithSkillsDisabled && Faith >= WeatherCost && ShelterPoints < WeatherCost);
        internal string UseWeatherDefense()
        {
            if (!CanWeatherDefense) return null;
            if (Believing) { Believing = false; return "I Believe released."; }
            if (Occupation == HeroOccupation.Minister) Believing = true;
            else ShelterPoints = WeatherCost;
            SpendTreasureFaith(WeatherCost, reservation: Believing);
            return WeatherDefense + " active.";
        }
        internal bool Waterlogged { get; private set; }
        internal bool HasExposure => EnvironmentMove != FearSpecial.None || ColdPercent > 0 || PitchQuestions > 0;
        internal string FieldStatus {
            get {
                var parts = new List<string>();
                if (EnvironmentMove == FearSpecial.FieryFurnace)
                    parts.Add(furnaceTick ? "Furnace pulse" : $"Furnace: {Math.Ceiling(12 - heat)}s to heat");
                if (EnvironmentMove == FearSpecial.DeepFreeze) parts.Add("Deep Freeze");
                if (ColdPercent > 0) parts.Add($"Cold {ColdPercent}%");
                if (PitchQuestions > 0) parts.Add($"{(Waterlogged ? "Waterlogged" : "Pitch")}: {PitchQuestions} questions");
                if (SkyCondition.Length > 0) parts.Add(SkyCondition);
                if (TimerAcceleration > 0) parts.Add($"Timer +{TimerAcceleration}%");
                if (ShelterQuestions > 0) parts.Add($"Sheltered: {ShelterQuestions}");
                if (Believing || ShelterPoints > 0) parts.Add(Believing ? WeatherDefense : $"{WeatherDefense}: {ShelterPoints}");
                return string.Join(" | ", parts);
            }
        }
        internal static bool IsField(FearSpecial move) => move is FearSpecial.FieryFurnace or FearSpecial.DeepFreeze;
        internal bool CanRaiseField(FearSpecial move) => EnvironmentMove == FearSpecial.None && !dispelledFields.Contains(move);
        internal bool CountExposure(double seconds)
        {
            if (EnvironmentMove != FearSpecial.FieryFurnace || ShelterQuestions > 0 || Believing || furnaceTick || seconds <= 0 || IsFinished) return false;
            heat += seconds;
            if (heat < 12) return false;
            heat = Math.Min(heat - 12, 11.999);
            furnaceTick = true;
            if (ProtectEnvironment()) FieldResult = "Furnace pulse blocked.";
            else if ((AbsorbArmor?.Invoke(1, ChestResistance.Burn) ?? (Resistance == ChestResistance.Burn ? 1 : 0)) > 0) FieldResult = "Burn resisted (0 HP).";
            else
            {
                int before = WarriorHealth;
                TakeDamage(1, ongoing:true);
                FieldResult = $"Furnace: lost {before-WarriorHealth} HP.";
                if (WarriorHealth == 0) { Turn = NextTurn(); EndSustainedOnFinish(); }
            }
            return true;
        }
        private bool ProtectEnvironment()
        {
            if (ShelterQuestions > 0 || Believing || RejectStatus) return true;
            if (ShelterPoints <= 0) return false;
            ShelterPoints--;
            return true;
        }
        private void ResolveEnvironment(bool coldWasActive, bool pitchWasActive)
        {
            if (!furnaceTick) FieldResult = null;
            if (EnemyHealth > 0 && WarriorHealth > 0)
            {
                bool coldStrike = LastSpecialUsed == FearSpecial.FrostGale && LastSpecialDamage > 0 && LastDefendBlock < LastSpecialDamage;
                if (coldStrike && !RejectStatus) ColdPercent = Math.Min(100,ColdPercent + 25);
                else if (coldWasActive && !ProtectEnvironment()) ColdPercent = Math.Min(100,ColdPercent + 10);
            }
            furnaceTick = false;
            if (pitchWasActive && LastSpecialUsed is not (FearSpecial.Undertow or FearSpecial.BrineMist)) PitchQuestions--;
            if (ShelterQuestions > 0) ShelterQuestions--;
        }
        internal bool CanCleanseExposure => (HasExposure || WorldSlowed || SkyCondition.Length > 0) && CanUseCombatUtility && !FaithSkillsDisabled &&
            Knows(AdvancedSkill.Deliverance) && Faith >= 4;
        internal string DeliverFromExposure()
        {
            if (!CanCleanseExposure) return null;
            SpendTreasureFaith(4);
            CleanseExposure(false);
            NoteStatusCured();
            return "Exposure cleared.";
        }
        private void CleanseExposure(bool treasure)
        {
            ColdPercent = PitchQuestions = 0;
            heat = 0; furnaceTick = false;
            if (EnvironmentMove == FearSpecial.None) return;
            if (treasure) { dispelledFields.Add(EnvironmentMove); EnvironmentMove = FearSpecial.None; ShelterQuestions = 0; }
            else ShelterQuestions = 2;
        }
    }
}
