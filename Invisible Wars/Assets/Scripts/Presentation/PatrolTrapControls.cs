using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private RectTransform trapsLayer, trapPanel;
        private BearTrapMarker trapMarker;
        private BoardSpace? snappingTrap;
        private TMP_Text trapNotice;
        private Button trapContinue, trapProtect, trapTakeHit, trapHedge;
        private BibleQuestion trapQuestion;
        private const int TrapQuestionSeconds = 10;
        private bool trapCorrect;
        private int trapDamage;

        private void CreateTrapControls(Transform screen)
        {
            trapsLayer = AddPanel("Trap markers", screen, Vector2.zero, Vector2.one);
            trapsLayer.SetSiblingIndex(boardPanel.transform.GetSiblingIndex());
            trapsLayer.GetComponent<Image>().enabled = false;
            trapPanel = AddPanel("Patrol trap", screen, new Vector2(.26f, .32f), new Vector2(.74f, .68f));
            RpgUi.Frame(trapPanel, RpgUi.Gold);
            trapNotice = AddText("Trap notice", trapPanel, new Vector2(.06f, .43f), new Vector2(.94f, .92f));
            trapNotice.fontSizeMax = 24f;
            trapContinue = AddButton("Answer question", trapPanel, .25f, .75f, BeginTrapQuestion, .12f, .32f);
            trapProtect = AddButton("Protect", trapPanel, .05f, .58f, () => ResolveTrapDamage(true), .10f, .32f);
            trapTakeHit = AddButton("Take the hit", trapPanel, .62f, .95f, () => ResolveTrapDamage(false), .10f, .32f);
            trapHedge = AddButton("Hedge of Protection", trapPanel, .25f, .75f, UseTrapHedge, .34f, .43f);
            trapPanel.gameObject.SetActive(false);
        }

        private void PositionTrapMarkers()
        {
            if (trapsLayer == null || run == null) return;
            bool visible = boardPanel.activeSelf && snappingTrap.HasValue;
            trapsLayer.gameObject.SetActive(visible);
            if (!visible) return;
            if (!trapMarker)
            {
                trapMarker = new GameObject("Triggered bear trap", typeof(RectTransform), typeof(CanvasRenderer)).AddComponent<BearTrapMarker>();
                trapMarker.rectTransform.SetParent(trapsLayer, false);
                trapMarker.rectTransform.sizeDelta = new Vector2(34, 34);
                trapMarker.raycastTarget = false;
            }
            var point = boardCamera.WorldToScreenPoint(spaces[(int)snappingTrap.Value].position);
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(trapsLayer, point, null, out var local))
                trapMarker.rectTransform.anchoredPosition = local;
        }

        private bool TryLandOnTrap(bool endingTurn = false)
        {
            if ((!endingTurn && (!run.LandedExactly || run.RemainingSteps > 0)) ||
                run.Encounters.At(run.Position) != null || !run.Encounters.TryRemoveTrap(run.Position))
                return false;
            run.FinishMovement();
            if (fieldActionPanel) fieldActionPanel.SetActive(false);
            StartCoroutine(SnapTrap(run.Position));
            return true;
        }

        private System.Collections.IEnumerator SnapTrap(BoardSpace space)
        {
            snappingTrap = space;
            moving = true;
            boardPanel.SetActive(true);
            UpdateControls();
            PositionTrapMarkers();
            var marker = trapMarker;
            bool sounded = false;
            for (float elapsed = 0; elapsed < .42f;)
            {
                if (!MenuIsOpen) elapsed += Mathf.Min(.08f,Time.unscaledDeltaTime);
                marker.Closure = reduceStoryMotion ? 1 : Mathf.SmoothStep(0, 1, elapsed / .23f);
                marker.SetVerticesDirty();
                if (!sounded && !MenuIsOpen && marker.Closure >= .85f)
                {
                    prototypeAudio.PlayTrapClank();
                    sounded = true;
                }
                yield return null;
            }
            marker.Closure = 0;
            marker.SetVerticesDirty();
            snappingTrap = null;
            PositionTrapMarkers();
            moving = false;
            ResolveLandedTrap();
        }

        private void ResolveLandedTrap()
        {
            var tiers = Enumerable.Range(0, 4).Select(tier => (QuestionDifficulty)tier).ToArray();
            var tier = tiers[Random.Range(0, tiers.Length)];
            int detection = occupation switch
            {
                HeroOccupation.Archaeologist => run.TrapDefenseChance(20, growth: 4),
                HeroOccupation.BibleScholar => run.TrapDefenseChance(15, growth: 4),
                _ => 0
            };
            bool detected = Random.Range(0, 100) < detection;
            if (detected && tier == QuestionDifficulty.Easy)
            {
                ResumeBoard("Trap found and disarmed.");
                return;
            }
            if (detected)
                tier = (QuestionDifficulty)((int)tier - 1);
            // Prefer the chosen tier, then use the closest available easier question.
            for (int candidate = (int)tier; candidate >= 0 && trapQuestion == null; candidate--)
                trapQuestion = DrawBoardQuestion((QuestionDifficulty)candidate);
            if (trapQuestion == null)
            {
                ResumeBoard("Trap disarmed. No unused question was available at its difficulty or below.");
                return;
            }
            boardPanel.SetActive(false);
            trapPanel.gameObject.SetActive(true);
            trapNotice.text = (chestTrapReward ? "A trap springs inside the chest!" : detected ? "You spotted the trap and weakened it." : "You stepped on a trap.") +
                $"\nAnswer a {DifficultyName(trapQuestion.Difficulty)} question in {TrapQuestionSeconds} seconds to escape.";
            trapContinue.gameObject.SetActive(true);
            trapProtect.gameObject.SetActive(false);
            trapTakeHit.gameObject.SetActive(false);
            trapHedge.gameObject.SetActive(false);
            EventSystem.current?.SetSelectedGameObject(trapContinue.gameObject);
            return;
        }

        private void BeginTrapQuestion()
        {
            if (MenuIsOpen || trapQuestion == null) return;
            trapPanel.gameObject.SetActive(false);
            if (pendingThief != null)
            {
                var opening = trapQuestion;
                trapQuestion = null;
                StartBattle(pendingThief);
                if (battle.Turn == BattleTurn.ChooseAction) battle.TryCommitFaith(0);
                battlePanel.SetActive(false);
                nextQuestionSeconds = theftSeconds;
                OpenQuestion(opening);
                return;
            }
            OpenQuestion(trapQuestion);
        }

        private void FinishTrapQuestion()
        {
            if (trapCorrect)
            {
                trapQuestion = null;
                ResumeBoard("Correct answer. You escaped the trap.");
                return;
            }
            StartCoroutine(ShowItemDice("Trap damage", 4, 1, roll =>
            {
                trapDamage = TriviaBattle.QuestionDamage(trapQuestion.Difficulty) + roll;
                if (occupation == HeroOccupation.BibleScholar && run.HeroLevel >= 6 && Random.Range(0,100) < run.TrapDefenseChance(23, 6, 4))
                {
                    trapQuestion = null;
                    StartCoroutine(ShowTrapSurvival("Dodge", "You dodged the trap."));
                    return;
                }
                ShowTrapProtection(takeHedge: treasures.Count(Treasure.HedgeOfProtection) > 0);
            }));
        }

        private HeroAbility? TrapProtection => occupation switch
        {
            HeroOccupation.FutureWarrior or HeroOccupation.BibleScholar => HeroOccupations.Defense(occupation, run.HeroLevel),
            HeroOccupation.Archaeologist => HeroOccupations.SustainedAbility(CombatTechnique.Fieldcraft),
            HeroOccupation.Minister => HeroOccupations.SustainedAbility(CombatTechnique.DivineIntervention),
            _ => null
        };

        private bool CanProtectTrap => TrapProtection is HeroAbility protection && trapDamage > 0 &&
            (CanSacrificeToTrap || warriorFaith >= protection.Cost) &&
            (occupation != HeroOccupation.Minister || trapDamage >= warriorHealth);

        private bool CanSacrificeToTrap => occupation == HeroOccupation.BibleScholar && run.HeroLevel >= 6 && warriorFaith < TrapProtection.Value.Cost &&
            System.Array.Exists(TreasureInventory.Pool, treasures.InBackpack);

        private System.Collections.IEnumerator ShowTrapSurvival(string effect, string result)
        {
            trapPanel.gameObject.SetActive(false);
            yield return boardActors.ShowMapActivation(occupation, effect, reduceStoryMotion);
            ResumeBoard(result);
        }

        private void ShowTrapProtection(bool takeHedge)
        {
            trapNotice.text = $"Trap triggered · {trapDamage} HP incoming.";
            trapPanel.gameObject.SetActive(true);
            trapContinue.gameObject.SetActive(false);
            trapProtect.gameObject.SetActive(CanProtectTrap);
            trapProtect.GetComponentInChildren<TMP_Text>(true).text = TrapProtection is HeroAbility protection
                ? CanSacrificeToTrap ? "Sacrifice a random backpack item" : $"{protection.Name} · {protection.Cost} Faith"
                : string.Empty;
            RpgUi.Place(trapTakeHit.GetComponent<RectTransform>(), CanProtectTrap ? .62f : .25f, .10f, CanProtectTrap ? .95f : .75f, .32f);
            trapTakeHit.gameObject.SetActive(true);
            trapTakeHit.GetComponentInChildren<TMP_Text>(true).text = trapDamage > 0 ? "Take the hit" : "Continue";
            trapHedge.gameObject.SetActive(takeHedge && trapDamage > 0);
            EventSystem.current?.SetSelectedGameObject((trapProtect.gameObject.activeSelf ? trapProtect : trapTakeHit).gameObject);
        }

        private void UseTrapHedge()
        {
            if (MenuIsOpen || !trapHedge.gameObject.activeSelf || !treasures.TryConsume(Treasure.HedgeOfProtection))
                return;
            trapHedgeTime = 1.25f;
            hedgeElapsed = 0f;
            trapDamage--;
            ShowTrapProtection(takeHedge: false);
        }

        private void ResolveTrapDamage(bool protect)
        {
            if (MenuIsOpen || !trapPanel.gameObject.activeSelf || trapQuestion == null ||
                protect && (!trapProtect.gameObject.activeSelf || !CanProtectTrap))
                return;
            int damage = trapDamage;
            if (protect && CanSacrificeToTrap)
            {
                var stacks = System.Array.FindAll(TreasureInventory.Pool, treasures.InBackpack);
                var item = stacks[Random.Range(0,stacks.Length)];
                treasures.TryConsume(item);
                trapQuestion = null;
                StartCoroutine(ShowTrapSurvival("BackpackSacrifice", "Sacrificed " + TreasureInventory.Name(item) + " to escape the trap."));
                return;
            }
            if (protect)
            {
                PayBoardFaith(TrapProtection.Value.Cost);
                int roll = Random.Range(0, 100);
                damage = occupation switch
                {
                    HeroOccupation.FutureWarrior when (trapQuestion.Difficulty == QuestionDifficulty.Easy || roll < run.TrapDefenseChance(HeroOccupations.ShieldChance(trapQuestion.Difficulty))) =>
                        run.HeroLevel >= 3 ? damage / 3 : damage - Mathf.Max(1, damage / 2),
                    HeroOccupation.BibleScholar => damage - (run.HeroLevel >= 2 ? 2 : 1),
                    HeroOccupation.Archaeologist when roll < run.TrapDefenseChance(HeroOccupations.FieldcraftChance) => damage - 2,
                    HeroOccupation.Minister when damage >= warriorHealth => warriorHealth - 1,
                    _ => damage
                };
            }
            trapQuestion = null;
            trapPanel.gameObject.SetActive(false);
            damage = Mathf.Clamp(damage, 0, warriorHealth);
            warriorHealth -= damage;
            ShowDamageCue(damage, onBoard: true);
            run.RecordWarriorDamage(damage);
            if (warriorHealth == 0)
            {
                if (occupation == HeroOccupation.Minister && run.HeroLevel >= 6 &&
                    Random.Range(0,100) < run.TrapDefenseChance(treasures.ResurrectionChance(spiritGift), 6, cap: 100))
                {
                    treasures.LoseInventory();
                    warriorHealth = HeroMaxHealth;
                    warriorFaith = 0;
                    StartCoroutine(ShowTrapSurvival("Resurrection", "Resurrection restored your health. Your Faith and carried items are gone."));
                    return;
                }
                if (!TryCampaignMiracle("trap"))
                {
                    EndFailedBoardAttempt();
                    ShowDefeat("Caught in a trap");
                }
                return;
            }
            ResumeBoard($"Trap resolved. Lost {damage} HP.");
        }
    }
}
