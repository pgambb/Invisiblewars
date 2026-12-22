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
                    if(!reading.text.Contains(ScriptureReading.Passage(q.ScriptureReference))||!reading.text.Contains(ScriptureReading.Answer(q))||!reading.text.Contains(q.Explanation))
                        throw new Exception("Missing Scripture review content");
                    if(reading.enableAutoSizing||scroll.content.rect.height<=scroll.viewport.rect.height)throw new Exception("Long passage not scrollable");
                    scroll.verticalNormalizedPosition=0;
                    yield return "scripture-"+format+"-"+outcome+"-end";
                    scroll.verticalNormalizedPosition=1;
                    yield return "scripture-"+format+"-"+outcome;
                    var before=trivia;
                    learningPanel.GetComponentsInChildren<Button>().First(b=>b.GetComponentInChildren<TMP_Text>().text=="Previous answer").onClick.Invoke();
                    if(trivia!=before||!trivia.IsFinished)throw new Exception("History changed resolved attempt");
                    reviewDock.gameObject.SetActive(false);
                }
            }
            trivia=null;activeQuestion=null;
            PrepareFormation(2,true);
            var reported=cards.First(q=>q.ScriptureReference=="Psalms 104:5-6");
            CaptureLearning(reported,false);
            reviewing=true;DisplayTactics();
            for(int n=0;n<4;n++)yield return null;
            if(!control.GetComponentInChildren<ScrollRect>()||!control.GetComponentsInChildren<TMP_Text>().Any(t=>t.text.Contains("Who laid the foundations")))
                throw new Exception("Formation Scripture missing");
            yield return "scripture-formation-incorrect";
            Debug.Log("PASS Scripture UI: all three formats, correct/wrong/timeout, scroll to final verse, session history and formation review");
        }
    }
}
#endif
