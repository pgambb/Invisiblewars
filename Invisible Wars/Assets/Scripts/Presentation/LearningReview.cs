using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        sealed class LearningEntry { internal string Outcome,Answer,Reference,Reading; internal bool Correct; }
        readonly List<LearningEntry> learningHistory=new();
        TriviaAttempt lastLearningAttempt;
        LearningEntry currentLearning;
        static string SubmittedAnswer(BibleQuestion question, TriviaAttempt attempt)
        {
            if (!attempt.IsAnswered) return "No answer submitted";
            string Choice(string id) => question.Choices.First(c => c.Id == id).Text;
            if (!question.IsOrdered) return Choice(attempt.AnswerId);
            return string.Join("; ", attempt.SubmittedWords.Select((id, i) => $"{i + 1}. {Choice(id)}"));
        }

        void CaptureLearning(BibleQuestion question, TriviaAttempt attempt)
        {
            if (ReferenceEquals(lastLearningAttempt, attempt)) return;
            lastLearningAttempt = attempt;
            currentLearning = new LearningEntry
            {
                Outcome = attempt.HasTimedOut ? "Time expired" : attempt.IsCorrect ? "Correct" : "Incorrect",
                Correct = attempt.IsCorrect,
                Answer = SubmittedAnswer(question, attempt),
                Reference = question.Format == QuestionFormat.BookOrder ? "Correct order" : question.ScriptureReference + " (KJV)",
                Reading = ScriptureReading.Review(question)
            };
            learningHistory.Add(currentLearning);
        }
        RectTransform CreateLearningReview(RectTransform parent,string summary,Action proceed,string continueLabel="Continue",Action alternate=null,string alternateLabel=null)
        {
            readingExpanded=true;
            PlaceCombatFrame(parent,LayoutPart.Result);
            var root=AddPanel("Learning review",parent,Vector2.zero,Vector2.one);
            root.GetComponent<Image>().color=Color.clear;
            void Box(RectTransform rect,float left,float top,float right,float height){
                rect.anchorMin=new Vector2(0,1);rect.anchorMax=Vector2.one;rect.pivot=new Vector2(.5f,1);
                rect.offsetMin=new Vector2(left,-top-height);rect.offsetMax=new Vector2(-right,-top);
            }
            var heading=ShopText(root,"",0,0,1,1,26,RpgUi.Ivory,TextAlignmentOptions.TopLeft);
            heading.fontStyle=FontStyles.Bold;heading.enableAutoSizing=false;heading.fontSize=26;heading.richText=false;
            var reference=ShopText(root,"",0,0,1,1,22,RpgUi.Gold,TextAlignmentOptions.TopLeft);
            reference.enableAutoSizing=false;reference.fontSize=22;reference.richText=false;
            var view=AddPanel("Scripture viewport",root,Vector2.zero,Vector2.one);
            view.GetComponent<Image>().color=Color.clear;
            view.gameObject.AddComponent<RectMask2D>();
            var scroll=view.gameObject.AddComponent<ScrollRect>();
            scroll.viewport=view;scroll.horizontal=false;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=45;
            var text=ShopText(view,"",0,1,1,1,28,RpgUi.Ivory,TextAlignmentOptions.TopLeft);
            text.enableAutoSizing=false;text.fontSize=28;text.richText=true;
            text.overflowMode=TextOverflowModes.Overflow;
            var content=text.rectTransform;content.anchorMin=Vector2.up;content.anchorMax=Vector2.one;content.pivot=Vector2.up;
            content.offsetMin=Vector2.zero;content.offsetMax=new Vector2(-22,0);
            scroll.content=content;
            var track=AddPanel("Scripture scrollbar",view,new Vector2(1,0),Vector2.one);
            track.offsetMin=new Vector2(-10,0);
            track.GetComponent<Image>().color=new Color(0,0,0,.4f);
            var handle=AddPanel("Thumb",track,Vector2.zero,Vector2.one);handle.GetComponent<Image>().color=RpgUi.Gold;
            var bar=track.gameObject.AddComponent<Scrollbar>();bar.handleRect=handle;bar.targetGraphic=handle.GetComponent<Image>();
            bar.direction=Scrollbar.Direction.BottomToTop;scroll.verticalScrollbar=bar;
            scroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;
            var next=AddButton(continueLabel,root,.80f,.975f,()=>{readingExpanded=false;proceed();},0,1);
            Button alt=alternate==null?null:AddButton(alternateLabel,root,.60f,.78f,()=>{readingExpanded=false;alternate();},0,1);
            int index=learningHistory.IndexOf(currentLearning);
            Button prior=null,later=null;
            var count=ShopText(root,"",0,0,1,1,19,RpgUi.Ivory);
            void Footer(RectTransform rect,float left,float right){
                rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.right;
                rect.offsetMin=new Vector2(left,16);rect.offsetMax=new Vector2(-right,58);
            }
            void Show(int value){
                index=Mathf.Clamp(value,0,learningHistory.Count-1);
                var entry=learningHistory[index];
                heading.text=entry.Outcome+" — "+entry.Answer;heading.color=entry.Correct?CorrectAnswerColor:IncorrectAnswerColor;
                reference.text=entry.Reference;text.text=entry.Reading;
                float width=SampleSize(LayoutPart.Result).x;
                float titleHeight=Mathf.Max(34,heading.GetPreferredValues(heading.text,width-48,0).y+4);
                float referenceHeight=Mathf.Max(28,reference.GetPreferredValues(reference.text,width-48,0).y+4);
                float top=22+titleHeight+8+referenceHeight+16;
                float bodyHeight=text.GetPreferredValues(text.text,width-70,0).y+8;
                learningReviewHeight=Mathf.Clamp(top+bodyHeight+80,240,620);
                PlaceCombatFrame(parent,LayoutPart.Result);
                Box(heading.rectTransform,24,22,24,titleHeight);
                Box(reference.rectTransform,24,30+titleHeight,24,referenceHeight);
                Box(view,24,top,24,learningReviewHeight-top-80);
                Footer((RectTransform)prior.transform,24,width-66);
                Footer(count.rectTransform,74,width-210);
                Footer((RectTransform)later.transform,218,width-260);
                Footer((RectTransform)next.transform,width-190,24);
                if(alt)Footer((RectTransform)alt.transform,width-370,204);
                Canvas.ForceUpdateCanvases();
                content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,bodyHeight);
                scroll.StopMovement();scroll.verticalNormalizedPosition=1;
                track.gameObject.SetActive(bodyHeight>view.rect.height+.5f);
                count.text=$"{index+1} / {learningHistory.Count}";
                prior.interactable=index>0;later.interactable=index<learningHistory.Count-1;
            }
            prior=AddButton("‹",root,0,1,()=>Show(index-1),0,1);
            later=AddButton("›",root,0,1,()=>Show(index+1),0,1);
            prior.gameObject.name="Previous answer";later.gameObject.name="Next answer";
            Show(index);
            return root;
        }
    }
}
