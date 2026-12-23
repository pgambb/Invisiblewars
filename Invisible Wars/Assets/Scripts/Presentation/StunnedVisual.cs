using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace InvisibleWars
{
    internal sealed class StunnedVisual:MaskableGraphic
    {
        static readonly Dictionary<string,Texture2D[]> frames=new();
        internal static string Key(Texture2D idle){
            if(!idle)return "";
            string name=idle.name;
            foreach(string suffix in new[]{"Guard_00","Stance_00","Swing_00","Attack_00","Idle_00"})
                if(name.EndsWith(suffix))return name.Substring(0,name.Length-suffix.Length);
            return name;
        }
        static Texture2D[] Clip(string identity,string action){
            if(identity is "RoaringLion" or "UncleanSpirit")return DarknessCreatureArt.Frames(identity,action=="Stunned"?"Stun":"Idle");
            string key=identity+action;
            if(!frames.TryGetValue(key,out var clip))frames[key]=clip=PrototypeArt.ReadFrames("Stunned/"+key,8);
            return clip;
        }
        internal static Texture2D Pose(Texture2D idle,bool stunned,float time,bool reduced,string identity=null){
            if(!stunned||!idle)return idle;
            var clip=Clip(identity??Key(idle),"Stunned");
            return clip[reduced?0:Mathf.FloorToInt(Mathf.Max(0,time)*(identity is "RoaringLion" or "UncleanSpirit"?20:8))%clip.Length]??idle;
        }
        RawImage actor;Texture lastPose;string previousIdentity;
        bool wasStunned;float recovery=-1,poseClock;
        internal string Identity;
        internal bool Recovering=>recovery>=0;
        internal void ResetPose(){wasStunned=false;recovery=-1;poseClock=0;lastPose=null;}
        internal void SuspendPose(){recovery=-1;wasStunned=Active?.Invoke()==true;}
        internal bool TickPose(Texture2D idle,bool alive,float delta,bool reduced){
            if(!actor||!alive||!actor.isActiveAndEnabled){ResetPose();return false;}
            string identity=Identity??Key(idle);
            if(identity!=previousIdentity){ResetPose();previousIdentity=identity;}
            if(Paused?.Invoke()==true)return wasStunned||Recovering;
            if(Active?.Invoke()==true){
                wasStunned=true;recovery=-1;poseClock+=Mathf.Max(0,delta);
                actor.texture=lastPose=Pose(idle,true,poseClock,reduced,identity);return true;
            }
            if(wasStunned){wasStunned=false;recovery=reduced?-1:0;}
            if(reduced||recovery>=2f/3f){
                if(lastPose&&actor.texture==lastPose)actor.texture=idle;
                recovery=-1;lastPose=null;return false;
            }
            if(recovery<0){if(lastPose&&actor.texture==lastPose)actor.texture=idle;lastPose=null;return false;}
            var clip=Clip(identity,"Recover");
            if(!clip[0]){actor.texture=idle;recovery=-1;lastPose=null;return false;}
            actor.texture=lastPose=clip[Mathf.Min(7,(int)(recovery*12))]??idle;
            recovery+=Mathf.Max(0,delta);return true;
        }
        internal Func<bool> Active,Paused,Reduced;
        float phase,fade;
        internal static StunnedVisual Attach(RawImage actor,Func<bool> active,Func<bool> paused,Func<bool> reduced){
            var fx=new GameObject("Persistent stunned stars",typeof(RectTransform),typeof(CanvasRenderer),typeof(StunnedVisual)).GetComponent<StunnedVisual>();
            fx.rectTransform.SetParent(actor.transform,false);RpgUi.Place(fx.rectTransform,.15f,.68f,.85f,.94f);fx.raycastTarget=false;
            fx.actor=actor;fx.Active=active;fx.Paused=paused;fx.Reduced=reduced;return fx;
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
