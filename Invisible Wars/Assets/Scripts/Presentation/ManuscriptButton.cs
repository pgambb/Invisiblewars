using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    // Retain Unity's Button input, navigation and disabled behavior. Only the paint changes.
    internal sealed class ManuscriptButton : Button
    {
        private Sprite idle,lit;
        private TMP_Text caption,price;
        private Image cursor,glowImage;
        private bool active,expanded;
        private bool? verdict;
        private ManuscriptMotion inkEffect;
        internal BoardPrototypeController Owner;

        internal void Paint(InkCue cue,float delay=0)
        {
            if(!isActiveAndEnabled||!Owner||!Owner.AllowManuscriptMotion)return;
            if(inkEffect)inkEffect.Play(cue,delay);
            else inkEffect=ManuscriptMotion.Attach(Owner,(RectTransform)transform,cue,delay:delay);
        }

        internal void AnswerState(bool chosen,bool? correct=null)
        {
            verdict=correct;
            Refresh(chosen);
            if(correct.HasValue)Paint(correct.Value?InkCue.Success:InkCue.Error);
        }

        internal void Expand(bool open)
        {
            expanded=open;
            DoStateTransition(currentSelectionState,true);
        }

        internal void Bind(Sprite normal,Sprite selected,TMP_Text nameLabel,TMP_Text cost,Image pointer,Image glow)
        {
            transition=Transition.None;
            idle=normal;lit=selected;caption=nameLabel;price=cost;cursor=pointer;glowImage=glow;
            Refresh(false);
        }

        internal void Refresh(bool chosen)
        {
            active=chosen;
            DoStateTransition(currentSelectionState,true);
        }

        protected override void DoStateTransition(SelectionState state,bool instant)
        {
            if(!idle||!image)return;
            if(verdict.HasValue)
            {
                image.sprite=lit;
                image.color=verdict.Value ? new Color32(116,255,172,255) : new Color32(255,137,123,255);
                caption.color=new Color32(24,20,23,255);
                return;
            }
            bool locked=state==SelectionState.Disabled;
            bool focus=state is SelectionState.Highlighted or SelectionState.Pressed or SelectionState.Selected;
            bool gold=!locked&&(active||expanded||focus);
            bool newlyLit=gold&&image.sprite!=lit;
            image.sprite=gold?lit:idle;
            if(newlyLit)Paint(InkCue.Light);
            image.color=locked?new Color32(160,159,163,246):
                state==SelectionState.Pressed?new Color32(218,200,178,255):Color.white;
            var ink=locked?new Color32(188,184,180,255):gold?new Color32(15,23,43,255):new Color32(255,240,211,255);
            caption.color=ink;
            if(price)price.color=gold||locked?ink:new Color32(255,217,145,255);
            if(cursor)cursor.enabled=gold;
            if(glowImage)
            {
                glowImage.enabled=gold&&state!=SelectionState.Pressed;
                glowImage.color=new Color(1,1,1,.46f);
            }
        }
    }

    public sealed partial class BoardPrototypeController
    {
        private static readonly Dictionary<string,Sprite> manuscript=new();
        private static Sprite InkSprite(string key)
        {
            if(manuscript.TryGetValue(key,out var sprite)&&sprite)return sprite;
            sprite=Resources.Load<Sprite>("Manuscript/"+key);
            if(!sprite)throw new InvalidOperationException("Missing manuscript sprite "+key);
            return manuscript[key]=sprite;
        }

        private static Image InkArt(RectTransform parent,string key,float x,float y,float right,float top)
        {
            var art=new GameObject(key,typeof(RectTransform),typeof(Image)).GetComponent<Image>();
            art.rectTransform.SetParent(parent,false);
            RpgUi.Place(art.rectTransform,x,y,right,top);
            art.sprite=InkSprite(key);
            art.raycastTarget=false;
            return art;
        }

        private ManuscriptButton InkButton(RectTransform parent,string name,float x,float y,float right,float top,Action run)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(Image),typeof(ManuscriptButton));
            var rect=(RectTransform)obj.transform;
            rect.SetParent(parent,false);
            RpgUi.Place(rect,x,y,right,top);
            var button=obj.GetComponent<ManuscriptButton>();
            button.Owner=this;
            button.targetGraphic=obj.GetComponent<Image>();
            button.onClick.AddListener(()=>run());
            return button;
        }
    }
}
