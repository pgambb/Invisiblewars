using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace InvisibleWars
{
    internal sealed partial class BrimstoneRain : MonoBehaviour
    {
        internal sealed class Mark
        {
            public RectTransform Body;
            public int Loss;
            public bool Immune,Ignited;
            public Action Impact;
            public TMP_Text Label;
            internal Vector2 ground,home;
            internal bool struck;
        }
        readonly List<RawImage> pool=new();
        readonly Material[] fx=new Material[5];
        readonly Color orange=new Color(1,.28f,.025f),gold=new Color(1,.83f,.31f);
        Texture rock;
        int cursor;
        float ratio;
        void Awake(){
            var shader=Resources.Load<Shader>("BrimstoneRain");
            for(int i=0;i<fx.Length;i++){fx[i]=new Material(shader);fx[i].SetFloat("_Mode",i);}
            rock=Resources.Load<Texture2D>("Brimstone/Sulfur");
        }
        void OnDestroy(){foreach(var m in fx)if(m)Destroy(m);}
        void Sprite(int mode,Vector2 p,float width,float height,Color color,float alpha,float angle=0){
            if(alpha<=.001f||width<=0||height<=0)return;
            if(cursor==pool.Count){
                var g=new GameObject("Cinder",typeof(RectTransform),typeof(RawImage));
                g.transform.SetParent(transform,false);
                var graphic=g.GetComponent<RawImage>();graphic.raycastTarget=false;
                pool.Add(graphic);
            }
            var img=pool[cursor++];img.enabled=true;img.uvRect=new Rect(0,0,1,1);
            img.material=fx[mode];img.texture=mode==1?rock:Texture2D.whiteTexture;
            color.a=Mathf.Clamp01(alpha);img.color=color;
            float w=width*.5f*ratio,h=height*.5f;
            RpgUi.Place(img.rectTransform,p.x-w,p.y-h,p.x+w,p.y+h);
            img.rectTransform.localRotation=Quaternion.Euler(0,0,angle);
        }
        static float Rand(int i)=>Mathf.Repeat(Mathf.Sin(i*17.71f+3.17f)*4321.91f,1);
        void Stone(Vector2 goal,float dt,float size,int seed){
            float duration=.57f+Rand(seed)*.38f;
            if(dt>0||dt< -duration)return;
            float y=-dt/duration*(1.17f-goal.y);
            float slope=.21f+.36f*Rand(seed+32);
            var p=goal+new Vector2(y*ratio*slope,y);
            float h=size*4;
            var trail=new Vector2(slope*ratio,1).normalized;
            Sprite(1,p+trail*h*.375f,size,h,Color.white,1,-Mathf.Atan(slope)*Mathf.Rad2Deg);
            Sprite(4,p,size*1.4f,size*1.4f,orange,.57f);
            for(int i=0;i<3;i++){
                float f=Mathf.Repeat(Rand(i+seed)+dt*3,1);
                Sprite(4,p+trail*f*size*1.7f+Vector2.right*(i-1)*size*ratio*f,size*.19f,size*.27f,gold,1-f);
            }
        }
        void Burst(Vector2 foot,float t,float scale,int seed){
            if(t<0||t>1.1f)return;
            float fade=Mathf.Clamp01(1-t/1.1f);
            Sprite(3,foot,.34f*scale,.063f*scale,Color.white,fade);
            Sprite(2,foot,(.1f+t*.62f)*scale,(.029f+t*.14f)*scale,gold,1-t*1.9f);
            Sprite(4,foot+Vector2.up*.064f,.37f*scale,.35f*scale,gold,1-t*3.4f);
            Sprite(3,foot+new Vector2(.017f*t,.14f*t),(.08f+t*.16f)*scale,.21f*scale,Color.white,fade*.93f);
            for(int i=0;i<13;i++){
                float x=Rand(i+seed)-.5f;
                float y=t*(.36f+.54f*Rand(i+11+seed)-1.26f*t);
                var p=foot+new Vector2(x*ratio*Mathf.Min(t,.46f),Mathf.Max(0,y))*scale;
                Sprite(4,p,.021f*scale,(y>0?.023f:.056f)*scale,i%3==0?gold:orange,fade*(.65f+.35f*Mathf.Sin(t*38+i)));
            }
        }
        Vector2 At(RectTransform obj,float y){
            var panel=(RectTransform)transform;
            var local=panel.InverseTransformPoint(obj.TransformPoint(new Vector2(obj.rect.center.x,obj.rect.yMin+y*obj.rect.height)));
            return Rect.PointToNormalized(panel.rect,local);
        }
        internal IEnumerator Cast(RawImage caster,string clip,List<Mark> targets,bool success,bool reduced,Func<bool> paused)
        {
            var panel=(RectTransform)transform;
            ratio=panel.rect.height/Mathf.Max(1,panel.rect.width);
            var staff=new Texture2D[14];
            for(int i=0;i<14;i++)staff[i]=Resources.Load<Texture2D>($"Brimstone/{clip}_{i:00}");
            var pose=caster.texture;
            var hand=caster.rectTransform;
            var start=hand.anchoredPosition;
            foreach(var m in targets){
                m.ground=At(m.Body,.19f);m.home=m.Body.anchoredPosition;m.struck=false;
                if(m.Label)m.Label.gameObject.SetActive(false);
            }
            float duration=success?3.62f:.91f;
            try{
                for(float t=0;t<duration;t+=Time.deltaTime){
                    while(paused())yield return null;
                    if(!caster)yield break;
                    cursor=0;
                    foreach(var material in fx)material.SetFloat("_Age",t);
                    float cast=Mathf.SmoothStep(0,1,Mathf.Min(t/(success?.78f:.41f),(duration-t)/(success?.64f:.41f)));
                    float dim=cast*(success?1:.62f);
                    caster.texture=staff[Mathf.RoundToInt(13*cast)]??pose;
                    hand.anchoredPosition=start+Vector2.right*panel.rect.width*.026f*cast;
                    Sprite(0,new Vector2(.5f,.5f),1/ratio,1,Color.white,dim*(reduced?.46f:.86f));
                    var tip=At(hand,.44f+.39f*cast);
                    tip.x-=.041f*cast;
                    Sprite(4,At(hand,.17f),.4f,.086f,gold,.53f*cast);
                    Sprite(4,tip,.195f,.195f,gold,cast*(success?.95f:.6f+.39f*Mathf.Sin(t*38)));
                    Sprite(4,tip,.045f,.27f,Color.white,cast);
                    for(int j=0;j<48;j++){
                        float f=Mathf.Repeat(Rand(30+j)+t*(.26f+.34f*Rand(j)),1);
                        var pos=j<18?At(hand,.18f)+new Vector2(.13f*(Rand(j)-.5f),.29f*f):
                            new Vector2(Rand(j),.24f+.7f*f);
                        Sprite(4,pos,.009f,.016f,gold,cast*Mathf.Sin(Mathf.PI*f));
                    }
                    if(success&&targets.Count>0){
                        for(int j=0;j<12;j++){
                            var floor=targets[j%targets.Count].ground+new Vector2(.17f*(Rand(j)-.5f),.088f*(Rand(j+22)-.5f));
                            float dt=t-(1.04f+j*.133f);
                            Stone(floor,dt,.05f+.043f*Rand(j),j);
                            Burst(floor,dt,.54f,j);
                        }
                        for(int j=0;j<targets.Count;j++){
                            var m=targets[j];float dt=t-2.66f-j*.026f;
                            Stone(m.ground,t-1.47f-j*.145f,.133f,77+j);
                            Burst(m.ground,t-1.47f-j*.145f,.8f,77+j);
                            Stone(m.ground,dt,.195f,88+j);
                            Burst(m.ground,dt,1.15f,88+j);
                            if(dt<0)continue;
                            if(!m.struck){m.struck=true;m.Impact?.Invoke();}
                            if(m.Body&&m.Loss>0&&!reduced)
                                m.Body.anchoredPosition=m.home+Vector2.right*panel.rect.width*.016f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(dt*3));
                            if(m.Label){
                                m.Label.gameObject.SetActive(true);
                                m.Label.text=m.Immune?"Immune":"−"+m.Loss+(m.Ignited?" · Ignited":"");
                                var p=m.ground+Vector2.up*(.112f+.026f*dt);
                                RpgUi.Place(m.Label.rectTransform,p.x-.078f,p.y,p.x+.078f,p.y+.057f);
                            }
                        }
                        float shock=Mathf.Clamp01(1-Mathf.Abs(t-2.73f)*5);
                        Sprite(4,new Vector2(.72f,.55f),1.4f,1.3f,gold,shock*(reduced?.08f:.32f));
                        if(!reduced)panel.anchoredPosition=new Vector2(Mathf.Sin(t*119),Mathf.Cos(t*93))*(2+shock*6)*cast;
                    }
                    for(int i=cursor;i<pool.Count;i++)pool[i].enabled=false;
                    yield return null;
                }
            }finally{
                if(caster){caster.texture=pose;hand.anchoredPosition=start;}
                foreach(var m in targets){
                    if(m.Body)m.Body.anchoredPosition=m.home;
                    if(m.Label)Destroy(m.Label.gameObject);
                }
                if(panel){panel.anchoredPosition=Vector2.zero;panel.gameObject.SetActive(false);}
            }
        }
    }
}
