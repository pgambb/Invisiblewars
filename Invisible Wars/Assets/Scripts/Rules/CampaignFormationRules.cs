using T=InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        private bool formationActive;
        internal void SyncFormation(T t,bool answered=false)
        {
            formationActive=true;
            TableMove=FearSpecial.None;
            WarriorHealth=t.Hero.HP;
            Faith=t.Faith;
            EnemyAction=t.Defense;
            Turn=t.Finished?(t.Won?BattleTurn.Victory:BattleTurn.Defeat):
                t.Defense?BattleTurn.AttackQuestion:BattleTurn.ChooseAction;
            if(t.Won)EnemyHealth=0;
            if(answered){ResolveTreasureQuestion();lampReady=false;}
        }
        internal sealed partial class Tactical
        {
            internal void AfterSupply()
            {
                if(First){Next();return;}
                Next();
                Defense=true;
                Phase();
            }
        }
    }
}
