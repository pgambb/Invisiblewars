using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private WildernessRace race;
        private WildernessView wildView;
        private WildernessMap wildMap;
        private bool neboChoice;
        private bool wildChoosing, wildBusy, wildReleased, wildWon;
        private int wildChoice, wildEnemy = -1;
        private bool? terrainProvision;
        private static readonly string[] WildNames = {"Moses", "Tablet Keeper", "Spring Runner", "Serpent Lookout",
            "Grape Porter", "Sandal Runner", "Striped Shield"};
        private static readonly BasicEnemy[] WildFoes = {BasicEnemy.Warrior,BasicEnemy.Hewer,BasicEnemy.FalseGuide,
            BasicEnemy.RavineAmbusher,BasicEnemy.CampInfiltrator,BasicEnemy.PossessedScout,BasicEnemy.ArmedInfiltrator};
        internal static string WildRunnerArt(BasicEnemy foe) => foe==WildFoes[0] ? "WildCaptors" : "WildRunner"+System.Array.IndexOf(WildFoes,foe);
        private static string WildName(int i)=> i==0 ? "The Twin Captors" : i>=0 && i<WildNames.Length ? WildNames[i] : "Camp runner";

        private void ResetWilderness()
        {
            race = new WildernessRace();
            wildBusy = wildChoosing = neboChoice = false;
            wildEnemy = -1;
            race.ReplaceOrdinaryRunners();
            run.RestoreWilderness(race);
            hero.position = spaces[race.hero].position;
            if(wildView == null)prototypeArt.AnchorDice(boardCamera.transform);
            if(wildView != null) Destroy(wildView.gameObject);
            var root = new GameObject("Wilderness race");
            root.transform.SetParent(transform,false);
            wildView = root.AddComponent<WildernessView>();
            wildView.Initialize(spaces,race,font);
            wildView.Refresh(race,hero.position,reduceStoryMotion);
            foreach(var name in new[]{"Treasure Art","Inn Art"})
            {
                var prop=spaces.Select(x=>x.Find(name)).FirstOrDefault(x=>x!=null);
                if(prop!=null)prop.gameObject.SetActive(false);
            }
            if (wildMap == null)
            {
                var map = new GameObject("Wilderness route map",typeof(RectTransform),typeof(CanvasRenderer));
                var rect = (RectTransform)map.transform;
                rect.SetParent(boardPanel.transform.parent,false);
                rect.anchorMin = new Vector2(.014f,.78f);
                rect.anchorMax = new Vector2(.165f,.975f);
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                wildMap = map.AddComponent<WildernessMap>();
                rect.SetSiblingIndex(boardPanel.transform.GetSiblingIndex()+1);
            }
            wildMap.Bind(spaces,race,wildView.AscendingTrail);
            FollowWilderness(true);
        }

        private void FollowWilderness(bool snap)
        {
            float halfY=boardCamera.orthographicSize, halfX=halfY*boardCamera.aspect;
            halfY=Mathf.Min(halfY,Mathf.Min(10.63f,18.9f/boardCamera.aspect));
            boardCamera.orthographicSize=halfY;
            halfX=halfY*boardCamera.aspect;
            float x=Mathf.Max(0,18.9f-halfX), y=Mathf.Max(0,10.63f-halfY);
            Vector3 focus = hero.position;
            if (wildChoosing && race.hero<40 && race.hero%10==0)
                focus = Vector3.Lerp(focus, spaces[race.hero+4].position, .38f);
            focus = mapCameraCenter ?? focus;
            snap |= mapCameraCenter.HasValue;
            var target=new Vector3(Mathf.Clamp(focus.x,-x,x),Mathf.Clamp(focus.y,-y,y),boardCamera.transform.position.z);
            var p=boardCamera.transform.position;
            if(reduceStoryMotion && !snap && Mathf.Abs(target.x-p.x)<1.4f && Mathf.Abs(target.y-p.y)<.8f)return;
            boardCamera.transform.position=snap?target:Vector3.Lerp(p,target,1-Mathf.Exp(-8*Time.unscaledDeltaTime));
        }
        private void UpdateWildView()
        {
            bool onBoard=boardPanel.activeInHierarchy && !storyRunning && !MenuIsOpen;
            if(wildMap!=null)wildMap.gameObject.SetActive(onBoard);
            if(wildView==null || !onBoard)return;
            adventureScenery.Reveal(run,nightTerrain,true);
            FollowWilderness(false);
            wildView.Ambience(reduceStoryMotion,hero.position,prototypeAudio.MusicMuted ? 0f : prototypeAudio.MusicVolume);
            locationLabel.gameObject.SetActive(true);
            locationLabel.text=(race.hero>=44?"Nebo":spaces[race.hero].name)+"   |   Map "+race.Pieces+"/4   |   "+(race.moses?race.ExitOpen?"Nebo via Struck Rock":"Moses beside you":"Moses: gold diamond");
        }

        private void WildControls()
        {
            upperButton.gameObject.SetActive(wildChoosing);
            lowerButton.gameObject.SetActive(wildChoosing);
            upperButton.GetComponentInChildren<TMP_Text>(true).text=neboChoice?"Ascend to Nebo":"Outer road";
            lowerButton.GetComponentInChildren<TMP_Text>(true).text=neboChoice?"Stay on circuit":"Shortcut";
            rollButton.gameObject.SetActive(!wildChoosing);
            rollButton.interactable=!moving && !wildBusy && battle==null;
        }

        private IEnumerator RunWilderness(int die,int bonus,float? held,bool stationary=false)
        {
            if(wildBusy)yield break;
            var currentRace = race;
            run.BeginWildernessRoll();
            wildBusy=moving=true;
            int pieces=race.Pieces,modifier=race.nextMove;
            int steps=stationary ? 0 : Mathf.Max(1,die+bonus+pieces+modifier);
            if (!stationary) race.nextMove=0;
            var random=new System.Random(unchecked(encounterSeed+race.turns*7919));
            int[] allowances=race.runners.Select((n,i)=>i==0 ? 5-pieces/2 : random.Next(1,7)).ToArray();
            string roll="Roll "+die+"  + map "+pieces+(modifier!=0?"  terrain "+modifier:"")+"  = "+steps;
            if(stationary) roll="Made one Holy Oil. The runners advance.";
            message.text=roll;
            UpdateControls();
            if (!stationary) yield return prototypeArt.RollDice(die,0,reduceStoryMotion,()=>message.text=roll,held);
            bool encountered=false,recovery=false;
            string feedback="";
            for(int beat=0;beat<Mathf.Max(steps,allowances.Max()) || steps>0;beat++)
            {
                while(MenuIsOpen)yield return null;
                int from=race.hero, to=from;
                if(steps>0)
                {
                    if(race.ExitOpen && from==10)
                    {
                        neboChoice=wildChoosing=true;wildChoice=-1;
                        message.text="The trail beside the spring is open.";
                        WildControls();EventSystem.current?.SetSelectedGameObject(upperButton.gameObject);
                        while(wildChoice<0 || MenuIsOpen)yield return null;
                        neboChoice=wildChoosing=false;WildControls();
                        if(wildChoice==0){yield return EnterNebo();yield break;}
                    }
                    bool cut=false;
                    if(from<40 && from%10==0)
                    {
                        wildChoice=-1;wildChoosing=true;
                        message.text="Choose a road   |   "+steps+" steps left";
                        boardPath.SetRoute((BoardSpace)from,true,-1);
                        WildControls();
                        if (from == 0)
                        {
                            FollowWilderness(true);
                            string Road(int node) => node == 40 ? "shortcut" : node >= 1 && node <= 4 ? "outer road" : "fork";
                            int nearby = System.Array.FindIndex(race.runners, 1, pos => pos == 40 || pos >= 1 && pos <= 4);
                            message.text = $"Calf: {Road(WildernessRace.CalfPath[race.calf])}" +
                                (nearby < 0 ? "" : $"  |  {WildName(nearby)} on the {Road(race.runners[nearby])}") + $"  |  {steps} steps";
                        }
                        EventSystem.current?.SetSelectedGameObject(upperButton.gameObject);
                        while(wildChoice<0 || MenuIsOpen)yield return null;
                        cut=wildChoice==1;wildChoosing=false;WildControls();message.text=roll;
                    }
                    to=WildernessRace.Step(from,true,cut);
                    steps--;
                }
                int[] before=(int[])race.runners.Clone();
                for(int i=0;i<before.Length;i++)
                    if(before[i]>=0 && beat<allowances[i])
                        race.runners[i]=WildernessRace.Step(before[i],i==0,random.Next(3)==0);
                int hit=-1;
                for (int i=0;i<before.Length;i++)
                {
                    if (before[i]<0 || !WildernessRace.Meet(from,to,before[i],race.runners[i])) continue;
                    race.runners[i]=to;
                    allowances[i]=0;
                    if (hit<0) hit=i;
                }
                int oldCalf=WildernessRace.CalfPath[race.calf];
                if(beat<3)race.calf=(race.calf+1)%6;
                race.hero=to;
                wildMap.SetVerticesDirty();
                if(to!=from){run.EscapeStep((BoardSpace)to);boardPath.SetRoute((BoardSpace)to,false,-1);}
                yield return WildBeat(from,to,before,oldCalf);
                recovery|=to!=from && wildView.IsRecovery(to);
                if(!encountered)
                {
                    if(hit>=0)
                    {
                        encountered=true;steps=0;
                        wildEnemy=hit;
                        wildReleased=wildWon=false;
                        moving=false;
                        if (hit==0) yield return wildView.LowerMoses(hero.position,reduceStoryMotion);
                        StartBattle(new BoardEncounter((BoardSpace)to,WildFoes[hit],hit == 0 ? 4 : hit == 1 && run.HeroLevel >= 5 ? 5 :
                            BoardEncounters.LevelForRoll(BoardChapter.Wilderness, new System.Random(encounterSeed ^ (hit * 397)).Next(100)),
                            hit==0?FearSpecial.PincerStrike:hit%2==0?FearSpecial.CounterStrike:FearSpecial.Intimidation,false));
                        while(!wildReleased && race==currentRace)yield return null;
                        if(race!=currentRace)yield break;
                        moving=true;
                        feedback=wildWon ? WildName(hit)+" freed." : "Passed the runners.";
                        if(wildWon && hit==0){
                            feedback="Moses is free. He runs beside you.";
                            yield return wildView.Rescue(hero.position,reduceStoryMotion);
                        }
                        if (wildWon && hit >= 1 && hit <= 4)
                        {
                            SignalDiscovery();
                            feedback += " Map segment recovered!";
                        }
                        wildEnemy=-1;
                        wildView.Refresh(race,hero.position,reduceStoryMotion);
                    }
                }
                if(to!=from && WildernessRace.Meet(from,to,oldCalf,WildernessRace.CalfPath[race.calf]))
                {steps=0;feedback+=" The molten calf cuts off your run.";}
                if(steps==0 && beat+1>=allowances.Max())break;
            }
            if(!stationary && wildView.IsSnake(race.hero))yield return WildTerrainQuestion(false);
            if(recovery)yield return WildTerrainQuestion(true);
            race.ReplaceOrdinaryRunners();
            wildMap.SetVerticesDirty();
            race.turns++;
            run.CompleteBoardMove();
            race.worldFear = run.Fear;
            wildView.Refresh(race,hero.position,reduceStoryMotion);
            wildBusy=moving=false;
            message.text=(feedback+" "+(race.ExitOpen?"Escort Moses to the Struck Rock fork for Nebo.":"Roll to continue.")).Trim();
            if(race.nextMove!=0)message.text+=" Next roll "+(race.nextMove>0?"+":"")+race.nextMove+".";
            UpdateControls();EventSystem.current?.SetSelectedGameObject(rollButton.gameObject);
        }

        private IEnumerator WildBeat(int from,int to,int[] previous,int oldCalf)
        {
            IEnumerator walk=from==to?null:boardActors.MoveHero(spaces[to].position);
            float elapsed=0;
            do
            {
                while(MenuIsOpen)yield return null;
                bool walking=walk!=null && walk.MoveNext();
                elapsed+=BoardActors.MapWalkDelta;
                float t=walk==null?Mathf.Clamp01(elapsed/.65f):walking?boardActors.WalkProgress:1;
                wildView.Pose(race,previous,oldCalf,t,reduceStoryMotion,hero.position);
                if(!walking && t>=1)break;
                yield return null;
            }while(true);
        }

        private void FinishWildEncounter(string result)
        {
            if(wildEnemy>=0 && wildWon)
            {
                race.runners[wildEnemy]=-1;
                if(wildEnemy==0)race.moses=true;
                else if(wildEnemy<=4)race.pieces |= 1<<(wildEnemy-1);
            }
            wildMap.SetVerticesDirty();
            boardPanel.SetActive(true);message.text=result;
            wildReleased=true;
        }

        private IEnumerator WildTerrainQuestion(bool spring)
        {
            var available=boardFallbackQuestions.Where(q=>!q.IsOrdered && q.Difficulty==QuestionDifficulty.Easy && !QuestionHistory.Seen(usedQuestions, q)
                && q.Choices.Count>=2).ToArray();
            if(available.Length==0)available=archiveQuestions.Where(q=>!q.IsOrdered && !QuestionHistory.Seen(usedQuestions, q)&&q.Choices.Count>=2).ToArray();
            if(available.Length==0)yield break;
            var q=available[Random.Range(0,available.Length)];
            QuestionHistory.Record(usedQuestions, q);
            terrainProvision = spring;
            nextQuestionSeconds = 12;
            OpenQuestion(q);
            while (terrainProvision.HasValue) yield return null;
        }

        private string ResolveTerrainAnswer(bool spring, bool correct)
        {
            if (spring && correct)
            {
                warriorHealth = Mathf.Min(HeroMaxHealth,warriorHealth+2);
                warriorFaith = Mathf.Min(BoardMaxFaith,warriorFaith+2);
                race.nextMove++;
                return "+2 HP, +2 Faith, +1 movement.";
            }
            if (spring) return "The provision passes.";
            if (correct) return "Safe passage.";
            race.nextMove--;
            return "Next roll -1 movement.";
        }

        private IEnumerator EnterNebo()
        {
            message.text="The map is whole. Escort Moses to Mount Nebo.";
            yield return boardActors.MoveHero(spaces[WildernessRace.Nebo].position,wildView.AscendingTrail);
            race.hero=WildernessRace.Nebo;run.EscapeStep((BoardSpace)WildernessRace.Nebo);
            wildMap.SetVerticesDirty();wildView.Refresh(race,hero.position,reduceStoryMotion);
            wildBusy=moving=false;StartBattle(null);
        }
    }
}