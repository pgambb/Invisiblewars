#if UNITY_EDITOR
using System;
using System.Linq;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        public static void CastOutQA()
        {
            void Check(bool ok,string message){if(!ok)throw new Exception("Cast Out "+message);}
            T Trial(int seed)
            {
                var group=Enumerable.Range(0,4).Select(i=>new T.Spec(BasicEnemy.Warrior,6,i==2?1:0)).ToArray();
                var t=new T(HeroOccupation.Minister,6,BoardChapter.Moses,group,3,seed,new T.Balance());
                t.Defense=false;t.First=t.NeedQuestion=true;t.Focus=t.Foes[1];t.Faith=16;
                foreach(var x in t.Foes){x.Guard=2;x.HP=x.Max=40;}
                return t;
            }
            int split=0,both=0;
            for(int seed=1;seed<=128;seed++)
            {
                var t=Trial(seed);
                var a=t.Focus;var b=t.Foes[2];
                Check(t.Options().Contains(S.CastOut)&&t.CastTargets().SequenceEqual(new[]{a,b}),"Egyptian adjacency");
                Check(t.CastChance(a,1)==90&&t.CastChance(a,4)==95&&t.CastChance(b,3)==80,"chance");
                a.Prepared=true;a.Evade=true;
                t.Resolve(S.CastOut,4,true);
                Check(t.Questions==1&&t.Spent==6&&t.CastWait==4&&!t.Foes.Any(x=>x.HP!=40),"cost/initial damage");
                if(a.Bound!=b.Bound)split++;
                if(!a.Bound||!b.Bound)continue;
                both++;
                Check(!a.Pending&&!a.Prepared&&a.Guard==0&&!a.Evade&&a.BanishTurns==3,"interruption");
                for(int i=0;i<3;i++)
                {
                    t.Defense=true;t.NeedQuestion=false;
                    foreach(var x in t.Foes)x.Done=true;
                    t.Resolve(S.Block,1,true);
                    Check(a.BanishTurns==2-i,"phase count");
                    if(i==0)
                    {
                        t.Focus=a;t.Defense=false;t.NeedQuestion=true;
                        t.Resolve(S.Attack,4,true);
                        Check(a.HP<40&&a.BanishTurns==2,"damage broke bind");
                    }
                }
                Check(a.Guard==2&&a.HP<40&&!a.Bound,"return");
            }
            Check(split>0&&both>0,"independent rolls");
            var m=Trial(10);
            m.Foes[2].Data.Rank=3;
            Check(!m.CanBind(m.Foes[2])&&m.CastTargets().Last()==m.Foes[0],"fallen immunity");
            m.Foes[0].PitRound=1;
            Check(m.CastTargets().Count()==1,"pit exclusion");
            m.Resolve(S.CastOut,1,false);
            Check(!m.Foes.Any(x=>x.Bound)&&m.CastWait==4&&m.Spent==6,"failed command");
            var live=Trial(91);
            live.Foes[0].HP=live.Foes[3].HP=0;
            foreach(var x in live.Living){x.Guard=1;x.BanishTurns=2;x.StoredGuard=2;x.Done=true;}
            live.Next();
            Check(live.Defense&&!live.NeedQuestion,"helpless group asked a defense question");
            live.Resolve(S.Block,1,true);
            live.Next();
            Check(!live.Pending.Any()&&live.Foes[1].BanishTurns==1,"bound AI planned an action");
            var thief=new TriviaBattle(false,8,18,0,HeroOccupation.Minister,2);
            thief.MakePickpocket();thief.PrepareTacticalTheft(live.Foes[1],18);
            thief.ResolveThiefRound(new BoardRun(12),false,0,()=>true);
            Check(!thief.HasStolenItem,"theft while bound");
            var board=new BoardRun(22);board.RaiseAltar();
            var book=new TriviaBattle(false,12,18,12,HeroOccupation.Minister,1);
            int die=0;
            book.RandomIndex=n=>n==6&&++die%2==0?5:0;
            book.StartSiege();book.StartTabletop(true,board,true);
            var group=Enumerable.Range(0,3).Select(i=>new T.Spec(BasicEnemy.Warrior,1){HostOverride=T.Host.Spirit}).ToArray();
            var siege=new T(HeroOccupation.Minister,6,BoardChapter.Genesis,group,2,10,new T.Balance());
            siege.Connect(book,board);
            foreach(var x in siege.Foes){x.BanishTurns=1;x.StoredGuard=1;}
            foreach(var frog in book.Frogs)frog.Banished=true;
            book.EnemyAction=true;
            book.SetProtection(true);
            int altar=board.AltarHp;
            siege.PrepareBook();
            Check(siege.Defense&&!siege.NeedQuestion,"bound altar group");
            siege.Resolve(S.Block,1,true);
            Check(board.AltarHp==altar&&siege.Questions==0&&!siege.Foes.Any(x=>x.Bound),"bound siege did damage");
            var boss=Trial(31);
            boss.Focus.Data.Rank=3;boss.Focus.Data.HostOverride=T.Host.Possessed;
            Check(boss.CastDuration(boss.Focus,4)==1&&boss.CastChance(boss.Focus,4)==35,"human boss");
            boss.Focus.Data.Rank=2;
            Check(boss.CastChance(boss.Focus,1)==45,"sub-boss");
            UnityEngine.Debug.Log($"Cast Out PASS both={both} split={split}");
        }
    }
}
#endif
