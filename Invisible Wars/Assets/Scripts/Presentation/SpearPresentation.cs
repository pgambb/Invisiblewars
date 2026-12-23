using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using T=InvisibleWars.TriviaBattle.Tactical;
namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        internal RectTransform CinematicField=>(RectTransform)cards.transform;
        internal RawImage CinematicHero=>hero;
        internal RawImage CinematicEnemy=>enemy;
        internal void SpearActing(bool active){striking=active;if(!active){hero.texture=heroIdle;enemy.texture=enemyIdle;}}
        internal void SpearReaction(float p){enemy.texture=p>0&&p<1?enemyHit[Mathf.Min(2,(int)(p*3))]??enemyIdle:enemyIdle;}
        internal IEnumerator SpearDefeat(){striking=true;try{yield return PresentEnemyDefeat();}finally{striking=false;}}
    }
    public sealed partial class BoardPrototypeController
    {
        private SpearCinematic spearCinematic;
        private void SpearCaption(){
            var panel=GearPanel(layoutScreen,"Spear impact caption",.40f,.75f,.88f,.81f,Color.clear);
            ShopText(panel,"ALL DEFENSES PIERCED",0,0,1,1,23,RpgUi.Gold);Destroy(panel.gameObject,1.2f);
        }
        private IEnumerator SummonSpear()
        {
            var encounter=battle;var formation=tactics;
            if(spearCinematic)Destroy(spearCinematic.gameObject);
            var hero=formation!=null?cast[formation.Hero].Image:battleStage.CinematicHero;
            spearCinematic=SpearCinematic.Create(battleStage.CinematicField,hero,prototypeAudio,
                ()=>MenuIsOpen,()=>battle==encounter&&tactics==formation&&onBattleStage,reduceStoryMotion,EquippedCombatClip);
            spearCinematic.Finished=()=>(formation!=null?formation.Finished:encounter.IsFinished)&&!encounter.SpearResolved;
            playingMoves=true;playbackInputShield.SetActive(true);
            if(formation==null)battleStage.SpearActing(true);
            try{yield return spearCinematic.Summon();}
            finally{if(formation==null)battleStage.SpearActing(false);playingMoves=false;playbackInputShield.SetActive(false);}
            if(formation!=null)NewPhase();else ShowBattleTurn();
        }
        private IEnumerator ChapterSpearResult(int previousHp)
        {
            questionPanel.SetActive(false);
            bool success=battle.SpearSucceeded;
            battleStage.SpearActing(true);
            try{yield return spearCinematic.Release(battleStage.CinematicEnemy,success,()=>{
                UpdateBattleVitals();ShowDamageCue(previousHp-ChapterEnemyHP,enemy:true);
                if(success)SpearCaption();
            },battleStage.SpearReaction);}
            finally{battleStage.SpearActing(false);}
            if(battle.EnemyHealth<=0)yield return battleStage.SpearDefeat();
        }
        private IEnumerator TacticalSpearResult(HashSet<int> handled)
        {
            var t=tactics;var target=cast[t.Focus].Image;
            var hits=Enumerable.Range(0,t.Events.Count).Where(i=>t.Events[i].from==t.Hero&&t.Events[i].to.Id>=4&&
                t.Events[i].cue is T.Cue.Attack or T.Cue.Swing or T.Cue.Cast or T.Cue.Coil).ToArray();
            foreach(int i in hits)handled.Add(i);
            yield return spearCinematic.Release(target,t.Book.SpearSucceeded,()=>{
                foreach(int i in hits){var e=t.Events[i];SetHealth(e.to,e.hp);SetFear(e.to,e.to.Fear);}
                SetFaith(t.Faith);
                if(t.Book.SpearSucceeded)SpearCaption();
            },p=>{
                foreach(var unit in hits.Select(i=>t.Events[i].to).Distinct()){
                    var f=cast[unit];f.Image.texture=!reduceStoryMotion&&p>0&&p<1?f.Hit[Mathf.Min(f.Hit.Length-1,(int)(p*f.Hit.Length))]??f.Idle:f.Idle;
                    Position(f,f.Foot+Vector3.right*(reduceStoryMotion?0:.035f*Mathf.Sin(p*Mathf.PI)));
                }
            });
            foreach(var unit in hits.Select(i=>t.Events[i].to).Distinct()){
                var actor=cast[unit];
                if(unit.Alive)continue;
                foreach(var pose in actor.Fall){actor.Image.texture=pose??actor.Idle;yield return new WaitForSeconds(.065f);}
                actor.Image.gameObject.SetActive(false);actor.Shade.gameObject.SetActive(false);
                if(plates.TryGetValue(unit,out var plate))plate.gameObject.SetActive(false);
            }
        }
    }
}
