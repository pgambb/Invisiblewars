    internal int blocked,armorSaved,spiritual;
    internal int feature,forced,choice,attacks,energy,refugePool,refugeAbsorbed,reprisals,reprisalHP;
    internal int crossed,emergencyProc,praiseLoss,praiseAttempt,praiseProc,praiseDamage,emergencyDamage;
    internal bool lowEntry,emergencyAttempt,protectionFirst;
    internal Random praiseRoll;
    bool HasPraise=>(feature&1)!=0;
    bool HasReprisal=>Level>=6&&(feature&2)!=0;
    internal void SetupTest(int mode,int tactic,int seed,bool reverse=false){
        feature=mode;choice=tactic;lowEntry=4*Hero.HP<Hero.Max;protectionFirst=reverse;
        praiseRoll=new Random(seed+49000);
    }
    void LowLife(Unit source,int dealt){
        var z=lab;
        if(z==null||Level<4||dealt<=0||!Hero.Alive||crossed!=0||4*Hero.HP>=Hero.Max)return;
        if(!lowEntry&&4*(Hero.HP+dealt)<Hero.Max)return;
        crossed=1;
        if(Round<z.nextBand)return;
        emergencyAttempt=true;
        if(z.stone.Next(100)>=Math.Min(95,60+3*Level))return;
        emergencyProc=1;z.band++;z.nextBand=Round+4;
        emergencyDamage=Pulse(Math.Min(5,2+Level/4),source,Level>=14?2:0);
        z.barrier=Level>=14?4:2;
    }
    void Praise(){
        var z=lab;
        if(!HasPraise||Level<4||praiseLoss!=0||!Hero.Alive||!Living.Any())return;
        praiseLoss=1;
        if(emergencyAttempt||Round<z.nextBand)return;
        praiseAttempt=1;
        if(praiseRoll.Next(100)>=25)return;
        praiseProc=1;z.band++;z.nextBand=Round+4;
        // No enemy caused a wrong answer. Use the group amount without a primary bonus.
        praiseDamage=Pulse(Math.Min(5,2+Level/4)/2);
        z.barrier=Level>=14?4:2;
    }
    int TestShield(int loss){
        if(lab==null||loss<=0)return loss;
        int take=Math.Min(loss,lab.shield);
        int refuge=protectionFirst?Math.Max(0,take-(lab.shield-refugePool)):Math.Min(take,refugePool);
        refugePool-=refuge;refugeAbsorbed+=refuge;
        if(HasReprisal)energy=Math.Min(4,energy+refuge);
        lab.shield-=take;
        int extra=Math.Min(loss-take,lab.barrier);lab.barrier-=extra;
        lab.saved+=take+extra;return loss-take-extra;
    }
    void Reprisal(Unit primary,int actual){
        if(!HasReprisal||energy!=4||!Performing||lab.song!='S'||actual<=0||!primary.Alive)return;
        int bonus=Hit(Hero,primary,2,"Reprisal",false);
        if(bonus==0)return;
        energy=0;reprisals++;reprisalHP+=bonus;
    }
    bool ChooseAnswer(bool actual,bool def){
        var z=lab;
        if(choice==0||z.notes!=5||z.grace||praiseLoss!=0||Round<z.nextBand||forced!=0)return actual;
        // Negative tactic is a matched correct answer on the identical decision.
        int tactic=Math.Abs(choice);
        if(tactic==1&&def||tactic==2&&!def||tactic==3&&(def||Living.Count()<3)||
            tactic==4&&(!def||Pending.Any(x=>x.Direct)))return actual;
        if(tactic>=5){
            if(!def||z.song!='S'||!Performing)return actual;
            if(tactic==5&&Living.Any(x=>x.HP>Math.Min(5,2+Level/4)/2||x.WardTier>0))return actual;
            if(tactic==6&&(!Pending.Any(x=>x.Direct)||Pending.Sum(x=>x.Direct?x.Damage:0)>z.shield||Living.Count()!=1))return actual;
        }
        forced=1;
        return choice<0;
    }
    internal void CheckFour(){
        void Check(bool ok){if(!ok)throw new Exception("Pass 4 invariant");}
        var z=lab;SetupTest(3,0,3);var a=Foes[0];
        foreach(var u in Foes){u.HP=u.Max=40;u.ProtectedBy=null;u.WardTier=0;}
        Hero.Max=40;Hero.HP=10;LowLife(a,1);Check(crossed==0);
        Hero.HP=9;z.stone=new Random(1);LowLife(a,1);Check(crossed==1&&emergencyProc==1&&a.HP==33&&Foes[1].HP==35);
        Hero.HP=11;Hero.HP=8;Round+=4;LowLife(a,3);Check(z.band==1);
        crossed=0;emergencyAttempt=false;Hero.HP=5;SetupTest(3,0,3);
        LowLife(a,0);Check(crossed==0);Hero.HP=4;LowLife(a,1);Check(crossed==1);
        crossed=0;Hero.HP=0;LowLife(a,4);Check(crossed==0);Hero.HP=2;
        z.barrier=4;z.shield=4;refugePool=3;Check(TestShield(8)==0&&energy==3&&refugeAbsorbed==3);
        z.shield=4;refugePool=3;TestShield(4);Check(energy==4);z.song='S';z.remain=1;
        Reprisal(a,0);Check(energy==4);Reprisal(a,1);Check(energy==0&&reprisalHP==2);
        z.notes=5;z.grace=true;Notes(false,3);Check(z.notes==5&&!z.grace);
        Round+=4;emergencyAttempt=false;praiseRoll=new Random(1);int old=Faith;
        Notes(false,3);Praise();Check(z.notes==4&&praiseProc==1&&praiseDamage==2*Foes.Count&&z.remain==1&&Faith==old&&z.barrier==4);
        Round+=4;Praise();Check(z.nextBand==Round);
        praiseLoss=praiseAttempt=0;emergencyAttempt=true;Praise();Check(praiseAttempt==0&&praiseLoss==1);
        praiseLoss=0;emergencyAttempt=false;z.nextBand=Round+1;Praise();Check(praiseAttempt==0&&praiseLoss==1);
        z.nextBand=0;crossed=0;z.stone=new Random(0);
        for(int i=0;i<100;i++){
            var test=new Random(i);if(test.Next(100)>=95){z.stone=new Random(i);break;}
        }
        int n=z.band;LowLife(a,1);Check(crossed==1&&z.band==n);
        z.stone=new Random(1);LowLife(a,1);Check(z.band==n);
    }