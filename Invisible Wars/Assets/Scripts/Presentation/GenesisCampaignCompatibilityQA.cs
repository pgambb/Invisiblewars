#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace InvisibleWars
{
    public static class GenesisCampaignCompatibilityQA
    {
        public static void PrepareResumeFixture()
        {
            var save=new CampaignCheckpoint {version=9,id=Guid.NewGuid().ToString("N"),name="Legacy map resume QA",chapter="Genesis",
                occupation=HeroOccupation.FutureWarrior.ToString(),health=HeroOccupations.MaxHealth(HeroOccupation.FutureWarrior,1)-3,
                faith=2,encounterSeed=90210,inventory=Array.Empty<CampaignCheckpoint.ItemStack>(),usedQuestions=Array.Empty<string>()};
            string folder=Path.GetFullPath("../work/genesis-save-compatibility/resume-"+save.id);
            var store=new CampaignSaveStore(folder);store.Write(save);
            save=store.List(out bool skipped).Single();Require(!skipped,"Resume fixture unreadable");
            Require(save.TryRead(out _,out var hero,out var items),"Legacy resume fixture rejected");
            var type=typeof(BoardPrototypeController);var flags=BindingFlags.Static|BindingFlags.NonPublic;
            var entry=type.GetMethod("EntryFromCheckpoint",flags).Invoke(null,new object[]{save,hero,items});
            type.GetField("nextChapterEntry",flags).SetValue(null,entry);type.GetField("resumeCheckpoint",flags).SetValue(null,true);
        }
        public static void VerifyResumedScene(BoardPrototypeController controller)
        {
            object Value(string name)=>typeof(BoardPrototypeController).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(controller);
            Require((HeroOccupation)Value("occupation")==HeroOccupation.FutureWarrior,"Resumed hero changed");
            Require((int)Value("warriorHealth")==HeroOccupations.MaxHealth(HeroOccupation.FutureWarrior,1)-3&&(int)Value("warriorFaith")==2,"Resumed health/Faith changed");
            Require((int)Value("encounterSeed")==90210,"Resumed encounter seed changed");
            var run=(BoardRun)Value("run");Require(run.Position==BoardSpace.Start&&run.Chapter==BoardChapter.Genesis,"Resumed board changed");
            Require(controller.GetComponent<AdventureScenery>().Count==38,"Resumed scene missed new scenery");
            Debug.Log("GenesisLegacyResume PASS: version 9 checkpoint loaded into campaign scene with hero, HP, Faith, encounter seed, board start and new scenery intact.");
        }
        public static void Run()
        {
            string root=Path.GetFullPath("../work/genesis-save-compatibility/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,8));
            Directory.CreateDirectory(root);
            string source=Path.Combine(Application.persistentDataPath,"CampaignSaves");
            string copies=Path.Combine(root,"copies");Directory.CreateDirectory(copies);
            var originals=new Dictionary<string,byte[]>();
            if(Directory.Exists(source))foreach(var file in Directory.EnumerateFiles(source,"*.json"))
            {
                var bytes=File.ReadAllBytes(file);originals.Add(file,bytes);
                File.WriteAllBytes(Path.Combine(copies,Path.GetFileName(file)),bytes);
            }
            var restored=new CampaignSaveStore(copies).List(out bool skipped);
            Require(!skipped,"One or more copied player checkpoints failed the current reader; originals untouched");
            foreach(var checkpoint in restored)CheckEntry(checkpoint);
            var syntheticStore=new CampaignSaveStore(Path.Combine(root,"synthetic"));int synthetic=0;
            foreach(HeroOccupation hero in Enum.GetValues(typeof(HeroOccupation)))
                for(int version=1;version<=CampaignCheckpoint.CurrentVersion;version++)
                {
                    var checkpoint=new CampaignCheckpoint { version=version,id=Guid.NewGuid().ToString("N"),name="Map compatibility fixture",
                        chapter="Genesis",occupation=hero.ToString(),health=HeroOccupations.MaxHealth(hero,1),faith=HeroOccupations.MaxFaith(hero,1),
                        encounterSeed=9876+version,inventory=Array.Empty<CampaignCheckpoint.ItemStack>(),usedQuestions=Array.Empty<string>() };
                    CheckEntry(checkpoint);syntheticStore.Write(checkpoint);synthetic++;
                }
            Require(syntheticStore.List(out skipped).Count==synthetic&&!skipped,"Synthetic checkpoint round-trip failed");
            foreach(var original in originals)Require(original.Value.SequenceEqual(File.ReadAllBytes(original.Key)),"Source save changed during read-only test");

            AltarSiegeQA.CheckStationaryFieldActions();
            int chests=0,steps=0,idolSteps=0;
            for(int seed=1;seed<=32;seed++)
            {
                var run=new BoardRun(seed);foreach(var enemy in run.Encounters.All)enemy.Defeat();
                foreach(var chest in run.ChestSpaces)
                {
                    Walk(run,chest);Require(run.EdenChestAvailable&&run.TryOpenEdenChest(),"Chest unavailable after legal arrival");
                    Require(run.ChestOpened(chest)&&!run.TryOpenEdenChest(),"Chest can be claimed twice");chests++;
                }
                Walk(run,BoardSpace.Inn);Require(run.Position==BoardSpace.Inn,"Inn arrival");
                Walk(run,BoardSpace.Boss);Require(run.Finished&&run.EdenSeen.Contains(BoardSpace.Boss),"Final encounter location not reached/revealed");
                var idolRun=new BoardRun(seed);Require(idolRun.Idol.RaiseForPlaytest(idolRun),"Idol fixture activation");
                for(int phase=0;phase<24&&idolRun.Idol.NextSpace.HasValue;phase++)
                {
                    var before=idolRun.Idol.Bearer.Space;var next=idolRun.Idol.NextSpace.Value;
                    Require(BoardRun.Roads(BoardChapter.Genesis)[(int)before].Contains(next),"Idol left physical road");
                    idolRun.Idol.Travel(idolRun,true);Require(idolRun.Idol.Bearer.Space==next,"Idol failed to reach advertised space");idolSteps++;
                }
                idolRun.Idol.Shatter();Require(!idolRun.Idol.Standing&&idolRun.Idol.NextSpace==null,"Idol removal left active destination");
            }
            var summary=$"GenesisCampaignCompatibilityQA PASS: {restored.Count} copied player saves, {synthetic} synthetic checkpoints (versions 1-{CampaignCheckpoint.CurrentVersion}, every hero), source bytes unchanged; 32 board scenarios, {chests} one-time chest claims, {steps} legal movement steps, {idolSteps} idol road steps; inn/final-site arrival and stationary altar regressions. No combat victory or cinematic completion claim.";
            File.WriteAllText(Path.Combine(root,"result.txt"),summary);Debug.Log(summary);Debug.Log("Isolated evidence: "+root);

            void Walk(BoardRun run,BoardSpace destination)
            {
                int limit=100;
                while(run.Position!=destination&&limit-->0)
                {
                    var distances=BoardRun.EdenDistances(destination);
                    var next=run.TravelOptions.First(p=>distances[(int)p]<distances[(int)run.Position]);
                    Require(run.TryRoll(1,true)&&run.TryChooseRoute(next)&&run.TryStep(out var arrived,true)&&arrived==next,"Legal scenario movement failed");
                    run.FinishMovement();steps++;
                }
                Require(run.Position==destination,"Scenario route did not terminate");
            }
        }
        static void CheckEntry(CampaignCheckpoint checkpoint)
        {
            Require(checkpoint.TryRead(out var board,out var hero,out var inventory),"Checkpoint rejected: version "+checkpoint.version);
            var method=typeof(BoardPrototypeController).GetMethod("EntryFromCheckpoint",BindingFlags.Static|BindingFlags.NonPublic);
            var entry=method.Invoke(null,new object[]{checkpoint,hero,inventory});
            object Value(string field)=>entry.GetType().GetField(field).GetValue(entry);
            Require((int)Value("Health")==checkpoint.health&&(int)Value("Faith")==checkpoint.faith&&(int)Value("Score")==checkpoint.score,"Checkpoint stats changed on entry");
            Require((int)Value("EncounterSeed")==checkpoint.encounterSeed&&(HeroOccupation)Value("Occupation")==hero,"Checkpoint seed/hero changed on entry");
            var run=new BoardRun(checkpoint.encounterSeed,board,checkpoint.score);
            Require(run.Position==BoardSpace.Start,"Board-start checkpoint changed its starting location");
        }
        static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
    }
}
#endif
