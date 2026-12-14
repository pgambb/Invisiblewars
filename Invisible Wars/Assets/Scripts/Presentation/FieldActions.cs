using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private Button fieldActionButton;
        private GameObject fieldActionPanel;
        private TMP_Text fieldActionDetails;
        private Button fieldSearchButton;
        private Button fieldRestButton;
        private Button fieldGearButton;
        private Button fieldCamouflageButton;
        private bool useCampingGear;
        private bool useCamouflage;
        private bool restInterception;
        private BoardCampsite campsite;

        private int BoardFaithReservation => (boardEffects.Boon == BoardBoon.BuddingRod ? 4 : 0) + (robeActive ? 6 : 0);
        private readonly System.Collections.Generic.HashSet<string> leadershipVictories = new();
        private int FaithCapacityBonus => faithBlessing + leadershipVictories.Count;
        private int BoardMaxFaith => HeroOccupations.MaxFaith(occupation, run.HeroLevel) + FaithCapacityBonus - BoardFaithReservation;
        private bool CanBenefitFromRest => warriorHealth < HeroMaxHealth || warriorFaith < BoardMaxFaith;
        private bool CanUseCampingGear => !run.CampingGearUsed && treasures.Count(Treasure.CampingGear) > 0;
        private bool CanUseCamouflage => treasures.Count(Treasure.Camouflage) > 0;

        private void CreateFieldActions(Transform screen, RectTransform dock)
        {
            fieldActionButton = AddButton("Search / Rest", dock, 0.02f, 0.185f, OpenFieldActions, 1.07f, 1.51f);
            RpgUi.Icon(fieldActionButton, "pouch");
            fieldActionButton.gameObject.SetActive(false);

            var overlay = AddPanel("Field Actions", screen, Vector2.zero, Vector2.one);
            overlay.GetComponent<Image>().color = new Color32(14, 10, 9, 156);
            fieldActionPanel = overlay.gameObject;
            var panel = AddPanel("Field Actions Window", overlay, new Vector2(0.23f, 0.22f), new Vector2(0.77f, 0.79f));
            RpgUi.Frame(panel, RpgUi.Gold);
            var heading = AddText("Field Actions Heading", panel, new Vector2(0.06f, 0.84f), new Vector2(0.94f, 0.97f));
            heading.text = "Search or Rest";
            heading.color = RpgUi.Gold;
            heading.fontSizeMax = 30f;
            fieldActionDetails = AddText("Field Action Details", panel, new Vector2(0.07f, 0.50f), new Vector2(0.93f, 0.82f));
            fieldActionDetails.fontSizeMax = 19f;
            fieldGearButton = AddButton("Camping Gear", panel, 0.07f, 0.48f, ToggleCampingGear, 0.35f, 0.47f);
            fieldCamouflageButton = AddButton("Camouflage", panel, 0.52f, 0.93f, ToggleCamouflage, 0.35f, 0.47f);
            fieldSearchButton = AddButton("Search · 4 Faith", panel, 0.07f, 0.48f, SearchField, 0.20f, 0.32f);
            fieldRestButton = AddButton("Rest", panel, 0.52f, 0.93f, StartFieldRest, 0.20f, 0.32f);
            RpgUi.StyleButton(fieldRestButton, primary: true);
            AddButton("Back", panel, 0.31f, 0.69f, CloseFieldActions, 0.05f, 0.16f);
            fieldActionPanel.SetActive(false);
        }

        private void UpdateFieldActions()
        {
            if (fieldActionButton != null)
                fieldActionButton.gameObject.SetActive(!moving && (run.CanSearch || (run.CanRest && CanBenefitFromRest)));
        }

        private void OpenFieldActions()
        {
            if (moving || MenuIsOpen || !boardPanel.activeInHierarchy || !(run.CanSearch || run.CanRest))
                return;
            useCampingGear = false;
            useCamouflage = false;
            boardPanel.SetActive(false);
            fieldActionPanel.SetActive(true);
            RefreshFieldActions();
        }

        private void CloseFieldActions()
        {
            if (!fieldActionPanel.activeSelf)
                return;
            fieldActionPanel.SetActive(false);
            boardPanel.SetActive(true);
            UpdateControls();
            var focus = fieldActionButton.gameObject.activeInHierarchy ? fieldActionButton : rollButton;
            EventSystem.current?.SetSelectedGameObject(focus.gameObject);
        }

        private void RefreshFieldActions()
        {
            useCampingGear &= CanUseCampingGear;
            useCamouflage &= CanUseCamouflage;
            fieldGearButton.interactable = run.CanRest && CanBenefitFromRest && CanUseCampingGear;
            fieldCamouflageButton.interactable = run.CanRest && CanBenefitFromRest && CanUseCamouflage;
            fieldGearButton.GetComponentInChildren<TMP_Text>().text = useCampingGear ? "Camping Gear: On" :
                run.CampingGearUsed ? "Camping Gear used here" : "Camping Gear: Off";
            fieldCamouflageButton.GetComponentInChildren<TMP_Text>().text =
                $"Camouflage: {(useCamouflage ? "On" : "Off")} ({treasures.Count(Treasure.Camouflage)})";
            fieldSearchButton.interactable = run.CanSearch && warriorFaith >= BoardRun.SearchFaithCost;
            fieldRestButton.interactable = run.CanRest && CanBenefitFromRest;
            int recovery = useCampingGear ? 2 : 1;
            fieldActionDetails.text =
                $"Search: {(run.CanSearch ? $"{campaignLoot.SearchChance}% + 1d{(boardEffects.Bane == BoardBane.TangledTrails ? 4 : 8)} · {BoardRun.SearchFaithCost} Faith" : "Already searched here")}\n" +
                $"Rest: up to {recovery} HP and {recovery} Faith · {run.RestsLeft}/{BoardRun.RestLimit} rests left\n" +
                (useCamouflage ? "Camouflage keeps patrols in place." : "A patrol can interrupt a rest before you recover.") +
                "\nEither action adds 1 world Fear.";
        }

        private void ToggleCampingGear()
        {
            useCampingGear = !useCampingGear;
            RefreshFieldActions();
        }

        private void ToggleCamouflage()
        {
            useCamouflage = !useCamouflage;
            RefreshFieldActions();
        }

        private void SearchField()
        {
            if (MenuIsOpen || !fieldActionPanel.activeSelf || warriorFaith < BoardRun.SearchFaithCost || !run.TrySearch())
                return;
            PayBoardFaith(BoardRun.SearchFaithCost);
            fieldActionPanel.SetActive(false);
            var result = campaignLoot.RollSearch(Random.Range(1, boardEffects.Bane == BoardBane.TangledTrails ? 5 : 9), Random.Range(0, 100));
            string summary = $"Search voucher +{result.Voucher} | Rolled at {result.Chance}%.";
            if (result.Found)
                ShowItemReward(CampaignLoot.Draw(LootSource.Search, Random.Range(0, 100), Random.Range(0, 100)), summary);
            else
                ResumeBoard(summary + " No treasure. Voucher carried forward.");
        }

        private void StartFieldRest()
        {
            if (moving || MenuIsOpen || !fieldActionPanel.activeSelf || !run.CanRest || !CanBenefitFromRest)
                return;
            bool hasGear = useCampingGear && CanUseCampingGear;
            bool camouflaged = useCamouflage && treasures.TryConsume(Treasure.Camouflage);
            fieldActionPanel.SetActive(false);
            boardPanel.SetActive(true);
            StartCoroutine(RestInField(hasGear, camouflaged));
        }

        private IEnumerator RestInField(bool hasGear, bool camouflaged)
        {
            moving = true;
            UpdateControls();

            if (hasGear)
            {
                if (campsite == null)
                    campsite = gameObject.AddComponent<BoardCampsite>();
                campsite.PlaceBeside(hero.position, boardCamera);
                message.text = "Setting up camp...";
                yield return campsite.Animate(raising: true, () => MenuIsOpen);
                const float holdSeconds = 5f;
                for (float elapsed = 0f; elapsed < holdSeconds; elapsed += MenuIsOpen ? 0f : Time.unscaledDeltaTime)
                {
                    message.text = $"Resting at camp · {Mathf.CeilToInt(holdSeconds - elapsed)}s";
                    yield return null;
                }
            }

            while (MenuIsOpen)
                yield return null;
            bool started = run.TryRest(camouflaged, out var interruption);
            UpdateControls();
            if (started && !camouflaged)
            {
                message.text = "Patrols are moving...";
                yield return boardActors.MovePatrols();
            }
            if (hasGear)
            {
                message.text = interruption == null ? "Packing up camp..." : "A patrol spotted the camp!";
                yield return campsite.Animate(raising: false, () => MenuIsOpen);
            }
            while (MenuIsOpen)
                yield return null;

            moving = false;
            if (interruption != null)
            {
                restInterception = true;
                StartBattle(interruption);
                yield break;
            }
            if (!started)
            {
                ResumeBoard("There are no rests left here.");
                yield break;
            }

            if (hasGear)
                run.UseCampingGear();
            int recovery = hasGear ? 2 : 1;
            int healed = Mathf.Min(recovery, HeroMaxHealth - warriorHealth);
            int faith = Mathf.Min(recovery, BoardMaxFaith - warriorFaith);
            warriorHealth += healed;
            warriorFaith += faith;
            string result = $"Rested: +{healed} HP, +{faith} Faith.";
            if (camouflaged)
                result += " Camouflage kept patrols still.";
            if (!run.CanRest)
                result += " No rests left on this landing.";
            ResumeBoard(result);
            if (hasGear)
                PlayItemRecovery(healed, faith);
        }
    }
}
