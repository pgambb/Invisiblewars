#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEngine;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static T.Spec[] ReviewGroup(int n)=>new[]{
            new T.Spec(BasicEnemy.Warrior,9,0,T.Role.Brute),
            new T.Spec(BasicEnemy.Bowman,9),
            new T.Spec(BasicEnemy.FalseProphet,9,0,T.Role.Commander),
            new T.Spec(BasicEnemy.FutureThug,9,0,T.Role.Brute)
        }.Take(n).ToArray();
        private static S Demonstrate(T t)
        {
            if(t.Defense)return t.Sword==null&&t.Options().Contains(S.Dodge)?S.Dodge:S.Block;
            if(t.Combos==0&&t.Options().Contains(S.Triple)&&t.Faith>=t.Cost(S.Triple))return S.Triple;
            return S.Attack;
        }
        private static void DemoOrder(T t)
        {
            if(!t.Defense)t.Focus=t.Living.OrderBy(x=>x.Id==5?1:0).ThenBy(x=>x.HP).First();
            if(t.Sword?.Alive==true&&t.Round<3)t.Pin=t.Foes[0];
            else t.Pin=null;
        }
        private static int FindFixture()
        {
            for(int seed=1;seed<4000;seed++)
            {
                var t=new T(constructHero,constructLevel,0,ReviewGroup(4),4,seed,ruleset){Ready=true};
                for(int n=0;n<26&&!t.Finished;n++)
                {
                    if(!t.Call(false))t.Call(true);
                    DemoOrder(t);
                    t.Resolve(Demonstrate(t),4,!t.Defense||t.Round>7);
                    t.Next();
                }
                if(t.Won&&t.Combos>0&&t.Intercepted>0&&t.Usage.ContainsKey(S.Triple)&&t.Sword?.Alive==false&&t.Questions<26)return seed;
            }
            throw new Exception("No demo seed");
        }
        private void ReviewFormation(int n)
        {
            constructFighting=true;constructRules=4;constructLevel=6;constructHero=HeroOccupation.ProdigalSon;
            constructChapter=0;testTier=4;readyFixture=true;playtestQuestions=false;
            if(n==1)testSeed=FindFixture();
            if(tactics!=null){ClearTacticalUI();cast.Clear();}
            squad=ReviewGroup(n);
            StartConstructBattle();
            Debug.Log("Formation "+n+" seed "+testSeed);
        }
        private System.Collections.IEnumerator CampaignHudCheck(bool boxer)
        {
            Time.captureFramerate=20;
            saveId=null;
            constructFighting=false;
            occupation=boxer?HeroOccupation.ProdigalSon:HeroOccupation.Minister;
            if(boxer)run.SimulationLevel=6;
            occupationBackdrop?.SetActive(false);
            warriorHealth=HeroMaxHealth;
            warriorFaith=BoardMaxFaith;
            var foe=run.Encounters.All.First(e=>!e.Defeated&&e!=run.Idol?.Bearer);
            int count=run.Encounters.All.Count(x=>x.Defeated);
            StartBattle(foe);
            if(!CanFightFormation||!enemyIntroPanel.activeSelf)throw new Exception("Expected campaign offer");
            BeginBattle();
            if(tactics?.Foes.Count!=(boxer?4:2))throw new Exception("Wrong group");
            var t=tactics;
            int prev=Time.frameCount;
            while(Time.frameCount<prev+6)yield return null;
            Debug.Log("Campaign HUD deployed");
            if(boxer){t.Ready=true;Summon(true,false);}
            for(int turn=0;turn<40&&!t.Finished;turn++)
            {
                if(boxer&&t.Sword!=null&&t.Shield==null&&!t.Called&&t.Faith>0)
                {
                    t.Ready=true;Summon(false,false);
                }
                if(!t.NeedQuestion)AnswerTactics(true);
                else
                {
                    if(!t.Defense)
                    {
                        FormationItems();
                        if(!pouchPanel.activeSelf)throw new Exception("Items missing");
                        ClosePouch();
                    }
                    else if(t.Options().Contains(S.Light)&&t.Faith>=t.Cost(S.Light))tactic=S.Light;
                    AskTactics(4);
                    if(trivia==null)throw new Exception("No campaign question");
                    prev=Time.frameCount;
                    while(Time.frameCount<prev+8||!answerButtons.Any(b=>b.interactable&&b.gameObject.activeInHierarchy))yield return null;
                    if(activeQuestion.Format==QuestionFormat.CompleteVerse)
                    {
                        int blank=0;
                        foreach(string id in activeQuestion.WordOrder.ToArray())
                        {
                            SelectVerseWord(Array.FindIndex(displayedChoices,c=>c.Id==id));
                            PlaceVerseWord(blank++);
                        }
                        SubmitVerse();
                    }
                    else SubmitAnswer(Array.FindIndex(displayedChoices,c=>c.Id==activeQuestion.CorrectAnswerId));
                    if(trivia!=null)throw new Exception("Answer did not resolve");
                }
                prev=Time.frameCount;
                while(playingMoves)
                {
                    if(Time.frameCount>prev+1500)throw new Exception($"Stalled action menu={MenuIsOpen} dt={Time.deltaTime} scale={Time.timeScale} story={storyRunning} round={t.Round} {t.Report}");
                    yield return null;
                }
                AdvanceTactics();
            }
            if(boxer&&t.Calls!=2)throw new Exception("Companion test");
            if(!t.Won||tactics!=null||battle!=null||!foe.Defeated||run.Encounters.All.Count(x=>x.Defeated)!=count+1||
               warriorHealth!=t.Hero.HP||warriorFaith!=t.Faith||gear.Worn(false).HP!=t.Armor.HP)
                throw new Exception("Campaign settlement failed "+t.Report);
            Debug.Log("PASS campaign tactical victory, HP, Faith, wear and one map contact. Questions "+t.Questions);
        }
        private void HudCase(string key)
        {
            ReviewFormation(key=="duel"?1:4);
            var t=tactics;
            if(key is "companions" or "eight" or "hover" or "defense" or "attack" or "selected")
            {
                t.Call(false);t.Called=false;t.Ready=true;t.Call(true);
            }
            if(key is "eight" or "hover" or "selected")
            {
                t.Friends.Add(new T.Unit{Id=3,HP=12,Max=14,Name="Minister",Level=6});
                t.Foes[3].Name="4 Warrior";t.Foes[3].Data.Type=BasicEnemy.Warrior;
                cast[t.Foes[3]].Image.gameObject.SetActive(false);cast[t.Foes[3]].Shade.gameObject.SetActive(false);cast.Remove(t.Foes[3]);
            }
            t.Defense=key is not ("attack" or "selected" or "duel");
            t.NeedQuestion=true;
            t.Focus=t.Foes[0];
            NewPhase();
            if(key=="selected")
            {
                var unit=t.Foes[1];
                tagLayer.Find("Model "+Title(unit)).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                if(t.Focus!=unit)throw new Exception("model targeting");
                plates[t.Foes[2]].GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                if(t.Focus!=t.Foes[2])throw new Exception("plate targeting");
            }
            if(key=="hover")
            {
                var unit=t.Foes.First(x=>x.Direct);
                var trigger=plates[unit].GetComponent<UnityEngine.EventSystems.EventTrigger>();
                trigger.OnPointerEnter(new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current));
                if(!detail||hovered!=unit)throw new Exception("hover failed");
            }
        }
        private void HudArrange(bool save)
        {
            if(!save)
            {
                OpenExitMenu();OpenLayoutEditor();layout.locked=false;
                foreach(var p in new[]{LayoutPart.PartyDock,LayoutPart.IntentDock,LayoutPart.ActionDock,LayoutPart.Plates})
                {
                    Steps(p)=-1;
                    MovePart(p,new Vector2(0,16));
                }
                return;
            }
            string expected=JsonUtility.ToJson(layout);
            CloseLayoutEditor();layout=new LayoutSettings();LoadLayout();
            if(expected!=JsonUtility.ToJson(layout))throw new Exception("HUD persistence");
            Debug.Log("PASS tactical HUD Arrange UI and saved layout");
        }
        private void CheckHud(string key)
        {
            ArrangePlates();
            PlaceTacticalPanel(control,LayoutPart.ActionDock);
            PlaceTacticalPanel(partyDock,LayoutPart.PartyDock);
            PlaceTacticalPanel(intentDock,LayoutPart.IntentDock);
            Canvas.ForceUpdateCanvases();
            var view=layoutScreen.rect.size;
            if(plates.Count!=tactics.Friends.Count+tactics.Foes.Count||key=="eight"&&plates.Count!=8)throw new Exception("Missing nameplate");
            foreach(var pair in plateBounds)
            {
                var rect=pair.Value;
                if(rect.xMin<0||rect.xMax>view.x||rect.yMin<0||rect.yMax>view.y||
                    plateBounds.Any(x=>x.Key!=pair.Key&&rect.Overlaps(x.Value)))throw new Exception("Nameplate collision "+key+" "+pair.Key.Name);
                foreach(var a in plates.Keys)
                {
                    var foot=cast[a].Foot;
                    var face=new Rect((foot.x-.04f*foot.z)*view.x,(foot.y+.12f*foot.z)*view.y,.08f*foot.z*view.x,.1f*foot.z*view.y);
                    if(rect.Overlaps(face))throw new Exception("Face collision "+key+" "+a.Name);
                }
            }
            var docks=new[]{partyDock,intentDock,control};
            for(int i=0;i<docks.Length;i++)
            {
                var dock=docks[i];
                var top=dock.anchoredPosition+Vector2.Scale(dock.rect.size,dock.localScale);
                if(top.x>view.x||top.y>view.y*.25f||i<2&&top.x>docks[i+1].anchoredPosition.x)
                    throw new Exception("Dock bounds "+dock.name+" "+top+" "+view);
            }
            foreach(var p in docks)
            foreach(var label in p.GetComponentsInChildren<TMPro.TMP_Text>())
            {
                label.ForceMeshUpdate();
                if(label.isTextOverflowing||label.isTextTruncated)throw new Exception("Clipped "+key+" "+label.text);
            }
            Debug.Log("PASS tactical HUD "+key+" with "+plates.Count+" combatants");
        }
        private int ReviewStep()
        {
            var t=tactics;
            if(playingMoves)return 0;
            if(reviewing)
            {
                if(t.Finished)
                {
                    if(!t.Won||t.Combos==0||t.Sword?.Alive!=false||t.Intercepted==0)throw new Exception("Playback divergence");
                    Debug.Log($"PASS tactical film seed {testSeed} / {t.Questions} questions, {t.Combos} combos, {t.Intercepted} intercepted, {t.Actions} actions");
                    return -1;
                }
                AdvanceTactics();return 7;
            }
            if(cardQuestion)
            {
                AnswerTactics(!t.Defense||t.Round>7);return 1;
            }
            if(t.CanCall(false)||t.CanCall(true)){Summon(!t.CanCall(false),false);return 12;}
            DemoOrder(t);
            tactic=Demonstrate(t);
            DisplayTactics();
            if(!t.NeedQuestion){AnswerTactics(true);return 1;}
            return 10;
        }
    }
}
#endif
