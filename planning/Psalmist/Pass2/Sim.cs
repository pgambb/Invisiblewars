// Offline experiment only. No Unity assets, campaign integration or player code.
using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using H=InvisibleWars.HeroOccupation;
using T=InvisibleWars.TriviaBattle.Tactical;
using E=InvisibleWars.BasicEnemy;
using B=InvisibleWars.BoardChapter;
namespace InvisibleWars {
public sealed partial class TriviaBattle {
 internal sealed partial class Tactical {
    internal sealed class Lab {
        internal int notes,remain,choir,nextP,nextC,shield,barrier,silence,stun,nextBand,variant,basicBonus;
        internal int songCasts,songRounds,firstLife,through,band,finales,ultReady,ultUsed,heal,saved,restCasts,echoes,blockedFinale;
        internal int disable,offenses,usedF,opening,firstExpire;
        internal bool first=true,grace,preserved,bandOff;
        internal char cast,song;
        internal Random harmony,echo,stone;
        internal Lab(int seed,int l) {
            grace=l>=13; harmony=new Random(seed+18000);echo=new Random(seed+19000);stone=new Random(seed+20000);
        }
    }
    internal Lab lab;
    internal int blocked,armorSaved,spiritual;
    int TestShield(int loss) {
        if(lab==null||loss<=0)return loss;
        int take=Math.Min(loss,lab.shield);lab.shield-=take;
        int extra=Math.Min(loss-take,lab.barrier);lab.barrier-=extra;
        lab.saved+=take+extra;return loss-take-extra;
    }
    void RecoverLife(int n){
        int gain=Math.Min(n,Hero.Max-Hero.HP);
        if(Hero.Alive){lab.heal+=gain;Hero.HP+=gain;}
    }
    int Pulse(int n,Unit source=null,int bonus=0){
        int loss=0;
        foreach(var u in Targets(Aim.All,Focus).ToArray())
            loss+=Hit(Hero,u,n+(u==source?bonus:0),"test",false);
        return loss;
    }
    // 0 = original, 1 = first suggested reduction, 2 = revised healing.
    static int Heal(int damage,int percent,int max,int missing)=>Math.Min(Math.Min((damage*percent+99)/100,2*max/5),missing);
    static int Rate(int variant,int v)=>variant==2?new[]{0,25,35,50,60}[v]:50;
    static int PowerP(int variant,int v,int n){
        int d=variant==0?v:new[]{0,1,2,2,3}[v];
        return n==1?2*d:n==2?3*d/2:d;
    }
    void Notes(bool ok,int tier){
        var z=lab;
        if(!ok){
            if(z.grace)z.grace=false;else z.notes=Math.Max(0,z.notes-1);
            return;
        }
        z.notes=Math.Min(5,z.notes+1+(Level>=9&&tier>=3&&z.harmony.Next(4)==0?1:0));
        if(z.first){z.first=false;Faith=Math.Min(MaxFaith,Faith+1);}
    }
    bool CastTest(int v,bool ok){
        var z=lab;
        if(z==null||z.cast=='R')return false;
        char a=z.cast;
        Faith-=a switch{'J'=>5,'S'=>3,'P'=>4,'C'=>10,'U'=>12,_=>0};
        if(a=='P'){z.nextP=Round+4;z.restCasts++;}
        if(a=='C')z.nextC=Round+7;
        if(a=='F')z.usedF++;
        if(a=='U')z.ultUsed++;
        if(!ok)return true;
        switch(a){
            case 'S':case 'J':
                z.song=a;z.remain=3;z.songCasts++;
                if(z.songCasts==1){z.through=1;z.opening=Round;}else z.through=0;
                break;
            case 'P':
                int loss=Pulse(PowerP(z.variant,v,Targets(Aim.All,Focus).Count()));
                RecoverLife(Heal(loss,Rate(z.variant,v),Hero.Max,Hero.Max-Hero.HP));break;
            case 'C':z.choir=3;break;
            case 'F':
                Pulse(3,Focus,3);z.finales++;Faith=Math.Min(MaxFaith,Faith+2);break;
            case 'U':
                Pulse(7);RecoverLife((3*Hero.Max+5)/10);Hero.Curse=0;
                if(z.remain>0)z.remain=3;break;
        }
        return true;
    }
    bool Performing=>lab.remain>0&&(lab.silence+lab.stun==0||lab.preserved);
    void DisableTest(Unit source,bool stun,bool refresh=false){
        var z=lab;
        bool fresh=z.stun+z.silence==0&&!refresh;
        if(stun)z.stun=1;else z.silence=1;
        if(!fresh)return;
        z.disable++;
        if(z.bandOff||Level<4||Round<z.nextBand||z.stone.Next(100)>=Math.Min(95,60+3*Level))return;
        z.band++;z.nextBand=Round+4;z.preserved=z.remain>0;
        Pulse(Math.Min(5,2+Level/4),source,Level>=14?2:0);
        z.barrier=Level>=14?4:2;
    }
    bool Ultimate=>Level==15&&lab.notes>=3&&Faith>=12&&lab.ultUsed==0&&lab.silence+lab.stun==0;
    char SelectTest(string policy){
        var z=lab;
        if(Ultimate)z.ultReady=1;
        if(policy=="Basic"||z.silence>0)return 'R';
        if(Ultimate&&policy=="Ultimate")return 'U';
        if(z.notes==5&&policy=="Spend")return 'F';
        if(policy=="Restore"||policy=="RushP"){
            if(Level>=2&&Faith>=4&&Round>=z.nextP&&(policy=="RushP"||Hero.HP<Hero.Max))return 'P';
        }
        if(policy=="Switch"&&z.songCasts==0&&Faith>=3)return 'S';
        if(policy=="Switch"&&z.song=='S'&&Round>=z.opening+3&&Faith>=5)return 'J';
        if(policy=="Refuge"){
            if(z.remain==0&&Faith>=3)return 'S';
        }else if(policy!="RushP"&&policy!="BareFinale"&&z.remain==0&&Faith>=5)return 'J';
        if(policy=="Choir"&&Level>=10&&z.remain>0&&Faith>=10&&Round>=z.nextC)return 'C';
        if(z.notes==5){
            if(policy=="BareFinale")return 'F';
            if(policy!="Hold"&&Living.All(x=>x.HP<=(x==Focus?6:3)))return 'F';
            z.blockedFinale++;
        }
        return 'R';
    }
    internal void Validate(){
        void Check(bool good){if(!good)throw new Exception("failed invariant");}
        for(int i=1;i<=4;i++) {
            int d=PowerP(2,i,4);
            Check(Heal(d*4,Rate(2,i),39,20)==new[]{0,1,3,4,8}[i]);
        }
        Check(Heal(4,60,39,1)==1&&Heal(100,60,13,12)==5&&Heal(4,50,13,12)==2);
        var z=lab;z.remain=2;z.song='J';z.stone=new Random(1);
        var u=Foes[0];
        foreach(var a in Foes){a.Max=a.HP=20;a.ProtectedBy=null;a.WardTier=0;}
        DisableTest(u,true);DisableTest(u,true,true);DisableTest(u,true);
        Check(z.band==1&&z.stun>0&&z.remain==2&&Performing&&z.barrier==4);
        Check(u.HP==13&&Foes.Skip(1).All(a=>a.HP==15));
        z.stun=0;Round+=4;
        DisableTest(null,false);
        Check(z.band==2&&u.HP==8&&Foes.Skip(1).All(a=>a.HP==10));
        z.shield=3;z.barrier=0;Check(TestShield(2)==0&&TestShield(3)==2&&TestShield(1)==1);
    }
    internal void Simulate(string policy,int seed,int profile,int pTier,int pressure){
        var z=lab;
        var ao=new Random(seed+31000);var ad=new Random(seed+32000);
        int[] chance=profile switch{0=>new[]{0,80,69,55,40},1=>new[]{0,95,88,80,65},_=>new[]{0,99,97,93,86}};
        for(int step=0;step<160&&!Finished;step++){
            var target=Living.Where(x=>!x.InPit).OrderBy(x=>x.HP).First();
            Focus=Defense?Pending.FirstOrDefault(x=>x.Direct)??target:OffensiveTarget(target)??target;
            Second=Living.FirstOrDefault(x=>x!=Focus);
            bool def=Defense;
            bool skipped=!def&&z?.stun>0;
            if(def&&z!=null){
                z.shield=(Performing&&z.song=='S'?(z.notes>=3?3:2):0)+(z.notes>=4?1:0);
            }
            var source=def?Pending.FirstOrDefault(x=>x.Plan is Move.Curse or Move.Drain or Move.Prepare)??Pending.FirstOrDefault():null;
            bool asked=NeedQuestion&&!skipped;
            var action=def?Skill.Block:Skill.Attack;
            if(z!=null){
                z.cast=def||skipped?'-':SelectTest(policy);
                z.basicBonus=(z.notes>=2?1:0)+(Level>=11?1:0);
                if(def&&Options().Contains(Skill.Dodge))action=Skill.Dodge;
                if(!def&&!skipped)z.offenses++;
            }else{
                if(Class==H.ProdigalSon){Call(true);Call(false);}
                var choices=Options().Where(s=>Cost(s)<=Faith).ToArray();
                foreach(var s in new[]{Skill.Fire,Skill.Cleave,Skill.Darkness,Skill.Truth,Skill.Trap,Skill.Flurry,Skill.Light,Skill.Dodge})
                    if(choices.Contains(s)&&!(s==Skill.Cleave&&Living.Count()==1)&&!(s==Skill.Dodge&&Class==H.FutureWarrior)){action=s;break;}
            }
            int v=!asked?1:z?.cast=='P'?pTier:3;
            bool ok=!asked||(def?ad:ao).Next(100)<chance[v];
            if(asked)Initiative.RecordAnswer(ok,false,.5,1);
            var primary=Focus;
            int before=primary.HP;
            if(!skipped)Resolve(action,v,ok);
            if(z!=null){
                if(asked){
                    Notes(ok,v);
                    if(ok&&Hero.Alive){
                        if(!def){
                            if(z.cast=='F')z.notes=0;
                            if(z.cast=='U')z.notes=5;
                            if(z.cast=='R'&&Level>=3&&before>primary.HP&&z.echo.Next(100)<30){
                                var other=Targets(Aim.All,Focus).Where(x=>x!=primary).OrderByDescending(x=>x.HP).FirstOrDefault();
                                if(other!=null){Hit(Hero,other,(before-primary.HP)/2,"echo");z.echoes++;}
                            }
                            if(z.cast!='C'&&z.choir>0)Pulse(2);
                            if(Performing&&z.remain<3)z.remain++;
                        }else if(z.choir>0)RecoverLife(2);
                    }
                }
                if(def){
                    z.barrier=0;
                    if(pressure>0&&Hero.Alive&&Living.Any()&&source!=null&&(pressure<=2?Round%4==1:z.disable==0&&Round>=2)){
                        DisableTest(source,pressure%2==0);
                        DisableTest(source,pressure%2==0,true);
                    }
                }
                if(!def){z.stun=z.silence=0;z.preserved=false;}
                if(!First){
                    if(Performing&&Hero.Alive&&Living.Any()&&z.song=='J')Pulse(Level>=7&&z.notes>=3?2:1);
                    if(z.remain>0){
                        z.songRounds++;
                        if(z.songCasts==1)z.firstLife++;
                        z.remain--;
                    }
                    if(z.choir>0)z.choir--;
                }
                if(!Finished)CompleteEncounter();
                if(!Finished&&z.remain==0&&z.songCasts==1){z.through=0;z.firstExpire=1;}
                if(Faith<0||Faith>MaxFaith||z.notes<0||z.notes>5||z.ultUsed>1)throw new Exception("state");
            }
            if(!Finished)Next();
        }
    }
 }
}
class Program {
    static int[] levels={1,3,5,7,10,12,15};
    static string[] fixtures={"One","Two","Three","Four","Mixed","Lt","Sub","Boss","Host","Route"};
    static T Make(int l,int scene,int seed,H h,int start,bool worn=false){
        UnityEngine.Random.source=new Random(seed+912);
        B board=l switch{1=>B.Genesis,3=>B.Noah,5=>B.Abraham,7=>B.Jacob,_=>B.Joseph};
        if(scene is 7 or 8 && l>=10)board=B.Wilderness;
        if(scene==9)board=l<=3?B.Genesis:l==5?B.Noah:l==7?B.Abraham:l==10?B.Joseph:B.Wilderness;
        var r=new Random(seed+1345);
        var roster=BoardEncounters.RosterFor(board);
        int el=BoardEncounters.LevelForRoll(board,r.Next(100));
        int bossLevel=(int)board+5;
        T.Spec Mob(int i=0,int rank=0)=>new(roster[r.Next(roster.Count)],Math.Max(1,el-(i>0?1:0)),rank);
        var boss=new T.Spec(E.Warrior,bossLevel,3,T.Role.Invoker);
        var group=scene switch{
            4=>new[]{Mob(0,1),new T.Spec(E.FalseProphet,el,0,T.Role.Mender),new T.Spec(E.Warrior,el,0,T.Role.Guardian)},
            5=>new[]{Mob(0,1)},6=>new[]{Mob(0,2)},7=>new[]{boss},
            8=>T.BossFormation(l,bossLevel,seed),
            9 when l>=12=>new[]{new T.Spec(E.Warrior,8,0,T.Role.Brute),new T.Spec(E.Warrior,8,0,T.Role.Guardian)},
            _=>Enumerable.Range(0,scene==9?T.Limit(l):scene+1).Select(i=>Mob(i)).ToArray()
        };
        if(scene==8){
            if((seed&1)==0)group[1]=new T.Spec(E.FutureThug,l,1,T.Role.Brute){Supernatural=true,Creature="RoaringLion"};
            if((seed&2)==0)group[2]=new T.Spec(E.FalseProphet,l,group[2].Rank,T.Role.Mender){Supernatural=true,Creature="UncleanSpirit"};
        }
        int tier=scene switch{5=>1,6=>3,7=>5,8=>2,_=>group.Length-1};
        int weapon=l switch{1=>0,3=>1,5=>1,7=>2,10=>3,_=>4};
        int armor=l switch{1=>0,3=>1,5=>2,7=>2,10=>3,_=>4};
        var t=new T(h,l,board,group,tier,seed,new T.Balance(),world:23,weapon:weapon,armor:armor,
            armorWear:worn?GearPiece.Durability(armor):0,guardian:h==H.BibleScholar?new EliorState(l):null);
        if(scene==7||scene==8){
            int hp=(new[]{24,26,34,36,37,18,54})[(int)board]+(board==B.Genesis?0:r.Next(1,7));
            t.Focus.Max=t.Focus.HP=scene==8?(hp*80+50)/100:hp;
        }
        if(scene==9&&l>=12)foreach(var u in t.Foes)u.HP=u.Max=14;
        if((int)h==5){
            t.lab=new T.Lab(seed,l);
            t.Hero.Max=t.Hero.HP=11+2*(l-1);
            t.MaxFaith=12+3*(l-1);
        }
        t.Faith=Math.Min(t.MaxFaith,start);
        return t;
    }
    record Setting(string label,string policy,int variant=2,int tier=3,int disable=0,bool bandOff=false,int hero=5,int resources=0,bool worn=false);
    static IEnumerable<Setting> Cases(int l,int scene,int profile){
        yield return new("Judgment","Judgment");
        yield return new("Switch","Switch");
        yield return new("Hurt","Judgment");
        yield return new("HurtRefuge","Refuge");
        yield return new("HurtRestore","Restore");
        yield return new("HurtZero","Judgment",resources:2);
        yield return new("Refuge","Refuge");
        yield return new("Hold","Hold");
        yield return new("Spend","Spend");
        yield return new("BasicZero","Basic",resources:2);
        yield return new("Basic","Basic");
        yield return new("Zero","Judgment",resources:2);
        yield return new("Half","Judgment",resources:1);
        yield return new("Full","Judgment",resources:3);
        yield return new("Broken","Judgment",worn:true);
        if(l>=10)yield return new("Choir","Choir");
        if(l>=15)yield return new("Ultimate","Ultimate");
        if(l>=2){
            yield return new("Restore","Restore");
            yield return new("RushP","RushP");
            if(scene is 0 or 1 or 3 or 7 or 8 or 9)
            for(int v=1;v<=4;v++)
            for(int alt=0;alt<3;alt++)
                yield return new($"P{alt}T{v}","RushP",alt,v);
        }
        if(l>=4&&scene is 3 or 4 or 6 or 7 or 8 or 9)
            foreach(int status in new[]{1,2,3,4})foreach(bool off in new[]{true,false})
                yield return new((status switch{1=>"Silence",2=>"Stun",3=>"OneSilence",_=>"OneStun"})+(off?"Off":"On"),"Judgment",disable:status,bandOff:off);
        if(scene is 0 or 3 or 7 or 8 or 9)
            for(int h=0;h<5;h++)yield return new(((H)h).ToString(),"Peer",hero:h);
    }
    static void Main(string[] args){
        int n=int.Parse(args[0]);
        using var writer=new StreamWriter(args[1]);
        writer.WriteLine("level,scene,profile,strategy,first,seed,win,stalled,rounds,questions,hp,faith,heal,prevent,armor,songRounds,casts,through,band,finale,ready,ultimate,early,locks,rest,spiritual,initial,offense,finTry,protection,opened,expired,firstLife");
        Make(1,0,1,(H)5,6);
        Make(10,8,1,(H)5,15);
        Make(15,3,9,(H)5,20).Validate();
        // Pre-warm shared read-only caches.
        foreach(E e in Enum.GetValues(typeof(E)))try{new T(H.FutureWarrior,1,0,new[]{new T.Spec(e,1)},0,11,new T.Balance());}catch(Exception){throw;}
        var jobs=(from l in levels from scene in Enumerable.Range(0,fixtures.Length) from profile in Enumerable.Range(0,3) select (l,scene,profile)).ToList();
        Parallel.ForEach(jobs,new ParallelOptions{MaxDegreeOfParallelism=8},job=>{
            var (l,scene,profile)=job;
            var lines=new System.Text.StringBuilder();
            foreach(var k in Cases(l,scene,profile))
            for(int i=0;i<n;i++){
                int seed=100000*l+1000*scene+19+i;
                var t=Make(l,scene,seed,(H)k.hero,k.resources switch{1=>(l+5)/2,2=>0,3=>100,_=>l+5},k.worn);
                string first=t.Defense?"E":"H";
                var z=t.lab;
                int initial=t.Faith;
                if(k.label.StartsWith("Hurt")){
                    t.Hero.HP=(t.Hero.Max+1)/2;
                    t.Armor.wear=t.Armor.MaxHP*3/4;
                }
                if(z!=null){z.variant=k.variant;z.bandOff=k.bandOff;}
                try{t.Simulate(k.policy,seed,profile,k.tier,k.disable);}
                catch(Exception e){throw new Exception($"{l} {scene} {profile} {k.label} {seed} {t.Round}",e);}
                int prevented=t.blocked+t.armorSaved+(z?.saved??0);
                lines.AppendLine($"{l},{fixtures[scene]},{profile},{k.label},{first},{i},{(t.Won?1:0)},{(!t.Finished?1:0)},{t.Round},{t.Questions},{t.Hero.HP},{t.Faith},{z?.heal??0},{prevented},{t.armorSaved},{z?.songRounds??0},{z?.songCasts??0},{z?.through??0},{z?.band??0},{z?.finales??0},{z?.ultReady??0},{z?.ultUsed??0},{(!t.Hero.Alive&&z?.offenses<2?1:0)},{z?.disable??0},{z?.restCasts??0},{t.spiritual},{initial},{z?.offenses??0},{z?.usedF??0},{z?.saved??0},{z?.opening??0},{z?.firstExpire??0},{z?.firstLife??0}");
            }
            lock(writer)writer.Write(lines);
        });
    }
}
}
