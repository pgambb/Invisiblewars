#if UNITY_EDITOR
using System;
using System.Collections;
using UnityEngine;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private IEnumerator SpearCheck()
        {
            TriviaBattle.SpearQA();
            foreach(bool success in new[]{true,false}){
                reviewHero=HeroOccupation.Archaeologist;testSeed=40;ReviewFormation(4);
                var t=tactics;t.Defense=false;t.NeedQuestion=true;t.Faith=t.MaxFaith;
                foreach(var x in t.Foes){x.HP=x.Max=30;x.Guard=7;x.Soak=3;x.WardTier=3;x.WardRounds=3;x.Done=true;x.Plan=T.Move.Hold;}
                t.PrepareBook();battle=t.Book;
                if(!battle.TryUseTreasure(Treasure.PiercingSpear,run))throw new Exception("Spear fixture activation failed");
                battleStage.SetField(chapter,!success);NewPhase();
                reduceStoryMotion=!success;
                StartCoroutine(SummonSpear());int frames=0;
                while(playingMoves)yield return ++frames==48?"spear-lightning":null;
                var pause=spearCinematic.Paused;var spear=spearCinematic.transform.Find("Roman spear");
                var held=spear.localPosition;spearCinematic.Paused=()=>true;
                for(int i=0;i<10;i++){yield return null;if(spear.localPosition!=held)throw new Exception("Spear moved while paused");}
                spearCinematic.Paused=pause;
                for(int i=0;i<35;i++)yield return i==20?"spear-charged":null;
                tactic=S.Attack;t.Resolve(S.Attack,2,success);StartCoroutine(PlayTactics());frames=0;
                while(playingMoves)yield return ++frames==12?"spear-"+(success?"impact":"wrong"):null;
                for(int i=0;i<15;i++)yield return i==10?"spear-restored":null;
                if(spearCinematic)throw new Exception("Spear cinematic leaked after resolution");
            }
            reduceStoryMotion=false;
            saveId=null;constructFighting=false;occupation=HeroOccupation.Archaeologist;
            if(tactics!=null){ClearTacticalUI();cast.Clear();tactics=null;}
            occupationBackdrop?.SetActive(false);run.SimulationLevel=6;
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;groveSummoned=false;
            StartBattle(null);if(enemyIntroPanel.activeSelf)BeginBattle();
            if(!battle.Tabletop)battle.StartTabletop(true,run,true);
            for(int n=0;n<4&&battle.EnemyAction;n++)NextBossHud();
            ShowBattleTurn();
            if(!battle.TryUseTreasure(Treasure.PiercingSpear,run))throw new Exception("Chapter Spear activation");
            StartCoroutine(SummonSpear());while(playingMoves)yield return null;
            for(int i=0;i<20;i++)yield return i==10?"spear-boss-charge":null;
            typeof(TriviaBattle).GetProperty("EnemyHealth").SetValue(battle,1);
            int previous=battle.EnemyHealth;
            battle.TryCommitFaith(0);battle.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
            bool finished=false;
            IEnumerator Chapter(){yield return ChapterSpearResult(previous);finished=true;}
            StartCoroutine(Chapter());int frame=0;
            while(!finished)yield return ++frame==12?"spear-boss-impact":null;
            for(int i=0;i<15;i++)yield return i==10?"spear-boss-restored":null;
            Debug.Log("PASS Spear graphics: day/night, persistent charge, four enemies, guarded target, wrong answer, pause, reduced effects, chapter victory and restoration");
        }
    }
}
#endif
