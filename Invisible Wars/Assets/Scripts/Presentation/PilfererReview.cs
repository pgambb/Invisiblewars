#if UNITY_EDITOR
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        IEnumerator PilfererCheck()
        {
            foreach(var clip in NightPilfererArt.Clips)NightPilfererArt.Frames(clip.Key);
            saveId=null;mainTitleMenu.SetActive(false);loadMenu.SetActive(false);occupationBackdrop?.SetActive(false);
            var root=AddPanel("Night Pilferer visual review",layoutScreen,Vector2.zero,Vector2.one);
            root.SetAsLastSibling();root.GetComponent<Image>().color=new Color(.035f,.04f,.07f);
            RawImage Art(string name,Transform parent,float x,float y,float w,float h){
                var image=new GameObject(name,typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
                image.transform.SetParent(parent,false);image.raycastTarget=false;
                var r=image.rectTransform;r.anchorMin=r.anchorMax=new Vector2(x,y);r.sizeDelta=new Vector2(w,h);return image;
            }
            var background=Art("Genesis at night",root,.5f,.5f,1280,720);
            background.rectTransform.anchorMin=Vector2.zero;background.rectTransform.anchorMax=Vector2.one;
            background.rectTransform.offsetMin=background.rectTransform.offsetMax=Vector2.zero;
            background.texture=Resources.Load<Texture2D>("Battlefields/Genesis");
            var material=new Material(Resources.Load<Shader>("FieldDepth"));background.material=material;material.SetFloat("_Night",1);
            var heading=ShopText(root,"NIGHT PILFERER  /  VISUAL PROTOTYPE",.04f,.90f,.96f,.98f,26,RpgUi.Ivory);
            var footer=AddPanel("Review caption",root,new Vector2(.12f,.02f),new Vector2(.88f,.16f));RpgUi.Frame(footer,RpgUi.Gold);
            var label=ShopText(footer,"",.02f,.30f,.98f,.95f,25,RpgUi.Ivory);
            ShopText(footer,"Original creature rig · campaign activation pending visual review",.02f,.04f,.98f,.30f,16,RpgUi.Gold);
            var shade=new Texture2D(96,32,TextureFormat.RGBA32,false);
            for(int y=0;y<32;y++)for(int x=0;x<96;x++){
                float r=new Vector2((x-47.5f)/47.5f,(y-15.5f)/15.5f).magnitude;
                shade.SetPixel(x,y,new Color(.09f,.055f,.08f,(1-Mathf.SmoothStep(0,1,r))*.6f));
            }
            shade.Apply();
            var humanShadow=Art("Human contact shadow",root,.25f,.35f,180,35);humanShadow.texture=shade;
            var creatureShadow=Art("Pilferer contact shadow",root,.66f,.35f,120,25);creatureShadow.texture=shade;
            var reference=Art("Human height reference",root,.25f,.51f,540,540);
            reference.texture=PrototypeArt.ReadTexture("BoardWarrior");reference.uvRect=new Rect(1,0,-1,1);
            var actor=Art("Night Pilferer",root,.66f,.48f,540,540);
            var home=actor.rectTransform.anchoredPosition;
            var smoke=Art("Dark wisps",root,.66f,.34f,240,180);smoke.texture=PrototypeArt.ReadTexture("NightThiefSmoke");
            smoke.transform.SetSiblingIndex(actor.transform.GetSiblingIndex());smoke.color=new Color(.3f,.2f,.4f,.2f);
            var inset=AddPanel("Map marker preview",root,new Vector2(.82f,.17f),new Vector2(.98f,.39f));RpgUi.Frame(inset,RpgUi.Gold);
            ShopText(inset,"Map scale",.03f,.02f,.97f,.20f,16,RpgUi.Ivory);
            var marker=Art("Pilferer map sprite",inset,.5f,.60f,140,140);
            var prop=Art("Stolen possession",root,.52f,.45f,36,36);prop.gameObject.SetActive(false);
            actor.texture=marker.texture=NightPilfererArt.Frames("Idle")[0];
            var balance=new BoardRun(723,BoardChapter.Genesis);balance.AdjustConstructWorldFear(30-balance.Fear);
            TriviaBattle Thief(){
                var t=new TriviaBattle(false,8,20,10,HeroOccupation.ProdigalSon,1,FearSpecial.DirtyTricks);
                t.ConfigureFearRank(TriviaBattle.FearRank.Minion);t.MakePickpocket();return t;
            }
            // Exercise the existing item/escape callback, with isolated counters only.
            var rules=Thief();int possessions=1;
            rules.ResolveThiefRound(balance,true,0,()=>{possessions--;return true;});
            if(possessions!=1||rules.HasStolenItem)throw new Exception("Correct answer allowed theft");
            rules.ResolveThiefRound(balance,false,0,()=>{possessions--;return true;});
            if(possessions!=0||!rules.HasStolenItem||rules.ThiefAction!=ThiefMove.Grab)throw new Exception("Theft callback failed");
            rules.ResolveThiefRound(balance,true,99,()=>false);
            if(rules.ThiefAction==ThiefMove.Fled)throw new Exception("Escape prevention failed");
            rules.ResolveThiefRound(balance,true,0,()=>false);
            if(rules.ThiefAction!=ThiefMove.Fled)throw new Exception("Escape resolution failed");
            foreach(var segment in new[]{
                ("Appear","Appearing from darkness",32),("Idle","Nervous watch and hand-rubbing",60),
                ("Run","Hunched scurry",48),("Scramble","Four-limbed scramble",48),
                ("Inspect","Checking the treasure sack",60),("Silver","Sticky Fingers / silver visual",40),
                ("Grab","Pilfer / eligible item visual",40),("Hit","Caught in the act",32),
                ("Escape","Smoke and Run / escape attempt",48),("Defeat","Defeat / dropped sack and recovered treasure",60),
                ("Appear","Returning for daylight visibility",32),("Idle","Daylight visibility",60),
                ("Vanish","Disappearing into darkness",36)}){
                string clip=segment.Item1;label.text=segment.Item2;
                var frames=NightPilfererArt.Frames(clip);
                bool looping=clip is "Idle" or "Run" or "Scramble";
                bool stealing=clip is "Silver" or "Grab";
                if(segment.Item2=="Daylight visibility")material.SetFloat("_Night",0);
                if(clip=="Vanish")material.SetFloat("_Night",1);
                if(clip=="Hit")prototypeAudio.PlayFlurryHit(false);
                if(stealing){prop.gameObject.SetActive(true);prop.texture=clip=="Silver"?PrototypeArt.ReadTexture("ImprovisedCoin"):ItemArt(Treasure.HearthCake);prototypeAudio.PlayDiceSettle();}
                else prop.gameObject.SetActive(false);
                for(int i=0;i<segment.Item3;i++){
                    float t=(float)i/(segment.Item3-1);
                    int f=looping?i%frames.Length:Mathf.Min(frames.Length-1,(int)(t*frames.Length));
                    actor.texture=marker.texture=frames[f];
                    float travel=clip is "Run" or "Scramble"?Mathf.Sin(t*Mathf.PI)*-180:clip=="Escape"?180*t:0;
                    actor.rectTransform.anchoredPosition=home+new Vector2(travel,0);
                    creatureShadow.rectTransform.anchoredPosition=new Vector2(travel,0);
                    actor.color=new Color(1,1,1,clip=="Vanish"?1-t:clip=="Appear"?t:1);
                    smoke.rectTransform.localScale=Vector3.one*(.9f+.1f*Mathf.Sin(i*.3f));
                    smoke.color=new Color(.3f,.2f,.4f,clip is "Appear" or "Vanish" or "Defeat"?.35f:.10f);
                    if(stealing){prop.rectTransform.anchorMin=prop.rectTransform.anchorMax=Vector2.Lerp(new Vector2(.43f,.44f),new Vector2(.70f,.43f),Mathf.SmoothStep(0,1,t));prop.color=new Color(1,1,1,t>.85f?(1-t)/.15f:1);}
                    yield return i==segment.Item3/2?"pilferer-"+clip.ToLowerInvariant()+(material.GetFloat("_Night")==0?"-day":"-night"):null;
                }
            }
            actor.rectTransform.anchoredPosition=home;actor.color=Color.white;
            Debug.Log("PASS Night Pilferer: 12 complete clips, day/night and map-scale presentation, isolated theft prevention and escape callbacks; isolated prototype sequence complete");
            Destroy(material);Destroy(shade);Destroy(root.gameObject);
            yield return null;
            constructFighting=false;occupation=HeroOccupation.ProdigalSon;
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;
            pendingThief=new BoardEncounter(run.Position,BasicEnemy.RopeCutter,2,FearSpecial.CutTheSeconds,false);
            StartBattle(pendingThief);
            if(enemyIntroPanel.activeSelf)BeginBattle();
            for(int n=0;n<12;n++)yield return null;
            var integrated=battleStage.PilfererMotionCheck();
            while(integrated.MoveNext())yield return integrated.Current;
            var mapCheck=boardActors.PilfererMapCheck();
            while(mapCheck.MoveNext())yield return mapCheck.Current;
        }
    }
}
#endif
