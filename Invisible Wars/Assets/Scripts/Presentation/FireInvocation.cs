using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using T=InvisibleWars.TriviaBattle.Tactical;
using Mark=InvisibleWars.BrimstoneRain.Mark;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        internal RawImage FireCaster=>hero;
        internal RawImage FireOpponent=>enemy;
        internal void FirePose(bool active){
            striking=active;
            if(!active){hero.texture=heroIdle;enemy.texture=enemyIdle;}
            else if(enemyHit!=null&&enemyHit.Length>0)enemy.texture=enemyHit[0];
        }
        internal void HoldStaff()=>striking=true;
    }

    public sealed partial class BoardPrototypeController
    {
        BrimstoneRain storm;
        void BeginStorm(bool formation){
            if(!storm){
                var layer=GearPanel(layoutScreen,"Invocation",0,0,1,1,Color.clear);
                layer.gameObject.AddComponent<CanvasGroup>().blocksRaycasts=false;
                storm=layer.gameObject.AddComponent<BrimstoneRain>();
            }
            storm.gameObject.SetActive(true);
            storm.transform.SetAsLastSibling();
            if(formation&&tagLayer)tagLayer.SetAsLastSibling();
        }
        IEnumerator RainFire(bool formation)
        {
            var t=formation?tactics:null;
            var caster=formation?cast[t.Hero].Image:battleStage.FireCaster;
            bool success=formation?t.Correct:battle.FireSucceeded;
            BeginStorm(formation);
            var marks=new List<Mark>();
            if(formation){
                foreach(var pair in t.FireLoss.OrderByDescending(x=>cast[x.Key].Foot.y)){
                    var a=pair.Key;var figure=cast[a];int loss=pair.Value;
                    marks.Add(new Mark{Body=figure.Image.rectTransform,Loss=loss,Ignited=a.BurningTurns>0,Immune=t.FirePower(a,1)==0,
                        Impact=()=>{
                            SetHealth(a,a.before-loss);
                            if(loss>0)figure.Image.texture=figure.Hit[0]??figure.Idle;
                            if(figure.Ward&&a.WardTier==0)RemoveWard(figure,true);
                        }});
                }
            }else{
                battleStage.HoldStaff();
                if(battle.Frogs!=null){
                    for(int i=0;i<3;i++)if(battle.Frogs[i].Hp+battle.FireLoss[i]>0)
                        marks.Add(new Mark{Body=bodies[i],Loss=battle.FireLoss[i],Ignited=battle.FireBurn[i]>0});
                }else marks.Add(new Mark{Body=battleStage.FireOpponent.rectTransform,Loss=battle.FireLoss[0],Ignited=battle.FireBurn[0]>0,
                    Immune=battle.FirePower(1)==0,Impact=()=>battleStage.FirePose(true)});
            }
            foreach(var m in marks){
                m.Label=ShopText(layoutScreen,"",0,0,1,1,33,new Color(1,.91f,.55f));
                m.Label.gameObject.AddComponent<Outline>().effectDistance=new Vector2(2,2);
                m.Label.raycastTarget=false;
            }
            var failed=success?null:ShopText(layoutScreen,"Invocation Failed",.29f,.62f,.71f,.73f,38,RpgUi.Gold);
            if(failed)failed.gameObject.AddComponent<Outline>();
            prototypeAudio.BrimstoneSound(success);
            try{
                yield return storm.Cast(caster,EquippedCombatClip,marks,success,reduceStoryMotion,()=>MenuIsOpen);
            }finally{
                if(failed)Destroy(failed.gameObject);
                if(!formation)battleStage.FirePose(false);
                else foreach(var a in t.FireLoss.Keys){
                    if(!cast.TryGetValue(a,out var fig)||!fig.Image)continue;
                    fig.Image.texture=fig.Idle;
                    if(t.Correct&&a.before<=t.FireLoss[a]){
                        fig.Image.gameObject.SetActive(false);fig.Shade.gameObject.SetActive(false);
                        if(plates.TryGetValue(a,out var r))r.gameObject.SetActive(false);
                    }
                }
            }
        }
    }
}
