using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private Button sustainedButton;
        private Button fieldcraftUpgradeButton;
        private CombatTechnique selectedSustained;

        private static void PositionBattleAction(Button button, int index, int columns)
        {
            var rect = (RectTransform)button.transform;
            float width = 0.92f / columns;
            rect.anchorMin = new Vector2(0.04f + index * width, rect.anchorMin.y);
            rect.anchorMax = new Vector2(0.04f + (index + 1) * width - 0.012f, rect.anchorMax.y);
        }

        private void CreateSustainedControls(RectTransform panel)
        {
            sustainedButton = AddButton("Sustained ability", panel, 0.05f, 0.31f, UseSustainedAbility, 0.045f, 0.24f);
            fieldcraftUpgradeButton = AddButton("Upgrade Fieldcraft", panel, 0.33f, 0.59f,
                () => ActivateSustained(CombatTechnique.ImprovedFieldcraft), 0.045f, 0.24f);
        }

        private void UpdateSustainedControls(bool visible)
        {
            selectedSustained = occupation switch
            {
                HeroOccupation.FutureWarrior when run.HeroLevel >= 2 => CombatTechnique.DoubleStrike,
                HeroOccupation.Archaeologist => CombatTechnique.Fieldcraft,
                HeroOccupation.Minister => CombatTechnique.DivineIntervention,
                _ => CombatTechnique.None
            };
            bool fieldcraft = selectedSustained == CombatTechnique.Fieldcraft;
            bool deactivate = fieldcraft && battle.FieldcraftActive;
            bool show = visible && selectedSustained != CombatTechnique.None;
            sustainedButton.gameObject.SetActive(show);
            fieldcraftUpgradeButton.gameObject.SetActive(visible && fieldcraft && battle.FieldcraftActive && run.HeroLevel >= 4);
            if (!show)
                return;

            var ability = HeroOccupations.SustainedAbility(selectedSustained);
            sustainedButton.interactable = deactivate || battle.CanActivateSustained(selectedSustained);
            string sustainedLabel = deactivate ? "Deactivate Fieldcraft"
                : selectedSustained == CombatTechnique.DoubleStrike && battle.DoubleStrikeActive ? "Double Strike armed"
                : selectedSustained == CombatTechnique.DivineIntervention && battle.InterventionActive ? "Divine Intervention armed"
                : selectedSustained == CombatTechnique.DivineIntervention && battle.InterventionUsed ? "Divine Intervention used"
                : $"{ability.Name}  |  {ability.Cost} Faith";
            SetCommand(sustainedButton, sustainedLabel,
                deactivate ? "Turn off Fieldcraft and restore your Faith capacity." : AbilityDetails(ability, sustainedButton.interactable), "ward");
            fieldcraftUpgradeButton.interactable = battle.CanActivateSustained(CombatTechnique.ImprovedFieldcraft);
            var upgrade = HeroOccupations.SustainedAbility(CombatTechnique.ImprovedFieldcraft);
            SetCommand(fieldcraftUpgradeButton, battle.FieldcraftImproved ? "Fieldcraft upgraded" : "Upgrade Fieldcraft  |  6 Faith",
                AbilityDetails(upgrade, fieldcraftUpgradeButton.interactable), "ward");
        }

        private void UseSustainedAbility()
        {
            if (battle == null)
                return;
            if (selectedSustained == CombatTechnique.Fieldcraft && battle.FieldcraftActive)
            {
                if (battle.TryDeactivateFieldcraft())
                    ShowBattleTurn("Fieldcraft deactivated. Maximum Faith restored.");
                return;
            }
            ActivateSustained(selectedSustained);
        }

        private void ActivateSustained(CombatTechnique technique)
        {
            if (battle == null || !battle.TryActivateSustained(technique))
                return;
            battlePanel.SetActive(false);
            UpdateBattleVitals();
            StartCoroutine(PresentSustained(technique));
        }

        private IEnumerator PresentSustained(CombatTechnique technique)
        {
            yield return battleStage.PowerUp(technique != CombatTechnique.DoubleStrike, technique);
            battleStage.ClearPowerUp();
            ShowBattleTurn($"{TechniqueName(technique)} active. Faith capacity is now {battle.MaxFaith}.");
        }

        private static string TechniqueName(CombatTechnique technique) => technique == CombatTechnique.CallFireDown
            ? "Call Fire Down"
            : HeroOccupations.SustainedAbility(technique).Name;
    }
}
