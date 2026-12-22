using UnityEngine;
namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        private AngelicSpirit.Kind enemyIdentity;
        private Material blessing,corruption;
        private Texture lastBlessed;
        internal void CastLighting(TriviaBattle fight)
        {
            if(!depthField)return;
            if(fight==null) { ClearEnemyLight(); return; }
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
                blessing.SetColor("_Tint",FaithTint(heroOccupation));
                blessing.SetFloat("_Power",(float)fight.Faith/Mathf.Max(1,fight.MaxFaith));
            }
            // Stored Fear controls intensity only while an actual move is being telegraphed.
            bool armed=fight.Tabletop
                ? fight.EnemyAction && !fight.CounterCommitted && fight.TableMove!=FearSpecial.None
                : fight.ArmedSpecial!=FearSpecial.None;
            bool charging=fight.Gathering || armed && enemyAura.gameObject.activeSelf;
            if(!charging || fight.IsFinished || fight.EnemyHealth<=0 || rescuingVillager ||
                fight.Frogs!=null || fight.IsAngelTrial || fight.GroveSpirit)
            {
                ClearEnemyLight();
                return;
            }
            enemy.material=corruption;
            corruption.SetFloat("_Power",fight.FearIntensity);
        }
        internal static Color FaithTint(HeroOccupation occupation)=>occupation switch {
            HeroOccupation.BibleScholar=>new Color(.67f,.87f,1),
            HeroOccupation.Minister=>new Color(1,.91f,.61f),
            HeroOccupation.Archaeologist=>new Color(1,.63f,.23f),
            _=>new Color(1,.76f,.28f)};

        private void ClearEnemyLight()
        {
            if(corruption && enemy.material==corruption) enemy.material=null;
            if(!rescuingVillager&&enemy&&enemy.gameObject.activeInHierarchy&&enemyIdentity!=AngelicSpirit.Kind.Human)
                AngelicSpirit.Set(enemy,enemyIdentity);
            if(enemyAura.gameObject.activeSelf) enemyAura.gameObject.SetActive(false);
            foreach(var orb in fearOrbs)
                if(orb.gameObject.activeSelf) orb.gameObject.SetActive(false);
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
