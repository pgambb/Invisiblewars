using System;
using UnityEngine;

namespace InvisibleWars
{
    [Serializable]
    internal sealed class Brimstone
    {
        public int faith=8,cooldown=2,levelsPerBonus=3;
        public int igniteLevel=12,burnTurns=2,burnDamage=1;
        public int[] igniteChance={10,20,35,50};
        internal int Chance(int level,int tier)=>level<igniteLevel?0:igniteChance[Math.Clamp(tier,1,4)-1];
        internal string Passive=>$"{string.Join("/",igniteChance)}% per enemy from Easy to Very Hard. Deals {burnDamage} fire damage at the start of its next {burnTurns} turns.";
        public int[] damage={3,4,5,6};
        public float resistance=.5f,vulnerability=1.5f;
        public string[] immune,resistant,vulnerable;
        private static Brimstone settings;
        internal static Brimstone Rules=>settings??=JsonUtility.FromJson<Brimstone>(Resources.Load<TextAsset>("Brimstone").text);
        internal int Base(int tier,int level)=>damage[Math.Clamp(tier,1,4)-1]+level/Math.Max(1,levelsPerBonus);
        internal int Power(int tier,int level,BasicEnemy? type,bool dark,bool resist=false)
        {
            string id=type?.ToString();
            float factor=Array.IndexOf(immune,id)>=0?0:
                resist||Array.IndexOf(resistant,id)>=0?resistance:
                dark||Array.IndexOf(vulnerable,id)>=0?vulnerability:1;
            return (int)Math.Floor(Base(tier,level)*factor+.5f);
        }
        internal string Description=>$"Fire on every enemy. Bypasses physical soak. +1 damage per {levelsPerBonus} levels. {cooldown} rounds to recharge.";
    }

    public sealed partial class TriviaBattle
    {
        int nextFire;
        internal int FireWait=>Math.Max(0,nextFire-RoundNumber);
        internal bool FireAttempt,FireSucceeded;
        internal readonly int[] FireLoss=new int[4];
        internal int FirePower(int tier)=>Brimstone.Rules.Power(tier,heroLevel,opponentType,IsBoss||Frogs!=null,SpiritResists);
        internal readonly int[] FireBurn=new int[4];
        internal int FirePreview(int tier){
            int damage=FirePower(tier);
            if(Frogs!=null)return damage;
            int charge=ChargingQuestions>0&&!BypassesGuard&&!piercingSpear?2:0;
            return Math.Min(EnemyHealth,Math.Max(0,damage-charge-(piercingSpear?0:RampartHealth)));
        }
        internal string FireForecast(int tier){
            if(FirePower(tier)==0)return "Immune";
            int chance=Brimstone.Rules.Chance(heroLevel,tier);
            return FirePreview(tier)+" DMG · All enemies"+(chance>0?$" · {chance}% ignite":"");
        }
        int turnBurn;
        void BurnBeforeAction(){
            if(FireBurn[0]+FireBurn[1]+FireBurn[2]==0)return;
            int selected=Target;
            for(int i=0;i<(Frogs?.Length??1);i++){
                if(FireBurn[i]<=0)continue;
                FireBurn[i]--;
                if(Frogs!=null)Target=i;
                int amount=Math.Min(Frogs==null?EnemyHealth:Frogs[i].Hp,Brimstone.Rules.burnDamage);
                EnemyHealth-=amount;
                turnBurn+=amount;
            }
            if(Frogs!=null&&EnemyHealth>0){
                Target=Frogs[selected].Hp>0?selected:Array.FindIndex(Frogs,f=>f.Hp>0);
                PrepareChorus();
            }
        }
        int ApplyFire(int damage,int tier)
        {
            int before=EnemyHealth;
            if(Frogs==null){
                FireLoss[0]=Math.Min(before,ThroughRampart(damage,true));
                EnemyHealth-=FireLoss[0];
            }else{
                int selected=Target;
                for(int i=0;i<Frogs.Length;i++){
                    Target=i;
                    FireLoss[i]=Math.Min(Frogs[i].Hp,damage);
                    EnemyHealth-=FireLoss[i];
                }
                Target=selected;
            }
            int chance=Brimstone.Rules.Chance(heroLevel,tier);
            for(int i=0;chance>0&&i<(Frogs?.Length??1);i++)
                if(FireLoss[i]>0&&(Frogs==null?EnemyHealth:Frogs[i].Hp)>0&&RollDie(100)<=chance)
                    FireBurn[i]=Brimstone.Rules.burnTurns;
            return before-EnemyHealth;
        }
        internal sealed partial class Tactical
        {
            int nextFire;
            internal int FireWait=>Math.Max(0,nextFire-Round);
            internal readonly System.Collections.Generic.Dictionary<Unit,int> FireLoss=new();
            internal int FirePower(Unit x,int tier)=>Brimstone.Rules.Power(tier,Level,x.Data.Type,x.Dark);
            internal int FirePreview(Unit x,int tier)
            {
                int n=FirePower(x,tier);
                if(n>0&&x.WardTier>0&&!SpearReady(Skill.Fire))n=Math.Max(1,(n*(4-x.WardTier)+2)/4);
                return Math.Min(x.HP,n);
            }
            void BurnFormation()
            {
                foreach(var x in Foes){
                    if(!x.Alive||x.BurningTurns<=0)continue;
                    x.BurningTurns--;
                    int amount=Math.Min(x.HP,Brimstone.Rules.burnDamage);
                    if(amount==x.HP)Cancel(x);
                    x.HP-=amount;
                    Log(Hero,x,"Consuming Fire −"+amount,Cue.Ignite);
                }
            }
            void InvokeFire(int tier,bool correct)
            {
                nextFire=Round+Brimstone.Rules.cooldown+1;
                FireLoss.Clear();
                if(!correct){Log(Hero,Focus,"Invocation Failed",Cue.Cast);return;}
                foreach(var x in System.Linq.Enumerable.ToArray(Affected(Skill.Fire)))
                {
                    int power=FirePower(x,tier);
                    FireLoss[x]=Hit(Hero,x,power,power==0?"Immune":"Brimstone",false,Cue.Cast);
                    int chance=Brimstone.Rules.Chance(Level,tier);
                    if(chance>0&&FireLoss[x]>0&&x.Alive&&rng.Next(100)<chance)x.BurningTurns=Brimstone.Rules.burnTurns;
                }
                int gain=Math.Min(MaxFaith-Faith,Math.Max(0,tier-1-(Hero.Curse>0?1:0)));
                Faith+=gain;Recovered+=gain;
            }
        }
    }
}
