using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        private Texture2D[] rebukePoses;
        private RawImage rebukeHand;
        private Material rebukeMaterial;
        private float fragmentTime = -1;

        internal IEnumerator CastRebuke(bool held, bool reduced, RawImage caster=null, RawImage victim=null)
        {
            if (rebukeHand == null)
            {
                var shader = Resources.Load<Shader>("PrototypeArt/SpectralHand");
                if (shader == null) yield break;
                rebukeHand = new GameObject("Spectral hand",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
                rebukeHand.transform.SetParent(enemy.rectTransform,false);
                RpgUi.Place(rebukeHand.rectTransform,.11f,.14f,.90f,.80f);
                rebukeHand.raycastTarget = false;
                rebukeMaterial = new Material(shader);
                rebukeHand.material = rebukeMaterial;
            }
            var actor=caster?caster:hero;
            var original=actor.texture;
            rebukeHand.transform.SetParent((victim?victim:enemy).transform,false);
            RpgUi.Place(rebukeHand.rectTransform,.11f,.14f,.90f,.80f);
            fragmentTime = -1;
            striking = true;
            rebukeHand.gameObject.SetActive(true);
            SetHand(0,0,0);
            sound.PlayTechnique(CombatTechnique.ScripturalRebuke,casting:true);
            try
            {
                float duration = reduced ? .30f : .73f;
                for (float t=0;t<duration;)
                {
                    float progress=Mathf.Clamp01(t/duration);
                    if (rebukePoses?.Length > 0)
                        actor.texture=rebukePoses[Mathf.Min(2,Mathf.FloorToInt(progress*4))] ?? heroIdle;
                    SetHand(reduced ? 1 : Mathf.SmoothStep(0,1,progress),0,Mathf.Clamp01(progress*4));
                    yield return null;
                    if (menuIsOpen?.Invoke()!=true) t+=EffectStep;
                }
                SetHand(1,0,1);
                if (!held)
                {
                    BreakRebuke(reduced);
                    while (fragmentTime >= 0) yield return null;
                }
                if(victim&&held)yield return ReleaseRebuke(reduced);
            }
            finally {
                if(actor)actor.texture=caster?original:heroIdle;
                if(victim&&rebukeHand){
                    ClearRebuke();
                    rebukeHand.transform.SetParent(enemy.rectTransform,false);
                }
                striking=false;
            }
        }

        private void SetHand(float grip,float fracture,float opacity)
        {
            rebukeMaterial.SetFloat("_Grip",grip);
            rebukeMaterial.SetFloat("_Break",fracture);
            rebukeHand.color=new Color(1,1,1,opacity);
        }

        private static float EffectStep=>Time.captureDeltaTime>0?Time.captureDeltaTime:Time.unscaledDeltaTime;
        private bool steadyFragments;
        internal void BreakRebuke(bool reduced)
        {
            if (rebukeHand == null || !rebukeHand.gameObject.activeSelf || fragmentTime>=0) return;
            steadyFragments=reduced;
            fragmentTime=0;
            sound.PlayRebukeGlass();
        }

        private void UpdateRebukeFragments()
        {
            if (fragmentTime<0 || menuIsOpen?.Invoke()==true) return;
            fragmentTime+=EffectStep;
            float t=Mathf.Clamp01(fragmentTime/.48f);
            SetHand(1,steadyFragments ? .04f : t,1-t);
            if (t>=1) ClearRebuke();
        }

        internal IEnumerator ReleaseRebuke(bool reduced)
        {
            if (rebukeHand == null || !rebukeHand.gameObject.activeSelf) yield break;
            for (float t=0;t<.30f;)
            {
                float fade=1-t/.30f;
                SetHand(reduced ? 1 : fade,0,fade);
                yield return null;
                if(menuIsOpen?.Invoke()!=true) t+=EffectStep;
            }
            ClearRebuke();
        }

        private void ClearRebuke()
        {
            fragmentTime=-1;
            if (rebukeHand!=null) rebukeHand.gameObject.SetActive(false);
        }
    }
}