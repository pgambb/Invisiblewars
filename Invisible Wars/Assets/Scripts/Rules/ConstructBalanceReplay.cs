#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
using System;
using System.IO;
using System.Linq;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        // Construct-only matched trials. No scenes, campaign saves or PlayerPrefs.
        internal static void ReplayBalance(string input, string output, bool wounded = false)
        {
            var rows = File.ReadLines(input).Skip(1).Select(line => line.Split('\t')).ToArray();
            var attack = rows.Where(a => a[1] == "attack").ToArray();
            var defend = rows.Where(a => a[1] == "defense").ToArray();
            if (attack.Length == 0 || defend.Length == 0) throw new InvalidDataException("Missing answer pool");
            using var log = new StreamWriter(output);
            log.WriteLine("policy\thero\tlevel\tenemy\tfights\twins\tquestions\tdefenses\tspecials\tchains\tparries\tcounters\tdisarms\tpowers\tmisses\tspent\treturned\toverkill\tcakes\thealed\twater\trefilled\tlost");
#if BALANCE_BASELINE
            string[] policies = { "before" };
#else
            string[] policies = { "basic", "skills", "rewards", "items", "percent", "both" };
#endif
            foreach (string policy in policies)
            foreach (HeroOccupation hero in Enum.GetValues(typeof(HeroOccupation)))
            foreach (int lvl in new[] {1,2,3,4,5,8,10,15})
            for (int idx=0; idx<=17; idx++)
            {
                bool boss = idx == 17;
                var type = boss ? BasicEnemy.Warrior : (BasicEnemy)idx;
                int wins=0, questions=0, defenses=0, specials=0, chains=0, attempts=0, counters=0,
                    disarms=0, powers=0, misses=0, spent=0, returned=0, excess=0, cakes=0, healed=0, water=0, refilled=0, lost=0;
                const int trials=32;
                for(int seed=1; seed<=trials; seed++)
                {
                    var chapter=(BoardChapter)Math.Min(6,lvl-1);
                    var run=new BoardRun(seed,chapter){SimulationLevel=lvl};
                    run.AdjustConstructWorldFear((seed%2==0?2:28)-run.Fear);
                    var special=FearSpecials.Draw(type,new Random(seed));
                    int hp=HeroOccupations.MaxHealth(hero,lvl);
                    int foe=boss?20+2*lvl:Math.Min(lvl>=13?28:lvl>=8?22:99,(type==BasicEnemy.Bowman?10:lvl==1?16:12)+2*(lvl-1));
                    int startHp=wounded?(hp+1)/2:hp;
                    int startFaith=HeroOccupations.MaxFaith(hero,lvl);
                    var b=new TriviaBattle(boss,foe,startHp,wounded?(startFaith+1)/2:startFaith,hero,lvl,special,
                        FearSpecials.Followups(type,special,lvl));
                    b.ConfigureHero(lvl,0,false,0);
                    b.FirstAdvancedSkill=seed%4<2?AdvancedSkill.PressTheAttack:AdvancedSkill.HoldTheLine;
                    b.ConfigureFearRank(boss?FearRank.ChapterBoss:FearRank.Minion);
                    b.AssignFearMoves(type,chapter,seed);
                    b.ArmorUpgrade=lvl>=4?1:0;
                    b.WeaponUpgrade=lvl>=4?1:0;
                    b.RandomIndex=new Random(3000+seed).Next;
                    b.FaithPaid=n=>spent+=n;
                    var offense=new Random(5000+seed);
                    var defense=new Random(6000+seed);
#if !BALANCE_BASELINE
                    b.TrialRewards=policy is "rewards" or "both";
                    b.FixedProvisionTrial=policy=="items";
                    var bag=new TreasureInventory();
                    bag.Configure(lvl,hero);
                    if (policy is "items" or "percent" or "both") bag.GrantGenesisSupplies();
                    var dice=new Random(7000+seed);
#endif
                    b.StartTabletop(true,run,true);
                    bool last=false;
                    for(int turn=0; !b.IsFinished; turn++)
                    {
                        if(turn>=500) throw new Exception($"Stall {hero} {type} {policy} {lvl} {seed}, HP {b.WarriorHealth}/{b.EnemyHealth}, guard {b.TableGuard}");
                        bool incoming=b.EnemyAction;
                        bool power=false;
                        if(incoming)
                        {
                            defenses++;
                            bool heavy=b.TableMove!=FearSpecial.None;
                            if(heavy) specials++;
                            if(heavy && last && !boss) chains++;
                            last=heavy;
#if !BALANCE_BASELINE
                            if(policy!="basic" && (heavy || b.IncomingWeapon>=4) &&
                                (hero!=HeroOccupation.Minister || b.IncomingWeapon>4+b.AttackTrainingBonus) && b.TryPowerDefense()) powers++;
                            else if(policy!="basic" && b.CanTableParry && (b.Disarming || hero==HeroOccupation.ProdigalSon))
                                b.TrySelectTableReaction(TableReaction.Parry);
                            else
#endif
                            if(!b.TryTableClassReaction()) b.TrySelectTableReaction(TableReaction.Block);
                        }
                        else
                        {
#if !BALANCE_BASELINE
                            var item=b.WarriorHealth*2<=hp?Treasure.HearthCake:Treasure.ElijahWater;
                            if ((item==Treasure.HearthCake || (b.Faith==0 && b.WarriorHealth*4>hp*3)) && bag.Count(item)>0)
                            {
                                int oldHp=b.WarriorHealth, oldFaith=b.Faith;
                                if(bag.TryUse(item,b,run,dice.Next(1,5)))
                                {
                                    if(item==Treasure.HearthCake){cakes++; healed+=b.WarriorHealth-oldHp;}
                                    else {water++; refilled+=b.Faith-oldFaith;}
                                    if(!b.EnemyAction) throw new Exception("Item did not consume attack");
                                    continue;
                                }
                            }
                            if(policy!="basic" && b.EnemyHealth>=6)
                                power=b.TryPowerStrike(false) || b.TryPowerStrike(true);
                            if(power) powers++;
#endif
                            if(!power && !b.TryCommitFaith(0)) throw new Exception("No attack");
                        }
                        questions++;
                        var pool=incoming?defend:attack;
                        var rng=incoming?defense:offense;
                        string[] pick;
                        QuestionDifficulty tier;
                        int tries=0;
                        do
                        {
                            if(++tries>1000) throw new Exception("No legal tier in profile");
                            pick=pool[rng.Next(pool.Length)];
                            tier=(QuestionDifficulty)Enum.Parse(typeof(QuestionDifficulty),pick[0]);
                        } while(!b.CanChooseAdvancedTier(tier) || b.LocksTier(tier,QuestionDifficulty.VeryHard));
                        int prior=b.Faith;
                        bool hit=!incoming && pick[2]=="correct" && TableHits((int)tier+1,
#if BALANCE_BASELINE
                            b.TableStrikeBonus,
#else
                            b.HitBonus,
#endif
                            b.TableGuard);
                        if (hit) excess+=Math.Max(0,b.TableBaseDamage(tier)-b.EnemyHealth);
                        if(!incoming && !hit) misses++;
                        b.ResolveTabletop(pick[2]=="correct",tier,run);
                        returned+=Math.Max(0,b.Faith-prior);
                        if(b.LastTableParryAttempt) attempts++;
                        if(b.LastParryCounterTriggered) counters++;
#if !BALANCE_BASELINE
                        if(b.LastDisarmed) disarms++;
#endif
                        if(b.AttackAidPending) b.ResolveAttackAid(true);
                    }
                    if(b.EnemyHealth==0) wins++;
                    lost+=startHp-b.WarriorHealth;
                }
                log.WriteLine(string.Join("\t",policy,hero,lvl,boss?"Boss":type.ToString(),trials,wins,questions,defenses,specials,chains,attempts,counters,disarms,powers,misses,spent,returned,excess,cakes,healed,water,refilled,lost));
            }
        }
    }
}
#endif
