using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static readonly Color CorrectAnswerColor=new Color32(97,226,117,255);
        private static readonly Color IncorrectAnswerColor=new Color32(255,101,101,255);
        private static string ColorAnswerOutcome(string text)
        {
            if(string.IsNullOrEmpty(text))return text;
            foreach(string label in new[]{"Incorrect","Correct","Time’s up","Time expired","Missed"})
                if(text.StartsWith(label,StringComparison.Ordinal))
                    return "<color=#"+ColorUtility.ToHtmlStringRGB(label=="Correct"?CorrectAnswerColor:IncorrectAnswerColor)+"><b>"+label+"</b></color>"+text.Substring(label.Length);
            return text;
        }
        private enum CombatView { Commands, Question, Confirmation, Playback, Defense, Review }
        private CombatView combatView;
        private bool onBattleStage;
        private int presentedHeroHp;
        private RectTransform reviewDock;
        private GameObject playbackInputShield;
        private string resolvedEffect;

        private void CreateCombatReview(Transform screen)
        {
            var shield = AddPanel("Combat playback input", screen, Vector2.zero, Vector2.one);
            shield.GetComponent<Image>().color = Color.clear;
            playbackInputShield = shield.gameObject;
            playbackInputShield.SetActive(false);
            reviewDock = AddPanel("Combat review", screen, Vector2.zero, Vector2.one);
            reviewDock.GetComponent<Image>().color=Color.clear;
            reviewDock.gameObject.SetActive(false);
        }

        private IEnumerator ReviewBoardAnswer(TriviaAttempt attempt)
        {
            double until = TriviaClock + .55;
            while (trivia == attempt && (MenuIsOpen || TriviaClock < until)) yield return null;
            if (trivia == attempt) ReviewAnswer();
        }

        private RectTransform learningPanel;
        private void ReviewAnswer()
        {
            if (trivia == null) return;
            combatView = CombatView.Review;
            questionPanel.SetActive(false);
            battlePanel.SetActive(false);
            reviewDock.gameObject.SetActive(true);
            string effect = resolvedEffect.Trim();
            if (onBattleStage && battle.HasEmberMantle && !battle.IsFinished)
            {
                battleStage.SetEmberMantle(battle.MantleHot, reduceStoryMotion);
                effect += battle.MantleHot
                    ? (battle.ReachAttack ? "\nMantle hot. Your whip stays outside the flames." : $"\nMantle hot. Next attack: {battle.EnemyChance(25)}% burn risk on melee contact.")
                    : "\nMantle cool. Next attack: melee contact is safe.";
            }
            if(learningPanel){learningPanel.gameObject.SetActive(false);Destroy(learningPanel.gameObject);}
            learningPanel=CreateLearningReview(reviewDock,effect,CloseQuestion);
            EventSystem.current?.SetSelectedGameObject(learningPanel.GetComponentInChildren<Button>().gameObject);
        }

        // Drive nested animation enumerators on the menu-aware presentation clock.
        // A missing visual cannot consume another answer or strand a resolved turn.
        private IEnumerator PlayThenReview(IEnumerator action, bool resolvingDefense = false)
        {
            var encounter = battle;
            if (!resolvingDefense)
            {
                double until = TriviaClock + .55;
                while (MenuIsOpen || TriviaClock < until) yield return null;
            }
            if (battle != encounter || !onBattleStage) yield break;
            combatView = CombatView.Playback;
            playbackInputShield.SetActive(true);
            questionPanel.SetActive(false);
            battlePanel.SetActive(false);
            EventSystem.current?.SetSelectedGameObject(null);
            yield return null;
            var stack = new Stack<IEnumerator>();
            if(encounter?.Frogs!=null)stack.Push(SiegeOutcome(encounter));
            stack.Push(action);
            double deadline = TriviaClock + 30;
            try
            {
                while (stack.Count > 0 && battle == encounter && onBattleStage)
                {
                    if (MenuIsOpen) { yield return null; continue; }
                    if (TriviaClock >= deadline) { Debug.LogWarning("Combat presentation timed out."); break; }
                    var frame = stack.Peek();
                    bool advanced;
                    try { advanced = frame.MoveNext(); }
                    catch (Exception ex) { Debug.LogException(ex); break; }
                    if (!advanced) { (stack.Pop() as IDisposable)?.Dispose(); continue; }
                    if (frame.Current is IEnumerator nested) stack.Push(nested);
                    else yield return frame.Current;
                }
            }
            finally
            {
                ReleaseSiegeVisuals(encounter);
                bool interrupted = stack.Count > 0;
                while (stack.Count > 0) (stack.Pop() as IDisposable)?.Dispose();
                if (interrupted && battleStage && battle == encounter && onBattleStage)
                    battleStage.ResetInterruptedPlayback();
            }
            if (!onBattleStage || battle != encounter) yield break;
            playbackInputShield.SetActive(false);
            UpdateBattleVitals();
            if (!resolvingDefense && battle.PendingDamage > 0)
            {
                combatView = CombatView.Defense;
                ShowBattleTurn();
            }
            else ReviewAnswer();
        }

        private void LayoutCombatAnswers(int count, bool verse)
        {
            RefreshNativeQuestionLayout(verse);
        }
    }
}
