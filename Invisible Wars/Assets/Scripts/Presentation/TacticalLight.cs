using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    // One material per combatant: different frames, resources and intentions can coexist.
    internal sealed class TacticalLight : MonoBehaviour
    {
        private RawImage sprite;
        private Material lightMaterial;
        private Texture last;
        private Dictionary<Texture,Texture2D> masks;
        private bool knight,enemy,still;
        internal AngelicSpirit.Kind Identity;
        private float clock,lastRatio;
        private bool lastActive,roaring,muted;
        internal void SetTaunt(bool active,bool unavailable)
        {
            if(roaring==active&&muted==unavailable)return;
            roaring=active;muted=unavailable;ApplyLevel();
        }

        internal void Bind(RawImage image,HeroOccupation occupation,bool hostile,bool reduced)
        {
            sprite=image;
            enemy=hostile;
            still=reduced;
            knight=!enemy&&occupation==HeroOccupation.FutureWarrior;
            var shader=Resources.Load<Shader>(knight?"EliasFaith":"SpiritLight");
            if(!shader)return;
            lightMaterial=new Material(shader);
            if(enemy)
            {
                lightMaterial.SetFloat("_Evil",1);
                lightMaterial.SetColor("_Tint",new Color(.68f,.13f,1));
                return;
            }
            masks=new Dictionary<Texture,Texture2D>();
            if(!knight)lightMaterial.SetColor("_Tint",BattleStage.FaithTint(occupation));
            sprite.material=lightMaterial;
            RefreshMask();
        }

        internal void SetLevel(float ratio,bool active=true)
        {
            lastRatio=ratio;lastActive=active;ApplyLevel();
        }
        private void ApplyLevel()
        {
            if(!lightMaterial)return;
            float ratio=roaring?.9f:lastRatio;
            bool active=roaring||lastActive;
            if(enemy){lightMaterial.SetColor("_Tint",roaring?new Color(1,.08f,.16f):new Color(.68f,.13f,1));lightMaterial.SetFloat("_Desaturate",muted?.55f:0);}
            if(enemy){
                if(active||muted)sprite.material=lightMaterial;
                else {
                    if(sprite.material==lightMaterial)sprite.material=null;
                    AngelicSpirit.Set(sprite,Identity);
                }
            }
            lightMaterial.SetFloat(knight?"_Faith":"_Power",active?Mathf.Clamp01(ratio):0);
        }

        private void RefreshMask()
        {
            if(enemy||!sprite.texture||last==sprite.texture)return;
            last=sprite.texture;
            if(!masks.TryGetValue(last,out var mask))
            {
                mask=Resources.Load<Texture2D>((knight?"Elias/":"FaithZones/")+last.name);
                masks[last]=mask;
            }
            lightMaterial.SetTexture(knight?"_Zones":"_Mask",mask?mask:Texture2D.blackTexture);
        }

        private void LateUpdate()
        {
            if(!lightMaterial||sprite.material!=lightMaterial)return;
            // The idle loop and action coroutines both change the pose before LateUpdate.
            RefreshMask();
            if(!still)clock+=Time.deltaTime;
            lightMaterial.SetFloat("_Clock",clock);
        }

        private void OnDestroy()
        {
            if(lightMaterial)Destroy(lightMaterial);
        }
    }
}
