using System;
using System.Linq;

namespace InvisibleWars
{
    public sealed partial class BoardRun
    {
        internal int AltarHp { get; private set; }
        internal int AltarDrain => (AltarHp + 2) / 3;
        internal int Waves { get; private set; }
        internal BoardSpace? Swarm;
        internal bool SiegeReady => Swarm.HasValue && (Swarm == Position || Position == AltarSpace &&
            EdenDistances(AltarSpace, Chapter)[(int)Swarm.Value] <= 1);
        internal bool Praying;
        internal int Transfer;
        private int grace, cooldown;
        internal void RaiseAltar()
        {
            AltarStages = 4;
            AltarHp = 12;
            grace = 2;
            Transfer += RemoveWorldFear(4);
        }
        internal void HurtAltar(int damage)
        {
            AltarHp = Math.Max(0, AltarHp - damage);
            if (AltarHp > 0) return;
            AltarStages = 0;
            Swarm = null;
        }
        internal void SiegeTurn()
        {
            if (!AltarStanding) return;
            Transfer += RemoveWorldFear(AltarDrain);
            if (!Explores || Chapter == BoardChapter.Moses) return;
            if (cooldown > 0) cooldown--;
            if (grace > 0) { grace--; return; }
            if (!Swarm.HasValue)
            {
                // Patrols and night walkers are drawn from the same regular roster.
                // The chapter boss is separate. A standing grove is still a threat.
                if (Waves >= 3 || cooldown > 0 || Idol?.Standing == true ||
                    Encounters.All.Any(enemy => !enemy.Defeated)) return;
                Waves++;
                Swarm = BoardSpace.Boss;
                cooldown = 3;
                return;
            }
            var distance = EdenDistances(AltarSpace, Chapter);
            for (int step = 0; step < 2 && !SiegeReady; step++)
            {
                var here = Swarm.Value;
                if (distance[(int)here] <= 1) { HurtAltar(3); return; }
                Swarm = Roads(Chapter)[(int)here].OrderBy(x => distance[(int)x]).First();
            }
        }
    }

    internal sealed class SpiritFrog
    {
        internal int Hp = 4, Fear = 1;
        internal bool Altar, Charged, Banished;
        internal bool Active=>Hp>0&&!Banished;
        internal readonly int Kind;
        internal SpiritFrog(int kind) => Kind=kind;
        internal int Damage => !Active ? 0 : !Charged ? 1 : Kind==0 ? 3 : Kind==1 ? 2 : 1;
    }

    public sealed partial class TriviaBattle
    {
        internal SpiritFrog[] Frogs { get; private set; }
        internal int Target;
        internal bool Protecting;
        internal bool[] LastAltarTargets;
        internal bool BlessingDimmed, LastChorus;
        private bool devoured;
        private int heroDie, altarDie;
        internal void DeductSummons(int waves) => localFear = Math.Max(0, localFear - waves * 2);
        internal void StartSiege()
        {
            Frogs = new[] { new SpiritFrog(0), new SpiritFrog(1), new SpiritFrog(2) };
        }
        private int FocusDamage(int old, int next)
        {
            if (Frogs == null || next >= old) return next;
            var f = Frogs[Target];
            f.Hp = Math.Max(0, f.Hp - (old - next));
            return Frogs.Sum(x => x.Hp);
        }
        internal int LabBless;
        private void FrogRound()
        {
            if (Frogs == null) return;
            BlessingDimmed = devoured;
            devoured = false;
            if(!BlessingDimmed&&Faith<MaxFaith){Faith++;LabBless++;}
            foreach (var f in Frogs) if (f.Hp > 0) f.Altar = RollDie(100) <= 60;
            PrepareChorus();
        }
        private void PrepareChorus()
        {
            bool altar = false, hero = false;
            for (int i=0;i<3;i++)
            {
                var f=Frogs[(RoundNumber+i)%3];
                f.Charged = f.Active && f.Fear == 3 && !(f.Altar ? altar : hero);
                if (f.Charged) { if (f.Altar) altar = true; else hero = true; }
            }
        }
        internal bool CanRedirect => EnemyAction && !classReaction && !poweredDefense &&
            Frogs != null && Frogs.Any(f => f.Active && f.Altar) && Frogs.Any(f => f.Active && !f.Altar);
        private void FrogAttack()
        {
            heroDie = RollDie(4);
            altarDie = RollDie(4);
            SetProtection(!Frogs.Any(f => f.Active && !f.Altar));
        }
        internal void SetProtection(bool protect)
        {
            Protecting = protect;
            var group = Frogs.Where(f => f.Active && (protect || !f.Altar)).ToArray();
            IncomingWeapon = group.Sum(f => f.Damage);
            EnemyStrike = (group.All(f => f.Altar) ? altarDie : heroDie) + group.Length - 1;
            EnemyUsesRangedWeapon = group.Any(f => f.Charged && f.Kind==2);
            TableParry = TableDodge = false;
            if (group.Length>0&&!group.Contains(Frogs[Target])) Target = Array.IndexOf(Frogs, group[0]);
        }
        internal Func<int,int> LabAltar,LabBody;
        private string ResolveSwarm(int value, bool correct, BoardRun run)
        {
            LastChorus = Frogs.Any(f=>f.Charged);
            devoured = !Protecting && Frogs[1].Active && Frogs[1].Altar && Frogs[1].Charged;
            LastAltarTargets = Frogs.Select(f => f.Active && f.Altar && !Protecting).ToArray();
            int harm = Protecting ? 0 : Frogs.Where(f => f.Altar).Sum(f => f.Damage);
            foreach (var f in Frogs.Where(f => f.Active))
                f.Fear = Math.Min(3, (f.Charged ? 0 : f.Fear) + (correct ? 0 : 1));
            if(ForecastGuard&&correct)EnemyStrike--;
            string result = ResolveTableImpact(value, correct);
            if (devoured) result += " Beast devoured the next altar blessing.";
            SwarmThreat+=harm;harm=LabAltar?.Invoke(harm)??harm;run.HurtAltar(harm);
            if (!run.AltarStanding)
            {
                foreach (var f in Frogs) f.Hp = 0;
                EnemyHealth = 0;
                return result + " Altar destroyed. The spirits disperse.";
            }
            return result + (harm > 0 ? $" Altar lost {harm} HP." : " Altar protected.");
        }

