using UnityEngine;
namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        private bool enemyStunned;
        private StunnedVisual enemyStunStars;
        internal void SetStunPresentation(bool active){
            enemyStunned=active;
            if(!enemyStunStars&&enemy)enemyStunStars=StunnedVisual.Attach(enemy,()=>enemyStunned&&enemy.isActiveAndEnabled,()=>menuIsOpen?.Invoke()==true||Time.timeScale==0,()=>reducedElements);
        }
    }
}
