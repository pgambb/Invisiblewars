using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
using T=InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private readonly Button[] chapterKeys=new Button[5];
        private readonly TMP_Text[] chapterCaptions=new TMP_Text[5];
        private TMP_Text chapterHero,chapterHp,chapterFaith,chapterExtra,chapterEnemy,chapterStats,chapterIntent;
        private RectTransform chapterLife,chapterResource,chapterTargetLife;

        private bool Reacting => battle.EnemyAction && !battle.CounterCommitted;
        private void BuildChapterDock(RectTransform panel)
        {
            bossStrip=GearPanel(panel,"Chapter dock",0,0,1,1,Color.clear);
            bossStrip.gameObject.AddComponent<LayoutElement>().ignoreLayout=true;
            var party=GearPanel(bossStrip,"Party",.016f,.04f,.222f,.96f,Color.clear);
            var target=GearPanel(bossStrip,"Target",.24f,.04f,.445f,.96f,Color.clear);
            var info=GearPanel(bossStrip,"Encounter details",.195f,1.02f,.58f,2.36f,Coffee);
            RpgUi.Frame(info,Brass);
            var infoText=ShopText(info,"",.035f,.04f,.965f,.96f,20,Parchment,TextAlignmentOptions.Left);
            info.gameObject.SetActive(false);
            target.GetComponent<Image>().raycastTarget=true;
            target.gameObject.AddComponent<CommandHover>().Show=over=>{
                info.gameObject.SetActive(over && !flyout);
                if(over && tabletopHelp.TryGetValue(tabletopDetails,out var hint)) infoText.text=hint;
            };
            foreach(float x in new[]{.23f,.453f})GearPanel(bossStrip,"Rule",x,.09f,x+.001f,.91f,Brass);
            TMP_Text Line(RectTransform r,float y,int size=23)=>ShopText(r,"",0,y,1,y+.238f,size,Parchment,TextAlignmentOptions.Left);
            chapterHero=Line(party,.75f,25);
            chapterHp=Line(party,.5f);chapterFaith=Line(party,.25f);
            chapterExtra=Line(party,0,20);
            chapterLife=DockBar(party,.44f,.575f,.99f,1,1);
            chapterResource=DockBar(party,.44f,.325f,.99f,1,1,true);
            chapterEnemy=Line(target,.75f,26);
            chapterTargetLife=DockBar(target,0,.57f,.99f,1,1);
            chapterStats=Line(target,.25f);
            chapterIntent=Line(target,0,21);
            for(int i=0;i<chapterKeys.Length;i++)
            {
                int id=i;float x=.464f+i*.1315f;
                var key=chapterKeys[i]=TacButton(bossStrip,"",x,.53f,x+.1255f,.92f,()=>ChapterList(id));
                chapterCaptions[i]=key.GetComponentInChildren<TMP_Text>();
            }
        }

        private void RefreshChapterDock()
        {
            var armor=gear.Worn(false);
            chapterHero.text=$"{HeroOccupations.Name(occupation)}     Armor {armor.HP}/{armor.MaxHP}";
            chapterHp.text=$"HP      {battle.WarriorHealth}/{battle.HeroMaxHealth}";
            chapterFaith.text=$"Faith   {battle.Faith}/{battle.MaxFaith}";
            chapterExtra.text=battle.TemporaryHealth>0?$"+{battle.TemporaryHealth} temporary HP":battle.ClassReactionCommitted?battle.ReactionStatus:"";
            chapterEnemy.text=$"{battleEnemyName}     {ChapterEnemyHP}/{battle.EnemyMaxHealth} HP";
            chapterStats.text=$"{battle.EnemyDefenseLabel} {battle.TableGuard}     Soak {battle.EnemySoak}     Lv {battle.BossLevel}";
            chapterIntent.text=Reacting||battle.Gathering?battlePrompt.text:
                battle.HasEmberMantle?mantleBadge.text:$"Strike +{battle.HitBonus}     Fear {battle.PersonalFear}/{battle.BossFearCapacity}";
            if(!Reacting&&battle.PilfererEffect!=FearSpecial.None)chapterIntent.text+="\n"+battle.PilfererStatus;
            SetBarFill(chapterLife,(float)battle.WarriorHealth/battle.HeroMaxHealth);
            SetBarFill(chapterResource,(float)battle.Faith/Math.Max(1,battle.MaxFaith));
            SetBarFill(chapterTargetLife,(float)ChapterEnemyHP/battle.EnemyMaxHealth);
            bool chosen=Reacting?battle.TableDodge||battle.TableParry||battle.PowerDefenseCommitted||battle.ClassReactionCommitted:battle.CommittedFaith>0;
            chapterCaptions[0].text=Reacting?battle.BasicBlockName:"Attack";
            chapterCaptions[1].text=Reacting?(battle.TableDodge?"Dodge":battle.TableParry?battle.ParryLabel:chosen?battle.ReactionName:"Reactions"):"Skills";
            if(!Reacting && chosen && battle.CommittedActionSlot>0)
                chapterCaptions[1].text=(battle.CommittedActionSlot<=3
                    ?HeroOccupations.Action(occupation,battle.CommittedActionSlot,run.HeroLevel)
                    :HeroOccupations.MasterAbility(occupation)).Name;
            chapterCaptions[2].text="Gifts";chapterCaptions[3].text="Items";
            chapterKeys[1].interactable=Reacting||!battle.CounterCommitted;
            chapterKeys[0].interactable=!Reacting||tabletopReaction.interactable;
            chapterKeys[3].interactable=pouchButton.gameObject.activeSelf && !battle.ItemsDisabled;
            chapterCaptions[4].text="Orders";
            bool orders=battle.Elior!=null||battle.EscortFight!=null;
            chapterKeys[4].gameObject.SetActive(orders);
            if(battle.EscortFight is T party){
                string Status(T.Unit u)=>u.Name+(u.Stun>0?" Stunned ":u.Ghost?" (spirit) ":" ")+u.HP+"/"+u.Max+" HP";
                chapterExtra.text=Status(party.Shield)+"   "+Status(party.Sword);
            }
            if(battle.Elior is EliorState g)chapterExtra.text=g.Stunned?"Elior · Stunned":$"Elior {g.HP}/{g.Max} HP · {g.Faith}/{g.Cap} Faith";
            if(orders&&Reacting&&TriviaBattle.SweepsParty(battle.TableMove))chapterIntent.text="Party attack · "+FearSpecials.Name(battle.TableMove);
            int count=orders?5:4;
            for(int i=0;i<count;i++)
            {
                var key=chapterKeys[i];
                RpgUi.Place((RectTransform)key.transform,.464f+i*.526f/count,.53f,.458f+(i+1)*.526f/count,.92f);
                key.name=chapterCaptions[i].text;
                if(key.transform!=flyButton)key.image.color=i==(chosen?1:0)?Patina:RpgUi.Deep;
            }
        }

        private static int ChapterIcon(string title)=>title switch
        {
            "Guided Survey" or "Discernment" or "Expose Weakness"=>16,
            "Discernment II" or "Expose Weakness II"=>17,
            "Summon Treasure"=>32,"White Serpent"=>33,"Call Fire Down"=>3,"Scriptural Rebuke" or "Shield Bearer"=>9,
            "Trap"=>5,"Cleave"=>28,"Flurry"=>20,"Word of Power"=>24,"Dodge"=>19,"Disarm"=>22,"Parry" or "Counter"=>13,
            _=>15
        };

        private void ChapterList(int index)
        {
            if(!battlePanel.activeInHierarchy||MenuIsOpen||AdvancementOpen||pouchPanel.activeSelf||trivia!=null)return;
            var origin=bossCompact?chapterKeys[index]:skillsTab;
            bool same=flyButton==origin.transform;
            CloseFlyout();
            if(same)return;
            if(index==0)
            {
                if(Reacting && tabletopReaction.interactable)tabletopReaction.onClick.Invoke();
                return;
            }
            combatPickerSource=origin;
            if(index==4){
                categories["Orders"]=origin;
                if(battle.ChapterOrders() is T party)OpenList("Orders","Orders",AngelOrders(party,true));
                else OpenList("Orders","Elior",GuardianChoices(null,battle));
                return;
            }
            string key=index==3?"Items":index==2?"Gifts":Reacting?"Reactions":"Skills";
            var entries=new List<Choice>();
            if(index==1 && !Reacting && battle.Tabletop && !battle.CounterCommitted)
            {
                var balance=new T.Balance();
                foreach(var skill in FormationTechniques(occupation))
                {
                    var reason=skill==S.Trap && battle.IsBoss?"Bosses cannot be trapped. Requires an ordinary enemy.":
                        "Requires a tactical formation encounter.";
                    entries.Add(new Choice{Name=skill.ToString(),Hint=FormationHint(skill),Reason=reason,
                        Cost=balance.TechniqueCost(skill),Icon=ChapterIcon(skill.ToString())});
                }
            }
            if(index==3)
            {
                foreach(var item in TreasureInventory.Pool.Where(x=>treasures.Count(x)>0))
                    entries.Add(new Choice{Name=TreasureInventory.Name(item)+" ×"+treasures.Count(item),Item=item,
                        Cost=PouchCost(item),Hint=TreasureInventory.Description(item),Reason=UseBlocked(item),
                        Run=()=>{if(UseBlocked(item).Length==0){ShowPouch();if(pouchPanel.activeSelf)InspectStack(item);}}});
            }
            else if(index==1 && Reacting)
            {
                void Offer(Button source,int cost=0)
                {
                    if(!source||!source.gameObject.activeSelf)return;
                    string title=source.GetComponentInChildren<TMP_Text>().text.Split('\n')[0].Split('·')[0].Trim();
                    tabletopHelp.TryGetValue(source,out var hint);
                    entries.Add(new Choice{Name=title,Hint=hint,Cost=cost,Icon=ChapterIcon(title),
                        Reason=source.interactable?null:"Unavailable against this attack.",
                        Run=()=>{if(source.interactable)source.onClick.Invoke();}});
                }
                Offer(tabletopDodge);Offer(tabletopParry);Offer(tabletopCounter);
                Offer(tabletopClassReaction,occupation==HeroOccupation.BibleScholar?HeroOccupations.Action(occupation,2,run.HeroLevel).Cost:1);
                Offer(tabletopPower,battle.PowerDefense.Cost);
            }
            else foreach(var slot in combatSlots.Take(combatSlotCount).Where(x=>x.Learned&&(!bossCompact||x.Gift==(index==2))))
            {
                var ability=slot.Ability;
                entries.Add(new Choice{Name=ability.Name,Cost=slot.Cost,Hint=slot.Details,Icon=ChapterIcon(ability.Name),
                    Reason=ability.Name=="White Serpent"&&battle.SerpentWait>0?$"Ready in {battle.SerpentWait} rounds.":ability.Name=="Call Fire Down"&&battle.FireWait>0?$"Ready in {battle.FireWait} rounds.":slot.Use!=null?null:string.IsNullOrEmpty(slot.Reason)?"Unavailable this turn.":slot.Reason,
                    Run=slot.Use});
            }
            categories[key]=origin;
            OpenList(key,index==1?HeroOccupations.Name(occupation)+" "+key:key,entries);
        }
    }
}
