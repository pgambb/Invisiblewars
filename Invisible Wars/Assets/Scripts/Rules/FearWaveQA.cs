#if UNITY_EDITOR
using System;
using System.Linq;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        public static void FearWaveQA()
        {
            void Check(bool ok,string label){if(!ok)throw new Exception("Party defense "+label);}
            int shared=0,skips=0;
            for(int seed=1;seed<=120;seed++){
                bool scholar=seed>80;
                var g=scholar?new EliorState(6):null;
                var t=new T(scholar?HeroOccupation.BibleScholar:HeroOccupation.ProdigalSon,6,0,
                    new[]{new T.Spec(BasicEnemy.Warrior,5)},3,seed,new T.Balance(),
                    guardian:g,escort:scholar?null:new T.Escort());
                t.Defense=t.First=t.NeedQuestion=true;
                var f=t.Focus=t.Foes[0];
                f.Done=false;f.Plan=T.Move.Strike;f.Power=f.Card.TableMove=FearSpecial.LightningStorm;
                f.Target=t.Hero;f.Damage=4;f.Strike=7;f.Fear=10;f.Cost=5;f.HP=f.Max=100;
                int before=t.Hero.HP,tier=1+seed%4;
                bool correct=seed%3!=0;
                t.Resolve(S.Block,tier,correct);
                var wave=t.Waves[f];
                Check(wave.Saves.Count==(scholar?1:2),"roll count");
                Check(wave.Saves.All(s=>s.Face>=1&&s.Face<=4&&s.Bonus==(correct?tier-1:0)),"die or bonus");
                if(wave.Shared){shared++;Check(!scholar&&t.Hero.HP==before,"double hit");}
                var stunned=wave.Saves.Where(s=>s.Stunned).ToArray();
                if(stunned.Length==0)continue;
                skips+=stunned.Length;
                t.Defense=false;t.NeedQuestion=true;t.Focus=f;
                t.Resolve(S.Attack,2,true);
                Check(t.Events.Count(e=>e.cue==T.Cue.Skip)==stunned.Length,"skip count");
                Check(stunned.All(s=>s.Ally.Stun==0&&!t.Rolls.ContainsKey(s.Ally)),"skip consumed");
            }
            foreach(bool scholar in new[]{false,true}){
                var run=new BoardRun(42){SimulationLevel=6};
                var b=new TriviaBattle(true,40,24,0,scholar?HeroOccupation.BibleScholar:HeroOccupation.ProdigalSon,5);
                b.ConfigureHero(6,0,false,0);
                int init=0;
                b.RandomIndex=sides=>sides==6?(init++%2==0?0:5):sides-1;
                b.StartTabletop(true,run,true);
                if(scholar)b.Elior=new EliorState(6);
                else b.JoinDaniel(run,BoardChapter.Genesis,BasicEnemy.Warrior,1);
                b.TableMove=FearSpecial.FallingDebris;b.EnemyStrike=7;b.IncomingWeapon=4;
                b.ResolveTabletop(true,QuestionDifficulty.Hard,run);
                Check(b.ChapterWave?.Saves.Count==(scholar?1:2)&&b.ChapterWave.Saves.All(s=>s.Bonus==2&&s.Target==7),
                    "chapter falling debris "+b.Occupation);
            }
            foreach(var move in new[]{FearSpecial.RainingArrows,FearSpecial.FrostGale,FearSpecial.WaterWave,
                FearSpecial.CinderWave,FearSpecial.StormField,FearSpecial.LightningStormII,FearSpecial.HailOfStones}){
                Check(SweepsParty(move),"missing area attack "+move);
                var wave=new FearWave(move);
                wave.Defend(null,new EliorState(6),7,4,4,true,1,false,0,0);
                Check(wave.Saves.Single().Stunned==(move is FearSpecial.StormField or FearSpecial.LightningStormII or FearSpecial.HailOfStones),
                    "stun family "+move);
                var protectedAlly=new EliorState(6);
                wave.Defend(null,protectedAlly,7,4,1,false,1,false,0,10);
                Check(!protectedAlly.Stunned&&wave.Saves.Last().Lost==0,"protected "+move);
            }
            Check(!SweepsParty(FearSpecial.RangingShot),"single target");
            Check(skips>0&&shared>0&&shared<80,"coverage");
            Check(UnityEngine.Resources.Load<UnityEngine.AudioClip>("PrototypeAudio/CompanionStun")!=null,"sound");
            UnityEngine.Debug.Log($"PASS party defense, 120 volleys, {shared} shared, {skips} stuns");
        }
    }
}
#endif
