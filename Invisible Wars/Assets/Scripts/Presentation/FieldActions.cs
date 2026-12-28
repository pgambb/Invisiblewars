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
        private Button prayerButton, fastingButton, altarButton;
        private enum RecoveryAction { Rest, Prayer, Fast }
        private bool altarQuestion, altarDefense;
        private BoardCampsite altarArt;
        private float altarLossNoticeUntil;
        private Button fieldGearButton;
        private Button fieldCamouflageButton;
        private Treasure? SelectedTent => treasures.ActiveTent;
        private static readonly Treasure[] Tents={Treasure.CampingGear,Treasure.MediumCampingGear,Treasure.LargeCampingGear};
        private bool useCamouflage;
        private bool restInterception;
        private BoardCampsite campsite;

        private int BoardFaithReservation => (boardEffects.Boon == BoardBoon.BuddingRod ? 4 : 0) + (robeActive ? 6 : 0);
        private readonly System.Collections.Generic.HashSet<string> leadershipVictories = new();
        private int FaithCapacityBonus => faithBlessing + leadershipVictories.Count;
        private int BaseBoardFaith => Mathf.Max(0, HeroOccupations.MaxFaith(occupation, run.HeroLevel) + FaithCapacityBonus - BoardFaithReservation);
        private int BoardMaxFaith => occupation == HeroOccupation.ProdigalSon ? Mathf.Max(warriorFaith, BaseBoardFaith) : BaseBoardFaith;
        private bool CanBenefitFromRest => warriorHealth < HeroMaxHealth || warriorFaith < BoardMaxFaith;
        private bool CanUseCampingGear => !run.CampingGearUsed && System.Array.Exists(Tents,t=>treasures.Count(t)>0);
        private bool CanUseCamouflage => treasures.Count(Treasure.Camouflage) > 0;

        private void CreateFieldActions(Transform screen, RectTransform dock)
        {
            fieldActionButton = AddButton("Search / Rest", dock, 0.02f, 0.185f, OpenFieldActions, 1.07f, 1.51f);
            RpgUi.Icon(fieldActionButton, "pouch");
            fieldActionButton.gameObject.SetActive(false);

            var overlay = AddPanel("Field Actions", screen, Vector2.zero, Vector2.one);
            overlay.GetComponent<Image>().color = new Color32(14, 10, 9, 156);
            fieldActionPanel = overlay.gameObject;
            var panel = AddPanel("Field Actions Window", overlay, new Vector2(0.21f, 0.12f), new Vector2(0.79f, 0.88f));
            RpgUi.Frame(panel, RpgUi.Gold);
            var heading = AddText("Field Actions Heading", panel, new Vector2(0.06f, 0.84f), new Vector2(0.94f, 0.97f));
            heading.text = "Search or Rest";
            heading.color = RpgUi.Gold;
            heading.fontSizeMax = 30f;
            fieldActionDetails = AddText("Field Action Details", panel, new Vector2(0.07f, 0.58f), new Vector2(0.93f, 0.82f));
            fieldActionDetails.fontSizeMax = 19f;
            fieldGearButton = AddButton("Camping Gear", panel, 0.07f, 0.48f, ToggleCampingGear, 0.46f, 0.56f);
            fieldCamouflageButton = AddButton("Camouflage", panel, 0.52f, 0.93f, ToggleCamouflage, 0.46f, 0.56f);
            fieldSearchButton = AddButton("Search · 4 Faith", panel, 0.07f, 0.48f, SearchField, 0.34f, 0.44f);
            fieldRestButton = AddButton("Rest", panel, 0.52f, 0.93f, StartFieldRest, 0.34f, 0.44f);
            RpgUi.StyleButton(fieldRestButton, primary: true);
            prayerButton = AddButton("Prayer Time · +2 Faith", panel, .07f, .48f, () => StartRecovery(RecoveryAction.Prayer), .22f, .32f);
            fastingButton = AddButton("Fast · trade 1d4 HP for Faith", panel, .52f, .93f, () => StartRecovery(RecoveryAction.Fast), .22f, .32f);
            altarButton = AddButton("Build altar", panel, .07f, .70f, StartAltarDay, .07f, .18f);
            AddButton("Back", panel, .73f, .93f, CloseFieldActions, .07f, .18f);
            fieldActionPanel.SetActive(false);
        }

        private void UpdateFieldActions()
        {
            if (fieldActionButton != null)
                fieldActionButton.gameObject.SetActive(!moving && (run.CanSearch || run.CanRest || CanOfferAltar));
        }

        private void OpenFieldActions()
        {
            if (moving || MenuIsOpen || !boardPanel.activeInHierarchy || !(run.CanSearch || run.CanRest || CanOfferAltar))
                return;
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
            useCamouflage &= CanUseCamouflage;
            fieldGearButton.interactable = run.CanRest && CanBenefitFromRest && CanUseCampingGear;
            fieldCamouflageButton.interactable = run.CanRest && CanBenefitFromRest && CanUseCamouflage;
            fieldGearButton.GetComponentInChildren<TMP_Text>().text = run.CampingGearUsed ? "Tent used here" :
                SelectedTent is Treasure tent ? $"{TreasureInventory.Name(tent)} · {TreasureInventory.CampPercent(tent)}%" : "Camping Gear: Off";
            fieldCamouflageButton.GetComponentInChildren<TMP_Text>().text =
                $"Camouflage: {(useCamouflage ? "On" : "Off")} ({treasures.Count(Treasure.Camouflage)})";
            fieldSearchButton.interactable = run.CanSearch && warriorFaith >= BoardRun.SearchFaithCost;
            fieldRestButton.interactable = run.CanRest && CanBenefitFromRest;
            prayerButton.interactable = run.CanRest;
            fastingButton.interactable = prayerButton.interactable && warriorFaith < BoardMaxFaith && warriorHealth > 1;
            altarButton.interactable = CanOfferAltar && warriorFaith >= (run.AltarStages == 0 ? 4 : 1)
                && AltarQuestionsAvailable();
            altarButton.GetComponentInChildren<TMP_Text>().text = run.AltarStanding ? $"Repair altar · {run.AltarHp}/12 HP · 1 Faith" : run.AltarStages > 0
                ? $"Continue altar · {run.AltarStages * 25}% · 1 Faith" : "Build altar · stone + 4 Faith over 4 days";
            var previewTent = CanUseCampingGear ? SelectedTent : null;
            int hpGain=Mathf.Min(HeroMaxHealth-warriorHealth,TreasureInventory.CampRecovery(previewTent,HeroMaxHealth));
            int faithGain=Mathf.Min(BoardMaxFaith-warriorFaith,TreasureInventory.CampRecovery(previewTent,BoardMaxFaith));
            fieldActionDetails.text =
                (BoardRun.UsesExploration(chapter) && run.RemainingSteps > 0 ? $"Moves left: {run.RemainingSteps}. Taking an action ends this turn.\n" : "") +
                $"Search: {(run.CanSearch ? $"{campaignLoot.SearchChance}% + 1d{(boardEffects.Bane == BoardBane.TangledTrails ? 4 : 8)} · {BoardRun.SearchFaithCost} Faith" : "Already searched here")}\n" +
                $"Rest: up to {hpGain} HP and {faithGain} Faith · {run.RestsLeft}/{BoardRun.RestLimit} rests left\n" +
                (useCamouflage ? "Camouflage keeps patrols in place." : "A patrol can interrupt a rest before you recover.") +
                (BoardRun.UsesExploration(chapter) ? "\nSearch, prayer or fast: 1 hour. Rest: 4 hours. Tent: 8 hours. Fear per hour: 1, or 2 at night. Prayer prevents this and removes Fear equal to Faith restored." : "\nEach action adds 1 World Fear. Camping Gear improves ordinary rest.");
        }

        private bool CanOfferAltar => run.CanBuildAltar && (run.AltarStages > 0 || treasures.Count(Treasure.SmoothStone) > 0);

        private bool AltarQuestionsAvailable()
        {
            for (int day = Mathf.Min(3, run.AltarStages); day < 4; day++)
                if (BoardQuestionCountAt((QuestionDifficulty)day) == 0) return false;
            return true;
        }

        private void StartAltarDay()
        {
            if (MenuIsOpen || !fieldActionPanel.activeSelf || !CanOfferAltar) return;
            bool first = run.AltarStages == 0;
            if (warriorFaith < (first ? 4 : 1) || !AltarQuestionsAvailable()) return;
            if (first)
            {
                fieldActionPanel.SetActive(false);
                OpenBoardConfirmation("Build an altar here? Spend David’s Smooth Stone now and 1 Faith each day. Answer four questions from Easy to Very Hard. A wrong answer or leaving early collapses it. Patrols can attack each day.",
                    () => CommitAltarDay(true), () => { fieldActionPanel.SetActive(true); RefreshFieldActions(); });
                return;
            }
            CommitAltarDay(false);
        }

        private void CommitAltarDay(bool first)
        {
            if (DeferForVolley(() => CommitAltarDay(first))) return;
            if (BoardRun.UsesExploration(chapter) && TryLandOnTrap(endingTurn: true)) return;
            var question = DrawBoardQuestion((QuestionDifficulty)Mathf.Min(3, run.AltarStages));
            if (question == null) { CloseFieldActions(); ResumeBoard("No unused question remains for this altar stage."); return; }
            if (first && !treasures.TryConsume(Treasure.SmoothStone)) return;
            PayBoardFaith(1);
            run.SpendFieldDay();
            fieldActionPanel.SetActive(false);
            altarQuestion = true;
            OpenQuestion(question);
        }

        private string RecordAltarAnswer(bool correct)
        {
            bool repair = run.AltarStanding;
            run.FinishAltarQuestion(correct);
            if (repair) return $"Altar {run.AltarHp}/12 HP.";
            return correct ? $"Altar construction {run.AltarStages * 25}%." : "The altar fell. The stone and spent Faith are lost.";
        }

        private IEnumerator FinishAltarDay()
        {
            boardPanel.SetActive(true);
            moving = true;
            UpdateControls();
            if (run.AltarStages > 0)
            {
                if (altarArt == null) altarArt = gameObject.AddComponent<BoardCampsite>();
                yield return altarArt.PlaceAltarStone(hero, run.AltarStages, reduceStoryMotion, () => MenuIsOpen);
            }
            SyncAltar();
            var interruption = run.MoveFieldPatrols(false);
            if (!run.SkipFieldPatrol) yield return PresentPatrolMove();
            while (MenuIsOpen) yield return null;
            moving = false;
            if (interruption != null)
            {
                altarDefense = run.AltarStages > 0;
                restInterception = true;
                StartBattle(interruption);
                yield break;
            }
            ResumeBoard(run.AltarStanding ? $"Altar {run.AltarHp}/12 HP. Converts up to {run.AltarDrain} World Fear per turn."
                : run.AltarStages > 0 ? $"Altar {run.AltarStages * 25}% complete. Choose Search / Rest to continue."
                : "The altar collapsed.");
        }

        private IEnumerator PresentPatrolMove()
        {
            if (run.Encounters.TakeAltarWarning())
            {
                message.text = "A chariot has spotted your altar!";
                yield return WaitWhilePlaying(1.1f);
            }
            yield return boardActors.MovePatrols();
            yield return PresentIdolPhase();
            if (boardEffects.AltarProtection && !run.AltarStanding && altarArt != null &&
                run.Encounters.At(run.AltarSpace) is BoardEncounter patrol)
            {
                message.text = "A patrol kicks over your altar!";
                yield return boardActors.KickAltar(patrol, altarArt, reduceStoryMotion);
            }
            SyncAltar();
        }

        private void SyncAltar()
        {
            if (boardEffects.AltarProtection && !run.AltarStanding)
                altarLossNoticeUntil = Time.unscaledTime + 6f;
            boardEffects.AltarProtection = run.AltarStanding;
            if (run.AltarStages == 0 && altarArt != null) altarArt.ClearAltar();
        }

        private void ResetAltarPresentation()
        {
            altarQuestion = altarDefense = false;
            altarLossNoticeUntil = 0;
            if (altarArt != null) altarArt.ClearAltar();
        }

        private void ToggleCampingGear()
        {
            int start = SelectedTent.HasValue ? System.Array.IndexOf(Tents, SelectedTent.Value) + 1 : 0;
            for (int i = start; i < Tents.Length; i++)
            {
                if (!treasures.SelectTent(Tents[i])) continue;
                RefreshFieldActions();
                return;
            }
            treasures.SelectTent(null);
            RefreshFieldActions();
        }

        private void ToggleCamouflage()
        {
            useCamouflage = !useCamouflage;
            RefreshFieldActions();
        }

        private void SearchField()
        {
            if (MenuIsOpen || !fieldActionPanel.activeSelf || warriorFaith < BoardRun.SearchFaithCost || !run.CanSearch)
                return;
            if (DeferForVolley(SearchField)) return;
            if (BoardRun.UsesExploration(chapter) && TryLandOnTrap(endingTurn: true)) return;
            if (!run.TrySearch()) return;
            PayBoardFaith(BoardRun.SearchFaithCost);
            fieldActionPanel.SetActive(false);
            if (BoardRun.UsesExploration(chapter))
            {
                StartCoroutine(FinishEdenSearch());
                return;
            }
            AwardFieldSearch();
        }

        private IEnumerator FinishEdenSearch()
        {
            boardPanel.SetActive(true);
            moving = true;
            UpdateControls();
            run.MoveEdenHour(false);
            yield return PresentPatrolMove();
            moving = false;
            var patrol = run.Encounters.At(run.Position);
            if (patrol != null) { StartBattle(patrol); yield break; }
            AwardFieldSearch();
        }

        private void AwardFieldSearch()
        {
            var result = campaignLoot.RollSearch(Random.Range(1, boardEffects.Bane == BoardBane.TangledTrails ? 5 : 9), Random.Range(0, 100));
            string summary = $"Search voucher +{result.Voucher} | Rolled at {result.Chance}%.";
            int chance = AdvancedSkills.FieldstoneChance(occupation, firstAdvancedSkill, run.HeroLevel);
            if (chance > 0 && treasures.Count(Treasure.Fieldstone) < TreasureInventory.StackLimit(Treasure.Fieldstone) && Random.Range(0, 100) < chance &&
                treasures.TryAdd(Treasure.Fieldstone))
            {
                summary += $" Found a Fieldstone ({treasures.Count(Treasure.Fieldstone)}/5).";
                if (!result.Found) SignalDiscovery();
            }
            if (result.Found)
            {
                var found = CampaignLoot.Draw(LootSource.Search, Random.Range(0, 100), Random.Range(0, 100));
                if (treasures.OwnsArtifact(found))
                    summary = summary.Replace($" | Rolled at {result.Chance}%.", "");
                ShowItemReward(found, summary);
            }
            else
                ResumeBoard(summary + " No treasure. Voucher carried forward.");
        }

        private void StartFieldRest() => StartRecovery(RecoveryAction.Rest);

        private void StartRecovery(RecoveryAction action)
        {
            if (moving || MenuIsOpen || !fieldActionPanel.activeSelf || !run.CanRest || (action != RecoveryAction.Prayer && !CanBenefitFromRest))
                return;
            if (action != RecoveryAction.Rest && (warriorFaith >= BoardMaxFaith || action == RecoveryAction.Fast && warriorHealth <= 1)) return;
            if (DeferForVolley(() => StartRecovery(action))) return;
            if (BoardRun.UsesExploration(chapter) && TryLandOnTrap(endingTurn: true)) return;
            Treasure? tent = action == RecoveryAction.Rest && CanUseCampingGear ? SelectedTent : null;
            bool camouflaged = useCamouflage && treasures.TryConsume(Treasure.Camouflage);
            fieldActionPanel.SetActive(false);
            boardPanel.SetActive(true);
            StartCoroutine(RestInField(tent, camouflaged, action));
        }

        private IEnumerator RestInField(Treasure? tent, bool camouflaged, RecoveryAction action)
        {
            bool hasGear = tent.HasValue;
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
            BoardEncounter interruption = null;
            bool started;
            int hours = action == RecoveryAction.Rest ? (hasGear ? 8 : 4) : 1;
            int elapsedHours = 0;
            if (BoardRun.UsesExploration(chapter))
            {
                started = run.CanRest;
                if (started)
                {
                    run.Praying = action == RecoveryAction.Prayer;
                    run.BeginHourlyRest();
                    if (hasGear) run.UseCampingGear();
                    while (elapsedHours < hours && interruption == null)
                    {
                        run.AdvanceEdenTime(60);
                        elapsedHours++;
                        message.text = $"{action} · {elapsedHours}/{hours} hours · {run.BoardTime}";
                        run.MoveEdenHour(camouflaged);
                        yield return PresentPatrolMove();
                        interruption = run.Encounters.At(run.Position);
                    }
                }
            }
            else
            {
                started = run.TryRest(camouflaged, out interruption);
                if (started && !camouflaged)
                {
                    message.text = "Patrols are moving...";
                    yield return PresentPatrolMove();
                }
            }
            UpdateControls();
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
                int hpBefore = warriorHealth, faithBefore = warriorFaith;
                if (BoardRun.UsesExploration(chapter))
                {
                    int hp = 0, recoveredFaith = 0;
                    if (action == RecoveryAction.Rest)
                    {
                        hp=Mathf.Min(TreasureInventory.CampRecovery(tent,HeroMaxHealth,elapsedHours,hours), HeroMaxHealth-warriorHealth);
                        recoveredFaith=Mathf.Min(TreasureInventory.CampRecovery(tent,BoardMaxFaith,elapsedHours,hours),BoardMaxFaith-warriorFaith);
                        warriorHealth += hp;
                        warriorFaith += recoveredFaith;
                    }
                    else if (action != RecoveryAction.Prayer && elapsedHours == hours)
                    {
                        recoveredFaith = ApplyPrayerOrFast(action);
                    }
                    message.text = $"Interrupted after {elapsedHours}/{hours} hours · +{hp} HP · +{recoveredFaith} Faith";
                    UpdateBoardDock();
                    moving = true;
                    yield return WaitWhilePlaying(1.2f);
                    moving = false;
                }
                LogEconomyRecovery(action.ToString(), warriorHealth - hpBefore, warriorFaith - faithBefore,
                    $"tent={tent} interrupted=True hours={elapsedHours} camouflage={camouflaged}");
                restInterception = true;
                StartBattle(interruption);
                yield break;
            }
            if (!started)
            {
                ResumeBoard("There are no rests left here.");
                yield break;
            }

            if (action != RecoveryAction.Rest)
            {
                int amount = ApplyPrayerOrFast(action);
                LogEconomyRecovery(action.ToString(), action == RecoveryAction.Fast ? -amount : 0, amount,
                    $"interrupted=False camouflage={camouflaged}");
                ResumeBoard(action == RecoveryAction.Prayer ? $"Prayer restored {amount} Faith."
                    : $"Fasting exchanged {amount} HP for {amount} Faith.");
                PlayItemRecovery(0, amount);
                yield break;
            }
            if (hasGear && !BoardRun.UsesExploration(chapter))
                run.UseCampingGear();
            int healed=Mathf.Min(TreasureInventory.CampRecovery(tent,HeroMaxHealth),HeroMaxHealth-warriorHealth);
            int faith=Mathf.Min(TreasureInventory.CampRecovery(tent,BoardMaxFaith),BoardMaxFaith-warriorFaith);
            warriorHealth += healed;
            warriorFaith += faith;
            LogEconomyRecovery("Rest", healed, faith, $"tent={tent} interrupted=False camouflage={camouflaged}");
            string result = $"Rested: +{healed} HP, +{faith} Faith.";
            if (camouflaged)
                result += " Camouflage kept patrols still.";
            if (!run.CanRest)
                result += " No rests left on this landing.";
            ResumeBoard(result);
            if (hasGear)
                PlayItemRecovery(healed, faith);
        }
        private int ApplyPrayerOrFast(RecoveryAction action)
        {
            int amount = action == RecoveryAction.Prayer ? 2 : Mathf.Min(Random.Range(1, 5), warriorHealth - 1);
            amount = Mathf.Min(amount, BoardMaxFaith - warriorFaith);
            if (action == RecoveryAction.Fast) warriorHealth -= amount;
            else run.RemoveWorldFear(amount);
            warriorFaith += amount;
            return amount;
        }
    }
}
