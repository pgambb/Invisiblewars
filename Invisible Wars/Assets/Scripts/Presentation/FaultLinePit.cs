using System.Collections;
using System.Linq;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        // One transparent ground decal shared by every cast. Angular rim facets,
        // shaded earth walls and radial fissures surround the opening.
        private static Texture2D faultPit;
        private static Texture2D PitArt()
        {
            if(faultPit)return faultPit;
            const int width=384,height=128;
            var pixels=new Color32[width*height];
            for(int y=0;y<height;y++)
            for(int x=0;x<width;x++)
            {
                float u=(x+.5f)*2/width-1,v=(y+.5f)*2/height-1;
                float a=Mathf.Atan2(v,u);
                float r=Mathf.Sqrt(u*u+v*v)*(1+.045f*Mathf.Sin(9*a)+.043f*Mathf.Cos(15*a));
                float slab=Mathf.Floor((a+Mathf.PI)*5.73f);
                float light=.72f+.23f*Mathf.Sin(11*slab)+.14f*v;
                Color c;
                if(r<.48f-.095f*v)c=new Color(.065f,.035f,.055f);
                else if(r<.61f)c=new Color(.33f,.16f,.085f)*light;
                else if(r<.645f)c=new Color(1,.68f,.24f)*light;
                else if(r<.76f+.05f*Mathf.Cos(slab*7))c=new Color(.62f,.39f,.21f)*light;
                else if(r<.97f&&Mathf.Abs(Mathf.Sin(9*a+1.4f*Mathf.Sin(42*r)))<1.5f*(1-r))
                    c=new Color(.18f,.09f,.04f);
                else continue;
                c.a=1;pixels[y*width+x]=c;
            }
            faultPit=new Texture2D(width,height,TextureFormat.RGBA32,false){name="Fault Line",wrapMode=TextureWrapMode.Clamp};
            faultPit.SetPixels32(pixels);faultPit.Apply(false,true);
            return faultPit;
        }

        private IEnumerator PitMotion(Figure f,bool hit,bool rising)
        {
            var p=f.Foot;
            if(!rising)
            {
                f.Pit=battleStage.TacticalArt("Fault Line",PitArt());
                f.Pit.transform.SetSiblingIndex(f.Image.transform.GetSiblingIndex());
                prototypeAudio.PlayOverhead(FearSpecial.FallingDebris);
            }
            f.Shade.gameObject.SetActive(false);
            f.Image.texture=hit&&f.Hit?.Length>0&&f.Hit[0]?f.Hit[0]:f.Idle;
            Position(f,p);
            var rect=f.Image.rectTransform;
            var lo=rect.anchorMin;var hi=rect.anchorMax;
            var facing=f.Image.uvRect;
            var rocks=Enumerable.Range(0,reduceStoryMotion?0:14).Select(i=>
                GearPanel(theater,"Earth",0,0,0,0,i%2==0?new Color(.52f,.31f,.14f):new Color(.85f,.64f,.32f))).ToArray();
            float duration=reduceStoryMotion?.36f:rising?.65f:1.12f;
            for(float t=0;t<1;)
            {
                float stage=rising?1-t:t;
                float open=Mathf.SmoothStep(0,1,stage*3)*(hit?1:Mathf.SmoothStep(0,.64f,(1-t)*3));
                float h=.046f*p.z*open,w=3*h*theater.rect.height/Mathf.Max(1,theater.rect.width);
                RpgUi.Place(f.Pit.rectTransform,p.x-w,p.y-h,p.x+w,p.y+h);
                float drop=hit?Mathf.Pow(Mathf.Clamp01((stage-.22f)/.62f),2):0;
                float top=hi.y-drop*(hi.y-p.y);
                float bottom=lo.y-drop*(hi.y-p.y);
                float cut=hit?Mathf.Max(bottom,Mathf.Lerp(lo.y,p.y,open)):bottom;
                float crop=Mathf.Clamp01((cut-bottom)/(hi.y-lo.y));
                float dodge=hit||reduceStoryMotion?0:.05f*Mathf.Sin(Mathf.PI*t);
                f.Image.gameObject.SetActive(crop<.999f);
                f.Image.uvRect=new Rect(facing.x,crop,facing.width,1-crop);
                RpgUi.Place(rect,lo.x+dodge,cut,hi.x+dodge,top);
                f.Image.color=Color.Lerp(f.Tint,Color.black,drop*.7f);
                for(int i=0;i<rocks.Length;i++)
                {
                    float k=Mathf.Clamp01(1.55f*t-.06f*(i%6));
                    float x=p.x+Mathf.Cos(i*2.4f)*(.025f+.07f*k)*p.z;
                    float y=p.y+4*k*(1-k)*(.035f+.014f*(i%5))*p.z;
                    float d=.006f*(1-k)*p.z;
                    RpgUi.Place(rocks[i],x-d,y-d,x+d,y+d);
                    rocks[i].localRotation=Quaternion.Euler(0,0,i*47+k*265);
                }
                yield return null;
                if(!MenuIsOpen)t+=Time.deltaTime/duration;
            }
            foreach(var rock in rocks)Destroy(rock.gameObject);
            bool visible=rising||!hit;
            f.Image.gameObject.SetActive(visible);f.Shade.gameObject.SetActive(visible);
            f.Image.texture=f.Idle;f.Image.color=f.Tint;f.Image.uvRect=facing;
            Position(f,p);
            if(visible){Destroy(f.Pit.gameObject);f.Pit=null;}
        }
        private IEnumerator RestorePit()
        {
            playingMoves=true;
            OnlyPlates();
            var released=cast.First(pair=>pair.Value.Pit&&!pair.Key.InPit);
            var trapped=released.Value;
            if(released.Key.Alive)yield return PitMotion(trapped,true,true);
            else {Destroy(trapped.Pit.gameObject);trapped.Pit=null;trapped.Image.gameObject.SetActive(false);trapped.Shade.gameObject.SetActive(false);}
            playingMoves=false;
            NewPhase();
        }
    }
}
