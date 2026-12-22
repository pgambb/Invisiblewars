#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
using H=InvisibleWars.HeroOccupation;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        bool trialScanGrowth;
        [Serializable] sealed class TrialBoss
        {
            public int health=24;
            public SkillResistance[] skillResistances=null;
        }
        public static void ScholarSupportQA()
        {
            Tactical.ScholarSupport();
            for(int level=4;level<=15;level++){
                var b=new TriviaBattle(false,40,20,20,H.BibleScholar,level){FirstAdvancedSkill=AdvancedSkill.ScanWeakness};
                b.ConfigureHero(level,0,false,0);
                int old=b.ScanChance;
                b.trialScanGrowth=true;
                int next=b.ScanChance;
                b.ScanMatchup=ScanMatchup.Resistant;int resistant=b.ScanChance;
                b.ScanMatchup=ScanMatchup.Weak;int weak=b.ScanChance;
                b.ScanMatchup=ScanMatchup.Immune;
                if(b.ScanChance!=0||next<old||resistant>next||weak<next||level==15&&next!=65)
                    throw new Exception("Scan comparison "+level);
                UnityEngine.Debug.Log($"Scan L{level} neutral {old} -> {next}, resistant {resistant}, weak {weak}");
            }
            UnityEngine.Debug.Log("PASS Scholar support and Scan comparisons");
        }
        internal sealed partial class Tactical
        {
            internal static void ScholarSupport()
            {
                void Require(bool ok,string test){if(!ok)throw new Exception("Scholar support "+test);}
                T Fixture(){
                    var t=new T(H.BibleScholar,12,BoardChapter.Moses,new[]{
                        new Spec(BasicEnemy.FalseProphet,7),new Spec(BasicEnemy.FutureThug,6)},1,71,new Balance(),guardian:new EliorState(12));
                    t.Connect(null,new BoardRun(71));
                    foreach(var x in t.Foes){
                        x.HP=x.Max=40;x.Wait=x.WardTier=x.WardRounds=x.Stun=x.BurningTurns=0;
                        x.Fear=x.Cap=8;x.Done=false;
                    }
                    return t;
                }
                foreach(bool stun in new[]{false,true}){
                    var t=Fixture();var priest=t.Foes[0];var ally=t.Foes[1];
                    ally.HP=30;ally.Stun=stun?1:0;
                    t.Begin();
                    Require(priest.Target==ally&&priest.Plan==(stun?Move.Cleanse:Move.Mend),"plan");
                    t.InvokeFire(4,true);
                    int after=ally.HP;
                    Require(after==20,"unarmored fire");
                    ally.BurningTurns=2;t.Enemies(S.Block,3,true);
                    Require(ally.BurningTurns==1&&ally.HP==after-1+(stun?0:3),"burn and support");
                    Require(!ally.NeedsCleanse&&ally.Stun==0&&priest.Fear==7,"support cost");
                }
                foreach(int rank in new[]{1,2,3}){
                    var t=Fixture();var target=t.Foes[1];
                    target.WardTier=target.WardRounds=rank;
                    int preview=t.FirePreview(target,4);
                    t.InvokeFire(4,true);
                    Require(preview==new[]{0,8,5,3}[rank]&&t.FireLoss[target]==preview&&target.WardTier==0,"ward "+rank);
                }
                var dead=Fixture();var healer=dead.Foes[0];
                dead.Foes[1].HP=20;dead.Begin();healer.HP=1;healer.BurningTurns=1;
                dead.Enemies(S.Block,3,true);
                Require(!healer.Alive&&dead.Healing==0,"lethal fire cancels heal");
            }
        }
        public static void ScholarBossTrials()
        {
            var root=Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath,"../../planning"));
            var tiers=new[]{new List<int>(),new List<int>()};
            var rates=new double[2,5];
            foreach(string line in File.ReadLines(Path.Combine(root,"GenesisCombatProfile.tsv")).Skip(1)){
                var f=line.Split('\t');
                int lane=int.Parse(f[0]),tier=1+(int)Enum.Parse<QuestionDifficulty>(f[1]);
                int good=int.Parse(f[3]),n=good+int.Parse(f[2]);
                tiers[lane].AddRange(Enumerable.Repeat(tier,n));
                rates[lane,tier]=(double)good/n;
            }
            using var file=new StreamWriter(Path.Combine(root,"ScholarBossTrials.tsv"));
            file.WriteLine("level\tboard\tstart\tpolicy\tfights\twins\tquestions\thp\tfaith\tfalls\tcalls\tcasts\thits\tburnDamage\tscans\thints\trescuedAnswers");
            int unlock=Brimstone.Rules.igniteLevel,total=0;
            try{
                foreach(int level in Enumerable.Range(4,12)){
                    int index=(level-2)/2;
                    var chapter=(BoardChapter)index;
                    string id=new[]{"FallenAngel","CinderHerald","FalseWitness","SowerOfStrife","GriefBearer","MosesCommander","FallenAngel"}[index];
                    var asset=UnityEngine.Resources.Load<UnityEngine.TextAsset>("Encounters/"+id);
                    var intro=UnityEngine.JsonUtility.FromJson<TrialBoss>(asset.text);
                    var moves=index switch{
                        1=>new[]{FearSpecial.EmberBrand,FearSpecial.CinderWave,FearSpecial.AshMantle,FearSpecial.CinderHaste},
                        2=>new[]{FearSpecial.AccusingVoice,FearSpecial.FalseTestimony,FearSpecial.BorrowedFace,FearSpecial.Pressure},
                        3=>new[]{FearSpecial.VenomThorns,FearSpecial.DreadBlade,FearSpecial.DarkGuard,FearSpecial.Urgency,FearSpecial.CounterfeitReward,FearSpecial.PlayerStunFaith,FearSpecial.PlayerStunItems},
                        5=>new[]{FearSpecial.DreadBlade,FearSpecial.DarkGuard,FearSpecial.Renewal,FearSpecial.DreadCry},
                        _=>new[]{index==4?FearSpecial.FrostGale:FearSpecial.StormField,FearSpecial.DreadBlade,FearSpecial.DarkGuard,FearSpecial.Renewal,FearSpecial.DreadCry}
                    };
                    foreach(int divisor in new[]{1,2})
                    foreach(string policy in new[]{"solo","staff","fire","noBurn","scan","growth","hints","serpent"}){
                        if(policy=="noBurn"&&level<unlock||policy=="growth"&&level<=10)continue;
                        Brimstone.Rules.igniteLevel=policy=="noBurn"?99:unlock;
                        int wins=0,q=0,hp=0,fp=0,falls=0,calls=0,casts=0,hits=0,ticks=0,scans=0,hints=0,saves=0;
                        const int trials=150;
                        for(int seed=0;seed<trials;seed++){
                            int key=level*10000+seed;
                            var run=new BoardRun(key,chapter){SimulationLevel=level};run.AdjustConstructWorldFear(10-run.Fear);
                            var hero=H.BibleScholar;
                            var b=new TriviaBattle(true,index==6?54:intro.health,HeroOccupations.MaxHealth(hero,level)/divisor,
                                HeroOccupations.MaxFaith(hero,level)/divisor,hero,index+5,moves[0],moves.Skip(1).ToArray()){
                                SkillResistances=intro.skillResistances,FirstAdvancedSkill=AdvancedSkill.ScanWeakness,
                                ScanMatchup=index==1?ScanMatchup.Weak:index==2?ScanMatchup.Resistant:index==3?ScanMatchup.Immune:ScanMatchup.Neutral,
                                trialScanGrowth=policy=="growth",RandomIndex=new Random(key+8123).Next};
                            b.ConfigureHero(level,0,false,0);
                            b.ConfigureFearRank(FearRank.ChapterBoss,index==6?FearSpecial.WaterWave:FearSpecial.None,charges:true);
                            b.AssignFearMoves(BasicEnemy.Warrior,chapter,key);
                            var armor=new GearPiece();
                            b.PreviewArmor=d=>armor.Protection(d,0);
                            b.AbsorbArmor=(d,k)=>{int save=armor.Protection(d,k);armor.wear+=save;return save;};
                            if(policy!="solo"){b.Elior=new EliorState(level);b.Elior.StartFight();}
                            b.StartTabletop(true,run,true);
                            var rolls=new[]{new Random(key+1000),new Random(key+2000)};
                            bool fell=false;
                            for(int i=0;!b.IsFinished&&i<180;i++){
                                bool defense=b.EnemyAction;
                                int lane=defense?1:0;
                                var dice=rolls[lane];
                                int v=tiers[lane][dice.Next(tiers[lane].Count)];
                                for(int j=0;j<100&&(!b.CanChooseAdvancedTier((QuestionDifficulty)(v-1))||b.LocksTier((QuestionDifficulty)(v-1),QuestionDifficulty.VeryHard));j++)
                                    v=tiers[lane][dice.Next(tiers[lane].Count)];
                                bool ok=dice.NextDouble()<rates[lane,v]-.20;
                                double rescue=dice.NextDouble();
                                b.PrepareReadiness();
                                if(b.Elior?.HP==0&&b.Faith>=10&&b.Issue(GuardianOrder.Summon,run))calls++;
                                if(defense){
                                    if(b.CanTableDodge)b.TrySelectTableReaction(TableReaction.Dodge);
                                    else if(!b.TryPowerDefense()&&!b.TryTableClassReaction())b.TrySelectTableReaction(TableReaction.Block);
                                }
                                else if(b.Turn==BattleTurn.ChooseAction){
                                    if(!(policy=="serpent"&&b.TryCommitFaith(1))&&(policy=="staff"||!b.TryCommitFaith(3))){
                                        if((policy=="scan"||policy=="growth")&&!b.ScanUsed&&b.CanScan){b.UseScan();scans++;}
                                        if(b.Turn==BattleTurn.ChooseAction&&!b.TryCommitFaith(0))throw new Exception("Cannot attack "+b.Turn);
                                    }
                                }
                                if((policy=="hints"||policy=="serpent")&&b.RollInsight(new object(),(QuestionDifficulty)(v-1),4,true)>0){
                                    hints++;
                                    if(!ok&&rescue<(b.Insight==2?1d/3:1d/9)){saves++;ok=true;}
                                }
                                b.ResolveTabletop(ok,(QuestionDifficulty)(v-1),run);
                                if(b.Elior?.HP==0)fell=true;
                                if(b.FireAttempt)casts++;
                                if(b.FireSucceeded)hits++;
                                ticks+=b.turnBurn;q++;
                            }
                            if(!b.IsFinished)throw new Exception("Boss stalled "+key+" "+policy);
                            if(b.WarriorHealth>0)wins++;
                            if(fell)falls++;
                            hp+=b.WarriorHealth;fp+=b.Faith;total++;
                        }
                        file.WriteLine(string.Join("\t",level,chapter,100/divisor,policy,trials,wins,q,hp,fp,falls,calls,casts,hits,ticks,scans,hints,saves));
                    }
                    file.Flush();
                }
            }finally{Brimstone.Rules.igniteLevel=unlock;}
            UnityEngine.Debug.Log("PASS Scholar boss trials "+total);
        }
        // Paired, isolated encounters. Never use the live campaign save or preferences.
        public static void ScholarTrials()=>RunScholarTrials(false);
        public static void ScholarGenesisGroups()=>RunScholarTrials(true);
        static void RunScholarTrials(bool genesis)
        {
            var root=Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath,"../../planning"));
            var tiers=new[]{new List<int>(),new List<int>()};
            var accuracy=new double[2,5];
            foreach(string line in File.ReadLines(Path.Combine(root,"GenesisCombatProfile.tsv")).Skip(1)){
                var fields=line.Split('\t');
                int lane=int.Parse(fields[0]),tier=1+(int)Enum.Parse<QuestionDifficulty>(fields[1]);
                int good=int.Parse(fields[3]),n=good+int.Parse(fields[2]);
                tiers[lane].AddRange(Enumerable.Repeat(tier,n));
                accuracy[lane,tier]=(double)good/n;
            }
            var balance=new T.Balance();
            var rules=Brimstone.Rules;
            int unlock=rules.igniteLevel;
            var path=Path.Combine(root,genesis?"WhiteSerpentGroups.tsv":"ScholarTrials.tsv");
            using var output=new StreamWriter(path);
            output.WriteLine("level\tboard\tpenalty\tpolicy\tfights\twins\tquestions\thp\tfaith\tfallen\tresummons\tcasts\thits\tfireDamage\tburnTicks\tscans\thints\trescuedAnswers\thealedHP\twards\tbroken\tcleanses");
            int total=0;
            try{
                foreach(int level in genesis?new[]{4,6,7}:Enumerable.Range(4,12)){
                    var chapter=genesis?BoardChapter.Genesis:(BoardChapter)((level-2)/2);
                    var roster=BoardEncounters.RosterFor(chapter);
                    foreach(int penalty in new[]{15,20,25})
                    foreach(string policy in genesis?new[]{"staff","hints","mixed"}:new[]{"solo","staff","fire","noBurn","scan","growth","hints","serpent","support"}){
                        if(policy=="noBurn"&&level<unlock||policy=="growth"&&level<=10)continue;
                        rules.igniteLevel=policy=="noBurn"?99:unlock;
                        const int trials=100;
                        int won=0,q=0,hp=0,fp=0,falls=0,calls=0,casts=0,hits=0,damage=0,ticks=0,scans=0,hints=0,saves=0,heal=0,wards=0,broken=0,clean=0;
                        for(int seed=0;seed<trials;seed++){
                            int key=level*10000+seed;
                            var random=new Random(key);
                            int enemy=BoardEncounters.LevelForRoll(chapter,random.Next(100));
                            var group=new T.Spec[T.Limit(level)];
                            for(int i=0;i<group.Length;i++){
                                var kind=roster[random.Next(roster.Count)];
                                if(policy=="support")kind=new[]{BasicEnemy.FalseProphet,BasicEnemy.Warrior,BasicEnemy.Bowman,BasicEnemy.Firebrand}[i];
                                group[i]=new T.Spec(kind,i==0?enemy:enemy-1);
                            }
                            var g=policy=="solo"?null:new EliorState(level);
                            var t=new T(H.BibleScholar,level,chapter,group,group.Length-1,key,balance,world:10,guardian:g){Learned=AdvancedSkill.ScanWeakness};
                            var book=new TriviaBattle(false,t.Focus.Max,t.Hero.HP,t.Faith,H.BibleScholar,enemy){
                                Playtest=true,Tabletop=true,trialScanGrowth=policy=="growth",RandomIndex=new Random(key+500).Next};
                            book.ConfigureHero(level,0,false,0);
                            t.Connect(book,new BoardRun(key,chapter){SimulationLevel=level});
                            var rolls=new[]{new Random(key+1000),new Random(key+2000)};
                            bool fell=false;
                            for(int step=0;!t.Finished&&step<200;step++){
                                if(!t.Defense)t.Focus=t.Living.OrderBy(a=>a.HP).First();
                                t.PrepareBook();
                                if(g?.HP==0&&t.Faith>=10&&t.Issue(GuardianOrder.Summon))calls++;
                                int lane=t.Defense?1:0,v=1;
                                bool ok=true;
                                var s=t.Defense?S.Block:S.Attack;
                                if(t.NeedQuestion){
                                    var dice=rolls[lane];
                                    v=tiers[lane][dice.Next(tiers[lane].Count)];
                                    ok=dice.NextDouble()<accuracy[lane,v]-penalty*.01;
                                    double rescue=dice.NextDouble();
                                    bool Can(S skill)=>t.Options().Contains(skill)&&t.Faith>=t.Cost(skill);
                                    if(t.Defense){
                                        if(t.Pending.All(a=>!a.Direct||a.Card.CanTableDodge)&&Can(S.Dodge))s=S.Dodge;
                                        else if(Can(S.Reinforced))s=S.Reinforced;
                                    }
                                    else if(policy=="serpent"&&Can(S.Serpent))s=S.Serpent;
                                    else if(policy!="staff"&&Can(S.Fire)&&(policy!="mixed"||t.Living.Count()>1))s=S.Fire;
                                    else if(policy=="mixed"&&t.Focus.HP>=5&&Can(S.Serpent))s=S.Serpent;
                                    else if((policy=="scan"||policy=="growth")&&book.CanScan&&!book.ScanUsed){
                                        book.UseScan();t.Scanned=t.Focus;t.ReadBook();scans++;
                                    }
                                    t.SetQuestion(s);
                                    if((genesis||policy=="hints"||policy=="serpent")&&book.RollInsight(new object(),(QuestionDifficulty)(v-1),4,true)>0){
                                        hints++;
                                        if(!ok&&rescue<(book.Insight==2?1d/3:1d/9)){saves++;ok=true;}
                                    }
                                }
                                t.Resolve(s,v,ok);
                                if(g?.HP==0)fell=true;
                                if(s==S.Fire){casts++;if(ok)hits++;damage+=t.FireLoss.Values.Sum();}
                                ticks+=t.Events.Count(e=>e.cue==T.Cue.Ignite);
                                clean+=t.Events.Count(e=>e.cue==T.Cue.Support&&e.from.Plan==T.Move.Cleanse);
                                t.Next();
                            }
                            if(!t.Finished)throw new Exception("Unresolved "+key+" "+policy);
                            if(t.Won)won++;
                            if(fell)falls++;
                            q+=t.Questions;hp+=t.Hero.HP;fp+=t.Faith;heal+=t.Healing;wards+=t.WardsCast;broken+=t.WardsBroken;total++;
                        }
                        output.WriteLine(string.Join("\t",level,chapter,penalty,policy,trials,won,q,hp,fp,falls,calls,casts,hits,damage,ticks,scans,hints,saves,heal,wards,broken,clean));
                    }
                    output.Flush();
                }
            }finally{rules.igniteLevel=unlock;}
            UnityEngine.Debug.Log("PASS Scholar formation trials "+total);
        }
    }
}
#endif
