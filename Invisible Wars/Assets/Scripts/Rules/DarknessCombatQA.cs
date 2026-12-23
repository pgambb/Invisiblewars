#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEngine;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        public static void DarknessCombatQA()=>Tactical.CheckDarknessCombat();
        internal sealed partial class Tactical
        {
            internal static void CheckDarknessCombat()
            {
                void Check(bool ok,string why){if(!ok)throw new Exception("Darkness combat: "+why);}
                Spec Profile(string c,int rank)=>new(c=="RoaringLion"?BasicEnemy.FutureThug:BasicEnemy.FalseProphet,5,rank,Role.Brute){Creature=c,Supernatural=true};
                Tactical Make(Spec s)=>new(HeroOccupation.FutureWarrior,5,BoardChapter.Genesis,new[]{s},0,812,new Balance());
                foreach(string c in new[]{"UncleanSpirit","RoaringLion"}){
                    var plain=Make(new Spec(c=="RoaringLion"?BasicEnemy.FutureThug:BasicEnemy.FalseProphet,5,0,Role.Brute));
                    var minion=Make(Profile(c,0));var lieutenant=Make(Profile(c,1));var sub=Make(Profile(c,2));
                    Check(minion.Focus.Max==Scale(plain.Focus.Max,115),"minion health uplift");
                    Check(lieutenant.Focus.Max>minion.Focus.Max&&sub.Focus.Max>lieutenant.Focus.Max,"rank health progression");
                    Check(minion.Focus.Soak==plain.Focus.Soak&&minion.Focus.Guard==plain.Focus.Guard,"no blanket defense inflation");
                }
                var t=Make(Profile("RoaringLion",1));var lion=t.Focus;
                Check(lion.Pouncing&&lion.Cost==3&&lion.Damage<=t.B.damage[0],"opening pounce and damage budget");
                Check(!t.CanRoar(lion),"no human taunt choreography");
                var ally=Actor(1,"Living ally",12,5);ally.Fear=2;t.Friends.Add(ally);
                var dead=Actor(2,"Defeated ally",12,5);dead.HP=0;dead.Fear=2;t.Friends.Add(dead);
                void Stage(Move move,int cost){lion.Plan=move;lion.Target=t.Hero;lion.Done=false;lion.Cost=cost;lion.Fear=8;lion.Wait=0;t.Events.Clear();}
                Stage(Move.RoaringFear,4);int faith=t.Faith,hp=t.Hero.HP;
                t.Enemies(Skill.Block,1,true);
                Check(t.Faith==faith&&ally.Fear==2&&t.Hero.HP==hp&&lion.Fear==4&&lion.Wait==3,"shared roar resistance/payment");
                Stage(Move.RoaringFear,4);t.Enemies(Skill.Block,1,false);
                Check(t.Faith==faith-1&&ally.Fear==1&&dead.Fear==2&&t.Hero.HP==hp,"roar only drains living party resources");
                Stage(Move.RoaringFear,4);lion.Fear=3;t.Enemies(Skill.Block,1,false);
                Check(t.Faith==faith-1&&lion.Fear==3,"insufficient fear cancels");
                Stage(Move.RoaringFear,4);t.Faith=ally.Fear=0;t.Enemies(Skill.Block,1,false);
                Check(t.Faith==0&&ally.Fear==0,"resource floor");
                t=Make(Profile("UncleanSpirit",0));var frog=t.Focus;
                frog.Plan=Move.Croak;frog.Target=frog;frog.Done=false;frog.Cost=0;frog.Fear=frog.Cap-1;
                t.Enemies(Skill.Block,1,false);Check(frog.Fear==frog.Cap&&frog.Wait==2,"croak cap and wait");
                frog.Plan=Move.Curse;frog.Target=t.Hero;frog.Done=false;frog.Cost=2;frog.Fear=3;
                t.Enemies(Skill.Block,1,true);Check(t.Hero.Curse==0&&frog.Fear==1,"influence resisted and paid once");
                frog.Done=false;frog.Fear=3;t.Enemies(Skill.Block,1,false);
                Check(t.Hero.Curse==2&&frog.Fear==1&&t.Events.Last().cue==Cue.Creature,"influence status and presentation");
                foreach(string c in new[]{"UncleanSpirit","RoaringLion"})foreach(string cue in new[]{"Attack","Pounce","Roar","Hit","Defeat"})
                    Check(Resources.Load<AudioClip>("DarknessAudio/"+c+cue)!=null,"missing audio "+c+cue);
                Debug.Log("DarknessCombatQA PASS: minion/lieutenant/sub-boss health, unchanged base defenses, pounce budget, roar resistance/resources/cost, croak cap, influence and ten audio clips.");
            }
        }
    }
}
#endif
