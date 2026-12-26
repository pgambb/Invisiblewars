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
        sealed class LearningEntry { internal string Outcome,Answer,Reference,Reading,Note,Summary; internal bool Correct; }
        readonly List<LearningEntry> learningHistory=new();
        TriviaAttempt lastLearningAttempt;
        private Action refreshReviewWidth;
        private const float ReviewPreviewHeight=340;

        private static string ReviewNote(BibleQuestion question,string reading)
        {
            if(question.Format==QuestionFormat.BookOrder||string.IsNullOrWhiteSpace(question.Explanation))return null;
            // Some explanations repeat the entire passage, without its paragraph breaks.
            string Plain(string s)=>System.Text.RegularExpressions.Regex.Replace(s.Trim(),@"\s+"," ");
            string verse=System.Text.RegularExpressions.Regex.Replace(reading,"<[^>]+>","");
            return Plain(verse)==Plain(question.Explanation)?null:question.Explanation;
        }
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
            string reading=ScriptureReading.Review(question);
            currentLearning = new LearningEntry
            {
                Outcome = attempt.HasTimedOut ? "Time expired" : attempt.IsCorrect ? "Correct" : "Incorrect",
                Correct = attempt.IsCorrect,
                Answer = SubmittedAnswer(question, attempt),
                Reference = question.Format == QuestionFormat.BookOrder ? "Correct order" : question.ScriptureReference + " (KJV)",
                Note = ReviewNote(question,reading),
                Reading = reading
            };
            learningHistory.Add(currentLearning);
        }
        // Keep ScriptureReading's source and exact highlight spans intact. On light
        // parchment, print the illuminated words in dark red instead of pale gold.
        private sealed class RubricText : ITextPreprocessor
        {
            public string PreprocessText(string value)=>value.Replace("<color=#E8C477>","<color=#912B18><b>").Replace("</color>","</b></color>");
        }

        RectTransform CreateLearningReview(RectTransform parent,string summary,Action proceed,string continueLabel="Continue",Action alternate=null,string alternateLabel=null,LearningEntry sample=null)
        {
            bool preview=sample!=null;
            var entries=preview?new List<LearningEntry>{sample}:learningHistory;
            var selected=sample??currentLearning;
            selected.Summary=summary;
            if(!preview)readingExpanded=true;
            parent.GetComponent<Image>().color=Color.clear;
            var root=AddPanel("Learning review",parent,Vector2.zero,Vector2.one);
            ManuscriptPage(root,preview);
            var band=GearPanel(root,"Outcome ribbon",0,0,1,1,Color.clear);
            var ribbon=InkHeading(band);
            var book=InkArt(root,"bible",0,0,1,1);
            book.preserveAspect=true;
            void Box(RectTransform rect,float left,float top,float right,float height){
                rect.anchorMin=new Vector2(0,1);rect.anchorMax=Vector2.one;rect.pivot=new Vector2(.5f,1);
                rect.offsetMin=new Vector2(left,-top-height);rect.offsetMax=new Vector2(-right,-top);
            }
            var heading=ShopText(root,"",0,0,1,1,26,RpgUi.Ivory,TextAlignmentOptions.TopLeft);
            heading.fontStyle=FontStyles.Bold;heading.enableAutoSizing=false;heading.fontSize=26;heading.richText=false;
            var reference=ShopText(root,"",0,0,1,1,22,Rubric,TextAlignmentOptions.TopLeft);
            reference.fontStyle=FontStyles.Bold;reference.enableAutoSizing=false;reference.fontSize=22;reference.richText=false;
            var view=AddPanel("Scripture viewport",root,Vector2.zero,Vector2.one);
            view.GetComponent<Image>().color=Color.clear;
            view.gameObject.AddComponent<RectMask2D>();
            var scroll=view.gameObject.AddComponent<ScrollRect>();
            scroll.viewport=view;scroll.horizontal=false;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=45;
            var text=ShopText(view,"",0,1,1,1,28,PageInk,TextAlignmentOptions.TopLeft);
            text.textPreprocessor=new RubricText();
            text.enableAutoSizing=false;text.fontSize=28;text.richText=true;
            text.overflowMode=TextOverflowModes.Overflow;
            var content=text.rectTransform;content.anchorMin=Vector2.up;content.anchorMax=Vector2.one;content.pivot=Vector2.up;
            const float inset = 52, scrollGutter = 22;
            content.offsetMin=Vector2.zero;content.offsetMax=new Vector2(-scrollGutter,0);
            scroll.content=content;
            var note=ShopText(content,"",0,0,1,1,22,Rubric,TextAlignmentOptions.TopLeft);
            note.richText=false;note.enableAutoSizing=false;note.fontSize=22;
            var details=ShopText(content,"",0,0,1,1,20,PageInk,TextAlignmentOptions.TopLeft);
            details.enableAutoSizing=false;details.fontSize=20;details.fontStyle=FontStyles.Bold;
            var track=AddPanel("Scripture scrollbar",view,new Vector2(1,0),Vector2.one);
            track.offsetMin=new Vector2(-10,0);
            track.GetComponent<Image>().color=new Color(0,0,0,.4f);
            var handle=AddPanel("Thumb",track,Vector2.zero,Vector2.one);handle.GetComponent<Image>().color=Rubric;
            var bar=track.gameObject.AddComponent<Scrollbar>();bar.handleRect=handle;bar.targetGraphic=handle.GetComponent<Image>();
            bar.direction=Scrollbar.Direction.BottomToTop;scroll.verticalScrollbar=bar;
            scroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;
            var next=PageButton(continueLabel,root,.80f,.975f,()=>{readingExpanded=false;proceed();},0,1);
            Button alt=alternate==null?null:PageButton(alternateLabel,root,.60f,.78f,()=>{readingExpanded=false;alternate();},0,1);
            int index=entries.IndexOf(selected);
            Button prior=null,later=null;
            var count=ShopText(root,"",0,0,1,1,19,PageInk);
            // Keep the history group and action buttons at fixed widths even when
            // Arrange UI changes the underlying page width from 1040 to 940.
            void Footer(RectTransform rect,float left,float right)
            {
                rect.anchorMin=rect.anchorMax=left<0?Vector2.right:Vector2.zero;
                rect.offsetMin=new Vector2(left,29);rect.offsetMax=new Vector2(right,81);
            }
            float measuredWidth=0;
            void Show(int value){
                index=Mathf.Clamp(value,0,entries.Count-1);
                var entry=entries[index];
                heading.text=entry.Outcome+" — "+entry.Answer;heading.color=entry.Correct?CorrectAnswerColor:IncorrectAnswerColor;
                reference.text=entry.Reference;text.text=entry.Reading;
                float width=measuredWidth=SampleSize(LayoutPart.Result).x;
                float titleHeight=Mathf.Max(40,heading.GetPreferredValues(heading.text,width-258,0).y+6);
                float referenceHeight=Mathf.Max(31,reference.GetPreferredValues(reference.text,width-160,0).y+5);
                float top=62+titleHeight+referenceHeight;
                float bodyWidth = width - 2 * inset - scrollGutter;
                // Measuring the raw string skips RubricText. Measure the label itself so
                // wrapping includes the bold highlight used by the rendered passage.
                float bodyHeight = text.GetPreferredValues(bodyWidth, 0).y + 8;
                void Append(TMP_Text line,string value)
                {
                    line.gameObject.SetActive(!string.IsNullOrWhiteSpace(value));
                    if(!line.gameObject.activeSelf)return;
                    line.text=value;
                    float height = line.GetPreferredValues(bodyWidth, 0).y + 6;
                    Box(line.rectTransform,0,bodyHeight+8,0,height);
                    bodyHeight+=height+8;
                }
                Append(note,entry.Note);
                Append(details,entry.Summary);
                float height=preview?ReviewPreviewHeight:Mathf.Clamp(top+bodyHeight+100,300,620);
                if(!preview)
                {
                    learningReviewHeight=height;
                    PlaceCombatFrame(parent,LayoutPart.Result);
                }
                Box(band,35,23,35,titleHeight+21);
                Box(heading.rectTransform,111,33,147,titleHeight);
                book.rectTransform.anchorMin=book.rectTransform.anchorMax=Vector2.up;
                book.rectTransform.offsetMin=new Vector2(52,-49-titleHeight-referenceHeight);
                book.rectTransform.offsetMax=new Vector2(94,-49-titleHeight);
                Box(reference.rectTransform,105,50+titleHeight,55,referenceHeight);
                Box(view,inset,top,inset,height-top-97);
                Footer((RectTransform)prior.transform,51,127);
                Footer(count.rectTransform,131,241);
                Footer((RectTransform)later.transform,245,321);
                Footer((RectTransform)next.transform,-283,-51);
                if(alt)Footer((RectTransform)alt.transform,-493,-294);
                Canvas.ForceUpdateCanvases();
                content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,bodyHeight);
                scroll.StopMovement();scroll.verticalNormalizedPosition=1;
                track.gameObject.SetActive(bodyHeight>view.rect.height+.5f);
                count.text=$"{index+1} / {entries.Count}";
                prior.interactable=index>0;later.interactable=index<entries.Count-1;
            }
            prior=PageButton("‹",root,0,1,()=>Show(index-1),0,1);
            later=PageButton("›",root,0,1,()=>Show(index+1),0,1);
            prior.gameObject.name="Previous answer";later.gameObject.name="Next answer";
            Show(index);
            if(!preview)
                ManuscriptMotion.Attach(this,ribbon,selected.Correct?InkCue.Success:InkCue.Error);
            if(!preview)refreshReviewWidth=()=>{
                if(!root||!root.gameObject.activeInHierarchy||measuredWidth==SampleSize(LayoutPart.Result).x)return;
                float position=scroll.verticalNormalizedPosition;
                Show(index);
                scroll.verticalNormalizedPosition=position;
            };
            return root;
        }
    }
}
