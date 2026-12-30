#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEngine;
using T=InvisibleWars.TriviaBattle.Tactical;
namespace InvisibleWars {
public static class WatchCheck {
 static void TestCharging(){
  for(int level=1;level<=15;level++){
   var t=new T(HeroOccupation.Watchman,level,BoardChapter.Genesis,new[]{new T.Spec(BasicEnemy.Warrior,1),new T.Spec(BasicEnemy.Warrior,1)},1,105,new T.Balance(),hp:HeroOccupations.MaxHealth(HeroOccupation.Watchman,level),faith:5);
   t.EnterAtHealth();t.Connect(null,new BoardRun(105,BoardChapter.Genesis));t.InitWatch(t.Book,105);
   int cap=100*(3+(level-1)/4),holds=0;
   bool released=false;
   for(int step=0;step<90&&!t.Finished;step++){
    t.PrepareBook();t.Pick();
    bool ask=t.NeedQuestion,def=t.Defense;
    int bank=t.Bank,q=t.Questions,faith=t.Faith,links=t.Conviction;
    if(ask&&!def){
     var hold=t.Menu().Single(c=>c.id=="Hold");
     if(released){
      if(!hold.legal||t.chainOnly||t.heldLast)throw new Exception("Hold did not reopen");
      break;
     }
     if(bank<cap){
      if(!hold.legal||hold.title!="Hold Ground")throw new Exception("Early Hold lock "+level+" "+bank);
      t.Play("Hold",1,true,true,true);t.Book.SyncFormation(t);
      if(t.Bank!=bank||t.Questions!=q||t.Faith!=faith||t.chainOnly!=(holds>0))throw new Exception("Hold cost");
      holds++;continue;
     }
     if(hold.legal||holds<2)throw new Exception("Hold cap check");
    }
    if(ask)t.SetQuestion(def?T.Skill.Block:T.Skill.Attack);
    var shot=t.Play(!ask?"Next":def?"Block":"Hook",4,true,true,true);
    t.Book.SyncFormation(t,ask);
    if(ask&&def&&holds>=2&&!released&&(t.Faith!=faith||t.Conviction!=links))throw new Exception("Repeat income");
    if(ask&&!def&&shot.landed){
     if(shot.spent*100!=cap||t.heldLast||t.chainOnly)throw new Exception("Charge release");
     released=true;
    }
    if(!t.Finished)t.Next();
   }
   if(!released)throw new Exception("Failed to fill and release L"+level+" bank="+t.Bank+" holds="+holds+" hp="+t.Hero.HP);
   Debug.Log("WATCH held "+holds+" times and released "+cap/100+" at L"+level);
  }
 }
 public static void VerifyCombatRefinements()=>T.VerifyWatchCasts();
 public static void Verify(){
  TriviaBattle.JudgmentQA();
  TestCharging();
  T.VerifyBurdenSoak();
  var h=HeroOccupation.Watchman;
  if(HeroOccupations.MaxFaith(h,15)!=30||HeroOccupations.MaxHealth(h,15)!=59)throw new Exception("Watchman growth");
  string dir=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"../../work/WatchmanQA/Checkpoints",Guid.NewGuid().ToString("N")));
  foreach(HeroOccupation hero in Enum.GetValues(typeof(HeroOccupation))){
   var store=new CampaignSaveStore(System.IO.Path.Combine(dir,hero.ToString()));
   int f=hero==h?5:hero==HeroOccupation.Psalmist?6:1;
   for(int version=1;version<=CampaignCheckpoint.CurrentVersion;version++){
    var save=new CampaignCheckpoint{version=version,id=Guid.NewGuid().ToString("N"),name="Synthetic",chapter="Genesis",occupation=hero.ToString(),health=HeroOccupations.MaxHealth(hero),faith=f,encounterSeed=124,inventory=Array.Empty<CampaignCheckpoint.ItemStack>(),usedQuestions=Array.Empty<string>()};
    store.Write(save);
   }
   var saves=store.List(out bool skipped);
   if(skipped||saves.Count!=CampaignCheckpoint.CurrentVersion||saves.Any(save=>!save.TryRead(out _,out var who,out _)||who!=hero||save.faith!=f))throw new Exception("Save round trip "+hero);
  }
  Debug.Log("Private checkpoint round trip passed for 7 heroes, "+CampaignCheckpoint.CurrentVersion+" versions");
  int casts=0;
  for(int i=0;i<150;i++){
   int l=i%15+1;
   var t=new T(h,l,BoardChapter.Genesis,new[]{new T.Spec(BasicEnemy.Warrior,l),new T.Spec(BasicEnemy.Bowman,l)},1,234+i,new T.Balance(),hp:HeroOccupations.MaxHealth(h,l),faith:HeroOccupations.MaxFaith(h,l));
   t.EnterAtHealth();t.Connect(null,new BoardRun(234+i,BoardChapter.Genesis));t.InitWatch(t.Book,234+i);
   var rng=new System.Random(i+4);
   for(int round=0;round<100&&!t.Finished;round++){
    t.PrepareBook();t.Pick();
    var opts=t.Menu().Where(x=>x.legal).ToArray();
    var choice=opts[rng.Next(opts.Length)];
    if(choice.free||choice.id=="Hold"){t.Play(choice.id,1,true);t.Book.SyncFormation(t);continue;}
    bool asked=t.NeedQuestion;
    if(asked)t.SetQuestion(!t.Defense?T.Skill.Attack:choice.id=="Dodge"?T.Skill.Dodge:T.Skill.Block);
    var shot=t.Play(choice.id,rng.Next(1,5),rng.Next(5)!=0,true,true);
    t.Book.SyncFormation(t,asked);casts++;
    if(t.Faith!=t.Book.Faith||t.Hero.HP!=t.Book.WarriorHealth||t.Faith>t.MaxFaith)throw new Exception("Book sync");
    if(!t.Finished)t.Next();
   }
   if(!t.Finished)throw new Exception("Unfinished "+i);
  }
  Debug.Log("Watchman connected campaign checks passed 150 fights / "+casts+" combat actions");
 }
}

