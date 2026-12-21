#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
using U=InvisibleWars.TriviaBattle.Tactical.Unit;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private readonly Dictionary<U,RectTransform> plates=new(),rings=new();
        private readonly Dictionary<U,Rect> plateBounds=new();
        private Vector2 previousView;
        private static Texture2D halo,triangle,bow;
        private static Texture2D Marker(int shape)
        {
            var tex=new Texture2D(128,64,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            for(int i=0;i<128;i++)for(int j=0;j<64;j++)
            {
                float x=i/63.5f-1,y=j/31.5f-1;
                float d=Mathf.Abs(Mathf.Sqrt(x*x+y*y)-.76f);
                float alpha=.56f*Mathf.Exp(-d*13)+Mathf.Clamp01(1.8f-d*48);
                var tint=Color.Lerp(new Color(1,.57f,.02f),new Color(1,1,.69f),Mathf.Clamp01(1-d*32));
                if(shape==1)
                {
                    float edge=Mathf.Min(.76f-y,(y+.91f)*.54f-Mathf.Abs(x));
                    alpha=Mathf.Clamp01(edge*60);tint=edge<.09f?Color.white:new Color(1,.74f-.19f*y,.08f);
                }
                if(shape==2)
                {
                    float u=(x+y)*.707f,v=(x-y)*.707f;
                    float wood=Mathf.Abs(u-.5f+.98f*v*v);
                    bool shaft=Mathf.Abs(v)<.06f&&Mathf.Abs(u)<1;
                    bool tip=u>.59f&&Mathf.Abs(v)<(1.12f-u)*.46f;
                    bool stringLine=Mathf.Abs(u+.52f)<.035f&&Mathf.Abs(v)<1.02f;
                    alpha=shaft||tip||stringLine||wood<.1f&&Mathf.Abs(v)<1.08f?1:0;
                    tint=shaft||tip?Color.white:new Color(1,.74f,.25f);
                }
                tint.a=alpha;tex.SetPixel(i,j,tint);
            }
            tex.Apply(false,true);return tex;
        }
        private static RawImage Stamp(RectTransform p,Texture tex,float x,float y,float r,float top)
        {
            var img=PouchIcon(p,0,0,0);img.texture=tex;
            RpgUi.Place(img.rectTransform,x,y,r,top);return img;
        }
        private void PlateArt(RectTransform r,string name,bool friendly,float hp,int icon)
        {
            // Offset silhouettes keep the stroke on low-contrast skies, including fallback font shaders.
            TMP_Text Copy(float dx,float dy,Color color)
            {
                var text=ShopText(r,name,.218f+dx,.32f+dy,1.06f+dx,1.123f+dy,23,color);
                text.fontStyle=FontStyles.Bold;text.fontSizeMin=14;text.textWrappingMode=TextWrappingModes.NoWrap;
                text.overflowMode=TextOverflowModes.Truncate;
                return text;
            }
            for(int i=0;i<8;i++)
            {
                float angle=i*Mathf.PI/4;
                Copy(Mathf.Cos(angle)*.0105f,Mathf.Sin(angle)*.04f-.007f,Color.black);
            }
            Copy(0,0,Color.white);
            var track=GearPanel(r,"Health",.242f,.014f,1,.314f,new Color32(15,10,9,255));
            GearPanel(track,"Well",.017f,.175f,.983f,.83f,new Color32(52,40,34,255));
            var fill=GearPanel(track,"Remaining",.017f,.175f,.017f+.966f*hp,.83f,friendly?new Color32(19,192,161,255):new Color32(227,48,43,255));
            GearPanel(fill,"Edge",0,.62f,1,1,new Color(1,1,1,.33f));
            var artwork=Stamp(r,icon<0?bow??=Marker(2):Resources.Load<Texture2D>("StatusAtlas"),-.025f,.065f,.223f,.945f);
            if(icon>=0)artwork.uvRect=new Rect(icon%4*.25f,(3-icon/4)*.25f,.25f,.25f);
            var ink=artwork.gameObject.AddComponent<Outline>();ink.effectColor=Color.black;ink.effectDistance=Vector2.one*1.45f;
        }
        private int IntentArt(U a)
        {
            if(a==tactics.Hero)return 15;
            if(a==tactics.Sword)return tactics.Hold?12:13;
            if(a.Id<4)return 9;
            if(a.Done)return 4;
            if(a.Major||a.Plan==T.Move.Gather)return 3;
            return a.Plan switch {
                T.Move.Strike=>a.Card.EnemyUsesRangedWeapon?-1:13,T.Move.Protect=>9,T.Move.Mend=>7,
                T.Move.Curse or T.Move.Drain=>2,T.Move.Prepare=>8,T.Move.Rally or T.Move.Reinforce=>14,_=>12};
        }
        private void SelectUnit(U a)
        {
            if(reviewing||cardQuestion||playingMoves||!a.Alive||MenuIsOpen)return;
            var t=tactics;
            if(a.Id>=4)
            {
                if(tactic==S.Flurry&&a!=t.Focus)t.Second=t.Second==a?null:a;
                else {t.Focus=a;if(!t.Options().Contains(tactic))tactic=t.Defense?S.Block:S.Attack;}
            }
            else if(a==t.Sword)
            {
                if(t.Hold)t.Hold=false;
                else if(t.Pin!=null){t.Hold=true;t.Pin=null;}
                else t.Pin=t.Focus;
            }
            else if(a==t.Shield)t.Protect=t.Protect==0&&t.Sword?.Alive!=true?2:(t.Protect+1)%3;
            else return;
            commandPage=0;DisplayTactics();
        }
        private void BindUnit(RectTransform r,U a)
        {
            r.GetComponent<Image>().raycastTarget=true;
            var b=r.gameObject.AddComponent<Button>();b.transition=Selectable.Transition.None;b.onClick.AddListener(()=>SelectUnit(a));
            var trigger=r.gameObject.AddComponent<EventTrigger>();
            foreach(var kind in new[]{EventTriggerType.PointerEnter,EventTriggerType.PointerExit})
            {
                var entry=new EventTrigger.Entry{eventID=kind};
                entry.callback.AddListener(_=>HoverUnit(a,kind==EventTriggerType.PointerEnter));trigger.triggers.Add(entry);
            }
        }
        private U hovered;
        private void HoverUnit(U a,bool on)
        {
            if(!on&&hovered!=a||!tagLayer||!tagLayer.gameObject.activeSelf)return;
            if(detail){detail.gameObject.SetActive(false);Destroy(detail.gameObject);}
            if(hovered!=null&&rings.TryGetValue(hovered,out var old))old.gameObject.SetActive(Highlighted(hovered));
            hovered=on?a:null;
            if(!on||MenuIsOpen||playingMoves)return;
            rings[a].gameObject.SetActive(true);
            var t=tactics;
            var target=a.Id>=4?a.Target:a==t.Sword?t.Hold?null:t.Pin??t.Focus:a==t.Shield?t.Friends.Find(x=>x.Id==t.Protect):t.Focus;
            detail=GearPanel(tagLayer,"Combatant details",0,0,1,1,Color.clear);
            if(target?.Alive==true&&target!=a&&!a.Done&&cast.ContainsKey(target))
            {
                Vector2 start=cast[a].Foot,end=cast[target].Foot;
                for(int i=2;i<24;i++)
                {
                    Vector2 point=Vector2.Lerp(start,end,i/25f)+Vector2.up*.055f;
                    GearPanel(detail,"Aim",point.x-.00165f,point.y-.00275f,point.x+.00165f,point.y+.00275f,new Color(1,.93f,.56f,.95f));
                }
            }
            var box=GearPanel(detail,"Inspection",.374f,.811f,.626f,.994f,Coffee);RpgUi.Frame(box,Brass);
            string role=a.Id<4?a==t.Hero?"Hero":"Companion":((TriviaBattle.FearRank)a.Data.Rank)+" · "+a.Data.Job;
            string plan=a.Id>=4?PlanName(a):a==t.Hero?t.Label(tactic):a==t.Sword?t.Hold?"Hold":"Attack":"Protect";
            string stat=a.Id>=4?$"Strike {(a.Direct?a.Strike:"+"+a.Bonus)}    Guard {a.Guard}    Soak {a.Soak}    Fear {a.Fear}/{a.Cap}":
                a==t.Hero?$"Strike +{TriviaBattle.TrainingAt(t.Level)}    Faith {t.Faith}/{t.MaxFaith}    Armor {t.Armor.HP}":a==t.Shield?$"Parry +{a.Bonus}    Guard {a.Guard}":$"Strike +{a.Bonus}    Guard {a.Guard}";
            string explanation=a.Id<4?"":a.Plan switch {
                T.Move.Mend=>"Restore up to 3 HP",T.Move.Protect=>"Intercept up to 2 HP",T.Move.Rally=>"+1 Strike next round",
                T.Move.Curse=>"On failure, lose 1 Faith gain",T.Move.Drain=>"On failure, drain 1 Faith",
                T.Move.Prepare=>"Charge an interruptible attack",T.Move.Gather=>"Draw from World Fear",
                T.Move.Reinforce=>"Call one reinforcement",T.Move.Hold=>"No attack this phase",
                _=>a.Card.IncomingAttackKind+"   ·   "+a.Damage+" incoming damage"};
            string known=a.Card?.ScanActive==true?(a.Data.Type is BasicEnemy.Firebrand or BasicEnemy.PitchBearer?"   ·   Fire resistant":a.Dark?"   ·   Weak to fire":""):"";
            ShopText(box,$"{Title(a)}   ·   Lv {a.Level}    {a.HP}/{a.Max} HP",.04f,.689f,.96f,.97f,23,Parchment,TextAlignmentOptions.Left);
            ShopText(box,role+"\n"+stat+"\n"+plan+(target==null||target==a||a.Done?"":"   ›   "+Title(target))+a.State+known+(a.Done||explanation==""?"":"\n"+explanation),.04f,.036f,.96f,.709f,21,RpgUi.Ivory,TextAlignmentOptions.Left);
        }
        private bool Highlighted(U a)=>a==tactics.Focus||!tactics.Defense&&a.Id>=4&&tactics.Affected(tactic).Contains(a);
        private void MakePlates()
        {
            var t=tactics;
            plates.Clear();rings.Clear();hovered=null;
            foreach(var a in t.Foes.Concat(t.Friends).Where(a=>a.Alive))
            {
                if(t.Finished&&a.Id is 1 or 2)continue;
                var f=cast[a].Foot;
                var ring=Stamp(tagLayer,halo??=Marker(0),f.x-.061f*f.z,f.y-.022f,f.x+.061f*f.z,f.y+.025f);
                ring.color=new Color(1,1,1,a==t.Focus?1:.58f);
                rings[a]=ring.rectTransform;ring.gameObject.SetActive(Highlighted(a));
                var hit=GearPanel(tagLayer,"Model "+Title(a),f.x-.052f*f.z,f.y,f.x+.052f*f.z,f.y+.205f*f.z,Color.clear);BindUnit(hit,a);
                var r=plates[a]=GearPanel(tagLayer,"Nameplate "+Title(a),0,0,1,1,Color.clear);
                PlateArt(r,Title(a),a.Id<4,(float)a.HP/a.Max,IntentArt(a));
                if(a==t.Focus)Stamp(r,triangle??=Marker(1),.51f,1.05f,.716f,1.69f);
                BindUnit(r,a);
            }
            ArrangePlates();
        }
        private void ArrangePlates()
        {
            var size=previousView=layoutScreen.rect.size;
            if(size.x<=0||size.y<=0)return;
            float scale=Mathf.Min(size.x/1920,size.y/1080)*(1+.05f*layout.plateSize);
            float dy=144*(layout.positions[(int)LayoutPart.Plates].y-.5f)*size.y/1080;
            var obstacles=new List<Rect>{new(0,size.y*.92f,size.x*.247f,size.y*.08f),new(size.x*.374f,size.y*.811f,size.x*.252f,size.y*.183f),new(size.x*.892f,size.y*.917f,size.x*.108f,size.y*.083f)};
            plateBounds.Clear();
            foreach(var a in plates.Keys)
            {
                var f=cast[a].Foot;
                obstacles.Add(new Rect((f.x-.052f*f.z)*size.x,(f.y+.108f*f.z)*size.y,.104f*f.z*size.x,.115f*f.z*size.y));
            }
            foreach(var a in plates.Keys.OrderByDescending(x=>cast[x].Foot.y))
            {
                var f=cast[a].Foot;
                float w=156*scale, h=44*scale, head=(f.y+.225f*f.z)*size.y, arrow=a==tactics.Focus?31*scale:0;
                float y=Mathf.Max(head-9*scale,head+12*scale+dy);
                Rect best=default;float min=float.MaxValue;
                for(int i=-10;i<=10;i++)for(int j=-8;j<=10;j++)
                {
                    float x=Mathf.Clamp(f.x*size.x-w*.5f+i*w*.16f,9*scale,size.x-w-9*scale);
                    float bottom=Mathf.Clamp(y+j*h*.4f,.265f*size.y,size.y-h-arrow-9*scale);
                    float score=Mathf.Abs(x+w*.5f-f.x*size.x)+1.1f*Mathf.Abs(y-bottom);
                    if(score>=min)continue;
                    var padded=new Rect(x-8*scale,bottom-6*scale,w+16*scale,h+arrow+13*scale);
                    if(obstacles.Any(o=>o.Overlaps(padded)))continue;
                    min=score;best=padded;
                }
                if(min==float.MaxValue)best=new Rect(f.x*size.x-w/2,y,w,h);
                plateBounds[a]=best;obstacles.Add(best);
                var r=plates[a];r.anchorMin=r.anchorMax=r.pivot=Vector2.zero;
                r.sizeDelta=new Vector2(156,44);r.localScale=Vector3.one*scale;
                r.anchoredPosition=best.position+new Vector2(8,6)*scale;r.SetAsLastSibling();
            }
        }
    }
}
#endif
