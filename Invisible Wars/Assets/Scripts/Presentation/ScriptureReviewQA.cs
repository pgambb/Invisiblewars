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
        static TriviaAttempt ReviewAttempt(BibleQuestion q,string outcome,out string heading)
        {
            var attempt=new TriviaAttempt(q);
            attempt.StartTimer(0);
            if(outcome=="timeout"){
                attempt.TryExpire(16);
                heading="Time expired — No answer submitted";
                return attempt;
            }
            bool correct=outcome=="correct";
            heading=correct?"Correct — ":"Incorrect — ";
            if(q.IsOrdered){
                var words=correct?q.WordOrder.ToArray():q.WordOrder.Reverse().ToArray();
                attempt.TrySubmitWords(words,1);
                for(int i=0;i<words.Length;i++)
                    heading+=(i==0?"":"; ")+(i+1)+". "+q.Choices.First(c=>c.Id==words[i]).Text;
            }else{
                var choice=q.Choices.First(c=>(c.Id==q.CorrectAnswerId)==correct);
                attempt.TrySubmit(choice.Id,1);
                heading+=choice.Text;
            }
            if(!attempt.IsAnswered||attempt.IsCorrect!=correct)throw new Exception("Unexpected review grade");
            return attempt;
        }

        // Inspect the rendered lines, independently of the sizing calculation.
        static void CheckReviewSpacing(ScrollRect scroll)
        {
            Canvas.ForceUpdateCanvases();
            var body = scroll.content;
            var labels = body.GetComponentsInChildren<TMP_Text>();
            float bottom = 0;
            foreach (var label in labels)
            {
                label.ForceMeshUpdate();
                float top = label == labels[0] ? 0 : -label.rectTransform.offsetMax.y;
                if (top < bottom + 4 && label != labels[0])
                    throw new Exception($"Overlapping review at width {body.rect.width}: next block {top}, prior bottom {bottom}");
                var info = label.textInfo;
                bottom = top - info.lineInfo[info.lineCount-1].descender;
            }
            if (bottom > body.rect.height + .5f) throw new Exception("Last result line outside scroll content");
        }

        IEnumerator ScriptureReviewCheck()
        {
            ScriptureReadingQA.Run();
            saveId=null;mainTitleMenu.SetActive(false);loadMenu.SetActive(false);occupationBackdrop?.SetActive(false);
            var cards=Resources.LoadAll<BibleQuestionBank>(string.Empty).SelectMany(b=>b.GetReviewedQuestions()).ToArray();
            foreach(var format in new[]{QuestionFormat.MultipleChoice,QuestionFormat.TrueFalse,QuestionFormat.CompleteVerse}){
                var q=cards.Where(q=>q.Format==format).OrderByDescending(q=>ScriptureReading.Passage(q.ScriptureReference).Length).First();
                foreach(var outcome in new[]{"correct","incorrect","timeout"}){
                    activeQuestion=q;
                    trivia=ReviewAttempt(q,outcome,out string heading);
                    CaptureLearning(q,trivia);
                    resolvedEffect="";
                    onBattleStage=false;ReviewAnswer();
                    for(int n=0;n<3;n++)yield return null;
                    var scroll=learningPanel.GetComponentInChildren<ScrollRect>();
                    CheckReviewSpacing(scroll);
                    var reading=scroll.content.GetComponent<TMP_Text>();
                    var labels=learningPanel.GetComponentsInChildren<TMP_Text>();
                    if(!labels.Any(t=>t.text==heading)||labels.Count(t=>t.text==q.ScriptureReference+" (KJV)")!=1)
                        throw new Exception("Incorrect review heading or reference: "+heading);
                    if(!reading.text.Contains("<color=#E8C477>")||reading.text!=ScriptureReading.Review(q))
                        throw new Exception("Lost answer highlighting");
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
            // Reproduce the fully highlighted passage from the Sandal Runner report.
            var originalSize = layout.size;
            currentLearning = new LearningEntry {
                Outcome = "Incorrect", Answer = "Figs and almonds", Reference = "Numbers 13:23 (KJV)",
                Reading = "<color=#E8C477>" + ScriptureReading.Passage("Numbers 13:23", false) + "</color>"
            };
            learningHistory.Add(currentLearning);
            resolvedEffect = "Sandal Runner Miss";
            layout.size = 0;
            ReviewAnswer();
            foreach (var size in new[]{0,1,2,3})
            {
                layout.size = size;
                RefreshBattleFrames();
                for(int n=0; n<3; n++) yield return null;
                yield return "scripture-numbers-"+size;
                CheckReviewSpacing(learningPanel.GetComponentInChildren<ScrollRect>());
            }
            layout.size = originalSize;
            resolvedEffect = "";
            reviewDock.gameObject.SetActive(false);
            Debug.Log("PASS Numbers 13:23 combat summary spacing at all four Arrange UI sizes");
            var shortCard=cards.First(q=>q.ScriptureReference=="Genesis 10:25");
            trivia=ReviewAttempt(shortCard,"correct",out _);
            CaptureLearning(shortCard,trivia);ReviewAnswer();
            for(int n=0;n<4;n++)yield return null;
            var shortScroll=learningPanel.GetComponentInChildren<ScrollRect>();
            CheckReviewSpacing(shortScroll);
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
            CaptureLearning(reported,ReviewAttempt(reported,"incorrect",out string formationHeading));
            reviewing=true;DisplayTactics();
            for(int n=0;n<4;n++)yield return null;
            if(!control.GetComponentInChildren<ScrollRect>()||!control.GetComponentsInChildren<TMP_Text>().Any(t=>System.Text.RegularExpressions.Regex.Replace(t.text,@"<[^>]+>","").Contains("Who laid the foundations")))
                throw new Exception("Formation Scripture missing");
            if(!control.GetComponentsInChildren<TMP_Text>().Any(t=>t.text==formationHeading))
                throw new Exception("Formation review lost the selected answer");
            CheckReviewSpacing(control.GetComponentInChildren<ScrollRect>());
            yield return "scripture-formation-incorrect";

            // Replay the reported Jacob card through the same combat history panel.
            var books=cards.First(q=>q.Id=="bookorder26.7-9-16-17-19");
            foreach(bool swapped in new[]{false,true}){
                var attempt=new TriviaAttempt(books);
                attempt.StartTimer(0);
                var ids=new[]{"book-7","book-9","book-16","book-17","book-19"};
                if(swapped)(ids[2],ids[3])=(ids[3],ids[2]);
                if(!attempt.TrySubmitWords(ids,1)||attempt.IsCorrect==swapped)throw new Exception("Jacob book grade");
                CaptureLearning(books,attempt);
                DisplayTactics();
                for(int n=0;n<4;n++)yield return null;
                string expected=swapped?"Incorrect — 1. Judges; 2. 1 Samuel; 3. Esther; 4. Nehemiah; 5. Psalms"
                    :"Correct — 1. Judges; 2. 1 Samuel; 3. Nehemiah; 4. Esther; 5. Psalms";
                var labels=control.GetComponentsInChildren<TMP_Text>();
                if(!labels.Any(t=>t.text==expected)||!labels.Any(t=>t.text=="KJV Bible positions\n\n7. Judges\n9. 1 Samuel\n16. Nehemiah\n17. Esther\n19. Psalms"))
                    throw new Exception("Jacob book review");
                yield return swapped?"scripture-jacob-swapped":"scripture-jacob-correct";
            }
            Debug.Log("PASS Scripture Jacob book order, swapped pair and canonical positions in formation");
            Debug.Log("PASS Scripture UI: all three formats, correct/wrong/timeout, scroll to final verse, session history, compact short verse, unchanged KJV, Arrange placement and formation review");
        }
    }
}
#endif
