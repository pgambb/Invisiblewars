using System.Linq;
using T=InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal int FormationRank=>(int)(fearRank??FearRank.Minion);
        // Independent enemy card: the campaign book also tracks player supplies and must not
        // share TableMove/readiness mutations with the tactical boss's decision state.
        internal TriviaBattle FormationLeaderCard()
        {
            var card=new TriviaBattle(IsBoss,EnemyHealth,HeroMaxHealth,Faith,Occupation,level,special,remainingSpecials.ToArray()){
                Tabletop=Tabletop,Playtest=Playtest,heroLevel=heroLevel,enemyChapter=enemyChapter,opponentType=opponentType,
                fearRank=fearRank,fearCapacity=fearCapacity,localFear=localFear,
                assignedFear=assignedFear==null?null:(FearSpecial[])assignedFear.Clone(),
                ImmuneToPoison=ImmuneToPoison,HasEmberMantle=HasEmberMantle,BurnStrength=BurnStrength,
                WeaponUpgrade=WeaponUpgrade,unarmoredFixture=unarmoredFixture,SkillResistances=SkillResistances,
                EnemyUsesRangedWeapon=EnemyUsesRangedWeapon,GroveSpirit=GroveSpirit
            };
            if(IsPickpocket)card.MakePickpocket();
            return card;
        }
        private bool formationActive;
        private T statusFormation;
        internal void SyncFormation(T t,bool answered=false)
        {
            formationActive=true;statusFormation=t;
            if(Frogs!=null)
            {
                WarriorHealth=t.Hero.HP;Faith=t.Faith;
                if(answered)lampReady=false;
                return;
            }
            TableMove=FearSpecial.None;
            WarriorHealth=t.Hero.HP;
            Faith=t.Faith;
            EnemyAction=t.Defense;
            Turn=t.Finished?(t.Won?BattleTurn.Victory:BattleTurn.Defeat):
                t.Defense||IsAngelTrial?BattleTurn.AttackQuestion:BattleTurn.ChooseAction;
            if(t.Won)EnemyHealth=0;
            if(answered){girdleReady=false;apronWard=false;lampReady=false;}
        }
        internal sealed partial class Tactical
        {
            internal static Spec[] BossFormation(int heroLevel,int bossLevel,int seed)
            {
                // Separate deterministic choice: reloading this contact cannot reroll its support ranks.
                int healerRank=new System.Random(seed^0x24B7).Next(2);
                return new[]{new Spec(BasicEnemy.Warrior,bossLevel,3,Role.Invoker),
                    new Spec(BasicEnemy.Warrior,heroLevel,1,Role.Guardian),
                    new Spec(BasicEnemy.FalseProphet,heroLevel,healerRank,Role.Mender)};
            }
            internal void AfterSupply(bool removedTaunt=false)
            {
                if(Siege){Book.FinishSpentItemAction(Board);ReadSiegePhase();return;}
                // Supplies and cleansing are not offensive turns. Keep duration and immunity intact.
                if(First){Next();return;}
                // Item bookkeeping may briefly enter offense before forcing defense.
                deferLogRelease=true;
                try{Next();}finally{deferLogRelease=false;}
                Defense=true;
                Phase();
            }
        }
    }
}
