using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private const int AngelTrialQuestions = 4;
        private int faithBlessing;
        private bool hipInjury;
        private int pendingTrialHealth;
        private bool angelTrialAttempted;
        private GameObject angelOffer;
        private Button acceptAngelTrial;
        private Button declineAngelTrial;
        private TMP_Text angelOfferDetails;

        private void CreateAngelOffer(Transform screen)
        {
            var shade = AddPanel("Angel Offer", screen, Vector2.zero, Vector2.one);
            shade.GetComponent<Image>().color = new Color32(15, 12, 12, 164);
            angelOffer = shade.gameObject;
            var panel = AddPanel("Jabbok trial", shade, new Vector2(0.19f, 0.24f), new Vector2(0.81f, 0.76f));
            RpgUi.Frame(panel, RpgUi.Gold);
            var heading = AddText("Angel Offer Title", panel, new Vector2(0.08f, 0.76f), new Vector2(0.92f, 0.95f));
            heading.text = "Wrestle the Angel";
            heading.color = RpgUi.Gold;
            heading.fontSizeMax = 34f;
            var portraitBounds = new GameObject("Angel Portrait Bounds", typeof(RectTransform)).GetComponent<RectTransform>();
            portraitBounds.SetParent(panel, false);
            RpgUi.Place(portraitBounds, 0.06f, 0.23f, 0.36f, 0.73f);
            var portrait = new GameObject("Angel Portrait", typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter));
            portrait.transform.SetParent(portraitBounds, false);
            var art = portrait.GetComponent<RawImage>();
            art.texture = Resources.Load<Texture2D>("Story/JacobAngel");
            art.raycastTarget = false;
            if (art.texture != null)
            {
                var fitter = portrait.GetComponent<AspectRatioFitter>();
                fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
                fitter.aspectRatio = (float)art.texture.width / art.texture.height;
            }
            else
                portrait.SetActive(false);

            angelOfferDetails = AddText("Angel Trial Rules", panel,
                new Vector2(art.texture == null ? 0.08f : 0.40f, 0.22f), new Vector2(0.94f, 0.75f));
            angelOfferDetails.fontSizeMax = 22f;
            declineAngelTrial = AddButton("Keep Moving", panel, 0.08f, 0.44f, DeclineAngelTrial, 0.045f, 0.18f);
            acceptAngelTrial = AddButton("Wrestle the Angel", panel, 0.48f, 0.92f, BeginAngelTrial, 0.045f, 0.18f);
            RpgUi.StyleButton(acceptAngelTrial, primary: true);
            angelOffer.SetActive(false);
        }

        private void OfferAngelTrial()
        {
            boardPanel.SetActive(false);
            angelOffer.SetActive(true);
            acceptAngelTrial.interactable = BoardQuestionCountAt(QuestionDifficulty.VeryHard) >= AngelTrialQuestions;
            angelOfferDetails.text = acceptAngelTrial.interactable
                ? "At Bethel, Jacob saw heaven opened above him. Will you stay for the trial?\n\n" +
                  "Answer four Very Hard questions. Each correct answer restores 1 HP or grants 1 temporary HP if full. " +
                  "Four correct answers grant 1d6 permanent Faith capacity and carry a permanent cost of 2 maximum HP."
                : "The trial needs four unused Very Hard questions. You can keep moving.";
            EventSystem.current?.SetSelectedGameObject(declineAngelTrial.gameObject);
        }

        private void DeclineAngelTrial()
        {
            if (!angelOffer.activeSelf || MenuIsOpen)
                return;
            angelOffer.SetActive(false);
            ResumeBoard("You leave the riverbank behind.");
        }

        private void BeginAngelTrial()
        {
            if (!angelOffer.activeSelf || MenuIsOpen || !acceptAngelTrial.interactable)
                return;
            angelOffer.SetActive(false);
            StartAngelTrialEncounter();
        }

        private void StartAngelTrialEncounter()
        {
            angelTrialAttempted = true;
            run.FinishMovement();
            battle = new TriviaBattle(false, AngelTrialQuestions, warriorHealth, warriorFaith, occupation, constructFighting ? constructEnemyLevel : 1);
            battle.Inventory = treasures;
            battle.RandomIndex = max => UnityEngine.Random.Range(0, max);
            if (!constructFighting) battle.FaithPaid = RecordFaithPaid;
            battle.ConfigureHero(run.HeroLevel, FaithCapacityBonus, hipInjury, 0);
            battle.MapFaithReservation = BoardFaithReservation;
            battle.BeginAngelTrial();
            activeEncounter = null;
            battleOpponent = null;
            battleEnemyName = "The Angel";
            fearCheckedForQuestion = false;
            EnterCampaignBattle();
        }

        private IEnumerator FinishAngelTrial()
        {
            int correct = battle.TrialCorrect;
            warriorHealth = battle.WarriorHealth;
            warriorFaith = Mathf.Min(battle.Faith, BoardMaxFaith);
            pendingTrialHealth += battle.TrialBonusHealth;
            battle = null;
            battlePanel.SetActive(false);
            battleVitals.transform.parent.gameObject.SetActive(false);
            CloseBattleView();
            string result = $"Trial complete. {correct} of {AngelTrialQuestions} correct.";
            if (pendingTrialHealth > 0)
                result += $" +{pendingTrialHealth} temporary HP for the next fight.";

            if (correct == AngelTrialQuestions)
            {
                moving = true;
                int blessing = Random.Range(1, 7);
                boardPanel.SetActive(true);
                message.text = "Rolling for the angel's blessing...";
                UpdateControls();
                yield return prototypeArt.RollDie(blessing);
                faithBlessing = blessing;
                hipInjury = true;
                warriorFaith = Mathf.Min(BoardMaxFaith, warriorFaith + blessing);
                warriorHealth = Mathf.Min(warriorHealth, HeroMaxHealth);
                moving = false;
                result += $" Blessing roll: {blessing}. +{blessing} permanent Faith capacity. Faith {warriorFaith}/{BoardMaxFaith}.";
                if (BoardFaithReservation > 0) result += $" {BoardFaithReservation} Faith reserved.";
                result += " Maximum HP reduced by 2.";
            }

            ResumeBoard(result);
        }
    }
}
