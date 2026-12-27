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
 internal void Flags(bool grief){Playtest=Tabletop=EarnCombatFaith=true;unarmoredFixture=grief;}
 internal sealed partial class Tactical {
    Act Choose(bool asked,string p){
        if(!asked)return Act.Block;
        bool shout=p is "Shout" or "Both" or "Voice" or "VoicePlus";
        if(shout&&p!="Both")p="Mixed";
        if(p is "Shout" or "Both" or "Brace")p="Mixed";
        if(Defense){
            if(Siege)return Act.Block; // Siege has no per-attacker mitigation ledger.
            bool direct=Focus.Pending&&Focus.Direct&&Focus.Target==Hero;
            if(direct&&Can(Act.Unshake)){
                m.readyU=1;
                if(p is "Spend" or "Stack" || p=="Mixed"&&Pending.Where(x=>x.Direct).Sum(x=>x.Damage)>=4)return Act.Unshake;
            }
            if(shout&&Can(Act.Shout)&&Pending.Count(x=>x.Direct&&x.Target==Hero&&x.Damage>=2)>=2)return Act.Shout;
            if(direct&&Can(Act.Stand)&&(p=="StandOnly"||(p=="Mixed"||p=="Hold")&&w.links>=2&&Faith>=6))return Act.Stand;
            if(p=="DodgeOnly"&&Options().Contains(Skill.Dodge))return Act.Dodge;
            return Act.Block;
        }
        if(Can(Act.Call))m.legalCall++;
        if(Can(Act.Valor))m.legalValor++;
        if(Can(Act.Ball))m.legalBall++;
        if(Can(Act.Pillars))m.legalPillar++;
        if(Can(Act.Hurl))m.legalHurl++;
        if(Level==15){
            if(w.links>=5)m.hasFive=1;
            if(Faith>=12)m.hasFaith=1;
            if(Can(Act.Spirit)){
                m.canSpirit=1;
                if(p is "Save" or "Reserve" or "Revised" or "FourLinks" or "Mixed" or "Bank")return Act.Spirit;
            }
        }
        if(p is "Reserve" or "Revised"){
            bool Free(Act a)=>Can(a)&&(Level<15||w.used||Faith>=12+Price(a));
            if(Living.Count()>=3&&Free(Act.Pillars)&&!SpiritOn)return Act.Pillars;
            if(Living.Count()>1&&Free(Act.Valor))return Act.Valor;
            return Act.Hook;
        }
        if(p is "Bank" or "FourLinks"||SpiritOn)return Act.Hook;
        if(p=="WallOnce"&&m.Wall==0&&Can(Act.Wall))return Act.Wall;
        if(p=="Stack"){
            if(w.warning==0&&Can(Act.Warning))return Act.Warning;
            if(w.wall==0&&Can(Act.Wall))return Act.Wall;
            if(w.carry==0&&Can(Act.Carry))return Act.Carry;
        }
        if(p=="Mixed"||p=="Save"||p=="Hold"){
            if(!Siege&&Focus.Data.Rank<3&&(Focus.Prepared||Focus.Plan==Move.Prepare)&&Can(Act.Call))return Act.Call;
            if(Living.Count()>=3&&Can(Act.Pillars))return Act.Pillars;
            if(Living.Count()>1&&Can(Act.Valor))return Act.Valor;
            if(Can(Act.Call)&&Level<9)return Act.Call;
            if(Can(Act.Call)&&Level>=14&&Focus.Guard>=4)return Act.Call;
            return Act.Hook;
        }
        Act candidate=p switch{
            "CallOnly"=>Act.Call,"ValorOnly"=>Act.Valor,"BallOnly"=>Act.Ball,"HurlOnly"=>Act.Hurl,
            "PillarOnly" or "Soft" or "Narrow" or "Lighter"=>Act.Pillars,"LiveOnly" when w.live==0=>Act.Live,
            "WarnOnly" when w.warning==0=>Act.Warning,"CarryOnly" when w.carry==0=>Act.Carry,
            "WallOnly" or "SmallWall" when w.wall==0=>Act.Wall,_=>Act.Hook};
        return Can(candidate)?candidate:Act.Hook;
    }
    Skill Peer(){
        var offered=Options().Where(s=>Cost(s)<=Faith&&!Locked(s)).ToArray();
        if(performance!=null&&!Defense){
            if(offered.Contains(Skill.Breath))return Skill.Breath;
            if(!Performing&&offered.Contains(Skill.JudgmentSong))return Skill.JudgmentSong;
            if(offered.Contains(Skill.Finale))return Skill.Finale;
            return Skill.Attack;
        }
        foreach(var a in new[]{Skill.Fire,Skill.Cleave,Skill.Darkness,Skill.Truth,Skill.Trap,Skill.Flurry,Skill.Triple,Skill.Team,Skill.Light,Skill.Dodge})
            if(offered.Contains(a)&&!(a==Skill.Cleave&&Living.Count()==1)&&!(a==Skill.Dodge&&Class==H.FutureWarrior))return a;
        return Defense?Skill.Block:Skill.Attack;
    }
    static readonly int[][] odds={new[]{0,80,69,55,40},new[]{0,95,88,80,65},new[]{0,99,97,93,86}};
    internal void Run(int seed,int accuracy,int tier,string mode){
        var offense=new Random(seed+31000);var defense=new Random(seed+32000);
        int startArmor=Armor.HP,initial=Foes.Count;
        m.startF=Faith-(Book?.LabBless??0);
        for(int i=0;i<200&&!Finished;i++){
            bool def=Defense,asked=NeedQuestion,first=First;
            var target=Living.Where(x=>!x.InPit).OrderBy(x=>x.HP).First();
            Focus=def?Pending.FirstOrDefault(x=>x.Direct&&x.Target==Hero)??target:OffensiveTarget(target)??target;
            EnforceTaunt();
            Second=Living.Where(x=>x!=Focus&&!x.InPit).OrderBy(x=>x.HP).FirstOrDefault();
            if(Siege){
                Book.Target=Foes.IndexOf(Focus);
                if(def&&Book.CanRedirect){
                    bool carry=w?.carry>0;
                    Book.SetProtection(mode=="Protect"||carry);
                }
            }
            Skill action;
            if(w!=null){
                if(w.lastRound!=Round){w.gains=0;w.lastRound=Round;}
                w.intercept=Siege&&def&&w.carry>0&&Book.Protecting&&Book.Frogs.Any(f=>f.Active&&f.Altar)&&Book.Frogs.Any(f=>f.Active&&!f.Altar);
                w.act=Choose(asked,mode);
                action=!def?Skill.Attack:w.act==Act.Dodge?Skill.Dodge:Skill.Block;
                if(asked){
                    var field=typeof(Counts).GetField(w.act.ToString());
                    field.SetValue(m,(int)field.GetValue(m)+1);
                    if(!def)m.casts++;
                }
            }else action=asked?Peer():Skill.Block;
            int v=asked?tier:1,old=Questions,hp=Hero.HP;
            bool ok=!asked||(def?defense:offense).Next(100)<odds[accuracy][v];
            if(asked&&def&&mode.StartsWith("Probe")&&m.probe==0&&m.wind==0&&4*hp>=Hero.Max&&
                hp-Hero.Max/4<=6&&Pending.Any(x=>x.Direct)){
                m.probe=1;m.probeRound=Round;m.probeHP=hp;ok=!mode.Contains("Miss");
            }
            if(asked){
                Initiative.RecordAnswer(ok,false,.5,1);
                if(def){m.def++;if(ok)m.goodDef++;}else m.off++;
            }
            if(def){
                int direct=Pending.Count(x=>x.Direct);m.direct+=direct;m.peak=Math.Max(m.peak,direct);
                if(!asked)m.emptyPhase++;
            }
            bool eligible=DefenseRewardEnabled;
            if(w!=null){
                if(asked){
                    if(!Can(w.act))throw new Exception("illegal choice");
                    Pay(Price(w.act));
                }
                if(def)PrepareDefense(ok);
                if(Siege)Book.Faith=Faith;
            }
            Resolve(action,v,ok);
            if(Questions-old!=(asked?1:0))throw new Exception("question count");
            m.defF+=DefenseFaithEarned;
            if(w!=null)EndPhase(asked,ok,def,first,eligible,hp);
            else m.harm+=Math.Max(0,hp-Hero.HP);
            if(w!=null&&m.probe==1&&m.probeRound==Round&&def){
                m.immediateWind=m.wind;m.afterHP=Hero.HP;m.afterF=Faith;m.afterC=w.links;
            }
            if(Faith<0||Faith>MaxFaith)throw new Exception("capacity");
            if(m.firstDown==0&&Foes.Take(initial).Any(x=>!x.Alive))m.firstDown=Questions;
            if(!Finished)Next();
        }
        m.win=Won&&(!Siege||Board.AltarStanding)?1:0;m.limit=Finished?0:1;
        m.altar=Siege?Board.AltarHp:0;m.q=Questions;m.rounds=Round;m.hp=Hero.HP;m.faith=Faith;
        m.wear=startArmor-Armor.HP;m.clean=m.harm==0?1:0;m.spend=Spent;m.earn=Recovered;m.bless=Book?.LabBless??0;
        m.drain=m.startF+m.earn+m.bless-m.spend-Faith;
        if(mode=="Lighter"&&m.Pillars==0)throw new Exception("no Pillars");
        if(w!=null&&(m.drain<0||m.defF>m.goodDef||m.extra>m.goodDef||m.fromDef>m.goodDef||m.links>2*Round||
            m.casts!=m.off||m.links-m.lost-5*m.usedU-(mode=="FourLinks"?4:5)*m.Spirit-m.six!=m.endLinks))
            throw new Exception("accounting "+m.drain);
    }
    internal void SiegeSetup(TriviaBattle book,BoardRun board){
        book.PreviewArmor=n=>Armor.Protection(n,ChestResistance.None);book.AbsorbArmor=AbsorbArmor;
        if(w!=null){book.LabBody=n=>Barriers(n,true);book.LabAltar=n=>Barriers(n,false);}
        Faith=book.Faith;Connect(book,board);
    }
 }
}
class Program {
    static T Make(int l,string scene,int seed,H h,string start,string mode){
        UnityEngine.Random.source=new Random(seed+912);
        B board=l switch{<=3=>B.Genesis,4=>B.Noah,<=6=>B.Abraham,7=>B.Jacob,8=>B.Joseph,9=>B.Moses,_=>B.Wilderness};
        bool siege=scene=="Siege",boss=scene is "Boss" or "Host";
        if(siege)board=B.Jacob;
        var r=new Random(seed+1345);
        var roster=BoardEncounters.RosterFor(board);
        int el=BoardEncounters.LevelForRoll(board,r.Next(100)),bossLevel=(int)board+5;
        int full=HeroOccupations.MaxHealth(h,l),hp=start switch{"Wounded" or "Worn"=>(full+1)/2,"Edge"=>full/4+3,_=>full};
        int f=start switch{"Equal"=>l==1?1:l+2,"Zero" or "Worn"=>0,_=>l+4};
        int weapon=l switch{<=2=>0,<=4=>1,<=6=>2,7=>1,<=9=>2,10=>3,_=>4};
        int armor=l switch{<=2=>0,<=6=>1,<=8=>2,9=>3,_=>4};
        if(start=="Bare")weapon=0;
        int wear=GearPiece.Durability(armor)*(start switch{"Damaged" or "Worn"=>3,"Edge"=>4,_=>0})/4;
        T.Spec Mob(int i)=>new(roster[r.Next(roster.Count)],Math.Max(1,el-(i>0?1:0)),scene=="Lt"?1:scene=="Sub"?2:0);
        var group=scene switch{
            "Host"=>T.BossFormation(l,bossLevel,seed),
            "Boss"=>new[]{new T.Spec(E.Warrior,bossLevel,3,T.Role.Invoker)},
            "Siege"=>Enumerable.Range(0,3).Select(_=>new T.Spec(E.FalseProphet,1,0,T.Role.Brute){HostOverride=T.Host.Spirit,Supernatural=true,Creature="UncleanSpirit"}).ToArray(),
            "Route" when l>=10=>new[]{new T.Spec(E.Warrior,4,2,T.Role.Brute),new T.Spec(E.Warrior,4,1,T.Role.Guardian)},
            "Route" when l==9=>new[]{new T.Spec(E.ArmedInfiltrator,7)},
            _=>Enumerable.Range(0,scene=="Route"?T.Limit(l):scene switch{"Two"=>2,"Three"=>3,"Four"=>4,_=>1}).Select(Mob).ToArray()
        };
        if(scene=="Host"){
            if((seed&1)==0)group[1]=new T.Spec(E.FutureThug,l,1,T.Role.Brute){Supernatural=true,Creature="RoaringLion"};
            if((seed&2)==0)group[2]=new T.Spec(E.FalseProphet,l,group[2].Rank,T.Role.Mender){Supernatural=true,Creature="UncleanSpirit"};
        }
        TriviaBattle card=null;
        if(boss){
            var chapter=board;
            bool isBoss=true,sower=chapter==B.Jacob,falseWitness=chapter==B.Abraham,cinderHerald=chapter==B.Noah,griefBearer=chapter==B.Joseph;
            int enemyHealth=(new[]{24,26,34,36,37,18,54})[(int)board]+(board is B.Genesis or B.Moses or B.Wilderness?0:r.Next(1,7));
            int warriorHealth=full,warriorFaith=f;
            var occupation=h;
            card=BOSS_LOADOUT : throw new Exception();
            card.ConfigureFearRank(TriviaBattle.FearRank.ChapterBoss,board==B.Wilderness?FearSpecial.WaterWave:FearSpecial.None,true);
            card.HasEmberMantle=cinderHerald;
            if(board==B.Moses)group[0].HostOverride=T.Host.Possessed;
        }else if(scene=="Route"&&l>=9){
            bool twins=l>=10;
            card=twins?new TriviaBattle(false,28,full,f,h,4,FearSpecial.PincerStrike,FearSpecial.CoveringGuard)
                :new TriviaBattle(false,26,full,f,h,7,FearSpecial.ShieldParry,FearSpecial.SplinteringBlow);
            card.ConfigureFearRank(twins?TriviaBattle.FearRank.SubBoss:TriviaBattle.FearRank.Minion);
            card.TwinCaptors=twins;
        }
        if(card!=null){
            card.AssignFearMoves(group[0].Type,board,seed);
            card.Flags(board==B.Joseph&&boss);
            card.ConfigureHero(l,0,false,0);
        }
        var t=new T(h,l,board,group,scene=="Route"&&l>=10?0:group.Length-1,seed,new T.Balance(),hp:hp,faith:f,world:23,weapon:weapon,armor:armor,
            armorWear:wear,guardian:h==H.BibleScholar?new EliorState(l):null,escort:h==H.ProdigalSon?new T.Escort():null,campaignBoss:card);
        if(scene=="Route"&&l>=10&&t.Foes.Any(x=>x.HP!=14))throw new Exception("twins");
        if(boss)t.Focus.Max=t.Focus.HP=scene=="Host"?(card.EnemyHealth*80+50)/100:card.EnemyHealth;
        t.EnterAtHealth();
        if(h==H.Watchman)t.Init(mode,seed);
        if(siege){
            var b=new BoardRun(seed,board);b.RaiseAltar();
            if(start=="Fragile")b.HurtAltar(9);
            var book=new TriviaBattle(false,12,hp,f,h,1);
            book.ConfigureHero(l,0,false,0);book.RandomIndex=new Random(seed+99).Next;
            book.StartSiege();book.StartTabletop(true,b,true);t.SiegeSetup(book,b);
        }
        return t;
    }
    record Case(string start,string policy,int tier=3,H hero=H.Watchman);
    static IEnumerable<Case> Cases(int l,string scene){
        foreach(string s in new[]{"Fresh","Damaged","Wounded","Zero","Worn"})yield return new(s,"Mixed");
        foreach(H h in Enum.GetValues<H>())yield return new("Equal",h==H.Watchman?"Mixed":"Peer",3,h);
        if(scene=="Siege"){
            foreach(string s in new[]{"Fresh","Fragile"})
            foreach(string p in new[]{"Basic","Protect","WallOnce","WallOnly","SmallWall","CarryOnly","WarnOnly","Stack","PillarOnly"})
                if(l>=9||p is "Basic" or "Protect")yield return new(s,p);
            yield break;
        }
        if(l>=3&&scene is ("One" or "Four" or "Host" or "Route" or "Sub")){
            yield return new("Fresh","Shout");
            if(l>=6){yield return new("Fresh","Brace");yield return new("Fresh","Both");}
        }
        foreach(string p in new[]{"Basic","Spend","StandOnly","DodgeOnly","CallOnly","LiveOnly","Stack","ValorOnly","BallOnly","HurlOnly","PillarOnly","Soft","Narrow","WarnOnly","CarryOnly","WallOnly"})
            if(l>=(p switch{"CallOnly"=>2,"LiveOnly"=>4,"ValorOnly"=>5,"BallOnly"=>7,"Spend"=>8,"WallOnly" or "Stack" or "HurlOnly"=>9,"Soft" or "Narrow" or "PillarOnly"=>10,"WarnOnly"=>3,"CarryOnly"=>6,_=>1}))
                yield return new("Fresh",p);
        if(scene is "Four" or "Host" or "Route"){
            foreach(int tier in new[]{1,2,4})foreach(string p in new[]{"Mixed","Basic","CallOnly","PillarOnly"})
                if(p!="PillarOnly"||l>=10)yield return new("Fresh",p,tier);
            yield return new("Bare","Mixed");
            if(l>=13)foreach(string p in new[]{"ProbeMiss","ProbeRight","ProbeMissNoWind","ProbeRightNoWind","ProbeMissHealOnly","ProbeRightHealOnly","ProbeMissRally","ProbeRightRally"})
                yield return new("Edge",p);
        }
        if(l>=10&&scene is ("One" or "Two" or "Three" or "Four" or "Host" or "Route")){
            foreach(int tier in new[]{1,2,3,4})yield return new("Fresh","Lighter",tier);
            if(l<15)yield return new("Fresh","Revised");
        }
        if(scene=="Host"&&l>=8)yield return new("Fresh","Hold");
        if(l==15)foreach(string p in new[]{"Bank","FourLinks","Save","Spend","Reserve","Revised"})foreach(string s in new[]{"Fresh","Worn","Zero"})
            if(s!="Fresh"||p!="Spend")yield return new(s,p);
    }
    static IEnumerable<Case> Solo(int l){
        foreach(string p in new[]{"Mixed","Shout","Voice","VoicePlus"})
            yield return new("Fresh",p);
    }
    static void Main(string[] args){
        bool solo=args.Length>2&&args[2]=="solo";
        int n=int.Parse(args[0]);
        var fields=typeof(T.Counts).GetFields();
        using var writer=new StreamWriter(args[1]);
        writer.WriteLine("level,scene,profile,start,policy,tier,hero,seed,"+string.Join(",",fields.Select(x=>x.Name)));
        foreach(E e in Enum.GetValues<E>())new T(H.FutureWarrior,1,0,new[]{new T.Spec(e,1)},0,11,new T.Balance());
        TriviaBattle.PoisonProof("FallenAngel");
        var scenes=new[]{"One","Two","Three","Four","Lt","Sub","Boss","Host","Route","Siege"};
        foreach(var l in Enumerable.Range(1,15)){
            if(solo&&l<3)continue;
            var jobs=(from scene in scenes where !solo||scene is ("Four" or "Host" or "Route") from profile in Enumerable.Range(0,3) from c in (solo?Solo(l):Cases(l,scene)) select (scene,profile,c)).ToList();
            Parallel.ForEach(jobs,new ParallelOptions{MaxDegreeOfParallelism=8},job=>{
                var (scene,profile,c)=job;
                var lines=new System.Text.StringBuilder();
                for(int i=0;i<n;i++){
                    int seed=100000*l+1000*(scene is "One" or "Two" or "Three" or "Four"?0:Array.IndexOf(scenes,scene))+19+i;
                    try{
                        var t=Make(l,scene,seed,c.hero,c.start,c.policy);
                        t.Run(seed,profile,c.tier,c.policy);
                        lines.AppendLine($"{l},{scene},{profile},{c.start},{c.policy},{c.tier},{c.hero},{i},"+string.Join(",",fields.Select(x=>x.GetValue(t.m))));
                    }catch(Exception ex){throw new Exception($"{l} {job} {seed}",ex);}
                }
                lock(writer)writer.Write(lines);
            });
            Console.WriteLine(l+" "+jobs.Count*n);
        }
    }
}
}
