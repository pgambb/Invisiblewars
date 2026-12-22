using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        sealed class LearningEntry { internal string Outcome,Reading; internal bool Correct; }
        readonly List<LearningEntry> learningHistory=new();
        TriviaAttempt lastLearningAttempt;
        LearningEntry currentLearning;
        void CaptureLearning(BibleQuestion question,bool correct,bool timeout=false,TriviaAttempt attempt=null)
        {
            if(attempt!=null&&ReferenceEquals(lastLearningAttempt,attempt))return;
            lastLearningAttempt=attempt;
            currentLearning=new LearningEntry{Outcome=timeout?"Time expired":correct?"Correct":"Incorrect",
                Correct=correct,Reading=ScriptureReading.Review(question)};
            learningHistory.Add(currentLearning);
        }
        RectTransform CreateLearningReview(RectTransform parent,string summary,Action proceed,string continueLabel="Continue",Action alternate=null,string alternateLabel=null)
        {
            readingExpanded=true;
            PlaceCombatFrame(parent,LayoutPart.Result);
            var root=AddPanel("Learning review",parent,Vector2.zero,Vector2.one);
            root.GetComponent<Image>().color=Color.clear;
            var heading=ShopText(root,"",.025f,.87f,.76f,.98f,24,RpgUi.Ivory,TextAlignmentOptions.Left);
            heading.fontStyle=FontStyles.Bold;
            var view=AddPanel("Scripture viewport",root,new Vector2(.025f,.06f),new Vector2(.765f,.85f));
            view.GetComponent<Image>().color=new Color(0,0,0,.15f);
            view.gameObject.AddComponent<RectMask2D>();
            var scroll=view.gameObject.AddComponent<ScrollRect>();
            scroll.viewport=view;scroll.horizontal=false;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=45;
            var text=ShopText(view,"",0,1,1,1,21,RpgUi.Ivory,TextAlignmentOptions.TopLeft);
            text.enableAutoSizing=false;text.fontSize=21;text.richText=false;
            text.overflowMode=TextOverflowModes.Overflow;
            var content=text.rectTransform;content.anchorMin=Vector2.up;content.anchorMax=Vector2.one;content.pivot=Vector2.up;
            content.offsetMin=new Vector2(10,0);content.offsetMax=new Vector2(-24,0);
            scroll.content=content;
            var track=AddPanel("Scripture scrollbar",view,new Vector2(.977f,0),Vector2.one);
            track.GetComponent<Image>().color=new Color(0,0,0,.4f);
            var handle=AddPanel("Thumb",track,Vector2.zero,Vector2.one);handle.GetComponent<Image>().color=RpgUi.Gold;
            var bar=track.gameObject.AddComponent<Scrollbar>();bar.handleRect=handle;bar.targetGraphic=handle.GetComponent<Image>();
            bar.direction=Scrollbar.Direction.BottomToTop;scroll.verticalScrollbar=bar;
            var next=AddButton(continueLabel,root,.80f,.975f,()=>{readingExpanded=false;proceed();},.72f,.93f);
            if(alternate!=null)AddButton(alternateLabel,root,.80f,.975f,()=>{readingExpanded=false;alternate();},.54f,.69f);
            int index=learningHistory.IndexOf(currentLearning);
            Button prior=null,later=null;
            var count=ShopText(root,"",.79f,.43f,.98f,.51f,17,RpgUi.Ivory);
            void Show(int value){
                index=Mathf.Clamp(value,0,learningHistory.Count-1);
                var entry=learningHistory[index];
                heading.text=entry.Outcome;heading.color=entry.Correct?CorrectAnswerColor:IncorrectAnswerColor;
                text.text=entry.Reading+(entry==currentLearning&&!string.IsNullOrEmpty(summary)?"\n\nCombat result\n"+summary:"");
                Canvas.ForceUpdateCanvases();
                content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,text.GetPreferredValues(text.text,content.rect.width,0).y+24);
                scroll.verticalNormalizedPosition=1;
                count.text=$"Answer {index+1} / {learningHistory.Count}";
                if(prior)prior.interactable=index>0;
                if(later)later.interactable=index<learningHistory.Count-1;
            }
            prior=AddButton("Previous answer",root,.80f,.975f,()=>Show(index-1),.25f,.40f);
            later=AddButton("Next answer",root,.80f,.975f,()=>Show(index+1),.06f,.21f);
            Show(index);
            return root;
        }
    }
}
