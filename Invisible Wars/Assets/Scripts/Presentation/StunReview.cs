#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using T=InvisibleWars.TriviaBattle.Tactical;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        [Serializable] sealed class StunManifest {public StunActor[] actors;}
        [Serializable] sealed class StunActor {public string identity;}
        static void VerifyStunAssets(){
            string json=File.ReadAllText(Path.Combine(Application.dataPath,"../../art/blender/StunRecovery/manifest.json"));
            var manifest=JsonUtility.FromJson<StunManifest>("{\"actors\":"+json+"}");int frames=0;
            foreach(var actor in manifest.actors)foreach(string action in new[]{"Stunned","Recover"})for(int i=0;i<8;i++){
                string name=actor.identity+action+"_"+i.ToString("00");
                if(!Resources.Load<Texture2D>("PrototypeArt/Stunned/"+name))throw new Exception("Missing status pose "+name);
                if(!Resources.Load<Texture2D>((actor.identity.StartsWith("Knight")?"Elias/":"FaithZones/")+name))throw new Exception("Missing status mask "+name);
                frames++;
            }
            if(StunnedVisual.Pose(Texture2D.blackTexture,true,0,false,"UnregisteredActor")!=Texture2D.blackTexture)throw new Exception("Unknown actor substituted");
            Debug.Log($"PASS stun assets: {manifest.actors.Length} identities, {frames} status/recovery frames and masks; correct-model fallback");
        }
        private IEnumerator StunCheck(){
            TriviaBattle.ArchaeologistRulesQA();VerifyStunAssets();
            foreach(var hero in new[]{HeroOccupation.ProdigalSon,HeroOccupation.BibleScholar,HeroOccupation.FutureWarrior,HeroOccupation.Archaeologist,HeroOccupation.Minister}){
                reviewHero=hero;testSeed=40;ReviewFormation(2);var t=tactics;
                t.Defense=false;t.NeedQuestion=true;foreach(var a in t.Foes){a.Done=true;a.Plan=T.Move.Hold;}NewPhase();
                var units=t.Friends.Concat(t.Foes).Where(a=>a.Alive).ToArray();
                foreach(var a in units)a.Stun=2;
                prototypeAudio.PlayCompanionStun();
                var homes=units.ToDictionary(a=>a,a=>cast[a].Image.rectTransform.anchoredPosition);
                for(int frame=0;frame<30;frame++){
                    foreach(var a in units)if(cast[a].Image.rectTransform.anchoredPosition!=homes[a])throw new Exception("Stun moved formation");
                    yield return frame==20?"stunned-"+hero:null;
                }
                foreach(var a in units)if(!cast[a].Image.texture.name.StartsWith(cast[a].StunFx.Identity+"Stunned"))throw new Exception("Wrong stun model "+a.Name+" / "+cast[a].Image.texture.name);
                var focus=cast[t.Hero];var paused=focus.StunFx.Paused;focus.StunFx.Paused=()=>true;var held=focus.Image.texture;
                for(int i=0;i<6;i++){yield return null;if(focus.Image.texture!=held)throw new Exception("Stun pose advanced while paused");}focus.StunFx.Paused=paused;
                foreach(var a in units){a.Stun=0;a.StunPose=false;a.NeedsCleanse=false;}
                bool recovered=false;
                for(int i=0;i<22;i++){yield return i==5?"stun-recovery-"+hero:null;recovered|=focus.Image.texture.name.Contains("Recover_");}
                if(!recovered||focus.StunFx.Recovering)throw new Exception("Recovery did not complete for "+hero);
                reduceStoryMotion=true;t.Hero.Stun=1;
                for(int i=0;i<6;i++)yield return null;held=focus.Image.texture;
                for(int i=0;i<6;i++){yield return null;if(focus.Image.texture!=held)throw new Exception("Reduced stun animated");}
                t.Hero.Stun=0;for(int i=0;i<3;i++)yield return null;
                if(focus.StunFx.Recovering)throw new Exception("Reduced motion played recovery");reduceStoryMotion=false;
                t.Hero.Stun=1;for(int i=0;i<3;i++)yield return null;
                t.Hero.Stun=0;playingMoves=true;focus.Image.texture=focus.Hit[0];held=focus.Image.texture;
                for(int i=0;i<5;i++){yield return null;if(focus.Image.texture!=held)throw new Exception("Recovery overrode action");}
                playingMoves=false;focus.Image.texture=focus.Idle;
                for(int i=0;i<4;i++)yield return null;
                if(focus.StunFx.Recovering)throw new Exception("Cancelled recovery replayed after action");
                var cleansed=t.Foes.First();cleansed.Stun=1;for(int i=0;i<3;i++)yield return null;
                playingMoves=true;cleansed.Stun=0;for(int i=0;i<4;i++)yield return null;
                playingMoves=false;for(int i=0;i<3;i++)yield return null;
                if(cast[cleansed].Image.texture.name.Contains("Stunned_"))throw new Exception("Cleanse during another action left a stale stun pose");
                var fallen=t.Foes.Last();fallen.Stun=1;for(int i=0;i<3;i++)yield return null;
                fallen.HP=0;var image=cast[fallen].Image;image.texture=cast[fallen].Fall.Last();held=image.texture;
                for(int i=0;i<5;i++){yield return null;if(image.texture!=held)throw new Exception("Dead actor resumed animation");}
            }
            foreach(var hero in new[]{HeroOccupation.ProdigalSon,HeroOccupation.BibleScholar}){
                saveId=null;constructFighting=false;occupation=hero;
                if(tactics!=null){ClearTacticalUI();cast.Clear();tactics=null;}
                occupationBackdrop?.SetActive(false);run.SimulationLevel=6;
                warriorHealth=HeroMaxHealth;warriorFaith=BoardMaxFaith;groveSummoned=false;
                StartBattle(null);if(enemyIntroPanel.activeSelf)BeginBattle();if(!battle.Tabletop)battle.StartTabletop(true,run,true);
                for(int i=0;i<45;i++)yield return null;
                if(hero==HeroOccupation.ProdigalSon){
                    var party=battle.EscortFight;if(party==null)throw new Exception("Missing chapter escorts");
                    party.Sword.Stun=party.Shield.Stun=2;prototypeAudio.PlayCompanionStun();
                    for(int i=0;i<24;i++)yield return i==15?"chapter-companion-stun":null;
                    if(!chapterSword.texture.name.StartsWith("AzrielStunned")||!chapterShield.texture.name.StartsWith("ShamarStunned"))throw new Exception("Chapter companion model mismatch");
                    party.Sword.Stun=party.Shield.Stun=0;
                    for(int i=0;i<22;i++)yield return i==6?"chapter-companion-recovery":null;
                    if(chapterSwordStun.Recovering||chapterShieldStun.Recovering)throw new Exception("Chapter recovery stalled");
                }else{
                    var g=battle.Elior;if(g==null)throw new Exception("Missing chapter Elior");g.Stunned=true;prototypeAudio.PlayCompanionStun();
                    for(int i=0;i<24;i++)yield return i==15?"chapter-elior-stun":null;
                    if(!soloElior.texture.name.StartsWith("EliorStunned"))throw new Exception("Elior chapter stun missing");
                    g.Stunned=false;for(int i=0;i<22;i++)yield return i==6?"chapter-elior-recovery":null;
                }
            }
            // Preview specialized enemy identities through the shared chapter stage.
            occupation=HeroOccupation.Archaeologist;constructFighting=false;
            StartBattle(null);if(enemyIntroPanel.activeSelf)BeginBattle();
            constructFighting=true;
            if(soloElior)soloElior.gameObject.SetActive(false);
            foreach(int kind in Enumerable.Range(0,13)){
                int celestial=kind<7?kind:-1;
                battleStage.Show(run.Position,occupation,kind<9?null:BasicEnemy.Warrior,
                    celestial>=0?(BoardChapter)celestial:BoardChapter.Genesis,
                    angelTrial:kind==7,groveSpirit:kind==8,crossingSpirit:kind>=10?kind-10:-1);
                if(kind==9)battleStage.UsePilferer();
                battleStage.SetField(BoardChapter.Genesis,kind%2==1);
                battleStage.SetStunPresentation(true);prototypeAudio.PlayCompanionStun();
                for(int i=0;i<24;i++)yield return i==16?"specialized-stun-"+kind:null;
                battleStage.SetStunPresentation(false);
                for(int i=0;i<20;i++)yield return i==5?"specialized-recovery-"+kind:null;
            }
            Debug.Log("PASS stun graphics: five heroes, companions, chapter escorts/Elior, specialized enemies, fixed formation, pause, reduced motion, recovery completion, action priority and terminal-state priority");
        }
    }
}
#endif
