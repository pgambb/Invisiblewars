#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
namespace InvisibleWars {
    public sealed partial class BoardPrototypeController {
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
        IEnumerator CampaignBossCheck(){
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
                int wait=0;while(playingMoves){if(++wait>400)throw new Exception("Boss initial phase stalled");yield return null;}
                var t=tactics;if(t==null||t.Foes.Count!=3)throw new Exception("Boss not tactical: "+board);
                var boss=t.Foes[0];
                if(boss.Max!=Math.Max(1,(hp*80+50)/100)||boss.Guard!=guard||boss.Soak!=soak||!boss.Card.IsBoss||boss.Card==battle||!boss.Card.AssignedMoves.SequenceEqual(moves))throw new Exception($"Boss configuration changed: {board}, HP {boss.Max}/{hp}, Guard {boss.Guard}/{guard}, Soak {boss.Soak}/{soak}");
                if(t.Foes[1].Data.Job!=T.Role.Guardian||t.Foes[2].Data.Job!=T.Role.Mender)throw new Exception("Boss support roles missing");
                if(t.Foes.Skip(1).Count(x=>x.Data.Rank==1)<1||t.Foes.Skip(1).Any(x=>x.Data.Rank is not (0 or 1)))throw new Exception("Campaign boss support rank mismatch");
                if(Title(boss)!=battleEnemyName)throw new Exception("Boss identity changed");
                t.First=t.NeedQuestion=true;t.Defense=false;t.Focus=boss;t.Faith=t.MaxFaith;
                if(!t.Options().Contains(S.Flurry))throw new Exception("Boss Flurry unavailable");
                tactic=S.Flurry;DisplayTactics();
                yield return "boss-"+board;
                if(board==BoardChapter.Genesis){
                    t.SetQuestion(tactic);int paid=t.Spent;t.Resolve(tactic,4,true);
                    if(t.Spent-paid!=t.Cost(S.Flurry)||!t.Events.Any(e=>e.from==t.Hero&&e.to==boss))throw new Exception("Boss Flurry did not resolve");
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
                tactic=S.Flurry;DisplayTactics();t.SetQuestion(tactic);t.Resolve(tactic,4,true);
                if(!t.Finished||!t.Won)throw new Exception("Final supports did not finish encounter: "+board);
                battle.SyncFormation(t);StartCoroutine(PlayTactics());while(playingMoves)yield return null;
                AdvanceTactics();
                if(tactics!=null||battle.Turn!=BattleTurn.Victory||!storyEndingButton.gameObject.activeInHierarchy)throw new Exception("Boss completion handoff failed: "+board);
                yield return "boss-complete-"+board;
                Debug.Log("PASS campaign tactical boss "+board+": support formation, configured stats/loadout, Flurry available, completion handoff");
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
