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
        private static Texture2D triangle,bow;
        private static Texture2D Marker(int shape)
        {
            var tex=new Texture2D(128,64,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            for(int i=0;i<128;i++)for(int j=0;j<64;j++)
            {
                float x=i/63.5f-1,y=j/31.5f-1;
                float alpha;
                Color tint;
                if(shape==1)
                {
                    float edge=Mathf.Min(.76f-y,(y+.91f)*.54f-Mathf.Abs(x));
                    alpha=Mathf.Clamp01(edge*60);tint=edge<.09f?Color.white:new Color(1,.74f-.19f*y,.08f);
                }
                else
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
        private sealed class PlateMeters
        {
            internal RectTransform Health,Resource,Lock;
            internal int Hp,Value,Max,Reserved,Committed;
        }
        private readonly Dictionary<U,PlateMeters> meters=new();
        private const float PlateHeight=54;
        private static readonly Color CyanFaith=new Color32(21,235,225,255);
        private static readonly Color VioletFear=new Color32(189,92,255,255);

        private static RectTransform Meter(RectTransform root,string label,float bottom,float height,Color tint)
        {
            var track=GearPanel(root,label,.242f,bottom/PlateHeight,1,(bottom+height)/PlateHeight,new Color32(9,7,12,255));
            var well=GearPanel(track,"Well",.017f,.16f,.983f,.84f,new Color32(46,37,43,255));
            var fill=GearPanel(well,"Remaining",0,0,1,1,tint);
            GearPanel(fill,"Edge",0,.65f,1,1,new Color(1,1,1,.32f));
            return fill;
        }

        private void BuildMeters(RectTransform root,U unit)
        {
            bool hero=unit!=null && unit==tactics?.Hero;
            bool fear=unit==null || unit.Id>=4 && unit.Cap>0;
            bool guardian=unit!=null&&(unit==tactics?.Companion||unit.Id is 1 or 2&&unit.Cap>0);
            bool secondary=hero||fear||guardian;
            var bars=new PlateMeters();
            bars.Health=Meter(root,"Health",secondary?9.8f:0,13,
                secondary?new Color32(231,47,46,255):new Color32(19,192,161,255));
            if(secondary)bars.Resource=Meter(root,hero||guardian?"Faith":"Fear",0,7.8f,hero||guardian?CyanFaith:VioletFear);
            if(hero)
            {
                bars.Lock=GearPanel(bars.Resource.parent,"Locked Faith",0,0,1,1,new Color32(15,77,84,255));
                GearPanel(bars.Lock,"Binding",0,.7f,1,1,new Color32(54,147,153,255));
                GearPanel(bars.Lock,"Divider",0,0,.045f,1,new Color32(221,177,89,255));
            }
            if(unit==null){SetBarFill(bars.Health,.8f);SetBarFill(bars.Resource,.55f);return;}
            meters[unit]=bars;
            SetHealth(unit,unit.HP);
            if(hero)SetFaith(tactics.Faith);
            else if(guardian){bars.Value=unit.Fear;bars.Max=unit.Cap;SetBarFill(bars.Resource,(float)unit.Fear/unit.Cap);}
            else if(fear)SetFear(unit,unit.Fear);
        }
        private void SetHealth(U a,int hp)
        {
            if(!meters.TryGetValue(a,out var m))return;
            m.Hp=hp;
            SetBarFill(m.Health,(float)hp/Math.Max(1,a.Max));
        }
        private void SetFear(U a,int value)
        {
            if(a.Cap<=0||a.Id<4||!meters.TryGetValue(a,out var m))return;
            m.Value=value;m.Max=a.Cap;
            SetBarFill(m.Resource,(float)value/a.Cap);
            // A full store alone is not a warning. Keep a visible minimum for
            // gathering at zero Fear, and retire the cue when the move resolves.
            bool active=!tactics.Finished&&a.Alive&&(a.Prepared||a.Pending&&
                (a.Cost>0||a.Plan==T.Move.Prepare||a.Plan==T.Move.Gather&&a.Wait==0));
            cast[a].Light.SetLevel(Mathf.Lerp(.64f,1f,(float)value/a.Cap),active);
        }
        private void SetFaith(int value)
        {
            var t=tactics;
            if(!meters.TryGetValue(t.Hero,out var m))return;
            // Campaign reservations already reduce usable capacity. A queued action instead
            // commits existing Faith until resolution, without changing the underlying balance.
            int reserved=t.Reserved;
            int committed=!playingMoves&&!reviewing&&t.NeedQuestion?Math.Min(value,t.Cost(tactic)):0;
            int capacity=Math.Max(1,t.MaxFaith+reserved);
            m.Value=value;m.Max=t.MaxFaith;m.Reserved=reserved;m.Committed=committed;
            SetBarFill(m.Resource,(float)(value-committed)/capacity);
            cast[t.Hero].Light.SetLevel((float)(value-committed)/capacity);
            m.Lock.gameObject.SetActive(reserved+committed>0);
            if(reserved+committed>0)
            {
                float end=reserved>0?1f:(float)value/capacity;
                RpgUi.Place(m.Lock,end-(float)(reserved+committed)/capacity,0,end,1);
            }
        }
        private string MeterText(U a)
        {
            var m=meters[a];
            string hp=$"{m.Hp}/{a.Max} HP";
            if(!m.Resource)return hp;
            if(a.Id<4&&a!=tactics.Hero)return hp+$" · Faith {m.Value}/{m.Max}";
            if(!m.Lock)return hp+$"   ·   Fear {m.Value}/{m.Max}";
            return hp+$"   ·   Faith {m.Value}/{m.Max}"+
                (m.Reserved>0?$"   ·   {m.Reserved} reserved":"")+
                (m.Committed>0?$"   ·   {m.Committed} committed":"");
        }
        private void OnlyPlates()
        {
            if(detail)detail.gameObject.SetActive(false);
            hovered=null;
            foreach(var plate in plates.Values){
                var preview=plate.Find("Fire forecast");
                if(preview)preview.gameObject.SetActive(false);
                var odds=plate.Find("Chain forecast");
                if(odds)odds.gameObject.SetActive(false);
            }
            foreach(Transform child in tagLayer)
                if(!plates.ContainsValue((RectTransform)child))child.gameObject.SetActive(false);
            foreach(var r in new[]{control,partyDock,intentDock})if(r)r.gameObject.SetActive(false);
        }
        private void PlateArt(RectTransform root,string name,U unit,int icon)
        {
            var r=GearPanel(root,"Name",0,unit==null||unit==tactics?.Hero||unit.Cap>0?10f/PlateHeight:0,1,unit==null||unit==tactics?.Hero||unit.Cap>0?1:44f/PlateHeight,Color.clear);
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
            BuildMeters(root,unit);
            var artwork=Stamp(r,icon<0?bow??=Marker(2):Resources.Load<Texture2D>("StatusAtlas"),-.025f,.065f,.223f,.945f);
            if(unit?.Bound==true)SwineIcon(artwork);
            else if(icon>=0)artwork.uvRect=new Rect(icon%4*.25f,(3-icon/4)*.25f,.25f,.25f);
            var ink=artwork.gameObject.AddComponent<Outline>();ink.effectColor=Color.black;ink.effectDistance=Vector2.one*1.45f;
        }
        private int IntentArt(U a)
        {
            if(a==tactics.Hero)return 15;
            if(a==tactics.Sword)return tactics.Hold?12:13;
            if(a.Id<4)return 9;
            if(a.Done)return 4;
            if(a.Major||a.Plan is T.Move.Gather or T.Move.Haste)return 3;
            return a.Plan switch {
                T.Move.Strike=>a.Card.EnemyUsesRangedWeapon?-1:13,T.Move.Protect=>9,T.Move.Mend=>7,T.Move.Cleanse=>17,T.Move.Empower=>13,
                T.Move.Curse or T.Move.Drain or T.Move.Taunt=>2,T.Move.Prepare=>8,T.Move.Rally or T.Move.Reinforce=>14,_=>12};
        }
        private void SelectUnit(U a)
        {
            if(reviewing||cardQuestion||trivia!=null||playingMoves||!a.Alive||MenuIsOpen)return;
            var t=tactics;
            if(a.Id>=4)
            {
                if(!t.CanSelectEnemy(a)){HoverUnit(a,true);return;}
                if(tactic==S.Flurry&&a!=t.Focus&&t.Taunter==null)t.Second=t.Second==a?null:a;
                else {t.SelectFocus(a);if(!t.Options().Contains(tactic))tactic=t.Defense?S.Block:S.Attack;}
            }
            else if(a==t.Sword)
            {
                if(t.Hold)t.Hold=false;
                else if(t.Pin!=null){t.Hold=true;t.Pin=null;}
                else t.Pin=t.Focus;
            }
            else if(a==t.Shield&&t.Watch!=T.Command.Line)t.Protect=t.Protect==0&&t.Sword?.Alive!=true?2:(t.Protect+1)%3;
            else return;
            DisplayTactics();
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
            if(!playingMoves&&trivia==null&&hovered!=null&&rings.TryGetValue(hovered,out var old))old.gameObject.SetActive(Highlighted(hovered));
            hovered=on?a:null;
            if(!on||MenuIsOpen)return;
            if(playingMoves||trivia!=null||cardQuestion)
            {
                detail=GearPanel(tagLayer,"Resource details",.375f,.91f,.625f,.99f,Coffee);
                ShopText(detail,MeterText(a),.02f,0,.98f,1,21,Parchment);
                return;
            }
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
                T.Move.Haste=>$"{T.HasteCost} Fear - enemy +1 on next roll. Correct {DifficultyName(a.Card.FearCounterTier)} or higher to stop. {T.HasteCooldown} rounds to recharge.",
                T.Move.Taunt=>"5 Fear - Taunt for 2 offensive turns. Cleanse or pit the taunter to break it.",
                T.Move.Mend=>"1 Fear · Restore up to 3 HP",T.Move.Cleanse=>"1 Fear · Free ally from stun",
                T.Move.Empower=>"1 Fear · +2 damage on next strike, up to group cap",T.Move.Protect=>"Intercept up to 2 HP",T.Move.Rally=>"+1 Strike next round",
                T.Move.Curse=>"On failure, lose 1 Faith gain",T.Move.Drain=>"On failure, drain 1 Faith",
                T.Move.Prepare=>"Charge an interruptible attack",T.Move.Gather=>"Draw from World Fear",
                T.Move.Reinforce=>"Call one reinforcement",T.Move.Hold=>"No attack this phase",
                _=>a.Card.IncomingAttackKind+"   ·   "+a.Damage+" incoming damage"};
            if(a==t.Hero&&t.Book?.IsAngelTrial!=true)
            {
                var order=t.Initiative;
                explanation=$"Initiative score {order.Score:+0;-0;0}   Accuracy {order.Accuracy:P0}   Time used {order.MeanElapsed:P0}"+
                    "\nCorrect by 40% / 70% earns 2 / 1. Wrong -1, timeout -2. Roll bonus capped at 2.";
                if(t.Armor.resistance!=ChestResistance.None)
                    explanation+="\n"+(t.Armor.HP==0?"Armor broken":t.Armor.resistance==ChestResistance.Blessed?
                        $"Blessed   {t.BlessedRounds}/4 perfect rounds toward +1 armor HP":t.Armor.Trait);
            }
            if(a.Id>=4&&!t.CanSelectEnemy(a)){
                explanation=$"Taunted - {t.TauntTurns} turns remaining.\nYou must attack {Title(t.Taunter)} or remove Taunt. Genuine AOE still works.";
                plan="Target locked";
            }
            if(t.Pair!=null&&a==t.Shield&&a.Alive){
                stat=$"Guard {a.Guard}    Armor {(t.Level>=10?2:1)}";
                explanation=t.Protect==a.Id?"Guarding self":$"Intercept vs {Title(t.Focus)}: {t.CoverChance(t.Focus,t.Watch==T.Command.Line)}%";
            }
            if(t.Ghost(a)){plan="Recovering until full HP";target=null;}
            string known=a.Card?.ScanActive==true?(a.Data.Type is BasicEnemy.Firebrand or BasicEnemy.PitchBearer?"   ·   Fire resistant":a.Dark?"   ·   Weak to fire":""):"";
            ShopText(box,$"{Title(a)}   ·   Lv {a.Level}    {MeterText(a)}",.04f,.689f,.96f,.97f,23,Parchment,TextAlignmentOptions.Left);
            ShopText(box,role+"\n"+stat+"\n"+plan+(target==null||target==a||a.Done?"":"   ›   "+Title(target))+a.State+known+((a.Done&&t.CanSelectEnemy(a))||explanation==""?"":"\n"+explanation),.04f,.036f,.96f,.709f,21,RpgUi.Ivory,TextAlignmentOptions.Left);
        }
        private bool Highlighted(U a,S? preview=null,string watchPreview=null)
        {
            var watch=watchPreview??watchSkill;
            if(tactics.IsW&&!tactics.Defense&&watch is ("Valor" or "Ball"))
                return tactics.ChainTargetsFor(watch=="Ball").Contains(a);
            var skill=preview??tactic;
            return a==tactics.Focus&&(tactics.Defense||skill!=S.Darkness)||
                !tactics.Defense&&a.Id>=4&&tactics.Affected(skill).Contains(a);
        }
        private void MakePlates()
        {
            var t=tactics;
            plates.Clear();meters.Clear();rings.Clear();hovered=null;
            foreach(var a in t.Foes.Concat(t.Friends).Where(a=>a.Alive||t.Ghost(a)))
            {
                if(t.Finished&&a.Id is 1 or 2)continue;
                var f=cast[a].Foot;
                var ring=Stamp(tagLayer,InkSprite(a==t.Focus?"target-primary":"target-secondary").texture,
                    f.x-.078f*f.z,f.y-.029f,f.x+.078f*f.z,f.y+.032f);
                rings[a]=ring.rectTransform;ring.gameObject.SetActive(Highlighted(a));
                ManuscriptMotion.Attach(this,ring.rectTransform,InkCue.Target,true);
                var hit=GearPanel(tagLayer,"Model "+Title(a),f.x-.052f*f.z,f.y,f.x+.052f*f.z,f.y+.205f*f.z,Color.clear);BindUnit(hit,a);
                var r=plates[a]=GearPanel(tagLayer,"Nameplate "+Title(a),0,0,1,1,Color.clear);
                PlateArt(r,Title(a),a,IntentArt(a));
                if(a==t.Hero&&t.WarningActive&&!t.Finished){
                    var ward=GearPanel(r,"Warning phases",.03f,1.03f,1.04f,1.58f,new Color(.045f,.15f,.26f,.96f));
                    ShopText(ward,"Warning · "+t.WarningPhases+(t.WarningPhases==1?" phase":" phases"),.01f,0,.99f,1,20,new Color(.7f,.93f,1));
                    foreach(var graphic in ward.GetComponentsInChildren<Graphic>())graphic.raycastTarget=false;
                }
                if(a.Poison!=null)PoisonBadge(r,a.Poison);
                if(a.Chained||a==t.Companion&&t.Guardian.Maintaining>0)
                {
                    float top=a.WardTier>0||a.Poison.Turns>0?-.72f:-.03f;
                    float edge=a==t.Companion?.29f:.08f;
                    var badge=GearPanel(r,"Angelic binding",-edge,top-.62f,1+edge,top,new Color(.12f,.06f,.24f,.97f));
                    JudgmentMesh.Icon(badge,.01f,0,.23f,1);
                    ShopText(badge,a==t.Companion?t.Guardian.Status:$"Chained · {a.AngelicBinding}",.22f,0,.98f,1,19,RpgUi.Gold);
                    foreach(var g in badge.GetComponentsInChildren<Graphic>())g.raycastTarget=false;
                }
                if(tactic==S.Chains&&!reviewing&&!playingMoves&&!cardQuestion&&t.ChainTargets().Contains(a))
                {
                    float top=a.WardTier>0||a.Poison.Turns>0?-.72f:-.03f;
                    var odds=GearPanel(r,"Chain forecast",-.17f,top-1.05f,1.17f,top,new Color(.1f,.045f,.20f,.96f));
                    string chances=string.Join(" / ",Enumerable.Range(1,4).Select(v=>t.BindingChance(a,(int)QuestionTier(v)+1)+"%"));
                    ShopText(odds,chances+"\nMax "+t.BindingLimit(a)+(t.BindingLimit(a)==1?" action":" actions"),0,0,1,1,19,RpgUi.Gold);
                    foreach(var g in odds.GetComponentsInChildren<Graphic>())g.raycastTarget=false;
                }
                if(a.Bound){
                    var badge=GearPanel(r,"Cast Out timer",.14f,-.70f,.86f,-.03f,new Color(.18f,.04f,.27f,.96f));
                    ShopText(badge,"Cast Out  "+a.BanishTurns,0,0,1,1,18,RpgUi.Gold);
                    foreach(var g in badge.GetComponentsInChildren<Graphic>())g.raycastTarget=false;
                }
                if(tactic==T.Skill.Fire&&!reviewing&&!playingMoves&&a.Id>=4&&t.Affected(tactic).Contains(a)){
                    var fire=GearPanel(r,"Fire forecast",-.16f,a.WardTier>0?-1.33f:-.66f,1.16f,a.WardTier>0?-.7f:0,new Color(.16f,.046f,.014f,.94f));
                    string forecast=t.FirePower(a,1)==0?"Immune":string.Join(" / ",Enumerable.Range(1,4).Select(v=>t.FirePreview(a,v)))+" HP";
                    ShopText(fire,forecast,0,0,1,1,19,RpgUi.Gold);
                    foreach(var graphic in fire.GetComponentsInChildren<Graphic>())graphic.raycastTarget=false;
                }
                if(a.WardTier>0)
                {
                    var notice=GearPanel(r,"Dark Shield",-.05f,-.68f,1.05f,-.04f,new Color(.12f,.045f,.2f,.91f));
                    ShopText(notice,$"−{25*a.WardTier}%  ·  {a.WardRounds}r",0,0,1,1,18,new Color(.91f,.77f,1f));
                    foreach(var g in notice.GetComponentsInChildren<Graphic>())g.raycastTarget=false;
                }
                if(a==t.Focus&&Highlighted(a))Stamp(r,triangle??=Marker(1),.51f,1.04f,.716f,1.55f);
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
            var obstacles=new List<Rect>{CombatWindowBounds(LayoutPart.TurnOrder,SampleSize(LayoutPart.TurnOrder)),new(size.x*.374f,size.y*.811f,size.x*.252f,size.y*.183f),new(size.x*.892f,size.y*.917f,size.x*.108f,size.y*.083f)};
            if(flyout&&layout.positions[(int)LayoutPart.CombatList].x>=0)
                obstacles.Add(new Rect(flyout.anchoredPosition,Vector2.Scale(flyout.rect.size,flyout.localScale)));
            bool taunted=tactics?.Taunter!=null;
            if(taunted)obstacles.Add(new Rect(.377f*size.x,.865f*size.y,.363f*size.x,.060f*size.y));
            plateBounds.Clear();
            foreach(var a in plates.Keys)
            {
                var f=cast[a].Foot;
                obstacles.Add(new Rect((f.x-.052f*f.z)*size.x,(f.y+.108f*f.z)*size.y,.104f*f.z*size.x,.115f*f.z*size.y));
            }
            foreach(var a in plates.Keys.OrderByDescending(x=>cast[x].Foot.y))
            {
                var f=cast[a].Foot;
                float lift=cast[a].Celestial?.295f:a==tactics.Companion&&tactics.Guardian.Ghost?.333f:.225f;
                float w=156*scale, h=PlateHeight*scale, head=(f.y+lift*f.z)*size.y, arrow=a==tactics.Focus?31*scale:0;
                bool forecast=plates[a].Find("Chain forecast");
                bool badge=plates[a].Find("Angelic binding");
                float margin=forecast?.17f*w:badge?(a==tactics.Companion?.29f:.08f)*w:0;
                if(taunted&&a.Id<4)margin=Mathf.Max(margin,.44f*w);
                float below=(forecast?1.08f:badge?.65f:0)*h;
                if(below>0&&(a.WardTier>0||a.Poison.Turns>0))below+=.72f*h;
                float y=Mathf.Max(head-9*scale,head+12*scale+dy)+below;
                Rect best=default;float min=float.MaxValue;
                for(int i=-10;i<=10;i++)for(int j=-8;j<=10;j++)
                {
                    float x=Mathf.Clamp(f.x*size.x-w*.5f+i*w*.16f,9*scale+margin,size.x-w-9*scale-margin);
                    float bottom=Mathf.Clamp(y+j*h*.4f,.265f*size.y,size.y-h-arrow-9*scale);
                    float score=Mathf.Abs(x+w*.5f-f.x*size.x)+1.1f*Mathf.Abs(y-bottom);
                    if(score>=min)continue;
                    var padded=new Rect(x-8*scale-margin,bottom-6*scale-below,w+16*scale+2*margin,h+arrow+13*scale+below);
                    if(obstacles.Any(o=>o.Overlaps(padded)))continue;
                    min=score;best=padded;
                }
                if(min==float.MaxValue)best=new Rect(Mathf.Clamp(f.x*size.x-w/2,9*scale+margin,size.x-w-9*scale-margin)-8*scale-margin,
                    Mathf.Clamp(y,.265f*size.y,size.y-h-arrow-9*scale)-6*scale-below,w+16*scale+2*margin,h+arrow+13*scale+below);
                plateBounds[a]=best;obstacles.Add(best);
                var r=plates[a];r.anchorMin=r.anchorMax=r.pivot=Vector2.zero;
                r.sizeDelta=new Vector2(156,PlateHeight);r.localScale=Vector3.one*scale;
                r.anchoredPosition=best.position+new Vector2(8*scale+margin,6*scale+below);r.SetAsLastSibling();
            }
        }
    }
}
