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
        private IEnumerator BookOrderCheck()
        {
            saveId=null;chapterEntry=null;constructFighting=false;chapter=BoardChapter.Genesis;
            occupation=HeroOccupation.BibleScholar;encounterSeed=33;
            occupationBackdrop?.SetActive(false);mainTitleMenu.SetActive(false);loadMenu.SetActive(false);
            ResetBoard();RestoreBoardRenderers();StartBattle(null);if(enemyIntroPanel.activeSelf)BeginBattle();
            QuestionHistoryQA.CheckBookOrder();
            for(int i=0;i<30;i++)yield return null;
            battlePanel.SetActive(false);
            var card=QuestionHistoryQA.BookOrderFixture();
            OnlyPlates();
            var originalBattle=battle;
            foreach(int level in new[]{6,7}){
                battle=new TriviaBattle(false,50,50,20,HeroOccupation.BibleScholar,3);
                battle.StartTabletop(false,run,true);
                battle.ConfigureHero(level,8,false,0);
                battle.RandomIndex=n=>0;
                OpenQuestion(card);
                for(int frame=0;frame<4;frame++)yield return null;
                int rank=level>=7?2:1;
                if(filledWords.Count(i=>i>=0)!=rank || fixedBookSlots.Count!=rank)throw new Exception("Discernment rank");
                int empty=Array.IndexOf(filledWords,-1);
                foreach(int slot in fixedBookSlots){
                    int word=filledWords[slot];
                    if(displayedChoices[word].Id!=card.WordOrder[slot])throw new Exception("Discernment order");
                    PlaceVerseWord(slot);
                    verseBlanks[empty].GetComponent<VerseDrop>().Place(word);
                    verseBlanks[slot].GetComponent<VerseDrop>().Place(Array.FindIndex(displayedChoices,c=>c.Id==card.WordOrder[empty]));
                    if(filledWords[slot]!=word||filledWords[empty]!=-1)throw new Exception("Discernment lock");
                }
                yield return "book-order-scholar-"+level;
                for(int i=0;i<5;i++)if(filledWords[i]<0){
                    SelectVerseWord(Array.FindIndex(displayedChoices,c=>c.Id==card.WordOrder[i]));
                    PlaceVerseWord(i);
                }
                if(!verseSubmit.interactable || !filledWords.Select(w=>displayedChoices[w].Id).SequenceEqual(card.WordOrder))
                    throw new Exception("Discernment completion");
            }
            battle=originalBattle;
            var originalRandom=battle.RandomIndex;
            battle.RandomIndex=n=>n-1;
            OpenQuestion(card);
            battle.RandomIndex=originalRandom;
            if(fixedBookSlots.Count!=0 || filledWords.Any(i=>i>=0))throw new Exception("Discernment carried over");
            Debug.Log("PASS BookOrder Discernment ranks, placement, locks, completion and reset");
            for(int i=0;i<20;i++)yield return null;
            yield return "book-order-empty";
            for(int slot=0;slot<5;slot++){
                selectedWord=Array.FindIndex(displayedChoices,c=>c.Id==card.WordOrder[slot]);
                PlaceVerseWord(slot);
            }
            if(!verseSubmit.interactable||filledWords.Distinct().Count()!=5)throw new Exception("Five-book placement failed");
            yield return "book-order-filled";
            // Exercise the same placement callback used by drag/drop: move one placed book, then restore it.
            selectedWord=filledWords[0];PlaceVerseWord(4);
            if(displayedChoices[filledWords[4]].Id!="a"||displayedChoices[filledWords[0]].Id!="e")throw new Exception("Book swap failed");
            var swapped=filledWords.Select(i=>displayedChoices[i].Id).ToArray();
            selectedWord=filledWords[4];PlaceVerseWord(0);
            foreach(var outcome in new[]{"correct","incorrect","timeout"}){
                trivia=new TriviaAttempt(card,30);trivia.StartTimer(0);
                if(outcome=="timeout")trivia.TryExpire(31);
                else {
                    var order=outcome=="correct"?filledWords.Select(i=>displayedChoices[i].Id).ToArray():swapped;
                    if(!trivia.TrySubmitWords(order,1)||trivia.IsCorrect!=(outcome=="correct"))throw new Exception("UI order grading failed");
                    Array.Reverse(order);
                    if(trivia.TrySubmitWords(order,2))throw new Exception("Retry changed a finished attempt");
                }
                CaptureLearning(card,trivia);
                resolvedEffect="";
                onBattleStage=false;ReviewAnswer();
                for(int i=0;i<4;i++)yield return null;
                var scroll=learningPanel.GetComponentInChildren<ScrollRect>();
                if(scroll.content.GetComponent<TMPro.TMP_Text>().text!=ScriptureReading.Review(card))throw new Exception("Book-order review lost canonical positions");
                if(scroll.verticalScrollbar.gameObject.activeSelf)throw new Exception("Five-book review has unnecessary scrollbar");
                string expected=outcome switch {
                    "correct"=>"Correct — 1. Galatians; 2. Ephesians; 3. Philippians; 4. Colossians; 5. 1 Thessalonians",
                    "incorrect"=>"Incorrect — 1. 1 Thessalonians; 2. Ephesians; 3. Philippians; 4. Colossians; 5. Galatians",
                    _=>"Time expired — No answer submitted"
                };
                bool HasHeading()=>learningPanel.GetComponentsInChildren<TMPro.TMP_Text>().Any(t=>t.text==expected);
                if(!HasHeading())throw new Exception("Book-order heading: "+expected);
                if(outcome=="incorrect"){
                    learningPanel.Find("Previous answer").GetComponent<Button>().onClick.Invoke();
                    if(HasHeading())throw new Exception("History did not change pages");
                    learningPanel.Find("Next answer").GetComponent<Button>().onClick.Invoke();
                    if(!HasHeading()||scroll.content.GetComponent<TMPro.TMP_Text>().text!=ScriptureReading.Review(card))
                        throw new Exception("Lost submitted order or KJV positions on paging");
                }
                yield return "book-order-review-"+outcome;
            }
            Debug.Log("PASS BookOrder UI: five slots, drag/drop placement callback, swap, grading and correct/wrong/timeout review");
            // The review fixture advances directly, without the Continue callback.
            reviewDock.gameObject.SetActive(false);
            readingExpanded=false;
            var cards=Resources.LoadAll<BibleQuestionBank>(string.Empty).SelectMany(bank=>bank.GetReviewedQuestions());
            foreach(var format in new[]{QuestionFormat.MultipleChoice,QuestionFormat.TrueFalse,QuestionFormat.CompleteVerse})
            {
                var q=cards.Where(item=>item.Format==format).OrderByDescending(item=>item.Prompt.Length).First();
                OpenQuestion(q);
                for(int i=0;i<8;i++)yield return null;
                if(!questionPanel.activeInHierarchy||reviewDock.gameObject.activeInHierarchy||
                    questionPlate.GetComponent<Image>().sprite!=InkSprite("parchment")||
                    answerButtons.Any(b=>b.gameObject.activeInHierarchy&&b is not ManuscriptButton))
                    throw new Exception("Missing manuscript controls "+format);
                yield return "book-order-page-"+format;
            }
            Debug.Log("PASS campaign manuscript pages for multiple choice, true/false and verse completion");
        }
        private Button[] ReviewTiers()=>control.GetComponentsInChildren<Button>()
            .Where(b=>b.transform.parent==control&&Mathf.Abs(((RectTransform)b.transform).anchorMin.y-.075f)<.001f).ToArray();
        private void CheckTacticalDockBounds(){
            if(tactics==null||!control||battlePanel.activeSelf)throw new Exception("Missing tactical dock");
            RefreshBattleFrames();
            ArrangePlates();
            TrackFlyout();
            Canvas.ForceUpdateCanvases();
            var tiers=ReviewTiers();
            if(tiers.Length!=4)throw new Exception("Expected four difficulty buttons");
            var corners=new Vector3[4];
            foreach(var button in tiers){
                var rect=(RectTransform)button.transform;rect.GetWorldCorners(corners);
                foreach(var corner in corners){
                    var local=(Vector2)control.InverseTransformPoint(corner);
                    if(local.x<control.rect.xMin-1||local.x>control.rect.xMax+1||local.y<control.rect.yMin-1||local.y>control.rect.yMax+1)
                        throw new Exception("Difficulty button outside dock: "+button.name+" "+local);
                }
                if(Mathf.Abs(rect.rect.width-control.rect.width*.1255f)>.1f||
                    Mathf.Abs(rect.rect.height-control.rect.height*.38f)>.1f)throw new Exception("Difficulty size mismatch");
            }
        }
        private IEnumerator NightThiefCheck()
        {
            foreach(var reviewChapter in new[]{BoardChapter.Genesis,BoardChapter.Noah,BoardChapter.Abraham})
            foreach(bool unnatural in new[]{false,true}){
                saveId=null;chapterEntry=null;constructFighting=false;chapter=BoardChapter.Genesis;
                occupation=HeroOccupation.FutureWarrior;encounterSeed=33;
                occupationBackdrop?.SetActive(false);mainTitleMenu.SetActive(false);loadMenu.SetActive(false);
                ResetBoard();RestoreBoardRenderers();
                // Reuse only the scene's scenery; give each encounter its own chapter rules.
                chapter=reviewChapter;run=new BoardRun(encounterSeed,chapter);run.SimulationLevel=6;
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
                if(!questionPanel.activeInHierarchy||control.gameObject.activeInHierarchy||battlePanel.activeSelf||flyout)
                    throw new Exception("Pilferer commands overlap the opening question");
                yield return "thief-"+reviewChapter+(unnatural?"-unnatural-question":"-night-question");
                for(int i=0;i<90&&!trivia.TimerRunning(AnswerClock);i++)yield return null;
                double pausedAt=AnswerClock;
                OpenExitMenu();
                for(int i=0;i<12;i++)yield return null;
                if(!MenuIsOpen||AnswerClock!=pausedAt)throw new Exception("Menu consumed question time");
                CloseExitMenu();
                if(!trivia.TrySubmit(activeQuestion.CorrectAnswerId,AnswerClock))throw new Exception("Pilferer answer rejected");
                double elapsed=1-trivia.SecondsAtAnswer/trivia.Allowance;
                ShowQuestionResult(trivia);
                float deadline=Time.realtimeSinceStartup+40;
                while(Time.realtimeSinceStartup<deadline&&(!reviewing||playingMoves))yield return null;
                if(!reviewing||playingMoves||tactics==null||!tactics.Book.IsPickpocket)
                    throw new Exception("Pilferer tactical review stalled");
                var order=tactics.Initiative;
                if(order.Answers!=1||order.Accuracy!=1||order.Score!=2||Math.Abs(order.MeanElapsed-elapsed)>1e-8)
                    throw new Exception("Pilferer initiative timing");
                AdvanceTactics();
                while(playingMoves&&Time.realtimeSinceStartup<deadline)yield return null;
                for(int i=0;i<25;i++)yield return null;
                yield return "thief-"+reviewChapter+(unnatural?"-unnatural-commands":"-night-commands");
                tactics.Defense=false;tactics.NeedQuestion=true;NewPhase();
                ToggleList("Skills");for(int i=0;i<5;i++)yield return null;
                foreach(string skill in new[]{"Cleave","Double Strike","Driving Strike","Sword of Truth","Sword of Truth II"})
                    if(CombatIcon(skill,-1)!=28)throw new Exception("Wrong Warrior icon: "+skill);
                if(CombatIcon("Lay on Hands",-1)!=18)throw new Exception("Wrong healing icon");
                yield return "thief-"+reviewChapter+(unnatural?"-unnatural-skills":"-night-skills");
                CloseFlyout();
                int savedSize=layout.actionSize;var savedPos=layout.positions[(int)LayoutPart.ActionDock];
                foreach(int size in new[]{-4,0,10}){
                    layout.actionSize=size;layout.positions[(int)LayoutPart.ActionDock]=new Vector2(1,0);
                    PlaceTacticalPanel(control,LayoutPart.ActionDock);
                    foreach(var button in ReviewTiers().Take(2))button.interactable=false;
                    for(int i=0;i<3;i++)yield return null;
                    CheckTacticalDockBounds();
                    if(size==0)yield return "thief-"+reviewChapter+"-locked-commands";
                }
                layout.actionSize=savedSize;layout.positions[(int)LayoutPart.ActionDock]=savedPos;
                ClearFormation();
                // ResetBoard rebuilds chapter scenery; discard only dead fixture references.
                hiddenBoardRenderers.RemoveAll(renderer=>!renderer);
                CloseBattleView();battle=null;
                for(int i=0;i<2;i++)yield return null;
            }
            chapter=BoardChapter.Abraham;run=new BoardRun(encounterSeed,chapter);run.SimulationLevel=7;
            occupation=HeroOccupation.FutureWarrior;warriorHealth=9;warriorFaith=3;
            foreach(var step in StartReviewBoss())yield return step;
            int bossSize=layout.actionSize;var bossPos=layout.positions[(int)LayoutPart.ActionDock];
            foreach(int size in new[]{-4,0,10}){
                layout.actionSize=size;layout.positions[(int)LayoutPart.ActionDock]=new Vector2(1,0);
                for(int i=0;i<5;i++)yield return null;
                PlaceTacticalPanel(control,LayoutPart.ActionDock);
                CheckTacticalDockBounds();
                yield return "thief-Abraham-boss-size-"+size;
            }
            layout.actionSize=0;
            // Disabled tiers must retain the same geometry as available tiers.
            PlaceTacticalPanel(control,LayoutPart.ActionDock);
            foreach(var button in ReviewTiers().Skip(2))button.interactable=false;
            for(int i=0;i<3;i++)yield return null;
            yield return "thief-Abraham-boss-disabled-tiers";
            ToggleList("Skills");for(int i=0;i<5;i++)yield return null;
            yield return "thief-Abraham-boss-skills";
            CloseFlyout();layout.actionSize=bossSize;layout.positions[(int)LayoutPart.ActionDock]=bossPos;
            Debug.Log("PASS Abraham boss: four equal-width difficulty cells contained at all Arrange sizes, disabled tiers and Warrior skill flyout");
            Debug.Log("PASS six campaign opening questions, paused clocks, single scoring and review");
            Debug.Log("PASS thief UI: Genesis/Noah/Abraham, natural/unnatural night, shared tier bounds, locked tiers, Arrange sizes and Warrior icons");
        }
    }
}
#endif
