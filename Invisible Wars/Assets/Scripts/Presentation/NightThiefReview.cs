#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private IEnumerator NightThiefCheck()
        {
            foreach(bool unnatural in new[]{false,true}){
                saveId=null;chapterEntry=null;constructFighting=false;chapter=BoardChapter.Genesis;
                occupation=HeroOccupation.BibleScholar;encounterSeed=33;
                occupationBackdrop?.SetActive(false);mainTitleMenu.SetActive(false);loadMenu.SetActive(false);
                ResetBoard();RestoreBoardRenderers();
                if(unnatural){while(run.Fear<20)run.GainIdolFear();run.CastUnnaturalNight();}
                else run.AdvanceEdenTime(7*60);
                UpdateNightLight();
                if(!run.AtNight||run.UnnaturalNight!=unnatural)throw new Exception("Night fixture wrong");
                pendingThief=run.Encounters.NightThief;
                if(pendingThief==null)throw new Exception("Missing thief");
                threatenedItem=Treasure.HearthCake;treasures.AcceptStack(Treasure.HearthCake,1);
                trapQuestion=questions.First(q=>q.Format==QuestionFormat.MultipleChoice);theftSeconds=15;
                BeginTrapQuestion();
                for(int i=0;i<15;i++)yield return null;
                yield return "thief-Genesis"+(unnatural?"-unnatural-question":"-night-question");
                trivia.TrySubmit(activeQuestion.CorrectAnswerId,TriviaClock);
                ShowQuestionResult(trivia);
                float deadline=Time.realtimeSinceStartup+40;
                while(Time.realtimeSinceStartup<deadline&&combatView!=CombatView.Review&&combatView!=CombatView.Defense)yield return null;
                if(combatView!=CombatView.Review&&combatView!=CombatView.Defense)throw new Exception("Thief review stalled: "+combatView+" menu="+MenuIsOpen+" finished="+trivia.IsFinished);
                if(combatView==CombatView.Review)CloseQuestion();
                for(int i=0;i<25;i++)yield return null;
                yield return "thief-Genesis"+(unnatural?"-unnatural-commands":"-night-commands");
                Debug.Log("THIEF UI Genesis "+unnatural+" tabletop="+battle.Tabletop+" depth="+battleStage.HasDepth+" dock="+bossCompact+" uses="+UsesChapterDock+" outcomes="+nativeOutcomes.GetComponentsInChildren<Button>().Length);
                if(!bossCompact)throw new Exception("Thief command dock fell back to legacy UI");
                CloseBattleView();battle=null;
            }
            Debug.Log("PASS thief opening question and modern dock in natural and unnatural night on Genesis");
        }
    }
}
#endif
