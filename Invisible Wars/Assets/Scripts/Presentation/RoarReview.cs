#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        IEnumerator RoarCheck()
        {
            TriviaBattle.ProvokingRoarQA();
            foreach(string name in new[]{"Warrior","FutureThug","Hewer","Overseer","FallenAngel","Bowman","FalseProphet","Firebrand","PitchBearer","RopeCutter","ScaffoldWrecker","FalseGuide","CampInfiltrator","RavineAmbusher"})
                for(int i=0;i<45;i++)if(!Resources.Load<Texture2D>($"ProvokingRoar/{name}/{i:000}"))throw new Exception("Missing Roar frame "+name+"/"+i);
            foreach(string name in new[]{"RoarChallenge","RoarGround","ProvokingRoar"})
                if(!Resources.Load<AudioClip>("PrototypeAudio/"+name))throw new Exception("Missing roar audio "+name);
            foreach(bool reduced in new[]{false,true}){
                reduceStoryMotion=reduced;
                PrepareFormation(4,true);
                var t=tactics;var tank=t.Foes[0];
                foreach(var foe in t.Foes){foe.HP=foe.Max=100;foe.Done=true;foe.Wait=0;foe.NeedsCleanse=false;}
                tank.Fear=tank.Cap=20;tank.Done=false;tank.Plan=T.Move.Taunt;tank.Cost=5;tank.Target=t.Hero;
                t.Focus=tank;t.Defense=t.NeedQuestion=true;
                t.Resolve(S.Block,1,false);
                if(t.Taunter!=tank||t.TauntTurns!=2)throw new Exception("Roar fixture did not activate");
                playingMoves=true;reviewing=false;
                bool done=false;
                IEnumerator Play(){yield return PresentRoar(tank,"Provoking Roar - TAUNTED!");done=true;}
                StartCoroutine(Play());
                float start=Time.time;bool wave=false,chains=false;
                while(!done){
                    float elapsed=Time.time-start;
                    if(elapsed>5)throw new Exception("Roar presentation stalled");
                    if(!wave&&elapsed>=1.3f){wave=true;yield return reduced?"roar-reduced-wave":"roar-wave";}
                    else if(!chains&&elapsed>=1.85f){chains=true;yield return reduced?"roar-reduced-lock":"roar-chains";}
                    else yield return null;
                }
                playingMoves=false;t.Defense=false;t.Focus=t.Foes[1];t.EnforceTaunt();DisplayTactics();
                if(t.Focus!=tank||t.CanSelectEnemy(t.Foes[1]))throw new Exception("Taunt target lock absent");
                for(int i=0;i<12;i++)yield return null;
                yield return reduced?"roar-reduced-status":"roar-status";
                t.Book.HarmfulStatuses(t.Board).Single(s=>s.Name=="Taunted").Clear();
                DisplayTactics();
                if(t.Taunter!=null||t.TauntImmunity!=1||!t.CanSelectEnemy(t.Foes[1]))throw new Exception("Cleanse failed to unlock targets");
                for(int i=0;i<10;i++)yield return null;
                yield return "roar-cleansed";
            }
            Debug.Log("PASS Roar graphics/audio assets, full and reduced motion, target indicators, cleanse unlock and immunity");
        }
    }
}
#endif
