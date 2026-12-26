#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using T=InvisibleWars.TriviaBattle.Tactical;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        // Matched synthetic answers, fixed gear, no player data or map writes.
        public static void NeboTrials()
        {
            const BoardChapter chapter=BoardChapter.Wilderness;
            const int level=10,bossLevel=11,trials=128;
            foreach(HeroOccupation job in Enum.GetValues(typeof(HeroOccupation)))
            foreach(bool full in new[]{false,true})
            foreach(int priority in new[]{1,2,0})
            {
                int wins=0,losses=0,questions=0,lionDamage=0,totalDamage=0,broken=0,first=0,takedowns=0;
                int max=HeroOccupations.MaxHealth(job,level);
                int hp=full?max:Math.Max(1,(max*26+27)/54);
                for(int i=1;i<=trials;i++)
                {
                    // Both low bits clear gives the Lion and Unclean Spirit together.
                    int seed=4*i;
                    var run=new BoardRun(seed^bossLevel,chapter){SimulationLevel=level};
                    run.RestoreWilderness(new WildernessRace{worldFear=23,moses=true,pieces=15});
                    int faith=HeroOccupations.MaxFaith(job,level);
                    var boss=new TriviaBattle(true,54,hp,faith,job,bossLevel,FearSpecial.StormField,
                        FearSpecial.DreadBlade,FearSpecial.DarkGuard,FearSpecial.Renewal,FearSpecial.DreadCry);
                    boss.ConfigureFearRank(TriviaBattle.FearRank.ChapterBoss,FearSpecial.WaterWave,charges:true);
                    boss.AssignFearMoves(BasicEnemy.Warrior,chapter,seed);
                    boss.ConfigureHero(level,0,false,0);
                    boss.Inventory=new TreasureInventory();
                    boss.Inventory.Configure(level,job);
                    boss.RandomIndex=new System.Random(seed+8123).Next;
                    boss.WeaponUpgrade=3;
                    boss.ArmorUpgrade=4;
                    boss.StartTabletop(true,run,true);
                    var group=T.BossFormation(level,bossLevel,seed);
                    ApplyDarknessBoss(group,seed);
                    var t=new T(job,level,chapter,group,2,seed,new T.Balance(),hp,faith,run.Fear,3,4,
                        guardian:job==HeroOccupation.BibleScholar?run.Companion(level):null,
                        escort:job==HeroOccupation.ProdigalSon?run.DanielParty():null,
                        campaignBoss:boss,armorWear:4){Pack=boss.Inventory};
                    t.Foes[0].HP=t.Foes[0].Max=(boss.EnemyHealth*80+50)/100;
                    t.Connect(boss,run);
                    var offense=new System.Random(seed+30000);
                    var defense=new System.Random(seed+40000);
                    bool down=false;
                    for(int step=0;step<256&&!t.Finished;step++)
                    {
                        t.PrepareBook();
                        bool Ready(T.Skill s)=>t.Options().Contains(s)&&!t.Locked(s)&&t.Cost(s)<=t.Faith;
                        var action=T.Skill.Block;
                        if(!t.Defense)
                        {
                            t.Focus=t.OffensiveTarget(t.Foes[priority].Alive?t.Foes[priority]:t.Living.Last());
                            action=Ready(T.Skill.Power)?T.Skill.Power:Ready(T.Skill.Truth)?T.Skill.Truth:
                                Ready(T.Skill.Fire)?T.Skill.Fire:Ready(T.Skill.Darkness)?T.Skill.Darkness:
                                Ready(T.Skill.Flurry)?T.Skill.Flurry:T.Skill.Attack;
                        }
                        else if(t.NeedQuestion&&job==HeroOccupation.Minister&&Ready(T.Skill.Light))action=T.Skill.Light;
                        bool right=true;
                        if(t.NeedQuestion)
                        {
                            t.SetQuestion(action);
                            right=t.Defense?defense.Next(100)<70:offense.Next(100)<80;
                            t.Initiative.RecordAnswer(right,false,.5,1);
                        }
                        int before=t.Hero.HP;
                        t.Resolve(action,t.NeedQuestion?(t.Defense?4:3):1,right);
                        foreach(var e in t.Events.Where(e=>e.to==t.Hero))
                        {
                            int loss=Math.Max(0,before-e.hp);
                            totalDamage+=loss;
                            if(e.from==t.Foes[1])lionDamage+=loss;
                            before=e.hp;
                        }
                        if(!down&&t.Living.Count()<3){down=true;first+=t.Questions;takedowns++;}
                        t.ResolveFollow(false);
                        t.Next();
                    }
                    if(t.Won){wins++;questions+=t.Questions;}
                    else if(t.Finished)losses++;
                    if(t.Armor.HP==0)broken++;
                }
                Debug.Log($"NEBO {job} hp={hp}/{max} focus={priority} wins={wins} losses={losses} unfinished={trials-wins-losses} lion={lionDamage}/{totalDamage} armorBroken={broken} firstQ={first}/{takedowns} winQ={questions}/{wins}");
                if(wins+losses!=trials)throw new Exception("Nebo trials stalled");
            }
        }

        public IEnumerator SinaiTwinsCheck()
        {
            void Check(bool value,string label)
            {
                if(!value)throw new Exception("Sinai twins: "+label);
            }
            enabled=false;
            StopAllCoroutines();
            saveId=null;
            constructFighting=storyRunning=moving=false;
            storyPanel.SetActive(false);
            if(occupationBackdrop)occupationBackdrop.SetActive(false);
            boardPanel.SetActive(true);
            RestoreBoardRenderers();
            RefreshBattleFrames();
            Check(chapter==BoardChapter.Wilderness&&race!=null,"scene");
            race.moses=true;
            race.pieces=15;
            race.runners[0]=-1;
            race.hero=WildernessRace.Nebo;
            hero.position=spaces[race.hero].position;
            wildView.Refresh(race,hero.position,true);
            var boss=boardActors.transform.Find("Accuser Marker");
            Check(boss&&Vector3.Distance(boss.position,hero.position)<1.3f&&boss.position.x>hero.position.x+.7f,"summit marker");
            boardCamera.transform.position=new Vector3(hero.position.x,hero.position.y-1,-10);
            boardCamera.orthographicSize=3.5f;
            run.EscapeStep((BoardSpace)race.hero);
            boardPanel.SetActive(false);
            yield return null;
            yield return "Nebo";
            encounterSeed=11^4;
            StartBattle(null);
            Check(FormationSize==3&&!battle.TwinCaptors,"Accuser unchanged");
            yield return "Nebo-intro";
            BeginBattle();
            while(playingMoves)yield return null;
            var lion=tactics.Foes[1];
            Check(lion.Data.Creature=="RoaringLion","Nebo test lineup");
            // Stage a terminal hit to exercise the actual defeat handoff and reset prompt.
            tactics.Hero.HP=0;
            tactics.Finished=true;
            tactics.Events.Add((lion,tactics.Hero,"Devour −2 · Fallen",T.Cue.Attack,0,lion.Fear,tactics.Faith));
            battle.SyncFormation(tactics);
            FinishFormation();
            Check(boardDefeatPanel.activeInHierarchy&&!battlePanel.activeSelf&&
                defeatDetails.text.Contains("Roaring Lion")&&defeatTitleButton.gameObject.activeSelf,"battle defeat");
            yield return "Nebo-defeat";
            defeatRetry.onClick.Invoke();
            Check(resetConfirmation.activeInHierarchy,"retry confirmation");
            CancelReset();
            CloseExitMenu();
            ShowDefeat("Caught in a trap");
            Check(!defeatTitleButton.gameObject.activeSelf&&!defeatDetails.text.Contains("Lion"),"board defeat");
            yield return "Trap-defeat";
            boardDefeatPanel.SetActive(false);
            int index=0;
            foreach(HeroOccupation job in Enum.GetValues(typeof(HeroOccupation)))
            {
                CloseBattleView();
                battle=null;
                activeEncounter=null;
                occupation=job;
                encounterSeed=90210;
                run=new BoardRun(encounterSeed,chapter);
                run.SimulationLevel=10;
                campaignLoot=new CampaignLoot(job,new LootProgress{fightVouchers=99});
                treasures=new TreasureInventory();
                treasures.Configure(run.HeroLevel,job);
                race=new WildernessRace();
                race.hero=race.runners[0];
                hero.position=spaces[race.hero].position;
                boardCamera.transform.position=new Vector3(hero.position.x,hero.position.y,-10);
                wildView.Refresh(race,hero.position,true);
                wildMap.Bind(spaces,race,wildView.AscendingTrail);
                wildEnemy=0;
                wildReleased=wildWon=false;
                warriorHealth=HeroMaxHealth;
                warriorFaith=BoardMaxFaith;
                StartBattle(new BoardEncounter((BoardSpace)race.runners[0],WildFoes[0],4,FearSpecial.PincerStrike,false));
                Check(FormationSize==2&&battle.TwinCaptors,"contact");
                if(index==0)yield return "Twins-intro";
                int original=battle.EnemyHealth;
                BeginBattle();
                while(playingMoves)yield return null;
                var t=tactics;
                Check(t.TwinCaptors&&t.Foes.Count==2&&t.Foes.Sum(a=>a.Max)==original&&t.Tier==0,"formation");
                var spear=t.Foes[0];
                var shield=t.Foes[1];
                Check(spear.Power==FearSpecial.PincerStrike&&shield.Plan==T.Move.Protect,"opening plans");
                Check(cast[spear].Idle!=cast[shield].Idle&&cast[spear].Guard!=null&&cast[shield].Guard!=null,"art");
                Check(t.CanBind(spear)&&t.CanBind(shield),"Cast Out eligibility");
                battleStage.SetField(chapter,index%2!=0);
                SelectUnit(shield);
                Check(t.Focus==shield,"shield selection");
                SelectUnit(spear);
                Check(t.Focus==spear,"spear selection");
                foreach(var actor in t.Foes)
                {
                    var f=cast[actor];
                    Check(f.Attack.All(a=>a)&&f.Hit.All(a=>a)&&f.Fall.All(a=>a),"motion frames");
                    f.Guard.Tick(f.Image,f.Idle,.2f,false);
                    Check(f.Guard.Showing(f.Image.texture),"planted guard");
                    f.Guard.Tick(f.Image,f.Idle,.2f,true);
                    Check(f.Image.texture==f.Idle,"reduced motion");
                }
                yield return null;
                TacticalTick();
                yield return "Twins-"+job;
                // Interrupt the already announced combination, before its first strike.
                switch(index)
                {
                    case 0: shield.Stun=1;shield.Done=true;break;
                    case 1: shield.AngelicBinding=2;t.SyncChains();break;
                    case 2: shield.BanishTurns=2;shield.StoredGuard=shield.Guard;break;
                    case 3: spear.Stun=1;spear.Done=true;break;
                }
                if(index<4)
                {
                    t.First=true;
                    t.Defense=false;
                    t.Next();
                    Check((spear.Done||spear.Power==FearSpecial.None&&spear.Cost==0)&&
                        !shield.Pending&&spear.ProtectedBy==null,"combination interrupted "+job);
                }
                bool sawOne=false;
                bool showAction=index==0;
                for(int phase=0;phase<100&&!t.Finished;phase++)
                {
                    if(!t.Defense)t.Focus=index%2==0?t.Living.First():t.Living.Last();
                    Check(t.Pending.Sum(a=>a.Damage)<=5,"round cap");
                    t.PrepareBook();
                    var skill=t.Defense?T.Skill.Block:T.Skill.Attack;
                    if(t.NeedQuestion&&t.Defense&&job==HeroOccupation.Minister&&t.Options().Contains(T.Skill.Light)&&
                        t.Cost(T.Skill.Light)<=t.Faith)skill=T.Skill.Light;
                    if(t.NeedQuestion)t.SetQuestion(skill);
                    t.Resolve(skill,t.NeedQuestion?4:1,true);
                    battle.SyncFormation(t);
                    if(showAction&&t.NeedQuestion)
                    {
                        tactic=skill;
                        StartCoroutine(PlayTactics());
                        bool seen=false;
                        while(playingMoves)
                        {
                            if(!seen&&cast[spear].Attack.Contains(cast[spear].Image.texture))
                            {
                                seen=true;
                                yield return "Twins-strike";
                            }
                            yield return null;
                        }
                        reviewing=false;
                        showAction=false;
                    }
                    if(t.Living.Count()==1)
                    {
                        sawOne=true;
                        Check(!t.Finished&&!race.moses&&race.runners[0]>=0&&t.Silver==0,"early rescue");
                        Check(!t.Pending.Any(a=>a.Power==FearSpecial.PincerStrike||a.Plan==T.Move.Protect),"solo action");
                    }
                    t.Next();
                }
                Check(t.Won&&sawOne&&t.Loot==1&&t.Silver==1&&battle.Turn==BattleTurn.Victory,"victory "+job);
                Debug.Log($"PASS Sinai twins {job} HP {original}, {t.Round} rounds, {t.Hero.HP} HP remaining");
                int prior=run.Score;
                FinishFormation();
                Check(wildWon&&run.Score==prior+CampaignLoot.VictoryPoints(4),"single campaign reward");
                int startFrame=Time.frameCount;
                // BurstReward uses unscaled time, independent of capture framerate.
                float deadline=Time.realtimeSinceStartup+12;
                while(!wildReleased&&Time.realtimeSinceStartup<deadline)
                {
                    if(rewardPanel.activeSelf)
                    {
                        if(index==0)yield return "Twins-reward-"+rewardHeadline.text;
                        ContinueReward();
                    }
                    if(lootPanel.activeSelf)FinishLoot("Passed");
                    yield return null;
                }
                Check(wildReleased&&race.moses&&race.runners[0]==-1&&race.pieces==0,
                    $"rescue {job}, runner {race.runners[0]}, enemy {wildEnemy}, reward {rewardPanel.activeSelf}, pending {acknowledgeReward!=null}, menu {MenuIsOpen}, frames {Time.frameCount-startFrame}");
                Debug.Log($"PASS Sinai rescue {job} after {Time.frameCount-startFrame} frames");
                index++;
            }
        }

        // Presentation-only lap. Script contacts without resolving combat or writing rewards.
        public IEnumerator SinaiChaseReview()
        {
            if(GetComponent<AdventureRoads>().Count!=49 || spaces.Length!=46 || !adventureScenery.Find("TabletCamp"))
                throw new Exception("Sinai route or scenery missing");
            for(int i=0;i<40;i+=10)
            {
                int cut=WildernessRace.Step(i,true,true);
                if(cut!=40+i/10 || WildernessRace.Step(cut,true,false)!=i+4 ||
                   WildernessRace.Step(i+4,false,true)!=cut || WildernessRace.Step(cut,false,false)!=i ||
                   !WildernessRace.Meet(i,cut,cut,i) || WildernessRace.Meet(i,cut,i+2,i+1))
                    throw new Exception("Sinai shortcut or contact rule failed");
            }
            moving=true;
            race.hero=0;
            race.runners[0]=2;
            hero.position=spaces[0].position;
            wildView.Refresh(race,hero.position,false);
            adventureScenery.Reveal(run,nightTerrain,true);
            boardCamera.transform.position=new Vector3(0,0,-10);
            boardCamera.orthographicSize=10.55f;
            for(int i=0;i<195;i++)
            {
                wildView.Ambience(false,hero.position,0);
                yield return i==182?"Sinai-Storm":null;
            }
            for(int i=0;i<60;i++)
            {
                float z=Mathf.SmoothStep(0,1,i/59f);
                boardCamera.orthographicSize=Mathf.Lerp(10.55f,4.45f,z);
                FollowWilderness(false);
                wildView.Ambience(false,hero.position,0);
                yield return null;
            }
            yield return "Sinai-Fork";
            // All four cuts in a continuous circuit, then the outer road to Struck Rock.
            for(int beat=0;beat<42;beat++)
            {
                int from=race.hero;
                int to=WildernessRace.Step(from,true,beat<32);
                var before=(int[])race.runners.Clone();
                for(int i=0;i<before.Length;i++)
                    if(before[i]>=0)race.runners[i]=WildernessRace.Step(before[i],i==0,false);
                int calf=WildernessRace.CalfPath[race.calf];
                race.calf=(race.calf+1)%6;
                race.hero=to;
                var walk=WildBeat(from,to,before,calf);
                var last=hero.position;
                while(walk.MoveNext())
                {
                    if(Vector3.Distance(hero.position,last)>.082f)throw new Exception("Sinai walk skipped");
                    last=hero.position;
                    FollowWilderness(false);
                    wildView.Ambience(false,hero.position,0);
                    yield return null;
                }
                if(hero.position!=spaces[to].position)throw new Exception("Sinai landing failed");
                if(beat==0)yield return "Sinai-Shortcut";
                if(beat==31&&race.hero!=0)throw new Exception("Sinai lap failed");
            }
            if(race.hero!=10)throw new Exception("Missed Struck Rock");
            race.moses=true;race.pieces=15;race.runners[0]=-1;
            wildView.Refresh(race,hero.position,false);
            var ascent=boardActors.MoveHero(spaces[WildernessRace.Nebo].position,wildView.AscendingTrail);
            while(ascent.MoveNext())
            {
                FollowWilderness(false);
                wildView.Ambience(false,hero.position,0);
                yield return null;
            }
            if(!race.ExitOpen||hero.position!=spaces[WildernessRace.Nebo].position)throw new Exception("Escort failed");
            yield return "Sinai-Nebo";
            wildView.Ambience(true,hero.position,0);
            Debug.Log("Sinai PASS: four shortcuts, contact rules, lap, outer road, staged escort and Nebo landing.");
        }
    }
}
#endif
