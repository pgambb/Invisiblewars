using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
using U=InvisibleWars.TriviaBattle.Tactical.Unit;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private void Summon(bool sword,bool enhanced)
        {
            int before=tactics.Spent;
            tactics.Call(sword,enhanced);
            if(!constructFighting && tactics.Spent>before)RecordFaithPaid(tactics.Spent-before);
            if(!tactics.Options().Contains(tactic)||tactics.Cost(tactic)>tactics.Faith)tactic=tactics.Defense?S.Block:S.Attack;
            DisplayTactics();
            if(tactics.Spent>before)InstantCue(sword?tactics.Sword:tactics.Shield,enhanced?sword?"Press the Attack":"Hold the Line":sword?"Sword summoned":"Shield summoned",sword?CombatTechnique.SwordOfTruth:CombatTechnique.ShieldOfFaith);
        }
        private int chosenValue;
        private int answerSeed;
        private void AskTactics(int v)
        {
            var t=tactics;
            if(t.IsW&&!t.Menu().Any(o=>o.id==watchSkill&&o.legal))return;
            if(playingMoves||reviewing||cardQuestion||trivia!=null||!t.Options().Contains(tactic)||t.Locked(tactic)||t.Faith<t.Cost(tactic)||tactic==S.Drive&&v<3)return;
            CloseFlyout();
            var tier=QuestionTier(v);
            if(t.Book?.IsAngelTrial==true&&tier!=QuestionDifficulty.VeryHard)return;
            if(t.Book?.IsPickpocket==true&&t.Book.LocksTier(tier,QuestionDifficulty.VeryHard))return;
            chosenValue=(int)tier+1;
            if(tactic==S.Throw&&(!projectile.HasValue||treasures.Count(projectile.Value)<1))return;
            if(!constructFighting){AskFormation(tier);return;}
            t.SetQuestion(tactic);
            cardQuestion=tacticalDeck==null?SimulatedQuestion(tier):tacticalDeck.Draw(tier);
            if(!cardQuestion)return;
            answerSeed=Guid.NewGuid().GetHashCode();
            int insight=t.Book.RollInsight(new object(),tier,cardQuestion.Choices.Count,cardQuestion.Format==QuestionFormat.MultipleChoice);
            if(insight>0)InsightCue(insight);
            if(tactic==S.Throw)treasures.TryConsume(projectile.Value);
            if(tacticalDeck!=null){timed=new TriviaAttempt(cardQuestion,TriviaAttempt.TimeLimitSeconds-tactics.Delay+tactics.Book.ConsumeGiftTime());clock=0;timed.StartTimer(0);}
            DisplayTactics();
        }
        private void ShowTacticalQuestion()
        {
            var q=cardQuestion;
            timeLabel=FixedQuestion(control,(tactics.Defense?"SHARED DEFENSE":"OFFENSE")+"    /    "+tactics.Label(tactic)+"    /    "+q.Difficulty,q.Prompt);
            var choices=q.Choices.ToList();
            if(tacticalDeck!=null||tactics.Book.Insight>0){
                var b=tactics.Book;
                int remove=Math.Min(choices.Count-2,b.HalvesChoices?choices.Count-2:b.WrongChoicesToRemove);
                var shuffle=new System.Random(answerSeed);
                foreach(var wrong in choices.Where(x=>x.Id!=q.CorrectAnswerId).OrderBy(_=>shuffle.Next()).Take(remove).ToArray())choices.Remove(wrong);
            }
            int rows=((tactics.Book.Insight>0?q.Choices.Count:choices.Count)+1)/2;
            for(int i=0;i<choices.Count;i++)
            {
                var c=choices[i];int cell=tactics.Book.Insight>0?q.Choices.ToList().IndexOf(c):i;
                FixedAnswer(control,c.Text,cell,rows,()=>{if(timed==null)AnswerTactics(c.Id==q.CorrectAnswerId);else if(timed.TrySubmit(c.Id,clock))AnswerTactics(timed.IsCorrect);});
            }
        }
        private void AnswerTactics(bool correct)
        {
            if(playingMoves||reviewing||!cardQuestion)return;
            feedback=(correct?"Correct":"Incorrect")+(tacticalDeck==null?"":"   ·   "+cardQuestion.Choices.First(x=>x.Id==cardQuestion.CorrectAnswerId).Text+"   /   "+cardQuestion.ScriptureReference);
            if(tacticalDeck!=null && timed?.IsFinished==true)
            {
                tactics.Initiative.RecordAnswer(timed);
                CaptureLearning(cardQuestion,timed);
            }
            else currentLearning=null;
            timed=null;
            cardQuestion=null;
            if(tactics.IsW){
                watchShot=tactics.Play(watchSkill,chosenValue,correct,true,true);
                tactics.Book.SyncFormation(tactics,true);
            }
            else tactics.Resolve(tactic,chosenValue,correct);
            StartCoroutine(PlayTactics());
        }
        private static CombatTechnique SupportTechnique(T.Move plan)=>plan switch
        {
            T.Move.Protect=>CombatTechnique.ShieldOfFaith,
            T.Move.Mend=>CombatTechnique.DivineIntervention,
            T.Move.Cleanse=>CombatTechnique.ScripturalRebuke,
            T.Move.Empower=>CombatTechnique.SwordOfTruth,
            T.Move.Reinforce=>CombatTechnique.Fieldcraft,
            _=>CombatTechnique.SteadyMind
        };
        private void PlayTacticalCue(U source,T.Cue cue)
        {
            if(source.Data?.Creature!=null&&cue is T.Cue.Attack or T.Cue.Swing or T.Cue.Charge or T.Cue.Support){
                prototypeAudio.PlayCreature(source.Data.Creature,cue==T.Cue.Support||cue==T.Cue.Charge?"Roar":source.Pouncing?"Pounce":"Attack");return;
            }
            switch(cue)
            {
                case T.Cue.None:return;
                case T.Cue.Support:
                    prototypeAudio.PlayTechnique(SupportTechnique(source.Plan));
                    return;
                case T.Cue.Charge:prototypeAudio.PlayFearCharge();return;
                case T.Cue.Rebuke:return; // The spectral cast already supplied its own audio.
                case T.Cue.Rescue:prototypeAudio.PlayTechnique(CombatTechnique.DivineIntervention);return;
                case T.Cue.Cast:
                    prototypeAudio.PlayTechnique(tactic==S.Fire?CombatTechnique.CallFireDown:CombatTechnique.SwordOfTruth);
                    return;
                case T.Cue.Guard:prototypeAudio.PlayDefense(HeroOccupation.FutureWarrior);return;
                case T.Cue.Shield:prototypeAudio.PlayDefense(HeroOccupation.ProdigalSon);return;
                case T.Cue.Parry:prototypeAudio.PlayBlock();return;
                case T.Cue.Block:prototypeAudio.PlayDefense(occupation,tactic==S.Block);return;
                case T.Cue.Swing:
                    // A missed punch should never play the brawler's contact sound.
                    if(source==tactics.Hero && occupation==HeroOccupation.ProdigalSon)return;
                    break;
            }
            if(source==tactics.Companion)prototypeAudio.PlayAttack(true,HeroOccupation.BibleScholar,null);
            else if(source==tactics.Shield)prototypeAudio.PlayDefense(HeroOccupation.ProdigalSon);
            else if(source==tactics.Sword)prototypeAudio.PlayAttack(true,HeroOccupation.FutureWarrior,null);
            else if(source==tactics.Hero)prototypeAudio.PlayAttack(true,occupation,null);
            else if(source.Power==FearSpecial.RainingArrows)prototypeAudio.PlayAttack(false,occupation,BasicEnemy.Bowman);
            else if(FearSpecials.IsOverhead(source.Power))prototypeAudio.PlayOverhead(source.Power);
            else prototypeAudio.PlayAttack(false,occupation,source.Card.EnemyUsesRangedWeapon?BasicEnemy.Bowman:source.Data.Type);
        }
        private int archaeologistSuccessfulDodges;
        private System.Collections.IEnumerator PlayTactics(bool follow=false,bool logRelease=false)
        {
            playingMoves=true;landedTacticalWaves.Clear();
            var t=tactics;
            OnlyPlates();
            var spearEvents=new HashSet<int>();
            bool spear=!follow&&!logRelease&&t.Book?.SpearResolved==true&&spearCinematic;
            if(spear)yield return TacticalSpearResult(spearEvents);
            bool watchPlayback=t.IsW&&watchShot!=null&&watchShot.asked&&!follow&&!logRelease&&!spear;
            if(watchPlayback)yield return PresentWatch(watchShot);
            bool proclaim=!follow&&!logRelease&&!spear&&!t.Defense&&occupation==HeroOccupation.BibleScholar&&tactic==S.Power;
            if(logRelease||spear||watchPlayback||proclaim){}
            else if(follow)prototypeAudio.PlayTechnique(t.ThrowFollow?CombatTechnique.Fieldcraft:CombatTechnique.DoubleStrike);
            else if(tactic==S.Serpent&&!t.Defense){
                yield return SerpentCast(true);SetFaith(t.Faith);
            }
            else if(tactic==S.Fire&&!t.Defense){
                yield return RainFire(true);
                SetFaith(t.Faith);
            }
            else if(tactic==S.Chains&&!t.Defense)yield return CastChains();
            else if(tactic==S.CastOut&&!t.Defense)yield return CommandSpirits();
            else if(t.NeedQuestion&&tactic!=S.Cleave&&tactic!=S.Darkness)yield return PlayCommandCue();
            var declarations=new HashSet<int>();
            if(!spear&&!follow&&!logRelease&&occupation==HeroOccupation.Minister&&tactic==S.Darkness)
                yield return DeclareRebuke(declarations);
            var cleaveEvents=new HashSet<int>();
            if(!spear&&!follow&&!logRelease&&!t.Defense&&tactic==S.Cleave&&occupation==HeroOccupation.FutureWarrior)yield return PlayCleave(cleaveEvents);
            var flurryEvents=new HashSet<int>();
            if(!spear&&!follow&&!t.Defense&&tactic==S.Flurry)yield return PlayFlurry(flurryEvents);
            var playedSongs=new HashSet<string>();
            bool psalmist=occupation==HeroOccupation.Psalmist&&!spear&&!follow&&!logRelease;
            if(psalmist&&t.Defense&&t.Correct&&t.NeedQuestion&&tactic is S.Dodge or S.Counter)
            {
                var hero=cast[t.Hero];
                yield return PerformLyre(theater,hero.Image,hero.StaffGuard,tactic,false,
                    new Vector2(hero.Foot.x,hero.Foot.y+.13f),new Vector2(hero.Foot.x,hero.Foot.y+.15f),
                    tactic==S.Dodge?"GracefulDodge":null);
            }
            // A single cast can log several targets. Passive pulses have separate short cues.
            (S skill,string cue) Song(string text)
            {
                if(text.StartsWith("Rock Band"))return (S.Attack,"RockBand");
                if(text.StartsWith("Divine Reprisal"))return (S.Melody,"DivineReprisal");
                if(text.StartsWith("Echo"))return (S.Attack,"Echo");
                if(text.StartsWith("Riposte"))return (S.Parry,null);
                if(text.StartsWith("Restored"))return (tactic,null);
                var id=Psalmist.Songs.FirstOrDefault(song=>text.StartsWith(song.Name))?.Id??tactic;
                if(id==S.Chorus&&(t.Defense||id!=tactic))return (id,"ChorusPulse");
                if(id==S.JudgmentSong&&(t.Defense||id!=tactic))return (id,"JudgmentPulse");
                return (id,SelahScore.Id(id));
            }
            for(int index=0;index<t.Events.Count;index++)
            {
                if(watchPlayback&&(t.Events[index].from==t.Hero||watchShot.hits.Any(h=>h.source==t.Events[index].from&&t.Events[index].to==t.Hero)))continue;
                if(declarations.Contains(index)||flurryEvents.Contains(index)||spearEvents.Contains(index)||cleaveEvents.Contains(index))continue;
                // Hit logs the absorbed portion immediately before the protected hit.
                // Play one incoming swing with two recipients, never a self-attack.
                var absorbed=t.Events[index];
                if(absorbed.cue is T.Cue.Judgment or T.Cue.Coil or T.Cue.LogStrike)continue;
                if(absorbed.cue==T.Cue.LogSetup){yield return SetSwingingLog(t.Correct);continue;}
                if(tactic==S.Fire&&absorbed.cue==T.Cue.Cast)continue;
                bool guarded=absorbed.cue==T.Cue.Guard&&index+1<t.Events.Count;
                if(guarded)index++;
                var e=t.Events[index];
                Figure defender=guarded?cast[absorbed.to]:null;
                bool dummyHit=e.to==t.Decoy;
                Figure target=dummyTarget;
                if(!dummyHit&&!cast.TryGetValue(e.to,out target))continue;
                if(dummyHit&&!dummy)continue;
                if(e.cue==T.Cue.Skip&&e.from==t.Companion&&e.to.Id>=4){
                    SetHealth(e.to,e.hp);
                    yield return StatusPulse(target.Image.rectTransform,"−1",Brass);
                    if(e.hp<=0)yield return WordFall(target,e.to);
                    continue;
                }
                if(proclaim&&e.from==t.Hero&&e.to.Id>=4&&e.cue is (T.Cue.Attack or T.Cue.Swing)){
                    yield return WordCast(cast[t.Hero],target,e.to,e.text,()=>{
                        if(guarded){
                            if(absorbed.text.Contains("Dark Shield"))RemoveWard(defender,true);
                            SetHealth(absorbed.to,absorbed.hp);SetFear(absorbed.to,absorbed.fear);
                        }
                        if(e.text.Contains("Dark Shield"))RemoveWard(target,true);
                        SetHealth(e.to,e.hp);SetFaith(index==t.Events.Count-1?t.Faith:e.faith);SetFear(e.to,e.to.Fear);
                    });
                    if(guarded&&absorbed.hp<=0)yield return WordFall(defender,absorbed.to);
                    if(e.hp<=0)yield return WordFall(target,e.to);
                    continue;
                }
                if(occupation==HeroOccupation.Psalmist&&e.from==t.Hero&&!spear&&!dummyHit)
                {
                    var hero=cast[t.Hero];
                    var (id,cue)=Song(e.text);
                    bool rocks=cue=="RockBand";
                    int first=index;
                    while(index+1<t.Events.Count){
                        var next=t.Events[index+1];
                        if(next.from!=t.Hero||!cast.ContainsKey(next.to)||Song(next.text).cue!=cue)break;
                        index++;
                    }
                    void Land()
                    {
                        for(int j=first;j<=index;j++){
                            var hit=t.Events[j];
                            var recipient=cast[hit.to];
                            SetHealth(hit.to,hit.hp);
                            if(hit.hp>0)continue;
                            recipient.Image.gameObject.SetActive(false);recipient.Shade.gameObject.SetActive(false);
                            if(plates.TryGetValue(hit.to,out var down))down.gameObject.SetActive(false);
                        }
                        SetFaith(t.Faith);
                    }
                    if(!e.text.StartsWith("Restored")&&playedSongs.Add(cue??id.ToString()))
                    {
                        var dest=e.to==t.Hero&&cast.ContainsKey(t.Focus)?cast[t.Focus]:target;
                        yield return PerformLyre(theater,hero.Image,hero.Attack,id,rocks,
                            new Vector2(hero.Foot.x+.024f,hero.Foot.y+.134f),
                            new Vector2(dest.Foot.x,dest.Foot.y+.105f),cue,onImpact:Land);
                    }
                    else Land();
                    continue;
                }
                if(e.cue is T.Cue.Banish or T.Cue.CastMiss)continue;
                if(e.cue==T.Cue.ReturnSpirit){yield return ReleaseHost(e.to,false);continue;}
                if(e.cue==T.Cue.Creature){yield return PresentCreatureCall(e.from,e.text);SetFear(e.from,e.fear);SetFaith(t.Faith);foreach(var ally in t.Friends.Where(a=>a!=t.Hero&&a.Alive))SetFear(ally,ally.Fear);continue;}
                if(e.cue==T.Cue.Taunt){yield return PresentRoar(e.from,e.text);SetFear(e.from,e.fear);continue;}
                if(e.cue==T.Cue.Skip){yield return StatusPulse(target.Image.rectTransform,e.text,Brass);continue;}
                if(e.cue==T.Cue.Wave){yield return ShowFearWave(t.Waves[e.from],t,e.from);continue;}
                if(e.cue==T.Cue.Venom){
                    yield return VenomPulse(target.Image.rectTransform,e.text);
                    SetHealth(e.to,e.hp);
                    if(e.hp==0){
                        target.Image.gameObject.SetActive(false);target.Shade.gameObject.SetActive(false);
                        if(plates.TryGetValue(e.to,out var defeated))defeated.gameObject.SetActive(false);
                    }
                    continue;
                }
                if(e.cue==T.Cue.Ignite){
                    for(float f=0;f<.44f;){
                        yield return null;
                        if(MenuIsOpen)continue;
                        f+=Time.deltaTime;
                        battleStage.TacticalTechnique(CombatTechnique.CallFireDown,target.Image,Mathf.Clamp01(f/.44f),reduceStoryMotion);
                    }
                    battleStage.EndTacticalTechnique();
                    SetHealth(e.to,e.hp);
                    if(e.hp==0){
                        target.Image.gameObject.SetActive(false);
                        target.Shade.gameObject.SetActive(false);
                        if(plates.TryGetValue(e.to,out var fallen))fallen.gameObject.SetActive(false);
                    }
                    continue;
                }
                if(e.cue is T.Cue.Renew or T.Cue.Manifest){
                    yield return EliorMove(target.Image,e.cue==T.Cue.Manifest?"Rise":"Pray");
                    continue;
                }
                if(e.cue is T.Cue.Pit or T.Cue.PitMiss)
                {
                    yield return PitMotion(target,e.cue==T.Cue.Pit,false);
                    continue;
                }
                var actor=cast[e.from];
                if(!follow&&t.Rolls.TryGetValue(e.from,out var die)&&e.cue is T.Cue.Swing or T.Cue.Attack)
                    yield return RollCompanionDie(actor.Image,die);
                bool cover=e.text.StartsWith("Intercept");
                if(cover)target=cast[t.Protect==1?t.Sword:t.Hero];
                var start=actor.Foot;
                bool shamar=t.Pair!=null&&e.to==t.Shield&&e.cue==T.Cue.Shield;
                bool warding=shamar||target.Elior&&e.cue==T.Cue.Block;
                bool intercept=warding&&e.text.StartsWith("Watchful Guard");
                var meet=intercept?cast[shamar?e.from.Target:t.Hero].Foot+new Vector3(.086f,.006f,-.08f):target.Foot;
                var end=meet;
                end.x+=e.from.Id<4?-.092f:.092f;
                if(cover)end.x+=.16f;
                bool bow=actor.DrawBow!=null && e.from.Direct && e.to.Id<4 && !cover &&
                    e.cue is (T.Cue.Attack or T.Cue.Block or T.Cue.Shield or T.Cue.Parry);
                bool travel=cover||!bow&&e.cue!=T.Cue.Rebuke&&!(e.from==t.Hero&&tactic is S.Rebuke or S.Fire)&&actor!=target&&(e.text.Contains("−")||e.text.Contains("Miss")||e.text.Contains(" · 0"))&&!e.text.StartsWith("Shot");
                bool reaction=t.Defense&&e.to==t.Hero&&e.from.Data!=null&&e.from.Direct
                    && e.cue is (T.Cue.Block or T.Cue.Attack or T.Cue.Parry or T.Cue.Shield)
                    && tactic is (S.Block or S.Light or S.Reinforced or S.Dodge or S.Parry or S.Bearer);
                bool bubble=psalmist&&reaction&&t.Correct&&tactic is (S.Block or S.Reinforced);
                bool blade=bubble&&!bow&&!actor.Celestial&&actor.Creature==null&&e.from.Data.Type==BasicEnemy.Warrior;
                if(bubble&&!bow){
                    travel=true;
                    float reach=actor.Celestial?.153f:blade?.125f:actor.Creature!=null?.124f:.098f;
                    end.x=meet.x+(LyreLight.WardRadius*meet.z+reach*start.z)/CombatRollPath.ScreenAspect(theater);
                }
                bool evade=reaction&&tactic==S.Dodge&&e.from.Card.CanTableDodge;
                bool archaeologistEvade=reaction&&occupation==HeroOccupation.Archaeologist&&(evade||e.from.Card.IncomingAttackKind==TableAttackKind.Projectile);
                bool dodgeDamage=e.text.Contains("−");
                bool specialDodge=archaeologistEvade&&t.Correct&&!dodgeDamage&&++archaeologistSuccessfulDodges%8==0;
                var dodgeClip=ArchaeologistEvasion.Choose(t.Correct,dodgeDamage,bow||e.from.Card?.EnemyUsesRangedWeapon==true,
                    e.from.Data?.Job==T.Role.Brute||FearSpecials.IsOverhead(e.from.Power),specialDodge);
                bool deflect=reaction&&e.from==t.Focus&&(tactic==S.Parry||
                    tactic==S.Reinforced&&occupation is (HeroOccupation.ProdigalSon or HeroOccupation.Archaeologist));
                bool staff=reaction&&occupation==HeroOccupation.BibleScholar&&!evade&&!deflect;
                bool staffContact=staff&&e.cue==T.Cue.Block;
                bool ministerBeam=occupation==HeroOccupation.Minister&&e.from==t.Hero&&e.to.Id>=4&&
                    e.cue is (T.Cue.Attack or T.Cue.Swing)&&tactic!=S.Throw;
                bool ministerGuard=occupation==HeroOccupation.Minister&&reaction&&tactic is (S.Light or S.Reinforced)&&t.Correct;
                bool canopy=ministerGuard&&FearSpecials.IsOverhead(e.from.Power);
                if(ministerBeam||canopy)travel=false;
                if(ministerGuard&&!canopy&&travel)end.x=meet.x+.134f*target.Foot.z;
                var ministerTiming=AttackFrameTiming.ForHero(HeroOccupation.Minister);
                var lightShield=ministerGuard?battleStage.CreateTacticalLightShield(target.Image,canopy):null;
                bool protect=e.cue==T.Cue.Support&&e.from.Plan==T.Move.Protect;
                var screen=target.Foot;
                screen.x-=.074f*screen.z;screen.y-=.012f;
                if(guarded&&travel)end.x=screen.x-.092f;
                bool lash=e.from==t.Hero && occupation==HeroOccupation.Archaeologist && e.to.Id>=4 &&
                    e.cue is (T.Cue.Attack or T.Cue.Swing) && (tactic!=S.Throw || follow) && battleStage.HasLashContact;
                if(lash)end=Vector3.Lerp(start,end,.12f);
                string response=evade?"Dodge":deflect?(occupation==HeroOccupation.Archaeologist?"Disarm":"Parry"):
                    staffContact?"Staff Block":reaction?"Block":"";
                string label=guarded?Title(absorbed.to)+"   /   "+absorbed.text+"   ·   ":response==""?"":response+"   ·   ";
                var flash=GearPanel(layoutScreen,"Impact",.26f,.105f,.74f,.189f,Leather);
                ShopText(flash,label+Title(e.from)+"   /   "+e.text+"   ›   "+Title(e.to),0,0,1,1,25,RpgUi.Gold);
                actor.Image.transform.SetAsLastSibling();
                var number=GearPanel(layoutScreen,"Impact number",0,0,0,0,Color.clear);
                ShopText(number,e.text,0,0,1,1,26,Color.white);
                RectTransform saved=null;
                if(guarded)
                {
                    saved=GearPanel(layoutScreen,"Cover absorbed",0,0,0,0,Color.clear);
                    ShopText(saved,absorbed.text,0,0,1,1,26,RpgUi.Gold);
                }
                bool swing=e.from.Data!=null && e.from!=e.to && e.cue is T.Cue.Parry or T.Cue.Block or T.Cue.Shield;
                if(reaction)target.Image.transform.SetAsLastSibling();
                if(guarded)defender.Image.transform.SetAsLastSibling();
                bool volley=bow && e.from.Power==FearSpecial.RainingArrows;
                bool powered=bow && e.from.Power!=FearSpecial.None;
                var shafts=bow?MakeArrows(volley, powered):null;
                if(powered)prototypeAudio.PlayFearCharge();
                bool heard=false;
                bool released=false;
                EvasionDust dodgeDust=null;
                if(archaeologistEvade&&!reduceStoryMotion&&dodgeClip is ArchaeologistEvasion.Clip.Roll or ArchaeologistEvasion.Clip.SaveHat){
                    dodgeDust=new GameObject("Boot and shoulder dust",typeof(RectTransform),typeof(CanvasRenderer),typeof(EvasionDust)).GetComponent<EvasionDust>();
                    dodgeDust.rectTransform.SetParent(theater,false);dodgeDust.raycastTarget=false;
                    RpgUi.Place(dodgeDust.rectTransform,target.Foot.x-.09f,target.Foot.y-.02f,target.Foot.x+.09f,target.Foot.y+.04f);
                }
                bool travelingRoll=archaeologistEvade&&dodgeClip==ArchaeologistEvasion.Clip.Roll&&!reduceStoryMotion;
                var rollPath=new CombatRollPath(target.Foot,end,CombatRollPath.ScreenAspect(theater));
                int rollLayer=target.Image.transform.GetSiblingIndex();
                int runStep=-1;
                bool scuffed=false;
                float elapsed=0;
                DarkSupport spell=null;
                if(e.cue==T.Cue.Support && e.from.Plan is T.Move.Mend or T.Move.Cleanse or T.Move.Empower)
                {
                    spell=new GameObject("Dark support",typeof(RectTransform),typeof(CanvasRenderer),typeof(DarkSupport)).GetComponent<DarkSupport>();
                    spell.rectTransform.SetParent(layoutScreen,false);
                    RpgUi.Place(spell.rectTransform,0,0,1,1);
                    spell.raycastTarget=false;
                    prototypeAudio.PlayFearCharge();
                }
                float duration=spell?1.38f:volley?1.85f:bow?1.42f:.82f;
                if(ministerBeam)duration=ministerTiming.Duration;
                if(ministerGuard)duration=Mathf.Max(duration,canopy?1.65f:1.18f);
                float impact=ministerBeam?ministerTiming.Impact/duration:.42f;
                if(archaeologistEvade)duration=ArchaeologistEvasion.Duration(dodgeClip);
                LyreLight ward=null;
                if(bubble){
                    ward=LyreLight.Add(theater);
                    ward.start=new Vector2(meet.x,meet.y+.112f*meet.z);
                    ward.shieldRadius=LyreLight.WardRadius*meet.z;
                    ward.contactAngle=volley?Mathf.PI*.5f:blade?.33f:0;ward.reduced=reduceStoryMotion;
                }
                var defenseMusic=psalmist&&t.Correct&&(bubble||reaction&&deflect)&&playedSongs.Add("Defense")
                    ?prototypeAudio.Perform(SelahScore.Id(tactic),duration*impact):null;
                while(elapsed<duration)
                {
                    bool paused=MenuIsOpen||Time.timeScale==0;
                    defenseMusic?.Pause(paused);
                    if(paused){yield return null;continue;}
                    float u=elapsed/duration;
                    if(ward){
                        ward.progress=u;
                        ward.contact=u<impact?0:reduceStoryMotion?1:Mathf.Clamp01(1-(u-impact)/.21f);
                        ward.SetVerticesDirty();
                    }
                    if(archaeologistEvade&&!scuffed&&u>=.16f){scuffed=true;prototypeAudio.PlayDodgeFoley(dodgeClip is ArchaeologistEvasion.Clip.Roll or ArchaeologistEvasion.Clip.SaveHat);}

                    if(dodgeDust)dodgeDust.Draw(u);
                    float brace=Mathf.SmoothStep(0,1,u<.42f?u/.35f:(1-u)/.38f);
                    if(guarded)
                    {
                        Position(defender,Vector3.Lerp(defender.Foot,screen,absorbed.hp==0&&u>.42f?1:brace));
                        defender.Image.texture=defender.Idle;
                        defender.Image.color=u>=.42f&&u<.60f?new Color(1,.72f,.49f):Color.white;
                    }
                    if(reaction)
                    {
                        float beat=deflect?.32f:evade?.29f:.42f;
                        target.Image.texture=BattleStage.StaffGuardFrame(target.StaffGuard,u*.82f,beat*.82f,reduceStoryMotion);
                        if(lightShield)
                        {
                            float lift=Mathf.SmoothStep(0,1,Mathf.Min(u/.28f,(1-u)/.32f));
                            target.Image.texture=canopy?target.Shelter[Mathf.RoundToInt(lift*4)]:target.Attack[Mathf.RoundToInt(lift*8)]??target.Idle;
                            float appear=Mathf.SmoothStep(0,1,Mathf.Min((u-.10f)/.24f,(1-u)/.30f));
                            float pulse=reduceStoryMotion?0:Mathf.Max(0,1-Mathf.Abs(u-impact)*12);
                            lightShield.color=new Color(.75f+.25f*pulse,.93f,1,appear);
                            lightShield.rectTransform.localScale=Vector3.one*(reduceStoryMotion?1:.18f+.82f*appear+.09f*pulse);
                            if(canopy&&!bow)battleStage.ShieldHazard(e.from.Power,actor.Image.rectTransform,lightShield.rectTransform,elapsed,duration*impact,reduceStoryMotion);
                        }
                        var step=target.Foot;
                        if(archaeologistEvade)target.Image.texture=ArchaeologistEvasion.Frame(EquippedCombatClip,dodgeClip,u,reduceStoryMotion,target.Idle);
                        if(!reduceStoryMotion&&!archaeologistEvade)
                        {
                            if(evade)step.x-=.062f*brace;
                            if(deflect)step.x+=.025f*brace;
                        }
                        if(travelingRoll){
                            step=rollPath.At(elapsed);
                            if(dodgeDust){
                                RpgUi.Place(dodgeDust.rectTransform,step.x-.09f,step.y-.02f,step.x+.09f,step.y+.04f);
                                dodgeDust.Draw(elapsed<.85f?.3f+.35f*Mathf.Repeat(elapsed*3,1):elapsed<1.05f?.3f+(elapsed-.85f)*1.8f:1);
                            }
                            if(elapsed>=1.2f&&elapsed<1.8f){
                                int footfall=Mathf.FloorToInt((elapsed-1.2f)/.14f);
                                if(footfall!=runStep){runStep=footfall;prototypeAudio.PlayDodgeFoley(false);}
                            }
                        }
                        Position(target,step);
                    }
                    if((bow||swing||bubble) && !released && u>=(bow?.21f:.24f))
                    {
                        released=true;
                        PlayTacticalCue(e.from,T.Cue.Attack);
                    }
                    if(!heard && u>=impact)
                    {
                        heard=true;
                        if(guarded)
                        {
                            if(absorbed.text.Contains("Dark Shield"))RemoveWard(defender,true);
                            PlayTacticalCue(absorbed.to,T.Cue.Guard);
                            SetHealth(absorbed.to,absorbed.hp);
                            SetFear(absorbed.to,absorbed.fear);
                            if(absorbed.hp<=0&&plates.TryGetValue(absorbed.to,out var guardPlate))guardPlate.gameObject.SetActive(false);
                        }
                        if(!bubble&&!(psalmist&&deflect&&t.Correct)&&(!bow||e.cue!=T.Cue.Attack))PlayTacticalCue(e.from,e.cue);
                        if(e.text.Contains("Dark Shield"))RemoveWard(target,true);
                        if(dummyHit)dummy.Strike(e.hp,e.from.Damage,e.from.Critical);
                        else SetHealth(e.to,e.hp);
                        if(!dummyHit&&target.Creature!=null&&e.text.Contains("−"))prototypeAudio.PlayCreature(target.Creature,"Hit");
                        SetFear(e.from,e.from.Fear);
                        if(e.to!=e.from&&e.to.Id>=4)SetFear(e.to,e.to.Fear);
                        SetFaith(index==t.Events.Count-1?t.Faith:e.faith);
                        if(e.hp<=0&&plates.TryGetValue(e.to,out var plate))plate.gameObject.SetActive(false);
                        if(detail)detail.gameObject.SetActive(false);
                    }
                    if(spell)spell.Draw(e.from.Plan,start,target.Foot,u,reduceStoryMotion);
                    else if(e.cue==T.Cue.Support)battleStage.TacticalTechnique(SupportTechnique(e.from.Plan),target.Image,u,reduceStoryMotion);
                    if(e.cue==T.Cue.Rescue)battleStage.TacticalTechnique(CombatTechnique.DivineIntervention,target.Image,u,reduceStoryMotion);
                    if(e.cue==T.Cue.Cast)battleStage.TacticalTechnique(tactic==S.Fire?CombatTechnique.CallFireDown:CombatTechnique.SwordOfTruth,target.Image,u,reduceStoryMotion);
                    float rise=target.Foot.y+(spell?.169f:staffContact?.005f:.07f)+.09f*u;
                    // Keep the label off the instrument and away from the impact flash.
                    if(bubble)rise=meet.y-.093f+.032f*u;
                    RpgUi.Place(number,target.Foot.x-.106f,rise,target.Foot.x+.106f,rise+.065f);
                    number.gameObject.SetActive(bow||ministerBeam||bubble?heard:u>.36f);
                    if(saved)
                    {
                        RpgUi.Place(saved,screen.x-.12f,rise+.064f,screen.x+.092f,rise+.129f);
                        saved.gameObject.SetActive(u>.36f);
                    }
                    var point=Vector3.Lerp(start,end,travel?Mathf.SmoothStep(0,1,Mathf.Sin(Mathf.PI*u)*1.2f):0);
                    if(bubble&&travel){
                        float approach=u<=impact?u/impact:1-Mathf.InverseLerp(impact+.105f,1,u);
                        point=Vector3.Lerp(start,end,Mathf.SmoothStep(0,1,approach));
                    }
                    if(travelingRoll&&travel){
                        float approach=elapsed<.38f?Mathf.SmoothStep(0,1,elapsed/.38f):1-Mathf.SmoothStep(0,1,(elapsed-1.2f)/.75f);
                        point=Vector3.Lerp(start,end,approach);
                    }
                    if(e.from==t.Sword)point.y+=.08f*Mathf.Sin(Mathf.PI*2*Mathf.Min(.5f,u));
                    var frames=actor.Creature!=null?DarknessCreatureArt.Frames(actor.Creature,e.from.Pouncing?"Pounce":"Attack"):actor.Attack;
                    if(actor.Celestial)frames=battleStage.TacticalCelestialStrike(e.from.Power)??frames;
                    if(bow)
                    {
                        actor.Image.texture=BowPose(actor,volley,u);
                        FlyArrows(shafts,actor,target,u,volley,archaeologistEvade&&t.Correct&&!dodgeDamage,dodgeClip==ArchaeologistEvasion.Clip.PinnedHat,ward);
                    }
                    else if(ministerBeam)
                    {
                        int pose=ministerTiming.Frame(elapsed);
                        actor.Image.texture=frames[pose]??actor.Idle;
                        var aim=target.Image.rectTransform.position;
                        if(e.cue==T.Cue.Swing)aim+=target.Image.rectTransform.TransformVector(Vector3.up*target.Image.rectTransform.rect.height*.41f);
                        battleStage.DrawMinisterLight(elapsed,ministerTiming,pose,aim,reduceStoryMotion,actor.Image);
                    }
                    else if(spell)actor.Image.texture=actor.Idle;
                    else if(protect){point=Vector3.Lerp(start,screen,brace);actor.Image.texture=actor.Idle;}
                    else if(blade&&frames.Length==6){
                        // Frame 3 extends the blade. Hold it against the rim before recoil.
                        int pose=u<impact?Mathf.Min(2,(int)(u/impact*3)):u<.62f?3:u<.81f?4:5;
                        actor.Image.texture=frames[pose]??actor.Idle;
                    }
                    else if(e.cue!=T.Cue.Rebuke)actor.Image.texture=frames[Mathf.Min(frames.Length-1,(int)((travelingRoll?Mathf.Clamp01(elapsed/1.05f):u)*frames.Length))]??actor.Idle;
                    if(travelingRoll&&elapsed>1.05f&&actor.Idle.name=="BoardWarrior")
                        actor.Image.texture=ArchaeologistEvasion.LookBack((elapsed-1.05f)/.9f,actor.Idle);
                    float extension=Mathf.Min(Mathf.InverseLerp(.27f,.42f,u),1-Mathf.InverseLerp(.48f,.68f,u));
                    if(lash && extension>0)actor.Image.texture=frames[5];
                    Position(actor,point);
                    if(travelingRoll){
                        // Sort the moving visual with all combatants, not merely its attacker.
                        foreach(var entry in cast.OrderByDescending(pair=>pair.Value==target?rollPath.At(elapsed).y:pair.Value==actor?point.y:pair.Value.Foot.y))
                            entry.Value.Image.transform.SetAsLastSibling();
                    }
                    if(lash)
                    {
                        var aim=(guarded?defender:target).Image.rectTransform;
                        battleStage.TrackLash(actor.Image,aim,extension,reduceStoryMotion);
                    }
                    if(!bubble&&!dummyHit&&u>impact&&u<Mathf.Min(1,impact+.35f))
                    {
                        target.Image.color=e.text.Contains("−")?new Color(1,.53f,.43f):new Color(.7f,1,.9f);
                        if(!archaeologistEvade&&(!reaction||!t.Correct&&u>.57f)&&actor!=target&&e.to!=e.from&&e.text.Contains("−"))target.Image.texture=target.Hit[(int)(u*3)]??target.Idle;
                    }
                    if(warding){
                        float guard=Mathf.SmoothStep(0,1,Mathf.Min(u/.32f,(1-u)/.34f));
                        Position(target,Vector3.Lerp(target.Foot,meet,guard));
                        target.Image.texture=shamar?target.Attack[Mathf.Min(5,(int)(u*6))]:EliorClip("Catch",12)[Mathf.Min(11,(int)(u*12))];
                    }
                    elapsed+=Time.deltaTime;yield return null;
                }
                if(travelingRoll)target.Image.transform.SetSiblingIndex(rollLayer);
                if(ministerBeam)battleStage.ClearMinisterLight();
                if(canopy&&!bow)battleStage.EndShieldHazard();
                if(lightShield)Destroy(lightShield.gameObject);
                if(ward)Destroy(ward.gameObject);
                if(dodgeDust)Destroy(dodgeDust.gameObject);
                if(spell)Destroy(spell.gameObject);
                if(lash)battleStage.HideExtendedWhip();
                if(bow)foreach(var shaft in shafts)Destroy(shaft.gameObject);
                if(e.cue is T.Cue.Cast or T.Cue.Rescue or T.Cue.Support)battleStage.EndTacticalTechnique();
                if(guarded)
                {
                    Destroy(saved.gameObject);
                    defender.Image.color=Color.white;
                    if(absorbed.hp==0)
                    {
                        foreach(var pose in defender.Fall){defender.Image.texture=pose??defender.Idle;yield return new WaitForSeconds(.065f);}
                        defender.Image.gameObject.SetActive(false);defender.Shade.gameObject.SetActive(false);
                    }
                    Position(defender,defender.Foot);
                }
                Destroy(number.gameObject);Destroy(flash.gameObject);actor.Image.texture=actor.Idle;
                Position(actor,start);
                if(dummyHit)continue;
                target.Image.color=target.Tint;target.Image.texture=target.Idle;
                Position(target,target.Foot);
                if(target.captive==null&&e.hp<=0&&e.to.Id is not (1 or 2)&&!(IdolBearerFormation&&e.to==t.Foes[0]&&battleStage.TacticalFreedVillager))
                {
                    if(target.Creature!=null)prototypeAudio.PlayCreature(target.Creature,"Defeat");
                    for(int n=0;n<target.Fall.Length;n++){
                        for(float pause=0;pause<.065f;){
                            if(MenuIsOpen){yield return null;continue;}
                            target.Image.texture=reduceStoryMotion?target.Fall[target.Fall.Length-1]:target.Fall[n]??target.Idle;
                            if(target.Creature!=null)target.Image.color=new Color(1,1,1,1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.45f,1,(float)n/(target.Fall.Length-1))));
                            pause+=Time.deltaTime;yield return null;
                        }
                    }
                    target.Image.gameObject.SetActive(false);target.Shade.gameObject.SetActive(false);
                }
            }
            yield return LiberateFallen();
            if(t.Finished&&t.Won&&IdolBearerFormation&&battleStage.TacticalFreedVillager)
            {
                var bearer=cast[t.Foes[0]];
                bearer.Freed=true;
                bearer.Image.gameObject.SetActive(true);
                bearer.Shade.gameObject.SetActive(true);
                for(float elapsed=0;elapsed<.64f;)
                {
                    if(MenuIsOpen){yield return null;continue;}
                    float phase=elapsed/.64f;
                    bearer.Image.color=Color.Lerp(Color.white,new Color(.65f,.84f,1),Mathf.Sin(Mathf.PI*phase));
                    if(phase>=.5f){bearer.Image.texture=battleStage.TacticalFreedVillager;if(bearer.Light)bearer.Light.Identity=AngelicSpirit.Kind.Human;}
                    elapsed+=Time.deltaTime;
                    yield return null;
                }
                bearer.Image.texture=bearer.Idle=battleStage.TacticalFreedVillager;
                bearer.Image.color=Color.white;
            }
            if(!constructFighting&&!follow&&battle?.IsPickpocket==true&&!t.Finished&&battle.ThiefAction!=ThiefMove.None)
            {
                var thief=cast[t.Foes[0]];
                yield return battleStage.ThiefMotion(battle.ThiefAction,reduceStoryMotion,
                    ()=>{if(stolenItem.HasValue)battleStage.SetThiefItem(ItemArt(stolenItem.Value),thief.Image);},thief.Image,cast[t.Hero].Image,thief.Shade);
                if(battle.ThiefAction==ThiefMove.Fled)thief.Shade.gameObject.SetActive(false);
            }
            foreach(var angel in t.Friends.Skip(1).Where(x=>!x.Alive&&!t.Ghost(x)||t.Finished||battle?.ThiefAction==ThiefMove.Fled))
            {
                var f=cast[angel];
                if(!f.Image.gameObject.activeSelf)continue;
                if(f.Elior&&angel.Alive&&t.Guardian.Active)continue;
                yield return Depart(f.Image);
                f.Shade.gameObject.SetActive(false);
            }
            if(t.Finished)prototypeAudio.PlayOutcome(t.Won);
            playingMoves=false;
            if(logRelease&&!t.Finished){NewPhase();yield break;}
            if(!t.NeedQuestion&&!t.Finished){AdvanceTactics();yield break;}
            reviewing=true;DisplayTactics();
        }
        private void ReviewTactics()
        {
            var t=tactics;
            string result=!constructFighting?feedback:t.Finished?t.Won?$"Victory    +{t.Score} score    +{t.Silver} silver    ·    {t.Loot} loot roll":"Defeat":feedback;
            if(t.DefenseFaithEarned>0)result+="  ·  Defense +1 Faith";
            bool follow=t.FollowTarget?.Alive==true&&!t.Finished&&(t.ThrowFollow||t.Faith>=HeroOccupations.DoubleStrikeCost);
            if(currentLearning!=null){
                Action proceed=AdvanceTactics,decline=null;
                string label=t.Finished?"Finish":"Continue";
                if(follow){
                    label=t.ThrowFollow?"Whip":"Double Strike - "+HeroOccupations.DoubleStrikeCost;
                    proceed=()=>{
                        int before=t.Spent;
                        LogGenesis("skill-activation",t.ThrowFollow?"Whip":"Double Strike");
                        t.ResolveFollow(true);
                        if(!constructFighting){RecordFaithPaid(t.Spent-before);battle.SyncFormation(t);}
                        reviewing=false;StartCoroutine(PlayTactics(true));
                    };
                    decline=()=>{t.ResolveFollow(false);AdvanceTactics();};
                }
                CreateLearningReview(control,string.Join("; ",t.Events.Select(e=>Title(e.to)+" "+e.text)),proceed,label,decline,"Decline");
                return;
            }
            ManuscriptPage(control);
            var ribbon=InkArt(control,"row",.03f,.13f,.805f,.87f);
            ManuscriptMotion.Attach(this,ribbon.rectTransform,t.Correct?InkCue.Success:InkCue.Error);
            ShopText(control,ColorAnswerOutcome(result),.066f,.51f,.69f,.83f,22,RpgUi.Gold);
            ShopText(control,string.Join("   ·   ",t.Events.Select(e=>Title(e.to)+" "+e.text)),.066f,.15f,.69f,.51f,19,RpgUi.Ivory);
            if(follow)
            {
                PageButton(t.ThrowFollow?"Whip":"Double Strike · "+HeroOccupations.DoubleStrikeCost,control,.74f,.956f,()=>{
                    int before=t.Spent;
                    t.ResolveFollow(true);
                    if(!constructFighting){RecordFaithPaid(t.Spent-before);battle.SyncFormation(t);}
                    reviewing=false;StartCoroutine(PlayTactics(true));
                },.51f,.86f);
                PageButton("Decline",control,.74f,.956f,()=>{t.ResolveFollow(false);AdvanceTactics();},.14f,.49f);
                return;
            }
            PageButton(t.Finished?"Finish":"Continue",control,.74f,.956f,AdvanceTactics,.27f,.73f).Refresh(true);
        }
        private void AdvanceTactics()
        {
            if(!constructFighting&&battle?.IsPickpocket==true&&battle.ThiefAction==ThiefMove.Fled)
            {
                ClearFormation();
                StartCoroutine(EscapeToBoard(alreadyAnimated:true));
                return;
            }
            if(tactics.Finished){if(constructFighting)ReturnToConstruct();else FinishFormation();return;}
            readingExpanded=false;currentLearning=null;
            tactics.ResolveFollow(false);tactics.Next();NewPhase();
        }
    }
    public sealed partial class BattleStage
    {
        internal RectTransform CreateTacticalField()
        {
            ranks=new GameObject("Tactical formation",typeof(RectTransform));
            ranks.transform.SetParent(cards.transform,false);
            var panel=(RectTransform)ranks.transform;
            RpgUi.Place(panel,0,0,1,1);
            heroCardArt.gameObject.SetActive(false);enemyCardArt.gameObject.SetActive(false);
            foreach(var img in new[]{playerShade,foeShade,supportShade,heroAura,enemyAura})if(img)img.gameObject.SetActive(false);
            return panel;
        }
        internal void KnightContacts(RawImage shade)
        {
            shade.color=new Color(1,1,1,.62f);
            foreach(float side in new[]{-1f,1f})
            {
                var contact=Illustration(shade.transform,"Boot contact",contactShade);
                float x=.5f+side*.14f,y=.5f+side*.17f;
                RpgUi.Place(contact.rectTransform,x-.165f,y-.23f,x+.165f,y+.23f);
                contact.color=new Color(1,1,1,.87f);
            }
        }
        internal RawImage TacticalArt(string title,Texture texture)=>Illustration(ranks.transform,title,texture?texture:contactShade);
    }
}
