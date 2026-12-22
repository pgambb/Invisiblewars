using System;
using System.Linq;
using T=InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    [Serializable]
    internal sealed class AngelCheckpoint
    {
        public int level,swordHP,swordFaith,shieldHP,shieldFaith;
        public bool swordSpirit,shieldSpirit;
        internal static AngelCheckpoint Capture(T.Escort p)=>p==null?null:new AngelCheckpoint{
            level=p.Sword.Level,swordHP=p.Sword.HP,swordFaith=p.Sword.Fear,swordSpirit=p.Sword.Ghost,
            shieldHP=p.Shield.HP,shieldFaith=p.Shield.Fear,shieldSpirit=p.Shield.Ghost};
        internal T.Escort Restore(int current)
        {
            var p=new T.Escort();
            if(level>=1&&level<=15){
                p.Promote(level);
                void Load(T.Unit a,int hp,int faith,bool spirit){
                    a.HP=Math.Clamp(hp,0,a.Max);a.Fear=Math.Clamp(faith,0,a.Cap);
                    a.Ghost=a.HP==0||spirit&&a.HP<a.Max;
                }
                Load(p.Shield,shieldHP,shieldFaith,shieldSpirit);
                Load(p.Sword,swordHP,swordFaith,swordSpirit);
            }
            p.Promote(current);return p;
        }
    }
    public sealed partial class BoardRun
    {
        internal T.Escort Angels;
        internal T.Escort DanielParty(){
            Angels??=new T.Escort();Angels.Promote(HeroLevel);return Angels;
        }
    }
    public sealed partial class TriviaBattle
    {
        internal T EscortFight;
        internal void JoinDaniel(BoardRun board,BoardChapter chapter,BasicEnemy type,int seed)
        {
            if(!Tabletop||!LeadershipCombat||EscortFight!=null)return;
            var spec=new T.Spec(type,Math.Max(1,level),(int)(fearRank??(IsBoss?FearRank.ChapterBoss:FearRank.Minion)),
                IsBoss?T.Role.Invoker:null);
            EscortFight=new T(this,chapter,spec,seed,board.DanielParty());
        }
        internal T ChapterOrders(){
            EscortFight?.SyncChapter(this);return EscortFight;
        }
        internal bool GiveChapterOrder(T.Command command){
            var t=ChapterOrders();
            if(t==null||!t.Order(command))return false;
            PayFaith(Faith-t.Faith);return true;
        }
        internal sealed partial class Tactical
        {
            // Share the party rules without starting a second initiative or enemy AI.
            internal Tactical(TriviaBattle b,BoardChapter board,Spec foe,int seed,Escort pair)
            {
                Class=b.Occupation;chapter=board;Level=b.heroLevel;B=new Balance();
                rng=new Random(seed);escortRandom=new Random(seed^0x57B);
                Friends.Add(Actor(0,"Daniel",b.HeroMaxHealth,Level));WalkWith(pair);
                Focus=Actor(4,foe.Type.ToString(),b.EnemyHealth,foe.Level);
                Focus.Data=foe;Focus.Card=b;Foes.Add(Focus);SyncChapter(b);
            }
            internal void SyncChapter(TriviaBattle b)
            {
                Level=Hero.Level=b.heroLevel;Pair.Promote(Level);
                Hero.HP=b.WarriorHealth;Hero.Max=b.HeroMaxHealth;Faith=b.Faith;MaxFaith=b.MaxFaith;
                Learned=b.FirstAdvancedSkill;NeedQuestion=true;Defense=b.EnemyAction&&!b.CounterCommitted;
                Focus.HP=b.Frogs==null?b.EnemyHealth:b.Frogs[b.Target].Hp;
                Focus.Guard=b.TableGuard;Focus.Soak=b.EnemySoak;Focus.Fear=b.localFear;
                Focus.Target=Hero;Focus.Done=false;Focus.Plan=Defense&&b.IncomingWeapon>0?Move.Strike:Move.Hold;
                Focus.Strike=b.EnemyStrike;Focus.Damage=b.IncomingWeapon;
            }
            internal void StartChapterAnswer(TriviaBattle b){
                Rolls.Clear();contacts.Clear();Events.Clear();SyncChapter(b);
                if(Defense)GuardVolley();
            }
            internal bool CatchChapter(int tier,bool correct)=>Focus.Direct&&EscortDefense(Focus,Hero,tier,correct,
                Focus.Card.IncomingAttackKind==TableAttackKind.Melee,false);
            internal int WardChapter(int loss)=>bulwark?Math.Max(0,loss-2):loss;
            internal string FinishChapter(TriviaBattle b,bool correct,int tier,bool team)
            {
                SyncChapter(b);
                if(!b.LastTableDefense){
                    if(team||b.CounterCommitted)spentBash=false;
                    else if(Focus.Alive&&Hero.Alive){
                        if(correct&&b.LastEnemyHitDamage>0)Contact(Hero,Focus);
                        CompanionsAttack(tier,correct);
                    }
                }
                if(!b.LastTableDefense)CompleteAllyAction();
                RecoverPair(correct,tier);
                return string.Concat(Events.Select(e=>" · "+(e.from==Focus?e.to.Name:e.from.Name)+" "+e.text));
            }
        }
    }
}
