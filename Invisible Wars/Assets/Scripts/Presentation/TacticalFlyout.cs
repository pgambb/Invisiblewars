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
            public string Name,Hint,Reason,WatchPreview;
            public int Cost,Icon;
            public Action Run;
            public Treasure? Item;
            public S? Preview;
        }
        private readonly Dictionary<string,Button> categories=new();
        private RectTransform flyout,flyHint,flyButton;
        private int flyRows;
        private Color flyOriginal;
        private ManuscriptButton flyPrimary;
        private readonly Vector3[] flyCorners=new Vector3[4];
        private bool previewingTargets;
        private void PreviewTargets(S? skill,string watch=null)
        {
            if(tactics==null||tactics.Defense||playingMoves||reviewing||cardQuestion)return;
            foreach(var pair in rings)
                if(pair.Value&&pair.Key.Id>=4)pair.Value.gameObject.SetActive(Highlighted(pair.Key,skill,watch));
        }
        private void CloseFlyout()
        {
            if(previewingTargets){PreviewTargets(null);previewingTargets=false;}
            if(flyButton&&flyButton.TryGetComponent<ManuscriptButton>(out var origin))
            {
                origin.Expand(false);
                if(flyPrimary)flyPrimary.Refresh(true);
                flyPrimary=null;
            }
            else if(flyButton)flyButton.GetComponent<Image>().color=flyOriginal;
            bool restore=flyout&&layout.positions[(int)LayoutPart.CombatList].x>=0;
            if(flyout){flyout.gameObject.SetActive(false);Destroy(flyout.gameObject);}
            flyout=flyButton=flyHint=null;
            if(restore&&tagLayer&&tactics!=null&&plates.Keys.All(cast.ContainsKey))ArrangePlates();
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
            // Prefer the space between formations. When the list cannot fit
            // there, keep the enemies visible instead of falling back over them.
            if(!pinned&&tactics!=null)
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
                float column=right-left>=w?(left+right-w)*.5f:right-w;
                start=Mathf.Clamp(column,5*k,view.width-w-5*k);
            }
            // Leave space for the explanation on the command side of automatic lists.
            const float hintHeight=139;
            float spare=(below?a.y-12*k:above)-h;
            float gap=!pinned&&spare>=hintHeight*k?hintHeight*k:0;
            float y=below?a.y-h-6*k-gap:b.y+10*k+gap;
            // Leave the companion's face visible when the gap between teams is
            // narrower than the list. Scroll whole rows, keeping the hint clear.
            if(!pinned&&!below&&tactics!=null)
            {
                foreach(var friend in tactics.Friends)
                {
                    if(friend==tactics.Hero||!friend.Alive||!cast.TryGetValue(friend,out var figure))continue;
                    var foot=figure.Foot;
                    if((foot.x+.04f*foot.z)*view.width<=start||(foot.x-.04f*foot.z)*view.width>=start+w)continue;
                    float limit=(foot.y+.12f*foot.z)*view.height;
                    int rows=Mathf.FloorToInt(((limit-y)/k-60)/70);
                    if(rows>=3)h=Mathf.Min(h,(60+70*rows)*k);
                }
            }
            if(pinned)
            {
                var bounds=CombatWindowBounds(LayoutPart.CombatList,natural);
                start=bounds.x;
                y=bounds.y;
            }
            flyout.localScale=Vector3.one*k;
            var extent=new Vector2(548,h/k);
            if(flyout.sizeDelta!=extent)
            {
                flyout.sizeDelta=extent;
                // A resize can hide a row without moving the scroll position.
                var scroll=flyout.GetComponentInChildren<ScrollRect>();
                if(scroll)scroll.onValueChanged.Invoke(scroll.normalizedPosition);
            }
            flyout.anchoredPosition=new Vector2(start,Mathf.Max(0,y));
            if(flyHint){
                float bottom=flyout.anchoredPosition.y/k,top=h/k;
                float roomAbove=view.height/k-bottom-top;
                // Pinned lists can sit immediately over the dock. Use the opposite
                // edge if showing the hint here would conceal the command row.
                bool hitsCommand=bottom-hintHeight<b.y/k&&bottom>a.y/k;
                bool under=bottom>=hintHeight&&(!hitsCommand&&!below||roomAbove<hintHeight);
                flyHint.sizeDelta=new Vector2(530,hintHeight);
                flyHint.anchoredPosition=new Vector2(10,under?-hintHeight:top);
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
            var origin=categories[key];
            if(origin is ManuscriptButton tab)
            {
                tab.Expand(true);
                if(tactic==Basic&&categories.TryGetValue(tactics.Label(Basic),out var basic)&&basic is ManuscriptButton primary)
                {
                    flyPrimary=primary;
                    primary.Refresh(false);
                }
            }
            else {flyOriginal=origin.image.color;origin.image.color=Patina;}
            flyButton=(RectTransform)origin.transform;
            flyRows=Mathf.Clamp(list.Count,1,5);
            var panel=flyout=GearPanel(layoutScreen,"Commands "+title,0,0,0,0,Color.clear);
            panel.pivot=Vector2.zero;panel.GetComponent<Image>().raycastTarget=true;
            TrackFlyout();
            if(!panel)return;
            flyHint=BuildCombatList(panel,title,list,flyRows,false);
            TrackFlyout();
            if(layout.positions[(int)LayoutPart.CombatList].x>=0)ArrangePlates();
        }
        private void CombatListSample(RectTransform frame)
        {
            var list=new List<Choice>();
            // Use inert level-six fixtures even when Arrange UI opens outside combat.
            // Choices() prepares the active battle book and must stay out of previews.
            var hero=occupation;
            void Ability(HeroAbility ability)=>list.Add(new Choice{Name=ability.Name,Cost=ability.Cost,Icon=20});
            if(hero==H.BibleScholar)
            {
                var chains=T.JudgmentData.Load();
                if(chains.level<=6)list.Add(new Choice{Name="Chains of Judgment",Cost=chains.faith,Icon=34});
            }
            if(hero==H.Minister)list.Add(new Choice{Name="Cast Out",Cost=T.CastOutCost});
            foreach(var technique in FormationTechniques(hero))
                list.Add(new Choice{Name=technique.ToString(),Cost=ruleset.TechniqueCost(technique)});
            if(hero==H.Psalmist)
            {
                foreach(var song in Psalmist.Songs.Where(song=>song.Level<=6))
                    list.Add(new Choice{Name=song.Name,Cost=song.Cost,Hint=song.Hint,Icon=1});
            }
            else
            {
                Ability(HeroOccupations.Action(hero,1,6));
                if(hero!=H.FutureWarrior)Ability(HeroOccupations.Action(hero,2,6));
            }
            if(hero==H.BibleScholar)Ability(HeroOccupations.Action(hero,3,6));
            if(hero is H.Minister or H.Archaeologist)Ability(HeroOccupations.Defense(hero,6));
            if(hero is H.Minister or H.Archaeologist or H.FutureWarrior)Ability(HeroOccupations.MasterAbility(hero));
            if(hero==H.ProdigalSon)
            {
                list.Add(new Choice{Name="Call Sword",Cost=ruleset.aid,Icon=28});
                list.Add(new Choice{Name="Call Shield",Cost=ruleset.aid,Icon=9});
            }
            BuildCombatList(frame,HeroOccupations.Name(hero)+" Skills",list,list.Count,true);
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
            panel.GetComponent<Image>().color=Color.clear;
            var head=InkArt(panel,"row",0,1,1,1).rectTransform;
            if(!preview)ManuscriptMotion.Attach(this,head,InkCue.Brush);
            head.offsetMin=new Vector2(16,-53);head.offsetMax=new Vector2(0,0);
            var heading=ShopText(head,title,.08f,.05f,.79f,.95f,26,RpgUi.Gold);
            heading.fontStyle=FontStyles.Bold;
            var close=InkButton(head,"Close list",.796f,.06f,.901f,.94f,()=>{if(!preview)CloseFlyout();});
            var cross=ShopText((RectTransform)close.transform,"×",0,0,1,1,27,Parchment);
            close.Bind(InkSprite("row"),InkSprite("row-selected"),cross,null,null,null);
            var view=GearPanel(panel,"Viewport",0,0,1,1,Color.clear);
            view.offsetMin=new Vector2(21,10);view.offsetMax=new Vector2(-11,-50);
            view.GetComponent<Image>().raycastTarget=true;
            view.gameObject.AddComponent<RectMask2D>();
            var scroll=view.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal=false;scroll.vertical=true;scroll.scrollSensitivity=48;scroll.movementType=ScrollRect.MovementType.Clamped;
            var content=GearPanel(view,"Content",0,1,1,1,Color.clear);
            content.pivot=Vector2.up;content.sizeDelta=new Vector2(-12,rows*70);
            content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,70*Math.Max(1,list.Count));
            content.anchoredPosition=Vector2.zero;
            scroll.viewport=view;scroll.content=content;
            var track=GearPanel(view,"Scroll",.983f,0,1,1,new Color32(12,22,46,225));
            var thumb=GearPanel(track,"Thumb",0,0,1,1,Brass);
            void ScrollMark(Vector2 pos){
                float size=Mathf.Clamp01(view.rect.height/content.rect.height);
                track.gameObject.SetActive(size<.999f);
                float y=Mathf.Clamp01(pos.y)*(1-size);
                RpgUi.Place(thumb,0,y,1,y+size);
            }
            scroll.onValueChanged.AddListener(ScrollMark);ScrollMark(Vector2.up);
            var vine=InkArt(panel,"vine",0,0,.16f,1).rectTransform;
            vine.offsetMin=new Vector2(0,4);vine.offsetMax=new Vector2(0,-2);
            var hint=InkArt(panel,"tooltip",0,0,0,0).rectTransform;
            hint.pivot=Vector2.zero;
            var text=ShopText(hint,"",.054f,.12f,.85f,.92f,21,Parchment,TextAlignmentOptions.Left);
            text.fontSizeMin=14;
            hint.gameObject.SetActive(false);
            if(list.Count==0)
            {
                var empty=InkArt(content,"row",0,0,1,1);
                ShopText(empty.rectTransform,"Nothing learned yet.",.05f,0,.85f,1,23,Parchment);
            }
            int i=0;
            foreach(var choice in list)
            {
                bool enabled=string.IsNullOrEmpty(choice.Reason);
                var btn=InkButton(content,choice.Name,0,1,1,1,()=>{if(!preview&&enabled&&flyout==panel){CloseFlyout();choice.Run();}});
                btn.interactable=enabled;
                var r=(RectTransform)btn.transform;r.offsetMin=new Vector2(0,-70*i-66);r.offsetMax=new Vector2(0,-70*i-2);i++;
                var glow=InkArt(r,"selection-light",0,-.17f,.94f,1.17f);
                var cursor=InkArt(r,"cursor",.025f,.315f,.071f,.685f);
                if(!enabled)InkArt(r,"lock",.022f,.25f,.08f,.75f);
                if(choice.Icon==34)JudgmentMesh.Icon(r,.078f,.14f,.17f,.86f);
                else if(choice.Preview is S music&&Psalmist.Find(music)!=null)
                    InkArt(r,music switch{S.Refuge=>"armor",S.Restoration=>"lily",S.Breath=>"rays",S.Melody=>"vine",
                        S.Midnight=>"bible",S.Finale=>"target-primary",_=>"star"},.08f,.14f,.168f,.86f).preserveAspect=true;
                else if(choice.Item.HasValue)SupplyArt(PouchIcon(r,.126f,.5f,45),choice.Item.Value);
                else{
                    int n=CombatIcon(choice.Name,choice.Icon);
                    var icon=Stamp(r,Resources.Load<Texture2D>("StatusAtlas"),.078f,.14f,.17f,.86f);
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
                string caption=!preview&&choice.Preview is S.Refuge or S.JudgmentSong
                    ?tactics.SongLabel(choice.Preview.Value):choice.Name;
                var label=ShopText(r,caption,.182f,.05f,.709f,.95f,24,Parchment,TextAlignmentOptions.Left);
                var cost=ShopText(r,choice.Cost+" Faith",.710f,.05f,.886f,.95f,21,RpgUi.Gold,TextAlignmentOptions.Right);
                label.fontStyle=cost.fontStyle=FontStyles.Bold;
                btn.Bind(InkSprite("row"),InkSprite("row-selected"),label,cost,cursor,glow);
                if(preview){btn.Refresh(i==1);continue;}
                if(i<=rows)btn.Paint(InkCue.Brush,i*.012f);
                var hook=r.gameObject.AddComponent<CommandHover>();
                hook.Show=on=>{
                    if(!panel||panel!=flyout)return;
                    if(enabled&&(choice.WatchPreview!=null||choice.Preview is S.Chains or S.CastOut or S.Cleave or S.Darkness or S.Fire or S.Trap))
                    {
                        PreviewTargets(on?choice.Preview:null,on?choice.WatchPreview:null);
                        previewingTargets=on;
                    }
                    string heading=choice.WatchPreview==null?"":$"<b>{(choice.WatchPreview==watchSkill?"Selected":"Preview")} · {choice.Name}</b>\n";
                    text.text=enabled?heading+choice.Hint:"<color=#FFCE91>"+choice.Reason+"</color>\n"+choice.Hint;
                    hint.gameObject.SetActive(on);
                };
            }
            return hint;
        }
    }
}
