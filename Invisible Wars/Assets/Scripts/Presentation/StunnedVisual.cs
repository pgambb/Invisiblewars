using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace InvisibleWars
{
    internal sealed class StunnedVisual:MaskableGraphic
    {
        static readonly Dictionary<string,Texture2D[]> frames=new();
        internal static Texture2D Pose(Texture2D idle,bool stunned,float time,bool reduced){
            if(!stunned||!idle)return idle;
            string key=idle.name.Replace("Guard_00","").Replace("Stance_00","");
            if(!frames.TryGetValue(key,out var clip))frames[key]=clip=PrototypeArt.ReadFrames("Stunned/"+key+"Stunned",8);
            return clip[reduced?0:(int)(time*8)%8]??idle;
        }
        internal Func<bool> Active,Paused,Reduced;
        float phase,fade;
        internal static StunnedVisual Attach(RawImage actor,Func<bool> active,Func<bool> paused,Func<bool> reduced){
            var fx=new GameObject("Persistent stunned stars",typeof(RectTransform),typeof(CanvasRenderer),typeof(StunnedVisual)).GetComponent<StunnedVisual>();
            fx.rectTransform.SetParent(actor.transform,false);RpgUi.Place(fx.rectTransform,.15f,.68f,.85f,.94f);fx.raycastTarget=false;
            fx.Active=active;fx.Paused=paused;fx.Reduced=reduced;return fx;
        }
        void Update(){
            if(Paused?.Invoke()==true)return;
            bool active=Active?.Invoke()==true;
            fade=Mathf.MoveTowards(fade,active?1:0,Time.deltaTime*5);
            if(Reduced?.Invoke()!=true)phase+=Time.deltaTime;
            SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper vh){
            vh.Clear();if(fade<=0)return;var r=rectTransform.rect;
            for(int i=0;i<5;i++){
                float a=phase*Mathf.PI*2/1.2f+i*Mathf.PI*2/5;
                var center=r.center+new Vector2(Mathf.Cos(a)*r.width*.36f,Mathf.Sin(a)*r.height*.15f);
                float radius=r.height*(.12f+.025f*(i%3))*fade;
                for(int layer=0;layer<2;layer++){
                    int start=vh.currentVertCount;var color=layer==0?new Color(1,.65f,.08f,.16f*fade):new Color(1,.87f,.25f,fade);
                    vh.AddVert(center,color,Vector2.zero);
                    for(int k=0;k<=10;k++){
                        float angle=Mathf.PI/2+k*Mathf.PI/5;float length=radius*(k%2==0?1:.43f)*(layer==0?1.7f:1);
                        vh.AddVert(center+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*length,color,Vector2.zero);
                    }
                    for(int k=0;k<10;k++)vh.AddTriangle(start,start+k+1,start+k+2);
                }
            }
        }
    }
}
