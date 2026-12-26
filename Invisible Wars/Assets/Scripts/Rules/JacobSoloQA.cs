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
        // Matched seeds. Same opening state for all classes, no treasure or healing.
        // The tier distribution combines offense and defense because coverage lacks phase.
        public static void MinisterCrowdQA()
        {
            CheckMinisterTargets();
            const int trials=256;
            foreach(bool messengers in new[]{true,false})
            foreach(bool shield in new[]{false,true})
            foreach(bool prayer in new[]{false,true})
            {
                var other=messengers?BasicEnemy.FalseMessenger:BasicEnemy.ShepherdAmbusher;
                var group=new[]{new T.Spec(BasicEnemy.ArmedInfiltrator,4),new T.Spec(other,3),
                    new T.Spec(BasicEnemy.ShepherdAmbusher,3),new T.Spec(other,3)};
                var survived=new int[4];
                int casts=0,guards=0,heals=0;
                for(int seed=1;seed<=trials;seed++)
                {
                    var answers=new Random(seed+30000);
                    int remaining=16,health=25,faith=15;
                    for(int fight=0;fight<4;fight++)
                    {
                        var t=new T(H.Minister,6,BoardChapter.Jacob,group,3,seed+fight*trials,new T.Balance(),health,faith,3,1,2);
                        t.Armor.wear=t.Armor.MaxHP-remaining;
                        t.Foes[0].HP=t.Foes[0].Max=6;
                        t.Connect(null,new BoardRun(seed,BoardChapter.Jacob){SimulationLevel=6});
                        bool prayed=false;
                        for(int phase=0;phase<256&&!t.Finished;phase++)
                        {
                            if(!t.Defense)t.Focus=t.OffensiveTarget(t.Living.OrderBy(x=>x.HP).First());
                            t.PrepareBook();
                            bool Ready(S s)=>t.Options().Contains(s)&&t.Cost(s)<=t.Faith;
                            var action=t.Defense?S.Block:S.Attack;
                            if(t.Defense&&t.NeedQuestion&&shield&&t.Pending.Any(x=>x.Direct)&&Ready(S.Light))
                            {action=S.Light;guards++;}
                            if(!t.Defense)
                            {
                                if(prayer&&!prayed&&t.Hero.HP*2<=t.Hero.Max&&Ready(S.Prayer))
                                {action=S.Prayer;prayed=true;heals++;}
                                else if(t.Living.Count()>1&&Ready(S.Darkness))
                                {action=S.Darkness;casts++;}
                            }
                            if(t.NeedQuestion)t.SetQuestion(action);
                            var (tier,correct)=JacobAnswer(t,answers);
                            t.Resolve(action,tier,correct);
                            t.Next();
                        }
                        if(!t.Finished)throw new Exception("Stalled Minister trial "+seed);
                        if(!t.Won)break;
                        survived[fight]++;
                        remaining=t.Armor.HP;
                        health=t.Hero.HP;
                        faith=t.Faith;
                    }
                }
                UnityEngine.Debug.Log($"MinisterCrowd messengers={messengers} shield={shield} prayer={prayer} survivors={string.Join("/",survived)} casts={casts} shields={guards} prayers={heals}");
            }
        }

        static void CheckMinisterTargets()
        {
            var group=Enumerable.Range(0,4).Select(_=>new T.Spec(BasicEnemy.ArmedInfiltrator,3)).ToArray();
            foreach(int level in new[]{4,5})
            {
                var t=new T(H.Minister,level,BoardChapter.Jacob,group,3,101,new T.Balance(),faith:12);
                t.Defense=false;t.First=t.NeedQuestion=true;
                t.Focus=t.Foes[2];
                t.Foes[1].HP=1;
                var expected=level==4?new[]{t.Focus}:new[]{t.Focus,t.Foes[1]};
                if(!t.Affected(S.Darkness).SequenceEqual(expected))throw new Exception("Rebuke level threshold");
                if(level==4)continue;
                t.Foes[1].PitRound=1;t.Foes[0].HP=0;
                if(!t.Affected(S.Darkness).SequenceEqual(new[]{t.Focus}))throw new Exception("Inactive foes counted");
                t.Foes[1].PitRound=0;
                int paid=t.Spent,questions=t.Questions;
                t.Resolve(S.Darkness,4,true);
                if(t.Spent-paid!=3||t.Questions-questions!=1||!t.Events.Where(e=>e.from==t.Hero).Select(e=>e.to).SequenceEqual(expected))
                    throw new Exception("Rebuke cost or targeting mismatch");
            }
        }

        static (int,bool) JacobAnswer(T t,Random answers)
        {
            int roll=t.NeedQuestion?answers.Next(161):0;
            int tier=roll<4?1:roll<87?2:roll<119?3:4;
            return (tier,roll<77||roll>=87&&roll<108||roll>=119&&roll<146);
        }

        public static void JacobSoloQA()
        {
            const int trials=512;
            var group=new[]{
                new T.Spec(BasicEnemy.ArmedInfiltrator,4),
                new T.Spec(BasicEnemy.FalseMessenger,3),
                new T.Spec(BasicEnemy.ShepherdAmbusher,3),
                new T.Spec(BasicEnemy.FalseMessenger,3)};
            var settings=new T.Balance();
            foreach(var hero in new[]{H.FutureWarrior,H.Minister,H.Archaeologist})
            foreach(int durability in new[]{0,16})
            foreach(bool skills in new[]{false,true})
            {
                int wins=0,hp=0,questions=0,wear=0,casts=0;
                var survived=new int[4];
                for(int seed=1;seed<=trials;seed++)
                {
                    var answers=new Random(seed+30000);
                    int remaining=durability,health=25,faith=15;
                    // Repeat the same contact without recovery. Only these three resources carry.
                    for(int fight=0;fight<survived.Length;fight++)
                    {
                        var t=new T(hero,6,BoardChapter.Jacob,group,3,seed+fight*trials,settings,health,faith,3,1,2);
                        t.Armor.wear=t.Armor.MaxHP-remaining;
                        t.Foes[0].HP=t.Foes[0].Max=(18*settings.hp[3]+50)/100;
                        for(int phase=0;phase<256&&!t.Finished;phase++)
                        {
                            if(!t.Defense)t.Focus=t.Living.Where(x=>!x.InPit).OrderBy(x=>x.HP).First();
                            var available=t.Options().Where(s=>t.Cost(s)<=t.Faith).ToArray();
                            var action=t.Defense?available.First():S.Attack;
                            if(skills&&!t.Defense&&t.Living.Count()>1)
                            {
                                var skill=hero==H.FutureWarrior?S.Cleave:hero==H.Minister?S.Darkness:S.Trap;
                                if(available.Contains(skill)){action=skill;if(fight==0)casts++;}
                            }
                            var (tier,correct)=JacobAnswer(t,answers);
                            t.Resolve(action,tier,correct);
                            t.Next();
                        }
                        if(!t.Finished)throw new Exception("Stalled Jacob trial "+seed);
                        if(fight==0)
                        {
                            if(t.Won)wins++;
                            hp+=t.Hero.HP;
                            questions+=t.Questions;
                            wear+=durability-t.Armor.HP;
                        }
                        if(!t.Won)break;
                        survived[fight]++;
                        remaining=t.Armor.HP;
                        health=t.Hero.HP;
                        faith=t.Faith;
                    }
                }
                UnityEngine.Debug.Log($"JacobSolo {hero} armor={durability} skills={skills} won={wins}/{trials} meanHP={hp/(double)trials:F2} meanWear={wear/(double)trials:F2} questions={questions/(double)trials:F2} casts={casts} survivors={string.Join("/",survived)}");
            }
        }
    }
}
#endif
