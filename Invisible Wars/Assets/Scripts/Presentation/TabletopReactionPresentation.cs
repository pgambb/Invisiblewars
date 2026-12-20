using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private void SelectParry()
        {
            if (MenuIsOpen || trivia != null || battle == null || !battle.TrySelectTableReaction(TableReaction.Parry)) return;
            ShowTabletopOptions();
        }

        private IEnumerator PresentParryCounter(IEnumerator incoming)
        {
            bool counter = battle.LastParryCounterTriggered;
            int damage = battle.LastParryCounterDamage;
            bool defeated = battle.EnemyHealth == 0;
            yield return incoming;
            if (!counter) yield break;
            yield return battleStage.Strike(true, damage == 0, defeated, () => {
                UpdateBattleVitals();
                FloatCombatText("Parry counter", 1, RpgUi.Gold);
                if (damage > 0) ShowDamageCue(damage, enemy: true);
            }, reduced: reduceStoryMotion);
        }

        private void OpenAttackAidOffer(Action<string> finish)
        {
            var encounter = battle;
            void Accept(AdvancedSkill order)
            {
                if (battle != encounter) return;
                string result = encounter.ResolveAttackAid(true, order);
                if (encounter.AttackAidPending) { OpenAttackAidOffer(finish); return; }
                finish(result);
            }
            OpenBoardConfirmation($"Call for Aid is ready. Spend 1 Faith for an ally strike (up to {encounter.AttackAidDamage} HP)?",
                () => Accept(AdvancedSkill.None), () => {
                    if (battle != encounter) return;
                    encounter.ResolveAttackAid(false); finish("");
                }, "Call ally\n1 Faith", "Decline");
            OfferAidOrder(AdvancedSkill.PressTheAttack, true, () => Accept(AdvancedSkill.PressTheAttack));
        }

        private void OpenRescueAidOffer(Action finish)
        {
            var encounter = battle;
            void Accept(AdvancedSkill order)
            {
                if (battle != encounter) return;
                if (!encounter.AcceptAidRescue(order)) { OpenRescueAidOffer(finish); return; }
                finish();
            }
            string trigger = encounter.TableDodge ? "Your Dodge failed." : "Your Block stopped part of the hit.";
            OpenBoardConfirmation($"{trigger} Call for Aid is ready. Spend 1 Faith for up to {encounter.AllyShield} extra shield?",
                () => Accept(AdvancedSkill.None), () => {
                    if (battle != encounter) return;
                    encounter.DeclineAidRescue(); finish();
                }, "Call shield\n1 Faith", "Decline");
            OfferAidOrder(AdvancedSkill.HoldTheLine, false, () => Accept(AdvancedSkill.HoldTheLine));
        }

        private void OfferAidOrder(AdvancedSkill order, bool attack, Action accept)
        {
            if (!battle.CanAddAidOrder(order, attack)) return;
            effectOrder.gameObject.SetActive(true);
            effectOrder.GetComponentInChildren<TMP_Text>(true).text = AdvancedSkills.Name(order) + "\n2 Faith total";
            effectText.text += attack ? $"\nPress the Attack adds 1 ally damage (up to {battle.AttackAidDamageFor(order)} HP)."
                : $"\nHold the Line adds 1 shield (up to {battle.AllyShield + 1} total).";
            alternateBoardEffect = accept;
        }

        private void BuildAidConfirmationLayout(RectTransform panel)
        {
            FitFrame(panel, Vector2.one * .5f);
            Stack(panel, false, 16);
            LayoutSize(effectText.rectTransform, 760, 160, true).preferredHeight = -1;
            ReadableBattleText(effectText);
            var row = LayoutRow("Confirmation choices", panel, true);
            NativeButton(effectCancel, row);
            NativeButton(effectAccept, row);
            NativeButton(effectOrder, row);
        }
    }
}
