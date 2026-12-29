#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        IEnumerator FinaleCheck()
        {
            TriviaBattle.Tactical.CheckPerformance();
            bool motion=reduceStoryMotion;
            try{
                foreach(string scenario in new[]{"formation","single","pair","primary","secondary","multiple","shield","reduced","miss"}){
                    int size=scenario=="single"?1:scenario=="pair"?2:scenario=="formation"?4:3;
                    reviewHero=HeroOccupation.Psalmist;testSeed=37;ReviewFormation(size);
                    var t=tactics;t.Defense=false;t.First=true;t.NeedQuestion=true;t.Faith=5;
                    t.PrepareFinaleReview();
                    var lead=t.Focus=t.Foes[Math.Min(1,size-1)];
                    bool miss=scenario=="miss";
                    foreach(var foe in t.Foes){
                        foe.Max=foe.HP=20;foe.WardTier=0;foe.ProtectedBy=null;foe.Evade=false;
                        if(scenario=="multiple"||scenario=="primary"&&foe==lead||scenario=="secondary"&&foe!=lead&&foe==t.Foes[0])foe.HP=2;
                    }
                    if(scenario=="shield")lead.WardTier=2;
                    reduceStoryMotion=scenario=="reduced";
                    tactic=S.Finale;DisplayTactics();battleStage.SetField(chapter,false);
                    for(int i=0;i<15;i++)yield return null;
                    if(scenario=="formation"){
                        t.ReviewActiveSong(S.Refuge,2);
                        DisplayTactics();OpenList("Skills","Psalmist Skills",Choices("Skills"));
                        for(int i=0;i<12;i++)yield return i==9?"active-refuge":null;
                        CloseFlyout();t.ReviewActiveSong(S.Refuge,0);DisplayTactics();
                    }
                    t.SetQuestion(tactic);t.Resolve(tactic,3,!miss);
                    if(t.Notes!=(miss?4:0)||t.Faith!=(miss?5:7))throw new Exception($"Finale {scenario}: notes {t.Notes}, Faith {t.Faith}");
                    var loss=t.Foes.Select(f=>f.before-f.HP).ToArray();
                    foreach(var f in t.Foes){
                        int damage=miss?0:f==lead&&scenario!="shield"?6:3;
                        if(f.HP!=Math.Max(0,f.before-damage))throw new Exception($"Finale {scenario} {f.Name}: {f.before} to {f.HP}");
                    }
                    feedback=miss?"Incorrect":"Correct";StartCoroutine(PlayTactics());
                    int count=0;bool observed=false;
                    while(playingMoves){
                        if(++count>300)throw new Exception("Finale stalled");
                        var fx=theater.GetComponentsInChildren<LyreLight>().FirstOrDefault(g=>g.finaleTargets!=null);
                        string capture=null;
                        if(fx){
                            if(fx.finaleTargets.Length!=(miss?0:size))throw new Exception("Wrong Finale impact count");
                            float age=fx.clock-fx.release;
                            if(age>-.19f&&age<-.15f&&scenario=="formation")capture="finale-build";
                            if(!observed&&age>.09f&&age<.36f){
                                var labels=layoutScreen.Find("Grand Finale damage").GetComponentsInChildren<TMPro.TMP_Text>();
                                if(!miss&&!labels.Select(l=>l.text).OrderBy(x=>x).SequenceEqual(loss.Select(x=>"−"+x).OrderBy(x=>x)))throw new Exception("Finale labels");
                                if(t.Foes.Any(f=>meters.TryGetValue(f,out var meter)&&meter.Hp!=f.HP))throw new Exception("Finale health bar");
                                if(!miss&&!reduceStoryMotion&&t.Foes.Any(f=>!(f.Alive?cast[f].Hit:cast[f].Fall).Contains(cast[f].Image.texture)))
                                    throw new Exception("Missing hit or fall pose");
                                observed=true;capture="finale-"+scenario;
                            }
                        }
                        yield return capture;
                    }
                    if(!observed)throw new Exception("No Finale impact window");
                    for(int i=0;i<5;i++)yield return null;
                    if(layoutScreen.Find("Grand Finale damage")||theater.GetComponentsInChildren<LyreLight>().Any(g=>g.finaleTargets!=null))
                        throw new Exception("Lingering Finale UI");
                    var singer=cast[t.Hero];
                    if(singer.Image.texture!=singer.Idle&&singer.Guard?.Showing(singer.Image.texture)!=true)
                        throw new Exception("Selah did not return to idle: "+singer.Image.texture.name);
                    Debug.Log("FINALE PASS "+scenario+" loss="+string.Join(",",loss)+" notes="+t.Notes+" faith="+t.Faith);
                }
            }finally{reduceStoryMotion=motion;}
        }
    }
}
#endif
