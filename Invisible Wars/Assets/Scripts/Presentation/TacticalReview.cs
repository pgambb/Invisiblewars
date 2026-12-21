#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEngine;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static T.Spec[] ReviewGroup(int n)=>new[]{
            new T.Spec(BasicEnemy.Warrior,9,0,T.Role.Brute),
            new T.Spec(BasicEnemy.Bowman,9),
            new T.Spec(BasicEnemy.FalseProphet,9,0,T.Role.Commander),
            new T.Spec(BasicEnemy.FutureThug,9,0,T.Role.Brute)
        }.Take(n).ToArray();
        private static S Demonstrate(T t)
        {
            if(t.Defense)return t.Sword==null&&t.Options().Contains(S.Dodge)?S.Dodge:S.Block;
            if(t.Combos==0&&t.Options().Contains(S.Triple)&&t.Faith>=t.Cost(S.Triple))return S.Triple;
            return S.Attack;
        }
        private static void DemoOrder(T t)
        {
            if(!t.Defense)t.Focus=t.Living.OrderBy(x=>x.Id==5?1:0).ThenBy(x=>x.HP).First();
            if(t.Sword?.Alive==true&&t.Round<3)t.Pin=t.Foes[0];
            else t.Pin=null;
        }
        private static int FindFixture()
        {
            for(int seed=1;seed<4000;seed++)
            {
                var t=new T(constructHero,constructLevel,0,ReviewGroup(4),4,seed,ruleset){Ready=true};
                for(int n=0;n<26&&!t.Finished;n++)
                {
                    if(!t.Call(false))t.Call(true);
                    DemoOrder(t);
                    t.Resolve(Demonstrate(t),4,!t.Defense||t.Round>7);
                    t.Next();
                }
                if(t.Won&&t.Combos>0&&t.Intercepted>0&&t.Usage.ContainsKey(S.Triple)&&t.Sword?.Alive==false&&t.Questions<26)return seed;
            }
            throw new Exception("No demo seed");
        }
        private void ReviewFormation(int n)
        {
            constructFighting=true;constructRules=4;constructLevel=6;constructHero=HeroOccupation.ProdigalSon;
            constructChapter=0;testTier=4;readyFixture=true;playtestQuestions=false;
            if(n==1)testSeed=FindFixture();
            if(tactics!=null){ClearTacticalUI();cast.Clear();}
            squad=ReviewGroup(n);
            StartConstructBattle();
            Debug.Log("Formation "+n+" seed "+testSeed);
        }
        private int ReviewStep()
        {
            var t=tactics;
            if(playingMoves)return 0;
            if(reviewing)
            {
                if(t.Finished)
                {
                    if(!t.Won||t.Combos==0||t.Sword?.Alive!=false||t.Intercepted==0)throw new Exception("Playback divergence");
                    Debug.Log($"PASS tactical film seed {testSeed} / {t.Questions} questions, {t.Combos} combos, {t.Intercepted} intercepted, {t.Actions} actions");
                    return -1;
                }
                AdvanceTactics();return 7;
            }
            if(cardQuestion)
            {
                AnswerTactics(!t.Defense||t.Round>7);return 1;
            }
            if(t.CanCall(false)||t.CanCall(true)){Summon(!t.CanCall(false),false);return 12;}
            DemoOrder(t);
            tactic=Demonstrate(t);
            DisplayTactics();
            if(!t.NeedQuestion){AnswerTactics(true);return 1;}
            return 10;
        }
    }
}
#endif