        internal sealed partial class Tactical
        {
            internal bool Siege=>Book?.Frogs!=null;
            internal bool SiegeTargetsAltar(Unit unit)=>Siege&&Book.Frogs[Foes.IndexOf(unit)].Altar&&!Book.Protecting;

            void ReadSiegePhase()
            {
                Round=Book.RoundNumber;
                First=Book.actionsLeft==2;
                Defense=Book.EnemyAction;
                NeedQuestion=!Finished&&(!Defense||Book.Frogs.Any(f=>f.Active));
                for(int i=0;i<Foes.Count;i++)
                {
                    var unit=Foes[i];var spirit=Book.Frogs[i];
                    unit.HP=spirit.Hp;unit.Max=4;unit.Guard=unit.Bound?0:1;unit.Soak=0;unit.Fear=spirit.Fear;unit.Cap=3;
                    unit.Target=Defense&&unit.Alive?Hero:null;
                    unit.Plan=Defense&&unit.Alive?Move.Strike:Move.Hold;
                    unit.Done=!spirit.Active;
                    unit.Damage=spirit.Damage;
                }
                if(!Focus.Alive)Focus=Foes[Book.Target];
            }

            void ResolveSiegeDefense(Skill skill,int value,bool correct)
            {
                Events.Clear();Correct=correct;
                var attackers=Living.Where(x=>Book.Frogs[Foes.IndexOf(x)].Active).ToArray();
                var restrained=Living.Where(x=>x.Chained&&x.Stun==0).ToArray();
                foreach(var unit in restrained)SkipChainedAction(unit);
                // Commit HP before ReadBook. Keep released spirits out of this phase's attack list.
                if(restrained.Length>0){
                    UpdateSiegeHealth();
                    foreach(var unit in restrained)Book.Frogs[Foes.IndexOf(unit)].Banished=true;
                }
                foreach(var unit in Living.Where(x=>x.Stun>0)){unit.Stun--;unit.StunPose=false;}
                if(attackers.Length==0)
                {
                    TickBanishment();
                    for(int i=0;i<Foes.Count;i++)Book.Frogs[i].Banished=Foes[i].Bound||Foes[i].Chained;
                    Book.AdvanceTableAction(Board);
                    ReadBook();
                    CompleteEncounter();
                    return;
                }
                Questions++;
                var source=attackers.FirstOrDefault(x=>!SiegeTargetsAltar(x))??attackers.First();
                int hp=Hero.HP;
                if(skill!=Skill.Block)Book.TryTableClassReaction();
                Report=Book.ResolveTabletop(correct,(QuestionDifficulty)(value-1),Board);
                ReadBook();
                Log(source,Hero,Report,skill==Skill.Light&&correct?Cue.Block:Cue.Attack);
                for(int i=0;i<Foes.Count;i++)
                {
                    var foe=Foes[i];
                    if(foe.Alive&&Book.Frogs[i].Hp==0){foe.HP=0;Log(foe,foe,"Dispersed");}
                }
                TickBanishment();
                for(int i=0;i<Foes.Count;i++)Book.Frogs[i].Banished=Foes[i].Bound||Foes[i].Chained;
                if(Book.EnemyAction&&Hero.Alive&&Living.Any())Book.SetProtection(!Book.Frogs.Any(f=>f.Active&&!f.Altar));
                Incoming+=Math.Max(0,hp-Hero.HP);
                CompleteEncounter();
            }

            void CompleteSiegeOffense()
            {
                Book.WarriorHealth=Hero.HP;Book.Faith=Faith;
                Book.AdvanceTableAction(Board);
                ReadBook();
            }

            void UpdateSiegeHealth()
            {
                for(int i=0;i<Foes.Count;i++){
                    var frog=Book.Frogs[i];
                    frog.Hp=Foes[i].HP;
                    frog.Banished=Foes[i].Bound||Foes[i].Chained||Foes[i].Stun>0;
                    if(frog.Banished)frog.Charged=false;
                }
                int total=Book.Frogs.Sum(spirit=>spirit.Hp);
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
                Book.enemyHealthBalance=total;
#else
                Book.hpBalance=total;
#endif
            }
        }
    }
}