public sealed partial class TriviaBattle
{
    internal sealed partial class Tactical
    {
        internal static void VerifyWatchCasts()
        {
            static Tactical Fight(int count,int rank,int links,int seed,int level=9)
            {
                var group=Enumerable.Range(0,count)
                    .Select(i=>new Spec(BasicEnemy.Warrior,level,i==0?rank:0)).ToArray();
                var t=new Tactical(HeroOccupation.Watchman,level,BoardChapter.Genesis,group,2,seed,new Balance());
                t.Connect(null,new BoardRun(seed,BoardChapter.Genesis));
                t.InitWatch(t.Book,seed);
                t.Defense=false;
                t.First=t.NeedQuestion=true;
                t.w.links=links;
                foreach(var foe in t.Foes)
                {
                    foe.HP=foe.Max=40;
                    foe.Soak=foe.WardTier=foe.Stun=0;
                    foe.ProtectedBy=null;
                    foe.Evade=foe.StunPose=foe.NeedsCleanse=foe.Prepared=false;
                    foe.Done=true;
                    foe.Plan=Move.Hold;
                }
                t.Pick(0);
                return t;
            }

            static void Check(bool valid,string issue)
            {
                if(!valid)throw new Exception("Watchman cast: "+issue);
            }

            int tested=0,stuns=0,resisted=0;
            for(int count=1;count<=4;count++)
            for(int tier=1;tier<=4;tier++)
            for(int links=0;links<=5;links++)
            for(int rank=0;rank<=3;rank++)
            foreach(bool correct in new[]{false,true})
            {
                var t=Fight(count,rank,links,105+7*tested++);
                int strike=t.Strike(tier,Skill.Attack);
                foreach(var foe in t.Foes)foe.Guard=strike;
                if(links>=3)t.Focus.Guard++;
                int cost=t.Menu().Single(choice=>choice.id=="Ball").price;
                int faith=t.Faith,spent=t.Spent,recovered=t.Recovered,questions=t.Questions;
                var targetOdds=t.Foes.ToDictionary(foe=>foe,foe=>t.BallStunChance(foe,tier));
                var roll=new System.Random(271+tested);
                var expectedStun=t.Foes.ToDictionary(foe=>foe,foe=>correct&&targetOdds[foe]>0&&roll.Next(100)<targetOdds[foe]);
                t.w.roll=new System.Random(271+tested);
                t.SetQuestion(Skill.Attack);
                var shot=t.Play("Ball",tier,correct,campaign:true);
                Check(cost==6&&t.Spent-spent==6&&t.Recovered-recovered==(correct?tier-1:0)&&
                    t.Faith==faith-6+(correct?tier-1:0)&&t.Questions==questions+1&&t.Conviction==links,"one payment and answer reward");
                Check(shot.contacts.Count==(correct?count:0),"eligible targets match the whole formation");
                foreach(var contact in shot.contacts)
                {
                    Check(contact.damage==tier+1&&contact.remaining==40-contact.damage&&contact.guardLowered==(links>=3),
                        $"damage, Guard and difficulty, {rank}/{tier}/{links}");
                    Check(contact.stunned==expectedStun[contact.target] && contact.target.Stun==(contact.stunned?1:0),
                        $"one independent stun check per survivor, {rank}/{tier}/{links}");
                    stuns+=contact.stunned?1:0;
                    resisted+=contact.stunResisted?1:0;
                }
            }
            var special=Fight(4,3,0,900);
            foreach(var foe in special.Foes)foe.Guard=special.Strike(3,Skill.Attack);
            special.Foes[0].Card.SkillResistances=new[]{new SkillResistance{skill="Stun",points=100}};
            special.Foes[1].HP=1;
            special.Foes[2].PitRound=1;
            special.Foes[3].Guard=99;
            special.Foes[3].Evade=true;
            special.stored=300;
            special.SetQuestion(Skill.Attack);
            var blast=special.Play("Ball",3,true,campaign:true);
            Check(blast.contacts.Count==3&&blast.contacts[0].stunResisted&&!blast.contacts[0].stunned&&
                blast.contacts[1].remaining==0&&!blast.contacts[1].stunned&&
                !blast.contacts.Any(c=>c.target==special.Foes[2])&&blast.contacts[2].evaded&&blast.contacts[2].damage==0&&
                blast.spent==3&&special.Bank==0,"immunity, lethal hit, isolation, evasion and one Burden discharge");
            int valorCasts=0;
            for(int count=1;count<=4;count++)
            for(int tier=1;tier<=4;tier++)
            for(int links=0;links<=5;links++)
            for(int rank=0;rank<=3;rank++)
            foreach(bool correct in new[]{false,true})
            {
                var valor=Fight(count,rank,links,105+7*valorCasts++);
                foreach(var foe in valor.Foes)foe.Guard=valor.Strike(tier,Skill.Attack);
                valor.SetQuestion(Skill.Attack);
                var shot=valor.Play("Valor",tier,correct,campaign:true);
                var expectedDamage=!correct?Array.Empty<int>():count==1?new[]{6}:new[]{5,3};
                Check(valor.Spent==5&&valor.Questions==1&&valor.Recovered==(correct?tier-1:0)&&valor.Conviction==links&&
                    shot.contacts.Select(c=>c.damage).SequenceEqual(expectedDamage),
                    $"Valor keeps its original cost, targets and damage, {rank}/{tier}/{links}");
            }
            Check(stuns>0&&resisted>0,"coverage includes stuns and resistance");
            Debug.Log($"PASS Watchman combat refinements: {tested} Wrecking Ball casts, {valorCasts} Mighty Man of Valor casts, {stuns} Ball stuns, {resisted} Ball stuns resisted; 1–4 enemies, all ranks, 0–5 links, Guard, evasion, lethal hits, immunity and Burden.");
        }

