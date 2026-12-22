#if UNITY_EDITOR
using System;
using System.Linq;
using H=InvisibleWars.HeroOccupation;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal sealed partial class Tactical
        {
            internal void TestTicks()=>BurnFormation();
        }
        public static void FireQA()
        {
            void Check(bool ok,string message){if(!ok)throw new Exception("Fire QA "+message);}
            var rules=Brimstone.Rules;
            var saved=rules.immune;
            try{
                rules.immune=new[]{"Bowman"};
                var types=new[]{BasicEnemy.Warrior,BasicEnemy.FalseProphet,BasicEnemy.Firebrand,BasicEnemy.Bowman};
                Tactical Formation(int count,int rank,int level=6,int seed=31){
                    var group=types.Take(count).Select((kind,i)=>new Tactical.Spec(kind,3,i==0?rank:0)).ToArray();
                    var g=new EliorState(level);
                    var t=new Tactical(H.BibleScholar,level,0,group,count-1,seed,new Tactical.Balance(),guardian:g);
                    t.Connect(null,new BoardRun(123));
                    t.Defense=false;t.NeedQuestion=true;t.First=true;t.Focus=t.Foes[0];t.Faith=20;g.Spent=true;
                    foreach(var x in t.Foes){x.HP=x.Max=50;x.Soak=x.Guard=99;x.Evade=true;x.WardTier=0;}
                    t.SetQuestion(S.Fire);
                    return t;
                }
                for(int n=1;n<=4;n++)for(int tier=1;tier<=4;tier++)foreach(bool ok in new[]{false,true}){
                    var t=Formation(n,0);
                    int hero=t.Hero.HP,guard=t.Companion.HP,start=t.Round;
                    int power=tier+4;
                    int[] amounts={power,(3*power+1)/2,(power+1)/2,0};
                    t.Resolve(S.Fire,tier,ok);
                    Check(t.FireLoss.Count==(ok?n:0)&&t.Hero.HP==hero&&t.Companion.HP==guard,"targets");
                    for(int i=0;i<n;i++)Check(t.Foes[i].HP==50-(ok?amounts[i]:0),"damage "+i+" "+t.Foes[i].HP);
                    Check(t.Faith==12+(ok?tier-1:0),"Faith "+t.Faith);
                    t.Round=start+2;Check(t.FireWait==1,"cooldown");t.Round++;Check(t.FireWait==0,"ready");
                }
                foreach(int rank in new[]{2,3}){
                    var t=Formation(1,rank);t.Resolve(S.Fire,4,true);Check(t.FireLoss.Single().Value==12,"rank "+rank);
                }
                foreach(bool siege in new[]{false,true})foreach(bool correct in new[]{true,false}){
                    var run=new BoardRun(123);
                    var b=new TriviaBattle(!siege,siege?12:50,50,20,H.BibleScholar,3);
                    b.ConfigureHero(6,8,false,0);
                    int r=0;b.RandomIndex=n=>n==6&&++r%2==1?5:0;
                    if(siege)b.StartSiege();
                    b.StartTabletop(true,run,true);
                    Check(b.TryCommitFaith(3),"commit");
                    b.ResolveTabletop(correct,QuestionDifficulty.VeryHard,run);
                    Check(b.FireAttempt&&b.FireSucceeded==correct,"result");
                    Check(b.EnemyHealth==(correct?(siege?0:38):(siege?12:50)),"solo "+siege+" "+b.EnemyHealth);
                }
                Check(rules.Chance(11,4)==0&&Enumerable.Range(1,4).Select(i=>rules.Chance(12,i)).SequenceEqual(new[]{10,20,35,50}),"unlock");
                for(int tier=1;tier<=4;tier++){
                    int hits=0,split=0;
                    for(int seed=1;seed<=250;seed++){
                        var sample=Formation(4,0,12,seed);
                        sample.Resolve(S.Fire,tier,true);
                        int count=sample.Foes.Count(x=>x.BurningTurns>0);
                        if(count>0&&count<3)split++;
                        hits+=count;
                    }
                    UnityEngine.Debug.Log($"Ignition tier {tier} {hits}/750, mixed casts {split}/250");
                    Check(split>0&&Math.Abs(hits/7.5-rules.Chance(12,tier))<6,"independent rolls");
                }
                var odds=rules.igniteChance;
                try{
                    rules.igniteChance=new[]{100,100,100,100};
                    var t=Formation(4,0,12);
                    t.Resolve(S.Fire,4,true);
                    Check(t.Foes.Select(x=>x.BurningTurns).SequenceEqual(new[]{2,2,2,0}),"ignition");
                    var victim=t.Foes[0];victim.HP=1;victim.Done=false;victim.Target=t.Hero;
                    var other=t.Foes[1];int hp=other.HP;
                    t.TestTicks();
                    Check(!victim.Alive&&victim.Done&&other.HP==hp-1,"lethal tick");
                    t.TestTicks();t.TestTicks();
                    Check(other.HP==hp-2&&other.BurningTurns==0,"duration");
                    var b=new TriviaBattle(true,50,50,20,H.BibleScholar,3);
                    b.ConfigureHero(12,8,false,0);
                    int r=0;b.RandomIndex=n=>n==6&&++r%2==1?5:0;
                    var run=new BoardRun(123);
                    b.StartTabletop(true,run,true);
                    Check(b.TryCommitFaith(3),"passive commit");
                    b.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
                    Check(b.FireBurn[0]==1&&b.EnemyHealth==34,"boss tick "+b.EnemyHealth);
                    b.BurnBeforeAction();b.BurnBeforeAction();
                    Check(b.EnemyHealth==33,"boss expiry");
                    UnityEngine.Debug.Log("PASS Consuming Fire level, chance, exclusion, lethal tick and expiry");
                }finally{rules.igniteChance=odds;}
                UnityEngine.Debug.Log("PASS Brimstone 1-4 targets, elements, ranks, cooldown, ally, boss and siege");
            }finally{rules.immune=saved;}
        }
    }
}
#endif
