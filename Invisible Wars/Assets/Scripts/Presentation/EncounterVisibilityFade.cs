using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace InvisibleWars
{
    // Visual fade only; all interaction eligibility comes from BoardRun.CanDetect.
    public sealed class EncounterVisibilityFade : MonoBehaviour
    {
        readonly Dictionary<Renderer,float> opacity=new();
        MaterialPropertyBlock block;
        public float Alpha { get; private set; }
        public void Show(bool visible,float dt,bool instant=false)
        {
            block??=new MaterialPropertyBlock();
            Alpha=instant?(visible?1:0):Mathf.MoveTowards(Alpha,visible?1:0,Mathf.Max(0,dt)/EdenVisibilityPolicy.FadeSeconds);
            foreach(var renderer in GetComponentsInChildren<Renderer>(true))
            {
                var text=renderer.GetComponent<TMP_Text>();var sprite=renderer as SpriteRenderer;
                if(!opacity.TryGetValue(renderer,out float original))
                {original=sprite?sprite.color.a:text?text.color.a:1;opacity.Add(renderer,original);}
                renderer.forceRenderingOff=Alpha<=0;
                if(sprite){var color=sprite.color;color.a=original*Alpha;sprite.color=color;}
                else if(text){var color=text.color;color.a=original*Alpha;text.color=color;}
                else if(renderer.sharedMaterial&&renderer.sharedMaterial.HasProperty("_Color"))
                {renderer.GetPropertyBlock(block);var color=renderer.sharedMaterial.color;color.a*=Alpha;block.SetColor("_Color",color);renderer.SetPropertyBlock(block);}
            }
            foreach(var collider in GetComponentsInChildren<Collider>(true))collider.enabled=visible;
            foreach(var collider in GetComponentsInChildren<Collider2D>(true))collider.enabled=visible;
        }
    }
}
