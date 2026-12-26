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

            var storage=new GearStorage{armorWear=GearPiece.Durability(2)};
            storage.Put(0,new GearPiece{rank=2,wear=GearPiece.Durability(2)});
            storage.Put(3,new GearPiece{weapon=true,rank=3});
            var gear=new HeroGear(1,2,6,default,storage);
            Check(gear.SpareArmorSlot()==-1,"no usable spare");
            storage.Put(7,new GearPiece{rank=2});
            gear=gear.WithStorage(storage);
            Check(gear.SpareArmorSlot()==7&&gear.Worn(false).HP==0,"spare reminder is read-only");
            var equipped=gear.Move(7,HeroGear.ArmorSlot);
            Check(equipped.Worn(false).HP==GearPiece.Durability(2)&&equipped.Storage.At(7).Value.HP==0&&gear.Worn(false).HP==0,"manual armor swap");
            UnityEngine.Debug.Log("DefenseFaith PASS");
        }

        static T SowerTrial(int seed)
        {
            const H hero=H.FutureWarrior;
            const BoardChapter chapter=BoardChapter.Jacob;
            var run=new BoardRun(seed,chapter){SimulationLevel=8};
            var boss=new TriviaBattle(true,41,46,17,hero,8,FearSpecial.VenomThorns,FearSpecial.DreadBlade,
                FearSpecial.DarkGuard,FearSpecial.Urgency,FearSpecial.CounterfeitReward,FearSpecial.PlayerStunFaith,FearSpecial.PlayerStunItems);
            boss.ConfigureFearRank(FearRank.ChapterBoss,charges:true);
            boss.AssignFearMoves(BasicEnemy.Warrior,chapter,seed);
            boss.ConfigureHero(8,0,false,0);
            boss.Inventory=new TreasureInventory();
            boss.RandomIndex=new Random(seed+8123).Next;
            boss.WeaponUpgrade=2;
            boss.StartTabletop(true,run,true);
            var t=new T(hero,8,chapter,T.BossFormation(8,8,seed),2,seed,new T.Balance(),46,17,52,2,2,campaignBoss:boss);
            t.Foes[0].HP=t.Foes[0].Max=33;
            t.Connect(boss,run);
            return t;
        }

        static void CheckSowerActions()
        {
            void Check(bool value,string message)
            {
                if(!value)throw new Exception("Sower: "+message);
            }
            var t=SowerTrial(1);
            var caster=t.Foes[1];
            var chosen=t.Foes[2];
            t.Defense=false;t.First=true;
            t.SelectFocus(chosen);
            foreach(var x in t.Foes)x.Done=true;
            caster.Done=false;caster.Plan=T.Move.Strike;caster.Target=t.Hero;
            t.Next();
            Check(t.Defense&&t.Focus==chosen,"incoming attack changed focus");
            t.SelectFocus(caster);
            Check(t.Options().Contains(S.Counter),"manually targeting an incoming strike");
            t.SelectFocus(chosen);
            t.First=true;t.Next();
            Check(!t.Defense&&t.Focus==chosen,"return to offense");
            Check(t.ApplyRoar(caster)&&t.Focus==caster,"taunt lock");
            t.SelectFocus(chosen);
            Check(t.Focus==caster,"manual taunt escape");
            t.Resolve(S.Attack,2,false);t.Resolve(S.Attack,2,false);
            Check(t.Taunter==null&&t.Focus==chosen,"restore after two actions");
            chosen.HP=0;t.First=true;t.Next();
            Check(t.Focus.Alive&&t.Focus!=chosen,"dead target fallback");
            Check(t.Preview(caster,S.Attack,3)==3,"Hard armored strike");
            caster.Guard=4;
            Check(t.Preview(caster,S.Attack,2)==0,"Medium bypassed two Guard points");
            caster.Guard=2;
            Check(t.Preview(caster,S.Cleave,4)==3,"extra bonus on critical hit");
            foreach(var skill in new[]{S.Attack,S.Cleave,S.Truth,S.Power})
            foreach(bool right in new[]{true,false})
            {
                t=SowerTrial(1);
                t.Defense=false;t.NeedQuestion=true;
                var foe=t.Focus=t.Foes[1];
                foreach(var x in t.Foes){x.Done=true;x.Plan=T.Move.Hold;x.WardTier=0;x.ProtectedBy=null;}
                Check(foe.Guard==3&&foe.Soak==1,"armored lieutenant fixture");
                int tier=skill==S.Truth?1:2;
                int expected=skill switch {S.Truth=>4,S.Power=>7,_=>2};
                Check(t.Preview(foe,skill,tier)==expected&&!t.Forecast(skill,tier).StartsWith("Miss"),"preview "+skill);
                Check(t.Preview(foe,S.Attack,1)==0,"Easy basic hit bypassed Guard");
                if(skill==S.Power){foe.ProtectedBy=t.Foes[2];foe.WardTier=3;}
                if(skill==S.Truth||skill==S.Power)foe.Evade=true;
                int cost=t.Cost(skill);
                t.SetQuestion(skill);t.Resolve(skill,tier,right);
                int loss=foe.Max-foe.HP;
                Check(t.Spent==cost&&(right?loss>=expected&&loss<=expected+2:loss==0),"damage or payment "+skill+" "+loss);
                Check(t.Foes[0].HP==t.Foes[0].Max,"stray hit");
                Check((t.Foes[2].HP<t.Foes[2].Max)==(right&&skill==S.Cleave),"adjacent target "+skill);
            }
            UnityEngine.Debug.Log("Sower PASS focus, taunt, defense, attack costs, Guard, Cleave, Truth and protected targets");
        }

        public static void SowerBalanceQA()
        {
            CheckSowerActions();
            DefenseFaithQA();
            SpearQA();
            ProvokingRoarQA();
            // Same two random streams per seed. These are synthetic answer rates, not a replay.
            foreach(int tier in new[]{2,3})
            foreach(string plan in new[]{"Attack","Cleave","Truth","Power","Mixed","Mender","Mixed-fast","Mixed-steady","Mixed-late"})
            {
                int wins=0,left=0,rounds=0,casts=0,hastePlans=0;
                int doubleHero=0,doubleEnemy=0,strikes=0,damaging=0,peak=0,wearCorrect=0,wearWrong=0,spent=0;
                int firstDown=0,firstQuestions=0,firstAttacks=0,winQuestions=0,winAttacks=0;
                for(int seed=1;seed<=256;seed++)
                {
                    var t=SowerTrial(seed);
                    int attacks=0,between=0;
                    bool? previousDefense=null;
                    bool first=true;
                    var answers=new Random(seed+30000);
                    if(seed==1&&plan=="Attack"&&tier==2)
                        UnityEngine.Debug.Log("Sower formation "+string.Join(", ",t.Foes.Select(x=>$"{x.Name} HP{x.HP} Guard{x.Guard} Soak{x.Soak}")));
                    for(int step=0;step<256&&!t.Finished;step++)
                    {
                        t.PrepareBook();
                        if(t.First&&t.HasteCaster!=null)hastePlans++;
                        var action=S.Block;
                        if(!t.Defense)
                        {
                            t.Focus=t.OffensiveTarget(t.Living.Last());
                            bool Ready(S s)=>t.Options().Contains(s)&&!t.Locked(s)&&t.Faith>=t.Cost(s);
                            action=(plan.StartsWith("Mixed-")?"Mixed":plan) switch {
                                "Mender" when t.Focus==t.Foes[2]&&Ready(S.Power)=>S.Power,
                                "Mender" when t.Focus==t.Foes[2]&&Ready(S.Truth)=>S.Truth,
                                "Mender" or "Cleave" or "Mixed" when t.Affected(S.Cleave).Count()==2 && Ready(S.Cleave)=>S.Cleave,
                                "Power" or "Mixed" when Ready(S.Power)=>S.Power,
                                "Mender" or "Truth" or "Mixed" when Ready(S.Truth)=>S.Truth,
                                _=>S.Attack
                            };
                            if(action!=S.Attack)casts++;
                        }
                        if(t.NeedQuestion)t.SetQuestion(action);
                        bool defense=t.Defense;
                        bool right=t.NeedQuestion&&answers.Next(100)<(defense?60:tier==2?85:55);
                        if(!defense&&t.NeedQuestion)attacks++;
                        if(previousDefense==defense){if(defense)doubleEnemy++;else doubleHero++;}
                        previousDefense=defense;
                        if(t.NeedQuestion&&plan.StartsWith("Mixed-"))
                        {
                            // Identical answer streams to Mixed. Vary only fraction of the clock used.
                            double remaining=plan=="Mixed-fast"?.7:plan=="Mixed-steady"?.45:.1;
                            t.Initiative.RecordAnswer(right,false,remaining,1);
                        }
                        int armor=t.Armor.HP,hp=t.Hero.HP;
                        t.Resolve(action,defense?4:tier,right);
                        if(defense)
                        {
                            var hits=t.Events.Where(e=>e.to==t.Hero&&t.Foes.Contains(e.from)&&e.from.Direct&&e.cue!=T.Cue.None).ToArray();
                            strikes+=hits.Length;
                            foreach(var hit in hits){if(hit.hp<hp)damaging++;hp=hit.hp;}
                            between+=hits.Length;
                            peak=Math.Max(peak,between);
                            if(right)wearCorrect+=armor-t.Armor.HP;else wearWrong+=armor-t.Armor.HP;
                        }
                        else between=0;
                        if(first&&t.Foes.Any(x=>!x.Alive))
                        {
                            first=false;firstDown++;firstQuestions+=t.Questions;firstAttacks+=attacks;
                        }
                        if(t.FollowTarget!=null)t.ResolveFollow(false);
                        t.Next();
                    }
                    if(!t.Finished)throw new Exception("Sower stalemate "+seed);
                    if(t.Won){wins++;winQuestions+=t.Questions;winAttacks+=attacks;}
                    rounds+=t.Round;spent+=t.Spent;
                    left+=t.Living.Sum(x=>x.HP);
                }
                string Pace(int total,int attacks,int count)=>count==0?"n/a":$"{(double)total/count:F1} ({(double)attacks/count:F1} offense)";
                UnityEngine.Debug.Log($"Sower trial tier={tier} {plan} wins={wins}/256 remaining={left/256.0:F1} rounds={rounds/256.0:F1} casts={casts} first={firstDown} {Pace(firstQuestions,firstAttacks,firstDown)} victory={Pace(winQuestions,winAttacks,wins)} consecutiveHero={doubleHero} consecutiveEnemy={doubleEnemy} strikes={strikes} damaging={damaging} peak={peak} wearRight={wearCorrect} wearWrong={wearWrong} spent={spent} hastePlans={hastePlans}");
            }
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
