#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        // Isolated visual fixtures. Never submit or award an answer in the campaign.
        private IEnumerator CheckManuscriptMotion()
        {
            bool saved=reduceStoryMotion;
            if(LayoutKey!="CombatLayout.v1.InventoryQA")throw new Exception("Use the isolated review layout");
            try
            {
                saveId=null;
                occupationBackdrop?.SetActive(false);
                layout=new LayoutSettings();
                reduceStoryMotion=false;
                reviewHero=HeroOccupation.Minister;
                testSeed=42;
                ReviewFormation(2);
                if(tactics.Defense)tactics.Next();
                NewPhase();
                var focus=tactics.Focus;
                int faith=tactics.Faith;
                var card=Resources.LoadAll<BibleQuestionBank>(string.Empty).SelectMany(b=>b.GetReviewedQuestions())
                    .First(q=>q.Format==QuestionFormat.MultipleChoice&&q.ScriptureReference=="Genesis 10:25");
                var seen=new System.Collections.Generic.HashSet<InkCue>();
                void Observe(Transform parent)
                {
                    foreach(var art in parent.GetComponentsInChildren<ManuscriptMotion>())
                    {
                        if(art.raycastTarget||!art.GetComponent<LayoutElement>().ignoreLayout)
                            throw new Exception("Interactive decoration "+art.Cue);
                        if(art.Progress>0&&art.Progress<1)seen.Add(art.Cue);
                        if(reduceStoryMotion&&art.Progress!=1)throw new Exception("Reduced motion "+art.Cue);
                    }
                }
                void Review(bool correct)
                {
                    cardQuestion=null;
                    timed=null;
                    var attempt=ReviewAttempt(card,correct?"correct":"incorrect",out _);
                    CaptureLearning(card,attempt);
                    reviewing=true;
                    DisplayTactics();
                }
                void Question()
                {
                    reviewing=false;
                    currentLearning=null;
                    readingExpanded=false;
                    cardQuestion=card;
                    timed=new TriviaAttempt(card);
                    clock=0;
                    timed.StartTimer(0);
                    DisplayTactics();
                }
                void Point(ManuscriptButton button)
                {
                    button.OnPointerEnter(new PointerEventData(EventSystem.current));
                    button.GetComponent<CommandHover>().OnPointerEnter(null);
                }
                ManuscriptButton Skill()=>flyout.GetComponentsInChildren<ManuscriptButton>().Single(b=>b.name=="Cast Out");
                for(int frame=0;frame<210;frame++)
                {
                    switch(frame)
                    {
                        case 18:ToggleList("Skills");break;
                        case 38:Point(Skill());break;
                        case 68:
                            Skill().onClick.Invoke();
                            if(flyout||tactic==Basic||tactics.Focus!=focus||tactics.Faith!=faith)
                                throw new Exception("Animated selection changed focus or spent Faith");
                            break;
                        case 86:Question();break;
                        case 124:Review(true);break;
                        case 170:Review(false);break;
                    }
                    Observe(layoutScreen);
                    yield return frame;
                }
                foreach(InkCue cue in Enum.GetValues(typeof(InkCue)))
                    if(!seen.Contains(cue))throw new Exception("Missing manuscript cue "+cue);
                reduceStoryMotion=true;
                NewPhase();
                ToggleList("Skills");Point(Skill());Observe(layoutScreen);
                if(!flyHint.gameObject.activeSelf||Skill().image.sprite!=InkSprite("row-selected"))
                    throw new Exception("Missing reduced-motion hover");
                CloseFlyout();
                Question();Observe(layoutScreen);
                var answers=control.GetComponentsInChildren<ManuscriptButton>();
                if(answers.Length<2||answers.Any(b=>!b.interactable))throw new Exception("Answers need animation to enable");
                Review(true);Observe(layoutScreen);
                Review(false);Observe(layoutScreen);
                if(!control.GetComponentInChildren<ScrollRect>())throw new Exception("Missing reduced-motion reading");
                Debug.Log("PASS six manuscript cues, nonblocking visuals, selection and reduced-motion final states");
            }
            finally{reduceStoryMotion=saved;}
        }
    }
}
#endif
