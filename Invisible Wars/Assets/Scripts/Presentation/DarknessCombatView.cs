using System.Collections;
using System.Linq;
using UnityEngine;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        IEnumerator PresentCreatureCall(TriviaBattle.Tactical.Unit source,string report)
        {
            var f=cast[source];var poses=DarknessCreatureArt.Frames(f.Creature,"Roar");
            var fx=RoarGraphic(theater);RpgUi.Place(fx.rectTransform,0,0,1,1);
            fx.Source=f.Foot;fx.Allies=tactics.Friends.Where(a=>a.Alive&&cast.ContainsKey(a)).Select(a=>(Vector2)cast[a].Foot).ToArray();
            fx.Reduced=reduceStoryMotion;fx.Locked=false;
            var notice=GearPanel(layoutScreen,"Creature ability",.22f,.12f,.78f,.20f,Coffee);
            ShopText(notice,report,0,0,1,1,22,RpgUi.Ivory);
            bool sounded=false;
            try{
                for(float time=0;time<1.15f;){
                    if(MenuIsOpen){yield return null;continue;}
                    if(!sounded&&time>=.22f){sounded=true;prototypeAudio.PlayCreature(f.Creature,"Roar");}
                    f.Image.texture=reduceStoryMotion?f.Idle:poses[Mathf.Min(poses.Length-1,(int)(time/1.15f*poses.Length))];
                    fx.TimeValue=1.1f+time;fx.SetVerticesDirty();time+=Time.deltaTime;yield return null;
                }
            }finally{f.Image.texture=f.Idle;if(fx)Destroy(fx.gameObject);if(notice)Destroy(notice.gameObject);}
        }
    }
}
