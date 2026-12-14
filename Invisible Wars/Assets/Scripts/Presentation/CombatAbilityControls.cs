using System.Collections;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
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
