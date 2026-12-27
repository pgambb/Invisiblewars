using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private AdvancedSkill firstAdvancedSkill;
        private SpiritGift spiritGift;
        private Button chooseSkillButton, chooseGiftButton, wisdomButton;
        private RectTransform advancementPanel;
        private TMP_Text advancementName, advancementDetails;
        private Button advancementAction, advancementBack, advancementPrevious, advancementNext;
        private readonly Button[] advancementRows = new Button[10];
        private readonly List<(string Name, string Details, Action Use)> advancementOptions = new();
        private int advancementIndex, giftPreviewIndex;
        private bool confirmAdvancement, boardAdvancement, choosingGift;
        private QuestionDifficulty? wisdomOriginalTier;
        private double? nextQuestionSeconds;
        private bool preserveQuestionOpening;
        private int wisdomAddedSeconds;
        private string prophecyEliminated;
        private bool AdvancementOpen => advancementPanel != null && advancementPanel.gameObject.activeSelf;

        private void CreateSkillAndGiftControls(Transform screen, RectTransform dock)
        {
            chooseSkillButton = AddButton("Choose a Skill", dock, .23f, .405f, OpenSkillChoice, 1.08f, 1.43f);
            chooseGiftButton = AddButton("Choose a Gift", dock, .42f, .59f, OpenGiftChoice, 1.08f, 1.43f);
            skillMark = MarkAdvancementButton(chooseSkillButton);
            giftMark = MarkAdvancementButton(chooseGiftButton);
            RpgUi.StyleButton(chooseSkillButton, primary: true);
            RpgUi.StyleButton(chooseGiftButton, primary: true);
            wisdomButton = PageButton("Word of Wisdom · 10 Faith", (RectTransform)questionPanel.transform, .035f, .53f,
                UseWisdom, .014f, .084f);
            wisdomButton.gameObject.SetActive(false);
            var shade = AddPanel("Skill and gift overlay", screen, Vector2.zero, Vector2.one);
            shade.GetComponent<Image>().color = new Color32(18, 14, 12, 194);
            advancementPanel = shade;
            var panel = AddPanel("Skill and gift choices", shade, new Vector2(.09f, .08f), new Vector2(.91f, .91f));
            RpgUi.Frame(panel, RpgUi.Gold);
            for (int i = 0; i < advancementRows.Length; i++)
            {
                int row = i;
                float top = .94f - .078f * i;
                advancementRows[i] = AddButton("Skill choice", panel, .035f, .43f, () =>
                {
                    if (!MenuIsOpen && !confirmAdvancement)
                    {
                        advancementIndex = advancementIndex / advancementRows.Length * advancementRows.Length + row;
                        RefreshAdvancement();
                    }
                }, top - .068f, top);
            }
            var details = AddPanel("Ability description", panel, new Vector2(.46f, .24f), new Vector2(.965f, .94f));
            details.GetComponent<Image>().color = RpgUi.Deep;
            RpgUi.Frame(details, RpgUi.Gold);
            advancementName = AddText("Ability name", details, new Vector2(.055f, .71f), new Vector2(.94f, .95f));
            advancementName.fontSizeMax = 27f;
            advancementName.color = RpgUi.Gold;
            advancementDetails = AddText("Ability effect", details, new Vector2(.055f, .09f), new Vector2(.94f, .69f));
            advancementDetails.alignment = TextAlignmentOptions.TopLeft;
            advancementDetails.fontSizeMax = 20f;
            advancementPrevious = AddButton("Previous", panel, .46f, .69f, () => MoveAdvancement(-1), .13f, .215f);
            advancementNext = AddButton("Next", panel, .73f, .965f, () => MoveAdvancement(1), .13f, .215f);
            advancementBack = AddButton("Back", panel, .035f, .23f, BackAdvancement, .03f, .115f);
            advancementAction = AddButton("Use", panel, .66f, .965f, ApplyAdvancement, .03f, .115f);
            RpgUi.StyleButton(advancementAction, primary: true);
            shade.gameObject.SetActive(false);
        }

        private void RefreshBoardAdvancement()
        {
            if (chooseSkillButton == null) return;
            chooseSkillButton.gameObject.SetActive(occupation!=HeroOccupation.Watchman&&occupation!=HeroOccupation.Psalmist && !moving && run.CanRoll && run.HeroLevel >= 2 && firstAdvancedSkill == AdvancedSkill.None);
            chooseGiftButton.gameObject.SetActive(!moving && run.CanRoll && run.HeroLevel >= 5 && spiritGift == SpiritGift.None);
        }

        private void AnnouncePendingAdvancement()
        {
            if ((!skillPulsePending && !giftPulsePending) || !boardPanel.activeInHierarchy || moving ||
                MenuIsOpen || storyRunning || betweenBoards || battle != null || AdvancementOpen || CharacterIsOpen ||
                (pouchPanel && pouchPanel.activeInHierarchy)) return;

            if (skillPulsePending && chooseSkillButton.gameObject.activeInHierarchy)
            {
                skillPulsePending = false;
                SignalDiscovery();
                StartCoroutine(PulseChoice(skillMark));
            }
            if (giftPulsePending && chooseGiftButton.gameObject.activeInHierarchy)
            {
                giftPulsePending = false;
                SignalDiscovery();
                StartCoroutine(PulseChoice(giftMark));
            }
        }

        private void OpenSkillChoice()
        {
            if (MenuIsOpen || moving || !run.CanRoll || firstAdvancedSkill != AdvancedSkill.None || run.HeroLevel < 2)
                return;
            if(occupation==HeroOccupation.Watchman||occupation==HeroOccupation.Psalmist)return;
            var pair = AdvancedSkills.For(occupation);
            skillPulsePending = false;
            HideChoiceCue();
            BeginAdvancement(true);
            foreach (var skill in new[] { pair.First, pair.Second })
                advancementOptions.Add((AdvancedSkills.Name(skill),
                    skill is AdvancedSkill.ImprovisedWeapon or AdvancedSkill.FaultLine ? AdvancedSkills.Description(skill) :
                    occupation == HeroOccupation.ProdigalSon ? $"{AdvancedSkills.Description(skill)} The other order unlocks at level 4." :
                    $"{AdvancedSkills.Description(skill)}\nBase chance: {AdvancedSkills.BaseChance(skill)}%. The other skill unlocks at level 4.", () =>
                    {
                        firstAdvancedSkill = skill;
                        FinishBoardAdvancement($"{AdvancedSkills.Name(skill)} learned.");
                    }));
            OpenAdvancement();
        }

        private void OpenGiftChoice()
        {
            if (MenuIsOpen || moving || !run.CanRoll || spiritGift != SpiritGift.None || run.HeroLevel < 5)
                return;
            giftPulsePending = false;
            HideChoiceCue();
            BeginAdvancement(true);
            choosingGift = true;
            advancementIndex = giftPreviewIndex;
            foreach (SpiritGift gift in Enum.GetValues(typeof(SpiritGift)))
                if (gift != SpiritGift.None)
                    advancementOptions.Add((SpiritGifts.Name(gift), $"{SpiritGifts.Cost(gift)} Faith\n{SpiritGifts.Description(gift)}", () =>
                    {
                        spiritGift = gift;
                        FinishBoardAdvancement($"Gift received: {SpiritGifts.Name(gift)}.");
                    }));
            OpenAdvancement();
        }

        private void FinishBoardAdvancement(string text)
        {
            CloseAdvancement();
            UpdateControls();
            message.text = text;
        }

        private void OpenImprovisedItems()
        {
            var held = TreasureInventory.Pool.Where(item => treasures.Count(item) > 0 && AdvancedSkills.CanImprovise(item)).ToArray();
            if (held.Length == 0)
            {
                FinishCombatSkill("Improvised Weapon needs a normal consumable.");
                return;
            }
            BeginAdvancement(false);
            foreach (var item in held)
                advancementOptions.Add(($"{TreasureInventory.Name(item)} ×{treasures.Count(item)}", $"Spend one copy now. A correct answer deals 3 Blessed damage before your melee attack.\n{TreasureInventory.Description(item)}",
                    () => FinishCombatSkill(battle.TryArmAdvanced(AdvancedSkill.ImprovisedWeapon, item)
                        ? $"Improvised Weapon ready with {TreasureInventory.Name(item)}." : null)));
            OpenAdvancement();
        }

        private void OpenFearChoices()
        {
            BeginAdvancement(false);
            foreach (var move in battle.GiftFearChoices())
                advancementOptions.Add((FearSpecials.Name(move), "Block this move for the rest of the encounter. Costs 12 Faith.",
                    () => FinishCombatSkill(battle.UseGift(block: move))));
            OpenAdvancement();
        }

        private void FinishCombatSkill(string text)
        {
            CloseAdvancement();
            if (battle.ArmedSpecial == FearSpecial.None)
                battleStage.ClearFear();
            ShowBattleTurn(text);
        }

        private void ActivateScanWeakness()
        {
            FinishCombatSkill(battle.UseScan());
        }

        private void BeginAdvancement(bool permanent)
        {
            advancementOptions.Clear();
            advancementIndex = 0;
            boardAdvancement = permanent;
            confirmAdvancement = choosingGift = false;
        }

        private void OpenAdvancement()
        {
            advancementPanel.gameObject.SetActive(true);
            RefreshAdvancement();
            EventSystem.current?.SetSelectedGameObject(advancementRows[advancementIndex % advancementRows.Length].gameObject);
        }

        private void MoveAdvancement(int direction)
        {
            if (MenuIsOpen || confirmAdvancement) return;
            advancementIndex = (advancementIndex + direction + advancementOptions.Count) % advancementOptions.Count;
            RefreshAdvancement();
        }

        private void RefreshAdvancement()
        {
            if (choosingGift) giftPreviewIndex = advancementIndex;
            int start = advancementIndex / advancementRows.Length * advancementRows.Length;
            var selected = advancementOptions[advancementIndex];
            advancementName.text = confirmAdvancement ? $"Choose {selected.Name}?" : selected.Name;
            advancementDetails.text = confirmAdvancement ? "This choice applies to the campaign." : selected.Details;
            for (int row = 0; row < advancementRows.Length; row++)
            {
                int index = start + row;
                var button = advancementRows[row];
                button.gameObject.SetActive(index < advancementOptions.Count);
                if (index >= advancementOptions.Count) continue;
                button.interactable = !confirmAdvancement;
                var label = button.GetComponentInChildren<TMP_Text>(true);
                label.text = advancementOptions[index].Name;
                label.color = index == advancementIndex ? RpgUi.Gold : RpgUi.Ivory;
            }
            advancementBack.GetComponentInChildren<TMP_Text>(true).text = confirmAdvancement ? "Keep Browsing" : "Back";
            advancementAction.GetComponentInChildren<TMP_Text>(true).text = confirmAdvancement ? "Confirm"
                : choosingGift ? "Accept Gift" : boardAdvancement ? "Learn Skill" : "Use";
            advancementAction.interactable = selected.Use != null;
            advancementPrevious.interactable = advancementNext.interactable = !confirmAdvancement && advancementOptions.Count > 1;
        }

        private void ApplyAdvancement()
        {
            if (MenuIsOpen || !AdvancementOpen) return;
            if (boardAdvancement && !confirmAdvancement)
            {
                confirmAdvancement = true;
                RefreshAdvancement();
                EventSystem.current?.SetSelectedGameObject(advancementBack.gameObject);
                return;
            }
            advancementOptions[advancementIndex].Use?.Invoke();
        }

        private void BackAdvancement()
        {
            if (MenuIsOpen) return;
            if (!confirmAdvancement)
            {
                CloseAdvancement();
                return;
            }
            confirmAdvancement = false;
            RefreshAdvancement();
            EventSystem.current?.SetSelectedGameObject(advancementRows[advancementIndex % advancementRows.Length].gameObject);
        }

        private void CloseAdvancement()
        {
            advancementPanel.gameObject.SetActive(false);
            var source = boardAdvancement ? rollButton : combatPickerSource;
            EventSystem.current?.SetSelectedGameObject(source != null && source.gameObject.activeInHierarchy ? source.gameObject : null);
        }

        private void MaintainAdvancementFocus()
        {
            var events = EventSystem.current;
            if (!AdvancementOpen || MenuIsOpen || events == null)
                return;
            var selected = events.currentSelectedGameObject;
            if (selected == null || !selected.transform.IsChildOf(advancementPanel))
                events.SetSelectedGameObject((confirmAdvancement ? advancementBack
                    : advancementRows[advancementIndex % advancementRows.Length]).gameObject);
        }

        private void UseWisdom()
        {
            if (MenuIsOpen || trivia == null || trivia.IsFinished || battle?.WisdomAvailable != true ||
                activeQuestion.Difficulty == QuestionDifficulty.Easy)
                return;
            double seconds = trivia.SecondsRemaining(AnswerClock);
            if (seconds <= 0) return;
            var lowerTier = (QuestionDifficulty)((int)activeQuestion.Difficulty - 1);
            if (WisdomCount(lowerTier) == 0) return;
            var question = DrawWisdom(lowerTier);
            if (tactics!=null && battle.Faith<tactics.Cost(tactic)+SpiritGifts.Cost(SpiritGift.WordOfWisdom))return;
            if (question == null || !battle.TryUseWisdom()) return;
            if(tactics!=null){tactics.Faith=battle.Faith;SetFaith(tactics.Faith);InstantCue(tactics.Hero,"Word of Wisdom",CombatTechnique.SteadyMind,"Discernment");}
            wisdomOriginalTier = activeQuestion.Difficulty;
            wisdomAddedSeconds = run.HeroLevel;
            nextQuestionSeconds = seconds + wisdomAddedSeconds;
            preserveQuestionOpening = true;
            OpenQuestion(question);
        }
    }
}
