using UnityEngine;
namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        private Material blessing,corruption;
        private Texture lastBlessed;
        internal void CastLighting(TriviaBattle fight)
        {
            if(!depthField || fight==null)return;
            if(!corruption)
            {
                var effect=Resources.Load<Shader>("SpiritLight");
                if(!effect)return;
                blessing=new Material(effect);
                corruption=new Material(effect);
                corruption.SetFloat("_Evil",1);
                corruption.SetColor("_Tint",new Color(.68f,.13f,1));
            }
            if(heroOccupation!=HeroOccupation.FutureWarrior)
            {
                hero.material=blessing;
                blessing.SetColor("_Tint",heroOccupation switch {
                    HeroOccupation.BibleScholar=>new Color(.67f,.87f,1),
                    HeroOccupation.Minister=>new Color(1,.91f,.61f),
                    HeroOccupation.Archaeologist=>new Color(1,.63f,.23f),
                    _=>new Color(1,.76f,.28f)});
                blessing.SetFloat("_Power",(float)fight.Faith/Mathf.Max(1,fight.MaxFaith));
            }
            if(fight.Frogs==null && !fight.IsAngelTrial && !fight.GroveSpirit)
            {
                enemy.material=corruption;
                corruption.SetFloat("_Power",fight.FearIntensity);
            }
        }
        private void PulseEquipment()
        {
            if(!blessing)return;
            if(hero.material==blessing && hero.texture && hero.texture!=lastBlessed)
            {
                lastBlessed=hero.texture;
                var mask=Resources.Load<Texture2D>("FaithZones/"+hero.texture.name);
                blessing.SetTexture("_Mask",mask?mask:Texture2D.blackTexture);
            }
            corruption.SetFloat("_Clock",breeze);
            blessing.SetFloat("_Clock",breeze);
        }
    }
}
