using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static Texture2D BowPose(Figure actor,bool volley,float u)
        {
            // AttackReady holds the nocked arrow. Release into the empty stave frames.
            if(u<.055f)return actor.Attack[0];
            if(volley)return actor.SkyBow[u<.12f?1:u<.21f?2:u<.32f?3:u<.63f?4:5];
            if(u<.21f)return actor.DrawBow[u<.115f?0:1];
            return actor.Attack[u<.32f?3:u<.63f?4:5];
        }

        private RectTransform[] MakeArrows(bool volley,bool powered)
        {
            var arrows=new RectTransform[volley?5:1];
            for(int i=0;i<arrows.Length;i++)
            {
                var shaft=arrows[i]=GearPanel(theater,"Bow flight",0,0,0,0,Color.clear);
                shaft.anchorMin=shaft.anchorMax=Vector2.zero;
                shaft.pivot=Vector2.one*.5f;
                shaft.sizeDelta=new Vector2(86,14);
                Color light=powered?new Color32(236,170,255,255):new Color32(255,227,156,255);
                if(powered)
                {
                    for(int j=0;j<5;j++)
                        GearPanel(shaft,"Fear trail",-.65f+j*.12f,.08f*j,1,1-.08f*j,new Color(.57f,.07f,.97f,.16f));
                }
                GearPanel(shaft,"Shaft",0,.30f,.91f,.70f,new Color32(56,28,13,255));
                GearPanel(shaft,"Light",0,.46f,.91f,.63f,light);
                foreach(int side in new[]{-1,1})
                {
                    GearPanel(shaft,"Vane",.015f,.39f,.19f,.61f,light).localRotation=Quaternion.Euler(0,0,-side*23);
                    var tip=GearPanel(shaft,"Broadhead",.84f,.4f,.98f,.6f,light);
                    tip.pivot=new Vector2(1,.5f);
                    tip.localRotation=Quaternion.Euler(0,0,side*29);
                }
                shaft.gameObject.SetActive(false);
            }
            return arrows;
        }

        private void FlyArrows(RectTransform[] arrows,Figure actor,Figure target,float u,bool volley,bool evading=false,bool hatCatch=false,LyreLight bubble=null)
        {
            var size=theater.rect.size;
            // Bow grip and chest in the same normalized formation space as Position().
            Vector2 launch=Vector2.Scale(actor.Foot,size)+new Vector2(-.064f,.117f)*size.y*actor.Foot.z;
            Vector2 aim=Vector2.Scale(target.Foot,size)+Vector2.up*((evading?.17f:.115f)*target.Foot.z*size.y);
            if(target.Image.transform.Find("Minister light shield") is RectTransform ward)
                aim=(Vector2)theater.InverseTransformPoint(ward.position)-theater.rect.min;
            for(int i=0;i<arrows.Length;i++)
            {
                Vector2 origin=launch,hit=aim;
                var shaft=arrows[i];
                float p=(u-.21f)/.21f;
                bool rising=volley && p<.43f;
                if(volley && !rising)
                {
                    hit.x+=(i-2)*size.y*.027f;
                    origin=hit+new Vector2(.085f*size.y,size.y-hit.y+60);
                    p=(p-.43f-.035f*(i%3))/.57f;
                }
                else if(rising) {hit=origin+new Vector2(-.37f,.59f)*size.y;p/=.43f;}
                if(bubble&&!rising){
                    // Intersect the upper rim for volleys and the near side for a direct shot.
                    var center=Vector2.Scale(bubble.start,size);
                    float radius=bubble.shieldRadius*size.y;
                    float dx=volley?(i-2)*size.y*.027f:radius;
                    hit=center+new Vector2(dx,Mathf.Sqrt(Mathf.Max(0,radius*radius-dx*dx)));
                    if(volley)origin=hit+new Vector2(.085f*size.y,size.y-hit.y+60);
                    // Hold the tip for a visible contact even at 12 fps.
                    if(p>=1&&p<(volley?1.72f:1.36f))p=1;
                }
                bool show=p>=0 && (bubble?p<=1:p<(evading&&!hatCatch?1.45f:1)) && (!rising || i==0);
                shaft.gameObject.SetActive(show);
                if(!show)continue;
                var direction=hit-origin;
                float arc=volley?0:.033f*size.y;
                Vector2 location=Vector2.LerpUnclamped(origin,hit,p)+Vector2.up*(4*arc*p*(1-p));
                if(bubble&&!rising)
                    location-=new Vector2(direction.x,direction.y+4*arc*(1-2*p)).normalized*
                        (shaft.sizeDelta.x*.48f*Mathf.Lerp(actor.Foot.z,target.Foot.z,p));
                shaft.anchorMin=shaft.anchorMax=new Vector2(location.x/size.x,location.y/size.y);
                shaft.anchoredPosition=Vector2.zero;
                shaft.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(direction.y+4*arc*(1-2*p),direction.x)*Mathf.Rad2Deg);
                shaft.localScale=Vector3.one*Mathf.Lerp(actor.Foot.z,target.Foot.z,p);
            }
        }
    }
}
