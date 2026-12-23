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
        private static void ValidateSpearGestureAssets(){
            int variants=0,frames=0;
            foreach(var hero in new[]{HeroOccupation.Archaeologist,HeroOccupation.BibleScholar,HeroOccupation.Minister,HeroOccupation.ProdigalSon,HeroOccupation.FutureWarrior})
            for(int weapon=0;weapon<2;weapon++)for(int armor=0;armor<2;armor++)
            for(int extra=0;extra<(hero is HeroOccupation.BibleScholar or HeroOccupation.FutureWarrior?2:1);extra++){
                var gear=new EquipmentLoadout{roundShield=extra==1};
                string prefix=gear.Clip(weapon,armor,hero,extra==1);
                foreach(bool launch in new[]{false,true}){
                    var clip=SpearHeroGesture.Clip(prefix,launch?"Release":"Summon",launch?SpearHeroGesture.ReleaseFrames:SpearHeroGesture.SummonFrames);
                    foreach(var pose in clip){
                        if(!pose)throw new Exception("Missing Spear gesture "+prefix);
                        string masks=hero==HeroOccupation.FutureWarrior?"Elias/":"FaithZones/";
                        if(!Resources.Load<Texture2D>(masks+pose.name))throw new Exception("Missing Spear gesture equipment mask "+pose.name);
                        frames++;
                    }
                }
                variants++;
            }
            Debug.Log($"PASS Spear gesture assets: {variants} loadouts, {frames} frames and matching equipment masks");
        }
        private IEnumerator SpearCheck()
        {
            TriviaBattle.SpearQA();
            int gestureReviewIndex=0;
            ValidateSpearGestureAssets();
            foreach(var heroKind in new[]{HeroOccupation.Archaeologist,HeroOccupation.BibleScholar,HeroOccupation.Minister,HeroOccupation.ProdigalSon,HeroOccupation.FutureWarrior,HeroOccupation.Archaeologist}){
                bool success=heroKind!=HeroOccupation.Archaeologist||gestureReviewIndex++==0;
                reviewHero=heroKind;testSeed=40;ReviewFormation(4);
                var t=tactics;t.Defense=false;t.NeedQuestion=true;t.Faith=t.MaxFaith;
                foreach(var x in t.Foes){x.HP=x.Max=30;x.Guard=7;x.Soak=3;x.WardTier=3;x.WardRounds=3;x.Done=true;x.Plan=T.Move.Hold;}
                t.PrepareBook();battle=t.Book;
                if(!battle.TryUseTreasure(Treasure.PiercingSpear,run))throw new Exception("Spear fixture activation failed");
                battleStage.SetField(chapter,!success||heroKind is HeroOccupation.BibleScholar or HeroOccupation.FutureWarrior);NewPhase();
                reduceStoryMotion=!success;
                StartCoroutine(SummonSpear());int frames=0;
                var actor=cast[t.Hero].Image;var home=actor.rectTransform.anchoredPosition;bool sawGesture=false;
                while(playingMoves){
                    frames++;
                    if(actor.texture&&actor.texture.name.StartsWith(EquippedCombatClip+"Summon"))sawGesture=true;
                    if(frames==20){
                        var normalPause=spearCinematic.Paused;spearCinematic.Paused=()=>true;
                        var frozen=actor.texture;
                        for(int hold=0;hold<8;hold++){yield return null;if(actor.texture!=frozen)throw new Exception("Summon pose changed during pause");}
                        spearCinematic.Paused=normalPause;
                    }
                    if(actor.rectTransform.anchoredPosition!=home)throw new Exception("Summon changed formation position");
                    yield return frames==24?"spear-summon-"+heroKind:frames==48?"spear-lightning":null;
                }
                if(success&&!sawGesture)throw new Exception("Missing authored summon for "+heroKind);
                if(!success&&sawGesture)throw new Exception("Reduced motion played summon frames");
                var pause=spearCinematic.Paused;var spear=spearCinematic.transform.Find("Roman spear");
                var held=spear.localPosition;spearCinematic.Paused=()=>true;
                for(int i=0;i<10;i++){yield return null;if(spear.localPosition!=held)throw new Exception("Spear moved while paused");}
                spearCinematic.Paused=pause;
                for(int i=0;i<35;i++)yield return i==20?"spear-charged":null;
                tactic=S.Attack;t.Resolve(S.Attack,2,success);StartCoroutine(PlayTactics());frames=0;
                bool sawRelease=false;
                while(playingMoves){
                    if(actor.texture&&actor.texture.name.StartsWith(EquippedCombatClip+"Release"))sawRelease=true;
                    yield return ++frames==12?"spear-"+heroKind+(success?"-impact":"-wrong"):null;
                }
                if(success&&!sawRelease)throw new Exception("Missing authored release for "+heroKind);
                if(!success&&sawRelease)throw new Exception("Wrong answer played a launch gesture");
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
            Debug.Log("PASS Spear graphics: five authored hero summons/releases, fixed formation, gesture pause, day/night, persistent charge, four enemies, guarded target, wrong answer, reduced effects, chapter victory and restoration");
        }
    }
}
#endif
