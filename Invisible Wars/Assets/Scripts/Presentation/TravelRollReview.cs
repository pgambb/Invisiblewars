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
        private IEnumerator CombatDockCheck(){
            reviewHero=HeroOccupation.Archaeologist;testSeed=37;ReviewFormation(2);
            tactics.Defense=false;tactics.Faith=tactics.MaxFaith;NewPhase();
            ToggleList("Skills");
            for(int i=0;i<10;i++)yield return null;
            if(control.GetComponent<UnityEngine.UI.Image>().color!=Coffee)throw new Exception("Formation dock style");
            yield return "shared-dock-formation";
            CloseFlyout();ClearTacticalUI();cast.Clear();tactics=null;saveId=null;constructFighting=false;
            occupation=HeroOccupation.Archaeologist;run.SimulationLevel=6;
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;StartBattle(null);
            if(enemyIntroPanel.activeSelf)BeginBattle();
            for(int i=0;i<4&&battle.EnemyAction;i++)NextBossHud();
            ShowBattleTurn();
            for(int i=0;i<15;i++)yield return null;
            if(!bossCompact||!bossStrip||bossStrip.GetComponent<UnityEngine.UI.Image>().color!=Coffee)throw new Exception("Chapter failed shared dock");
            ChapterList(1);
            for(int i=0;i<10;i++)yield return null;
            yield return "shared-dock-chapter";
            Debug.Log("PASS normal/chapter common dock renderer and skill flyout, chapter callbacks retained");
        }
        private bool debugTravelRoll;
        private IEnumerator TravelRollDebugCheck(){debugTravelRoll=true;var check=TravelRollCheck();try{while(check.MoveNext())yield return check.Current;}finally{debugTravelRoll=false;}}
        private IEnumerator TravelRollCheck()
        {
            var oldScale=Time.timeScale;var oldReduced=reduceStoryMotion;CombatRollPath.CaptureAspect=1280f/720;
            try{
                foreach(float speed in new[]{1f,.5f}){
                    Time.timeScale=speed;reduceStoryMotion=false;reviewHero=HeroOccupation.Archaeologist;testSeed=37;ReviewFormation(2);
                    var t=tactics;var attacker=t.Foes[0];
                    foreach(var foe in t.Foes){foe.Done=foe!=attacker;foe.Prepared=false;foe.Target=t.Hero;foe.Plan=T.Move.Strike;foe.Cost=0;foe.Power=FearSpecial.None;foe.Card.TableMove=FearSpecial.None;foe.Strike=2;foe.Damage=4;}
                    attacker.Data.Job=T.Role.Brute;t.Faith=t.MaxFaith;t.Defense=true;t.NeedQuestion=true;t.Focus=attacker;
                    NewPhase();tactic=S.Dodge;archaeologistSuccessfulDodges=0;
                    var figure=cast[t.Hero];var foeFigure=cast[attacker];var home=figure.Foot;
                    var path=new CombatRollPath(home,home+Vector3.right*.092f,CombatRollPath.ScreenAspect(theater));
                    Debug.Log($"ROLL PATH home={home} landing={path.Landing} theater={theater.rect}");
                    CombatRollDebug debug=null;
                    if(debugTravelRoll){
                        debug=new GameObject("Ground trajectory",typeof(RectTransform),typeof(CanvasRenderer),typeof(CombatRollDebug)).GetComponent<CombatRollDebug>();
                        debug.rectTransform.SetParent(theater,false);RpgUi.Place(debug.rectTransform,0,0,1,1);debug.Path=path;debug.raycastTarget=false;
                        ShopText(debug.rectTransform,"ORIGIN",home.x-.04f,home.y-.06f,home.x+.06f,home.y-.02f,18,Color.white);
                        ShopText(debug.rectTransform,"LANDING",path.Landing.x-.04f,path.Landing.y+.01f,path.Landing.x+.08f,path.Landing.y+.05f,18,Color.white);
                    }
                    t.SetQuestion(tactic);t.Resolve(tactic,4,true);int hp=t.Hero.HP,faith=t.Faith,questions=t.Questions;
                    var speedLabel=ShopText(theater,debugTravelRoll?$"Ground trajectory | {speed:0.0}x":$"Combat roll | {speed:0.0}x",.38f,.90f,.70f,.95f,24,Color.white);
                    StartCoroutine(PlayTactics());int frames=0;int stageIndex=0;int[] stages={5,10,14,19,23,28,36};float farthest=0;bool behind=false,landed=false;
                    while(playingMoves){
                        if(++frames>1000)throw new Exception("Travel roll stalled");
                        var ground=(figure.Shade.rectTransform.anchorMin+figure.Shade.rectTransform.anchorMax)*.5f;
                        farthest=Mathf.Max(farthest,ground.x-home.x);
                        if(ground.x>home.x+.10f&&ground.y>home.y+.12f&&figure.Image.transform.GetSiblingIndex()<foeFigure.Image.transform.GetSiblingIndex())behind=true;
                        if(!landed&&ground.x>path.Landing.x-.008f){landed=true;yield return "combat-roll-landing"+(speed<1?"-half":"")+(debugTravelRoll?"-debug":"");}
                        string pose=figure.Image.texture?.name??"";
                        if(speed==1&&stageIndex<stages.Length&&pose.Contains("Roll_")&&int.TryParse(pose.Substring(pose.LastIndexOf('_')+1),out int sample)&&sample>=stages[stageIndex]){
                            yield return "combat-roll-stage-"+stages[stageIndex++]+(debugTravelRoll?"-debug":"");
                        }
                        if(figure.Foot!=home)throw new Exception("Roll reassigned formation");
                        yield return null;
                    }
                    var finish=(figure.Shade.rectTransform.anchorMin+figure.Shade.rectTransform.anchorMax)*.5f;
                    if(farthest<.10f||!behind||!landed||Mathf.Abs(finish.x-home.x)>.001f)throw new Exception($"Travel roll incomplete travel={farthest} behind={behind} landed={landed}");
                    if(t.Hero.HP!=hp||t.Faith!=faith||t.Questions!=questions)throw new Exception("Roll changed combat state");
                    if(debug)Destroy(debug.gameObject);Destroy(speedLabel.gameObject);
                    Debug.Log($"PASS traveling roll speed={speed}, behind attacker, landing, return, formation and combat unchanged");
                    for(int i=0;i<12;i++)yield return null;
                }
            }finally{Time.timeScale=oldScale;reduceStoryMotion=oldReduced;CombatRollPath.CaptureAspect=0;}
        }
    }
}

#endif
