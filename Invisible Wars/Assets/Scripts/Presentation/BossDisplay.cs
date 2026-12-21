using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private RectTransform bossSkills, bossStrip, bossOverlay, bossHero, bossFoe;
        private PlateMeters heroMeter, foeMeter;
        private TMP_Text bossParty, bossInfo, bossRound;
        private TriviaBattle bossShown;
        private bool bossCompact;

        // Keep the chapter battle controller and its real reaction/skill callbacks.
        private void BossDisplay(bool active)
        {
            var panel=(RectTransform)battlePanel.transform;
            bool compact=active && battlePanel.activeSelf && !battle.IsFinished
                && !nativeOutcomes.GetComponentInChildren<Button>();
            if(compact!=bossCompact)
            {
                bossCompact=compact;
                panel.GetComponent<ContentSizeFitter>().enabled=!compact;
                panel.GetComponent<VerticalLayoutGroup>().enabled=!compact;
                if(!compact)
                {
                    bossStrip.gameObject.SetActive(false);
                    nativeCommands.localScale=nativeTiers.localScale=combatBar.localScale=Vector3.one;
                    if(bossSkills)bossSkills.gameObject.SetActive(false);
                    LayoutRebuilder.ForceRebuildLayoutImmediate(panel);
                    PlaceCombatFrame(panel,LayoutPart.Commands);
                }
            }
            if(!active)
            {
                if(bossOverlay)bossOverlay.gameObject.SetActive(false);
                if(bossShown!=null)
                {
                    heroHealthLabel.transform.parent.gameObject.SetActive(true);
                    battleVitals.gameObject.SetActive(true);
                    bossShown=null;
                }
                return;
            }
            if(bossShown!=battle)
            {
                if(bossOverlay){bossOverlay.gameObject.SetActive(false);Destroy(bossOverlay.gameObject);}
                bossShown=battle;
                bossOverlay=GearPanel(battleVitals.transform.parent,"Chapter nameplates",0,0,1,1,Color.clear);
                bossRound=ShopText(GearPanel(bossOverlay,"Round",.013f,.927f,.236f,.986f,Coffee),"",0,0,1,1,24,Parchment);
                RectTransform Plate(bool hero,out PlateMeters bars)
                {
                    var r=GearPanel(bossOverlay,"Combatant",0,0,1,1,Color.clear);
                    bars=new PlateMeters();
                    PlateArt(r,hero?HeroOccupations.Name(occupation):battleEnemyName,null,hero?15:3,bars,hero);
                    return r;
                }
                bossHero=Plate(true,out heroMeter);
                bossFoe=Plate(false,out foeMeter);
                heroHealthLabel.transform.parent.gameObject.SetActive(false);
                battleVitals.gameObject.SetActive(false);
            }
            void PositionPlate(RectTransform r,bool hero)
            {
                var slot=BattlefieldFormation.Slot(hero,1,0);
                r.anchorMin=r.anchorMax=new Vector2(slot.x,hero?.774f:.914f);
                r.pivot=new Vector2(.59f,0);
                r.sizeDelta=new Vector2(190,PlateHeight);
                r.localScale=Vector3.one*(1+.05f*Steps(LayoutPart.Plates));
                float offset=(layout.positions[(int)LayoutPart.Plates].y-.5f)*144;
                float room=layoutScreen.rect.height*(1-r.anchorMax.y)-PlateHeight*r.localScale.y-4;
                r.anchoredPosition=Vector2.up*Mathf.Min(room,offset);
            }
            PositionPlate(bossHero,true);
            PositionPlate(bossFoe,false);
            SetBarFill(heroMeter.Health,(float)battle.WarriorHealth/battle.HeroMaxHealth);
            SetBarFill(foeMeter.Health,(float)battle.EnemyHealth/battle.EnemyMaxHealth);
            SetBarFill(foeMeter.Resource,battle.FearIntensity);
            int capacity=Mathf.Max(1,battle.MaxFaith,HeroOccupations.MaxFaith(occupation,run.HeroLevel)+FaithCapacityBonus);
            SetBarFill(heroMeter.Resource,(float)displayedFaith/capacity);
            heroMeter.Lock.gameObject.SetActive(capacity>battle.MaxFaith);
            heroMeter.Lock.anchorMin=new Vector2((float)battle.MaxFaith/capacity,0);
            var mouse=UnityEngine.InputSystem.Mouse.current;
            bool Over(RectTransform r)=>mouse!=null && !MenuIsOpen && RectTransformUtility.RectangleContainsScreenPoint(r,mouse.position.ReadValue(),layoutCanvas.worldCamera);
            bossRound.text=Over(bossHero)?$"{battle.WarriorHealth}/{battle.HeroMaxHealth} HP    Faith {battle.Faith}/{battle.MaxFaith}"+
                (capacity>battle.MaxFaith?$"   {capacity-battle.MaxFaith} locked":""):
                Over(bossFoe)?$"{battle.EnemyHealth}/{battle.EnemyMaxHealth} HP    Fear {battle.PersonalFear}/{battle.BossFearCapacity}":
                $"Round {battle.RoundNumber}    ·    World Fear {run.Fear}";
            if(!compact)return;
            if(!bossStrip)
            {
                bossStrip=GearPanel(panel,"Boss dock",0,0,1,1,Color.clear);
                bossStrip.gameObject.AddComponent<LayoutElement>().ignoreLayout=true;
                bossParty=ShopText(bossStrip,"",.012f,.08f,.20f,.92f,24,Parchment);
                bossInfo=ShopText(bossStrip,"",.219f,.70f,.443f,.97f,22,RpgUi.Gold);
                foreach(var x in new[]{.207f,.45f})GearPanel(bossStrip,"Divider",x,.1f,x+.001f,.9f,Brass);
            }
            bossStrip.gameObject.SetActive(true);
            bossParty.text=heroHealthLabel.text+"\n"+heroHealthNumber.text+"\n"+fighterFaith.text+"    Armor "+gear.Worn(false).HP;
            bossInfo.text=battleEnemyName+"   "+enemyHealthNumber.text+"   "+(battle.HasEmberMantle?mantleBadge.text:"Fear "+battle.PersonalFear);
            PlaceTacticalPanel(panel,LayoutPart.ActionDock);
            static void Fit(RectTransform r,float l,float b,float right,float top,float scale=1)
            {
                r.pivot=Vector2.zero;
                r.anchorMin=new Vector2(l,b);
                r.anchorMax=new Vector2(l+(right-l)/scale,b+(top-b)/scale);
                r.offsetMin=r.offsetMax=Vector2.zero;
                r.localScale=Vector3.one*scale;
            }
            Fit(battlePrompt.rectTransform,.214f,.415f,.445f,.735f);
            Fit(commandDetails.rectTransform,.214f,.01f,.445f,.45f);
            Fit(nativeCommands,.46f,.535f,.992f,.965f,.77f);
            Fit(nativeTiers,.46f,.042f,.992f,.49f,.77f);
            if(combatBar.gameObject.activeSelf)
            {
                if(!bossSkills)
                {
                    bossSkills=GearPanel(panel,"Chapter skills",0,0,1,1,Coffee);
                    bossSkills.gameObject.AddComponent<LayoutElement>().ignoreLayout=true;
                    RpgUi.Frame(bossSkills,Brass);
                    combatBar.SetAsLastSibling();
                }
                bossSkills.gameObject.SetActive(true);
                // Open below a top-docked panel when there is more free space there.
                float height=Mathf.Max(360,LayoutUtility.GetPreferredHeight(combatBar))*.83f/174;
                float y=layout.positions[(int)LayoutPart.ActionDock].y>.5f?-height-.09f:1.09f;
                Fit(bossSkills,.45f,y-.075f,1,y+height+.075f);
                Fit(combatBar,.46f,y,.99f,y+height,.83f);
            }
            else if(bossSkills)bossSkills.gameObject.SetActive(false);
        }
    }
}
