using System;
using System.Linq;
using System.Collections.Generic;
using S = InvisibleWars.TriviaBattle.Tactical.Skill;

namespace InvisibleWars
{
    internal static class Psalmist
    {
        internal const string Actions = "<b>Resonance</b>   Ranged lyre strike\n\n<b>Song of Refuge</b>   3 Faith\nAbsorb up to 2 attack damage per defense phase, or 3 at 3+ notes.\n\n<b>Song of Judgment</b>   5 Faith\nHit all enemies once at round end.\n\nMaintain one song. Recasting refreshes it. Correct offense extends it up to three rounds.\n\n<b>Grand Finale</b>   Spend five notes to strike the formation and restore 2 Faith.";
        internal const string Passives = "Start with 11 HP and 6/12 Faith. Gain 2 HP and 3 maximum Faith per level.\n\n<b>Crescendo</b>\nBuild a note with each correct answer. Miss and lose one.\n\n1   Gain 1 Faith once per battle\n2   +1 Resonance damage\n3   Strengthen your song\n4   Absorb 1 extra damage per phase\n5   Grand Finale ready\n\nAt level 4, three stones may answer when Selah is in danger.";
        internal static readonly string[] Growth = { "", "Resonance, Refuge, Judgment and Grand Finale", "Psalm of Restoration",
            "Echo", "Rock Band", "Midnight Praise", "The Walls of Jericho and Divine Reprisal", "Greater Judgment",
            "David’s Melody", "Perfect Harmony", "Heavenly Chorus", "Greater Resonance", "Song of Moses",
            "Unbroken Praise", "Greater Rock Band", "Let Everything That Hath Breath" };

        internal sealed class Song
        {
            internal readonly S Id;
            internal readonly string Name, Hint;
            internal readonly int Level, Cost, Wait;
            internal Song(S id,int level,int cost,int wait,string name,string hint)
            { Id=id; Level=level; Cost=cost; Wait=wait; Name=name; Hint=hint; }
        }
        internal static readonly Song[] Songs = {
            new(S.Refuge,1,3,0,"Song of Refuge","3 rounds. Absorb up to 2 attack damage total per defense phase, or 3 at 3+ notes. Stacks with Harmonic Barrier. Replaces Judgment."),
            new(S.JudgmentSong,1,5,0,"Song of Judgment","3 rounds. Deal 1 damage to all enemies once at round end, or 2 at level 7+ with 3+ notes. Recasting refreshes it. Replaces Refuge."),
            new(S.Finale,1,0,0,"Grand Finale","Spend five notes. Deal 6 to the target and 3 to others. Restore 2 Faith."),
            new(S.Restoration,2,4,3,"Psalm of Restoration","Deal 1/2/2/3 to all. Heal 25/35/50/60% of damage, up to 40% HP. Stronger against fewer foes."),
            new(S.Midnight,5,5,4,"Midnight Praise","Cleanse two effects, regain 2 Faith and resist Fear effects for two rounds."),
            new(S.Jericho,6,7,5,"The Walls of Jericho","Deal 2/3/4/5 to all. Lower Soak by 1 for two rounds."),
            new(S.Melody,8,5,3,"David’s Melody","Suppress one foe’s spiritual moves. Physical strikes remain."),
            new(S.Chorus,10,10,6,"Heavenly Chorus","Three rounds. Later correct attacks deal 2 to all. Correct defense heals 2."),
            new(S.Moses,12,8,5,"Song of Moses","Deal 4 to all with a chance to stun each foe for one turn."),
            new(S.Breath,15,12,0,"Let Everything That Hath Breath","Once per battle. Deal 7 to all, heal 30%, cleanse, fill notes and refresh the current song.")
        };
        internal static Song Find(S id) => id<S.Refuge ? null : Songs.FirstOrDefault(x=>x.Id==id);
    }

