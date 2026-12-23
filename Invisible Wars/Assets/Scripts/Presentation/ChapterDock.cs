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
            bossStrip.SetAsFirstSibling();
            var dock=BuildCombatDock(bossStrip);
            var party=dock.Party;var target=dock.Target;
            var info=GearPanel(bossStrip,"Encounter details",.195f,1.02f,.58f,2.36f,Coffee);
            RpgUi.Frame(info,Brass);
            var infoText=ShopText(info,"",.035f,.04f,.965f,.96f,20,Parchment,TextAlignmentOptions.Left);
            info.gameObject.SetActive(false);
            target.GetComponent<Image>().raycastTarget=true;
            target.gameObject.AddComponent<CommandHover>().Show=over=>{
                info.gameObject.SetActive(over && !flyout);
                if(over && tabletopHelp.TryGetValue(tabletopDetails,out var hint)) infoText.text=hint;
            };
            chapterHero=dock.Hero;chapterHp=dock.Hp;chapterFaith=dock.Faith;chapterExtra=dock.Extra;
            chapterLife=dock.Life;chapterResource=dock.Resource;chapterEnemy=dock.Enemy;
            chapterTargetLife=dock.TargetLife;chapterStats=dock.Stats;chapterIntent=dock.Intent;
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

        // Use the same normalized cells and label size as formation controls.
        // Legacy layout groups must not impose their 176-unit minimum height here.
        private void PlaceChapterTiers()
        {
            // These rectangles keep BattleLayoutOwned for the full question/outcome UI.
            // The shared dock explicitly owns them while compact, bypassing legacy Place guards.
            static void Place(RectTransform r,float left,float bottom,float right,float top){
                r.anchorMin=new Vector2(left,bottom);r.anchorMax=new Vector2(right,top);
                r.offsetMin=r.offsetMax=Vector2.zero;
            }
            nativeTiers.GetComponent<HorizontalLayoutGroup>().enabled=false;
            nativeTiers.localScale=Vector3.one;
            Place(nativeTiers,.464f,.075f,.984f,.455f);
            for(int i=0;i<difficultyButtons.Length;i++){
                var button=difficultyButtons[i];var rect=(RectTransform)button.transform;
                rect.GetComponent<VerticalLayoutGroup>().enabled=false;
                rect.localScale=Vector3.one;
                Place(rect,i*.1315f/.52f,0,(i*.1315f+.1255f)/.52f,1);
                var reason=(RectTransform)rect.Find("Difficulty lock reason");
                var label=button.GetComponentInChildren<TMP_Text>(true);
                bool locked=reason.gameObject.activeSelf;
                Place(label.rectTransform,.025f,locked?.69f:.025f,.975f,.975f);
                label.margin=Vector4.zero;label.fontSizeMin=locked?14:12;label.fontSizeMax=locked?16:23;
                label.maxVisibleLines=locked?1:99999;
                Place(reason,.025f,.025f,.975f,.29f);
                var reasonText=reason.GetComponent<TMP_Text>();
                reasonText.margin=Vector4.zero;reasonText.fontSizeMin=10;reasonText.fontSizeMax=13;
            }
        }

        private static int ChapterIcon(string title,int fallback=15)=>title switch
        {
            "Guided Survey" or "Discernment" or "Expose Weakness"=>16,
            "Discernment II" or "Expose Weakness II"=>17,
            "Summon Treasure"=>32,"White Serpent"=>33,"Call Fire Down"=>3,"Scriptural Rebuke" or "Shield Bearer"=>9,
            "Trap" or "Fieldcraft" or "Improved Fieldcraft"=>5,"Fault Line"=>13,"Cleave"=>28,"Flurry"=>20,"Word of Power"=>24,"Dodge"=>19,"Disarm"=>22,"Parry" or "Counter"=>13,
            "Double Strike" or "Driving Strike" or "Sword of Truth" or "Sword of Truth II"=>28,
            "Shield of Faith" or "Reinforced Shield"=>9,
            "Lay on Hands" or "Healing Prayer" or "Deliverance"=>18,
            _=>fallback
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
                if(battle.Knows(AdvancedSkill.FaultLine))
                    entries.Add(new Choice{Name="Fault Line",Hint=AdvancedSkills.Description(AdvancedSkill.FaultLine),Cost=3,Icon=13,
                        Reason=battle.IsBoss?"Bosses cannot be captured by Fault Line.":"Requires a tactical formation target."});
                var balance=new T.Balance();
                foreach(var skill in FormationTechniques(occupation))
                {
                    var reason=skill==S.Trap && battle.IsBoss?"Swinging Log currently requires a formation encounter.":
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
