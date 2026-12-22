#if UNITY_EDITOR
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using H=InvisibleWars.HeroOccupation;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        public static void TacticalQA()=>RunTactics("TacticalTrials.tsv");
        public static void CompanionTactics()=>RunTactics("CompanionTactical.tsv");
        static void RunTactics(string report)
        {
            TabletopCombatQA.Run();
            string root=Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath,"../../planning"));
            var b=new T.Balance();
            b.Validate();
            UnityEngine.JsonUtility.FromJsonOverwrite(File.ReadAllText(Path.Combine(root,"TacticalBalance.json")),b);
            b.Validate();
            int checks=0;
            void Check(bool ok,string name){if(!ok)throw new Exception("Tactical "+name);checks++;}
            T Test(int n=2,int level=5)=>new(H.ProdigalSon,level,0,Enumerable.Range(0,n).Select(i=>new T.Spec(BasicEnemy.FutureThug,1)).ToArray(),3,12,b);
            void Both(T t)
            {
                t.Ready=true;Check(t.Call(true)&&!t.Call(true),"sword");
                t.Called=false;t.Ready=true;Check(t.Call(false),"shield");
            }
            var d=Test();Both(d);d.Defense=true;
            foreach(var x in d.Foes){x.Target=d.Hero;x.Damage=3;}
            d.Resolve(S.Block,1,false);
            Check(d.Intercepted==2&&d.Armor.wear==2&&d.Questions==1&&d.Actions==2,"shared defense/armor");
            d=Test(2,10);Both(d);d.Defense=false;d.First=false;
            int start=d.Faith;
            d.Resolve(S.Triple,4,false);
            Check(d.LostCover&&d.Spent==8&&d.Faith==start-6&&d.Foes.All(a=>a.HP==a.Max),"triple miss");
            d.Next();Check(d.LostCover,"initiative");
            d=Test(1,15);Both(d);d.Defense=true;d.Hero.HP=1;d.Armor.wear=8;
            d.Focus.Damage=9;d.Focus.Target=d.Hero;
            d.Resolve(S.Block,1,false);
            Check(d.Servants&&d.Hero.Alive&&!d.Shield.Alive&&!d.Sword.Alive&&!d.CanCall(true),"servants");
            d=Test();d.Defense=false;d.First=true;d.Focus.HP=1;
            d.Resolve(S.Attack,4,true);d.Next();
            Check(!d.Foes[0].Alive&&d.Pending.Count()==1,"no retarget");
            d=Test(4);d.Defense=false;d.Focus=d.Foes[0];d.Second=d.Foes[1];d.Faith=3;
            foreach(var x in d.Foes)x.Evade=false;
            d.Resolve(S.Flurry,4,true);
            Check(d.Questions==1&&d.Spent==2&&d.Recovered==3&&d.Foes.Count(x=>x.HP<x.Max)==2,"shared offense");
            d=Test();Both(d);d.Defense=true;d.Shield.HP=1;
            foreach(var x in d.Foes){x.Target=d.Shield;x.Damage=5;}
            d.Resolve(S.Block,1,false);
            Check(d.Intercepted==0&&d.Hero.HP==d.Hero.Max&&!d.Shield.Alive&&d.Actions==1,"canceled target");
            d=Test(1);d.Defense=false;d.Focus.HP=1;d.Focus.Evade=false;
            d.Resolve(S.Attack,4,true);int reward=d.Score;d.Next();
            Check(d.Finished&&d.Won&&d.Loot==1&&d.Score==reward,"one settlement");
            foreach(var role in Enum.GetValues(typeof(T.Role)).Cast<T.Role>())
            {
                var unit=new T.Spec(BasicEnemy.Warrior,3,0,role);
                var t=new T(H.Minister,3,0,new[]{unit,new T.Spec(BasicEnemy.Bowman,3)},1,22,b);
                int startHp=t.Foes[0].Max;
                for(int i=0;i<30&&!t.Finished;i++)
                {
                    t.Resolve(t.Options().First(),4,true);
                    Check(t.Foes.Count<=3&&t.Foes[0].Max==startHp,"reinforcement limit and stable HP");t.Next();
                }
            }
            for(int l=1;l<=15;l++)
            for(int i=0;i<7;i++)
            {
                var spec=T.Generate(0,l,i,42,b);
                Check(spec.Sum(x=>b.costs[x.Rank])<=b.budgets[i]&&spec.All(x=>x.Rank<2)&&spec.Length<=T.Limit(l),"builder");
            }
            var profile=File.ReadLines(Path.Combine(root,"Construct_Answer_Profile.tsv")).Skip(1).Select(s=>s.Split('\t'))
                .GroupBy(r=>r[0]).ToDictionary(g=>g.Key,g=>g.Select(r=>((int)Enum.Parse<QuestionDifficulty>(r[1])+1,r[2]=="correct")).ToArray());
            using var log=new StreamWriter(Path.Combine(root,report));
            log.WriteLine("hero\tlevel\tencounter\tpolicy\tn\twinPct\tmedianWin\tmedianLoss\tp90\tquestions\tinPerRound\tworst\tspent\trecovered\tactions\tinterrupt\thealed\tprotected\tscorePerFight\tscorePerQuestion\tsilver\tloot\tover40\tstalls\tswordAlive\tshieldAlive\tswordDmg\tbashDmg\tintercept\tcombos\tangelTargets\tsummons\tuses");
            foreach(H h in Enum.GetValues(typeof(H)))
            foreach(int l in new[]{1,3,5,10,15})
            foreach(string scenario in new[]{"1","2","3","4","Lt","Sub","Boss","Finale","SoloLive","Covenant"})
            foreach(string policy in h==H.ProdigalSon?new[]{"basic","skills","sword","shield","both","combo"}:new[]{"basic","skills"})
            {
                bool baseline=scenario=="SoloLive";
                if(baseline&&policy!="basic")continue;
                var results=new List<T>();var win=new List<int>();var loss=new List<int>();
                const int N=64;
                int stalls=0;
                for(int seed=1;seed<=N;seed++)
                {
                    int el=Math.Min(l,8);
                    T.Spec Mob(int rank=0)=>new(BasicEnemy.Warrior,el,rank,T.Role.Brute);
                    var group=scenario switch {
                        "Covenant"=>T.Formation(1,el),"Lt"=>new[]{Mob(1)},"Sub"=>new[]{Mob(2)},"Boss"=>new[]{Mob(3)},
                        "Finale"=>T.Formation(4,el),"SoloLive"=>new[]{Mob()},
                        _=>Enumerable.Range(0,int.Parse(scenario)).Select(i=>Mob()).ToArray()};
                    int tier=scenario switch {"Lt"=>1,"Sub"=>3,"Boss"=>5,"Finale"=>6,_=>group.Length-1};
                    var t=new T(h,l,0,group,tier,seed,b);
                    results.Add(t);
                    var answers=new[]{new Random(seed+30000),new Random(seed+60000)};
                    (int,bool) Reply(bool defend)
                    {
                        var p=profile[defend?"defense":"attack"];
                        return p[answers[defend?1:0].Next(p.Length)];
                    }
                    if(baseline)
                    {
                        var run=new BoardRun(seed,BoardChapter.Genesis){SimulationLevel=l};
                        var m=new TriviaBattle(false,t.Focus.Max,t.Hero.Max,t.Faith,h,el);
                        m.ConfigureHero(l,0,false,0);m.ConfigureFearRank(FearRank.Minion);m.AssignFearMoves(BasicEnemy.Warrior,0,seed);
                        m.RandomIndex=new Random(seed).Next;
                        m.PreviewArmor=n=>t.Armor.Protection(n,0);
                        m.AbsorbArmor=(n,k)=>{int p=t.Armor.Protection(n,k);t.Armor.wear+=p;return p;};
                        m.StartTabletop(true,run,true);
                        while(!m.IsFinished&&t.Questions<160)
                        {
                            bool defend=m.EnemyAction;
                            if(defend)m.TrySelectTableReaction(m.CanTableBlock?TableReaction.Block:TableReaction.Dodge);
                            else m.TryCommitFaith(0);
                            var (v,ok)=Reply(defend);int prev=m.WarriorHealth;
                            m.ResolveTabletop(ok,(QuestionDifficulty)(v-1),run);t.Questions++;
                            if(m.AttackAidPending)m.ResolveAttackAid(false);
                            t.Incoming+=prev-m.WarriorHealth;t.Worst=Math.Max(t.Worst,prev-m.WarriorHealth);
                        }
                        t.Round=m.RoundNumber;t.Finished=m.IsFinished;t.Won=m.Turn==BattleTurn.Victory;
                    }
                    else for(int phase=0;phase<320&&!t.Finished;phase++)
                    {
                        if(policy is "sword" or "both" or "combo")t.Call(true);
                        if(policy is "shield" or "both" or "combo")t.Call(false);
                        if(!t.Defense)
                        {
                            t.Focus=t.Living.OrderBy(x=>x.HP).First();
                            t.Second=t.Living.FirstOrDefault(x=>x!=t.Focus);
                        }
                        var options=t.Options().Where(s=>t.Cost(s)<=t.Faith).ToArray();
                        var action=options[0];
                        if(policy=="skills"||policy=="combo")
                        {
                            foreach(var choice in new[]{S.Triple,S.Team,S.Fire,S.Cleave,S.Darkness,S.Truth,S.Trap,S.Flurry,S.Light,S.Bearer,S.Fieldcraft,S.Rebuke,S.Reinforced})
                                if(options.Contains(choice)&&!(choice==S.Cleave&&t.Living.Count()==1)){action=choice;break;}
                        }
                        var (v,ok)=t.NeedQuestion?Reply(t.Defense):(1,true);
                        Check(t.Pending.Count(a=>a.Direct)<=b.attackers[t.Foes.Count-1]&&t.Pending.Sum(a=>a.Damage)<=b.damage[tier],"announced budget");
                        t.Resolve(action,v,ok);
                        Check(t.Faith>=0&&t.Faith<=t.MaxFaith&&t.Foes.All(a=>a.Fear>=0&&a.HP>=0),"resources");
                        t.Next();
                    }
                    if(!t.Finished)stalls++;
                    else (t.Won?win:loss).Add(t.Questions);
                }
                int Q(IEnumerable<int> a,double p)=>a.OrderBy(x=>x).Skip(Math.Max(0,(int)Math.Ceiling(p*a.Count())-1)).FirstOrDefault();
                int Sum(Func<T,int> f)=>results.Sum(f);
                double Ratio(int n,int m)=>Math.Round((double)n/Math.Max(1,m),3);
                var uses=results.SelectMany(t=>t.Usage).GroupBy(k=>k.Key).Select(g=>g.Key+"="+g.Sum(x=>x.Value));
                log.WriteLine(string.Join("\t",h,l,scenario,policy,N,Ratio(win.Count*100,N),Q(win,.5),Q(loss,.5),Q(win.Concat(loss),.9),Sum(t=>t.Questions),
                    Ratio(Sum(t=>t.Incoming),Sum(t=>t.Round)),results.Max(t=>t.Worst),Sum(t=>t.Spent),Sum(t=>t.Recovered),Sum(t=>t.Actions),
                    Sum(t=>t.Interrupted),Sum(t=>t.Healing),Sum(t=>t.Covered),Ratio(Sum(t=>t.Score),N),Ratio(Sum(t=>t.Score),Sum(t=>t.Questions)),Sum(t=>t.Silver),Sum(t=>t.Loot),
                    results.Count(t=>t.Questions>40),stalls,results.Count(t=>t.Sword?.Alive==true),results.Count(t=>t.Shield?.Alive==true),
                    Sum(t=>t.SwordHits),Sum(t=>t.BashHits),Sum(t=>t.Intercepted),Sum(t=>t.Combos),Sum(t=>t.Targeted),Sum(t=>t.Calls),string.Join(" ",uses.DefaultIfEmpty("n/a"))));
            }
            UnityEngine.Debug.Log("PASS tactical assertions "+checks);
        }
    }
}
#endif
