#if UNITY_EDITOR
using System;
using System.Linq;
using H=InvisibleWars.HeroOccupation;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        enum JacobPlan { Cleave, Adjacent, Rebuke, CastOut, Trap, Field, Fault }

        public static void DefenseFaithQA()
        {
            void Check(bool ok,string message)
            {
                if(!ok)throw new Exception("Defense Faith: "+message);
            }
            T Fight(H hero=H.FutureWarrior)
            {
                var group=Enumerable.Range(0,4).Select(_=>new T.Spec(BasicEnemy.Warrior,1)).ToArray();
                var t=new T(hero,6,BoardChapter.Jacob,group,3,177,new T.Balance(),faith:3);
                t.Defense=t.NeedQuestion=true;
                foreach(var x in t.Foes)
                {
                    x.Done=false;x.Target=t.Hero;x.Plan=T.Move.Strike;
                    x.Strike=1;x.Damage=1;x.Cost=0;x.Power=FearSpecial.None;
                }
                t.Connect(null,new BoardRun(177,BoardChapter.Jacob){SimulationLevel=6});
                return t;
            }
            foreach(H hero in Enum.GetValues(typeof(H)))
            foreach(int tier in new[]{1,2,3,4})
            {
                var t=Fight(hero);
                t.SetQuestion(S.Block);
                t.Resolve(S.Block,tier,true);
                Check(t.Actions==4&&t.Questions==1&&t.Faith==4&&t.Book.Faith==4&&
                    t.Recovered==1&&t.DefenseFaithEarned==1,hero+" shared defense tier "+tier);
                t.NeedQuestion=false;
                t.Resolve(S.Block,1,true);
                Check(t.Faith==4&&t.Questions==1&&t.DefenseFaithEarned==0,"automatic follow-up");
            }
            var full=Fight();
            full.Faith=full.MaxFaith;
            full.SetQuestion(S.Block);
            full.Resolve(S.Block,3,true);
            Check(full.Faith==full.MaxFaith&&full.Recovered==0,"cap");
            foreach(bool correct in new[]{false,true})
            {
                var m=Fight(H.Minister);
                m.Faith=m.MaxFaith;
                m.SetQuestion(S.Light);
                m.Resolve(S.Light,2,correct);
                Check(m.Spent==1&&m.Faith==m.MaxFaith-(correct?0:1)&&m.Recovered==(correct?1:0),"paid shield");
            }
            var field=Fight(H.Archaeologist);
            field.Faith=field.MaxFaith;
            field.PrepareBook();
            Check(field.DeployField(),"deploy field");
            field.ReadBook();
            field.Resolve(S.Block,4,true);
            Check(field.HasField&&field.Faith==field.MaxFaith&&field.Recovered==0,"reserved capacity");
            var curse=Fight();
            curse.Hero.Curse=1;
            curse.Resolve(S.Block,4,true);
            Check(curse.Faith==3&&curse.Recovered==0,"curse");
            var ward=Fight(H.Minister);
            ward.Book.josephWard=true;
            ward.Resolve(S.Block,1,true);
            Check(!ward.Book.JosephWard&&ward.Faith==3&&ward.Recovered==0,"coat consumed on this answer");
            var disabled=Fight();
            disabled.Book.EarnCombatFaith=false;
            disabled.Resolve(S.Block,4,true);
            Check(disabled.Faith==3&&disabled.Recovered==0,"board-only recovery");
            var attack=Fight();
            attack.Defense=false;
            attack.Resolve(S.Attack,4,true);
            Check(attack.Recovered==3&&attack.DefenseFaithEarned==0,"offense unchanged");
            var gap=Fight();
            gap.Defense=false;gap.Focus=gap.Foes[0];
            Check(gap.Forecast(S.Cleave,3).Contains("2 targets"),"Cleave pair");
            gap.Foes[1].HP=0;
            Check(gap.Forecast(S.Cleave,3).Contains("1 target"),"Cleave gap");

            foreach(bool bound in new[]{false,true})
            foreach(bool correct in new[]{false,true})
            {
                var board=new BoardRun(22);
                board.RaiseAltar();
                var book=new TriviaBattle(false,12,17,5,H.Minister,1);
                book.ConfigureHero(6,0,false,0);
                book.RandomIndex=new Random(217).Next;
                book.StartSiege();
                book.StartTabletop(true,board,true);
                var group=Enumerable.Range(0,3).Select(_=>new T.Spec(BasicEnemy.Warrior,1)).ToArray();
                var t=new T(H.Minister,6,BoardChapter.Genesis,group,2,10,new T.Balance(),faith:5);
                book.EnemyAction=true;
                book.Turn=BattleTurn.AttackQuestion;
                book.actionsLeft=1; // The next round also has its independent altar blessing.
                if(bound)
                {
                    foreach(var x in t.Foes)x.BanishTurns=1;
                    foreach(var f in book.Frogs)f.Banished=true;
                }
                book.SetProtection(true);
                t.Connect(book,board);
                if(!bound)t.SetQuestion(S.Light);
                t.Resolve(bound?S.Block:S.Light,2,correct);
                int earned=!bound&&correct?1:0;
                Check(t.Questions==(bound?0:1)&&t.Recovered==earned&&t.Faith==5+1-(bound?0:1)+earned&&
                    t.Faith==book.Faith,"siege blessing, bound="+bound+" correct="+correct+" Faith="+t.Faith);
            }

            var storage=new GearStorage{armorWear=16};
            storage.Put(0,new GearPiece{rank=2,wear=16});
            storage.Put(3,new GearPiece{weapon=true,rank=3});
            var gear=new HeroGear(1,2,6,default,storage);
            Check(gear.SpareArmorSlot()==-1,"no usable spare");
            storage.Put(7,new GearPiece{rank=2});
            gear=gear.WithStorage(storage);
            Check(gear.SpareArmorSlot()==7&&gear.Worn(false).HP==0,"spare reminder is read-only");
            var equipped=gear.Move(7,HeroGear.ArmorSlot);
            Check(equipped.Worn(false).HP==16&&equipped.Storage.At(7).Value.HP==0&&gear.Worn(false).HP==0,"manual armor swap");
            UnityEngine.Debug.Log("DefenseFaith PASS");
        }

        sealed class JacobTotals
        {
            public int Wins,HP,Faith,Armor,Pressure,Questions,Defense,Correct,Refund,Spend;
            public int Fields,Pits,Traps,SetupHP,SetupHits,SetupDeaths,Releases,Shields,Casts,Cleaves,Gaps;
        }

        static S JacobChoice(T t,JacobPlan plan,JacobTotals totals)
        {
            if(!t.NeedQuestion)return S.Block;
            bool Ready(S s)=>t.Options().Contains(s)&&t.Faith>=t.Cost(s)&&!t.Locked(s);
            if((plan is JacobPlan.Field or JacobPlan.Fault) && !t.HasField && t.DeployField())
            {
                t.ReadBook();
                totals.Fields++;
                totals.Spend+=HeroOccupations.FieldcraftCost;
            }
            if(t.Defense)
            {
                if(t.Class==H.Minister&&t.Pending.Any(x=>x.Direct)&&Ready(S.Light))
                {
                    totals.Shields++;
                    return S.Light;
                }
                return S.Block;
            }
            var live=t.Living.Where(x=>!x.InPit).OrderBy(x=>x.HP).ToArray();
            t.Focus=t.OffensiveTarget(live.First());
            if(live.Length<2)return S.Attack;
            if(t.Class==H.FutureWarrior&&Ready(S.Cleave))
            {
                if(plan==JacobPlan.Adjacent)
                {
                    var pair=live.FirstOrDefault(x=>t.CanSelectEnemy(x)&&t.Targets(T.Aim.Adjacent,x).Count()==2);
                    if(pair==null)return S.Attack;
                    t.Focus=pair;
                }
                totals.Cleaves++;
                if(t.Affected(S.Cleave).Count()==1)totals.Gaps++;
                return S.Cleave;
            }
            if(t.Class==H.Minister)
            {
                if(plan==JacobPlan.CastOut&&Ready(S.CastOut)&&t.CastTargets().Count()==2)
                {
                    totals.Casts++;
                    return S.CastOut;
                }
                if(Ready(S.Darkness))return S.Darkness;
            }
            if(t.Class==H.Archaeologist)
            {
                if(Ready(S.Trap)){totals.Traps++;return S.Trap;}
                if(plan==JacobPlan.Fault&&Ready(S.FaultLine))
                {
                    var threat=t.Pending.Where(x=>x.Direct&&t.CanSelectEnemy(x)).OrderByDescending(x=>x.Damage).FirstOrDefault();
                    if(threat!=null){t.Focus=threat;totals.Pits++;return S.FaultLine;}
                }
            }
            return S.Attack;
        }

        const int JacobSeeds=512;
        static int JacobSequence(JacobPlan plan,int armor,int seed,bool reward,JacobTotals[] rounds)
        {
            var hero=plan switch {
                JacobPlan.Cleave or JacobPlan.Adjacent=>H.FutureWarrior,
                JacobPlan.Rebuke or JacobPlan.CastOut=>H.Minister,
                _=>H.Archaeologist};
            var group=new[]{new T.Spec(BasicEnemy.ArmedInfiltrator,4),new T.Spec(BasicEnemy.FalseMessenger,3),
                new T.Spec(BasicEnemy.ShepherdAmbusher,3),new T.Spec(BasicEnemy.FalseMessenger,3)};
            var balance=new T.Balance();
            int health=25,faith=15;
            for(int fight=0;fight<rounds.Length;fight++)
            {
                int key=seed+fight*JacobSeeds;
                // Restart the answer stream per contact so a longer fight cannot shift the next one.
                var answers=new Random(key+30000);
                var stats=rounds[fight];
                var t=new T(hero,6,BoardChapter.Jacob,group,3,key,balance,health,faith,3,1,2)
                    {Learned=AdvancedSkills.For(hero).First};
                t.Armor.wear=t.Armor.MaxHP-armor;
                t.Foes[0].HP=t.Foes[0].Max=(18*balance.hp[3]+50)/100;
                t.Connect(null,new BoardRun(key,BoardChapter.Jacob){SimulationLevel=6});
                t.Book.EarnCombatFaith=reward; // Only the new defense reward checks this flag in these tactics.
                for(int phase=0;phase<256&&!t.Finished;phase++)
                {
                    t.PrepareBook();
                    var action=JacobChoice(t,plan,stats);
                    if(t.NeedQuestion)t.SetQuestion(action);
                    var (tier,correct)=JacobAnswer(t,answers);
                    if(t.Defense&&t.NeedQuestion){stats.Defense++;if(correct)stats.Correct++;}
                    int before=t.Hero.HP;
                    bool waiting=t.Defense&&t.LogArmed;
                    t.Resolve(action,tier,correct);
                    stats.Refund+=t.DefenseFaithEarned;
                    if(waiting)
                    {
                        stats.SetupHP+=Math.Max(0,before-t.Hero.HP);
                        if(before>t.Hero.HP)stats.SetupHits++;
                        if(!t.Hero.Alive)stats.SetupDeaths++;
                    }
                    if(t.FollowTarget!=null)t.ResolveFollow(false);
                    t.Next();
                    if(t.LogPresentation){stats.Releases++;t.LogPresentation=false;}
                }
                if(!t.Finished)throw new Exception($"Stalled Jacob {plan} seed {key}");
                stats.Pressure+=t.PressuredAttacks;
                stats.Spend+=t.Spent;
                stats.Questions+=t.Questions;
                if(!t.Won)return fight;
                stats.Wins++;
                stats.HP+=health=t.Hero.HP;
                stats.Faith+=faith=t.Faith;
                stats.Armor+=armor=t.Armor.HP;
            }
            return rounds.Length;
        }

        public static void JacobDefenseQA()
        {
            DefenseFaithQA();
            CastOutQA();
            ArchaeologistRulesQA();
            DarknessCombatQA();
            UnityEngine.Debug.Log("JacobColumns plan armor gain fight survivors hp faith armorLeft pressured questions defenses correctDefense defenseFaith spent fields pits traps setupHpLost setupHits setupDeaths releases shields casts cleaves singleTarget improved worse");
            foreach(JacobPlan plan in Enum.GetValues(typeof(JacobPlan)))
            foreach(int armor in new[]{0,16})
            {
                var rows=Enumerable.Range(0,2).Select(_=>Enumerable.Range(0,4).Select(i=>new JacobTotals()).ToArray()).ToArray();
                int improved=0,worse=0;
                for(int seed=1;seed<=JacobSeeds;seed++)
                {
                    int old=JacobSequence(plan,armor,seed,false,rows[0]);
                    int next=JacobSequence(plan,armor,seed,true,rows[1]);
                    if(old<4&&next==4)improved++;
                    if(old==4&&next<4)worse++;
                }
                if(rows[1][3].Wins-rows[0][3].Wins!=improved-worse)throw new Exception("Unpaired results");
                for(int gain=0;gain<=1;gain++)
                for(int fight=0;fight<4;fight++)
                {
                    var r=rows[gain][fight];
                    UnityEngine.Debug.Log($"JacobDefense {plan} {armor} {gain} {fight+1} {r.Wins} {r.HP} {r.Faith} {r.Armor} {r.Pressure} {r.Questions} {r.Defense} {r.Correct} {r.Refund} {r.Spend} {r.Fields} {r.Pits} {r.Traps} {r.SetupHP} {r.SetupHits} {r.SetupDeaths} {r.Releases} {r.Shields} {r.Casts} {r.Cleaves} {r.Gaps} {improved} {worse}");
                }
            }
            UnityEngine.Debug.Log("JacobDefense PASS");
        }
    }
}
#endif
