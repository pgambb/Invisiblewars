#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace InvisibleWars
{
    public static class ParryAndAidQA
    {
        public static TriviaBattle CreateAidFixture(bool attack, int faith = 3, int heroLevel = 4,
            AdvancedSkill first = AdvancedSkill.PressTheAttack)
        {
            var run = new BoardRun(888);
            var b = new TriviaBattle(false, 50, 24, faith, HeroOccupation.ProdigalSon, 1);
            b.ConfigureHero(heroLevel, 0, false, 0);
            b.FirstAdvancedSkill = first;
            int initiative = 0;
            b.RandomIndex = faces => faces == 6 ? ((initiative++ % 2 == 0) == attack ? 5 : 0) : 0;
            b.StartTabletop(true, run, true);
            if (attack)
            {
                b.TryCommitFaith(0);
                b.ResolveTabletop(true, QuestionDifficulty.Easy, run);
            }
            else
            {
                b.TableDodge = true;
                b.EnemyStrike = 4;
                b.IncomingWeapon = 6;
                b.OfferAidRescue(false, QuestionDifficulty.Easy);
            }
            return b;
        }

        public static void Run()
        {
            void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
            var run = new BoardRun(889);
            TriviaBattle Incoming(int enemyHealth = 40)
            {
                var b = new TriviaBattle(true, enemyHealth, 24, 0, HeroOccupation.FutureWarrior, 5);
                b.ConfigureHero(5, 0, false, 0);
                b.WeaponUpgrade = 2;
                int initiative = 0;
                b.RandomIndex = sides => sides == 6 ? (initiative++ % 2 == 0 ? 0 : 5) : sides - 1;
                b.StartTabletop(true, run, true);
                b.TableMove = FearSpecial.None;
                b.EnemyStrike = 3; b.IncomingWeapon = 6;
                return b;
            }
            foreach (int level in new[]{1,5,15})
            {
                int Chance(HeroOccupation h) => TriviaBattle.CounterRate(h,level,1,0);
                Check(Chance(HeroOccupation.ProdigalSon) > Chance(HeroOccupation.FutureWarrior) &&
                    Chance(HeroOccupation.FutureWarrior) > Chance(HeroOccupation.Archaeologist) &&
                    Chance(HeroOccupation.Archaeologist) > Chance(HeroOccupation.BibleScholar), "Class ranking");
            }
            foreach(int percentile in new[]{33,34})
            {
                var b=Incoming();
                Check(b.TrySelectTableReaction(TableReaction.Parry),"Melee parry selectable");
                b.RandomIndex = sides => percentile;
                b.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
                Check(b.LastTableParried && b.WarriorHealth==21 && b.LastTableBlockAbsorbed==0,"Armed Parry absorbs three");
                Check(b.LastParryChance==34 && b.LastParryPercentRoll==percentile,"Class and level adjustment");
                Check(b.LastParryCounterTriggered==(percentile<34) && b.EnemyHealth==(percentile<34?36:40),"Strict counter threshold");
                Check(!b.LastTableCritical && !b.AttackAidPending,"No critical or aid chain");
            }
            var failed=Incoming();
            failed.TrySelectTableReaction(TableReaction.Parry);
            failed.RandomIndex=_=>throw new Exception("Failed parry must not roll a counter");
            failed.ResolveTabletop(false,QuestionDifficulty.Easy,run);
            Check(!failed.LastTableParried && failed.WarriorHealth==18,"Wrong answer takes full damage");
            foreach(bool rampart in new[]{false,true})
            {
                var b=Incoming(rampart?40:3); b.TrySelectTableReaction(TableReaction.Parry);
                var dice=new Queue<int>(new[]{3,2}); b.RandomIndex=sides=>sides==4?dice.Dequeue():0;
                if(rampart)
                {
                    typeof(TriviaBattle).GetProperty("RampartHealth",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(b,3);
                    typeof(TriviaBattle).GetProperty("ChargingQuestions",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(b,2);
                }
                b.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
                if(rampart) Check(b.EnemyHealth==39 && b.RampartHealth==0 && b.LastRampartBlock==3,"Parry bypasses charging soak but consumes temporary rampart HP");
                else Check(b.EnemyHealth==0 && b.Turn==BattleTurn.Victory && b.WarriorHealth==21,"Lethal parry ends battle as hero victory");
            }
            var trained=Incoming(); trained.ConfigureHero(13,0,false,0);
            Check(trained.ReactionChance==58 && trained.ParryWeaponDamage==4,"Existing accuracy training and permanent weapon upgrade remain distinct");
            foreach(var move in new[]{FearSpecial.RangingShot,FearSpecial.CriticalShot,FearSpecial.VenomArrow,FearSpecial.RainingArrows,FearSpecial.HailOfStones,FearSpecial.ChainSnare})
            {
                var b=Incoming(); b.TableMove=move;
                Check(!b.CanTableDodge && !b.CanTableParry && b.CanTableBlock,"Projectile legal responses");
                Check(!b.TrySelectTableReaction(TableReaction.Dodge) && !b.TrySelectTableReaction(TableReaction.Parry),"Projectile rejects illegal selections");
                b.TableDodge=true; // Simulate a stale selection or direct Construct fixture assignment.
                b.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
                Check(!b.LastTableDodged && !b.LastTableParried && b.WarriorHealth==22 && b.LastTableBlockAbsorbed==4,"Resolution enforces projectile restriction with free Block fallback");
            }
            var bow=Incoming(); bow.EnemyUsesRangedWeapon=true;
            Check(!bow.CanTableDodge && !bow.CanTableParry,"Ordinary bow strike is ranged without a Fear move");
            bow.TableMove=FearSpecial.VeilOfConfusion;
            Check(!bow.CanTableDodge && !bow.CanTableParry,"Question disruption retains the underlying weapon category");
            var area=Incoming(); area.TableMove=FearSpecial.LightningStorm;
            Check(area.CanTableDodge && !area.CanTableParry,"Area hazard is not melee parry");
            var stale=Incoming(); stale.TrySelectTableReaction(TableReaction.Parry); stale.TableMove=FearSpecial.RangingShot;
            stale.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
            Check(!stale.LastTableParryAttempt && stale.LastTableBlockAbsorbed==4,"Stale parry falls back to legal Block");
            foreach(bool resisted in new[]{false,true})
            {
                var b=new TriviaBattle(false,40,24,8,HeroOccupation.BibleScholar,4);
                b.ConfigureHero(4,0,false,0); int initiative=0;
                b.RandomIndex=sides=>sides==6?(initiative++%2==0?0:5):sides==100 && resisted?99:0;
                b.StartTabletop(true,run,true); b.EnemyUsesRangedWeapon=true; b.TableMove=FearSpecial.RangingShot;
                Check(b.TryTableClassReaction() && !b.TableDodge && !b.TableParry,"Rebuke cannot grant projectile Dodge on success or resistance");
            }

            foreach(bool attack in new[]{false,true})
            foreach(bool upgraded in new[]{false,true})
            {
                var b=CreateAidFixture(attack); int hp=b.WarriorHealth, enemy=b.EnemyHealth, paid=0;
                b.FaithPaid=n=>paid+=n;
                var order=attack?AdvancedSkill.PressTheAttack:AdvancedSkill.HoldTheLine;
                Check(b.CanAddAidOrder(order,attack) && !b.CanCallAid && !b.CanGiveOrder(order),"Passive context owns orders, legacy active path disabled");
                Check(!b.CanAddAidOrder(attack?AdvancedSkill.HoldTheLine:AdvancedSkill.PressTheAttack,attack),"Opposite-context order is unavailable");
                if(attack)
                {
                    b.RandomIndex=sides=>sides-1;
                    b.ResolveAttackAid(true,upgraded?order:AdvancedSkill.None);
                    Check(enemy-b.EnemyHealth==b.AllyDamage+(upgraded?1:0),"Press the Attack adds one ally damage");
                    Check(b.ResolveAttackAid(true,order)=="","Repeated ally acceptance is inert");
                }
                else
                {
                    Check(b.AcceptAidRescue(upgraded?order:AdvancedSkill.None) && !b.AcceptAidRescue(order),"Rescue accepts once");
                    b.ResolveTabletop(false,QuestionDifficulty.Easy,run);
                    Check(b.LastAllyBlock==b.AllyShield+(upgraded?1:0) && hp-b.WarriorHealth==6-b.LastAllyBlock,"Hold the Line adds one rescue shield");
                }
                Check(paid==(upgraded?2:1) && b.Faith==3-paid,"Atomic base/order total cost");
                var decline=CreateAidFixture(attack); paid=0; decline.FaithPaid=n=>paid+=n;
                if(attack) decline.ResolveAttackAid(false); else decline.DeclineAidRescue();
                Check(paid==0 && !decline.AttackAidPending && !decline.RescueAidPending,"Decline clears pending offer without cost");
                var poor=CreateAidFixture(attack,1);
                Check(!poor.CanAddAidOrder(order,attack),"One Faith offers base aid only");
                if(attack) poor.ResolveAttackAid(true,order); else Check(!poor.AcceptAidRescue(order),"Insufficient order rejected");
                Check(poor.Faith==1 && (attack?poor.AttackAidPending:poor.RescueAidPending),"Invalid upgrade leaves base offer and Faith intact");
                var locked=CreateAidFixture(attack);
                typeof(TriviaBattle).GetProperty("LockedFaithAbility").SetValue(locked,AdvancedSkills.Name(order));
                Check(!locked.CanAddAidOrder(order,attack),"Locked order not offered");
                var unlearned=CreateAidFixture(attack,3,4,AdvancedSkill.None);
                Check(!unlearned.CanAddAidOrder(order,attack),"Unlearned order not offered");
            }
            TriviaBattle Archer(int level=4, int faith=3, int temporary=0)
            {
                var b=new TriviaBattle(false,40,24,faith,HeroOccupation.ProdigalSon,2);
                b.ConfigureHero(level,0,false,temporary);
                b.FirstAdvancedSkill=AdvancedSkill.HoldTheLine;
                int initiative=0;
                b.RandomIndex=sides=>sides==6 && initiative++%2==1 ? 5 : 0;
                b.StartTabletop(true,run,true);
                b.EnemyUsesRangedWeapon=true;
                b.TableMove=FearSpecial.RangingShot;
                b.IncomingWeapon=6;
                Check(b.TrySelectTableReaction(TableReaction.Block) && !b.CanTableDodge,"Archer requires Block");
                return b;
            }
            foreach(int level in new[]{1,15})
            foreach(QuestionDifficulty tier in Enum.GetValues(typeof(QuestionDifficulty)))
            {
                int baseline=level==1 ? 15 : 35;
                int chance=baseline+new[]{5,10,20,30}[(int)tier];
                for(int roll=1;roll<=100;roll++)
                {
                    var b=Archer(level);
                    b.RandomIndex=sides=>roll-1;
                    Check(b.CallChance==baseline && b.OfferAidRescue(true,tier)==(roll<=chance),"Block aid percentile "+roll+" at "+level+" "+tier);
                    Check(!b.OfferAidRescue(true,tier) && b.Faith==3,"One roll, no upfront payment");
                }
            }
            foreach(bool upgrade in new[]{false,true})
            {
                var b=Archer();
                Check(b.OfferAidRescue(true,QuestionDifficulty.Hard),"Partial block rescue");
                Check(b.AcceptAidRescue(upgrade?AdvancedSkill.HoldTheLine:AdvancedSkill.None) && !b.AcceptAidRescue(),"Pay once");
                b.ResolveTabletop(true,QuestionDifficulty.Hard,run);
                Check(b.LastTableBearer && b.LastAllyBlock==2 && b.Faith==(upgrade?1:2)
                    && b.WarriorHealth==24-2+b.LastAllyBlock,"Archer mitigation and payment");
            }
            var prepaid=Archer();
            Check(prepaid.TryTableClassReaction() && !prepaid.OfferAidRescue(true,QuestionDifficulty.Hard),"No double guardian");
            var armor=Archer(); armor.ArmorUpgrade=6;
            Check(!armor.OfferAidRescue(true,QuestionDifficulty.Easy) && !Archer(temporary:6).OfferAidRescue(true,QuestionDifficulty.Easy)
                && !Archer(faith:0).OfferAidRescue(true,QuestionDifficulty.Easy) && !Archer().OfferAidRescue(false,QuestionDifficulty.Hard),"No wasted Block prompts");
            Debug.Log("PASS Archer aid: 800 percentile checks, protection, spending and exclusions");
            var low=CreateAidFixture(false,3,2,AdvancedSkill.PressTheAttack);
            Check(!low.CanAddAidOrder(AdvancedSkill.HoldTheLine,false),"Second order respects level-four unlock");
            Debug.Log("PASS ParryAndAidQA: class and level chance boundaries, melee/projectile legality, stale selection, failed parry, soak bypass, passive aid contexts, orders/unlocks/locks/costs/declines/repeated acceptance.");
        }
    }
}
#endif