    public sealed partial class TriviaBattle
    {
        internal sealed partial class Tactical
        {
            sealed class Performance
            {
                internal readonly Random Harmony, Echo, Stones;
                internal readonly Dictionary<S,int> ReadyAt=new();
                internal readonly Dictionary<Unit,int> Quiet=new(), Fractured=new();
                internal int Notes, Life, Choir, Energy, Refuge, Extra, Barrier, NextBand, Immune;
                internal bool Grace, FirstNote=true, EmergencyUsed, LowEntry, Ultimate, Disabled, Preserved;
                internal Unit LastAttempt;
                internal int AttemptRound=-1, BarrierRound=-1;
                internal S Song;
                internal Performance(int level,int seed,Unit hero)
                {
                    Grace=level>=13; LowEntry=4*hero.HP<hero.Max;
                    Harmony=new Random(seed+18000); Echo=new Random(seed+19000); Stones=new Random(seed+20000);
                }
            }
            readonly Performance performance;
            internal int Notes=>performance?.Notes??0;
            internal int ReprisalEnergy=>performance?.Energy??0;
            internal int ResonanceBonus=>(Notes>=2?1:0)+(Level>=11?1:0);
            bool Performing=>performance is {Life:>0}&&(!performance.Disabled||performance.Preserved);
            bool FearImmune=>performance!=null&&Round<=performance.Immune;
            bool Quiet(Unit x)=>performance!=null&&performance.Quiet.TryGetValue(x,out int end)&&end>=Round;
            internal void EnterAtHealth(){if(performance!=null)performance.LowEntry=4*Hero.HP<Hero.Max;}
            internal string SongLabel(S id)
            {
                var name=Psalmist.Find(id).Name;
                if(performance==null||performance.Life<=0||performance.Song!=id)return name;
                return $"{name}\n{(Performing?"Active":"Silenced")} · {performance.Life} {(performance.Life==1?"round":"rounds")}";
            }
            internal string MusicStatus {
                get {
                    var z=performance;
                    if(z==null)return "";
                    string name=z.Life==0?"":z.Song==S.Refuge?"Refuge ":"Judgment ";
                    return $"{Notes}/5  "+(z.Life>0?name+z.Life+(z.Life==1?" round":" rounds")+(Performing?"":" (silenced)"):"")+(z.Choir>0?"  Choir "+z.Choir:"")+(z.Barrier>0?"  Ward "+z.Barrier:"")+
                        (z.Energy>0?"  Gem "+z.Energy+"/4":"")+(FearImmune?"  Fear ward":"");
                }
            }
            internal string SongReason(S id)
            {
                var song=Psalmist.Find(id);
                var z=performance;
                if(z==null||song==null||Level<song.Level)return "Not learned";
                if(z.Disabled&&id!=S.Midnight)return "Silenced";
                if(id==S.Finale&&Notes<5)return "Requires five notes";
                if(id==S.Breath&&(z.Ultimate||Notes<3))return z.Ultimate?"Already used":"Requires three notes";
                if(z.ReadyAt.TryGetValue(id,out int ready)&&ready>Round)return $"Ready round {ready}";
                return Faith<song.Cost?"Needs "+song.Cost+" Faith":null;
            }
            void PrepareRefuge()
            {
                var z=performance;
                z.Refuge=Performing&&z.Song==S.Refuge?(Notes>=3?3:2):0;
                z.Extra=Notes>=4?1:0;
            }
            int Shelter(int damage)
            {
                var z=performance;
                if(z==null||damage<=0)return damage;
                int Take(ref int pool){int n=Math.Min(damage,pool);pool-=n;damage-=n;return n;}
                int actual=Take(ref z.Refuge);
                if(Level>=6)z.Energy=Math.Min(4,z.Energy+actual);
                Take(ref z.Extra); Take(ref z.Barrier);
                return damage;
            }
            void Emergency(Unit source,int hpLoss)
            {
                var z=performance;
                if(z==null||Level<4||z.EmergencyUsed||Hero.HP*4>=Hero.Max||
                    !z.LowEntry&&(Hero.HP+hpLoss)*4<Hero.Max)return;
                z.EmergencyUsed=true;
                TryStones(source);
            }
            // Called only on a new hostile incapacitation. Reapplication cannot refresh the song.
            internal void SetIncapacitated(Unit source,bool active)
            {
                var z=performance;
                if(z==null||active==z.Disabled)return;
                z.Disabled=active;
                if(!active){z.Preserved=false;return;}
                if(source?.Data!=null&&Hero.Alive)TryStones(source);
            }
            void TryStones(Unit source)
            {
                var z=performance;
                if(Level<4||Round<z.NextBand||z.LastAttempt==source&&z.AttemptRound==Round)return;
                z.LastAttempt=source;z.AttemptRound=Round;
                if(z.Stones.Next(100)>=Math.Min(95,60+3*Level))return;
                z.NextBand=Round+4;z.Preserved=z.Life>0;
                Log(Hero,Hero,"Rock Band · Praise",Cue.Cast);
                Pulse("Rock Band · Thunder",Math.Min(5,2+Level/4),source,Level>=14?2:0);
                z.Barrier=Level>=14?4:2;
                z.BarrierRound=Round;
                Log(Hero,Hero,"Rock Band · Refuge +"+z.Barrier,Cue.Shield);
            }
            int Pulse(string name,int power,Unit primary=null,int extra=0)
            {
                int total=0;
                foreach(var foe in Targets(Aim.All,Focus).ToArray())
                    total+=Hit(Hero,foe,power+(foe==primary?extra:0),name,false,Cue.Cast);
                return total;
            }
            void RestoreHP(int n)
            {
                int actual=Math.Min(n,Hero.Max-Hero.HP);
                if(actual<=0||!Hero.Alive)return;
                Hero.HP+=actual; Log(Hero,Hero,"Restored +"+actual,Cue.Renew);
            }
            void GainFaith(int n)
            {
                int actual=Math.Min(MaxFaith-Faith,n);
                if(actual>0){Faith+=actual;Recovered+=actual;}
            }
            void CleanseSong(int count)
            {
                if(performance.Disabled&&count-->0)SetIncapacitated(null,false);
                if(Hero.Curse>0&&count-->0)Hero.Curse=0;
                if(Hero.Poison.Turns>0&&count-->0)Hero.Poison.Turns=0;
                if(Book!=null&&count>0)Book.PilfererEffect=FearSpecial.None;
            }
            int MelodyChance(Unit x,int v)=>Math.Clamp(new[]{90,75,55,35}[x.Data.Rank]+3*(Level-x.Level)+5*(v-1),5,95);
            bool PlaySong(S s,int v,bool correct)
            {
                var song=Psalmist.Find(s);
                if(song==null)return false;
                var z=performance;
                if(song.Wait>0)z.ReadyAt[s]=Round+song.Wait+1;
                if(s==S.Breath)z.Ultimate=true;
                Log(Hero,Hero,song.Name+(correct?"":" · Miss"),correct?Cue.Cast:Cue.CastMiss);
                if(!correct)return true;
                switch(s)
                {
                    case S.Refuge:case S.JudgmentSong:
                        z.Energy=0;z.Song=s;z.Life=3;break;
                    case S.Finale:Pulse(song.Name,3,Focus,3);GainFaith(2);break;
                    case S.Restoration:
                        int n=Targets(Aim.All,Focus).Count(), power=new[]{0,1,2,2,3}[v];
                        int loss=Pulse(song.Name,n==1?2*power:n==2?3*power/2:power);
                        RestoreHP(Math.Min(2*Hero.Max/5,(loss*new[]{0,25,35,50,60}[v]+99)/100));break;
                    case S.Chorus:z.Choir=3;break;
                    case S.Midnight:CleanseSong(2);GainFaith(2);z.Immune=Round+1;break;
                    case S.Jericho:
                        Pulse(song.Name,v+1);
                        foreach(var x in Targets(Aim.All,Focus).Where(x=>x.Soak>0))
                        { x.Soak--;z.Fractured[x]=Round+1; }
                        break;
                    case S.Melody:
                        if(rng.Next(100)>=MelodyChance(Focus,v)){Log(Hero,Focus,"Resisted");break;}
                        z.Quiet[Focus]=Round+new[]{3,2,2,1}[Focus.Data.Rank]-(Focus.Done?0:1);
                        if(Focus.Pending&&Focus.Direct){
                            Focus.Cost=0;Focus.Card.TableMove=Focus.Power=FearSpecial.None;
                            Focus.Damage=Focus.Ordinary;Focus.Pouncing=Focus.Devouring=false;
                        }else if(Focus.Pending)Cancel(Focus);
                        Log(Hero,Focus,"Quieted",Cue.Rebuke);break;
                    case S.Moses:
                        Pulse(song.Name,4);
                        foreach(var x in Targets(Aim.All,Focus).ToArray())
                            if(rng.Next(100)<LogStunChance(x,v)){
                                if(x.Pending)Cancel(x);else x.Stun=1;
                                Log(Hero,x,"Stunned",Cue.Skip);
                            }
                        break;
                    case S.Breath:
                        Pulse(song.Name,7); RestoreHP((3*Hero.Max+5)/10);CleanseSong(int.MaxValue);
                        if(z.Life>0)z.Life=3;break;
                }
                return true;
            }

