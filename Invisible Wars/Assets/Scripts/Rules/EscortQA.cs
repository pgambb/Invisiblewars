#if UNITY_EDITOR
using System;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        public static void CampaignEscortQA()
        {
            EscortQA();
            FearWaveQA();
            var old=UnityEngine.JsonUtility.FromJson<CampaignCheckpoint>("{\"version\":10}");
            var party=(old.angels??new AngelCheckpoint()).Restore(3);
            if(!party.Shield.Alive||party.Sword.HP!=11)throw new Exception("Old checkpoint");
            party.Shield.Fear=1;party.Sword.HP=2;party.Sword.Ghost=true;
            old.angels=AngelCheckpoint.Capture(party);
            var stored=UnityEngine.JsonUtility.FromJson<CampaignCheckpoint>(UnityEngine.JsonUtility.ToJson(old));
            var restored=stored.angels.Restore(3);restored.Travel();
            if(restored.Sword.HP!=6||restored.Sword.Alive||restored.Shield.Fear!=1||stored.angels.Restore(3).Sword.HP!=2)
                throw new Exception("Checkpoint travel or reset");
            restored.Travel();restored.Travel();
            if(!restored.Sword.Alive)throw new Exception("Travel resurrection");
            UnityEngine.Debug.Log("PASS old save defaults, checkpoint roundtrip, reset and travel");
            TabletopCombatQA.Run();
        }
        public static void EscortQA()
        {
            CompanionQA();
            void Check(bool ok,string label){if(!ok)throw new Exception("Escort "+label);}
            T Trial(int seed=1,int level=6,int enemy=1,int rank=0,T.Role job=T.Role.Guardian)
            {
                var t=new T(HeroOccupation.ProdigalSon,level,0,new[]{new T.Spec(BasicEnemy.Warrior,enemy,rank,job)},
                    3,seed,new T.Balance(),escort:new T.Escort()){Learned=AdvancedSkill.HoldTheLine};
                t.First=t.NeedQuestion=true;t.Defense=false;t.Focus=t.Foes[0];
                t.Focus.HP=t.Focus.Max=100;t.Focus.Target=t.Hero;t.Focus.Done=false;t.Focus.Plan=T.Move.Strike;
                return t;
            }
            var a=Trial();
            Check(a.Friends.Count==3&&!a.CanCall(true)&&!a.CanCall(false),"opening");
            Check(a.Order(T.Command.Press),"press");
            a.Resolve(S.Attack,3,true);
            Check(a.Rolls.Count==2&&a.Sword.Fear==a.Sword.Cap-1,"rolls");
            foreach(var skill in new[]{S.Team,S.Triple}){
                var team=Trial();team.Resolve(skill,4,true);
                Check(team.Rolls.Count==0,"combination");
            }
            var finalHit=Trial();finalHit.Focus.HP=1;finalHit.Focus.Guard=1;finalHit.Focus.Soak=0;
            finalHit.Resolve(S.Attack,4,true);
            Check(!finalHit.Focus.Alive&&finalHit.Rolls.Count==0,"no companion attack after hero kills final enemy");
            var b=Trial();b.Shield.HP=0;b.Resolve(S.Attack,4,true);
            Check(b.Ghost(b.Shield)&&!b.Shield.Alive&&b.Shield.Fear==0,"fallen");
            b.Resolve(S.Attack,4,false);
            Check(b.Shield.HP==0,"no recovery on miss");
            b.Resolve(S.Attack,4,true);
            Check(b.Shield.HP>0&&b.Shield.Fear==2&&!b.Shield.Alive&&!b.Rolls.ContainsKey(b.Shield),"spirit");
            b.Pair.Travel();
            for(int i=0;i<8&&!b.Shield.Alive;i++)b.Resolve(S.Attack,4,true);
            Check(b.Shield.Alive&&b.Shield.HP==b.Shield.Max&&b.Pair.Returns==1,"return");
            int Chance(T t)=>t.CoverChance(t.Focus,false);
            Check(Chance(a)>Chance(Trial(level:1))&&Chance(a)>Chance(Trial(enemy:4))&&
                Chance(a)>Chance(Trial(rank:1))&&Chance(a)>Chance(Trial(job:T.Role.Archer)),"progression");
            int ordinary=0,boost=0;
            for(int i=1;i<=500;i++){
                var normal=Trial(i);var enhanced=Trial(i);
                normal.Defense=enhanced.Defense=true;
                int faith=enhanced.Faith;
                Check(enhanced.Order(T.Command.Line)&&enhanced.Faith==faith-2&&!enhanced.Order(T.Command.Line),"line payment");
                normal.Resolve(S.Block,2,false);enhanced.Resolve(S.Block,2,false);
                Check(enhanced.Shield.Fear==enhanced.Shield.Cap,"shield faith");
                ordinary+=normal.Pair.Intercepts;boost+=enhanced.Pair.Intercepts;
            }
            Check(ordinary>0&&ordinary<boost&&boost<500,"probability");
            UnityEngine.Debug.Log($"PASS escorts, interception {ordinary}/500, boosted {boost}/500");
        }
    }
}
#endif
