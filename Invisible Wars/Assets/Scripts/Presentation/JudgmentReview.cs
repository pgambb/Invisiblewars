#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private IEnumerator JudgmentWindows()
        {
            if(LayoutKey!="CombatLayout.v1.InventoryQA")throw new Exception("Isolated review only");
            saveId=null;
            occupationBackdrop?.SetActive(false);
            testSeed=42;
            layout=new LayoutSettings();
            foreach(string mode in new[]{"summons","escorts","taunt","darkness","siege"})
            {
                if(tactics!=null)ClearFormation();
                CloseBattleView();battle=null;activeEncounter=null;
                layout=new LayoutSettings();
                if(mode=="summons")HudCase("orders");
                else if(mode=="escorts"){
                    reviewHero=HeroOccupation.ProdigalSon;PrepareFormation(4,true);
                    if(tactics.Pair==null)throw new Exception("Missing escorts");
                    ToggleList("Orders");
                }
                else if(mode=="taunt"){
                    reviewHero=HeroOccupation.BibleScholar;ReviewFormation(4);
                    tactics.Defense=false;tactics.NeedQuestion=true;
                    if(!tactics.ApplyRoar(tactics.Foes[3]))throw new Exception("Expected Taunt");
                    NewPhase();ToggleList("Skills");
                    if(tactics.ChainTargets().Count()!=4||tactics.Focus!=tactics.Foes[3])throw new Exception("Taunt and area selection");
                }
                else{
                    constructFighting=false;occupation=HeroOccupation.BibleScholar;chapter=BoardChapter.Genesis;
                    race=null;crossingSpirit=-1;groveSummoned=false;altarDefense=false;
                    run=new BoardRun(90210,chapter){SimulationLevel=6};
                    warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;
                    if(mode=="siege"){
                        run.RaiseAltar();
                        swarmOpponent=new BoardEncounter(run.Position,BasicEnemy.Warrior,1,FearSpecial.None,false);
                        StartBattle(swarmOpponent);
                    }
                    else{
                        var roster=run.Encounters;
                        typeof(BoardRun).GetProperty("EdenMinutes",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(run,21*60);
                        UpdateNightLight();
                        StartBattle(roster.PlaceDarkness(run.Position,"RoaringLion",2));
                    }
                    if(enemyIntroPanel.activeSelf)BeginBattle();
                    while(playingMoves)yield return null;
                    var t=tactics;
                    if(mode=="siege"&&(!t.Siege||t.Foes.Count!=3))throw new Exception("Expected altar siege");
                    if(mode=="darkness"&&t.Focus.Data.Creature!="RoaringLion")throw new Exception("Expected darkness contact");
                    if(t.Defense){t.Resolve(S.Block,3,true);t.Next();}
                    NewPhase();ToggleList("Skills");
                }
                var current=tactics;
                if(!flyout||!control)throw new Exception("Missing "+mode+" window");
                foreach(int step in new[]{-4,0,10}){
                    layout.actionSize=layout.plateSize=layout.listSize=step;
                    layout.positions[(int)LayoutPart.ActionDock]=new Vector2(.30f,.044f);
                    layout.positions[(int)LayoutPart.CombatList]=new Vector2(.32f,.48f);
                    RefreshBattleFrames();TrackFlyout();
                    yield return mode+"-"+step;
                }
                CloseFlyout();
                if(mode=="siege"||mode=="darkness"){
                    layout=new LayoutSettings();
                    if(current.ChainReason()!=null)throw new Exception(current.ChainReason());
                    ChooseSkill(S.Chains);current.SetQuestion(tactic);current.Resolve(tactic,4,true);
                    StartCoroutine(PlayTactics());
                    double started=Time.realtimeSinceStartupAsDouble;
                    bool captured=false;
                    while(playingMoves){
                        if(!captured&&judgment?.previous>=1.69f){
                            captured=true;
                            yield return mode+"-contact";
                        }
                        if(Time.realtimeSinceStartupAsDouble-started>20)throw new Exception($"Judgment did not finish. Menu {MenuIsOpen} elapsed {judgment?.previous}");
                        int prior=Time.frameCount;
                        while(Time.frameCount==prior)yield return null;
                        yield return null;
                    }
                    if(!reviewing||current.Questions<1)throw new Exception("Missing Judgment result");
                    yield return mode+"-result";
                }
                Debug.Log("PASS Judgment windows "+mode);
            }
            ClearFormation();
        }
        // Find a legal four-target roll with three distinct durations. Never
        // change the campaign seed, the chance table, or the answer library.
        int FindJudgmentSeed()
        {
            for(int seed=1;seed<500;seed++)
            {
                var t=new T(HeroOccupation.BibleScholar,6,0,ReviewGroup(4),4,seed,ruleset,guardian:new EliorState(6));
                if(t.Defense)continue;
                t.Connect(null,new BoardRun(seed));t.SetQuestion(S.Chains);t.Resolve(S.Chains,4,true);
                if(t.Guardian.Maintaining==4&&t.Foes.Select(x=>x.AngelicBinding).Distinct().Count()==3)return seed;
            }
            throw new Exception("No suitable Judgment roll");
        }
        IEnumerator JudgmentCheck()
        {
            if(LayoutKey!="CombatLayout.v1.InventoryQA")throw new Exception("Use isolated layout");
            saveId=null;occupationBackdrop?.SetActive(false);
            layout=new LayoutSettings();reduceStoryMotion=false;
            reviewHero=HeroOccupation.BibleScholar;
            testSeed=FindJudgmentSeed();
            ReviewFormation(4);
            var t=tactics;
            ToggleList("Skills");
            for(int frame=0;frame<318;frame++)
            {
                judgmentReviewTime=frame/30.0;
                switch(frame)
                {
                    case 23:
                        var button=flyout.GetComponentsInChildren<ManuscriptButton>().Single(x=>x.name=="Chains of Judgment");
                        if(!button.interactable)throw new Exception(t.ChainReason());
                        button.onClick.Invoke();
                        break;
                    case 58:
                        if(tactic!=S.Chains)throw new Exception("Specials selection");
                        t.SetQuestion(tactic);
                        t.Resolve(tactic,4,true);
                        Debug.Log("Judgment seed "+testSeed+" durations "+string.Join(",",t.Foes.Select(a=>a.AngelicBinding)));
                        if(t.Guardian.Maintaining!=4)throw new Exception("Judgment roll drift");
                        playingMoves=true;OnlyPlates();BeginJudgment();
                        break;
                    case 117:
                        playingMoves=false;tactic=S.Attack;DisplayTactics();
                        break;
                    // Compress intervening turns. Only the bound enemies are
                    // scheduled here, to isolate their three real expiry events.
                    case 177:case 219:case 263:
                        foreach(var a in t.Foes){
                            a.Done=!a.Chained;a.Target=t.Hero;a.Plan=T.Move.Strike;
                            a.Cost=0;a.NeedsCleanse=false;
                        }
                        t.Defense=true;t.NeedQuestion=false;t.First=false;
                        t.Resolve(S.Block,1,true);
                        t.Defense=false;t.NeedQuestion=true;t.Round++;t.First=true;
                        DisplayTactics();
                        break;
                }
                yield return frame;
            }
            if(judgment!=null||t.Guardian.Maintaining!=0||t.Questions!=1)throw new Exception("Lingering Judgment scene");
            judgmentReviewTime=null;
            reduceStoryMotion=true;
            ReviewFormation(4);t=tactics;
            t.SetQuestion(S.Chains);t.Resolve(S.Chains,4,true);
            BeginJudgment();DisplayTactics();
            yield return 318;
            ToggleList("Skills");
            var release=flyout.GetComponentsInChildren<ManuscriptButton>().Single(b=>b.name=="Release Chains");
            release.onClick.Invoke();TickJudgment();
            if(judgment!=null||t.Guardian.Maintaining!=0||t.Questions!=1)throw new Exception("Release while reduced");
            Debug.Log("PASS Judgment selection, four attached, three releases, final idle, reduced motion and free release");
        }
    }
}
#endif
