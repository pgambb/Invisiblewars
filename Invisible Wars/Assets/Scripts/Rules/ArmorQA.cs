#if UNITY_EDITOR
using System;
using UnityEngine;
using R = InvisibleWars.ChestResistance;
using H = InvisibleWars.HeroOccupation;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        static void CompareArmorDurability()
        {
            // Replicate the old +2 HP budget using four initial wear. No trait,
            // repair or equipment change can otherwise distinguish the two arms.
            const int trials=128;
            foreach (var plan in new[]{JacobPlan.Cleave, JacobPlan.Rebuke, JacobPlan.Trap})
            {
                var baseline=new[]{new JacobTotals(),new JacobTotals()};
                var trial=new[]{new JacobTotals(),new JacobTotals()};
                int better=0, worse=0;
                for (int seed=1; seed<=trials; seed++)
                {
                    int old=JacobSequence(plan,16,seed,true,baseline);
                    int current=JacobSequence(plan,GearPiece.Durability(2),seed,true,trial);
                    if (current>old) better++;
                    if (current<old) worse++;
                }
                Debug.Log($"Armor matched {plan} n={trials} first wins {baseline[0].Wins}/{trial[0].Wins}, " +
                    $"two wins {baseline[1].Wins}/{trial[1].Wins}, first questions {baseline[0].Questions}/{trial[0].Questions}, " +
                    $"first armor remaining among wins {baseline[0].Armor}/{trial[0].Armor}, improved {better}, worse {worse}");
            }
        }

        public static void ArmorQA()
        {
            static void Check(bool ok, string reason)
            {
                if (!ok) throw new InvalidOperationException("Armor QA " + reason);
            }
            static int NoRoll() => throw new Exception("Unexpected armor roll");
            int[] hp = { 10, 15, 20, 26, 32 }, reinforced = { 13, 19, 25, 33, 40 };
            for (int rank = 0; rank < hp.Length; rank++)
            {
                var body = new GearPiece { rank=rank };
                Check(body.HP == hp[rank], "durability");
                for (int j=0; j<hp[rank]; j++)
                    Check(body.Absorb(3,R.None,NoRoll)==1, "ordinary wear");
                Check(body.HP==0 && body.Absorb(4,R.Burn,NoRoll)==0, "broken");
                body = new GearPiece { rank=rank, resistance=R.Reinforced };
                Check(body.HP==reinforced[rank], "reinforced");
                foreach (R property in Enum.GetValues(typeof(R)))
                {
                    body = new GearPiece { rank=rank, resistance=property, wear=3 };
                    var gear = new HeroGear(0,0,0).Equip(body);
                    Check(gear.IsValid(1) && gear.Worn(false).Equals(body), "equip " + property);
                    Check(body.Protection(3,R.None)==1 && body.Protection(3,R.Burn)==
                        (property==R.Burn?2:property==R.Poison?0:1) && body.Protection(3,R.Poison)==
                        (property==R.Poison?2:property==R.Burn?0:1), "protection " + property);
                    var saved = JsonUtility.FromJson<GearStorage>(JsonUtility.ToJson(gear.Storage));
                    Check(gear.WithStorage(saved).Worn(false).Equals(body),"trait round-trip");
                }
                for(int version=1; version<=10; version++)
                {
                    int old=8+4*rank;
                    var broken=new GearPiece {rank=rank,wear=old,resistance=R.Poison};
                    var storage=new GearStorage {armorWear=old,reserveWear=8,chestResistance=R.Burn,
                        vault=new[]{broken,new GearPiece{rank=rank,wear=old-1},new GearPiece{weapon=true,rank=4}}};
                    storage.Put(0,broken);
                    storage.Put(7,broken);
                    var checkpoint=new CampaignCheckpoint {version=version,id=Guid.NewGuid().ToString("N"),
                        name="Armor trial",chapter="Genesis",occupation=H.Minister.ToString(),health=5,faith=1,
                        armorUpgrade=rank,gearStorage=storage,inventory=Array.Empty<CampaignCheckpoint.ItemStack>(),
                        usedQuestions=Array.Empty<string>()};
                    Check(checkpoint.TryRead(out _,out _,out _) && checkpoint.TryRead(out _,out _,out _),"legacy checkpoint "+version);
                    var copy=JsonUtility.FromJson<CampaignCheckpoint>(JsonUtility.ToJson(checkpoint));
                    Check(copy.TryRead(out _,out _,out _),"reload");
                    var g=new HeroGear(0,rank,0,default,copy.gearStorage);
                    Check(g.Worn(false).HP==0 && g.Storage.chestResistance==R.Burn && g.WithStarter(false).Worn(false).HP==0
                        && g.Storage.parcel.HP==0 && g.Storage.At(7).Value.HP==0 && g.SpareArmorSlot()==-1
                        && g.Storage.vault[0].HP==0 && g.Storage.vault[1].wear==old-1 && g.Storage.vault[2].weapon
                        && g.Storage.vault[0].resistance==R.Poison, "migration locations");
                    Check(storage.At(7).Value.wear==old && storage.vault[0].wear==old,"checkpoint isolation");
                    var repaired=g.WithWear(g.Storage.armorWear-2).SwapParcel();
                    Check(repaired.Worn(false).HP==0 && repaired.Storage.parcel.HP==2 && repaired.SpareArmorSlot()==0,"repair and swap");
                }
            }
            var invalid = new GearStorage { armorWear=9 };
            Check(!invalid.UpgradeDurability(0),"invalid old wear");
            for (int roll=0; roll<100; roll++)
            {
                var tempered=new GearPiece { resistance=R.Tempered };
                var heavy=new GearPiece { resistance=R.Heavy };
                Check(tempered.Absorb(3,R.None,()=>roll)==1 && tempered.wear==(roll<25?0:1),"tempered");
                Check(heavy.Absorb(3,R.None,()=>roll)==(roll<25?2:1) && heavy.wear==(roll<25?2:1),"heavy");
                heavy.wear=heavy.MaxHP-1;
                Check(heavy.Absorb(4,R.Burn,NoRoll)==1 && heavy.HP==0,"last durability");
            }
            Tactical Fight(R property,int wear=0) => new(H.ProdigalSon,5,0,
                new[]{new Tactical.Spec(BasicEnemy.FutureThug,1)},0,17,new Tactical.Balance(),resistance:property,armorWear:wear);
            var t=Fight(R.Blessed,5);
            t.ArmorPhase(true,true,true);
            t.ArmorPhase(false,true,true);
            Check(t.BlessedRounds==1,"automatic round ignored");
            t.ArmorPhase(true,false,false);
            t.ArmorPhase(true,true,true);
            Check(t.BlessedRounds==0,"miss");
            for(int i=0;i<3;i++)t.ArmorPhase(true,true,true);
            t.ArmorPhase(true,true,false);
            Check(t.Armor.wear==5,"no early repair");
            t.ArmorPhase(false,true,true);
            Check(t.Armor.wear==4 && t.BlessedRounds==0,"blessed");
            t.Armor.wear=t.Armor.MaxHP;
            for(int i=0;i<4;i++)t.ArmorPhase(true,true,true);
            Check(t.Armor.HP==0,"no revival");
            t=Fight(R.Lightweight,9);
            var order=t.Initiative;
            Check(order.Net==2 && !Fight(R.Lightweight,10).Initiative.Lightweight,"opening quickened");
            order.BankHaste();
            Check(order.Net==1,"haste");
            order.BankParry(4);
            order.RecordAnswer(true,false,14,15);
            Check(order.Net==2,"stack cap");
            t.AbsorbArmor(2,R.None);
            Check(!order.Lightweight && order.NextRoll==5,"break without reroll");
            order.BankLog();
            int die=0;
            order.BeginRound(5,()=>++die==1?1:6,true);
            Check(order.LogWon && order.HeroFirst,"log priority");
            CompareArmorDurability();
            Debug.Log("Armor PASS five ranks, seven traits, 50 legacy checkpoints, reload, inventory, vault, starter, repair, swaps, stacking and log priority");
        }
    }
}
#endif
