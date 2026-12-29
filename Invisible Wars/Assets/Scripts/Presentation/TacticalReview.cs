#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEngine;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static T.Spec[] ReviewGroup(int n)=>new[]{
            new T.Spec(BasicEnemy.Warrior,9,0,T.Role.Brute),
            new T.Spec(BasicEnemy.Bowman,9),
            new T.Spec(BasicEnemy.FalseProphet,9,0,T.Role.Commander),
            new T.Spec(BasicEnemy.FutureThug,9,0,T.Role.Brute)
        }.Take(n).ToArray();
        private static S Demonstrate(T t)
        {
            if(t.Defense)return t.Sword==null&&t.Options().Contains(S.Dodge)?S.Dodge:S.Block;
            if(t.Combos==0&&t.Options().Contains(S.Triple)&&t.Faith>=t.Cost(S.Triple))return S.Triple;
            return S.Attack;
        }
        private static void DemoOrder(T t)
        {
            if(!t.Defense)t.Focus=t.Living.OrderBy(x=>x.Id==5?1:0).ThenBy(x=>x.HP).First();
            if(t.Sword?.Alive==true&&t.Round<3)t.Pin=t.Foes[0];
            else t.Pin=null;
        }
        private static int FindFixture()
        {
            for(int seed=1;seed<4000;seed++)
            {
                var t=new T(constructHero,constructLevel,0,ReviewGroup(4),4,seed,ruleset){Ready=true};
                for(int n=0;n<26&&!t.Finished;n++)
                {
                    if(!t.Call(false))t.Call(true);
                    DemoOrder(t);
                    t.Resolve(Demonstrate(t),4,!t.Defense||t.Round>7);
                    t.Next();
                }
                if(t.Won&&t.Combos>0&&t.Intercepted>0&&t.Usage.ContainsKey(S.Triple)&&t.Sword?.Alive==false&&t.Questions<26)return seed;
            }
            throw new Exception("No demo seed");
        }
        private HeroOccupation reviewHero=HeroOccupation.ProdigalSon;
        private void ReviewFormation(int n)=>PrepareFormation(n,false);
        private void PrepareFormation(int n,bool escort,bool flurryBoss=false)
        {
            constructFighting=true;constructRules=4;constructLevel=6;constructHero=reviewHero;
            constructChapter=0;testTier=4;readyFixture=!escort;playtestQuestions=false;
            if(escort)escortMode=0;
            if(n==1&&reviewHero==HeroOccupation.ProdigalSon)testSeed=FindFixture();
            if(tactics!=null){ClearTacticalUI();cast.Clear();}
            squad=flurryBoss?new[]{new T.Spec(BasicEnemy.Warrior,9,3,T.Role.Invoker)}:ReviewGroup(n);
            if(reviewSupportCaster)squad[0]=new T.Spec(BasicEnemy.FalseProphet,9);
            StartConstructBattle();
            Debug.Log("Formation "+n+" seed "+testSeed);
        }
        // Isolated animation checks need the actor stage only. HUD checks enter through BeginBattle.
        private void PreparePlaybackStage(){
            enemyIntroPanel.SetActive(false);
            if(occupation==HeroOccupation.ProdigalSon)
                battle.JoinDaniel(run,chapter,battleOpponent??BasicEnemy.Warrior,EnemyLoadoutSeed(activeEncounter,battle.BossLevel));
            if(occupation==HeroOccupation.BibleScholar){battle.Elior=run.Companion(run.HeroLevel);battle.Elior.StartFight();}
            PrepareSimulationStage();
            battlePanel.SetActive(false);
        }
        private System.Collections.IEnumerator TeamCheck(){
            saveId=null;constructFighting=false;occupation=HeroOccupation.ProdigalSon;
            occupationBackdrop?.SetActive(false);run.SimulationLevel=6;
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;groveSummoned=false;
            StartBattle(null);PreparePlaybackStage();
            for(int n=0;n<4&&battle.EnemyAction;n++)AdvancePlaybackTurn();
            foreach(int size in new[]{2,3}){
                bool done=false;
                System.Collections.IEnumerator Play(){yield return battleStage.Strike(true,false,false,()=>{},teamSize:size,reduced:false);done=true;}
                StartCoroutine(Play());
                for(int i=0;!done&&i<250;i++)yield return i==10?"team-"+size:null;
                if(!done)throw new Exception("Team animation stalled");
            }
            battle.TryCommitFaith(0);battle.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
            if(battle.EscortFight.Events.Count==0)throw new Exception("Missing companion playback fixture");
            bool ended=false;
            System.Collections.IEnumerator FinalBlow(){
                battleStage.DeferEnemyDefeat=true;
                yield return battleStage.Strike(true,false,true,()=>{},reduced:false);
                if(battleStage.FireOpponent.color.a<.99f)throw new Exception("Enemy faded before companion playback");
                yield return PresentAngels(battle.EscortFight);
                yield return battleStage.FinishCompanionPresentation();
                if(battleStage.FireOpponent.gameObject.activeSelf)throw new Exception("Deferred defeat did not finish");
                ended=true;
            }
            StartCoroutine(FinalBlow());
            for(int i=0;!ended&&i<250;i++)yield return null;
            if(!ended)throw new Exception("Deferred defeat stalled");
            Debug.Log("PASS Team Up and Triple Team Up current sword ally; final defeat deferred until companion playback");
        }
        private System.Collections.IEnumerator DanielCampaignCheck(){
            saveId=null;constructFighting=false;occupation=HeroOccupation.ProdigalSon;
            occupationBackdrop?.SetActive(false);
            run.SimulationLevel=6;firstAdvancedSkill=AdvancedSkill.HoldTheLine;
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;groveSummoned=false;
            foreach(var step in StartReviewBoss())yield return step;
            if(tactics.Pair==null)throw new Exception("Missing boss companions");
            for(int i=0;i<25;i++)yield return i==21?"daniel-boss":null;
            ToggleList("Orders");
            for(int i=0;i<18;i++)yield return i==14?"daniel-orders":null;
            CloseFlyout();
            if(!tactics.Order(T.Command.Press))throw new Exception("Press order");
            tactics.SetQuestion(S.Attack);tactics.Resolve(S.Attack,4,true);
            if(tactics.Rolls.Count==0)throw new Exception("Boss companion rolls");
            feedback="Correct";StartCoroutine(PlayTactics());
            for(int i=0;playingMoves&&i<500;i++)yield return null;
            if(playingMoves)throw new Exception("Escort animation stalled");
            ClearFormation();CloseBattleView();
            run.Angels.Sword.HP=3;run.Angels.Shield.Fear=1;
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;
            StartBattle(new BoardEncounter(run.Position,BasicEnemy.Bowman,1,FearSpecial.RangingShot,false));
            if(enemyIntroPanel.activeSelf)BeginBattle();
            var t=tactics;
            if(t.Pair!=run.Angels||t.Sword.HP!=3||t.Shield.Fear!=1||t.CanCall(true))throw new Exception("Party carry");
            if(!Choices("Orders").Any(x=>x.Name=="Hold the Line"))throw new Exception("Orders");
            for(int i=0;i<28;i++)yield return i==22?"daniel-formation":null;
            Debug.Log("PASS Daniel campaign boss, rolls, orders and formation carry");
        }
        private System.Collections.IEnumerator ScholarCampaignCheck(){
            saveId=null;
            constructFighting=false;
            occupation=HeroOccupation.BibleScholar;
            occupationBackdrop?.SetActive(false);
            run.SimulationLevel=7;
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;
            groveSummoned=false;
            foreach(var step in StartReviewBoss())yield return step;
            var menu=Choices("Skills");
            if(menu.Any(x=>x.Name.StartsWith("Discernment"))||!menu.Any(x=>x.Name=="Call Fire Down"&&x.Cost==8))throw new Exception("Boss skills");
            var snake=menu.Single(x=>x.Name=="White Serpent"&&x.Cost==5);
            ToggleList("Skills");
            for(int i=0;i<12;i++)yield return i==10?"snake-campaign-boss":null;
            CloseFlyout();
            int faith=tactics.Faith;
            snake.Run();
            if(tactic!=S.Serpent)throw new Exception("Boss selection");
            tactics.SetQuestion(tactic);tactics.Resolve(tactic,4,true);
            if(tactics.Faith!=faith-5||tactics.Serpent?.Success!=true||tactics.SerpentWait<=0)throw new Exception("Boss resolution");
            feedback="Correct";StartCoroutine(PlayTactics());
            for(int i=0;playingMoves&&i<400;i++)yield return i==46?"snake-campaign-coil":null;
            if(playingMoves)throw new Exception("Boss animation stalled");
            ClearFormation();CloseBattleView();
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;
            StartBattle(new BoardEncounter(run.Position,BasicEnemy.Bowman,1,FearSpecial.RangingShot,false));
            if(enemyIntroPanel.activeSelf)BeginBattle();
            var t=tactics;
            t.Defense=false;t.NeedQuestion=true;t.Focus=t.Foes[0];
            NewPhase();
            var skills=Choices("Skills");
            Debug.Log("Scholar formation skills "+string.Join(", ",skills.Select(x=>x.Name)));
            if(skills.Any(x=>x.Name.StartsWith("Discernment"))||!skills.Any(x=>x.Name=="White Serpent"&&x.Cost==5))throw new Exception("Formation skills");
            var fire=skills.Single(x=>x.Name=="Call Fire Down"&&x.Cost==8);
            fire.Run();
            if(tactic!=S.Fire)throw new Exception("Fire selection");
            t.SetQuestion(tactic);t.Resolve(tactic,4,true);
            if(t.FireLoss.Count!=t.Foes.Count||t.FireWait<=0)throw new Exception("Fire resolution");
            feedback="Correct";StartCoroutine(PlayTactics());
            for(int i=0;playingMoves&&i<240;i++)yield return i==46?"snake-campaign-fire":null;
            if(playingMoves)throw new Exception("Fire stalled");
            Debug.Log("PASS campaign Scholar boss renderer and formation casts, costs, menus and cooldowns");
        }

        private System.Collections.IEnumerator WaveCheck(){
            reviewHero=HeroOccupation.ProdigalSon;
            for(int j=0;j<2;j++){
                testSeed=37+j;reviewSupportCaster=j==0;PrepareFormation(2,true);reviewSupportCaster=false;
                var t=tactics;
                t.First=t.NeedQuestion=t.Defense=true;
                var f=t.Focus=t.Foes[j];t.Foes[1-j].Done=true;
                f.Done=false;f.Plan=T.Move.Strike;
                f.Power=f.Card.TableMove=j==0?FearSpecial.LightningStorm:FearSpecial.RainingArrows;
                f.Target=t.Hero;f.Damage=4;f.Strike=7;f.Cost=5;f.Fear=10;
                tactic=S.Block;DisplayTactics();
                for(int i=0;i<14;i++)yield return null;
                t.SetQuestion(tactic);t.Resolve(tactic,3,j==1);
                feedback=j==0?"Incorrect":"Correct";
                StartCoroutine(PlayTactics());
                int frames=0,shown=0;
                while(playingMoves){
                    if(++frames>360)throw new Exception("Volley animation stalled");
                    yield return layoutScreen.Find("Party defense")&&++shown==15?(j==0?"fear-lightning":"fear-arrows"):null;
                }
                if(shown<15)throw new Exception("Missing companion defense");
                reviewing=false;
            }
        }
        private System.Collections.IEnumerator EscortCheck(){
            reviewHero=HeroOccupation.ProdigalSon;
            testSeed=37;PrepareFormation(2,true);
            var t=tactics;
            t.Defense=false;t.NeedQuestion=true;t.First=true;t.Focus=t.Foes[0];
            t.Focus.HP=t.Focus.Max=60;
            tactic=S.Attack;DisplayTactics();
            for(int i=0;i<22;i++)yield return i==18?"escort-party":null;
            t.SetQuestion(tactic);t.Resolve(tactic,3,true);
            if(t.Rolls.Count!=2)throw new Exception("Expected two rolls");
            feedback="Correct";
            StartCoroutine(PlayTactics());
            int frames=0;
            while(playingMoves){
                if(++frames>500)throw new Exception("Escort attack stalled");
                yield return null;
            }
            reviewing=false;t.Defense=true;t.NeedQuestion=true;t.Sword.HP=1;
            for(int i=0;i<2;i++){
                var foe=t.Foes[i];foe.Done=false;foe.Plan=T.Move.Strike;foe.Target=i==0?t.Hero:t.Sword;
                foe.Damage=4;foe.Strike=5;foe.Cost=0;
            }
            tactic=S.Block;DisplayTactics();
            OpenList("Orders","Orders",Choices("Orders"));
            for(int i=0;i<35;i++)yield return i==27?"escort-orders":null;
            if(!t.Order(T.Command.Line))throw new Exception("Hold the Line unavailable");
            DisplayTactics();
            t.SetQuestion(tactic);t.Resolve(tactic,2,false);
            feedback="Incorrect";StartCoroutine(PlayTactics());
            while(playingMoves){if(++frames>800)throw new Exception("Defense stalled");yield return null;}
            if(!t.Ghost(t.Sword))throw new Exception("Missing spirit");
            for(int i=0;i<55;i++)yield return i==48?"escort-spirit":null;
            Debug.Log("PASS escort demonstration");
        }
        private System.Collections.IEnumerator CompanionDieCheck(){
            reviewHero=HeroOccupation.BibleScholar;
            testSeed=37;ReviewFormation(2);
            var t=tactics;
            t.Defense=false;t.NeedQuestion=true;t.First=true;t.Focus=t.Foes[0];
            t.Focus.HP=t.Focus.Max=35;
            tactic=S.Attack;DisplayTactics();
            for(int i=0;i<14;i++)yield return null;
            t.SetQuestion(tactic);t.Resolve(tactic,3,true);
            if(t.CompanionRoll==null)throw new Exception("No Elior roll");
            feedback="Correct";
            StartCoroutine(PlayTactics());
            int frames=0,shown=0;
            while(playingMoves){
                if(++frames>240)throw new Exception("Companion roll stalled");
                yield return layoutScreen.Find("Resolved ally d4")&&++shown==4?"companion-die":null;
            }
            if(shown<4)throw new Exception("Missing d4");
            Debug.Log($"PASS companion d4 face {t.CompanionRoll.Face} total {t.CompanionRoll.Total} {t.CompanionRoll.Result}");
        }
        private System.Collections.IEnumerator SerpentCheck(){
            reviewHero=HeroOccupation.BibleScholar;
            foreach(int slot in new[]{2,0,-1}){
                testSeed=31;
                ReviewFormation(4);
                var t=tactics;
                t.Defense=false;t.NeedQuestion=true;t.Focus=t.Foes[Math.Max(0,slot)];t.First=true;
                t.Focus.HP=t.Focus.Max=28;
                tactic=S.Serpent;DisplayTactics();
                for(int i=0;i<20;i++)yield return i==14&&slot==2?"snake-preview":null;
                var caster=cast[t.Hero].Image;
                if(slot==0)cast[t.Focus].Image.rectTransform.localScale*=1.15f;
                var home=caster.rectTransform.anchoredPosition;
                t.SetQuestion(tactic);t.Resolve(tactic,4,slot>=0);
                if(t.Serpent==null||t.Serpent.Success!=(slot>=0))throw new Exception("Serpent cast");
                feedback=slot>=0?"Correct":"Invocation Failed";
                StartCoroutine(PlayTactics());
                int frame=0;
                while(playingMoves){
                    frame++;
                    yield return slot==2?frame switch{12=>"snake-staff",22=>"snake-approach",36=>"snake-coil",45=>"snake-bite",60=>"snake-crush",70=>"snake-return",_=>null}:slot<0&&frame==10?"snake-failed":slot==0&&frame==49?"snake-rear":null;
                    if(frame>230)throw new Exception("Serpent stalled");
                }
                if(!caster.texture||caster.texture.name.EndsWith("Release")||(caster.rectTransform.anchoredPosition-home).sqrMagnitude>1)
                    throw new Exception("Staff or stance did not return");
                for(int i=0;i<20;i++)yield return null;
                ClearFormation();
            }
            Debug.Log("PASS White Serpent cinematic and failure");
        }

        private System.Collections.IEnumerator FireRainCheck()
        {
            reviewHero=HeroOccupation.BibleScholar;
            foreach(bool success in new[]{true,false}){
                testSeed=31;
                ReviewFormation(success?4:2);
                var t=tactics;
                t.Defense=false;t.NeedQuestion=true;t.Focus=t.Foes[0];t.First=true;
                tactic=S.Fire;DisplayTactics();
                for(int i=0;i<20;i++)yield return i==14&&success?"fire-preview":null;
                t.SetQuestion(tactic);t.Resolve(tactic,4,success);
                if(t.FireLoss.Count!=(success?4:0))throw new Exception("Rain target count");
                feedback=success?"Correct":"Invocation Failed";
                StartCoroutine(PlayTactics());
                int index=0;
                while(playingMoves){
                    index++;
                    yield return success?index switch{14=>"fire-staff",39=>"fire-rain",58=>"fire-impact",_=>null}:index==10?"fire-failed":null;
                    if(index>230)throw new Exception("Rain stalled");
                }
                for(int i=0;i<20;i++)yield return null;
                ClearFormation();
            }
            Debug.Log("PASS Call Fire Down cinematic and failure");
        }

        private System.Collections.IEnumerator EliorCheck()
        {
            reviewHero=HeroOccupation.BibleScholar;
            testSeed=37;ReviewFormation(2);
            var t=tactics;
            var g=t.Guardian;
            for(int i=0;i<32;i++)yield return i==21?"elior-human":null;
            g.Hurt(100);t.SyncGuardian();
            var depart=Depart(cast[t.Companion].Image);
            while(depart.MoveNext())yield return null;
            int before=t.Faith;
            var summon=Choices("Orders").First(x=>x.Name=="Resummon Elior");
            if(!string.IsNullOrEmpty(summon.Reason))throw new Exception(summon.Reason);
            summon.Run();
            if(before-t.Faith!=10||g.Active||!g.Ghost)throw new Exception("Summon");
            DisplayTactics();
            for(int i=0;i<76;i++)yield return i==17?"elior-summon":i==60?"elior-day":null;
            battleStage.SetField(BoardChapter.Genesis,true);
            for(int i=0;i<58;i++)yield return i==44?"elior-night":null;
            var wall=new Texture2D(512,288);
            for(int y=0;y<288;y++)for(int x=0;x<512;x++){
                int row=y/28;
                int col=(x+(row%2)*32)/64;
                float light=.075f+.065f*Mathf.PerlinNoise(col*.71f,row*.59f)+.045f*Mathf.PerlinNoise(.08f*x,.08f*y);
                if(y<98)light*=.62f;
                else if(y%28<2||(x+row%2*32)%64<2)light*=.47f;
                else if(y%28==2)light*=1.35f;
                wall.SetPixel(x,y,new Color(.72f*light,.85f*light,light));
            }
            wall.Apply();
            var dungeon=battleStage.TacticalArt("Dungeon lighting fixture",wall);
            RpgUi.Place(dungeon.rectTransform,0,0,1,1);dungeon.transform.SetAsFirstSibling();
            for(int i=0;i<52;i++)yield return i==30?"elior-dungeon":null;
            Destroy(dungeon.gameObject);Destroy(wall);
            if(g.Answer(3,true,false,true)||!g.Answer(3,true,true,false)||!g.Active)throw new Exception("Recovery");
            t.SyncGuardian();DisplayTactics();
            for(int i=0;i<30;i++)yield return i==21?"elior-return":null;
            Debug.Log("PASS Elior summon and recovery");
            ClearFormation();
            HudCase("companions");
            for(int i=0;i<70;i++)yield return i==60?"heavenly-companions":null;
            if(!cast[tactics.Shield].Spirit||!cast[tactics.Sword].Spirit)throw new Exception("Missing aura");
            Debug.Log("PASS Prodigal companion materials");
        }
        private System.Collections.IEnumerator WardCheck()
        {
            reviewHero=HeroOccupation.FutureWarrior;
            reviewSupportCaster=true;testSeed=37;ReviewFormation(2);reviewSupportCaster=false;
            var t=tactics;
            var caster=t.Foes[0];var target=t.Foes[1];
            caster.Done=false;caster.Wait=0;caster.Fear=5;caster.Level=6;
            target.WardRounds=target.WardTier=0;target.Guard=1;target.Soak=0;
            target.Evade=false;
            t.Defense=false;t.NeedQuestion=true;t.First=true;t.Focus=target;
            if(!t.CastWard(caster,target)||caster.Fear!=0||!caster.Done)throw new Exception("Ward cast");
            NewPhase();
            for(int i=0;i<50;i++)yield return i==35?"ward-active":null;
            int hp=target.HP;
            t.Resolve(S.Attack,4,true);
            if(target.WardTier!=0||target.HP>=hp||caster.Pending)throw new Exception("Ward hit");
            feedback="Correct";StartCoroutine(PlayTactics());
            int frame=0;
            while(playingMoves)yield return ++frame==11?"ward-impact":null;
            if(cast[target].Ward)throw new Exception("Ward remained visible");
            for(int i=0;i<26;i++)yield return i==15?"ward-broken":null;
            Debug.Log("PASS ward presentation");
        }
        private System.Collections.IEnumerator PitCheck()
        {
            reviewHero=HeroOccupation.Archaeologist;
            // Choose a reproducible successful roll and exercise both initiative orders.
            int hits=0,misses=0;
            for(int seed=1;seed<=40;seed++)
            {
                var sim=new T(reviewHero,6,0,ReviewGroup(2),4,seed,ruleset){Learned=AdvancedSkill.FaultLine,Defense=false,First=seed%2==0,NeedQuestion=true};
                sim.Faith=sim.MaxFaith;
                var unit=sim.Focus;
                unit.Done=!sim.First;unit.Target=sim.Hero;unit.Plan=T.Move.Strike;
                sim.Resolve(S.FaultLine,4,seed>1);
                if(!unit.Done||sim.Events.Single().cue==T.Cue.PitMiss)
                {
                    misses++;
                    if(unit.PitRound!=0||unit.Pending!=sim.First)throw new Exception("Miss consumed action");
                    continue;
                }
                if(seed==1)throw new Exception("Incorrect answer trapped a target");
                hits++;testSeed=seed;
                if(!unit.InPit||unit.Pending||sim.CanSelectEnemy(unit))throw new Exception("Pit isolation failed");
                sim.Next();
                for(int phase=0;sim.Defense&&phase<3;phase++)
                {
                    if(unit.Pending||!unit.InPit)throw new Exception("Captive acted during defense");
                    sim.Resolve(S.Block,4,true);sim.Next();
                }
                if(sim.Defense||!unit.InPit||sim.Focus==unit)throw new Exception("Missing offensive opening");
                if(sim.Targets(T.Aim.All,unit).Contains(unit)||T.CanGuard(unit,sim.Focus))throw new Exception("Captive can aid or be targeted");
                sim.Resolve(S.Attack,1,false);
                if(!unit.InPit)throw new Exception("Pit ended before offensive presentation");
                sim.Next();
                if(unit.InPit)throw new Exception("Pit failed to release after offensive turn");
            }
            if(hits==0||misses==0)throw new Exception("Pit coverage");
            ReviewFormation(2);
            var t=tactics;
            t.Learned=AdvancedSkill.FaultLine;
            t.Defense=false;t.First=true;t.NeedQuestion=true;t.Faith=t.MaxFaith;
            var enemy=t.Focus=t.Foes[0];
            enemy.Target=t.Hero;enemy.Done=false;enemy.Plan=T.Move.Strike;
            NewPhase();
            var choice=Choices("Skills").Single(c=>c.Name=="Fault Line");
            if(choice.Reason!=null)throw new Exception(choice.Reason);
            choice.Run();
            for(int i=0;i<32;i++)yield return i==10?"pit-preview":null;
            int hp=enemy.HP,spent=t.Spent;
            t.Resolve(S.FaultLine,4,true);
            if(t.Events.Single().cue!=T.Cue.Pit||enemy.Pending||enemy.HP!=hp||t.Spent-spent!=3||t.Options().Contains(S.FaultLine))
                throw new Exception("Pit test: "+t.Report);
            feedback="Correct";
            StartCoroutine(PlayTactics());
            int frame=0;
            while(playingMoves)yield return ++frame==15?"pit-fall":null;
            for(int i=0;i<32;i++)yield return i==10?"pit-open":null;
            AdvanceTactics();
            while(playingMoves)yield return null;
            if(t.Defense&&t.NeedQuestion)
            {
                if(enemy.Pending)throw new Exception("Dropped attacker still active");
                t.Resolve(S.Block,4,true);
                StartCoroutine(PlayTactics());
                while(playingMoves)yield return null;
                AdvanceTactics();
                while(playingMoves)yield return null;
            }
            while(t.Defense)
            {
                t.Resolve(S.Block,4,true);StartCoroutine(PlayTactics());
                while(playingMoves)yield return null;
                AdvanceTactics();while(playingMoves)yield return null;
            }
            if(!enemy.InPit||!cast[enemy].Pit||cast[enemy].Image.gameObject.activeSelf||t.Focus==enemy)
                throw new Exception("Captive resurfaced before the hero's opening");
            for(int i=0;i<30;i++)yield return i==15?"pit-offensive-opening":null;
            t.Resolve(S.Attack,1,false);StartCoroutine(PlayTactics());
            while(playingMoves)yield return null;
            AdvanceTactics();while(playingMoves)yield return null;
            if(cast[enemy].Pit||!cast[enemy].Image.gameObject.activeSelf)throw new Exception("Missing recovery");
            for(int i=0;i<30;i++)yield return i==15?"pit-return":null;
            Debug.Log("PASS Fault Line isolation through next offense, both initiative orders, targeting, cost and recovery");
        }
        private System.Collections.IEnumerator DecoyCheck()
        {
            reviewHero=HeroOccupation.Archaeologist;testSeed=37;
            ReviewFormation(2);
            var t=tactics;
            t.Defense=false;t.NeedQuestion=true;t.Faith=t.MaxFaith;NewPhase();
            Choice Button()=>Choices("Skills").Single(c=>c.Name.Contains("Fieldcraft"));
            void Check(bool ok,string why){if(!ok)throw new Exception("Decoy "+why);}
            Check(Button().Reason==null,"available "+Button().Reason);
            Button().Run();
            Check(t.Decoy.HP==6 && Button().Reason!=null&&dummy,"single deployment");
            for(int i=0;i<80;i++)yield return i==40?"decoy-idle":null;
            var bow=t.Foes[1];
            int old=t.Hero.HP;
            for(int j=0;j<6;j++)
            {
                if(j==1)
                {
                    t.Round++;t.Defense=false;NewPhase();
                    Check(Button().Name.Contains("Upgrade")&&Button().Reason==null,"upgrade "+Button().Reason);
                    Button().Run();
                    Check(t.Book.FieldcraftImproved&&t.Decoy.HP==4,"plate kept health");
                    for(int k=0;k<22;k++)yield return k==18?"decoy-steel":null;
                }
                if(j>=2)bow=t.Foes[0];
                t.Events.Clear();t.NeedQuestion=true;t.Defense=true;t.Focus=bow;tactic=S.Block;
                bow.Plan=T.Move.Strike;bow.Damage=j==4?6:2;bow.Power=FearSpecial.None;
                bow.Critical=j==1;bow.Target=t.Hero;
                Check(!t.Divert(bow,false,99)&&t.Divert(bow,false,0),"lure");
                StartCoroutine(PlayTactics());
                int f=0;
                while(playingMoves)
                {
                    f++;
                    yield return f==(j>=2?10:15)?"decoy-hit"+j:null;
                }
                Check(t.Hero.HP==old,"hero hit");
                if(j>0&&j<4)Check(t.Decoy.HP==4-j,"plate soak");
                if(j==0||j==1||!t.HasField)
                    for(int k=0;k<50;k++)yield return k==3?"decoy-recovery"+j:null;
                if(!t.HasField)break;
            }
            Check(!t.HasField&&!t.Book.FieldcraftActive,"break");
            t.Round+=2;Check(t.RebuildIn==1,"cooldown");t.Round++;
            Check(t.RebuildIn==0,"rebuild");
            Debug.Log("PASS Fieldcraft deploy, upgrade, direct hits, destruction and cooldown");
        }

        private System.Collections.IEnumerator CheckBow()
        {
            saveId=null;constructFighting=false;
            occupation=HeroOccupation.BibleScholar;occupationBackdrop?.SetActive(false);
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;
            var balance=new T.Balance();
            var archers=new[]{new T.Spec(BasicEnemy.Bowman,1)};
            int specials=0;
            for(int seed=1;seed<=1000;seed++)
            {
                var unit=new T(occupation,1,BoardChapter.Genesis,archers,0,seed,balance).Foes[0];
                if(!unit.Card.AssignedMoves.Contains(FearSpecial.RangingShot)||unit.Cost>unit.Fear)
                    throw new Exception("Bowman loadout "+seed);
                if(unit.Major)specials++;
            }
            if(specials==0||specials==1000)throw new Exception("Shot selection");
            Debug.Log("PASS L1 Bowman opening specials "+specials+"/1000");
            StartBattle(new BoardEncounter(run.Position,BasicEnemy.Bowman,1,FearSpecial.RangingShot,false));
            if(enemyIntroPanel.activeSelf)BeginBattle();
            var t=tactics;
            var a=t.Foes[0];
            foreach(var power in new[]{FearSpecial.None,FearSpecial.RangingShot,FearSpecial.RainingArrows})
            {
                foreach(var other in t.Foes)other.Done=other!=a;
                a.Plan=T.Move.Strike;a.Target=t.Hero;a.Done=false;a.Wait=0;
                a.Power=a.Card.TableMove=power;a.Fear=a.Cap;a.Cost=a.Card.GiftFearCost(power);
                a.Damage=2;a.Strike=1;
                t.Defense=t.NeedQuestion=true;t.Focus=a;
                NewPhase();
                var f=cast[a];
                int start=Time.frameCount;
                while(Time.frameCount<start+5)yield return null;
                t.SetQuestion(S.Block);t.Resolve(S.Block,4,true);
                StartCoroutine(PlayTactics());
                bool drew=false,flew=false;
                while(playingMoves)
                {
                    if(Time.frameCount>start+160)throw new Exception("Bow stalled");
                    if((f.Image.texture==f.DrawBow[1] || f.Image.texture==f.SkyBow[2])&&!drew)
                    {
                        drew=true;
                        yield return "bow-draw-"+power;
                    }
                    var arrows=theater.Cast<Transform>().Where(x=>x.name=="Bow flight"&&x.gameObject.activeInHierarchy).ToArray();
                    if(!flew && (power==FearSpecial.RainingArrows?arrows.Length>=4 && arrows.All(x=>((RectTransform)x).anchorMin.y<.93f):
                        arrows.Any(x=>Mathf.Abs(((RectTransform)x).anchorMin.x-.5f)<.08f)))
                    {
                        flew=true;
                        yield return "bow-flight-"+power;
                    }
                    yield return null;
                }
                if(!drew||!flew||a.Fear!=a.Cap-a.Cost)throw new Exception($"Bow {power}: draw {drew}, flight {flew}, Fear {a.Fear}");
                Debug.Log("PASS campaign Bowman "+power+" "+t.Report);
            }
        }

        private System.Collections.IEnumerator CheckSoloDecoy()
        {
            saveId=null;constructFighting=false;occupation=HeroOccupation.Archaeologist;
            run.SimulationLevel=3;occupationBackdrop?.SetActive(false);
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;groveSummoned=false;
            StartBattle(null);PreparePlaybackStage();
            for(int i=0;i<40;i++)yield return null;
            if(battle.EnemyAction)AdvancePlaybackTurn();
            battle.EnemyAction=false;
            if(!battle.TryActivateSustained(CombatTechnique.Fieldcraft))throw new Exception("Boss deployment unavailable "+battle.Turn);
            SyncField(battleStage.DecoyStage,battle.FieldHealth,battle.FieldcraftImproved);
            for(int i=0;i<18;i++)yield return null;
            yield return "decoy-boss";
            var source=battle.RandomIndex;
            battle.RandomIndex=n=>n==100?0:source?.Invoke(n)??UnityEngine.Random.Range(0,n);
            battle.EnemyAction=true;
            battle.IncomingWeapon=3;
            int hp=battle.WarriorHealth;
            battle.ResolveTabletop(false,QuestionDifficulty.Medium,run);
            if(battle.FieldHealth!=3 || battle.WarriorHealth!=hp)throw new Exception("Boss failed to hit decoy");
            bool contact=false;
            StartCoroutine(battleStage.Strike(false,false,false,()=>{
                contact=true;dummy.Strike(battle.FieldHealth,3,false);
            },decoyHit:true));
            int counter=0;
            float stop=Time.realtimeSinceStartup+12;
            while(counter<28 && Time.realtimeSinceStartup<stop)
            {
                if(contact&&++counter==3)yield return "decoy-boss-impact";
                yield return null;
            }
            if(!contact)throw new Exception("No decoy contact");
            Debug.Log("PASS chapter boss decoy");
        }

        private System.Collections.IEnumerable StartReviewBoss()
        {
            StartBattle(null);
            if(enemyIntroPanel.activeSelf)BeginBattle();
            float deadline=Time.realtimeSinceStartup+30;
            while(playingMoves&&Time.realtimeSinceStartup<deadline)yield return null;
            if(playingMoves||tactics==null||tactics.Foes.Count!=3||!tactics.Foes[0].Card.IsBoss||battlePanel.activeSelf)
                throw new Exception("Expected a campaign boss and two supports on the tactical HUD");
            tactics.First=tactics.NeedQuestion=true;tactics.Defense=false;tactics.Focus=tactics.Foes[0];
            NewPhase();
        }

        private System.Collections.IEnumerator BossHudCheck()
        {
            saveId=null;constructFighting=false;occupation=HeroOccupation.Archaeologist;
            run.SimulationLevel=6;occupationBackdrop?.SetActive(false);
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;groveSummoned=false;
            foreach(var step in StartReviewBoss())yield return step;
            for(int i=0;i<25;i++)yield return null;
            foreach(bool defense in new[]{false,true}){
                tactics.Defense=defense;tactics.NeedQuestion=true;NewPhase();
                yield return defense?"boss-defense":"boss-attack";
                foreach(string key in new[]{defense?"Reactions":"Skills","Gifts","Items"}){
                    categories[key].onClick.Invoke();
                    if(!flyout)throw new Exception("Missing boss "+key);
                    if(key=="Skills"){
                        if(Choices(key).Any(x=>x.Name=="Fault Line"&&string.IsNullOrEmpty(x.Reason)))throw new Exception("Boss capture allowed");
                        float opened=Time.unscaledTime;
                        while(Time.unscaledTime-opened<.16f)yield return null;
                        yield return "boss-skills";
                    }
                    CloseFlyout();
                }
            }
            ClearFormation();
            Debug.Log("PASS campaign boss attack, defense, skills, reactions, gifts and items");
        }

        private System.Collections.IEnumerator CheckCampaignWhip()
        {
            battleVitals.transform.parent.gameObject.SetActive(false);
            battlePanel.SetActive(false);
            CloseBattleView();
            StartBattle(new BoardEncounter(run.Position,BasicEnemy.Bowman,1,FearSpecial.RangingShot,false));
            if(enemyIntroPanel.activeSelf)BeginBattle();
            var t=tactics;
            t.Defense=false;t.NeedQuestion=true;t.Focus=t.Foes[0];
            NewPhase();
            t.SetQuestion(S.Attack);t.Resolve(S.Attack,4,true);
            Time.captureFramerate=30;
            StartCoroutine(PlayTactics());
            int spans=0;
            while(playingMoves)
            {
                if(battleStage.LashVisible && ++spans==5)yield return "campaign-whip";
                yield return null;
            }
            if(spans<5 || battleStage.LashVisible)throw new Exception("Whip span "+spans);
            Debug.Log("PASS tactical campaign whip and recovery "+spans);
            Time.captureFramerate=0;
        }

        private void AdvancePlaybackTurn()
        {
            if(!battle.EnemyAction) battle.TryCommitFaith(0);
            // A miss avoids a random Call for Aid prompt between the two HUD captures.
            battle.ResolveTabletop(battle.EnemyAction,QuestionDifficulty.VeryHard,run);
        }

        private System.Collections.IEnumerator CheckNightShadow()
        {
            saveId=null;
            constructFighting=false;
            occupation=HeroOccupation.ProdigalSon;
            occupationBackdrop?.SetActive(false);
            warriorHealth=HeroMaxHealth;
            warriorFaith=BoardMaxFaith;
            var shadow=run.Encounters.NightShadow;
            if(shadow==null)throw new Exception("Night watch missing");
            boardActors.ShowNightWatch(run.Encounters);
            var markerMap=(System.Collections.Generic.Dictionary<BoardEncounter,SpriteRenderer>)typeof(BoardActors).GetField("markers",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(boardActors);
            var marker=markerMap[shadow];var original=marker.transform.position;
            var from=shadow.Space;var to=BoardRun.Roads(chapter)[(int)from].First();shadow.MoveTo(to);
            float timeout=Time.realtimeSinceStartup+6;bool intermediate=false;
            while(Time.realtimeSinceStartup<timeout){
                var position=marker.transform.position;
                intermediate|=Vector3.Distance(position,original)>.01f&&Vector3.Distance(position,spaces[(int)to].position)>.01f;
                if(Vector3.Distance(position,spaces[(int)to].position)<.001f)break;
                yield return null;
            }
            if(!intermediate||Vector3.Distance(marker.transform.position,spaces[(int)to].position)>.001f)throw new Exception("Creature map travel snapped or failed");
            Debug.Log("DarknessMap PASS: original model marker traveled continuously to its committed graph destination.");
            StartBattle(shadow);
            int health=battle.EnemyHealth;
            if(!nightOpponent||!CanFightFormation||!enemyIntroPanel.activeSelf)throw new Exception("Shadow did not offer tactics");
            BeginBattle();
            if(tactics.Foes.Count!=1||tactics.Focus.HP<=health||!cast[tactics.Hero].Shade.isActiveAndEnabled||
                !cast[tactics.Focus].Shade.isActiveAndEnabled||cast[tactics.Focus].Creature!="RoaringLion"||cast[tactics.Focus].Tint!=Color.white||tactics.Focus.Card.EnemyUsesRangedWeapon)
                throw new Exception("Night shadow formation");
            yield return "hud-night-shadow";
            var lion=tactics.Focus;var figure=cast[lion];
            if(!lion.Dark||lion.Data.Rank!=1)throw new Exception("Lion classification");
            var originalPause=figure.StunFx.Paused;
            lion.Stun=1;
            figure.StunFx.TickPose(figure.Idle,true,.15f,false);
            if(!DarknessCreatureArt.Frames("RoaringLion","Stun").Contains(figure.Image.texture))throw new Exception("Lion stun identity");
            var frozen=figure.Image.texture;figure.StunFx.Paused=()=>true;
            figure.StunFx.TickPose(figure.Idle,true,.4f,false);
            if(figure.Image.texture!=frozen)throw new Exception("Paused lion changed pose");
            figure.StunFx.Paused=originalPause;lion.Stun=0;figure.StunFx.ResetPose();
            figure.Image.texture=figure.Idle;figure.Guard.Tick(figure.Image,figure.Idle,.2f,true);
            if(figure.Image.texture!=figure.Idle)throw new Exception("Lion reduced idle");
            tactics.Defense=true;tactic=TriviaBattle.Tactical.Skill.Block;
            tactics.Hero.HP--;tactics.Events.Clear();lion.Plan=TriviaBattle.Tactical.Move.Strike;lion.Target=tactics.Hero;lion.Pouncing=true;
            tactics.Events.Add((lion,tactics.Hero,"Strike -1",TriviaBattle.Tactical.Cue.Attack,tactics.Hero.HP,lion.Fear,tactics.Faith));
            StartCoroutine(PlayTactics());bool attacked=false;
            while(playingMoves){attacked|=figure.Attack.Contains(figure.Image.texture);yield return null;}
            if(!attacked)throw new Exception("Lion did not play its authored attack");
            yield return "lion-attack-recovered";
            tactics.Events.Clear();
            tactics.Events.Add((lion,tactics.Hero,"Roaring Fear resisted",TriviaBattle.Tactical.Cue.Creature,tactics.Hero.HP,lion.Fear,tactics.Faith));
            var heard=new System.Collections.Generic.List<string>();
            var previousCue=PrototypeAudio.ReviewCue;PrototypeAudio.ReviewCue=s=>heard.Add(s);
            bool roared=false;
            try{
                StartCoroutine(PlayTactics());
                while(playingMoves){roared|=DarknessCreatureArt.Frames("RoaringLion","Roar").Contains(figure.Image.texture);yield return null;}
                if(!roared||!heard.Any(s=>s.Contains("RoaringLionRoar")))throw new Exception("Lion roar animation/audio dispatch");
            }finally{PrototypeAudio.ReviewCue=previousCue;}
            tactics.Defense=false;tactic=TriviaBattle.Tactical.Skill.Attack;
            lion.HP=0;tactics.Finished=tactics.Won=true;tactics.Events.Clear();
            tactics.Events.Add((tactics.Hero,lion,"Strike -99",TriviaBattle.Tactical.Cue.Attack,0,lion.Fear,tactics.Faith));
            StartCoroutine(PlayTactics());bool fell=false;
            while(playingMoves){fell|=figure.Fall.Contains(figure.Image.texture);yield return null;}
            if(!fell||figure.Image.gameObject.activeSelf||figure.Shade.gameObject.activeSelf)throw new Exception("Lion terminal defeat");
            yield return "lion-defeated";
            Debug.Log("DarknessLion PASS: authored attack, stun, pause, reduced idle and terminal defeat; isolated synthetic outcomes.");

            ClearFormation();CloseBattleView();
            Debug.Log("PASS solo Roaring Lion, lieutenant health, melee profile and ground contacts");
        }

        private System.Collections.IEnumerator WidowOilCheck()
        {
            saveId=null;
            prayer=null;
            constructFighting=false;
            occupationBackdrop?.SetActive(false);
            occupation=reviewHero=HeroOccupation.FutureWarrior;
            run.SimulationLevel=7;
            gear=new HeroGear(1,2,7,default,new GearStorage());
            warriorHealth=HeroMaxHealth;
            edenPreparedRoll=run.RollNumber;
            RestoreBoardRenderers();
            boardPanel.SetActive(true);
            UpdateBoardDock();
            yield return null;

            const Treasure oil=Treasure.WidowOil;
            foreach(int start in new[]{16,10})
            {
                treasures=new TreasureInventory();
                treasures.Configure(7,occupation);
                treasures.TryAdd(oil);
                boardEffects=new EnvironmentalFear();
                activeBoonItem=null;
                warriorFaith=9;
                OpenInventory(1);
                InspectStack(oil);
                if(useSelected.interactable || !pouchDetails.text.Contains("Requires 10 Faith; you have 9."))
                    throw new Exception("Missing low Faith warning");
                warriorFaith=start;
                RefreshCharacter();
                if(!useSelected.interactable)throw new Exception("Oil unavailable with sufficient Faith");
                nextPouchUse=0;
                useSelected.onClick.Invoke();
                yield return null;
                if(warriorFaith!=start-10 || boardEffects.Boon!=BoardBoon.WidowOil || useSelected.interactable ||
                    !pouchDetails.text.Contains("Active") || !pouchDetails.text.Contains("1 Faith per space") ||
                    pouchDetails.text.Contains("Requires"))
                    throw new Exception($"Oil activation from {start} left {warriorFaith}: {pouchDetails.text}");
                yield return "oil-active-"+start;
                ClosePouch();
                if(!ApplyBoardStep(default) || warriorFaith!=start-9)throw new Exception("Oil step recovery");
                warriorFaith=16;
                OpenInventory(1);
                InspectStack(oil);
                nextPouchUse=0;
                PressPouchUse(oil);
                if(useSelected.interactable || warriorFaith!=16 || !pouchDetails.text.Contains("Active"))
                    throw new Exception("Active oil offered a second payment");
                ClosePouch();
            }
            // Replace the oil through the confirmation UI, then check the free rod toggle.
            OpenInventory(1);
            foreach(var item in new[]{Treasure.WidowMeal,Treasure.BoardManna,Treasure.BuddingRod})
            {
                warriorFaith=BoardMaxFaith;
                if(!treasures.TryAdd(item))throw new Exception("Cannot add "+item);
                RefreshCharacter();
                InspectStack(item);
                nextPouchUse=0;
                useSelected.onClick.Invoke();
                if(!boardEffectPrompt.activeSelf)throw new Exception("Missing replacement prompt for "+item);
                FinishBoardConfirmation(true);
                if(activeBoonItem!=item || boardEffects.Boon!=ItemBoon(item))throw new Exception("Replacement failed for "+item);
                if(item!=Treasure.BuddingRod && (useSelected.interactable || !pouchDetails.text.Contains("Active") ||
                    !pouchDetails.text.Contains("1 HP per space") || pouchDetails.text.Contains("Requires")))
                    throw new Exception("Incorrect active healing effect for "+item);
            }
            warriorFaith=0;
            RefreshCharacter();
            if(!useSelected.interactable)throw new Exception("Rod toggle disabled");
            nextPouchUse=0;
            useSelected.onClick.Invoke();
            if(boardEffects.Boon!=BoardBoon.None || warriorFaith!=0)throw new Exception("Free rod toggle failed");
            ClosePouch();
            Debug.Log("PASS WidowOil low Faith, activation from 16 and 10, step recovery, reopening, meal, manna and rod");
        }

        private System.Collections.IEnumerator WindowLayoutCheck()
        {
            if(LayoutKey!="CombatLayout.v1.InventoryQA")throw new Exception("Use the isolated review layout");
            saveId=null;
            occupationBackdrop?.SetActive(false);
            foreach(int length in new[]{5,6,7,11,15,16})
            {
                var old=new LayoutSettings{actionSize=8,inventorySteps=3};
                old.positions[0]=new Vector2(.23f,.49f);
                Array.Resize(ref old.positions,length);
                layout=new LayoutSettings();
                ReadLayout(JsonUtility.ToJson(old));
                if(layout.positions.Length!=samples.Length||layout.positions[0]!=old.positions[0]||
                    layout.listSize!=5||layout.inventorySteps!=3||layout.positions[(int)LayoutPart.CombatList].x>=0)
                    throw new Exception("Layout migration "+length);
            }
            layout=new LayoutSettings();
            reviewHero=HeroOccupation.Minister;testSeed=42;
            ReviewFormation(2);
            if(tactics.Defense)tactics.Next();
            NewPhase();
            OpenExitMenu();
            OpenLayoutEditor();
            yield return null;
            lockButton.onClick.Invoke();
            for(int i=0;i<samples.Length&&editingPart!=LayoutPart.TurnOrder;i++)partButton.onClick.Invoke();
            if(editingPart!=LayoutPart.TurnOrder)throw new Exception("Cannot reach turn order");
            for(int i=0;i<10;i++)linkButton.onClick.Invoke();
            MovePart(editingPart,new Vector2(32,-16));
            if(layout.turnSize!=10||linkButton.interactable)throw new Exception("Turn order resize");
            yield return "turn-arrange";
            partButton.onClick.Invoke();
            if(editingPart!=LayoutPart.CombatList)throw new Exception("Cannot reach combat lists");
            for(int i=0;i<4;i++)sizeButton.onClick.Invoke();
            MovePart(editingPart,new Vector2(-80,16));
            if(layout.listSize!=-4||sizeButton.interactable||layout.positions[(int)editingPart].x<0)
                throw new Exception("Combat list resize");
            previewButton.onClick.Invoke();
            if(layout.listSize!=0||layout.positions[(int)editingPart].x>=0)throw new Exception("Automatic reset");
            linkButton.onClick.Invoke();
            MovePart(editingPart,new Vector2(10,4));
            yield return "list-arrange";
            var previousPart=editingPart;
            int previousSize=layout.size;
            foreach(var part in new[]{LayoutPart.Question,LayoutPart.Result})
            {
                editingPart=part;
                var sample=samples[(int)part];
                foreach(int size in new[]{3,0,2})
                {
                    layout.size=size;
                    RefreshLayoutEditor();
                    Canvas.ForceUpdateCanvases();
                    var ink=sample.GetComponentsInChildren<UnityEngine.UI.Image>();
                    if(!ink.Any(image=>image.sprite==InkSprite("parchment"))||!sample.GetComponent<LayoutDragHandle>())
                        throw new Exception("Missing draggable manuscript page "+part);
                    if(!sample.GetComponentsInChildren<ManuscriptButton>().Any()||
                        sample.GetComponentsInChildren<ManuscriptButton>().Any(button=>button.GetComponentInParent<CanvasGroup>().blocksRaycasts))
                        throw new Exception("Interactive sample "+part);
                    foreach(var button in sample.GetComponentsInChildren<ManuscriptButton>())
                        if(((RectTransform)button.transform).rect.width<72)throw new Exception("Collapsed "+part+" button "+button.name);
                    yield return part.ToString().ToLowerInvariant()+"-"+size+"-arrange";
                }
            }
            layout.size=previousSize;
            editingPart=previousPart;
            RefreshLayoutEditor();
            Debug.Log("PASS manuscript question and result samples at Small, Normal and Extra Large");
            string saved=JsonUtility.ToJson(layout);
            CloseLayoutEditor();
            CloseExitMenu();
            layout=new LayoutSettings();LoadLayout();
            if(JsonUtility.ToJson(layout)!=saved)throw new Exception("Window layout save/load");
            yield return null;
            var focus=tactics.Focus;
            categories["Inspect"].onClick.Invoke();
            if(!detail||hovered!=focus)throw new Exception("Inspect failed to open the selected target");
            categories["Inspect"].onClick.Invoke();
            if(hovered!=null||tactics.Focus!=focus)throw new Exception("Inspect changed the target");
            ToggleList("Skills");
            for(int frame=0;frame<10;frame++)yield return null;
            CheckMinisterIcons();
            yield return "formation";
            var bind=flyout.GetComponentsInChildren<ManuscriptButton>().Single(b=>b.name=="Cast Out");
            bind.OnPointerEnter(new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current));
            bind.GetComponent<CommandHover>().OnPointerEnter(null);
            if(!flyHint.gameObject.activeSelf||bind.image.sprite!=InkSprite("row-selected"))
                throw new Exception("Missing focused skill or explanation");
            if(tactics.CastTargets().Count()!=2||tactics.Foes.Any(x=>rings[x].gameObject.activeSelf!=tactics.CastTargets().Contains(x)))
                throw new Exception("Cast Out preview does not match valid targets");
            yield return "selected";
            CloseFlyout();
            if(tactics.Focus!=focus||tactics.Foes.Any(x=>rings[x].gameObject.activeSelf!=Highlighted(x)))
                throw new Exception("Closing the list changed the target");
            foreach(var key in new[]{"Items","Gifts","Reactions","Orders"})
            {
                if(key=="Items")ToggleList(key);else HudCase(key.ToLowerInvariant());
                if(!flyout)throw new Exception(key+" list missing");
                yield return "formation-"+key;
                CloseFlyout();
            }
            ClearFormation();CloseBattleView();
            saveId=null;constructFighting=false;occupation=HeroOccupation.Minister;
            chapter=BoardChapter.Genesis;run=new BoardRun(90210,chapter){SimulationLevel=6};
            race=null;crossingSpirit=-1;groveSummoned=false;altarDefense=false;
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;
            // Verify automatic placement independently of the pinned list in the formation test.
            layout.positions[(int)LayoutPart.CombatList]=new LayoutSettings().positions[(int)LayoutPart.CombatList];
            layout.turnSize=layout.listSize=0;
            foreach(var step in StartReviewBoss())yield return step;
            categories["Skills"].onClick.Invoke();
            for(int i=0;i<10;i++)yield return null;
            CheckMinisterIcons();
            float width=layoutScreen.rect.width;
            float start=flyout.anchoredPosition.x,end=start+flyout.rect.width*flyout.localScale.x;
            if(start<width*(cast[tactics.Hero].Foot.x+.04f)||end>width*(tactics.Foes.Min(f=>cast[f].Foot.x)-.04f))
                throw new Exception("Automatic skill list covers a fighter");
            var immune=flyout.GetComponentsInChildren<ManuscriptButton>().Single(b=>b.name=="Cast Out");
            immune.GetComponent<CommandHover>().OnPointerEnter(null);
            if(immune.interactable||!immune.transform.Find("lock")||!flyHint.GetComponentInChildren<TMPro.TMP_Text>().text.Contains("immune"))
                throw new Exception("Missing boss lock or reason");
            yield return "campaign-boss";
            Debug.Log("PASS migration, editor controls, automatic reset, persisted layout, shared formation and campaign boss windows and icons");
        }

        private void CheckMinisterIcons()
        {
            TickTauntMarks();
            if(rings[tactics.Focus].GetComponent<UnityEngine.UI.RawImage>().texture!=InkSprite("target-primary").texture)
                throw new Exception("Missing primary target artwork");
            var buttons=flyout.GetComponentsInChildren<UnityEngine.UI.Button>();
            foreach(var entry in new[]{("Blessed",10),("Divine Intervention",9),("Rebuke Darkness",26)})
            {
                var image=buttons.Single(b=>b.name==entry.Item1).GetComponentInChildren<UnityEngine.UI.RawImage>();
                int k=entry.Item2%20;
                int rows=entry.Item2>=20?3:4;
                if(image.texture.name!=(rows==3?"GearAtlas":"StatusAtlas") ||
                    image.uvRect!=new Rect(k%4*.25f,(rows-1-k/4)/(float)rows,.25f,1f/rows))
                    throw new Exception("Unexpected skill art for "+entry.Item1);
            }
        }

        private void CheckWindowBounds()
        {
            var ribbon=turnRibbon;
            if(!flyout||!ribbon||ribbon.GetComponent<UnityEngine.UI.Image>().sprite!=InkSprite("initiative"))throw new Exception("Missing shared windows");
            var old=layout;
            try
            {
                layout=JsonUtility.FromJson<LayoutSettings>(JsonUtility.ToJson(old));
                foreach(int step in new[]{-4,0,10})
                foreach(var point in new[]{Vector2.zero,Vector2.one,Vector2.one*.5f})
                {
                    layout.listSize=layout.turnSize=step;
                    layout.positions[(int)LayoutPart.TurnOrder]=layout.positions[(int)LayoutPart.CombatList]=point;
                    PlaceCombatFrame(ribbon,LayoutPart.TurnOrder);
                    TrackFlyout();
                    foreach(var window in new[]{ribbon,flyout})
                    {
                        var end=window.anchoredPosition+Vector2.Scale(window.rect.size,window.localScale);
                        var size=layoutScreen.rect.size;
                        float scale=Mathf.Min(size.x/1920,size.y/1080)*(1+.05f*step);
                        if(!Mathf.Approximately(window.localScale.x,scale)||end.x>size.x+.01f||end.y>size.y+.01f||
                            window.anchoredPosition.x<0||window.anchoredPosition.y<0)
                            throw new Exception("Window off screen or incorrect scale "+window.name);
                    }
                }
            }
            finally
            {
                layout=old;
                PlaceCombatFrame(ribbon,LayoutPart.TurnOrder);
                TrackFlyout();
                if(tactics!=null)ArrangePlates();
                Canvas.ForceUpdateCanvases();
            }
        }

        private System.Collections.IEnumerator InitiativeCheck()
        {
            saveId=null;
            occupationBackdrop?.SetActive(false);
            var card=questions.First(q=>q.Format==QuestionFormat.MultipleChoice);
            var clockTest=new TriviaBattle.InitiativeOrder();
            foreach(var timer in new[]{new TriviaAttempt(card,15),new TriviaAttempt(card,30),new TriviaAttempt(card,10,1.5)})
            {
                timer.StartTimer(200);
                bool accelerated=timer.Allowance==10;
                if(accelerated)timer.AddTime(5);
                double elapsed=timer.Allowance*.4/(accelerated?1.5:1);
                if(!timer.TrySubmit(card.CorrectAnswerId,200+elapsed))throw new Exception("Timer input");
                clockTest.RecordAnswer(timer);
            }
            if(clockTest.Score!=6||Math.Abs(clockTest.MeanElapsed-.4)>1e-8)throw new Exception("Extended or accelerated question timing");
            var timeout=new TriviaAttempt(card,8);
            timeout.StartTimer(10);timeout.TryExpire(18);clockTest.RecordAnswer(timeout);
            if(clockTest.Score!=4||clockTest.Accuracy!=.75)throw new Exception("Timeout accuracy");
            Debug.Log("PASS 15s, 30s, shortened, accelerated and extended answer clocks and timeout");
            testSeed=42;
            foreach(var hero in new[]{HeroOccupation.Minister,HeroOccupation.FutureWarrior,HeroOccupation.Archaeologist,
                HeroOccupation.BibleScholar,HeroOccupation.ProdigalSon})
            {
                reviewHero=hero;
                ReviewFormation(hero==HeroOccupation.Minister?2:4);
                var t=tactics;
                if(hero==HeroOccupation.Minister)
                {
                    if(t.Defense)t.Next();
                    NewPhase();
                    ToggleList("Skills");
                    for(int i=0;i<12;i++)yield return null;
                    if(!flyout)throw new Exception("Minister skill list missing");
                    yield return "skills";
                    CloseFlyout();
                }
                while(t.Round<4||t.First)t.Next();
                if(hero==HeroOccupation.FutureWarrior)t.Initiative.BankParry(4);
                if(hero==HeroOccupation.ProdigalSon)
                {
                    if(!t.Initiative.Quickened)throw new Exception("Quickened unavailable");
                    t.Initiative.BankParry(4);
                    t.Initiative.BankHaste();
                }
                t.Initiative.RecordAnswer(hero!=HeroOccupation.BibleScholar,false,10,15);
                if(hero==HeroOccupation.Archaeologist)t.Initiative.BankLog();
                NewPhase();
                yield return null;
                yield return "boundary-"+hero;
                t.Next();
                NewPhase();
                yield return null;
                yield return "roll-"+hero;
            }
            reviewHero=HeroOccupation.BibleScholar;
            ReviewFormation(4);
            var fight=tactics;
            var caster=fight.Foes[2];
            caster.Data.Job=T.Role.Saboteur;
            while(fight.Round<3){caster.Fear=caster.Cap=5;caster.Wait=0;fight.Next();}
            if(fight.HasteCaster!=caster)throw new Exception("Missing Haste warning");
            fight.Focus=caster;
            if(!fight.Defense)fight.Next();
            NewPhase();
            yield return null;
            yield return "haste-warning";
            if(!fight.Options().Contains(S.Rebuke))throw new Exception("Cannot choose Scriptural Rebuke");
            Debug.Log("PASS Initiative ribbon across five heroes, next roll, bonuses, Haste warning, Rebuke and Minister skills");
        }

        private System.Collections.IEnumerator DefenseFaithCheck()
        {
            TriviaBattle.DefenseFaithQA();
            saveId=null;
            constructFighting=false;
            occupationBackdrop?.SetActive(false);
            occupation=reviewHero=HeroOccupation.FutureWarrior;
            run.SimulationLevel=6;
            var storage=new GearStorage{armorWear=GearPiece.Durability(2)};
            storage.Put(0,new GearPiece{rank=2,wear=13});
            storage.Put(1,new GearPiece{weapon=true,rank=1});
            storage.Put(7,new GearPiece{rank=2,resistance=ChestResistance.Blessed});
            gear=new HeroGear(1,2,6,default,storage);
            warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;
            edenPreparedRoll=run.RollNumber;
            RestoreBoardRenderers();
            boardPanel.SetActive(true);
            UpdateBoardDock();
            yield return null;
            yield return "broken";
            OpenInventory(2);
            yield return null;
            if(!gearAction.interactable||selectedGear!=7||gear.Worn(false).HP!=0)throw new Exception($"Spare selection: {selectedGear}, unlocked {GearUnlocked}, moving {moving}, covered {PouchCovered}");
            yield return "spare";
            gearAction.onClick.Invoke();
            ClosePouch();
            if(gear.Worn(false).HP!=GearPiece.Durability(2)||boardHeroIdentity.text.Contains("broken"))throw new Exception("Spare swap");
            ReviewFormation(4);
            var t=tactics;
            t.Defense=false;t.NeedQuestion=true;t.Focus=t.Foes[0];t.Faith=6;
            ChooseSkill(S.Cleave);
            var choice=FormationChoice().Split(new[]{" | "},StringSplitOptions.None);
            if(choice[1]!="attack"||choice[2]!="Cleave"||!choice[4].Contains("Cleave:4")||!choice[4].Contains("Truth:3")||
                !choice[4].Contains("Power:7")||choice[8]!="4")throw new Exception("Invalid skill choices: "+FormationChoice());
            yield return null;
            yield return "pair";
            t.Foes[1].HP=0;
            DisplayTactics();
            yield return null;
            yield return "gap";
            t.Defense=true;
            ChooseSkill(S.Block);
            yield return null;
            yield return "block";
            t.Defense=false;ChooseSkill(S.Attack);
            SelectUnit(t.Foes[3]);
            var selected=t.Focus;
            if(selected!=t.Foes[3])throw new Exception("Could not select rear target");
            t.First=true;t.Next();ChooseSkill(S.Block);
            if(t.Focus!=selected||!FormationChoice().Contains(" | defense | Block | "))throw new Exception("Defensive target changed");
            t.First=true;t.Next();ChooseSkill(S.Truth);
            if(t.Focus!=selected)throw new Exception("Lost selected target on offense");
            yield return null;
            yield return "truth";
            Debug.Log("PASS DefenseFaith equipment reminder, manual swap, tactical previews, target retention and skill choices");
        }

        private System.Collections.IEnumerator CampaignHudCheck(bool boxer)
        {
            Time.captureFramerate=20;
            saveId=null;
            constructFighting=false;
            occupation=boxer?HeroOccupation.ProdigalSon:HeroOccupation.Minister;
            if(boxer)run.SimulationLevel=6;
            occupationBackdrop?.SetActive(false);
            warriorHealth=HeroMaxHealth;
            warriorFaith=BoardMaxFaith;
            var foe=run.Encounters.All.First(e=>!e.Defeated&&e!=run.Idol?.Bearer);
            int count=run.Encounters.All.Count(x=>x.Defeated);
            StartBattle(foe);
            if(!CanFightFormation||!enemyIntroPanel.activeSelf)throw new Exception("Expected campaign offer");
            BeginBattle();
            if(tactics?.Foes.Count!=(boxer?4:2))throw new Exception("Wrong group");
            var t=tactics;
            bool demonstrated=false;
            int prev=Time.frameCount;
            while(Time.frameCount<prev+6)yield return null;
            Debug.Log("Campaign HUD deployed");
            if(boxer){t.Ready=true;Summon(true,false);}
            for(int turn=0;turn<40&&!t.Finished;turn++)
            {
                while(playingMoves)yield return null;
                if(boxer&&t.Sword!=null&&t.Shield==null&&!t.Called&&t.Faith>0)
                {
                    t.Ready=true;Summon(false,false);
                }
                if(!t.NeedQuestion)throw new Exception("Support phase awaiting input");
                if(!t.Defense)
                {
                    categories["Items"].onClick.Invoke();
                    flyout.GetComponentsInChildren<UnityEngine.UI.Button>().First(x=>x.name=="Open Pouch").onClick.Invoke();
                    if(!pouchPanel.activeSelf)throw new Exception("Items missing");
                    ClosePouch();
                    if(!boxer&&!demonstrated){
                        prev=Time.frameCount;while(Time.frameCount<prev+13)yield return null;
                        categories["Skills"].onClick.Invoke();
                        prev=Time.frameCount;while(Time.frameCount<prev+26)yield return null;
                        flyout.GetComponentsInChildren<UnityEngine.UI.Button>().First(x=>x.name==t.Label(S.Prayer)&&x.interactable).onClick.Invoke();
                        int before=t.Faith;
                        SelectUnit(t.Living.Last());
                        prev=Time.frameCount;while(Time.frameCount<prev+22)yield return null;
                        if(t.Faith!=before||tactic!=S.Prayer)throw new Exception("Preview changed Faith");
                        demonstrated=true;
                    }
                }
                else if(t.Options().Contains(S.Light)&&t.Faith>=t.Cost(S.Light))tactic=S.Light;
                AskTactics(4);
                if(trivia==null)throw new Exception("No campaign question");
                prev=Time.frameCount;
                while(Time.frameCount<prev+22||!answerButtons.Any(b=>b.interactable&&b.gameObject.activeInHierarchy))yield return null;
                if(activeQuestion.IsOrdered)
                {
                    int blank=0;
                    foreach(string id in activeQuestion.WordOrder.ToArray())
                    {
                        SelectVerseWord(Array.FindIndex(displayedChoices,c=>c.Id==id));
                        PlaceVerseWord(blank++);
                    }
                    SubmitVerse();
                }
                else SubmitAnswer(Array.FindIndex(displayedChoices,c=>c.Id==activeQuestion.CorrectAnswerId));
                if(trivia!=null)throw new Exception("Answer did not resolve");
                prev=Time.frameCount;
                while(playingMoves)
                {
                    if(Time.frameCount>prev+1500)throw new Exception($"Stalled action menu={MenuIsOpen} dt={Time.deltaTime} scale={Time.timeScale} story={storyRunning} round={t.Round} {t.Report}");
                    yield return null;
                }
                prev=Time.frameCount;while(Time.frameCount<prev+12)yield return null;
                AdvanceTactics();
            }
            if(!boxer&&!demonstrated)throw new Exception("No skill selected");
            if(boxer&&t.Calls!=2)throw new Exception("Companion test");
            if(!t.Won||tactics!=null||battle!=null||!foe.Defeated||run.Encounters.All.Count(x=>x.Defeated)!=count+1||
               warriorHealth!=t.Hero.HP||warriorFaith!=t.Faith||gear.Worn(false).HP!=t.Armor.HP)
                throw new Exception("Campaign settlement failed "+t.Report);
            Debug.Log("PASS campaign tactical victory, HP, Faith, wear and one map contact. Questions "+t.Questions);
        }
        private System.Collections.IEnumerator TradeSupportReview()
        {
            saveId=null;
            occupationBackdrop?.SetActive(false);
            treasures=new TreasureInventory();
            treasures.TryAdd(Treasure.ProvisionBasket);
            treasures.TryAdd(Treasure.PaulHandkerchief);
            int calls=0;
            OfferLoot(Treasure.PiercingSpear,"Review",_=>calls++,true);
            if(!lootPanel.activeSelf)throw new Exception("Expected full pouch");
            replaceButtons[(int)Treasure.PaulHandkerchief].onClick.Invoke();
            if(calls!=0||treasures.Count(Treasure.PiercingSpear)>0)throw new Exception("Preview mutated inventory");
            yield return null;
            yield return "loot-compare";
            confirmLoot.onClick.Invoke();
            confirmLoot.onClick.Invoke();
            if(calls!=1||treasures.Count(Treasure.PiercingSpear)==0||treasures.Count(Treasure.PaulHandkerchief)!=0)throw new Exception("Exchange failed");
            OfferLoot(Treasure.PaulHandkerchief,"Review",_=>calls++,true);
            FinishLoot("Pass");
            if(calls!=2||treasures.Count(Treasure.PiercingSpear)==0)throw new Exception("Pass failed");
            Debug.Log("PASS loot preview, confirmation, repeat and pass");
            var storage=new GearStorage{vault=new[]{new GearPiece{weapon=true,rank=2}}};
            storage.Put(0,new GearPiece{weapon=true,rank=1});
            storage.Put(5,new GearPiece{rank=2,wear=3,resistance=ChestResistance.Burn});
            gear=new HeroGear(2,2,3,default,storage);
            visitingSanctuary=true;sanctuary.SetActive(true);
            OpenMerchant();SelectTradeTab(TradeTab.Sell);
            int silver=campaignLoot.Silver;
            InspectMerchantItem(merchantHeld.Count+1,false);
            TradeMerchantSelection();
            if(campaignLoot.Silver!=silver||!gear.Storage.At(5).HasValue)throw new Exception("Premature sale");
            yield return null;
            yield return "sell-armor";
            TradeMerchantSelection();
            if(campaignLoot.Silver!=silver+4 || gear.Storage.At(5).HasValue || gear.Storage.vault.Length!=1 || gear.Armor!=2)
                throw new Exception("Wrong armor sale");
            InspectMerchantItem(merchantHeld.Count,false);TradeMerchantSelection();TradeMerchantSelection();
            if(campaignLoot.Silver!=silver+7||gear.Storage.At(0).HasValue||gear.Weapon!=2)throw new Exception("Weapon sale");
            merchantPanel.SetActive(false);visitingSanctuary=false;
            Debug.Log("PASS confirmed gear sales and slot isolation");
            var oldRun=run;
            var oldChapter=chapter;
            chapter=BoardChapter.Noah;
            occupation=HeroOccupation.FutureWarrior;
            constructFighting=false;
            betweenBoards=false;
            campaignLoot.ChangeSilver(8);
            int before=campaignLoot.Silver;
            foreach(bool pass in new[]{false,true})
            {
                run=new BoardRun(17,chapter,30517);
                typeof(BoardRun).GetProperty("Position").SetValue(run,BoardSpace.Inn);
                warriorHealth=24;warriorFaith=11;
                PromptEdenInn();LeaveSanctuary(true);FinishBoardConfirmation(true);
                for(int i=0;i<4;i++)
                {
                    if(!questionPanel.activeInHierarchy || trivia==null || innStay?.Answered!=i ||
                       (int)activeQuestion.Difficulty!=i || campaignLoot.Silver!=before)throw new Exception("Noah quiz "+i);
                    if(i==0 && pass)yield return "noah-inn";
                    trivia=null;questionPanel.SetActive(false);
                    ResolveInnQuestion(pass);
                    if(i<3)OpenInnQuestion();
                }
                ShowInnResult();AdvanceInn();AdvanceInn();
                if(campaignLoot.Silver!=before-(pass?4:0)||warriorHealth!=(pass?HeroMaxHealth:24)||
                    warriorFaith!=(pass?BoardMaxFaith:11)||run.InnWaitMinutes!=(pass?960:0))
                    throw new Exception("Noah checkout "+pass);
                Debug.Log("PASS Noah four questions, checkout "+pass);
            }
            run=oldRun;chapter=oldChapter;boardPanel.SetActive(false);
            var trial=new T.Balance();
            if(trial.cleave!=4)throw new Exception("Cleave price");
            T Fight()=>new T(HeroOccupation.FutureWarrior,2,0,new[]{new T.Spec(BasicEnemy.FalseProphet,1),new T.Spec(BasicEnemy.FutureThug,1)},1,43,trial);
            foreach(var move in new[]{T.Move.Mend,T.Move.Cleanse,T.Move.Empower})
            {
                var fight=Fight();
                var caster=fight.Foes[0];var friend=fight.Foes[1];
                if(move==T.Move.Mend)friend.HP-=4;
                if(move==T.Move.Cleanse)friend.Stun=1;
                if(move!=T.Move.Empower){fight.First=false;fight.Next();}
                if(caster.Plan!=move||caster.Target!=friend||caster.Cost!=1)throw new Exception("Bad plan "+move);
                fight.Defense=true;fight.NeedQuestion=true;
                fight.Resolve(S.Block,3,true);
                if(caster.Fear!=1||move==T.Move.Mend&&friend.HP!=friend.Max-1||
                    move==T.Move.Cleanse&&(friend.NeedsCleanse||!friend.Done)||
                    move==T.Move.Empower&&!friend.Empowered)throw new Exception("Bad result "+move);
                if(move==T.Move.Empower)
                {
                    fight.First=false;fight.Next();fight.Defense=true;fight.NeedQuestion=true;
                    if(friend.Damage<4||friend.Damage>trial.damage[1])throw new Exception("Buff preview");
                    fight.Resolve(S.Block,3,true);
                    if(friend.Empowered)throw new Exception("Buff not spent");
                }
                Debug.Log("PASS campaign plan and resolution "+move);
            }
            var support=SupportPhaseCheck();
            while(support.MoveNext())yield return support.Current;
        }

        private bool reviewSupportCaster;
        private System.Collections.IEnumerator SupportPhaseCheck()
        {
            Time.captureFramerate=20;
            reviewHero=HeroOccupation.BibleScholar;
            testSeed=37;
            foreach(string scenario in new[]{"fallen","protect","mixed","mend","cleanse","empower","reinforce"})
            {
                reviewSupportCaster=scenario is "mend" or "cleanse" or "empower";
                ReviewFormation(2);
                reviewSupportCaster=false;
                var t=tactics;
                var guard=t.Foes[0];var ally=t.Foes[1];
                guard.Plan=scenario switch{"mend"=>T.Move.Mend,"cleanse"=>T.Move.Cleanse,"empower"=>T.Move.Empower,"reinforce"=>T.Move.Reinforce,_=>T.Move.Protect};
                guard.Done=false;guard.Cost=0;
                if(scenario=="cleanse")ally.Stun=1;
                guard.Target=scenario=="reinforce"?guard:ally;
                ally.Done=scenario!="mixed";ally.Plan=T.Move.Strike;ally.Target=t.Hero;
                ally.HP=scenario=="fallen"?0:ally.Max-3;
                t.Focus=guard;t.Defense=false;t.First=true;
                t.Next();
                // Start the defensive phase, including when initiative put it first.
                if(scenario!="fallen")t.First=true;
                int round=t.Round,faith=t.Faith,questions=t.Questions,actions=t.Actions;
                NewPhase();
                if(scenario=="mixed"){
                    if(playingMoves||!t.NeedQuestion||!t.Defense||t.Actions!=actions||!control.gameObject.activeSelf)
                        throw new Exception("Mixed attack bypassed the question");
                }else{
                    if(scenario!="fallen"&&!playingMoves)throw new Exception("Missing support playback");
                    int start=Time.frameCount;
                    bool captured=false;
                    while(playingMoves){
                        if(!captured && Time.frameCount-start>=14 && scenario is "mend" or "cleanse" or "empower")
                        {captured=true;yield return "fear-"+scenario;}
                        if(Time.frameCount>start+100)throw new Exception($"Support playback stalled {scenario} menu={MenuIsOpen} dt={Time.deltaTime} scale={Time.timeScale}");
                        yield return null;
                    }
                    if(reviewing||!t.NeedQuestion||!control.gameObject.activeSelf||cardQuestion||t.Questions!=questions||t.Faith!=faith)
                        throw new Exception("Unexpected support prompt or charge");
                    if(scenario=="fallen"&&(t.Round!=round+1||t.Actions!=actions||ally.ProtectedBy!=null)
                        ||scenario=="protect"&&ally.ProtectedBy!=guard
                        ||scenario=="mend"&&ally.HP!=ally.Max
                        ||scenario=="reinforce"&&(t.Foes.Count!=3||!cast.ContainsKey(t.Foes[2])))
                        throw new Exception("Support result "+scenario);
                }
                Debug.Log("PASS support phase "+scenario);
            }
            Time.captureFramerate=0;
        }
        private bool archaeologistDodgeReview;
        private System.Collections.IEnumerator ArchaeologistDodgeCheck()
        {
            bool previous=reduceStoryMotion;
            float previousScale=Time.timeScale;
            try{
                foreach(string prefix in new[]{"FieldWhip","CopperWhip","FieldWhipVest","CopperWhipVest"})
                foreach(ArchaeologistEvasion.Clip clip in Enum.GetValues(typeof(ArchaeologistEvasion.Clip)))
                    if(PrototypeArt.ReadFrames("ArchaeologistDodge/"+prefix+clip,Mathf.RoundToInt(ArchaeologistEvasion.Duration(clip)*20)+1).Any(x=>!x))
                        throw new Exception("Missing articulated dodge "+prefix+clip);
                foreach(float speed in new[]{1f,.5f})
                foreach(string scenario in new[]{"melee","ranged","heavy","hat","pinned","partial","failed","multiple","reduced"})
                {
                    Time.timeScale=speed;reduceStoryMotion=scenario=="reduced";
                    reviewHero=HeroOccupation.Archaeologist;testSeed=37;ReviewFormation(2);
                    battleStage.SetField(chapter,speed<1);
                    var t=tactics;var attacker=t.Foes[scenario is "ranged" or "pinned"?1:0];
                    foreach(var foe in t.Foes){
                        foe.Done=scenario!="multiple"&&foe!=attacker;foe.Prepared=false;
                        foe.Target=t.Hero;foe.Plan=T.Move.Strike;foe.Cost=0;foe.Power=FearSpecial.None;
                        foe.Card.TableMove=FearSpecial.None;foe.Strike=scenario=="partial"?5:2;foe.Damage=4;
                        foe.Data.Job=scenario=="heavy"?T.Role.Brute:foe==t.Foes[1]?T.Role.Archer:T.Role.Guardian;
                    }
                    t.Faith=t.MaxFaith;t.Defense=true;t.NeedQuestion=true;t.Focus=attacker;
                    NewPhase();tactic=scenario is "ranged" or "pinned"?S.Block:S.Dodge;archaeologistSuccessfulDodges=scenario is "hat" or "pinned"?7:0;
                    var figure=cast[t.Hero];var home=figure.Foot;
                    t.SetQuestion(tactic);t.Resolve(tactic,scenario=="partial"?1:4,scenario!="failed");
                    int hp=t.Hero.HP,questions=t.Questions,faith=t.Faith;
                    StartCoroutine(PlayTactics());int frame=0;bool seen=false;
                    while(playingMoves){
                        if(++frame>3000)throw new Exception("Dodge sequence stalled");
                        if(frame==6&&scenario=="heavy"){
                            Time.timeScale=0;yield return null;yield return null;
                            var pausedPose=figure.Image.texture;
                            for(int pauseFrame=0;pauseFrame<3;pauseFrame++)yield return null;
                            if(figure.Image.texture!=pausedPose)throw new Exception("Dodge moved while paused");
                            Time.timeScale=speed;
                        }
                        if(GameObject.Find("Ability activation"))throw new Exception("Wind activation remained");
                        string name=figure.Image.texture?.name??"";
                        bool pose=name.Contains("Sidestep")||name.Contains("NearMiss")||name.Contains("Roll")||name.Contains("SaveHat")||name.Contains("PinnedHat")||name.Contains("Graze")||name.Contains("Failed");
                        if(pose&&!seen&&frame>12){seen=true;yield return "dodge-"+scenario+(speed<1?"-half":"");}
                        if(Vector3.Distance(figure.Foot,home)>.0001f)throw new Exception("Dodge changed assigned position");
                        yield return null;
                    }
                    if(!seen&&!reduceStoryMotion)throw new Exception("Missing dodge pose "+scenario);
                    if(t.Hero.HP!=hp||t.Questions!=questions||t.Faith!=faith)throw new Exception("Animation altered combat result");
                    Debug.Log("PASS articulated Archaeologist "+scenario+" speed "+speed);
                    for(int pause=0;pause<8;pause++)yield return null;
                }
                Time.timeScale=1;reduceStoryMotion=false;
                ClearTacticalUI();cast.Clear();tactics=null;saveId=null;constructFighting=false;
                occupation=HeroOccupation.Archaeologist;run.SimulationLevel=6;
                warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;StartBattle(null);PreparePlaybackStage();
                foreach(string scenario in new[]{"melee","ranged","heavy","partial","failed"}){
                    bool ranged=scenario=="ranged",correct=scenario!="failed",damaged=scenario is "partial" or "failed";
                    battleStage.Show(run.Position,occupation,ranged?BasicEnemy.Bowman:BasicEnemy.Warrior,chapter,equipmentClip:EquippedCombatClip);
                    battleStage.SetField(chapter,false);RefreshSiege();
                    Canvas.ForceUpdateCanvases();var groundHome=battleStage.ReviewHeroGround();float groundTravel=0,groundBack=groundHome.y;
                    bool done=false;int contacts=0;
                    System.Collections.IEnumerator ChapterDodge(){
                        yield return battleStage.Strike(false,!damaged,false,()=>contacts++,
                            special:scenario=="heavy"?FearSpecial.FallingDebris:FearSpecial.None,
                            dodgeAttempt:true,dodgeCorrect:correct,dodgeDamaged:damaged,rangedDefense:ranged);
                        done=true;
                    }
                    StartCoroutine(ChapterDodge());int frame=0;
                    while(!done){
                        if(++frame>500)throw new Exception("Chapter dodge stalled");
                        var ground=battleStage.ReviewHeroGround();groundTravel=Mathf.Max(groundTravel,ground.x-groundHome.x);groundBack=Mathf.Max(groundBack,ground.y);
                        yield return frame==12?"chapter-dodge-"+scenario:frame==19&&scenario=="heavy"?"chapter-roll-landing":null;
                    }
                    if(scenario=="heavy"&&(groundTravel<.06f||groundBack>.72f||Vector2.Distance(groundHome,battleStage.ReviewHeroGround())>.005f))
                        throw new Exception($"Chapter roll ground mismatch home={groundHome} travel={groundTravel} back={groundBack} finish={battleStage.ReviewHeroGround()}");
                    if(contacts!=1)throw new Exception("Chapter dodge changed contact count");
                    Debug.Log("PASS chapter Archaeologist dodge "+scenario);
                }
            }finally{reduceStoryMotion=previous;Time.timeScale=previousScale;}
        }
        private System.Collections.IEnumerator ReactionReview()
        {
            Time.captureFramerate=24;
            testSeed=37;
            foreach(HeroOccupation hero in Enum.GetValues(typeof(HeroOccupation)))
            foreach(var move in new[]{S.Block,S.Dodge,S.Parry,S.Cleave,S.Attack})
            {
                if(archaeologistDodgeReview&&(hero!=HeroOccupation.Archaeologist||move!=S.Dodge))continue;
                bool attack=move is S.Cleave or S.Attack;
                if(attack&&hero!=HeroOccupation.FutureWarrior||move==S.Parry&&hero==HeroOccupation.Minister)continue;
                reviewHero=hero;ReviewFormation(2);
                var t=tactics;
                var guard=t.Foes[0];var friend=t.Foes[1];
                foreach(var a in t.Foes)
                {
                    a.Done=a!=guard;a.Prepared=false;a.Target=t.Hero;a.Plan=T.Move.Strike;
                    a.Strike=2;a.Damage=2;a.Cost=0;a.Power=FearSpecial.None;a.Fear=a.Cap;
                }
                guard.Card.TableMove=guard.Power=hero==HeroOccupation.Archaeologist&&move==S.Parry?FearSpecial.DreadBlade:FearSpecial.None;
                t.Faith=t.MaxFaith;t.Defense=!attack;t.NeedQuestion=true;
                t.Focus=move==S.Attack?friend:guard;
                if(move==S.Attack){friend.ProtectedBy=guard;friend.Guard=1;friend.Soak=0;friend.Evade=false;}
                NewPhase();tactic=move;
                var f=cast[t.Hero];var g=cast[guard];
                if(f.StaffGuard.Any(x=>!x))throw new Exception("Missing guard "+hero);
                int ready=Time.frameCount+10;
                while(Time.frameCount<ready)yield return null;
                t.SetQuestion(move);t.Resolve(move,4,true);feedback="Correct";
                StartCoroutine(PlayTactics());
                int limit=Time.frameCount+3000;
                bool braced=false,covered=false;
                while(playingMoves)
                {
                    if(Time.frameCount>limit)throw new Exception($"Reaction stalled {hero} {move} dt={Time.deltaTime} unscaled={Time.unscaledDeltaTime} menu={MenuIsOpen} pose={f.Image.texture?.name} story={storyRunning} events={t.Events.Count} scale={Time.timeScale}");
                    if(archaeologistDodgeReview&&GameObject.Find("Ability activation"))throw new Exception("Dodge still plays wind activation");
                    if(!braced&&(f.Image.texture==f.StaffGuard[3]||hero==HeroOccupation.Archaeologist&&move==S.Dodge&&(f.Image.texture.name.Contains("Roll")||f.Image.texture.name.Contains("Sidestep"))))
                    {
                        braced=true;
                        if(!reduceStoryMotion&&hero!=HeroOccupation.Archaeologist&&move is (S.Dodge or S.Parry))
                        {
                            float displacement=f.Shade.rectTransform.anchorMin.x+f.Shade.rectTransform.anchorMax.x-2*f.Foot.x;
                            if(move==S.Dodge?displacement>=0:displacement<=0)throw new Exception("Missing footwork "+hero+move);
                        }
                        if(archaeologistDodgeReview)yield return "archaeologist-dodge"+(reduceStoryMotion?"-reduced":"");
                        if(hero==HeroOccupation.FutureWarrior)yield return "elias-"+move;
                    }
                    if(move==S.Attack&&Mathf.Abs(g.Shade.rectTransform.anchorMin.y+.016f-cast[friend].Foot.y+.012f)<.002f)
                    {
                        if(g.Attack.Contains(g.Image.texture))throw new Exception("Cover swung a sword");
                        if(!covered)yield return "elias-cover";
                        covered=true;
                    }
                    yield return null;
                }
                if((!attack&&!braced)||(move==S.Attack&&!covered))throw new Exception("Missing pose "+hero+" "+move+" "+t.Report);
                if(Mathf.Abs(g.Shade.rectTransform.anchorMin.y+.016f-g.Foot.y)>.001f)throw new Exception("Guard did not return");
                int until=Time.frameCount+5;
                while(Time.frameCount<until)yield return null;
                if(move==S.Cleave)
                {
                    var r=f.Image.rectTransform;
                    var foot=r.TransformPoint(Rect.NormalizedToPoint(r.rect,new Vector2(.479f,.233f)));
                    var mat=f.Image.material;
                    if(Vector3.Distance(foot,f.Shade.rectTransform.position)>.005f*r.rect.height||
                        Mathf.Abs(mat.GetFloat("_Faith")-(float)t.Faith/(t.MaxFaith+t.Reserved))>.001f||mat.GetTexture("_Zones").name!=f.Image.texture.name)
                        throw new Exception("Elias contact or light "+mat.GetFloat("_Faith")+" "+f.Image.texture.name+" "+mat.GetTexture("_Zones").name+" "+foot+" "+f.Shade.rectTransform.position);
                    yield return "elias-cleave";
                    foreach(bool warning in new[]{true,false})
                    {
                        t.Defense=true;t.Faith=0;guard.Done=false;guard.Cost=warning?2:0;
                        NewPhase();yield return null;yield return null;
                        if((g.Image.material.shader.name=="InvisibleWars/SpiritLight")!=warning||f.Image.material.GetFloat("_Faith")!=0)
                            throw new Exception("Wrong warning state "+warning);
                        yield return warning?"elias-fear":"elias-empty";
                    }
                }
                Debug.Log("PASS tactical reaction "+hero+" "+move);
            }
            Time.captureFramerate=0;
        }
        private System.Collections.IEnumerator ScholarBlockCheck()
        {
            reviewHero=HeroOccupation.BibleScholar;
            testSeed=37;
            foreach(int attacker in new[]{0,1,2})
            {
                ReviewFormation(2);
                var t=tactics;
                var source=t.Foes[attacker%2];
                foreach(var foe in t.Foes)foe.Done=foe!=source;
                source.Target=t.Hero;source.Plan=T.Move.Strike;source.Cost=0;
                source.Power=FearSpecial.None;source.Strike=attacker==2?6:2;source.Damage=attacker==2?6:1;
                t.Defense=t.NeedQuestion=true;t.Focus=source;
                NewPhase();
                var f=cast[t.Hero];
                if(f.StaffGuard.Any(x=>!x)||f.StaffGuard.Length!=7)throw new Exception("Missing guard frames");
                int start=Time.frameCount;
                while(Time.frameCount<start+15)yield return null;
                t.SetQuestion(S.Block);
                t.Resolve(S.Block,4,true);
                if(!t.Events.Any(x=>x.cue==T.Cue.Block))throw new Exception("No staff contact");
                StartCoroutine(PlayTactics());
                bool raised=false,braced=false,recovered=false;
                while(playingMoves){
                    if(Time.frameCount>start+100)throw new Exception("Guard stalled");
                    var pose=f.Image.texture;
                    raised|=pose==f.StaffGuard[1]||pose==f.StaffGuard[2];
                    braced|=pose==f.StaffGuard[3];
                    recovered|=pose==f.StaffGuard[5]||pose==f.StaffGuard[6];
                    yield return null;
                }
                bool idle=f.Image.texture==f.Idle||f.Guard?.Showing(f.Image.texture)==true;
                if(!raised||!braced||!recovered||!idle)
                    throw new Exception($"Guard playback incomplete {raised}/{braced}/{recovered} final={f.Image.texture.name}");
                Debug.Log("PASS Scholar staff guard "+source.Name+" "+t.Report);
                start=Time.frameCount;
                while(Time.frameCount<start+10)yield return null;
            }
        }

        private System.Collections.IEnumerator CommandFeedbackCheck()
        {
            reviewHero=HeroOccupation.BibleScholar;
            foreach(string scenario in new[]{"Applied","Resisted","Missed","Interrupted","Fire","Gift"})
            {
                bool gift=scenario=="Gift",fire=scenario=="Fire",defense=scenario=="Interrupted";
                for(int seed=1;seed<=16;seed++){
                    testSeed=seed;
                    ReviewFormation(2);
                    var t=tactics;
                    t.Defense=defense;t.NeedQuestion=true;t.Focus=t.Foes[1];
                    t.Focus.Cost=0;
                    if(defense){
                        t.Focus.Plan=T.Move.Strike;t.Focus.Target=t.Hero;t.Focus.Cost=1;
                        t.Focus.Power=FearSpecial.None;t.Focus.Done=false;
                    }
                    t.Gift=t.Book.ChosenGift=SpiritGift.WorkingOfMiracles;
                    NewPhase();
                    if(gift){
                        var ability=Choices("Gifts").Single();
                        if(!string.IsNullOrEmpty(ability.Reason))throw new Exception(ability.Reason);
                        ability.Run();
                        break;
                    }
                    tactic=fire?S.Fire:S.Rebuke;
                    if(!t.Options().Contains(tactic))continue;
                    t.SetQuestion(tactic);
                    t.Resolve(tactic,4,scenario!="Missed");
                    if(seed==1)Debug.Log("Attempt "+scenario+" "+t.Rebuke+" chance "+t.Focus.Card.RebukeChance);
                    if(!fire&&t.Rebuke.ToString()!=scenario)continue;
                    feedback=scenario=="Missed"?"Incorrect":"Correct";
                    StartCoroutine(PlayTactics());
                    break;
                }
                if(!gift&&!playingMoves)throw new Exception("Missing fixture "+scenario);
                int start=Time.frameCount;
                while(playingMoves||Time.frameCount<start+26){
                    if(Time.frameCount>start+250)throw new Exception("Stalled "+scenario);
                    yield return null;
                }
                if(!gift&&!fire&&!feedback.Contains(tactics.RebukeText))throw new Exception("Missing result "+scenario);
                Debug.Log("PASS command feedback "+scenario+" "+tactics.Report);
                start=Time.frameCount;
                while(Time.frameCount<start+10)yield return null;
            }
        }

        private void VerifyTacticalAbilities()
        {
            foreach(var entry in new[]{
                (HeroOccupation.BibleScholar,S.Fire),(HeroOccupation.BibleScholar,S.Serpent),
                (HeroOccupation.FutureWarrior,S.Truth),(HeroOccupation.FutureWarrior,S.Cleave),
                (HeroOccupation.ProdigalSon,S.Flurry),(HeroOccupation.Archaeologist,S.Expose),
                (HeroOccupation.Minister,S.Prayer),(HeroOccupation.Minister,S.Darkness)})
            {
                var t=new T(entry.Item1,6,0,ReviewGroup(4),4,142,ruleset){Defense=false,NeedQuestion=true};
                t.Focus=t.Foes[0];t.Connect(null,run);
                var skill=entry.Item2;
                int faith=t.Faith,price=t.Cost(skill);
                t.SetQuestion(skill);
                t.Resolve(skill,4,true);
                if(t.Spent!=price||t.Faith!=Math.Min(t.MaxFaith,faith-price+3)||t.Questions!=1)
                    throw new Exception("Incorrect payment or reward "+skill);
                if(skill==S.Fire&&t.Foes.Any(x=>x.HP==x.Max))throw new Exception("Area attack missed a target");
                if(skill==S.Truth&&t.Foes.Skip(1).Any(x=>x.HP!=x.Max))throw new Exception("Single strike hit another target");
            }
            var m=new T(HeroOccupation.BibleScholar,6,0,ReviewGroup(2),2,243,ruleset){Defense=false,NeedQuestion=true,Gift=SpiritGift.WorkingOfMiracles};
            m.Connect(null,run);
            int cap=m.MaxFaith;
            if(m.ActivateGift(FearSpecial.None)==null||m.Reserved!=12||m.MaxFaith!=cap-12)throw new Exception("Reservation missing");
            if(m.ActivateGift(FearSpecial.None)==null||m.Reserved!=0||m.MaxFaith!=cap)throw new Exception("Reservation not released");
            Debug.Log("PASS five-class payments, single and area targets, question modifiers, Miracle reservation");
        }
        private void HudCase(string key)
        {
            reviewHero=key switch{"scholar" or "gifts"=>HeroOccupation.BibleScholar,"knight"=>HeroOccupation.FutureWarrior,"minister"=>HeroOccupation.Minister,"archaeologist"=>HeroOccupation.Archaeologist,_=>HeroOccupation.ProdigalSon};
            ReviewFormation(key=="duel"?1:4);
            var t=tactics;
            if(key is "orders" or "companions" or "eight" or "hover" or "defense" or "attack" or "selected")
            {
                t.Call(false);t.Called=false;t.Ready=true;t.Call(true);
            }
            if(key is "eight" or "hover" or "selected")
            {
                t.Friends.Add(new T.Unit{Id=3,HP=12,Max=14,Name="Minister",Level=6});
                t.Foes[3].Name="4 Warrior";t.Foes[3].Data.Type=BasicEnemy.Warrior;
                cast[t.Foes[3]].Image.gameObject.SetActive(false);cast[t.Foes[3]].Shade.gameObject.SetActive(false);cast.Remove(t.Foes[3]);
            }
            t.Defense=key is "defense" or "companions" or "eight" or "hover" or "four" or "reactions";
            t.Gift=t.Book.ChosenGift=SpiritGift.WorkingOfMiracles;
            t.Learned=t.Book.FirstAdvancedSkill=AdvancedSkills.For(occupation).First;
            t.NeedQuestion=true;
            t.Focus=t.Foes[0];
            NewPhase();
            string menu=key switch{"orders"=>"Orders","gifts"=>"Gifts","reactions"=>"Reactions","scholar" or "minister" or "knight" or "archaeologist" or "prodigal"=>"Skills",_=>null};
            if(menu!=null){
                categories[menu].onClick.Invoke();
                if(!flyout)throw new Exception("No flyout "+menu);
                // The level-six Minister has both learned abilities in addition to the five base entries.
                if(key=="minister"){
                    var scroll=flyout.GetComponentInChildren<UnityEngine.UI.ScrollRect>();
                    Canvas.ForceUpdateCanvases();
                    if(scroll.content.rect.height<=scroll.viewport.rect.height)
                        throw new Exception("Expected more than five Minister skills for scrolling");
                    scroll.OnScroll(new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current){scrollDelta=new Vector2(0,-2)});
                    if(scroll.content.anchoredPosition.y<=0)throw new Exception("Wheel did not move");
                    categories[menu].onClick.Invoke();
                    if(flyout)throw new Exception("Toggle failed");
                    categories["Gifts"].onClick.Invoke();categories[menu].onClick.Invoke();
                    if(flyButton!=categories[menu].transform)throw new Exception("Menu switching failed");
                    var saved=layout.positions[(int)LayoutPart.ActionDock];
                    int steps=layout.actionSize;
                    foreach(var p in new[]{Vector2.zero,Vector2.one}){
                        layout.positions[(int)LayoutPart.ActionDock]=p;layout.actionSize=-2;
                        PlaceTacticalPanel(control,LayoutPart.ActionDock);TrackFlyout();
                        var corner=flyout.anchoredPosition;
                        var end=corner+Vector2.Scale(flyout.rect.size,flyout.localScale);
                        if(corner.x<0||corner.y<0||end.x>layoutScreen.rect.width||end.y>layoutScreen.rect.height)throw new Exception("Offscreen menu");
                    }
                    layout.positions[(int)LayoutPart.ActionDock]=saved;layout.actionSize=steps;
                    Debug.Log("PASS flyout wheel, toggle, category replacement and dock edges");
                }
            }
            if(key=="duel")VerifyTacticalAbilities();
            if(key=="selected")
            {
                var unit=t.Foes[1];
                tagLayer.Find("Model "+Title(unit)).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                if(t.Focus!=unit)throw new Exception("model targeting");
                plates[t.Foes[2]].GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                if(t.Focus!=t.Foes[2])throw new Exception("plate targeting");
            }
            if(key=="hover")
            {
                var unit=t.Foes.First(x=>x.Direct);
                var trigger=plates[unit].GetComponent<UnityEngine.EventSystems.EventTrigger>();
                trigger.OnPointerEnter(new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current));
                if(!detail||hovered!=unit)throw new Exception("hover failed");
            }
        }
        private void CheckHeroLayout(string key,bool open)
        {
            if(LayoutKey!="CombatLayout.v1.InventoryQA")throw new Exception("Use the isolated review layout");
            if(!open)
            {
                layout.actionSize=layout.listSize=0;
                editingPart=LayoutPart.ActionDock;
                CloseLayoutEditor();CloseExitMenu();
                Debug.Log("PASS "+key+" skill selection, cancel, live and resized Arrange UI portrait, class emblem and skill list");
                return;
            }
            var (portrait,skill)=key switch
            {
                "knight"=>("elias","Cleave"),"minister"=>("jonah-bell","Cast Out"),
                "scholar"=>("mairi","White Serpent"),"archaeologist"=>("mateo","Guided Survey"),
                "prodigal"=>("daniel","Flurry"),_=>throw new ArgumentException(key)
            };
            void Verify(RectTransform dock,RectTransform list)
            {
                Canvas.ForceUpdateCanvases();
                var image=dock.Find("Party/Portrait/"+portrait) as RectTransform;
                if(!image||!image.gameObject.activeInHierarchy||image.GetComponent<UnityEngine.UI.Image>().sprite!=InkSprite(portrait)
                    ||!dock.Find("Skills/"+HeroArt(occupation).emblem)||!list.Find("Viewport/Content/"+skill))
                    throw new Exception("Wrong portrait, class emblem or skills for "+key);
                var extent=Vector2.Scale(image.rect.size,image.lossyScale);
                if(extent.y<=0||Mathf.Abs(extent.x/extent.y-1)>.025f)throw new Exception("Distorted portrait "+key);
            }
            Verify(control,flyout);
            var button=flyout.Find("Viewport/Content/"+skill).GetComponent<UnityEngine.UI.Button>();
            int faith=tactics.Faith;
            if(!button.interactable)throw new Exception("Unexpected lock on "+skill);
            button.onClick.Invoke();
            if(flyout||tactic==Basic||tactics.Label(tactic)!=skill)throw new Exception("Selection failed "+skill);
            categories[tactics.Label(Basic)].onClick.Invoke();
            if(tactic!=Basic||tactics.Faith!=faith)throw new Exception("Cancel failed "+skill);
            OpenExitMenu();OpenLayoutEditor();
            editingPart=LayoutPart.CombatList;
            foreach(int steps in new[]{-4,10,0})
            {
                layout.actionSize=layout.listSize=steps;
                RefreshLayoutEditor();
                Verify(samples[(int)LayoutPart.ActionDock],samples[(int)LayoutPart.CombatList]);
            }
        }
        private void HudArrange(bool save)
        {
            if(!save)
            {
                OpenExitMenu();OpenLayoutEditor();layout.locked=false;
                foreach(var p in new[]{LayoutPart.ActionDock,LayoutPart.Plates})
                {
                    Steps(p)=-1;
                    MovePart(p,new Vector2(0,16));
                }
                return;
            }
            string expected=JsonUtility.ToJson(layout);
            CloseLayoutEditor();layout=new LayoutSettings();LoadLayout();
            if(expected!=JsonUtility.ToJson(layout))throw new Exception("HUD persistence");
            Debug.Log("PASS tactical HUD Arrange UI and saved layout");
        }
        private void CheckHud(string key)
        {
            ArrangePlates();
            PlaceTacticalPanel(control,LayoutPart.ActionDock);
            TrackFlyout();
            Canvas.ForceUpdateCanvases();
            var view=layoutScreen.rect.size;
            if(plates.Count!=tactics.Friends.Count+tactics.Foes.Count||key=="eight"&&plates.Count!=8)throw new Exception("Missing nameplate");
            foreach(var pair in plateBounds)
            {
                var rect=pair.Value;
                if(rect.xMin<0||rect.xMax>view.x||rect.yMin<0||rect.yMax>view.y||
                    plateBounds.Any(x=>x.Key!=pair.Key&&rect.Overlaps(x.Value)))throw new Exception("Nameplate collision "+key+" "+pair.Key.Name);
                foreach(var a in plates.Keys)
                {
                    var foot=cast[a].Foot;
                    var face=new Rect((foot.x-.04f*foot.z)*view.x,(foot.y+.12f*foot.z)*view.y,.08f*foot.z*view.x,.1f*foot.z*view.y);
                    if(rect.Overlaps(face))throw new Exception("Face collision "+key+" "+a.Name);
                }
            }
            if(flyout&&layout.positions[(int)LayoutPart.CombatList].x<0)
            {
                var scroll=flyout.GetComponentInChildren<UnityEngine.UI.ScrollRect>();
                if(scroll.content.rect.height>scroll.viewport.rect.height+1)
                {
                    if(!scroll.viewport.Find("Scroll").gameObject.activeInHierarchy)
                        throw new Exception("Invisible scroll indicator "+key);
                    float saved=scroll.verticalNormalizedPosition;
                    scroll.verticalNormalizedPosition=0;
                    if(scroll.content.anchoredPosition.y+scroll.viewport.rect.height<scroll.content.rect.height-1)
                        throw new Exception("Last skill unreachable "+key);
                    scroll.verticalNormalizedPosition=saved;
                }
                float end=flyout.anchoredPosition.x+flyout.rect.width*flyout.localScale.x;
                foreach(var foe in tactics.Living)
                {
                    var foot=cast[foe].Foot;
                    if(end>(foot.x-.04f*foot.z)*view.x+1)
                        throw new Exception("Automatic "+key+" list obscures "+Title(foe));
                }
            }
            var docks=new[]{control};
            for(int i=0;i<docks.Length;i++)
            {
                var dock=docks[i];
                var top=dock.anchoredPosition+Vector2.Scale(dock.rect.size,dock.localScale);
                if(top.x>view.x||top.y>view.y*.25f)
                    throw new Exception("Dock bounds "+dock.name+" "+top+" "+view);
            }
            foreach(var p in flyout?new[]{control,flyout}:docks)
            foreach(var label in p.GetComponentsInChildren<TMPro.TMP_Text>())
            {
                label.ForceMeshUpdate();
                if(label.isTextOverflowing||label.isTextTruncated)throw new Exception("Clipped "+key+" "+label.text);
            }
            Debug.Log("PASS tactical HUD "+key+" with "+plates.Count+" combatants");
        }
        private int ReviewStep()
        {
            var t=tactics;
            if(playingMoves)return 0;
            if(reviewing)
            {
                if(t.Finished)
                {
                    if(!t.Won||t.Combos==0||t.Sword?.Alive!=false||t.Intercepted==0)throw new Exception("Playback divergence");
                    Debug.Log($"PASS tactical film seed {testSeed} / {t.Questions} questions, {t.Combos} combos, {t.Intercepted} intercepted, {t.Actions} actions");
                    return -1;
                }
                AdvanceTactics();return 7;
            }
            if(cardQuestion)
            {
                AnswerTactics(!t.Defense||t.Round>7);return 1;
            }
            if(t.CanCall(false)||t.CanCall(true)){Summon(!t.CanCall(false),false);return 12;}
            DemoOrder(t);
            tactic=Demonstrate(t);
            DisplayTactics();
            if(!t.NeedQuestion)throw new Exception("Support phase awaiting input");
            return 10;
        }
    }
}
#endif
