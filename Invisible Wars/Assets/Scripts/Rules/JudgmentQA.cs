#if UNITY_EDITOR
using System;
using System.Linq;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        public static void JudgmentQA()
        {
            void Check(bool ok,string label){if(!ok)throw new Exception("Chains of Judgment "+label);}
            T Create(int seed=7,int level=8,int rank=0)
            {
                var group=new[]{BasicEnemy.Warrior,BasicEnemy.Bowman,BasicEnemy.FalseProphet,BasicEnemy.FutureThug}
                    .Select((kind,i)=>new T.Spec(kind,6+i,i==0?rank:0,T.Role.Brute)).ToArray();
                var t=new T(HeroOccupation.BibleScholar,level,0,group,3,seed,new T.Balance(),guardian:new EliorState(level));
                t.Connect(null,new BoardRun(seed));
                t.First=true;t.Defense=false;t.NeedQuestion=true;
                foreach(var x in t.Foes)
                {
                    x.Max=x.HP=100;x.Guard=1;x.Soak=0;x.Evade=false;
                    x.Done=false;x.Plan=T.Move.Strike;x.Target=t.Hero;x.Damage=1;x.Cost=0;
                    x.Power=x.Card.TableMove=FearSpecial.None;x.NeedsCleanse=false;
                }
                return t;
            }
            T Cast(int mode=1,bool right=true,int rank=0)
            {
                var t=Create(rank:rank);
                if(mode==2){t.Foes[2].Data.Rank=t.Foes[3].Data.Rank=1;t.Judgment.chance[1]=-100;}
                t.Judgment.chance[0]=mode==0?-100:100;
                t.Judgment.minChance=0;t.Judgment.maxChance=100;t.Judgment.chance[3]=100;
                t.Judgment.minExtension=t.Judgment.maxExtension=100;
                int faith=t.Faith;
                t.SetQuestion(S.Chains);t.Resolve(S.Chains,3,right);
                Check(t.Questions==1&&t.Spent==7&&t.Faith==faith-7&&t.ChainWait==5,"one payment");
                Check(t.Foes.All(a=>a.HP==a.Max)&&t.CompanionRoll==null,"no initial damage or team-up");
                return t;
            }
            var data=Create().Judgment;
            Check(data.Chance(0,3,2)==95&&data.Chance(0,3,0)==90&&data.Chance(1,3,-1)==72&&data.Chance(2,3,-2)==44,"example");
            Check(data.Extension(4,10)==85&&data.Extension(1,-10)==5&&data.Chance(3,1,-8)==5,"clamps");
            var locked=Create(level:5);
            Check(!locked.Options().Contains(S.Chains),"level");
            locked=Create(level:6);Check(locked.Options().Contains(S.Chains),"unlock");
            locked.Faith=6;Check(!locked.Options().Contains(S.Chains),"cost");
            locked.Faith=7;locked.Guardian.Ordered=true;Check(!locked.Options().Contains(S.Chains),"busy");
            Check(Cast(0).Guardian.Maintaining==0&&Cast(right:false).Guardian.Maintaining==0,"resist and miss");
            var t=Cast(2);
            Check(t.Guardian.Maintaining==2&&t.Pending.Count()==2,"split");
            t=Cast();
            Check(t.Guardian.Maintaining==4&&t.Foes.All(a=>a.AngelicBinding==3)&&!t.Pending.Any(),"all four");
            Check(!t.Issue(GuardianOrder.Shelter)&&!T.CanGuard(t.Focus,t.Foes[1]),"no orders or cover");
            t.Next();Check(!t.NeedQuestion,"no defense question");
            t.Resolve(S.Block,1,true);
            Check(t.Questions==1&&t.Foes.All(a=>a.AngelicBinding==2&&a.Done&&a.HP==99),"one lost action and 1 damage each");
            t.Next();t.Defense=false;t.NeedQuestion=true;
            var victim=t.Foes[1];t.Focus=victim;t.SetQuestion(S.Attack);t.Resolve(S.Attack,4,true);
            Check(t.CompanionRoll==null&&victim.HP<victim.Max&&victim.AngelicBinding==2&&t.Questions==2,"Scholar attacks");
            victim.HP=1;t.Focus=victim;t.SetQuestion(S.Attack);t.Resolve(S.Attack,4,true);
            Check(!victim.Alive&&victim.AngelicBinding==0&&t.Guardian.Maintaining==3,"individual death");
            var held=t.Faith;int questions=t.Questions,wait=t.ChainWait;
            t.ReleaseChains();
            Check(t.Faith==held&&t.Questions==questions&&t.ChainWait==wait&&t.CompanionRoll==null&&t.Guardian.Maintaining==0,"free release");
            t.Focus=t.Living.First();t.SetQuestion(S.Attack);t.Resolve(S.Attack,3,true);
            Check(t.CompanionRoll!=null,"normal strike resumes");
            t=Cast(rank:3);var boss=t.Foes[0];t.Foes[1].AngelicBinding=2;
            Check(boss.AngelicBinding==1,"boss cap");
            t.Next();t.Resolve(S.Block,1,true);
            Check(!boss.Chained&&t.Foes[1].AngelicBinding==1&&t.Foes[2].AngelicBinding==2,"independent durations");
            t=Cast(2);
            var healer=t.Foes[2];healer.Plan=T.Move.Cleanse;healer.Target=t.Focus;healer.Fear=2;healer.Cost=1;healer.Order=7;
            t.Next();t.Resolve(S.Block,1,true);
            Check(t.Focus.HP==100&&t.Foes[1].HP==99&&!t.Focus.Chained&&t.Focus.Done&&t.Guardian.Maintaining==1&&t.Foes[1].AngelicBinding==2,"cleanse");
            t=Cast();t.Guardian.Hurt(999);t.SyncGuardian();Check(!t.Foes.Any(x=>x.Chained),"angel defeated");
            t=Cast();t.Guardian.Stunned=true;t.SyncGuardian();Check(!t.Foes.Any(x=>x.Chained),"angel stunned");
            t=Cast();t.Guardian.Ghost=true;t.SyncGuardian();Check(!t.Foes.Any(x=>x.Chained),"dismissed");
            t=Cast();t.Hero.HP=0;t.Next();t.Resolve(S.Block,1,true);
            Check(t.Finished&&t.Guardian.Maintaining==0&&!t.Foes.Any(x=>x.Chained),"encounter end");
            t=Cast();t.Focus.Done=true;t.Next();t.Resolve(S.Block,1,true);
            Check(t.Focus.AngelicBinding==3,"already spent action");
            Check(t.Focus.HP==100,"no tick on a spent turn");
            t=Cast(rank:1);
            t.Focus.AngelicBinding=1;t.Focus.Plan=T.Move.Empower;t.Focus.Target=t.Foes[1];
            t.Next();t.Resolve(S.Block,1,true);
            Check(t.Focus.Chained&&t.Focus.Done&&t.Focus.HP==99,"support turn does not expend snared attack");
            t=Cast(rank:1);
            var lt=t.Focus;lt.AngelicBinding=1;lt.WardTier=2;lt.Soak=20;
            int hp=t.Hero.HP,actions=t.Actions;
            t.Next();t.Resolve(S.Block,1,true);
            Check(lt.Done&&!lt.Chained&&!lt.Pending&&lt.HP==99&&lt.WardTier==2&&t.Hero.HP==hp&&t.Actions==actions,"lieutenant loses last turn before release");
            t=Cast();
            foreach(var u in t.Foes)u.HP=1;
            t.Next();t.Resolve(S.Block,1,true);
            Check(t.Won&&t.Guardian.Maintaining==0&&t.Questions==1,"final tick victory");
            t=Cast();t.ReleaseChains();t.Next();t.Resolve(S.Block,1,true);
            Check(t.Foes.All(a=>a.HP==100),"release avoids damage");
            // A pre-existing stun owns the next lost action. It must not
            // also take an action from the freshly applied restraint.
            t=Cast();t.Focus.Stun=1;
            t.First=false;t.Next();
            Check(t.Focus.Done&&t.Focus.StunPose&&t.Focus.AngelicBinding==3,"overlapping stun");
            t=Cast(2);
            var mender=t.Foes[2];
            mender.Data.Job=T.Role.Mender;mender.Wait=0;mender.Fear=3;
            t.First=false;t.Next();
            Check(mender.Plan==T.Move.Cleanse&&mender.Target.Chained,"support chose to cleanse");
            var saved=mender.Target;
            if(!t.Defense)t.Next();
            t.Resolve(S.Block,3,true);
            Check(!saved.Chained&&t.Guardian.Maintaining==1,"rescued exactly one");
            // Enemy decisions should be capable of selecting either target.
            int interrupts=0,other=0;
            for(int seed=1;seed<=48;seed++)
            {
                t=Create(seed);
                t.Foes[0].AngelicBinding=t.Foes[1].AngelicBinding=2;
                t.Focus.Data.Rank=2;t.Guardian.HP=2;t.SyncGuardian();
                t.First=false;t.Next();
                foreach(var attacker in t.Pending.Where(x=>x.Direct))
                    if(attacker.Target==t.Companion)interrupts++;else other++;
            }
            Check(interrupts>0&&other>0,"mixed legal targets");
            // The altar has a separate enemy scheduler and damage budget.
            var board=new BoardRun(82);board.RaiseAltar();
            var book=new TriviaBattle(false,12,20,18,HeroOccupation.BibleScholar,1);
            book.ConfigureHero(8,0,false,0);book.RandomIndex=new Random(82).Next;
            book.StartSiege();book.StartTabletop(true,board,true);
            t=new T(HeroOccupation.BibleScholar,8,BoardChapter.Genesis,
                Enumerable.Range(0,3).Select(i=>new T.Spec(BasicEnemy.Warrior,1)).ToArray(),
                2,82,new T.Balance(),faith:18,guardian:new EliorState(8));
            t.Connect(book,board);
            if(t.Defense){book.AdvanceTableAction(board);t.Next();}
            t.Judgment.minChance=t.Judgment.maxChance=100;
            t.Judgment.minExtension=t.Judgment.maxExtension=0;
            t.SetQuestion(S.Chains);t.Resolve(S.Chains,2,true);t.Next();
            if(!t.Defense){book.AdvanceTableAction(board);t.Next();}
            Check(t.Defense&&!t.NeedQuestion&&book.Frogs.All(f=>!f.Active),"altar restraints");
            var oldHp=t.Foes.Select(a=>a.HP).ToArray();int altar=board.AltarHp;t.Resolve(S.Block,1,true);
            Check(t.Foes.Select((a,i)=>a.HP==oldHp[i]-1&&book.Frogs[i].Hp==a.HP).All(ok=>ok),"siege restraint damage");
            Check(t.Questions==1&&t.Guardian.Maintaining==0&&board.AltarHp==altar&&book.Frogs.All(f=>f.Active||f.Hp==0),"altar skip and release");
            UnityEngine.Debug.Log("PASS Judgment overlapping stun, legal AI targets, planned cleanse and siege action accounting");
            UnityEngine.Debug.Log("PASS Chains of Judgment twelve outcomes, gating, thresholds, cleanup and action economy");
        }
    }
}
#endif
