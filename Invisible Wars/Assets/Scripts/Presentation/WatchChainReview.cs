#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;
using T=InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        IEnumerator WatchChainCheck()
        {
            StopAllCoroutines();
            storyRunning=moving=constructFighting=false;
            storyPanel.SetActive(false);
            if(occupationBackdrop)occupationBackdrop.SetActive(false);
            saveId=null;
            chapter=BoardChapter.Genesis;
            run=new BoardRun(105,chapter){SimulationLevel=14};
            warriorHealth=trapDamage=7;
            warriorFaith=20;
            foreach(HeroOccupation hero in Enum.GetValues(typeof(HeroOccupation))){
                occupation=hero;
                ShowTrapProtection(true);
                bool allowed=hero is HeroOccupation.FutureWarrior or HeroOccupation.Archaeologist or HeroOccupation.BibleScholar or HeroOccupation.Minister;
                if(trapProtect.gameObject.activeSelf!=allowed||!trapHedge.gameObject.activeSelf||
                    (TrapProtection?.Name=="Fieldcraft")!=(hero==HeroOccupation.Archaeologist))throw new Exception("Trap "+hero);
                if(hero==HeroOccupation.Watchman)yield return "trap-watchman";
            }
            trapPanel.gameObject.SetActive(false);
            Debug.Log("PASS trap eligibility for all seven classes");
            occupation=HeroOccupation.Watchman;
            var warnings=WatchmanWarningCheck();
            while(warnings.MoveNext())yield return warnings.Current;
            swarmOpponent=null;
            const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
            foreach(string test in new[]{"Valor-four","Ball-four","Ball-live","Valor-pair","Ball-pair","Valor-solo","Ball-solo","Valor-three","Ball-three",
                "Valor-wrong","Ball-wrong","Ball-guard","Valor-still","Ball-still","Valor-cover","Valor-evade",
                "ScaffoldWrecker","FalseGuide","PitchBearer","RavineAmbusher","CampInfiltrator","FalseGuide-still"}){
                if(tactics!=null)ClearFormation();
                CloseBattleView();battle=null;activeEncounter=null;
                reviewing=false;
                var parts=test.Split('-');
                var id=parts[0] is "Valor" or "Ball"?parts[0]:"Call";
                var foe=id=="Call"?Enum.Parse<BasicEnemy>(parts[0]):BasicEnemy.Warrior;
                chapter=foe is BasicEnemy.PitchBearer or BasicEnemy.ScaffoldWrecker?BoardChapter.Noah:
                    id=="Call"?BoardChapter.Abraham:BoardChapter.Genesis;
                run=new BoardRun(108,chapter){SimulationLevel=14};
                bool night=test is "Ball-four" or "FalseGuide" or "PitchBearer";
                typeof(BoardRun).GetProperty("EdenMinutes",flags).SetValue(run,night?21*60:12*60);
                UpdateNightLight();
                reduceStoryMotion=test.EndsWith("still");
                warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;
                StartBattle(new BoardEncounter(run.Position,foe,2,FearSpecial.None,false));
                if(enemyIntroPanel.activeSelf)BeginBattle();
                while(playingMoves)yield return null;
                var t=tactics;
                t.Defense=false;t.NeedQuestion=t.First=true;
                t.Faith=BoardMaxFaith;
                var model=typeof(T).GetField("w",flags).GetValue(t);
                model.GetType().GetField("links",flags).SetValue(model,test=="Ball-four"?3:0);
                if(test=="Ball-live")model.GetType().GetField("live",flags).SetValue(model,2);
                int count=test.EndsWith("solo")?1:test.EndsWith("pair")?2:test.EndsWith("three")?3:4;
                for(int i=0;i<t.Foes.Count;i++){
                    var x=t.Foes[i];
                    x.HP=i>=count?0:40;
                    x.Max=id=="Call"?200:40;
                    x.Guard=test=="Ball-guard"?99:test=="Ball-four"?t.Strike(4,T.Skill.Attack)+1:2;
                    x.Soak=x.WardTier=x.Stun=0;x.StunPose=x.Evade=false;x.ProtectedBy=null;
                }
                t.Pick(test=="Valor-four"?1:test=="Ball-four"?2:0);
                if(test=="Valor-four")t.CyclePair();
                if(test=="Valor-cover")t.Focus.ProtectedBy=t.Foes[3];
                if(test=="Valor-evade"){t.Focus.Evade=true;t.Focus.Guard=99;}
                if(test.EndsWith("pair")){t.Focus.HP=2;t.Second.HP=1;}
                watchSkill=id;tactic=T.Skill.Attack;
                DisplayTactics();
                for(int j=0;j<6;j++)yield return null;
                if(test=="Ball-four")
                {
                    if(!t.Living.All(x=>rings[x].gameObject.activeSelf))
                        throw new Exception("Confirmed Wrecking Ball targets did not include the formation.");
                    PreviewTargets(null,"Valor");
                    if(watchSkill!="Ball"||t.Living.Count(x=>rings[x].gameObject.activeSelf)!=2)
                        throw new Exception("Valor hover changed the confirmed Wrecking Ball action.");
                    PreviewTargets(null);
                    if(!t.Living.All(x=>rings[x].gameObject.activeSelf))
                        throw new Exception("Confirmed Wrecking Ball targets did not restore after preview.");
                }
                if(test.EndsWith("four"))yield return test+"-targets";
                bool ok=!test.EndsWith("wrong");
                var intended=t.ChainTargetsFor(id=="Ball");
                int q=t.Questions;
                feedback=ok?"Correct":"Miss";t.SetQuestion(tactic);chosenValue=4;
                ResolveFormation(true,ok);
                var shot=watchShot;
                if(shot.id!=id||t.Questions!=q+1||shot.ok!=ok)throw new Exception("Resolution "+test);
                if(id=="Call"&&!shot.landed)throw new Exception("Guaranteed pull "+test);
                int expectedContacts=id=="Ball"?count:Math.Min(count,2);
                if(id!="Call"&&ok&&(shot.contacts.Count!=expectedContacts||shot.contacts.Any(c=>!intended.Contains(c.target))))
                    throw new Exception("Recipient mismatch "+test);
                if(test=="Ball-live"&&(shot.liveRecipient!=t.Second || shot.contacts.Single(c=>c.target==t.Second).remaining!=t.Second.HP+1))
                    throw new Exception("Live damage included in the boulder");
                if(!ok&&(shot.contacts.Count!=0||shot.damage!=0)||test.EndsWith("pair")&&t.Living.Any()||
                    test=="Ball-guard"&&shot.damage!=0||test=="Ball-four"&&shot.contacts.Any(c=>!c.guardLowered||c.damage==0)||
                    test=="Valor-cover"&&!shot.contacts.Any(c=>c.covered==2)||test=="Valor-evade"&&!shot.contacts.Any(c=>c.evaded))
                    throw new Exception("Wrong outcome "+test);
                StartCoroutine(PlayTactics());
                float start=Time.realtimeSinceStartup;
                int n=0;
                bool extracted=false,overhead=false,crashed=false,pulled=false;
                var contacts=shot.contacts.OrderByDescending(c=>c.primary).ToArray();
                var seen=new bool[contacts.Length];
                Vector2 ground=Vector2.zero;
                if(shot.formation.Length>0)
                {
                    foreach(var unit in shot.formation)ground+=(Vector2)cast[unit].Foot;
                    ground/=shot.formation.Length;
                }
                while(playingMoves){
                    if(Time.realtimeSinceStartup-start>45)throw new Exception("Timeout "+test);
                    var v=theater.GetComponentInChildren<WatchChainView>();
                    string snap=null;
                    if(v){
                        if(!extracted&&id=="Ball"&&v.TimeInCast>=.94f){snap=test+"-momentum";extracted=true;}
                        if(!overhead&&id=="Ball"&&v.TimeInCast>=1.56f&&v.TimeInCast<WatchChainView.SlamTime)
                        {snap=test+"-overhead";overhead=true;}
                        if(!crashed&&id=="Ball"&&v.BallAtGround)
                        {
                            if(Vector2.Distance(v.SlamPoint,ground)>.001f)throw new Exception("Ground impact missed the formation center "+test);
                            snap=test+"-slam";crashed=true;
                        }
                        for(int i=0;i<contacts.Length;i++)
                        {
                            if(seen[i]||!v.AtTarget(i))continue;
                            var c=contacts[i];
                            if(meters[c.target].Hp!=c.remaining||!v.AlignedAtContact(i))
                                throw new Exception("Contact or HP out of sync "+test+" "+i);
                            seen[i]=true;
                            snap=test+"-hit"+(++n);
                        }
                    }
                    if(test=="Ball-live"&&!v&&!pulled&&meters[t.Second].Hp==t.Second.HP){snap="Ball-live-extra";pulled=true;}
                    if(id=="Call"&&!pulled&&cast[t.Focus].Image.texture?.width==480){
                        if(Time.realtimeSinceStartup-start>1.72f||reduceStoryMotion){snap=test+"-repent";pulled=true;}
                    }
                    yield return snap;
                }
                yield return null;
                if(theater.GetComponentInChildren<WatchChainView>()||id!="Call"&&ok&&n!=contacts.Length||
                    id=="Ball"&&ok&&(!crashed||!reduceStoryMotion&&!overhead)||
                    (id=="Call"||test=="Ball-live")&&!pulled)throw new Exception("Missing presentation "+test+" hits="+n);
                Debug.Log($"PASS {test} HP loss {string.Join(",",contacts.Select(c=>c.damage))} stuns {contacts.Count(c=>c.stunned)} contacts {n}");
            }
            reduceStoryMotion=false;
        }
    }
}
#endif
