using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace InvisibleWars
{
    // Applies after sprite animation, before the Canvas submits the current frame.
    [DisallowMultipleComponent]
    internal sealed class AngelicSpirit : MonoBehaviour
    {
        internal enum Kind { Human, Holy, Archangel, Fallen, Demon, Possessed }
        static readonly Dictionary<Texture,Texture2D> surfaces=new();
        Material effect;
        Graphic image;
        Texture last;
        Kind kind;
        float start,phase;
        bool arriving;
        float arrivalStart;
        Kind arrivalKind;
        internal static void Arrive(Graphic target,Kind settled)
        {
            var aura=Set(target,Kind.Holy);
            aura.arriving=true;aura.arrivalStart=Time.time;aura.arrivalKind=settled;
            aura.Transition=0;
            aura.LateUpdate();
        }
        internal void FinishArrival()
        {
            if(!arriving)return;
            arriving=false;Transition=null;start=-100;
            Set(image,arrivalKind);
        }
        internal static AngelicSpirit Set(Graphic target,Kind style,bool summon=false)
        {
            var aura=target.GetComponent<AngelicSpirit>();
            if(aura&&aura.arriving){aura.arrivalKind=style;return aura;}
            if(!aura&&style==Kind.Human)return null;
            if(!aura)aura=target.gameObject.AddComponent<AngelicSpirit>();
            aura.image=target;
            if(style==Kind.Human){
                if(target.material==aura.effect)target.material=null;
                aura.enabled=false;aura.kind=style;
                return aura;
            }
            if(!aura.effect){
                aura.effect=new Material(Resources.Load<Shader>("AngelicSpirit"));
                aura.phase=Mathf.Repeat(target.GetInstanceID()*.173f,4);
            }
            var m=aura.effect;
            if(aura.kind!=style||!aura.enabled||summon&&!target.gameObject.activeSelf){
                aura.kind=style;aura.enabled=true;
                m.SetColor("_OutlineColor",style switch{
                    Kind.Archangel=>new Color(1,.91f,.61f),
                    Kind.Fallen=>new Color(.45f,.08f,.95f),
                    Kind.Demon=>new Color(.78f,.012f,.045f),
                    Kind.Possessed=>new Color(.58f,.16f,.96f),
                    _=>new Color(1,.69f,.12f)});
                m.SetFloat("_Spirit",aura.Holy?1:0);
                m.SetFloat("_Embers",aura.Holy?1:0);
                aura.start=summon?Time.time:-100;
            }
            target.material=m;
            aura.LateUpdate();
            return aura;
        }
        bool Holy=>kind==Kind.Holy||kind==Kind.Archangel;
        internal static Kind Enemy(BasicEnemy? type)=>type switch{
            BasicEnemy.PossessedScout or BasicEnemy.Hewer or BasicEnemy.PitchBearer or BasicEnemy.RopeCutter or BasicEnemy.ScaffoldWrecker=>Kind.Possessed,
            _=>Kind.Human};
        internal float Age=>Time.time-start;
        internal float? Transition;
        void LateUpdate()
        {
            if(arriving){
                float progress=Mathf.Clamp01((Time.time-arrivalStart)/1.25f);
                if(progress>=1)FinishArrival();
                else Transition=progress;
            }
            if(!image||image.material!=effect)return;
            if(last!=image.mainTexture){
                last=image.mainTexture;
                Texture2D mask=null;
                if(last&&Holy&&(last.name.StartsWith("Ghost_")||last.name.StartsWith("Rise_"))){
                    if(!surfaces.TryGetValue(last,out mask))surfaces[last]=mask=Resources.Load<Texture2D>("Elior/Mask"+last.name);
                }
                effect.SetTexture("_Surface",mask);
                effect.SetFloat("_Mapped",mask?1:0);
            }
            float time=Time.time+phase;
            float t=Mathf.Clamp01(Transition??(Age/1.55f));
            effect.SetFloat("_Clock",time);
            effect.SetFloat("_Reveal",Mathf.InverseLerp(.16f,.85f,t));
            effect.SetFloat("_Light",Mathf.Sin(Mathf.PI*t));
            if(!Holy)effect.SetFloat("_GlowIntensity",kind==Kind.Possessed?
                Mathf.Pow(Mathf.Max(0,Mathf.Sin(time*2)),8)*(.6f+.35f*Mathf.Sin(time*29)):.56f);
        }
        void OnDestroy(){if(effect)Destroy(effect);}
    }
}
