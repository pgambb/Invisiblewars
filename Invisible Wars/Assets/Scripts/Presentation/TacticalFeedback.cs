using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
using T=InvisibleWars.TriviaBattle.Tactical;
using C=InvisibleWars.CombatTechnique;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        internal IEnumerator TacticalSheet(string sheet,RawImage unit,bool reduced)=>
            PlayActivation(sheet,false,reduced,.60f,unit:unit);

        internal void TacticalTechnique(C cue,RawImage unit,float progress,bool reduced)
        {
            techniqueEffects.SetAsLastSibling();
            AnimateTechnique(cue,unit.rectTransform,progress,reduced:reduced);
        }
        internal void EndTacticalTechnique()=>techniqueEffects.gameObject.SetActive(false);
    }

    public sealed partial class BoardPrototypeController
    {
        // Instant abilities must never advance the round or stall an open question.
        private RectTransform instantNotice;
        private void InstantCue(T.Unit target,string label,C sound,string sheet=null)
        {
            if(target==null||!cast.TryGetValue(target,out var figure)||!figure.Image)return;
            prototypeAudio.PlayTechnique(sound);
            if(instantNotice)Destroy(instantNotice.gameObject);
            var notice=instantNotice=GearPanel(theater,"Activation",0,0,1,1,Color.clear);
            var point=figure.Foot;
            float x=Mathf.Clamp(point.x,.145f,.855f);
            var caption=GearPanel(notice,"Ability",x-.14f,point.y-.065f,x+.14f,point.y-.009f,Coffee);
            RpgUi.Frame(caption,Brass);
            ShopText(caption,label,.02f,0,.98f,1,22,RpgUi.Gold);
            var icon=Stamp(notice,Resources.Load<Texture2D>("AbilityEffects/"+(sheet??"CrossReference")),0,0,1,1);
            foreach(var graphic in notice.GetComponentsInChildren<Graphic>())graphic.raycastTarget=false;
            StartCoroutine(FlashActivation(notice,icon,point));
        }

        private IEnumerator FlashActivation(RectTransform notice,RawImage icon,Vector3 point)
        {
            for(float elapsed=0;elapsed<1.25f&&notice&&!playingMoves;)
            {
                float half=.17f*point.z,wide=half*theater.rect.height/Mathf.Max(1,theater.rect.width);
                RpgUi.Place(icon.rectTransform,point.x-wide,point.y-.04f,point.x+wide,point.y+2*half-.04f);
                var frame=reduceStoryMotion?18:Mathf.Min(29,(int)(elapsed*40));
                icon.uvRect=new Rect(frame%6/6f,(4-frame/6)/5f,1f/6,1f/5);
                icon.color=new Color(1,1,1,Mathf.Clamp01((.8f-elapsed)*5));
                yield return null;
                if(!MenuIsOpen)elapsed+=Time.captureDeltaTime>0?Time.captureDeltaTime:Time.unscaledDeltaTime;
            }
            if(notice)Destroy(notice.gameObject);
        }

        private IEnumerator PlayCommandCue()
        {
            var t=tactics;
            var hero=cast[t.Hero].Image;
            var foe=cast[t.Focus].Image;
            if(tactic==S.Rebuke)
            {
                bool landed=t.Rebuke is T.RebukeResult.Applied or T.RebukeResult.Interrupted;
                var banner=GearPanel(layoutScreen,"Rebuke result",.285f,.095f,.715f,.174f,Coffee);
                RpgUi.Frame(banner,Brass);
                string outcome=t.Label(tactic)+" · "+t.RebukeText;
                ShopText(banner,outcome,.015f,0,.985f,1,29,landed?CyanFaith:new Color32(255,155,113,255));
                feedback+="  ·  "+outcome;
                yield return battleStage.CastRebuke(landed,reduceStoryMotion,hero,foe);
                if(landed)prototypeAudio.PlayTechnique(C.ScripturalRebuke);
                Destroy(banner.gameObject);
            }
            else if(tactic!=Basic&&tactic!=S.FaultLine)
            {
                bool self=t.Defense||tactic is S.Discern or S.DiscernII or S.Prayer or S.Offer or S.Team or S.Triple;
                string sheet=tactic switch{
                    S.Discern or S.DiscernII=>"Discernment",S.Survey=>"GuidedSurvey",
                    S.Expose or S.ExposeII=>"ExposeWeakness",S.Prayer=>"HealingPrayer",
                    S.Darkness=>"RebukeDarkness",S.Drive=>"DrivingStrike",S.Offer=>"Offering",
                    S.Throw=>"ImprovisedWeapon",S.Dodge=>"Dodge",S.Parry or S.Counter=>"Riposte",
                    S.Disrupt=>"FaultLine",_=>null};
                C sound=tactic switch{
                    S.Truth or S.Power=>C.SwordOfTruth,S.Fire=>C.CallFireDown,
                    S.Trap or S.Survey or S.Throw or S.Expose or S.ExposeII or S.Dodge=>C.Fieldcraft,
                    S.Light or S.Bearer=>C.ShieldOfFaith,
                    S.Reinforced=>occupation==HeroOccupation.BibleScholar?C.SteadyMind:C.ShieldOfFaith,
                    S.Prayer or S.Offer or S.Darkness=>C.DivineIntervention,
                    S.Discern or S.DiscernII=>C.SteadyMind,_=>C.DoubleStrike};
                prototypeAudio.PlayTechnique(sound,casting:tactic is S.Fire or S.Truth);
                var target=self?hero:foe;
                if(sheet!=null)yield return battleStage.TacticalSheet(sheet,target,reduceStoryMotion);
                else if(tactic is not (S.Fire or S.Truth)||!t.Correct)
                {
                    for(float u=0;u<1;){
                        battleStage.TacticalTechnique(sound,target,u,reduceStoryMotion);
                        yield return null;
                        if(!MenuIsOpen)u+=Time.unscaledDeltaTime/.55f;
                    }
                    battleStage.EndTacticalTechnique();
                }
            }
            if(t.Correct&&!t.Defense&&t.Book.LastGiftHealing>0)
            {
                feedback+="  ·  Gift healed "+t.Book.LastGiftHealing+" HP";
                prototypeAudio.PlayTechnique(C.DivineIntervention);
                yield return battleStage.TacticalSheet("HealingPrayer",hero,reduceStoryMotion);
            }
            var advanced=t.Book.ActivatedAdvancedSkill;
            if(advanced!=AdvancedSkill.None)
            {
                feedback+="  ·  "+t.Book.LastAdvancedEffect;
                if(tactic is not (S.Offer or S.Drive or S.Throw)){
                    prototypeAudio.PlayTechnique(C.SteadyMind);
                    yield return battleStage.TacticalSheet(advanced.ToString(),advanced==AdvancedSkill.CrossReference?hero:foe,reduceStoryMotion);
                }
            }
        }
    }
}
