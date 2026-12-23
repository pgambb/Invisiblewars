using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Wave=InvisibleWars.TriviaBattle.FearWave;
using T=InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        Wave landedChapterWave;
        readonly System.Collections.Generic.HashSet<Wave> landedTacticalWaves=new();
        bool WaveStunVisible(T fight,T.Unit unit)=>!playingMoves||!fight.Waves.Values.Any(w=>!landedTacticalWaves.Contains(w)&&w.Saves.Any(s=>s.Ally==unit&&s.Stunned));
        IEnumerator ShowFearWave(Wave wave,T fight,T.Unit source=null)
        {
            if(wave==null||wave.Saves.Count==0)yield break;
            var panel=GearPanel(layoutScreen,"Party defense",0,0,1,1,Color.clear);
            panel.gameObject.AddComponent<CanvasGroup>().blocksRaycasts=false;
            var labels=new TMPro.TMP_Text[wave.Saves.Count];
            var faces=new TMPro.TMP_Text[labels.Length];
            var dice=new RawImage[labels.Length];
            var impacts=new FearImpact[labels.Length];
            var actors=new RawImage[labels.Length];
            var colors=new Color[labels.Length];
            var guard=wave.Shared?(fight!=null?cast[fight.Shield].Image:chapterShield):null;
            var shadow=guard?(fight!=null?cast[fight.Shield].Shade:guardShade):null;
            var origin=guard?guard.rectTransform.localPosition:Vector3.zero;
            var ground=shadow?shadow.rectTransform.localPosition:Vector3.zero;
            var idle=guard?guard.texture:null;
            if(guard){
                shieldGuard??=PrototypeArt.ReadFrames("AidShield",6);
                if(fight==null)angelsMoving=true;
            }
            bool stunned=wave.Saves.Any(s=>s.Stunned);
            try{
                for(int i=0;i<labels.Length;i++){
                    var save=wave.Saves[i];
                    var actor=actors[i]=fight!=null?cast[save.Ally].Image:
                        save.Ally==null?soloElior:save.Ally==battle.EscortFight.Shield?chapterShield:chapterSword;
                    if(actor){
                        colors[i]=actor.color;
                        var fx=impacts[i]=new GameObject("Fear impact",typeof(RectTransform),typeof(CanvasRenderer),typeof(FearImpact)).GetComponent<FearImpact>();
                        // Stage art and dock use different canvas scaling. Keep the impact in stage space.
                        fx.rectTransform.SetParent(actor.rectTransform,false);
                        fx.raycastTarget=false;
                        fx.rectTransform.anchoredPosition=Vector2.zero;
                        fx.rectTransform.sizeDelta=Vector2.one*actor.rectTransform.rect.height;
                        fx.move=wave.Move;fx.stunned=save.Stunned;fx.blocked=save.Lost==0;fx.reduced=reduceStoryMotion;
                    }
                    float l=.5f-.122f*labels.Length+.244f*i;
                    var tray=GearPanel(panel,save.Name,l,.206f,l+.236f,.333f,Leather);
                    RpgUi.Frame(tray,save.Stunned?new Color(1,.58f,.15f):Brass);
                    var die=dice[i]=Stamp(tray,tetrahedronFace??=CreateDieFace(true),.012f,.084f,.26f,.916f);
                    faces[i]=ShopText(die.rectTransform,"",.15f,.11f,.85f,.68f,32,RpgUi.Ivory);
                    faces[i].outlineWidth=.25f;
                    labels[i]=ShopText(tray,save.Name+"\nDefending",.255f,0,.99f,1,22,Parchment);
                }
                bool hit=false;
                prototypeAudio.PlayDiceRoll();
                if(fight!=null&&wave.Shared||!FearSpecials.IsOverhead(wave.Move)){
                    if(wave.Move==FearSpecial.RainingArrows)prototypeAudio.PlayAttack(false,occupation,BasicEnemy.Bowman);
                    else if(wave.Move==FearSpecial.CinderWave)prototypeAudio.BrimstoneSound(false);
                    else prototypeAudio.PlayOverhead(wave.Move switch{
                        FearSpecial.StormField=>FearSpecial.LightningStorm,
                        FearSpecial.WaterWave or FearSpecial.FrostGale=>FearSpecial.ChillingRain,
                        _=>wave.Move});
                }
                for(float elapsed=0;elapsed<1.85f;){
                    if(MenuIsOpen){yield return null;continue;}
                    float u=Mathf.Clamp01(elapsed/.6f);
                    if(u>=1&&!hit){
                        hit=true;if(fight==null)landedChapterWave=wave;else landedTacticalWaves.Add(wave);prototypeAudio.PlayDiceSettle();
                        if(stunned)prototypeAudio.PlayCompanionStun();
                        if(wave.Shared)prototypeAudio.PlayDefense(HeroOccupation.ProdigalSon);
                    }
                    if(guard){
                        float brace=Mathf.SmoothStep(0,1,Mathf.Min(elapsed/.38f,(1.42f-elapsed)/.44f));
                        var shift=new Vector3(-panel.rect.width*.066f,-panel.rect.height*.043f)*brace;
                        guard.rectTransform.localPosition=origin+shift;
                        if(shadow)shadow.rectTransform.localPosition=ground+shift;
                        if(shieldGuard!=null&&shieldGuard.Length>0)
                            guard.texture=shieldGuard[(int)(Mathf.Clamp01(elapsed/1.42f)*(shieldGuard.Length-1))];
                    }
                    if(fight!=null&&wave.Shared&&source!=null){
                        var caster=cast[source];
                        var frames=caster.SkyBow??caster.Attack;
                        if(frames!=null&&frames.Length>0)caster.Image.texture=elapsed>=1?caster.Idle:frames[(int)(elapsed*frames.Length)];
                    }
                    for(int i=0;i<labels.Length;i++){
                        var s=wave.Saves[i];
                        if(impacts[i]){
                            impacts[i].phase=Mathf.Clamp01(elapsed/1.52f);
                            impacts[i].SetVerticesDirty();
                            if(hit)actors[i].color=Color.Lerp(colors[i],s.Lost>0?new Color(1,.44f,.36f):Color.cyan,Mathf.Clamp01(1-(elapsed-.6f)*3));
                        }
                        if(!reduceStoryMotion)dice[i].rectTransform.localRotation=Quaternion.Euler(0,0,360*(1-u)*(1-u));
                        faces[i].text=(hit||reduceStoryMotion?s.Face:1+(int)(elapsed*17)%4).ToString();
                        if(!hit)continue;
                        if(fight!=null)SetHealth(s.Ally,s.HP);
                        labels[i].text=$"{s.Name}\n{s.Face} + {s.Bonus} vs {s.Target}  ·  {s.Result}";
                    }
                    elapsed+=Time.deltaTime;yield return null;
                }
            }finally{
                for(int i=0;i<actors.Length;i++){
                    if(actors[i])actors[i].color=colors[i];
                    if(impacts[i])Destroy(impacts[i].gameObject);
                }
                if(guard){
                    guard.rectTransform.localPosition=origin;guard.texture=idle;
                    if(shadow)shadow.rectTransform.localPosition=ground;
                    if(fight==null)angelsMoving=false;
                }
                if(panel)Destroy(panel.gameObject);
            }
        }
    }
}
