using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
using A=InvisibleWars.AdvancedSkill;
using H=InvisibleWars.HeroOccupation;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        // One cached emblem per rank, drawn at double resolution for the small command rows.
        private static readonly Texture2D[] eyesOfDiscernment=new Texture2D[2];
        private static Texture2D DiscernmentIcon(int rank)
        {
            if(eyesOfDiscernment[rank])return eyesOfDiscernment[rank];
            var tex=new Texture2D(120,120,TextureFormat.RGBA32,true){name="Discernment eye",wrapMode=TextureWrapMode.Clamp};
            Color gold=new Color32(255,193,70,255),ink=new Color32(30,17,19,255);
            for(int j=0;j<120;j++)
            for(int i=0;i<120;i++)
            {
                float x=(i-59.5f)/56,y=(j-59.5f)/56,r=Mathf.Sqrt(x*x+y*y);
                float a=Mathf.Atan2(y,x),lid=.51f*(1-x*x)-Mathf.Abs(y);
                Color c=Color.clear;
                if(lid>-.04f&&Mathf.Abs(x)<1.04f)c=ink;
                if(lid>0)c=Color.Lerp(gold,Color.white,.3f+y);
                if(lid>.065f)c=ink;
                if(lid>.115f)c=Color.Lerp(new Color32(169,197,208,255),Color.white,1-2*Mathf.Abs(y));
                if(r<.39f)c=ink;
                if(r<.34f)c=Color.Lerp(new Color32(18,73,113,255),new Color32(96,255,247,255),.6f-y+.15f*Mathf.Sin(24*a));
                if(r<.177f)c=ink;
                if((x+.11f)*(x+.11f)+(y-.135f)*(y-.135f)<.006f)c=Color.white;
                if(Mathf.Abs(y)>.52f&&r<.94f&&Mathf.Abs(Mathf.Sin(8*a))<.29f*(1.4f-r))c=gold;
                if(rank==1&&Mathf.Abs(x)<.24f&&Mathf.Abs(y+.82f)<.2f)c=Mathf.Abs(Mathf.Abs(x)-.1f)<.052f?gold:ink;
                tex.SetPixel(i,j,c);
            }
            tex.Apply(true,true);
            return eyesOfDiscernment[rank]=tex;
        }
        private sealed class Choice
        {
            public string Name,Hint,Reason;
            public int Cost,Icon;
            public Action Run;
            public Treasure? Item;
        }
        private readonly Dictionary<string,Button> categories=new();
        private RectTransform flyout,flyHint,flyButton;
        private float flyStart;
        private int flyRows;
        private Color flyOriginal;
        private readonly Vector3[] flyCorners=new Vector3[4];
        private void CloseFlyout()
        {
            if(flyButton)flyButton.GetComponent<Image>().color=flyOriginal;
            if(flyout){flyout.gameObject.SetActive(false);Destroy(flyout.gameObject);}
            flyout=flyButton=flyHint=null;
        }
        private void TrackFlyout()
        {
            if(!flyout)return;
            if(MenuIsOpen||!flyButton||!flyButton.gameObject.activeInHierarchy){CloseFlyout();return;}
            var mouse=UnityEngine.InputSystem.Mouse.current;
            var canvas=layoutScreen.GetComponentInParent<Canvas>();
            var cam=canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera;
            if(mouse!=null&&mouse.leftButton.wasPressedThisFrame)
            {
                var point=mouse.position.ReadValue();
                if(!RectTransformUtility.RectangleContainsScreenPoint(flyout,point,cam)&&
                    !RectTransformUtility.RectangleContainsScreenPoint(flyButton,point,cam))
                {CloseFlyout();return;}
            }
            flyButton.GetWorldCorners(flyCorners);
            var view=layoutScreen.rect;
            Vector2 At(int i)=>(Vector2)layoutScreen.InverseTransformPoint(flyCorners[i])-view.min;
            var a=At(0);var b=At(2);
            float k=FrameScale(LayoutPart.CombatList,SampleSize(LayoutPart.CombatList));
            if(k<=0)return;
            var natural=new Vector2(548,60+flyRows*70);
            float w=natural.x*k,above=view.height-b.y-12*k;
            bool pinned=layout.positions[(int)LayoutPart.CombatList].x>=0;
            bool below=above<Mathf.Min(natural.y*k,a.y-12*k);
            float h=pinned?natural.y*k:Mathf.Min(natural.y*k,below?a.y-12*k:above);
            float start=Mathf.Clamp((a.x+b.x-w)*.5f,5*k,view.width-w-5*k);
            // Keep a clear strip around each combatant's center. Extra space
            // goes equally to both sides, including in three-foe battles.
            if(!pinned&&tactics!=null&&flyButton.name is "Skills" or "Reactions")
            {
                float left=0,right=view.width;
                foreach(var pair in cast)
                {
                    if(!pair.Key.Alive)continue;
                    var foot=pair.Value.Foot;
                    float margin=.04f*foot.z;
                    if(pair.Key.Id<4)left=Mathf.Max(left,(foot.x+margin)*view.width);
                    else right=Mathf.Min(right,(foot.x-margin)*view.width);
                }
                if(right-left>=w)start=(left+right-w)*.5f;
            }
            float y=below?a.y-h-6*k:b.y+10*k;
            if(pinned)
            {
                var bounds=CombatWindowBounds(LayoutPart.CombatList,natural);
                start=bounds.x;
                y=bounds.y;
            }
            float ease=reduceStoryMotion?1:Mathf.SmoothStep(0,1,(Time.unscaledTime-flyStart)/.15f);
            flyout.localScale=Vector3.one*k;
            flyout.sizeDelta=new Vector2(548,h/k);
            flyout.anchoredPosition=new Vector2(start,Mathf.Max(0,y-(1-ease)*20*k));
            if(flyHint){
                // Use the wider margin, shrinking the hint only if necessary.
                float bottom=flyout.anchoredPosition.y;
                float left=start/k,right=(view.width-start-w)/k;
                float hintWidth=Mathf.Min(404,Mathf.Max(left,right)-6);
                flyHint.sizeDelta=new Vector2(hintWidth,170);
                float x=right>=left?554:-hintWidth-6;
                flyHint.anchoredPosition=new Vector2(x,Mathf.Clamp(h/k-176,-bottom/k,(view.height-bottom)/k-170));
            }
        }
        private static int CombatIcon(string title,int fallback)=>title switch
        {
            "Guided Survey" or "Discernment" or "Expose Weakness"=>16,
            "Discernment II" or "Expose Weakness II"=>17,
            "Summon Treasure"=>32,"White Serpent"=>33,"Call Fire Down"=>3,"Scriptural Rebuke" or "Shield Bearer"=>9,
            "Trap" or "Fieldcraft" or "Improved Fieldcraft"=>5,"Fault Line"=>13,"Cleave"=>28,"Flurry"=>20,"Word of Power"=>24,"Dodge"=>19,"Disarm"=>22,"Parry" or "Counter"=>13,
            "Double Strike" or "Driving Strike" or "Sword of Truth" or "Sword of Truth II"=>28,
            "Divine Intervention" or "Shield of Faith" or "Reinforced Shield"=>9,
            "Lay on Hands" or "Healing Prayer" or "Deliverance"=>18,
            "Blessed"=>10,"Rebuke Darkness"=>26,
            _=>fallback
        };

        private void ToggleList(string key)
        {
            bool close=flyButton==categories[key].transform;
            CloseFlyout();
            if(!close)OpenList(key,key=="Skills"?HeroOccupations.Name(occupation)+" Skills":key,Choices(key));
        }
        private void OpenList(string key,string title,List<Choice> list)
        {
            if(key=="Skills")
                list=list.OrderBy(c=>CombatSkillOrder(c.Name)).ThenBy(c=>c.Name,System.StringComparer.Ordinal).ToList();
            CloseFlyout();
            if(detail)detail.gameObject.SetActive(false);
            var origin=categories[key];flyOriginal=origin.image.color;origin.image.color=Patina;
            flyButton=(RectTransform)origin.transform;
            flyRows=Mathf.Clamp(list.Count,1,5);flyStart=Time.unscaledTime;
            var panel=flyout=GearPanel(layoutScreen,"Commands "+title,0,0,0,0,Coffee);
            panel.pivot=Vector2.zero;panel.GetComponent<Image>().raycastTarget=true;
            RpgUi.Frame(panel,RpgUi.Gold);
            TrackFlyout();
            if(!panel)return;
            flyHint=BuildCombatList(panel,title,list,flyRows,false);
            TrackFlyout();
        }
        private void CombatListSample(RectTransform frame)
        {
            frame.GetComponent<Image>().color=Coffee;
            var list=new List<Choice>();
            const H hero=H.Minister;
            foreach(var ability in new[]{HeroOccupations.MasterAbility(hero),HeroOccupations.Defense(hero),
                HeroOccupations.Action(hero,1,6),HeroOccupations.Action(hero,2,6)})
                list.Add(new Choice{Name=ability.Name,Icon=26,Cost=ability.Cost});
            list.Insert(1,new Choice{Name="Cast Out",Cost=T.CastOutCost});
            BuildCombatList(frame,"Minister Skills",list,list.Count,true);
            MakePreviewInert(frame);
        }
        private static void MakePreviewInert(RectTransform frame)
        {
            // Only the frame itself receives drags. A preview cannot change a battle.
            foreach(Transform child in frame)child.gameObject.AddComponent<CanvasGroup>().blocksRaycasts=false;
            foreach(var button in frame.GetComponentsInChildren<Button>())button.navigation=new Navigation{mode=Navigation.Mode.None};
        }
        private RectTransform BuildCombatList(RectTransform panel,string title,List<Choice> list,int rows,bool preview)
        {
            var head=GearPanel(panel,"Heading",0,1,1,1,Color.clear);
            head.offsetMin=new Vector2(10,-50);head.offsetMax=new Vector2(-10,-4);
            ShopText(head,title,.06f,0,.9f,1,28,RpgUi.Gold).fontStyle=FontStyles.Bold;
            TacButton(head,"×",.907f,0,1,1,()=>{if(!preview)CloseFlyout();});
            var view=GearPanel(panel,"Viewport",0,0,1,1,Color.clear);
            view.offsetMin=new Vector2(11,10);view.offsetMax=new Vector2(-11,-50);
            view.GetComponent<Image>().raycastTarget=true;
            view.gameObject.AddComponent<RectMask2D>();
            var scroll=view.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal=false;scroll.vertical=true;scroll.scrollSensitivity=48;scroll.movementType=ScrollRect.MovementType.Clamped;
            var content=GearPanel(view,"Content",0,1,1,1,Color.clear);
            content.pivot=Vector2.up;content.sizeDelta=new Vector2(-12,rows*70);
            content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,70*Math.Max(1,list.Count));
            content.anchoredPosition=Vector2.zero;
            scroll.viewport=view;scroll.content=content;
            var track=GearPanel(view,"Scroll",.983f,0,1,1,Leather);
            var thumb=GearPanel(track,"Thumb",0,0,1,1,Brass);
            void ScrollMark(Vector2 pos){
                float size=Mathf.Clamp01(view.rect.height/content.rect.height);
                track.gameObject.SetActive(size<.999f);
                float y=Mathf.Clamp01(pos.y)*(1-size);
                RpgUi.Place(thumb,0,y,1,y+size);
            }
            scroll.onValueChanged.AddListener(ScrollMark);ScrollMark(Vector2.up);
            var hint=GearPanel(panel,"Hint",0,0,0,0,Coffee);hint.pivot=Vector2.zero;hint.sizeDelta=new Vector2(404,170);
            RpgUi.Frame(hint,Brass);
            var text=ShopText(hint,"",.04f,.04f,.96f,.96f,21,Parchment,TextAlignmentOptions.Left);
            foreach(var g in hint.GetComponentsInChildren<Graphic>())g.raycastTarget=false;
            hint.gameObject.SetActive(false);
            if(list.Count==0)ShopText(content,"Nothing learned yet.",0,0,1,1,23,Parchment);
            int i=0;
            foreach(var choice in list)
            {
                bool enabled=string.IsNullOrEmpty(choice.Reason);
                var btn=TacButton(content,"",0,1,1,1,()=>{if(!preview&&enabled&&flyout==panel){CloseFlyout();choice.Run();}});
                btn.name=choice.Name;btn.interactable=enabled;
                var r=(RectTransform)btn.transform;r.offsetMin=new Vector2(0,-70*i-66);r.offsetMax=new Vector2(0,-70*i-2);i++;
                var ink=enabled?Parchment:new Color(.62f,.58f,.55f);
                if(choice.Item.HasValue)SupplyArt(PouchIcon(r,.073f,.5f,49),choice.Item.Value);
                else{
                    int n=CombatIcon(choice.Name,choice.Icon);
                    var icon=Stamp(r,Resources.Load<Texture2D>("StatusAtlas"),.025f,.12f,.12f,.88f);
                    icon.uvRect=new Rect(n%4*.25f,(3-n/4)*.25f,.25f,.25f);
                    if(n is 16 or 17){icon.texture=DiscernmentIcon(n-16);icon.uvRect=new Rect(0,0,1,1);}
                    if(n==33){icon.texture=Resources.Load<Texture2D>("Serpent/Cobra");icon.uvRect=new Rect(0,0,1,1);}
                    else if(n==32)SupplyArt(icon,Treasure.ProvisionBasket);
                    else if(n>=20){int k=n-20;icon.texture=Resources.Load<Texture2D>("GearAtlas");icon.uvRect=new Rect(k%4*.25f,(2-k/4)/3f,.25f,1f/3);}
                    if(n==18)SupplyArt(icon,Treasure.HealingScroll);
                    if(n==19)SupplyArt(icon,Treasure.RunningShoes);
                    if(choice.Name=="Cast Out")SwineIcon(icon);
                    icon.color=enabled?Color.white:Color.gray;
                }
                ShopText(r,choice.Name,.14f,.02f,.746f,.98f,24,ink,TextAlignmentOptions.Left);
                ShopText(r,choice.Cost+" Faith",.75f,.02f,.97f,.98f,21,enabled?RpgUi.Gold:ink,TextAlignmentOptions.Right);
                var hook=r.gameObject.AddComponent<CommandHover>();
                hook.Show=on=>{
                    if(!panel||panel!=flyout)return;
                    text.text=choice.Name+"\n"+choice.Hint+(enabled?"":"\n<color=#FFBD88>"+choice.Reason+"</color>");
                    hint.gameObject.SetActive(on);
                };
            }
            return hint;
        }
    }
}
