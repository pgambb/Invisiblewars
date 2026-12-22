#if UNITY_EDITOR
using System;
using UnityEngine;

namespace InvisibleWars
{
    public static class BasicBlockQA
    {
        public static void Run()
        {
            void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
            var run = new BoardRun(771);
            TriviaBattle Incoming(HeroOccupation hero, int faith = 0, int armor = 0, int temporary = 0)
            {
                var b = new TriviaBattle(false, 40, 24, faith, hero, 4);
                b.ConfigureHero(4, 0, false, temporary);
                b.ArmorUpgrade = armor;
                int initiative = 0;
                b.RandomIndex = sides => sides == 6 ? (initiative++ % 2 == 0 ? 0 : 5) : sides - 1;
                b.StartTabletop(true, run, true);
                b.EnemyStrike = 3;
                b.IncomingWeapon = 6;
                b.TableDodge = false;
                return b;
            }
            foreach (var hero in new[] { HeroOccupation.FutureWarrior, HeroOccupation.BibleScholar,
                HeroOccupation.Archaeologist, HeroOccupation.Minister, HeroOccupation.ProdigalSon })
            foreach (bool correct in new[] { false, true })
            foreach (int tier in new[] { 1, 2, 3, 4 })
            foreach (int armor in new[] { 0, 2 })
            foreach (int temporary in new[] { 0, 2 })
            {
                var b = Incoming(hero, armor: armor, temporary: temporary);
                int payments = 0; b.FaithPaid = amount => payments += amount;
                Check(b.CanTableBlock && b.CommitTableDefense() && b.CommitTableDefense(), hero + " can choose free Block repeatedly before opening a question");
                int preview = b.PreviewTableLoss(tier, false);
                int capacity = hero == HeroOccupation.FutureWarrior ? 3 : hero == HeroOccupation.Minister ? 0 : hero == HeroOccupation.Archaeologist ? 2 : 1;
                b.ResolveTabletop(correct, (QuestionDifficulty)(tier - 1), run);
                int caught = b.LastTableBlockAbsorbed;
                Check(correct && capacity > 0 ? caught >= 1 && caught <= capacity : caught == 0, hero + " correct-only capped protection");
                Check(payments == 0 && b.Faith == 0 && !b.LastTableBearer, hero + " no hidden Faith cost or free guardian");
                Check(24 - b.WarriorHealth == Math.Max(0, 6 - caught - armor - temporary), hero + " Block, armor, then temporary HP");
                if(correct) Check(24 - b.WarriorHealth == Math.Max(0, preview - temporary), hero + " preview equals resolved damage");
                Check(!b.LastTableAvoided, "Six-damage hit exceeds every baseline capacity");
            }
            var knight = Incoming(HeroOccupation.FutureWarrior);
            var scholar = Incoming(HeroOccupation.BibleScholar);
            Check(knight.PreviewTableLoss(4,false) < scholar.PreviewTableLoss(4,false), "Shield protects more than staff");
            var guardian = Incoming(HeroOccupation.ProdigalSon,1);
            int paid = 0; guardian.FaithPaid = n => paid += n;
            Check(guardian.TryTableClassReaction() && !guardian.TryTableClassReaction() && guardian.Faith == 0 && paid == 1, "Guardian explicitly pays exactly once");
            Check(guardian.CommitTableDefense() && paid == 1, "Question commitment does not charge guardian again");
            guardian.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
            Check(guardian.LastTableBearer && guardian.LastAllyBlock == guardian.AllyShield && guardian.LastTableBlockAbsorbed == 1 + guardian.AllyShield, "Guardian supplements basic guard");
            var failed = Incoming(HeroOccupation.ProdigalSon,1);
            failed.TryTableClassReaction();
            string result = failed.ResolveTabletop(false,QuestionDifficulty.Easy,run);
            Check(failed.LastTableBlockAbsorbed==0 && !failed.LastTableBearer && result.Contains("spent 1 Faith"), "Failed paid guardian reports real upfront cost, no block");
            var counter = Incoming(HeroOccupation.ProdigalSon);
            Check(counter.TakeStrikeToCounter(out _) && counter.WarriorHealth==18 && counter.LastTableBlockAbsorbed==0, "Counter receives no free Block");
            var dodge = Incoming(HeroOccupation.BibleScholar);
            dodge.TableDodge=true;
            dodge.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
            Check(dodge.LastTableAvoided && dodge.LastTableBlockAbsorbed==0 && dodge.WarriorHealth==24,"Dodge remains separate from block contact");
            foreach(string clip in new[]{"StaffBlock","BracedGuard","KnightBrace","MinisterWard","FieldSlab","BearerGuard"})
                Check(Resources.Load<AudioClip>("PrototypeAudio/"+clip)!=null,"Block audio exists: "+clip);
            Debug.Log("PASS BasicBlockQA: all five heroes, correct/wrong, all tiers, armor/temporary HP, previews, free blocks and Minister take-hit fallback, explicit paid guardian, counter/dodge isolation, and audio resources.");
        }
    }
}
#endif
