using System.Collections;
using UnityEngine;
using UnityEngine.UI;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        static Texture2D wardSphere;
        static Texture2D WardArt()
        {
            if(wardSphere)return wardSphere;
            const int size=256;
            wardSphere=new Texture2D(size,size,TextureFormat.RGBA32,false){name="Dark Shield",wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color32[size*size];
            for(int y=0;y<size;y++)
            for(int x=0;x<size;x++)
            {
                float u=(x-127.5f)/127.5f,v=(y-127.5f)/127.5f,r=Mathf.Sqrt(u*u+v*v);
                if(r>1)continue;
                float rim=Mathf.Exp(-Mathf.Abs(r-.918f)*82);
                float light=Mathf.Pow(Mathf.Clamp01((v-u)*.88f),7)*Mathf.Exp(-Mathf.Abs(r-.81f)*36);
                float bounce=Mathf.Clamp01((u-v)*.75f)*Mathf.Exp(-Mathf.Abs(r-.865f)*50);
                Color c=Color.Lerp(new Color(.55f,.18f,.94f),new Color(1,.88f,1),rim+light+bounce*.72f);
                c.a=Mathf.Clamp01(.075f+.4f*Mathf.Pow(r,6)+.7f*rim+light+bounce)*Mathf.Clamp01((1-r)*13);
                pixels[y*size+x]=c;
            }
            wardSphere.SetPixels32(pixels);wardSphere.Apply(false,true);
            return wardSphere;
        }

        void RemoveWard(Figure f,bool broken)
        {
            if(!f.Ward)return;
            var image=f.Ward;
            f.Ward=null;
            if(broken)prototypeAudio.PlayWard(true);
            StartCoroutine(WardBurst(image,true,broken));
        }
        IEnumerator WardBurst(RawImage image,bool fade,bool broken=false)
        {
            var glass=new RectTransform[broken&&!reduceStoryMotion?18:0];
            for(int i=0;i<glass.Length;i++)
                glass[i]=GearPanel(image.rectTransform,"Violet shard",0,0,0,0,new Color(.89f,.68f,1,.97f));
            for(float t=0;image&&t<1;)
            {
                float scale=reduceStoryMotion?1:fade?1+t*.19f:1-(1-t)*(1-t)*.72f+.07f*Mathf.Sin(t*Mathf.PI);
                image.rectTransform.localScale=Vector3.one*scale;
                image.color=new Color(1,1,1,fade?1-t:Mathf.Clamp01(t*4));
                for(int i=0;i<glass.Length;i++)
                {
                    float a=i*2.4f,r=.4f+t*(.23f+.05f*(i%5));
                    float x=.5f+r*Mathf.Cos(a),y=.5f+r*Mathf.Sin(a)-.4f*t*t,d=.009f*(1-t);
                    RpgUi.Place(glass[i],x-d,y-3*d,x+d,y+3*d);
                    glass[i].localRotation=Quaternion.Euler(0,0,i*137+260*t);
                }
                yield return null;
                if(!MenuIsOpen)t+=Time.deltaTime/(broken?.43f:.3f);
            }
            if(!image)yield break;
            if(fade)Destroy(image.gameObject);
            else {image.color=Color.white;image.rectTransform.localScale=Vector3.one;}
        }
    }
}
