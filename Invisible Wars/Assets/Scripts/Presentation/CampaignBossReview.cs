#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
namespace InvisibleWars {
    public sealed partial class BoardPrototypeController {
        private IEnumerator CampaignMigrationCheck()
        {
            Time.captureFramerate=30;
            void Check(bool valid,string label){if(!valid)throw new Exception("Campaign migration: "+label);}
            void Open(BoardEncounter encounter)
            {
                if(tactics!=null)ClearFormation();
                CloseBattleView();battle=null;activeEncounter=null;
                warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;
                StartBattle(encounter);
                if(enemyIntroPanel.activeSelf)BeginBattle();
                Check(tactics!=null&&!battlePanel.activeSelf,"legacy controls entered");
            }
            saveId=null;constructFighting=false;occupation=HeroOccupation.Minister;chapter=BoardChapter.Genesis;
            occupationBackdrop.SetActive(false);race=null;crossingSpirit=-1;
            run=new BoardRun(90210,chapter);run.SimulationLevel=6;
            Open(run.Encounters.All.First(e=>!e.Defeated));
            var t=tactics;var foe=t.Foes[0];
            while(playingMoves)yield return null;
            t.Defense=false;t.NeedQuestion=true;tactic=S.Attack;
            t.SetQuestion(tactic);t.Resolve(tactic,2,true);
            StartCoroutine(PlayTactics());
            bool lit=false;
            while(playingMoves)
            {
                bool beam=battleStage.MinisterLightVisible;
                if(beam&&!lit){lit=true;yield return "migration-minister-beam";}
                else yield return null;
            }
            Check(lit,"Minister beam not presented");
            foreach(var power in new[]{FearSpecial.None,FearSpecial.ChillingRain})
            {
            t.Defense=true;t.NeedQuestion=true;t.Correct=true;tactic=power==FearSpecial.None?S.Light:S.Reinforced;foe.Plan=T.Move.Strike;
            foe.Power=power;
            t.Events.Clear();t.Events.Add((foe,t.Hero,"Blocked · 0",T.Cue.Block,t.Hero.HP,foe.Fear,t.Faith));
            StartCoroutine(PlayTactics());
            bool shield=false;
            while(playingMoves)
            {
                var ward=cast[t.Hero].Image.transform.Find("Minister light shield");
                if(ward&&!shield&&ward.localScale.x>=1&&cast[t.Hero].Image.texture==(power==FearSpecial.None?cast[t.Hero].Attack[8]:cast[t.Hero].Shelter[4]))
                {
                    var rect=(RectTransform)ward;
                    Check(power==FearSpecial.None?rect.anchorMin.x>.8f:rect.anchorMin.y>.8f,"Minister ward direction");
                    shield=true;yield return power==FearSpecial.None?"migration-minister-shield":"migration-minister-overhead";
                }
                else yield return null;
            }
            Check(shield,"Minister shield not presented");
            }
            occupation=HeroOccupation.ProdigalSon;
            Check(run.Idol.RaiseForPlaytest(run),"idol fixture");
            Open(run.Idol.Bearer);
            t=tactics;t.Defense=false;t.NeedQuestion=true;t.PrepareBook();
            Check(t.Foes.Count==1&&t.Focus.Data.Rank==1&&Title(t.Focus)=="Idol Bearer"&&t.Options().Contains(S.Flurry),"Idol Bearer formation or Flurry");
            int oil=treasures.Count(Treasure.HolyOil);
            Check(treasures.TryAdd(Treasure.HolyOil)&&UseBlocked(Treasure.HolyOil)=="","Holy Oil tactical eligibility");
            int strike=t.Strike(2,S.Attack);
            ApplyBattleTreasure(Treasure.HolyOil);
            Check(t.Book.BlessedAttacks&&t.Strike(2,S.Attack)==strike+1&&treasures.Count(Treasure.HolyOil)==oil,"Holy Oil tactical effect");
            yield return "migration-idol-bearer";
            run.Idol.Shatter();run.RaiseAltar();
            swarmOpponent=new BoardEncounter(run.Position,BasicEnemy.Warrior,1,FearSpecial.None,false);
            Open(swarmOpponent);
            t=tactics;
            Check(t.Siege&&t.Foes.Count==3&&t.Foes.All(x=>x.HP==4),"siege formation and spirit health");
            for(int i=0;i<4&&!t.Defense;i++){t.Resolve(S.Attack,1,false);t.Next();}
            Check(t.Defense,"siege defense was never reached");
            var before=t.Questions;t.Resolve(S.Block,3,true);
            Check(t.Questions==before+1&&run.AltarHp<=12,"siege shared defense resolution");
            yield return "migration-altar-siege";
            pendingThief=new BoardEncounter(run.Position,BasicEnemy.RopeCutter,3,FearSpecial.CutTheSeconds,false);
            Open(pendingThief);
            t=tactics;
            Check(t.Book.IsPickpocket&&t.Focus.Guard==t.Book.PilfererEvasion&&t.Focus.Soak==0&&
                cast[t.Focus].Idle==NightPilfererArt.Frames("Idle")[0],"Pilferer dodge profile and original art");
            t.Book.PrepareTacticalTheft(t.Focus,t.Hero.HP);
            t.Book.ResolveThiefRound(run,false,0,()=>true);
            Check(t.Book.ThiefAction==ThiefMove.Grab,"Pilferer theft lost after migration");
            var thief=t.Focus;var actor=cast[thief];var home=actor.Image.rectTransform.anchoredPosition;
            bool moved=false,settled=false;
            IEnumerator Grab()
            {
                playingMoves=true;
                yield return battleStage.ThiefMotion(ThiefMove.Grab,false,()=>{},actor.Image,cast[t.Hero].Image,actor.Shade);
                playingMoves=false;
                settled=true;
            }
            StartCoroutine(Grab());
            while(!settled){moved|=Vector2.Distance(home,actor.Image.rectTransform.anchoredPosition)>5;yield return null;}
            Check(moved&&actor.Image.rectTransform.anchoredPosition==home,"Pilferer tactical scurry and return");
            pendingThief=null;
            ClearFormation();CloseBattleView();battle=null;activeEncounter=null;
            chapter=BoardChapter.Jacob;run=new BoardRun(90412,chapter);run.SimulationLevel=6;
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;
            StartAngelTrialEncounter();t=tactics;
            Check(t?.Book.IsAngelTrial==true&&t.Options().SequenceEqual(new[]{S.Attack}),"angel trial tactical challenge");
            int remaining=t.Focus.HP;
            t.Resolve(S.Attack,3,true);
            Check(t.Focus.HP==remaining,"incorrect angel-trial difficulty accepted");
            t.Resolve(S.Attack,4,true);
            Check(t.Focus.HP==remaining-1&&battle.TrialCorrect==1,"angel-trial reward tracking");
            ClearFormation();CloseBattleView();battle=null;activeEncounter=null;
            Debug.Log("CampaignMigration PASS: Minister beam and shield, Idol Bearer and Flurry, tactical Holy Oil, altar siege, Pilferer theft playback, and the Angel Trial.");
        }
        public static void BossSupportRankQA(){
            int mixed=0,doubleLieutenant=0;
            foreach(BoardChapter board in Enum.GetValues(typeof(BoardChapter)))
                for(int seed=0;seed<32;seed++){
                    int level=1+(int)board,bossLevel=5+(int)board;
                    var group=T.BossFormation(level,bossLevel,seed);
                    var repeat=T.BossFormation(level,bossLevel,seed);
                    if(!group.Select(x=>(x.Type,x.Rank,x.Job,x.Level)).SequenceEqual(repeat.Select(x=>(x.Type,x.Rank,x.Job,x.Level))))throw new Exception("Boss ranks rerolled");
                    var supports=group.Skip(1).ToArray();
                    int lieutenants=supports.Count(x=>x.Rank==1);
                    if(group.Length!=3||group[0].Rank!=3||supports.Any(x=>x.Rank is not (0 or 1))||lieutenants<1)throw new Exception("Invalid boss support ranks");
                    if(lieutenants==1)mixed++;else doubleLieutenant++;
                    var t=new T(HeroOccupation.ProdigalSon,level,board,group,2,seed,new T.Balance());
                    if(t.Foes[1].Data.Job!=T.Role.Guardian||t.Foes[2].Data.Job!=T.Role.Mender||t.Foes[1].Guard<2||t.Foes[1].Cap<6)throw new Exception("Lieutenant support stats/roles missing");
                    if(t.Foes.Any(x=>x.HP<=0))throw new Exception("Invalid support HP");
                }
            if(mixed==0||doubleLieutenant==0)throw new Exception("Missing boss support variant");
            Debug.Log($"PASS BossSupportRankQA: {mixed+doubleLieutenant} formations across seven chapters; {mixed} lieutenant/minion, {doubleLieutenant} two-lieutenant; deterministic ranks, valid caps and lieutenant stats.");
        }
        IEnumerator CastOutCheck()
        {
            TriviaBattle.CastOutQA();
            saveId=null;constructFighting=false;occupation=HeroOccupation.Minister;
            occupationBackdrop.SetActive(false);race=null;crossingSpirit=-1;altarDefense=false;
            if(!UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Any(a=>a.isActiveAndEnabled))
                new GameObject("Cast Out listener",typeof(AudioListener));
            AudioListener.volume=1;
            foreach(var source in UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
                if(source.name=="Gameplay Sound Effects"){source.mute=false;source.volume=1;source.ignoreListenerPause=true;}
            chapter=BoardChapter.Jacob;
            run=new BoardRun(90210,chapter){SimulationLevel=6};
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;encounterSeed=0;
            StartBattle(run.Encounters.All.First(e=>!e.Defeated&&e.Enemy==BasicEnemy.ArmedInfiltrator));
            if(enemyIntroPanel.activeSelf)BeginBattle();
            while(playingMoves)yield return null;
            var t=tactics;
            t.First=t.NeedQuestion=true;t.Defense=false;t.Focus=t.Foes[0];t.Faith=t.MaxFaith;
            battleStage.SetField(chapter,false);
            foreach(var x in t.Foes){
                x.Max=x.HP=24;x.Guard=3;x.Evade=false;x.WardTier=x.WardRounds=0;x.ProtectedBy=null;
            }
            t.Focus.HP=2;
            tactic=S.CastOut;DisplayTactics();
            for(int i=0;i<18;i++)yield return null;
            t.SetQuestion(tactic);t.Resolve(tactic,4,true);
            if(t.Foes.Count(x=>x.Bound)!=2)throw new Exception("Staged cast resisted");
            StartCoroutine(PlayTactics());
            while(playingMoves)yield return null;
            if(t.Foes.Count(x=>cast[x].captive!=null)!=2)throw new Exception("Swine missing");
            for(int i=0;i<23;i++)yield return null;
            for(int phase=0;phase<3;phase++){
                reviewing=false;t.Defense=phase!=1;t.NeedQuestion=true;
                foreach(var x in t.Foes)x.Done=true;
                tactic=t.Defense?S.Block:S.Attack;
                t.Focus=t.Foes[0].Alive?t.Foes[0]:t.Foes[1];
                DisplayTactics();
                for(int i=0;i<13;i++)yield return null;
                t.SetQuestion(tactic);t.Resolve(tactic,4,true);
                if(t.Defense&&phase==0){DisplayTactics();continue;}
                StartCoroutine(PlayTactics());
                while(playingMoves)yield return null;
            }
            if(t.Foes[0].Alive||t.Foes[1].HP!=24||t.Foes.Any(x=>x.Bound||cast[x].captive!=null))
                throw new Exception("Cast Out release mismatch "+string.Join(",",t.Foes.Select(x=>$"{x.HP} {x.Bound} {cast[x].captive!=null}")));
            for(int i=0;i<10;i++)yield return null;
            ClearFormation();CloseBattleView();battle=null;activeEncounter=null;
            chapter=BoardChapter.Moses;
            run=new BoardRun(90210,chapter){SimulationLevel=6};
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;
            StartBattle(run.Encounters.All.First(x=>!x.Defeated&&!x.IsPatrol));
            if(enemyIntroPanel.activeSelf)BeginBattle();
            while(playingMoves)yield return null;
            t=tactics;t.Defense=false;t.First=t.NeedQuestion=true;
            t.Focus=t.Foes[0];t.Focus.Guard=1;t.Focus.HP=1;t.Focus.Evade=false;t.Faith=t.MaxFaith;
            if(!t.Options().Contains(S.CastOut))throw new Exception("Egyptian immune to Cast Out");
            reviewing=false;tactic=S.Attack;battleStage.SetField(chapter,false);DisplayTactics();
            for(int i=0;i<14;i++)yield return null;
            t.SetQuestion(tactic);t.Resolve(tactic,4,true);
            StartCoroutine(PlayTactics());
            while(playingMoves)yield return null;
            if(!cast[t.Focus].released)throw new Exception("Egyptian spirit release missing");
            Debug.Log("Cast Out playback PASS");
            for(int i=0;i<10;i++)yield return null;
        }

        IEnumerator MinisterCheck()
        {
            saveId=null;constructFighting=false;occupation=HeroOccupation.Minister;
            occupationBackdrop.SetActive(false);race=null;crossingSpirit=-1;altarDefense=false;
            if(!UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Any(a=>a.isActiveAndEnabled))
                new GameObject("Minister review listener",typeof(AudioListener));
            AudioListener.volume=1;
            foreach(var source in UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
                if(source.name=="Gameplay Sound Effects"){source.mute=false;source.volume=1;source.ignoreListenerPause=true;}
            foreach(var prefix in new[]{"LeatherBible","LeatherBibleVestment","GiltBible","GiltBibleVestment"})
                if(PrototypeArt.ReadFrames(prefix+"Declare",12).Concat(PrototypeArt.ReadFrames(prefix+"Shelter",5)).Any(x=>!x))
                    throw new Exception("Missing Minister frame for "+prefix);
            foreach(string scenario in new[]{"human","crowd","angel"})
            {
                bool boss=scenario=="angel",crowd=scenario=="crowd";
                if(tactics!=null)ClearFormation();
                CloseBattleView();battle=null;activeEncounter=null;
                chapter=crowd?BoardChapter.Jacob:BoardChapter.Genesis;
                run=new BoardRun(90210,chapter);run.SimulationLevel=boss||crowd?6:2;
                warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;
                var leader=boss?null:run.Encounters.All.First(e=>!e.Defeated&&e.Enemy==(crowd?BasicEnemy.ArmedInfiltrator:BasicEnemy.Warrior));
                encounterSeed=0;
                StartBattle(leader);
                if(enemyIntroPanel.activeSelf)BeginBattle();
                while(playingMoves)yield return null;
                var t=tactics;
                t.First=t.NeedQuestion=true;t.Defense=false;t.Focus=t.Foes[0];t.Faith=t.MaxFaith;
                if(boss&&!cast[t.Focus].Celestial)throw new Exception("Expected celestial boss");
                battleStage.SetField(chapter,boss);
                // Stage a last surviving human. A living dark support would take priority.
                foreach(var x in t.Foes)
                {
                    x.Max=24;x.HP=boss||crowd||x==t.Focus?24:0;x.Guard=1;x.Evade=false;
                    if(crowd)
                    {
                        x.Data.Job=T.Role.Brute;
                        x.ProtectedBy=null;
                        if(x==t.Foes[2])x.HP=14;
                    }
                    if(!boss)x.WardTier=x.WardRounds=0;
                    if(!x.Alive){cast[x].Image.gameObject.SetActive(false);cast[x].Shade.gameObject.SetActive(false);}
                }
                tactic=S.Darkness;DisplayTactics();
                if(crowd&&(t.Foes.Count!=4||!t.Affected(tactic).SequenceEqual(new[]{t.Focus,t.Foes[2]})||
                    t.Foes.Count(x=>rings[x].gameObject.activeSelf)!=2))
                    throw new Exception($"Expected two Rebuke target rings at level {t.Level}, got "+string.Join(",",t.Foes.Select(x=>$"{x.Name} dark={x.Dark} ring={rings[x].gameObject.activeSelf} hp={x.HP}")));
                for(int i=0;i<(crowd?25:9);i++)yield return null;
                tactic=S.Darkness;
                int paid=t.Spent,questions=t.Questions;
                var selected=t.Focus;
                t.SetQuestion(tactic);t.Resolve(tactic,4,true);
                if(t.Spent!=paid+3||t.Questions!=questions+1||!t.Events.Any(e=>e.from==t.Hero&&e.to==selected))
                    throw new Exception($"Rebuke resolution boss={boss} spent={t.Spent-paid} questions={t.Questions-questions} focus={selected.Name} events="+string.Join(",",t.Events.Select(e=>e.to.Name+e.text)));
                var hp=t.Foes.Select(x=>x.HP).ToArray();
                var actor=cast[t.Hero].Image;
                var home=actor.rectTransform.anchoredPosition;
                declarationTime=0;StartCoroutine(PlayTactics());
                int step=0,count=0;
                var times=new[]{.8f,1.29f,1.55f};
                while(playingMoves)
                {
                    if(++count>200||actor.rectTransform.anchoredPosition!=home)throw new Exception("Rebuke stalled or traveled");
                    if(step<3&&declarationTime>=times[step])
                    {
                        var wave=theater.GetComponentsInChildren<MinisterAuthority>().Single(layer=>!layer.backdrop);
                        if(crowd&&wave.struck.Count(x=>x)!=2)throw new Exception("Missing crowd hit");
                        if(wave.wings.Any(size=>size.x>0)!=boss)throw new Exception("Wrong Rebuke impact profile");
                        if(step==2&&!reduceStoryMotion)
                        {
                            int shadows=theater.GetComponentsInChildren<UnityEngine.UI.RawImage>().Count(im=>im.name=="Displaced shadow");
                            if(shadows!=wave.wings.Where((size,i)=>size.x==0&&wave.struck[i]).Count())
                                throw new Exception("Unexpected Rebuke silhouette count");
                        }
                        yield return "minister-"+scenario+"-"+step++;
                    }
                    else yield return null;
                }
                if(step!=3||!hp.SequenceEqual(t.Foes.Select(x=>x.HP)))throw new Exception("Rebuke events missing or changed health");
                Debug.Log("Minister declaration PASS "+scenario+" frames="+count);
            }
        }
        IEnumerator CampaignBossCheck(){
            Time.captureFramerate=30;
            BossSupportRankQA();TriviaBattle.CampaignEscortQA();
            saveId=null;constructFighting=false;occupation=HeroOccupation.ProdigalSon;
            occupationBackdrop.SetActive(false);
            foreach(BoardChapter board in Enum.GetValues(typeof(BoardChapter))){
                if(tactics!=null)ClearFormation();
                CloseBattleView();chapter=board;run=new BoardRun(90210,board);run.SimulationLevel=6;
                race=null;crossingSpirit=-1;groveSummoned=false;altarDefense=false;
                warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;
                StartBattle(null);
                int hp=battle.EnemyHealth,guard=battle.TableGuard,soak=battle.EnemySoak;
                var moves=battle.AssignedMoves.ToArray();
                BeginBattle();
                float deadline=Time.realtimeSinceStartup+30;
                while(playingMoves){if(Time.realtimeSinceStartup>deadline)throw new Exception("Boss initial phase stalled: "+board);yield return null;}
                var t=tactics;if(t==null||t.Foes.Count!=3)throw new Exception("Boss not tactical: "+board);
                var boss=t.Foes[0];
                if(boss.Max!=Math.Max(1,(hp*80+50)/100)||boss.Guard!=guard||boss.Soak!=soak||!boss.Card.IsBoss||boss.Card==battle||!boss.Card.AssignedMoves.SequenceEqual(moves))throw new Exception($"Boss configuration changed: {board}, HP {boss.Max}/{hp}, Guard {boss.Guard}/{guard}, Soak {boss.Soak}/{soak}");
                if(t.Foes[1].Data.Job!=T.Role.Guardian&&t.Foes[1].Data.Creature!="RoaringLion"||t.Foes[2].Data.Job!=T.Role.Mender)
                    throw new Exception("Boss support roles missing");
                if(t.Foes.Skip(1).Count(x=>x.Data.Rank==1)<1||t.Foes.Skip(1).Any(x=>x.Data.Rank is not (0 or 1)))throw new Exception("Campaign boss support rank mismatch");
                if(Title(boss)!=battleEnemyName)throw new Exception("Boss identity changed");
                if(board!=BoardChapter.Moses&&(!cast[boss].Celestial||cast[boss].Idle!=BattleStage.CelestialArt(board,"Watch",0)||
                    cast[boss].Attack[0]!=BattleStage.CelestialArt(board,"Strike",0)||cast[boss].Fall[0]!=BattleStage.CelestialArt(board,"Fall",0)))
                    throw new Exception("Tactical boss fell back to the old model: "+board);
                t.First=t.NeedQuestion=true;t.Defense=false;t.Focus=boss;t.Faith=t.MaxFaith;
                if(t.Options().Contains(S.Flurry))throw new Exception("Flurry offered during a boss fight");
                tactic=S.Attack;DisplayTactics();
                yield return "boss-"+board;
                if(board==BoardChapter.Genesis){
                    t.SetQuestion(tactic);int paid=t.Spent;t.Resolve(tactic,4,true);
                    if(t.Spent-paid!=t.Cost(S.Attack)||!t.Events.Any(e=>e.from==t.Hero&&e.to==boss))throw new Exception("Boss attack did not resolve");
                    StartCoroutine(PlayTactics());while(playingMoves)yield return null;
                    // Force a missed follow-up without another question; presentation must say Miss.
                    t.Finished=false;t.NeedQuestion=true;t.Defense=false;tactic=S.Attack;
                    t.Events.Clear();t.Rolls.Clear();t.Events.Add((t.Sword,boss,"Sword Strike Miss",T.Cue.Swing,boss.HP,t.Sword.Fear,t.Faith));
                    bool missed=false;StartCoroutine(PlayTactics());
                    while(playingMoves){
                        missed|=layoutScreen.GetComponentsInChildren<TMPro.TMP_Text>().Any(x=>x.isActiveAndEnabled&&x.text.Contains("Sword Strike Miss"));
                        yield return missed?"boss-companion-miss":null;
                    }
                    if(!missed)throw new Exception("Companion miss feedback absent");
                    // Resolve first, reveal only at the wave contact beat.
                    t.Events.Clear();t.Waves.Clear();t.Defense=true;tactic=S.Block;
                    t.Shield.HP=t.Shield.Max;t.Shield.Stun=0;
                    var wave=new TriviaBattle.FearWave(FearSpecial.LightningStorm);
                    wave.Defend(t.Shield,null,7,3,1,false,1,true,0,0);
                    if(!wave.Saves[0].Stunned)throw new Exception("Missing stun fixture");
                    t.Waves[boss]=wave;t.Events.Add((boss,t.Hero,"Lightning",T.Cue.Wave,t.Hero.HP,boss.Fear,t.Faith));
                    bool before=false,after=false;StartCoroutine(PlayTactics());
                    while(playingMoves){
                        if(landedTacticalWaves.Contains(wave)){after=true;}
                        else {before=true;if(WaveStunVisible(t,t.Shield)||cast[t.Shield].Image.texture.name.StartsWith("ShamarStunned"))throw new Exception("Stun shown before AOE contact");}
                        yield return after?"boss-wave-contact":"boss-wave-windup";
                    }
                    if(!before||!after)throw new Exception("Wave contact not observed");
                }
                // Deterministic low-HP fixtures exercise the real victory resolver, not a forced victory flag.
                foreach(var foe in t.Foes){foe.HP=20;foe.Guard=1;foe.Soak=0;foe.ProtectedBy=null;foe.WardTier=0;}
                boss.HP=1;t.Focus=boss;t.Second=null;t.Defense=false;t.First=t.NeedQuestion=true;t.Faith=t.MaxFaith;
                t.SetQuestion(S.Attack);t.Resolve(S.Attack,4,true);
                if(boss.Alive||t.Finished||!t.Living.Any())throw new Exception("Boss death prematurely ended the support fight: "+board);
                foreach(var foe in t.Living)foe.HP=1;
                t.Focus=t.Living.First();t.Second=t.Living.Last();t.Defense=false;t.First=t.NeedQuestion=true;t.Faith=t.MaxFaith;
                tactic=S.Attack;DisplayTactics();t.SetQuestion(tactic);t.Resolve(tactic,4,true);
                if(!t.Finished){t.Focus=t.Living.First();t.SetQuestion(tactic);t.Resolve(tactic,4,true);}
                if(!t.Finished||!t.Won)throw new Exception("Final supports did not finish encounter: "+board);
                battle.SyncFormation(t);StartCoroutine(PlayTactics());while(playingMoves)yield return null;
                AdvanceTactics();
                if(tactics!=null||battle.Turn!=BattleTurn.Victory||!storyEndingButton.gameObject.activeInHierarchy)throw new Exception("Boss completion handoff failed: "+board);
                yield return "boss-complete-"+board;
                Debug.Log("PASS campaign tactical boss "+board+": support formation, configured stats/loadout, approved boss art, Flurry restriction, completion handoff");
            }
            // Legacy special encounters still need correct miss and wave timing.
            CloseBattleView();chapter=BoardChapter.Genesis;run=new BoardRun(37,chapter);run.SimulationLevel=6;
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;StartBattle(null);BeginLegacyReviewBattle();
            for(int i=0;i<30;i++)yield return null;
            var party=battle.EscortFight;
            var legacyWave=new TriviaBattle.FearWave(FearSpecial.LightningStorm);
            legacyWave.Defend(party.Shield,null,7,3,1,false,1,true,0,0);battle.ChapterWave=legacyWave;
            for(int i=0;i<10;i++){yield return null;if(chapterShield.texture.name.StartsWith("ShamarStunned"))throw new Exception("Legacy stun appeared before wave");}
            bool done=false;IEnumerator Wave(){yield return ShowFearWave(legacyWave,null);done=true;}
            StartCoroutine(Wave());while(!done)yield return "legacy-wave";
            if(landedChapterWave!=legacyWave)throw new Exception("Legacy wave never landed");
            party.Shield.Stun=0;battle.ChapterWave=null;party.Events.Clear();party.Rolls.Clear();
            party.Events.Add((party.Sword,party.Focus,"Sword Strike Miss",T.Cue.Swing,party.Focus.HP,party.Sword.Fear,party.Faith));
            done=false;bool label=false;IEnumerator Miss(){yield return PresentAngels(party);done=true;}
            StartCoroutine(Miss());while(!done){label|=layoutScreen.GetComponentsInChildren<TMPro.TMP_Text>().Any(x=>x.isActiveAndEnabled&&x.text=="Sword Strike Miss");yield return "legacy-companion-miss";}
            if(!label)throw new Exception("Legacy companion miss was silent");
            Debug.Log("PASS boss and legacy companion Miss feedback and stun hidden until AOE contact; boss-first and final-support victory resolution. Staged HP, not a balance victory trial.");
        }
    }
}
#endif
