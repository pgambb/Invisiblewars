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
        private RectTransform partyDock,intentDock;
        private int commandPage;
        private static readonly Color Coffee=new Color32(32,20,12,252);
        private static readonly Color Parchment=new Color32(255,236,206,255);
        private static string Clean(string s)=>System.Text.RegularExpressions.Regex.Replace(s,"(?<=[a-z])(?=[A-Z])"," ");
        private string Title(U a)
        {
            if(a==null)return "—";
            if(a==tactics.Hero)return HeroOccupations.Name(occupation);
            if(a.Id<4)return a.Name;
            string root=Clean(a.Name.Substring(a.Name.IndexOf(' ')+1));
            var like=tactics.Foes.Where(x=>x.Name.EndsWith(" "+a.Name.Split(' ')[1])).ToList();
            return like.Count<2?root:root+" "+(like.IndexOf(a)+1);
        }
        private string PlanName(U a)
        {
            if(a.Done)return "Spent";
            if(a.Target!=null&&!a.Target.Alive)return "Canceled";
            if(a.Direct)return (a.Major?(a.Power==FearSpecial.None?"Dread":FearSpecials.Name(a.Power)):a.Card.EnemyUsesRangedWeapon?"Shot":"Strike")+" "+a.Damage;
            return a.Plan switch {T.Move.Prepare=>"Prepare Dread",T.Move.Gather=>"Gather Dread",_=>a.Plan.ToString()};
        }
        private void PlaceTacticalPanel(RectTransform frame,LayoutPart part)
        {
            if(!frame)return;
            var size=layoutScreen.rect.size;
            float scale=1+.05f*Steps(part);
            var pos=layout.positions[(int)part];
            if(part==LayoutPart.Plates)
            {
                frame.anchorMin=frame.anchorMax=frame.pivot=new Vector2(.5f,.5f);
                frame.sizeDelta=new Vector2(156,44);frame.localScale=Vector3.one*scale;
                frame.anchoredPosition=new Vector2(0,(pos.y-.5f)*144+274);
                return;
            }
            float width=part==LayoutPart.PartyDock?.268f:part==LayoutPart.IntentDock?.318f:.386f;
            frame.anchorMin=frame.anchorMax=frame.pivot=Vector2.zero;
            frame.sizeDelta=new Vector2(1920*width,256);
            float sx=size.x/1920,sy=size.y/1080;
            frame.localScale=new Vector3(sx*scale,sy*scale,1);
            frame.anchoredPosition=Vector2.Scale(size-Vector2.Scale(frame.rect.size,frame.localScale),new Vector2(Mathf.Clamp01(pos.x),Mathf.Clamp01(pos.y)));
        }
        private void Heading(RectTransform p,string name)
        {
            var label=ShopText(p,name,.19f,.792f,.81f,.983f,29,Parchment);
            label.fontStyle=FontStyles.Bold;
            GearPanel(p,"Fillet",.046f,.884f,.19f,.89f,Brass);
            GearPanel(p,"Fillet",.81f,.884f,.954f,.89f,Brass);
        }
        private void TacticalSample(RectTransform frame, LayoutPart part)
        {
            frame.GetComponent<Image>().color=Coffee;
            if(part==LayoutPart.Plates)
            {
                frame.GetComponent<Image>().color=Color.clear;
                PlateArt(frame,"Warrior",false,.8f,13);
                return;
            }
            Heading(frame,part==LayoutPart.PartyDock?"Party":part==LayoutPart.IntentDock?"Shared Defense":"Commands");
            string[] rows=part==LayoutPart.PartyDock?new[]{"Prodigal Son      28 / 28 HP","Shield      7 / 24 HP","Faith 8 / 8      Armor 7"}:
                part==LayoutPart.IntentDock?new[]{"Warrior   ›   Hero      Strike 5","Bowman   ›   Shield      Shot 2","Guardian       Protect"}:
                    new[]{"Block          Dodge          Parry","Counter       Shield Bearer","Easy      Medium      Hard      Very Hard"};
            for(int i=0;i<3;i++)ShopText(frame,rows[i],.04f,.55f-.23f*i,.96f,.76f-.23f*i,24,Parchment);
        }
        private RectTransform Section(LayoutPart part)
        {
            var p=GearPanel(layoutScreen,PartNames[(int)part],0,0,1,1,Coffee);
            RpgUi.Frame(p,RpgUi.Gold);PlaceTacticalPanel(p,part);return p;
        }
        private void Commands()
        {
            var t=tactics;
            partyDock=Section(LayoutPart.PartyDock);intentDock=Section(LayoutPart.IntentDock);
            Heading(partyDock,"Party");Heading(intentDock,t.Defense?"Shared Defense":"Your Attack");
            var allies=t.Friends.Where(a=>a.Alive).OrderBy(a=>a.Id).ToArray();
            float h=Mathf.Min(.232f,.615f/allies.Length);
            for(int i=0;i<allies.Length;i++)
            {
                var a=allies[i];float y=.79f-(i+1)*h;
                var row=TacButton(partyDock,"",.036f,y,.964f,y+h-.012f,()=>SelectUnit(a));
                var r=(RectTransform)row.transform;
                string order=a==t.Sword?(t.Hold?"Hold":t.Pin==null?"Follow":Title(t.Pin)):a==t.Shield?(t.LostCover?"Bash":t.Protect==0?"Hero":t.Protect==1?"Sword":"Self"):"";
                ShopText(r,Title(a)+(order==""?"":"  ›  "+order),.05f,0,.655f,1,22,Parchment,TextAlignmentOptions.Left);
                ShopText(r,$"{a.HP}/{a.Max} HP",.66f,0,.95f,1,22,Parchment,TextAlignmentOptions.Right);
            }
            ShopText(partyDock,$"Faith   {t.Faith}/{t.MaxFaith}         Armor   {t.Armor.HP}/{t.Armor.MaxHP}",.02f,.01f,.98f,.179f,23,Parchment);
            var foes=t.Living.OrderByDescending(a=>a.Order).ToArray();
            float rowH=Mathf.Min(.25f,(t.Defense?.74f:.594f)/foes.Length);
            for(int i=0;i<foes.Length;i++)
            {
                var a=foes[i];float y=.79f-rowH*(i+1);
                var row=TacButton(intentDock,"",.035f,y,.965f,y+rowH-.012f,()=>SelectUnit(a));
                var r=(RectTransform)row.transform;
                if(a==t.Focus){row.image.color=new Color32(152,91,31,255);RpgUi.Frame(r,new Color32(255,192,71,255));}
                else if(!t.Defense&&t.Affected(tactic).Contains(a))row.image.color=Patina;
                string target=a.Target==null||a.Target==a?"":"   ›   "+(a.Target==t.Hero?"Hero":Title(a.Target));
                ShopText(r,Title(a)+(t.Defense?target:$"    {a.HP}/{a.Max} HP"),.04f,0,.63f,1,22,Parchment,TextAlignmentOptions.Left);
                ShopText(r,t.Defense?PlanName(a):$"Guard {a.Guard}    Soak {a.Soak}",.636f,0,.96f,1,21,Parchment,TextAlignmentOptions.Right);
            }
            if(!t.Defense)ShopText(intentDock,$"{Title(t.Focus)}   ·   Lv {t.Focus.Level}   ·   {PlanName(t.Focus)}"+t.Focus.State,.03f,.025f,.97f,.182f,20,RpgUi.Gold);
            var actions=new List<(string name,Action click,bool selected,bool available)>();
            foreach(var s in t.Options())
            {
                actions.Add((t.Label(s)+(t.Cost(s)>0?"  ·  "+t.Cost(s):""),()=>{tactic=s;DisplayTactics();},s==tactic,t.Faith>=t.Cost(s)&&t.Affected(s).Any()));
            }
            foreach(bool sword in new[]{true,false})if(t.CanCall(sword))
            {
                actions.Add(((sword?"Call Sword":"Call Shield")+" · "+t.B.aid,()=>Summon(sword,false),false,true));
                if(t.Enhanced(sword))actions.Add(((sword?"Press":"Hold")+" · "+(t.B.aid+1),()=>Summon(sword,true),false,true));
            }
            bool pages=actions.Count>6;
            if(!pages)commandPage=0;
            var displayed=actions.Skip(commandPage*5).Take(pages?5:6).ToList();
            if(pages)displayed.Add((commandPage==0?"More ›":"‹ Back",()=>{commandPage=1-commandPage;DisplayTactics();},false,true));
            int cols=displayed.Count<=3?displayed.Count:(displayed.Count+1)/2;
            for(int i=0;i<displayed.Count;i++)
            {
                var entry=displayed[i];float dx=.95f/cols,x=.027f+i%cols*dx;
                float y=displayed.Count<=3?.443f:.698f-i/cols*.26f;
                var btn=TacButton(control,entry.name,x,y,x+dx-.008f,displayed.Count<=3?.923f:y+.238f,entry.click,entry.selected);
                btn.interactable=entry.available&&t.NeedQuestion;
                if(entry.selected)RpgUi.Frame((RectTransform)btn.transform,RpgUi.Gold);
                var label=btn.GetComponentInChildren<TMP_Text>();label.fontStyle=FontStyles.Bold;label.fontSizeMax=26;
            }
            if(!t.NeedQuestion){TacButton(control,"Resolve support",.18f,.075f,.82f,.392f,()=>AnswerTactics(true));return;}
            for(int i=0;i<4;i++)
            {
                int v=i+1;
                string label=new[]{"Easy","Medium","Hard","Very Hard"}[i];
                if(!t.Defense)
                {
                    int strike=t.Strike(v,tactic);
                    label+="\n"+(strike<t.Focus.Guard?"Miss":strike>=2*t.Focus.Guard?"Critical":"Hit")+" · "+strike;
                }
                TacButton(control,label,.027f+i*.238f,.065f,.255f+i*.238f,.398f,()=>AskTactics(v)).interactable=!constructFighting?CombatCountAt((QuestionDifficulty)i)>0:tacticalDeck==null||tacticalDeck.CountAt((QuestionDifficulty)i)>0;
            }
        }
    }
}
