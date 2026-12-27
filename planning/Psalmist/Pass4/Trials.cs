    record Setting(string policy,int mode=0,int hero=5,string start="Full",int tactic=0);
    static bool probe;
    static IEnumerable<Setting> Cases(int l,int scene,int profile){
        if(probe){
            foreach(int m in new[]{0,1,3})
            foreach(int t in new[]{-5,5,-6,6})yield return new("Refuge",m,tactic:t);
            yield break;
        }
        if(profile!=3)for(int h=0;h<5;h++) yield return new(((H)h).ToString(),hero:h);
        foreach(string k in new[]{"Refuge","Judgment"})
        for(int m=0;m<=3;m++){
            yield return new(k,m);
            if(profile==1){
                yield return new(k,m,start:"Low");
                yield return new(k,m,start:"Worn");
                if(k=="Refuge"&&m==2&&l>=6)yield return new(k,m,start:"Reverse");
            }
            if((m&1)==0)continue;
            foreach(int choice in new[]{1,2,3,4}){
                yield return new(k,m,tactic:choice);
                yield return new(k,m,tactic:-choice);
            }
        }
    }
    static void Main(string[] args){
        probe=args.Length==3;
        int n=int.Parse(args[0]);
        using var writer=new StreamWriter(args[1]);
        writer.WriteLine("level,scene,profile,policy,mode,start,tactic,i,win,stall,q,hp,faith,band,emergency,praise,attempt,loss,cross,absorb,reprisals,extra,forced,pdamage");
        Make(1,0,1,(H)5,6);Make(10,8,1,(H)5,15);
        Make(15,3,9,(H)5,20).Validate();
        Make(15,3,9,(H)5,20).CheckFour();
        foreach(E e in Enum.GetValues(typeof(E)))new T(H.FutureWarrior,1,0,new[]{new T.Spec(e,1)},0,11,new T.Balance());
        var jobs=(from l in levels from scene in new[]{8,9} from profile in Enumerable.Range(0,4) where !probe||profile==1||profile==3 select (l,scene,profile)).ToList();
        Parallel.ForEach(jobs,new ParallelOptions{MaxDegreeOfParallelism=8},job=>{
            var (l,scene,profile)=job;
            var lines=new System.Text.StringBuilder();
            int start=Math.Min(l+5,Enum.GetValues<H>().Min(h=>HeroOccupations.MaxFaith(h,l)));
            foreach(var k in Cases(l,scene,profile))
            for(int i=0;i<n;i++){
                int seed=100000*l+1000*scene+19+i;
                var t=Make(l,scene,seed,(H)k.hero,start);
                var z=t.lab;
                if(t.Faith!=start||t.Hero.HP!=t.Hero.Max)throw new Exception("resources");
                if(k.start=="Worn"){
                    t.Hero.HP=(t.Hero.Max+1)/2;t.Armor.wear=t.Armor.MaxHP*3/4;
                }
                if(k.start=="Low")t.Hero.HP=(t.Hero.Max-1)/4;
                t.SetupTest(k.mode,k.tactic,seed,k.start=="Reverse");
                if(z!=null)z.variant=2;
                t.Simulate(z==null?"Peer":k.policy,seed,profile,3,0);
                int band=z?.band??0;
                if(band!=t.emergencyProc+t.praiseProc||t.praiseProc>t.praiseAttempt||t.praiseAttempt>t.praiseLoss||
                   t.reprisalHP>2*t.reprisals||4*t.reprisals>t.refugeAbsorbed||
                   (l<6||k.policy!="Refuge"||(k.mode&2)==0)&&t.reprisals!=0)throw new Exception("isolation");
                lines.AppendLine($"{l},{fixtures[scene]},{profile},{k.policy},{k.mode},{k.start},{k.tactic},{i},{(t.Won?1:0)},{(!t.Finished?1:0)},{t.Questions},{t.Hero.HP},{t.Faith},{band},{t.emergencyProc},{t.praiseProc},{t.praiseAttempt},{t.praiseLoss},{t.crossed},{t.refugeAbsorbed},{t.reprisals},{t.reprisalHP},{t.forced},{t.praiseDamage}");
            }
            lock(writer)writer.Write(lines);
        });
    }
}
}
