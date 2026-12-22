using System.Collections.Generic;
using UnityEngine;
namespace InvisibleWars
{
    // Presentation-only selection and sampled articulated poses. Never draws combat RNG.
    internal static class ArchaeologistEvasion
    {
        internal enum Clip { Sidestep, Roll, NearMiss, SaveHat, Graze, Failed, PinnedHat }
        static readonly Dictionary<string,Texture2D[]> cache=new();
        internal static float Duration(Clip clip)=>clip switch {Clip.Roll=>1.95f,Clip.NearMiss or Clip.Graze=>1f,Clip.PinnedHat=>1.9f,Clip.SaveHat=>1.8f,_=>.8f};
        internal static Texture2D Frame(string equipment,Clip clip,float phase,bool reduced,Texture2D fallback)
        {
            if(reduced)return fallback;
            equipment=string.IsNullOrEmpty(equipment)?"FieldWhip":equipment.Replace("Guard_00","");
            string key=equipment+clip;
            if(!cache.TryGetValue(key,out var frames))cache[key]=frames=PrototypeArt.ReadFrames("ArchaeologistDodge/"+key,Mathf.RoundToInt(Duration(clip)*20)+1);
            return frames[Mathf.Clamp(Mathf.RoundToInt(Mathf.Clamp01(phase)*(frames.Length-1)),0,frames.Length-1)]??fallback;
        }
        static Texture2D[] warriorLook;
        internal static Texture2D LookBack(float phase,Texture2D fallback){
            warriorLook??=PrototypeArt.ReadFrames("ArchaeologistDodge/WarriorRollLook",16);
            return warriorLook[Mathf.Clamp(Mathf.RoundToInt(phase*15),0,15)]??fallback;
        }
        internal static Clip Choose(bool correct,bool damaged,bool ranged,bool heavy,bool exceptional)=>
            !correct?Clip.Failed:damaged?Clip.Graze:exceptional?(ranged?Clip.PinnedHat:Clip.SaveHat):ranged?Clip.NearMiss:heavy?Clip.Roll:Clip.Sidestep;
    }
}
