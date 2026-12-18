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
        private enum CombatView { Commands, Question, Confirmation, Playback, Defense, Review }
        private CombatView combatView;
        private bool onBattleStage;
        private int presentedHeroHp;
        private RectTransform reviewDock;
        private GameObject playbackInputShield;
        private TMP_Text reviewOutcome, reviewEffect, reviewReading, reviewPassage;
        private Button reviewContinue, readScripture, nextPage, priorPage;
        private string resolvedReference, resolvedExplanation, resolvedEffect, resolvedDetails;

        private void CreateCombatReview(Transform screen)
        {
            var shield = AddPanel("Combat playback input", screen, Vector2.zero, Vector2.one);
            shield.GetComponent<Image>().color = Color.clear;
            playbackInputShield = shield.gameObject;
            playbackInputShield.SetActive(false);
            reviewDock = AddPanel("Combat review", screen, Vector2.zero, Vector2.one);
            RpgUi.Frame(reviewDock, RpgUi.Gold);
            reviewOutcome = DockText("Outcome", reviewDock, .03f,.66f,.35f,.94f,22,RpgUi.Ivory);
            reviewEffect = DockText("Combat summary", reviewDock,.03f,.09f,.37f,.66f,18,RpgUi.Ivory);
            reviewReading = DockText("Scripture reference and explanation", reviewDock,.40f,.10f,.76f,.91f,18,RpgUi.Ivory);
            reviewContinue = AddButton("Continue",reviewDock,.79f,.98f,CloseQuestion,.10f,.44f);
            readScripture = AddButton("Read Scripture",reviewDock,.79f,.98f,ToggleReading,.54f,.89f);
            reviewPassage = DockText("Full reading",reviewDock,.04f,.25f,.76f,.94f,20,RpgUi.Ivory);
            reviewPassage.enableAutoSizing = false;
            reviewPassage.fontSize = 19;
            reviewPassage.overflowMode = TextOverflowModes.Page;
            priorPage = AddButton("Previous page",reviewDock,.04f,.23f,()=>TurnPage(-1),.04f,.21f);
            nextPage = AddButton("Next page",reviewDock,.26f,.45f,()=>TurnPage(1),.04f,.21f);
            reviewDock.gameObject.SetActive(false);
        }

        private void TurnPage(int direction)
        {
            reviewPassage.ForceMeshUpdate();
            int pages = Mathf.Max(1,reviewPassage.textInfo.pageCount);
            int page = Mathf.Clamp(reviewPassage.pageToDisplay + direction,1,pages);
            reviewPassage.pageToDisplay = page;
            priorPage.interactable = page > 1;
            nextPage.interactable = page < pages;
        }

        private void ToggleReading()
        {
            if (!MenuIsOpen && combatView == CombatView.Review)
                LayoutReading(!reviewPassage.gameObject.activeSelf);
        }

        private void LayoutReading(bool expanded)
        {
            readingExpanded = expanded;
            PlaceCombatFrame(reviewDock,LayoutPart.Result);
            reviewPassage.gameObject.SetActive(expanded);
            priorPage.gameObject.SetActive(expanded);
            nextPage.gameObject.SetActive(expanded);
            reviewOutcome.gameObject.SetActive(!expanded);
            reviewEffect.gameObject.SetActive(!expanded);
            reviewReading.gameObject.SetActive(!expanded);
            readScripture.GetComponentInChildren<TMP_Text>().text = constructFighting && !expanded ? "Combat details" : expanded ? "Back to result" : "Read Scripture";
            if (expanded)
            {
                Canvas.ForceUpdateCanvases();
                reviewPassage.pageToDisplay = 1;
                TurnPage(0);
            }
        }

        private IEnumerator ReviewBoardAnswer(TriviaAttempt attempt)
        {
            double until = TriviaClock + .55;
            while (trivia == attempt && (MenuIsOpen || TriviaClock < until)) yield return null;
            if (trivia == attempt) ReviewAnswer();
        }

        private void ReviewAnswer()
        {
            if (trivia == null) return;
            combatView = CombatView.Review;
            questionPanel.SetActive(false);
            battlePanel.SetActive(false);
            reviewDock.gameObject.SetActive(true);
            reviewOutcome.text = trivia.HasTimedOut ? "Time expired" : trivia.IsCorrect ? "Correct" : "Incorrect";
            reviewOutcome.color = trivia.IsCorrect ? new Color32(151,222,159,255) : new Color32(248,170,149,255);
            string effect = resolvedEffect.Trim();
            int line = effect.IndexOf('\n');
            reviewEffect.text = line > 0 ? effect.Substring(0,line) : effect;
            if (onBattleStage && battle.HasEmberMantle && !battle.IsFinished)
            {
                battleStage.SetEmberMantle(battle.MantleHot, reduceStoryMotion);
                reviewEffect.text += battle.MantleHot
                    ? (battle.ReachAttack ? "\nMantle hot. Your whip stays outside the flames." : $"\nMantle hot. Next attack: {battle.EnemyChance(25)}% burn risk on melee contact.")
                    : "\nMantle cool. Next attack: melee contact is safe.";
            }
            reviewReading.text = resolvedReference + "\n" + resolvedExplanation;
            reviewPassage.text = resolvedReference + "\n\n" + resolvedExplanation + "\n\n" + resolvedDetails + "\n" + effect;
            LayoutReading(false);
            EventSystem.current?.SetSelectedGameObject(reviewContinue.gameObject);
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
            combatTooltip.gameObject.SetActive(false);
            EventSystem.current?.SetSelectedGameObject(null);
            yield return null;
            var stack = new Stack<IEnumerator>();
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
            var panel = (RectTransform)questionPanel.transform;
            PlaceCombatFrame(panel,LayoutPart.Question);
            RpgUi.Place(questionPlate,0,0,1,1);
            RpgUi.Place(questionPrompt.rectTransform,.035f,verse ? .59f : .56f,.965f,.85f);
            bool wisdom = wisdomButton != null && wisdomButton.gameObject.activeSelf;
            float floor = wisdom ? .12f : .035f;
            int rows = Mathf.Max(1,(count + 1) / 2);
            int shown = 0;
            foreach (var button in answerButtons)
            {
                if (!button.gameObject.activeSelf) continue;
                int columns = verse ? 4 : 2;
                float width = .94f / columns;
                float left = .03f + (shown % columns)*width;
                float height = verse ? .13f : (.54f-floor)/rows;
                float top = (verse ? .43f : .54f) - shown/columns*height;
                RpgUi.Place((RectTransform)button.transform,left,top-height+.012f,left+width-.008f,top);
                shown++;
            }
            if (verse)
            {
                for(int i=0;i<verseBlanks.Length;i++)
                    RpgUi.Place((RectTransform)verseBlanks[i].transform,.04f+i*.23f,.445f,.26f+i*.23f,.58f);
                RpgUi.Place((RectTransform)verseSubmit.transform,.37f,.02f,.67f,.16f);
            }
            if (wisdomButton != null && wisdomButton.gameObject.activeSelf)
                RpgUi.Place((RectTransform)wisdomButton.transform,.03f,.002f,.36f,.085f);
        }
    }
}