        internal static void VerifyBurdenSoak()
        {
            Shot Defend(int charge, bool correct)
            {
                const int seed = 105;
                var battle = new Tactical(HeroOccupation.Watchman, 15, BoardChapter.Genesis,
                    new[] { new Spec(BasicEnemy.FutureThug, 1), new Spec(BasicEnemy.Bowman, 1) },
                    1, seed, new Balance(), armorWear: GearPiece.Durability(0));
                battle.Connect(null, new BoardRun(seed, BoardChapter.Genesis));
                battle.InitWatch(battle.Book, seed);
                battle.stored = charge;
                battle.Defense = battle.NeedQuestion = true;
                foreach (var enemy in battle.Foes)
                {
                    enemy.Target = battle.Hero;
                    enemy.Plan = Move.Strike;
                    enemy.Done = enemy.Critical = false;
                    enemy.Power = enemy.Card.TableMove = FearSpecial.None;
                    enemy.Cost = 0;
                    enemy.Strike = enemy.Damage = 6;
                }
                battle.Pick();
                battle.SetQuestion(Skill.Block);
                var shot = battle.Play("Block", 2, correct, campaign: true);
                if (shot.hits.Length != 2 || shot.q != 1 || shot.armor != 0)
                    throw new Exception("Burden Soak must resolve both hits under one question with broken armor.");
                return shot;
            }

            foreach (bool correct in new[] { true, false })
            {
                var bare = Defend(0, correct);
                foreach (int charge in new[] { 99, 100, 299, 300, 600 })
                {
                    var charged = Defend(charge, correct);
                    int soak = Math.Min(3, charge / 100);
                    int expected = bare.hits.Sum(hit => Math.Max(0, hit.loss - soak));
                    int deposit = Math.Min(600, charge + bare.after);
                    if (charged.loss != expected || charged.after != deposit ||
                        !charged.hits.Select(hit => hit.stop).SequenceEqual(bare.hits.Select(hit => hit.stop)))
                        throw new Exception($"Burden Soak mismatch for {charge} charge, correct={correct}.");
                }
            }
            Debug.Log("Burden Soak passed per-hit mitigation, whole points, cap, broken armor, shared question, and unchanged active prevention.");
        }
    }
}
}
#endif
