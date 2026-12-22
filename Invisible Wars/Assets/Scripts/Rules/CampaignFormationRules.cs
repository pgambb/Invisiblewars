using T=InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        private bool formationActive;
        private T statusFormation;
        internal void SyncFormation(T t,bool answered=false)
        {
            formationActive=true;statusFormation=t;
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
            internal void AfterSupply(bool removedTaunt=false)
            {
                if(!Defense){
                    offensiveSerial++;
                    // A cleansing supply spends this action; the following offensive turn stays immune.
                    if(removedTaunt&&tauntImmunity>0)immunityGrantedAt=offensiveSerial;
                    CompleteTauntTurn();
                }
                if(First){Next();return;}
                Next();
                Defense=true;
                Phase();
            }
        }
    }
}
