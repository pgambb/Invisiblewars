using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
using A=InvisibleWars.AdvancedSkill;
using H=InvisibleWars.HeroOccupation;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static IEnumerable<S> FormationTechniques(H hero)
        {
            if(hero==H.Archaeologist)yield return S.Trap;
            if(hero==H.FutureWarrior)yield return S.Cleave;
            if(hero==H.ProdigalSon)yield return S.Flurry;
        }

        private static string FormationHint(S skill)=>skill switch
        {
            S.Trap=>"Swings at all foes next offense. d6 + 2 vs Dodge. Soak applies. Stun all to win the next roll. Two-round cooldown.",
            S.Cleave=>"Strike the selected foe and one adjacent foe. Gaps stop Cleave. The cost stays the same for one target.",
            S.Flurry=>"Strike twice or pick a second enemy to split the blows.",
            _=>throw new ArgumentOutOfRangeException(nameof(skill))
        };

        private List<Choice> AngelOrders(T t)
        {
            var entries=new List<Choice>();
            void Order(T.Unit unit,T.Command command,string label,string hint){
                if(!t.HasOrder(command))return;
                int price=T.OrderCost(command);
                bool boost=command==T.Command.Line;
                int available=boost?t.Faith:unit.Fear;
                var pending=unit==t.Sword?t.Blade:t.Watch;
                string why=unit.Stun>0?"Stunned. Skips the next action.":!unit.Alive?"Recovering in spirit form.":pending!=T.Command.None?"Order queued: "+pending:
                    unit==t.Sword&&t.Hold?"Resume attacking first.":unit==t.Shield&&t.LostCover?"Committed to bash.":
                    boost&&(t.Protect==unit.Id||!t.Defense||!t.Pending.Any(x=>x.Direct&&x.Target.Id==t.Protect))?"Requires an incoming strike against the protected ally.":
                    command==T.Command.Bulwark&&t.BulwarkSpent?"Already used this encounter.":
                    available<price?"Insufficient Faith.":null;
                entries.Add(new Choice{Name=label,Cost=price,Icon=unit==t.Sword?28:9,
                    Hint=$"{(boost?"Daniel":unit.Name)} · {available}/{(boost?t.MaxFaith:unit.Cap)} Faith. "+hint,Reason=why,
                    Run=()=>{
                        int before=t.Faith;
                        if(!t.Order(command))return;
                        if(!constructFighting&&before>t.Faith){
                            RecordFaithPaid(before-t.Faith);
                            battle.SyncFormation(t);
                        }
                        if(command==T.Command.Line&&tactic==S.Counter)tactic=S.Block;
                        InstantCue(unit,label,unit==t.Sword?CombatTechnique.SwordOfTruth:CombatTechnique.ShieldOfFaith);
                        DisplayTactics();
                    }});
            }
            Order(t.Shield,T.Command.Line,"Hold the Line","Spend Daniel's Faith now. +15 points on Shamar's interception roll this volley, one catch maximum. "+
                    string.Join(", ",t.Living.Select(x=>$"{Title(x)} {t.CoverChance(x,false)}% to {t.CoverChance(x,true)}%")));
            Order(t.Shield,T.Command.Bulwark,"Heavenly Bulwark","Once per encounter. Reduce incoming damage by 2 per hit for the party on the next volley.");
            Order(t.Sword,T.Command.Press,"Press the Attack","+1 accuracy and damage on the next independent strike.");
            Order(t.Sword,T.Command.Disrupt,"Disrupting Strike","Drain 2 Fear on a damaging hit.");
            Order(t.Sword,T.Command.Judgment,"Heavenly Judgment","+3 damage and bypass soak on the next strike.");

            return entries;
        }

        private List<Choice> Choices(string key)
        {
            if(tactics.IsW&&(key=="Skills"||key=="Reactions"))return WatchChoices();
            var t=tactics;var b=t.Book;
            t.PrepareBook();
            var entries=new List<Choice>();
            void Add(string name,int price,string hint,int icon,Action runChoice,string reason=null,Treasure? item=null,S? preview=null)
            {
                if(price>t.Faith&&item==null)reason="Requires "+price+" Faith. Available: "+t.Faith+".";
                entries.Add(new Choice{Name=name,Cost=price,Hint=hint,Icon=icon,Run=runChoice,Reason=reason,Item=item,Preview=preview});
            }
            void Done(string label,CombatTechnique cue=CombatTechnique.SteadyMind,string art=null,bool foe=false){
                if(!constructFighting&&b.Faith<t.Faith)RecordFaithPaid(t.Faith-b.Faith);
                LogGenesis("skill-activation",label);
                t.ReadBook();NewPhase();
                InstantCue(foe?t.Focus:t.Hero,label,cue,art);
            }
            if(key=="Orders"&&t.Guardian!=null)return GuardianChoices(t,t.Book);
            if(key=="Orders")
            {
                if(t.Pair!=null)entries.AddRange(AngelOrders(t));
                void Sword(string name,T.Unit pin,bool hold=false)=>Add(name,0,"Set Sword's attack assignment.",28,()=>{
                    t.Hold=hold;t.Pin=pin;DisplayTactics();});
                if(t.Sword?.Alive==true){
                    Sword("Follow hero",null);Sword("Hold position",null,true);
                    foreach(var a in t.Living.Where(a=>t.Taunter==null||a==t.Taunter))Sword("Attack "+Title(a),a);
                }
                if(t.Shield?.Alive==true)
                foreach(var a in new[]{t.Hero,t.Sword,t.Shield}.Where(x=>x?.Alive==true))
                    Add("Protect "+Title(a),0,t.Pair==null?"Assign Shield to this ally.":"Shamar can catch one strike per volley. "+string.Join(", ",t.Living.Select(x=>$"{Title(x)} {t.CoverChance(x,t.Watch==T.Command.Line)}%")),9,()=>{t.Protect=a.Id;DisplayTactics();},t.Watch==T.Command.Line?"Hold the Line is committed.":t.LostCover?"Shield committed to bash.":null);
                return entries;
            }
            if(key=="Items")
            {
                Add("Open Pouch",0,"Inspect supplies and confirm use in the Pouch.",4,FormationItems,constructFighting?"Campaign inventory only.":null);
                if(!constructFighting)
                foreach(var item in TreasureInventory.Pool.Where(x=>treasures.Count(x)>0))
                    Add(TreasureInventory.Name(item)+" ×"+treasures.Count(item),PouchCost(item),TreasureInventory.Description(item),0,
                        ()=>{FormationItems();if(pouchPanel.activeSelf)InspectStack(item);},UseBlocked(item),item);
                return entries;
            }
            if(key=="Gifts")
            {
                if(t.Level<5||t.Gift==SpiritGift.None)return entries;
                t.ArmSpecial(t.Focus);
                var g=t.Gift;
                bool block=g==SpiritGift.DiscerningSpirits;
                var moves=t.Focus.Card.AssignedMoves??Array.Empty<FearSpecial>();
                string reason=g==SpiritGift.WordOfWisdom?"Use during an open question.":t.Defense?"Use on offense.":
                    block?t.CanSuppress&&moves.Count>0?null:"No eligible Fear move or already used.":
                    b.CanUseGift?null:g==SpiritGift.DiversKindsOfTongues?"Requires an eligible readied Fear action and an unused capture.":"Already active, used or disabled.";
                void Gift(FearSpecial move){var result=t.ActivateGift(move);
                    if(result!=null)Done(result,CombatTechnique.DivineIntervention,g==SpiritGift.GiftOfHealing?"HealingPrayer":"CrossReference",block||g==SpiritGift.DiversKindsOfTongues);}
                int cost=b.MiracleActive?0:SpiritGifts.Cost(g);
                Add((b.MiracleActive?"Release ":"")+SpiritGifts.Name(g)+(string.IsNullOrEmpty(b.GiftActiveCue)?"":" · "+b.GiftActiveCue),cost,SpiritGifts.Description(g),g==SpiritGift.DiscerningSpirits?16:26,()=>{
                    if(!block){Gift(FearSpecial.None);return;}
                    OpenList(key,"Suppress on "+Title(t.Focus),moves.Select(m=>new Choice{Name=FearSpecials.Name(m),Icon=9,Cost=cost,Hint="Block this move for the encounter.",Run=()=>Gift(m)}).ToList());
                },reason);
                return entries;
            }
            if(occupation==H.Psalmist&&!t.Defense){
                foreach(var song in Psalmist.Songs.Where(song=>song.Level<=t.Level)){
                    var id=song.Id;
                    Add(song.Name,song.Cost,song.Hint,id==S.Refuge?2:1,()=>ChooseSkill(id),t.SongReason(id),preview:id);
                }
                return entries;
            }
            var learned=t.Options().Where(s=>s!=Basic&&s!=S.Fieldcraft).ToList();
            void Learn(S s,bool yes=true){if(yes&&!learned.Contains(s))learned.Add(s);}
            if(t.Defense){
                Learn(S.Dodge);Learn(S.Counter);Learn(S.Parry,occupation!=H.Minister);
                Learn(S.Bearer,t.Boxer);Learn(S.Rebuke,occupation==H.BibleScholar);
                Learn(S.Reinforced,t.Level>=t.Focus.Card.PowerDefenseLevel);
            }else{
                Learn(S.Team,t.Boxer&&t.Level>=2);Learn(S.Triple,t.Boxer&&t.Level>=4);
                foreach(var technique in FormationTechniques(occupation))Learn(technique);
                Learn(S.ExposeII,t.HasExpose);
                Learn(S.Power,t.HasPower);Learn(S.Disrupt,t.HasDisrupt);
                Learn(S.FaultLine,t.Known(A.FaultLine));Learn(S.Drive,t.Known(A.DrivingStrike));Learn(S.Offer,t.Known(A.Offering));Learn(S.Throw,t.Known(A.ImprovisedWeapon));
            }
            if(t.Guardian?.Maintaining>0)
                Add("Release Chains",0,$"Free Elior from {t.Guardian.Maintaining} chains. No question or bonus attack. Cooldown {t.ChainWait} rounds.",34,
                    ()=>{t.ReleaseChains();DisplayTactics();});
            Learn(S.Chains,!t.Defense&&occupation==H.BibleScholar&&t.Level>=t.Judgment.level&&t.Book?.IsAngelTrial!=true);
            Learn(S.CastOut,!t.Defense&&occupation==H.Minister&&t.Book?.IsAngelTrial!=true);
            Learn(S.Fire,!t.Defense&&occupation==H.BibleScholar&&t.Level>=4);
            Learn(S.Serpent,occupation==H.BibleScholar&&!t.Defense);
            foreach(var s in learned)
            {
                var ammo=TreasureInventory.Pool.Where(x=>AdvancedSkills.CanImprovise(x)&&treasures.Count(x)>0).ToArray();
                string reason=t.Locked(s)?"Faith ability locked.":!t.NeedQuestion?"No incoming attack.":s==S.Throw&&ammo.Length==0?"No throwable supplies.":
                    t.Options().Contains(s)?null:s switch {
                        S.Chains=>t.ChainReason(),
                        S.CastOut=>t.CastWait>0?$"Ready in {t.CastWait} rounds.":"Select a possessed enemy or unclean spirit. Fallen angels are immune.",
                        S.Trap=>t.LogArmed?"Log set; releases automatically next offensive phase.":$"Ready in {t.LogWait} rounds.",
                        S.Serpent=>$"Ready in {t.SerpentWait} rounds.",S.Fire=>$"Ready in {t.FireWait} rounds.",S.FaultLine=>t.Usage.ContainsKey(s)?"Already used this encounter.":"Select a non-boss enemy.",S.Team=>"Requires Sword.",S.Triple=>"Requires Sword and Shield.",S.Dodge=>"No dodgeable strike.",
                        S.Parry=>"Select an eligible melee strike targeting you.",S.Rebuke=>"Select an interruptible Fear action.",
                        S.ExposeII=>"Readiness roll failed.",S.Disrupt=>"Target has no Fear.",S.Power or S.Drive or S.Throw or S.Offer=>"Used or disabled this encounter.",
                        S.Flurry=>"Unavailable against a chapter boss.",
                        S.Bearer=>"Requires an incoming attack without a summoned Shield.",_=>"Select an eligible attack or target."};
                string desc=s switch{
                    S.Truth=>$"One foe. Ignore Guard and evasion. +{HeroOccupations.ActionDamageBonus(occupation,1,t.Level)} damage.",
                    S.Power when occupation==H.FutureWarrior=>"One foe. Ignore Guard, Soak, evasion, Cover and Dark Shield. +4 to 7 damage.",
                    S.Prayer or S.Survey or S.Team=>HeroOccupations.Action(occupation,1,t.Level).Description,
                    S.Chains=>$"Free Elior holds up to {t.Judgment.targets} foes. Each turn lost costs the foe 1 HP. Cooldown {t.Judgment.cooldown} rounds.",
                    S.CastOut=>"Bind your target and one neighbor for 2 enemy phases. * Critical binds for 3. Damage never breaks it. Cooldown 4 rounds.",
                    S.Darkness=>t.Level>=5
                        ? "All dark foes. If none are present, strike your target and, against 3 or more foes, the weakest other foe. +2 damage per hit."
                        : "Strike all dark foes, or your target if none are dark. +2 damage per hit.",
                    S.Expose or S.Rebuke or S.Triple=>HeroOccupations.Action(occupation,2,t.Level).Description,
                    S.FaultLine=>AdvancedSkills.Description(A.FaultLine),S.Drive=>AdvancedSkills.Description(A.DrivingStrike),S.Offer=>AdvancedSkills.Description(A.Offering),
                    S.Throw=>"Throw a supply for 3 damage. Shielded warriors gain projectile Guard. A hit can open a whip follow-up.",
                    S.Light when !t.Siege=>$"A correct answer absorbs up to {t.FaithShieldPool(1)} damage on Easy or Medium and {t.FaithShieldPool(4)} on Hard or Very Hard, shared across incoming strikes.",
                    S.Light=>"Raise the Shield of Faith against the incoming attack.",
                    S.Bearer=>HeroOccupations.Defense(occupation,t.Level).Description,
                    S.Serpent=>TriviaBattle.Coil.Description,S.Fire=>Brimstone.Rules.Description,
                    S.Cleave or S.Flurry or S.Trap=>FormationHint(s),S.ExposeII=>"Ignore Guard and add 4 damage.",
                    S.Dodge=>"Evade eligible incoming strikes.",S.Counter=>"Take the incoming hit and counterattack.",
                    S.Parry=>(occupation==H.Archaeologist?"Disarm a melee attacker.":"Deflect a melee strike and try to counter.")+
                        " On success, bank +1 on Hard or +2 on Very Hard for the next roll. Best bonus only.",
                    S.Disrupt=>"Remove 2 Fear on a hit.",S.Power=>b.PowerStrike.Description,S.Reinforced=>t.Focus.Card.PowerDefense.Description,
                    _=>t.Label(s)};
                Add(t.Label(s),t.Cost(s),desc,s switch{S.Chains=>34,S.CastOut=>9,S.Serpent=>33,S.Fire=>3,S.Prayer=>18,S.Reinforced or S.Light or S.Bearer=>9,
                    S.Dodge=>19,S.Rebuke=>9,S.FaultLine=>13,S.Trap=>5,S.Expose or S.ExposeII or S.Survey=>16,
                    _=>occupation switch{H.BibleScholar=>24,H.Minister=>26,H.Archaeologist=>22,H.ProdigalSon=>20,_=>28}},()=>{
                    if(s!=S.Throw){ChooseSkill(s);return;}
                    OpenList(key,"Choose ammunition",ammo.Select(x=>new Choice{Name=TreasureInventory.Name(x),Item=x,Hint="Spent when you start the question.",Run=()=>ChooseSkill(s,x)}).ToList());
                },reason,preview:s);
            }
            if(t.Boxer&&t.Pair==null)
            foreach(bool sword in new[]{true,false})
            foreach(bool upgrade in new[]{false,true}){
                var a=sword?A.PressTheAttack:A.HoldTheLine;
                if(upgrade&&!t.Known(a))continue;
                Add(upgrade?AdvancedSkills.Name(a):sword?"Call Sword":"Call Shield",t.B.aid+(upgrade?1:0),
                    upgrade?AdvancedSkills.Description(a):"Accept Call for Aid to summon a companion.",sword?28:9,()=>Summon(sword,upgrade),
                    (sword?t.Sword:t.Shield)!=null?"Already summoned.":t.Called?"Already called this round.":!t.Ready?"Waiting for Call for Aid.":null);
            }
            void Sustain(CombatTechnique tech){
                var a=HeroOccupations.SustainedAbility(tech);
                Add(a.Name,a.Cost,a.Description,tech==CombatTechnique.DoubleStrike?28:9,()=>{if(b.TryActivateSustained(tech))Done(a.Name,tech);},b.CanActivateSustained(tech)?null:"Already active, used or missing prerequisite.");
            }
            if(t.KnowsDouble&&t.Level<6)Sustain(CombatTechnique.DoubleStrike);
            if(occupation==H.Minister)Sustain(CombatTechnique.DivineIntervention);
            if(occupation==H.Archaeologist){
                var tech=t.ShowPlate?CombatTechnique.ImprovedFieldcraft:CombatTechnique.Fieldcraft;
                var skill=HeroOccupations.SustainedAbility(tech);
                string hint=t.ShowPlate?"Add a steel chest plate. Reduces incoming damage by 1 (minimum 1). Keeps current HP.":
                    $"Deploy a 6 HP decoy. {t.Focus.Card.HeroChance("Fieldcraft",45)}% lure against this enemy, {t.Focus.Card.HeroChance("Fieldcraft",65)}% on a correct Block. Rebuild after two rounds.";
                Add(skill.Name,skill.Cost,hint,5,()=>{if(t.DeployField())Done(skill.Name,tech);},
                    t.FieldReason??(b.CanActivateSustained(tech)?null:"Fieldcraft is unavailable."));
            }
            if(t.Level>=3&&occupation is not (H.BibleScholar or H.ProdigalSon or H.Psalmist)){
                var a=HeroOccupations.MasterAbility(occupation);
                Add(a.Name,a.Cost,a.Description,18,()=>{
                    if(!b.TryUseMasterAbility(run))return;
                    Done(a.Name,CombatTechnique.DivineIntervention,"HealingPrayer");
                    if(occupation==H.Archaeologist&&!constructFighting){ClearTacticalUI();OfferLoot(RandomTreasure(),"Summon Treasure.",_=>NewPhase());}
                },b.CanUseMasterAbility(run)?null:t.Hero.HP==t.Hero.Max&&occupation==H.FutureWarrior?"Health is full.":"Already used or disabled.");
            }
            if(b.ScanVisible)
                Add(b.ScanActive?"End Scan":"Scan Weakness",b.ScanActive?0:b.ScanRequirement,AdvancedSkills.Description(A.ScanWeakness),16,
                    ()=>{b.UseScan();t.Scanned=b.ScanActive?t.Focus:null;Done(b.ScanActive?"Scan Weakness":"Scan ended",CombatTechnique.SteadyMind,"ScanWeakness",true);},b.CanScan?null:t.Defense?"Use on offense.":b.ScanUsed?"Already used.":"Scan is not ready.");
            if(t.Known(A.Deliverance)){
                var harms=b.HarmfulStatuses(run);
                if(t.Hero.Curse>0)harms.Add(("Curse",()=>t.Hero.Curse=0));
                bool can=b.CanCleanseExposure||(!t.Defense&&!b.FaithSkillsDisabled&&harms.Count>0);
                Add("Deliverance",4,AdvancedSkills.Description(A.Deliverance),18,()=>{
                    if(harms.Count==0){b.DeliverFromExposure();Done("Deliverance",CombatTechnique.DivineIntervention,"Deliverance");return;}
                    OpenList(key,"Remove a condition",harms.Select(h=>new Choice{Name=h.Name,Icon=18,Cost=4,Hint="Remove this condition.",Run=()=>{
                        b.SpendTreasureFaith(4);h.Clear();b.NoteStatusCured();Done("Deliverance",CombatTechnique.DivineIntervention,"Deliverance");
                    }}).ToList());
                },can?null:t.Defense?"Use on offense.":"No removable condition.");
            }
            return entries;
        }
    }
}
