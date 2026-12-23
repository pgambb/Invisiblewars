using UnityEngine;
using UnityEngine.UI;
namespace InvisibleWars
{
    // Owns only the actor texture. Formation, shadow, facing and combat events stay untouched.
    internal sealed class SpearHeroGesture
    {
        internal const int SummonFrames=18,ReleaseFrames=10;
        readonly RawImage actor;readonly Texture idle;readonly bool reduced;
        readonly Texture2D[] summon,release;
        internal SpearHeroGesture(RawImage actor,string prefix,bool reduced){
            this.actor=actor;this.reduced=reduced;
            idle=PrototypeArt.ReadTexture(prefix+"Guard_00")??actor.texture;
            summon=Clip(prefix,"Summon",SummonFrames);release=Clip(prefix,"Release",ReleaseFrames);
        }
        internal static Texture2D[] Clip(string prefix,string action,int count)=>
            PrototypeArt.ReadFrames("SpearGestures/"+prefix+action,count);
        internal void Apply(bool launching,float progress){
            if(!actor)return;
            if(reduced){actor.texture=idle;return;}
            if(progress<=0||progress>=1){Restore();return;}
            var clip=launching?release:summon;
            actor.texture=clip[Mathf.Min(clip.Length-1,Mathf.RoundToInt(progress*(clip.Length-1)))]??idle;
        }
        internal void Restore(){
            if(!actor)return;
            // A hit, defeat, scene change or another action may already own the image.
            foreach(var frame in summon)if(frame&&actor.texture==frame){actor.texture=idle;return;}
            foreach(var frame in release)if(frame&&actor.texture==frame){actor.texture=idle;return;}
        }
    }
}
