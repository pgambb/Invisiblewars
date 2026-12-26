using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static readonly Color PageInk=new Color32(24,31,54,255);
        private static readonly Color Rubric=new Color32(116,47,24,255);

        private void ManuscriptPage(RectTransform frame,bool preview=false)
        {
            var paper=frame.GetComponent<Image>();
            paper.sprite=InkSprite("parchment");
            paper.type=Image.Type.Sliced;
            paper.color=Color.white;
            if(!preview)ManuscriptMotion.Attach(this,frame,InkCue.Unfold,true);
        }

        private static RectTransform InkHeading(RectTransform row)
        {
            var ink=InkArt(row,"row",0,0,1,1);
            ink.transform.SetAsFirstSibling();
            LayoutComponent<LayoutElement>(ink.rectTransform).ignoreLayout=true;
            var star=InkArt(row,"star",.014f,.18f,.068f,.82f);
            star.preserveAspect=true;
            LayoutComponent<LayoutElement>(star.rectTransform).ignoreLayout=true;
            return ink.rectTransform;
        }

        private ManuscriptButton PageButton(string label,RectTransform parent,float left,float right,
            Action click,float bottom,float top)
        {
            var button=InkButton(parent,label,left,bottom,right,top,click);
            var text=ShopText((RectTransform)button.transform,label,.067f,.07f,.87f,.93f,23,Parchment);
            text.name="Label";
            text.fontStyle=FontStyles.Bold;
            button.Bind(InkSprite("row"),InkSprite("row-selected"),text,null,null,null);
            return button;
        }

        // The Construct's fixed grid and the Arrange UI example use the same
        // page as the adaptive campaign grid, without attaching live input.
        private TMP_Text FixedQuestion(RectTransform frame,string title,string prompt,bool preview=false)
        {
            ManuscriptPage(frame,preview);
            var header=GearPanel(frame,"Question heading and clock",.04f,.805f,.96f,.946f,Color.clear);
            InkHeading(header);
            ShopText(header,title,.08f,.08f,.76f,.92f,25,RpgUi.Gold,TextAlignmentOptions.Left).fontStyle=FontStyles.Bold;
            var timer=ShopText(header,"",.76f,.08f,.892f,.92f,25,Parchment);
            ShopText(frame,prompt,.065f,.57f,.935f,.805f,26,PageInk).fontStyle=FontStyles.Bold;
            return timer;
        }

        private void FixedAnswer(RectTransform frame,string caption,int cell,int rows,Action click)
        {
            float x=.045f+.46f*(cell%2),y=.56f-.49f/rows*(cell/2+1);
            PageButton(caption,frame,x,x+.45f,click,y,y+.46f/rows);
        }
    }
}
