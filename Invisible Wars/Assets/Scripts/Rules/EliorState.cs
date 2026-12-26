using System;
using System.Collections.Generic;

namespace InvisibleWars
{
    public sealed partial class BoardRun
    {
        internal EliorState Guardian;
        internal EliorState Companion(int level)
        {
            Guardian ??= new EliorState(level);
            Guardian.SetLevel(level);
            return Guardian;
        }
    }

    internal enum GuardianOrder { Summon, Intercede, Restore, Shelter, Touch, Cleanse, Counsel, Vigil }
    internal sealed class EliorState
    {
        internal int Level,HP,Faith,Cooldown,Vigil;
        internal bool Ghost,Intercede,Shelter,Counsel,Restoring,Ordered,Spent,Rescued,Bleeding;
        internal int Max=>10+2*Level;
        internal int Cap=>3+Level;
        internal bool Stunned;
        internal int Maintaining;
        internal bool Active=>HP>0&&!Ghost;
        internal string Status=>Ghost?"Spirit":HP==0?"Fallen":Maintaining>0?"Maintaining Chains · "+Maintaining:Restoring?"Restoring":Intercede?"Intercede":Shelter?"Shelter":Vigil>0?"Vigil":"Guard";
        internal static readonly (GuardianOrder order,int level,int cost,string title,string hint,int icon)[] Orders={
            (GuardianOrder.Summon,1,10,"Resummon Elior","Spend Màiri's Faith. Correct answers rebuild his spirit until full HP.",15),
            (GuardianOrder.Intercede,2,2,"Intercede","Catch the next damaging strike against Màiri.",9),
            (GuardianOrder.Restore,2,3,"Heavenly Restoration","Recover 25% HP instead of striking. Cannot intercept this round. Three-round cooldown.",15),
            (GuardianOrder.Shelter,3,3,"Sheltering Light","Reduce incoming hits on Màiri by 2 this round.",9),
            (GuardianOrder.Touch,5,4,"Restoring Touch","Restore 20% of Màiri's maximum HP.",15),
            (GuardianOrder.Cleanse,7,4,"Break the Darkness","Remove one harmful effect from Màiri.",24),
            (GuardianOrder.Counsel,9,5,"Heavenly Counsel","Remove one wrong choice on the next question.",16),
            (GuardianOrder.Vigil,12,6,"Guardian's Vigil","75% interception chance for two rounds.",9)};
        internal EliorState(int level){Level=level;HP=Max;Faith=Cap;}
        internal void SetLevel(int level)
        {
            int old=Max,oldFaith=Cap;Level=level;
            HP=Active?Math.Clamp(HP+Max-old,1,Max):Math.Min(HP,Max);
            Faith=Math.Min(Cap,Faith+(Active?Math.Max(0,Cap-oldFaith):0));
        }
        internal void StartFight()
        {
            Stunned=false;Maintaining=Vigil=Cooldown=0;
            Intercede=Counsel=Shelter=Restoring=Ordered=Spent=Rescued=Bleeding=false;
        }
        internal void Travel()
        {
            if(HP==Max)return;
            bool down=!Active;
            HP=Math.Min(Max,HP+4);
            Ghost=down&&HP<Max;
            if(down&&!Ghost)Faith=Cap/2;
        }
        internal int Portion(int percent)=>Math.Max(1,(Max*percent+50)/100);
        internal string Reason(GuardianOrder order,int available,bool wounded,bool status)
        {
            var spec=Array.Find(Orders,x=>x.order==order);
            if(Level<spec.level)return "Requires level "+spec.level;
            if(Stunned)return "Stunned until the next action is skipped.";
            if(Maintaining>0)return "Maintaining Chains. Release in Specials first.";
            if(Ordered)return "One order per round.";
            if(order==GuardianOrder.Summon)
                return Active||Ghost?"Elior is already present.":available<10?"Màiri needs 10 Faith.":null;
            if(!Active)return "Elior must be fully restored.";
            if(Faith<spec.cost)return "Elior needs "+spec.cost+" Faith.";
            return order switch{
                GuardianOrder.Intercede when Intercede=>"Already guarding.",
                GuardianOrder.Restore when Cooldown>0=>"Ready in "+Cooldown+" rounds.",
                GuardianOrder.Restore when Spent||Intercede=>"Staff action committed.",
                GuardianOrder.Restore when HP==Max=>"Already at full health.",
                GuardianOrder.Touch when !wounded=>"Màiri is at full health.",
                GuardianOrder.Cleanse when !status=>"No harmful effects.",
                GuardianOrder.Vigil when Vigil>0=>"Vigil is active.",
                GuardianOrder.Counsel when Counsel=>"Counsel is active.",
                _=>null};
        }
        internal bool Order(GuardianOrder order,int available,bool wounded,bool status)
        {
            if(Reason(order,available,wounded,status)!=null)return false;
            Ordered=true;
            if(order==GuardianOrder.Summon){HP=Portion(Level>=10?60:40);Faith=0;Ghost=true;return true;}
            Faith-=Array.Find(Orders,x=>x.order==order).cost;
            switch(order)
            {
                case GuardianOrder.Intercede:Intercede=true;break;
                case GuardianOrder.Restore:
                    HP=Math.Min(Max,HP+Portion(25));Restoring=Spent=true;Cooldown=3;break;
                case GuardianOrder.Shelter:Shelter=true;break;
                case GuardianOrder.Counsel:Counsel=true;break;
                case GuardianOrder.Vigil:Vigil=2;break;
            }
            return true;
        }
        internal bool AutoRestore()=>Active&&!Ordered&&HP*5<Max*2&&Order(GuardianOrder.Restore,0,false,false);
        internal bool Guard(int value,bool correct,int roll)
        {
            if(!Active||Maintaining>0||Stunned||Restoring)return false;
            if(!Intercede&&roll>=(Vigil>0?75:correct?25+value*10:15))return false;
            Intercede=false;
            return true;
        }
        internal int Hurt(int damage)
        {
            int n=Math.Clamp(damage-(Level>=10?2:1),0,HP);
            HP-=n;
            if(HP==0){Stunned=false;Faith=Vigil=0;Intercede=Shelter=Counsel=Bleeding=false;}
            return n;
        }
        internal bool Rescue(int damage,int hp)
        {
            if(Level<15||Maintaining>0||!Active||Stunned||Restoring||Rescued||damage<hp||hp<=0)return false;
            Rescued=true;Hurt(Max+1);return true;
        }
        internal bool Answer(int value,bool correct,bool defense,bool aided)
        {
            aided|=Counsel;Counsel=false;
            if(!correct)return false;
            if(Ghost)
            {
                // Round the recovery upward so two Hard answers always suffice.
                HP=Math.Min(Max,HP+(Max*(value switch{1=>15,2=>20,3=>30,_=>40})+99)/100);
                Faith=Math.Min(Cap,Faith+Math.Max(1,value-1));
                Ghost=HP<Max;
                Spent=true;
                return !Ghost;
            }
            if(Active)Faith=Math.Min(Cap,Faith+(defense?1:0)+(Level>=4&&!aided?Math.Max(0,value-2):0));
            return false;
        }
        internal int EndRound()
        {
            int before=HP;
            if(Active&&!Bleeding)HP=Math.Min(Max,HP+Portion(5));
            Cooldown=Math.Max(0,Cooldown-1);Vigil=Math.Max(0,Vigil-1);
            Ordered=Shelter=Restoring=Spent=false;
            return HP-before;
        }
    }
}
