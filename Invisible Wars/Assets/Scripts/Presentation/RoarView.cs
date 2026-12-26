using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using T=InvisibleWars.TriviaBattle.Tactical;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        static readonly Color RoarRed=new Color(1,.12f,.20f);
        readonly Dictionary<T.Unit,RoarEffect> roarIcons=new();
        static RoarEffect RoarGraphic(Transform parent,int icon=0)
        {
            var fx=new GameObject("Provoking Roar",typeof(RectTransform),typeof(CanvasRenderer),typeof(RoarEffect)).GetComponent<RoarEffect>();
            fx.rectTransform.SetParent(parent,false);fx.raycastTarget=false;fx.Icon=icon;
            return fx;
        }
        void ShowTauntStatus()
        {
            var t=tactics;var source=t.Taunter;
            if(source==null)return;
            foreach(var ally in t.Friends.Where(a=>a.Alive&&!t.Ghost(a))){
                if(!plates.TryGetValue(ally,out var plate))continue;
                var icon=RoarGraphic(plate,2);RpgUi.Place(icon.rectTransform,1.03f,.22f,1.27f,.85f);
                ShopText(plate,t.TauntTurns.ToString(),1.24f,.23f,1.44f,.83f,21,RoarRed).raycastTarget=false;
            }
            var bar=GearPanel(tagLayer,"Taunted",.377f,.865f,.74f,.925f,new Color(.12f,.015f,.025f,.94f));
            ShopText(bar,$"TAUNTED · {t.TauntTurns} offensive turns · {Title(source)}",.01f,0,.99f,1,21,RoarRed).raycastTarget=false;
            bar.gameObject.AddComponent<CanvasGroup>().blocksRaycasts=false;
        }
        void TickTauntMarks()
        {
            var t=tactics;if(t==null)return;
            var source=t.Taunter;
            bool selecting=!playingMoves&&!reviewing&&trivia==null&&cardQuestion==null&&!t.Defense;
            foreach(var pair in cast){
                var a=pair.Key;var f=pair.Value;
                if(a.Id<4||!f.Image)continue;
                bool marked=a==source;
                f.Light?.SetTaunt(marked,selecting&&source!=null&&!marked);
                if(marked&&!roarIcons.TryGetValue(a,out var icon)){
                    icon=RoarGraphic(f.Image.rectTransform,1);roarIcons[a]=icon;
                    RpgUi.Place(icon.rectTransform,.43f,.82f,.57f,.96f);
                }
                if(roarIcons.TryGetValue(a,out var shown)&&shown){shown.gameObject.SetActive(marked);shown.Reduced=reduceStoryMotion;shown.SetVerticesDirty();}
                if(rings.TryGetValue(a,out var ring)&&ring){
                    var image=ring.GetComponent<RawImage>();
                    image.color=marked?new Color(1,.10f,.16f,reduceStoryMotion?.92f:.76f+.22f*Mathf.Sin(Time.unscaledTime*4)):new Color(1,1,1,a==t.Focus?1:.58f);
                    if(marked)ring.gameObject.SetActive(true);
                }
            }
        }
        static readonly Dictionary<string,Texture2D[]> roarClips=new();
        IEnumerator PresentRoar(T.Unit source,string report)
        {
            var t=tactics;var f=cast[source];var home=f.Foot;var stage=theater.anchoredPosition;
            var allies=t.Friends.Where(a=>a.Alive&&!t.Ghost(a)&&cast.ContainsKey(a)).ToArray();
            var fx=RoarGraphic(theater);RpgUi.Place(fx.rectTransform,0,0,1,1);
            fx.Source=home;fx.Allies=allies.Select(a=>(Vector2)cast[a].Foot+Vector2.up*.12f).ToArray();fx.Reduced=reduceStoryMotion;
            fx.Locked=t.Taunter==source;
            var notice=GearPanel(layoutScreen,"Provoking Roar result",.28f,.12f,.72f,.19f,Coffee);
            ShopText(notice,report,0,0,1,1,23,fx.Locked?RoarRed:RpgUi.Ivory);
            notice.gameObject.AddComponent<CanvasGroup>().blocksRaycasts=false;
            string clip=source.Data.Rank==3?"FallenAngel":source.Data.Type switch{
                BasicEnemy.ArmedInfiltrator=>"Warrior",BasicEnemy.PossessedScout=>"RopeCutter",
                BasicEnemy.FalseMessenger=>"FalseGuide",BasicEnemy.ShepherdAmbusher=>"RavineAmbusher",
                _=>source.Data.Type.ToString()};
            if(!roarClips.TryGetValue(clip,out var frames)){
                frames=Enumerable.Range(0,45).Select(i=>Resources.Load<Texture2D>("ProvokingRoar/"+clip+"/"+i.ToString("000"))).ToArray();
                roarClips[clip]=frames;
            }
            if(f.Celestial)frames=battleStage.TacticalCelestialRoar;
            var labels=new List<GameObject>();
            int beats=0;bool heard=false,tagged=false;
            try{
                for(float time=0;time<2.2f;){
                    if(MenuIsOpen){yield return null;continue;}
                    var pose=frames[Mathf.Min(frames.Length-1,(int)(time*20))];
                    f.Image.texture=pose?pose:f.Attack[Mathf.Min(f.Attack.Length-1,(int)(Mathf.Clamp01(time/1.1f)*f.Attack.Length))]??f.Idle;
                    var foot=home;foot.x-=reduceStoryMotion?0:.022f*Mathf.Sin(Mathf.PI*Mathf.Min(1,time/2.2f));Position(f,foot);
                    while(beats<3&&time>=.14f+beats*.18f){prototypeAudio.PlayRoarChallenge(beats++,source.Data.Type is BasicEnemy.Hewer or BasicEnemy.ScaffoldWrecker);}
                    if(!heard&&time>=1.1f){prototypeAudio.PlayProvokingRoar();heard=true;}
                    if(!tagged&&time>=1.7f){
                        tagged=true;
                        if(fx.Locked)foreach(var a in allies){
                            var p=cast[a].Foot;var label=ShopText(layoutScreen,"TAUNTED!",p.x-.08f,p.y+.22f,p.x+.08f,p.y+.28f,23,RoarRed);
                            label.raycastTarget=false;labels.Add(label.gameObject);
                        }
                    }
                    float wave=Mathf.Clamp01((time-1.1f)/.6f);
                    foreach(var a in allies){var af=cast[a];var p=af.Foot;p.x-=reduceStoryMotion?0:.014f*Mathf.Sin(wave*Mathf.PI);Position(af,p);}
                    float shake=reduceStoryMotion||time<1.1f?0:Mathf.Clamp01(1-(time-1.1f)/.28f)*2.2f;
                    theater.anchoredPosition=stage+new Vector2(Mathf.Sin(time*97),Mathf.Cos(time*83))*shake;
                    fx.TimeValue=time;fx.SetVerticesDirty();TickTauntMarks();
                    time+=Time.deltaTime;yield return null;
                }
            }finally{
                if(theater)theater.anchoredPosition=stage;
                if(f.Image&&theater){f.Image.texture=f.Idle;Position(f,home);}
                foreach(var a in allies)if(cast[a].Image&&theater)Position(cast[a],cast[a].Foot);
                foreach(var label in labels)if(label)Destroy(label);
                if(fx)Destroy(fx.gameObject);if(notice)Destroy(notice.gameObject);
            }
        }
    }
}