            void FinishPerformance(S s,int v,bool correct,bool asked)
            {
                var z=performance;
                if(asked&&!correct)
                {
                    if(z.Grace)z.Grace=false;else z.Notes=Math.Max(0,z.Notes-1);
                }
                if(asked&&correct&&Hero.Alive)
                {
                    z.Notes=Math.Min(5,z.Notes+1+(Level>=9&&v>=3&&z.Harmony.Next(4)==0?1:0));
                    if(z.FirstNote){z.FirstNote=false;GainFaith(1);}
                    if(Defense){if(z.Choir>0)RestoreHP(2);}
                    else
                    {
                        if(s==S.Finale)z.Notes=0;
                        if(s==S.Breath)z.Notes=5;
                        if(s==S.Attack&&Focus.before>Focus.HP)
                        {
                            // Capture only the original hit, before Reprisal or the choir.
                            int basic=Focus.before-Focus.HP;
                            if(z.Energy==4&&Performing&&z.Song==S.Refuge&&Focus.Alive&&
                                Hit(Hero,Focus,2,"Divine Reprisal",false,Cue.Cast)>0)z.Energy=0;
                            if(Level>=3&&basic>=2&&z.Echo.Next(100)<30){
                                var other=Targets(Aim.All,Focus).Where(x=>x!=Focus).OrderByDescending(x=>x.HP).FirstOrDefault();
                                if(other!=null)Hit(Hero,other,basic/2,"Echo",true,Cue.Cast);
                            }
                        }
                        if(s!=S.Chorus&&z.Choir>0)Pulse("Heavenly Chorus",2);
                        if(Performing)z.Life=Math.Min(3,z.Life+1);
                    }
                }
                if(Defense&&Round>z.BarrierRound)z.Barrier=0;
                if(First)return;
                if(Hero.Alive&&Performing&&z.Song==S.JudgmentSong)
                    Pulse("Song of Judgment",Level>=7&&Notes>=3?2:1);
                if(z.Life>0&&--z.Life==0){z.Energy=0;z.Preserved=false;}
                if(z.Choir>0)z.Choir--;
                foreach(var x in z.Fractured.Keys.Where(x=>z.Fractured[x]<=Round).ToArray())
                {x.Soak++;z.Fractured.Remove(x);}
            }
        }
    }
}
