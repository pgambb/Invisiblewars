using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        IEnumerator RollCompanionDie(RawImage actor,TriviaBattle.AllyRoll roll)
        {
            if(!actor||roll==null)yield break;
            var box=actor.rectTransform;
            var point=layoutScreen.InverseTransformPoint(box.TransformPoint(box.rect.center));
            var pos=Rect.PointToNormalized(layoutScreen.rect,point);
            float x=Mathf.Clamp(pos.x,.126f,.874f), y=Mathf.Clamp(pos.y+.165f,.2f,.81f);
            var tray=GearPanel(layoutScreen,"Ally d4",x-.125f,y,x+.125f,y+.125f,Leather);
            var group=tray.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts=false;
            var die=new GameObject("d4",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            var rect=die.rectTransform;
            rect.SetParent(tray,false);
            rect.anchorMin=rect.anchorMax=new Vector2(.16f,.5f);
            rect.sizeDelta=Vector2.one*Mathf.Min(.29f*tray.rect.width,.91f*tray.rect.height);
            die.texture=tetrahedronFace??=CreateDieFace(true);
            var face=ShopText(rect,"",.16f,.12f,.84f,.68f,32,RpgUi.Ivory);
            face.fontStyle=FontStyles.Bold;
            face.outlineWidth=.25f;
            var result=ShopText(tray,"Rolling d4…",.32f,.04f,.98f,.96f,21,RpgUi.Ivory);
            try
            {
                if(!reduceStoryMotion){
                    prototypeAudio.PlayDiceRoll();
                    for(float time=0;time<.48f;time+=Time.unscaledDeltaTime){
                        float u=1-time/.48f;
                        rect.localRotation=Quaternion.Euler(0,0,360*u*u);
                        rect.localScale=new Vector3(1-.5f*Mathf.Abs(Mathf.Sin(3*Mathf.PI*u)),1,1);
                        face.text=(1+(int)(time*19)%4).ToString();
                        yield return null;
                    }
                }
                rect.localScale=Vector3.one;rect.localRotation=Quaternion.identity;
                face.text=roll.Face.ToString();
                prototypeAudio.PlayDiceSettle();
                string pressure=roll.Pressure>0?$" + {roll.Pressure} Outnumbered":"";
                if(roll.OrderBonus>0)pressure+=" + 1 order";
                string trained=roll.Training>0?$" + {roll.Training} training":"";
                result.text=$"{roll.Face} + {roll.TierBonus}{trained}{pressure} = {roll.Total}\n<b>{roll.Result}</b>"+
                    (roll.Face==1?" · Natural 1":$" · Need {roll.HitAt} / {roll.CriticalAt}");
                result.ForceMeshUpdate();
                tray.name="Resolved ally d4";
                if(roll.Critical){
                    prototypeAudio.PlayDiceBounce(1);
                    die.color=new Color(1,.9f,.46f);
                }
                yield return new WaitForSecondsRealtime(.84f);
            }
            finally{if(tray)Destroy(tray.gameObject);}
        }
    }
}
