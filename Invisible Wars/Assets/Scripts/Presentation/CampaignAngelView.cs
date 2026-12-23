using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using T=InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        RawImage chapterSword,chapterShield,bladeShade,guardShade;
        Texture2D[] bladeStand,bladeAttack,shieldGuard;
        StunnedVisual chapterSwordStun,chapterShieldStun;
        bool angelsMoving;
        T arrivingParty;
        void ReleaseAngelArt(){
            foreach(var frames in new[]{bladeStand,bladeAttack})
                if(frames!=null)foreach(var tex in frames)if(tex)Destroy(tex);
        }
        void TickAngels(){
            var t=onBattleStage&&tactics==null?battle?.EscortFight:null;
            if(t==null){
                arrivingParty=null;
                if(bladeShade)bladeShade.gameObject.SetActive(false);
                if(guardShade)guardShade.gameObject.SetActive(false);
                if(chapterSword)chapterSword.gameObject.SetActive(false);
                if(chapterShield)chapterShield.gameObject.SetActive(false);
                return;
            }
            if(angelsMoving){chapterSwordStun?.SuspendPose();chapterShieldStun?.SuspendPose();return;}
            if(MenuIsOpen||Time.timeScale==0)return;
            if(arrivingParty!=t){chapterSwordStun?.ResetPose();chapterShieldStun?.ResetPose();}
            bladeStand??=SwordFrames("Guard",16);
            shieldGuard??=PrototypeArt.ReadFrames("AidShield",6);
            void Place(ref RawImage art,ref RawImage shade,ref StunnedVisual status,T.Unit unit,float x,float y,Texture2D pose){
                if(!art){
                    art=battleStage.GuardianImage();art.name=unit.Name;
                    art.uvRect=new Rect(1,0,-1,1);
                }
                if(!status)status=StunnedVisual.Attach(art,()=>false,()=>MenuIsOpen||Time.timeScale==0,()=>reduceStoryMotion);
                status.Active=()=>unit.Alive&&(unit.Stun>0||unit.StunPose||unit.NeedsCleanse)&&!t.Servants&&(battle.ChapterWave==null||battle.ChapterWave==landedChapterWave);
                status.Identity=unit==t.Sword?"Azriel":"Shamar";
                bool visible=!t.Servants&&(unit.Alive||unit.Ghost);
                if(!shade)shade=battleStage.AngelShadow();
                shade.gameObject.SetActive(visible);
                shade.color=new Color(1,1,1,unit.Ghost?.15f:.82f);
                float ground=y+(unit==t.Sword?.045f:.047f);
                RpgUi.Place(shade.rectTransform,x-.047f,ground-.009f,x+.047f,ground+.009f);
                art.gameObject.SetActive(visible);
                float width=.145f*Screen.height/Screen.width;
                RpgUi.Place(art.rectTransform,x-width,y,x+width,y+.29f);
                if(!status.TickPose(unit==t.Sword?bladeStand[0]:shieldGuard[0],unit.Alive,Time.deltaTime,reduceStoryMotion))art.texture=pose;
                AngelicSpirit.Set(art,unit.Ghost?AngelicSpirit.Kind.Holy:AngelicSpirit.Kind.Human,true);
            }
            Place(ref chapterSword,ref bladeShade,ref chapterSwordStun,t.Sword,.107f,.49f,bladeStand[reduceStoryMotion?0:(int)(Time.time*8)%16]);
            Place(ref chapterShield,ref guardShade,ref chapterShieldStun,t.Shield,.377f,.42f,shieldGuard[0]);
            if(arrivingParty!=t&&!t.Servants){
                arrivingParty=t;
                AngelicSpirit.Arrive(chapterSword,t.Sword.Ghost?AngelicSpirit.Kind.Holy:AngelicSpirit.Kind.Human);
                AngelicSpirit.Arrive(chapterShield,t.Shield.Ghost?AngelicSpirit.Kind.Holy:AngelicSpirit.Kind.Human);
            }
        }
        IEnumerator PresentAngels(T t){
            if(!chapterShield||!chapterSword)yield break;
            angelsMoving=true;
            try{
                foreach(var e in t.Events){
                    if(e.cue==T.Cue.Skip){
                        yield return StatusPulse((e.from==t.Sword?chapterSword:chapterShield).rectTransform,e.text,Brass);
                        continue;
                    }
                    bool catchHit=e.to==t.Shield;
                    bool sword=e.from==t.Sword;
                    if(!catchHit&&!sword&&e.from!=t.Shield)continue;
                    var art=sword?chapterSword:chapterShield;
                    if(t.Rolls.TryGetValue(e.from,out var roll))yield return RollCompanionDie(art,roll);
                    var frames=sword?(bladeAttack??=SwordFrames("Strike",14)):shieldGuard;
                    if(sword)prototypeAudio.PlayAttack(true,HeroOccupation.FutureWarrior,null);
                    else prototypeAudio.PlayDefense(HeroOccupation.ProdigalSon);
                    var rect=art.rectTransform;
                    var shade=(sword?bladeShade:guardShade).rectTransform;
                    var a=shade.anchorMin;var b=shade.anchorMax;
                    var lo=rect.anchorMin;var hi=rect.anchorMax;
                    var dest=catchHit?new Vector2(.31f,.36f):new Vector2(.68f,.38f);
                    var shift=dest-new Vector2((lo.x+hi.x)/2,lo.y);
                    var result=ShopText(layoutScreen,e.text,.55f,.59f,.87f,.69f,26,RpgUi.Gold);
                    result.gameObject.SetActive(false);
                    for(float u=0;u<1;){
                        if(MenuIsOpen){yield return null;continue;}
                        result.gameObject.SetActive(u>=.42f);
                        float weight=Mathf.SmoothStep(0,1,Mathf.Min(u/.36f,(1-u)/.3f));
                        shade.anchorMin=a+weight*shift;shade.anchorMax=b+weight*shift;
                        rect.anchorMin=lo+weight*shift;rect.anchorMax=hi+weight*shift;
                        art.texture=frames[Mathf.Min(frames.Length-1,(int)(u*frames.Length))];
                        u+=Time.deltaTime/.83f;
                        yield return null;
                    }
                    rect.anchorMin=lo;rect.anchorMax=hi;shade.anchorMin=a;shade.anchorMax=b;Destroy(result.gameObject);
                }
            }finally{angelsMoving=false;TickAngels();}
        }
    }
}
