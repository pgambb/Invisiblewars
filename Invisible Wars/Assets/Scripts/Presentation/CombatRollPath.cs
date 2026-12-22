using UnityEngine;
namespace InvisibleWars
{
    // Screen-normalized ground coordinates. Height is depth, never airborne sprite lift.
    internal readonly struct CombatRollPath
    {
        internal readonly Vector3 Home, Landing;
        #if UNITY_EDITOR
        internal static float CaptureAspect;
#endif
        internal static float ScreenAspect(RectTransform field){
#if UNITY_EDITOR
            if(CaptureAspect>0)return CaptureAspect;
#endif
            return field.rect.width*Mathf.Abs(field.lossyScale.x)/(field.rect.height*Mathf.Abs(field.lossyScale.y));
        }
        internal CombatRollPath(Vector3 home,Vector3 attacker,float aspect)
        {
            Home=home;
            float distance=Mathf.Max(.23f*home.z*1.6f/aspect,attacker.x-home.x+.105f*Mathf.Max(1,attacker.z));
            float slope=aspect*Mathf.Tan(35*Mathf.Deg2Rad);
            distance=Mathf.Min(distance,.88f-home.x,(.66f-home.y)/slope);
            Landing=home+new Vector3(distance,distance*slope,0);
            Landing.z=home.z*.86f;
        }
        internal Vector3 At(float seconds)
        {
            if(seconds<=.15f)return Home;
            if(seconds<.85f)return Vector3.Lerp(Home,Landing,Mathf.SmoothStep(0,1,(seconds-.15f)/.7f));
            if(seconds<=1.2f)return Landing;
            if(seconds>=1.95f)return Home;
            float t=Mathf.Clamp01((seconds-1.2f)/.75f);
            // A curved return lane separates the running hero from the recovering weapon.
            var p=Vector3.Lerp(Landing,Home,Mathf.SmoothStep(0,1,t));
            p.y+=.025f*Mathf.Sin(Mathf.PI*t);
            return p;
        }
    }
}
