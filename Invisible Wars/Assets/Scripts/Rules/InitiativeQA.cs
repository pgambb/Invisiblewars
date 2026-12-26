#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using H=InvisibleWars.HeroOccupation;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        public static void InitiativeQA()
        {
            void Check(bool ok,string message)
            {
                if(!ok)throw new Exception("Initiative: "+message);
            }

            var dice=new Queue<int>(new[]{3,3,2,6, 1,3,4,5, 1,6, 1,6});
            var order=new InitiativeOrder();
            for(int round=1;round<=16;round++)
            {
                order.BeginRound(round,dice.Dequeue);
                Check(order.NextRoll==5+4*((round-1)/4),"roll schedule");
                Check(order.HeroFirst==(round>=5&&round<=12),"priority, ties or bank");
                if(round==1)order.BankParry(4);
                if(round==2){order.BankParry(3);order.BankParry(1);}
                if(round<5)Check(order.Parry==2,"lower counter erased bonus");
                if(round==5)Check(order.HeroRoll==6&&order.EnemyRoll==5&&order.Parry==0,"modified tie or payment");
                if(round==6)order.BankLog();
                if(round==9)Check(order.LogWon&&!order.LogBanked,"log did not override losing roll");
            }
            Check(dice.Count==0,"wrong number of d6 rolls");

            T Fight(int seed,int count=1)
            {
                var group=Enumerable.Range(0,count).Select(_=>new T.Spec(BasicEnemy.Warrior,1,0,T.Role.Brute)).ToArray();
                return new T(H.FutureWarrior,7,BoardChapter.Jacob,group,6,seed,new T.Balance());
            }
            int heroTwice=0,enemyTwice=0,parries=0,automatic=0;
            for(int seed=1;seed<=64;seed++)
            {
                var t=Fight(seed,1+seed%4);
                t.Hero.HP=t.Hero.Max=1000;
                var selected=t.Focus=t.Foes.Last();
                bool firstDefense=t.Defense;
                for(int phase=0;phase<34;phase++)
                {
                    int round=1+phase/2;
                    Check(t.Round==round&&t.First==(phase%2==0),"phase drift");
                    if(t.First)
                    {
                        if(round%4==1)firstDefense=t.Defense;
                        Check(t.Defense==firstDefense,"priority changed mid-block");
                        Check(t.Pending.Count(x=>x.Direct)==t.Foes.Count,"attacker count");
                    }
                    else Check(t.Defense!=firstDefense,"side acted twice in round");
                    bool defense=t.Defense;
                    int questions=t.Questions;
                    t.Resolve(defense?S.Block:S.Attack,1,false);
                    t.ResolveFollow(false);
                    Check(t.Questions==questions+1&&t.Round==round&&t.Focus==selected,"shared answer, follow-up or focus");
                    t.Next();
                    if(t.Defense==defense)
                    {
                        Check(t.First&&round%4==0,"consecutive phases outside boundary");
                        if(defense)enemyTwice++;else heroTwice++;
                    }
                }
                t=Fight(seed);
                if(!t.Defense)t.Next();
                if(t.Options().Contains(S.Parry))
                {
                    t.Resolve(S.Parry,4,true);
                    if(t.Initiative.Parry==2)
                    {
                        parries++;
                        while(t.Round<5){Check(t.Initiative.Parry==2,"parry disappeared early");t.Next();}
                        Check(t.Initiative.Parry==0&&t.Initiative.HeroRoll>=3,"parry not spent");
                    }
                }
                t=Fight(seed);
                t.Focus.Stun=3;
                while(t.Round<5)
                {
                    if(t.Round>1&&t.Defense)
                    {
                        Check(!t.NeedQuestion,"stunned phase asked a question");
                        int before=t.Questions;
                        t.Resolve(S.Block,1,true);
                        Check(t.Questions==before,"automatic defense counted");
                        automatic++;
                    }
                    if(!t.Defense)t.AfterSupply();else t.Next();
                }
                Check(t.Initiative.NextRoll==9&&t.First&&t.Defense!=t.Initiative.HeroFirst,"supply forced order");
            }
            Check(heroTwice>0&&enemyTwice>0&&parries>0&&automatic==192,"missing cases");

            var board=new BoardRun(22);
            board.RaiseAltar();
            var book=new TriviaBattle(false,12,17,1,H.Minister,1);
            var rolls=new Queue<int>(new[]{0,5,5,0});
            book.RandomIndex=n=>n==6?rolls.Dequeue():0;
            book.StartSiege();
            book.StartTabletop(true,board,true);
            var siege=Fight(3,3);
            siege.Connect(book,board);
            for(int round=1;round<=4;round++)
            {
                Check(siege.First&&siege.Defense&&siege.Round==round,"siege first");
                book.AdvanceTableAction(board);
                siege.Next();
                Check(!siege.First&&!siege.Defense&&siege.Round==round,"siege second");
                siege.AfterSupply();
            }
            Check(siege.Round==5&&siege.First&&!siege.Defense&&rolls.Count==0,"siege priority change");
            // An armed log must also release on the book-driven siege path.
            int releases=0,stuns=0;
            for(int seed=1;seed<=32;seed++)
            {
                board=new BoardRun(seed);
                board.RaiseAltar();
                book=new TriviaBattle(false,12,20,10,H.Archaeologist,1);
                book.ConfigureHero(8,0,false,0);
                book.RandomIndex=new Random(seed).Next;
                book.StartSiege();
                book.StartTabletop(true,board,true);
                var group=Enumerable.Range(0,3).Select(_=>new T.Spec(BasicEnemy.Warrior,1)).ToArray();
                siege=new T(H.Archaeologist,8,BoardChapter.Genesis,group,2,seed,new T.Balance(),faith:10);
                siege.Connect(book,board);
                if(siege.Defense){book.AdvanceTableAction(board);siege.Next();}
                siege.Resolve(S.Trap,1,true);
                siege.Next();
                if(siege.Defense){book.AdvanceTableAction(board);siege.Next();}
                Check(siege.LogPresentation&&siege.Questions==1&&!siege.LogArmed,"siege log release");
                if(siege.LogFace==1)continue;
                releases++;
                Check(book.Frogs.All(x=>x.Hp==1),"siege log health sync");
                stuns+=book.Frogs.Count(x=>!x.Active);
                siege.AfterSupply();
                if(!siege.Defense)siege.AfterSupply();
                Check(siege.NeedQuestion==book.Frogs.Any(x=>x.Active),"siege skip");
                siege.Resolve(S.Block,4,true);
                Check(book.Frogs.All(x=>x.Active),"siege stuns expired");
            }
            Check(releases>0&&stuns>0,"siege log coverage");
            UnityEngine.Debug.Log($"Initiative PASS consecutive hero={heroTwice} enemy={enemyTwice} automatic={automatic} parries={parries}, 1-4 attackers, ties, supplies and siege");
            SwingingLogQA();
            SowerBalanceQA();
        }
    }
}
#endif
