#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        IEnumerator ScriptureReviewCheck()
        {
            ScriptureReadingQA.Run();
            saveId=null;mainTitleMenu.SetActive(false);loadMenu.SetActive(false);occupationBackdrop?.SetActive(false);
            var cards=Resources.LoadAll<BibleQuestionBank>(string.Empty).SelectMany(b=>b.GetReviewedQuestions()).ToArray();
            foreach(var format in new[]{QuestionFormat.MultipleChoice,QuestionFormat.TrueFalse,QuestionFormat.CompleteVerse}){
                var q=cards.Where(q=>q.Format==format).OrderByDescending(q=>ScriptureReading.Passage(q.ScriptureReference).Length).First();
                foreach(var outcome in new[]{"correct","incorrect","timeout"}){
                    activeQuestion=q;trivia=new TriviaAttempt(q);trivia.StartTimer(0);
                    if(outcome=="timeout")trivia.TryExpire(16);
                    else if(format==QuestionFormat.CompleteVerse)trivia.TrySubmitWords(outcome=="correct"?q.WordOrder.ToArray():q.WordOrder.Reverse().ToArray(),1);
                    else trivia.TrySubmit(outcome=="correct"?q.CorrectAnswerId:q.Choices.First(c=>c.Id!=q.CorrectAnswerId).Id,1);
                    CaptureLearning(q,trivia.IsCorrect,trivia.HasTimedOut,trivia);
                    resolvedReference=q.ScriptureReference;resolvedExplanation=q.Explanation;resolvedDetails=outcome;resolvedEffect="Review verification";
                    onBattleStage=false;ReviewAnswer();
                    for(int n=0;n<3;n++)yield return null;
                    var scroll=learningPanel.GetComponentInChildren<ScrollRect>();
                    var reading=scroll.content.GetComponent<TMP_Text>();
                    if(System.Text.RegularExpressions.Regex.Replace(reading.text,@"<[^>]+>","")!=ScriptureReading.Passage(q.ScriptureReference,false))
                        throw new Exception("Missing Scripture review content");
                    if(reading.enableAutoSizing||scroll.verticalScrollbar.gameObject.activeSelf!=(scroll.content.rect.height>scroll.viewport.rect.height+.5f))throw new Exception("Scrollbar does not match passage overflow");
                    scroll.verticalNormalizedPosition=0;
                    yield return "scripture-"+format+"-"+outcome+"-end";
                    scroll.verticalNormalizedPosition=1;
                    yield return "scripture-"+format+"-"+outcome;
                    var before=trivia;
                    learningPanel.GetComponentsInChildren<Button>().First(b=>b.gameObject.name=="Previous answer").onClick.Invoke();
                    if(trivia!=before||!trivia.IsFinished)throw new Exception("History changed resolved attempt");
                    reviewDock.gameObject.SetActive(false);
                }
            }
            var shortCard=cards.First(q=>q.ScriptureReference=="Genesis 10:25");
            CaptureLearning(shortCard,true);ReviewAnswer();
            for(int n=0;n<4;n++)yield return null;
            var shortScroll=learningPanel.GetComponentInChildren<ScrollRect>();
            if(shortScroll.verticalScrollbar.gameObject.activeSelf)throw new Exception("Short verse has unnecessary scrollbar");
            if(learningReviewHeight>=620)throw new Exception("Short verse did not shrink panel");
            if(!learningPanel.GetComponentsInChildren<TMP_Text>().Any(t=>t.text.Contains("Correct \u2014 ")))throw new Exception("Combined heading missing");
            if(shortScroll.content.GetComponent<TMP_Text>().fontSize<28)throw new Exception("Scripture font too small");
            yield return "scripture-short-peleg";
            var savedPosition=layout.positions[PositionIndex(LayoutPart.Result)];
            layout.positions[PositionIndex(LayoutPart.Result)]=new Vector2(.2f,.65f);
            PlaceCombatFrame(reviewDock,LayoutPart.Result);
            if(reviewDock.pivot!=new Vector2(.2f,.65f))throw new Exception("Arrange placement ignored");
            layout.positions[PositionIndex(LayoutPart.Result)]=savedPosition;
            PlaceCombatFrame(reviewDock,LayoutPart.Result);
            reviewDock.gameObject.SetActive(false);
            trivia=null;activeQuestion=null;
            PrepareFormation(2,true);
            var reported=cards.First(q=>q.ScriptureReference=="Psalms 104:5-6");
            CaptureLearning(reported,false);
            reviewing=true;DisplayTactics();
            for(int n=0;n<4;n++)yield return null;
            if(!control.GetComponentInChildren<ScrollRect>()||!control.GetComponentsInChildren<TMP_Text>().Any(t=>System.Text.RegularExpressions.Regex.Replace(t.text,@"<[^>]+>","").Contains("Who laid the foundations")))
                throw new Exception("Formation Scripture missing");
            yield return "scripture-formation-incorrect";
            Debug.Log("PASS Scripture UI: all three formats, correct/wrong/timeout, scroll to final verse, session history, compact short verse, unchanged KJV, Arrange placement and formation review");
        }
    }
}
#endif
