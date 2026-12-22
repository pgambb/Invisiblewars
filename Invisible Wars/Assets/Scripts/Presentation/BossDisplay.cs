using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private RectTransform bossStrip, bossOverlay, bossHero, bossFoe;
        private PlateMeters heroMeter, foeMeter, bladeMeters, shieldMeters;
        private RectTransform bladePlate, shieldPlate;
        private TMP_Text bossRound;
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
                foreach(var rect in new[]{nativeCommands,battlePrompt.rectTransform,commandDetails.rectTransform})
                {
                    if(!rect.TryGetComponent(out CanvasGroup group)) group=rect.gameObject.AddComponent<CanvasGroup>();
                    group.alpha=compact?0:1;
                    group.interactable=group.blocksRaycasts=!compact;
                }
                panel.GetComponent<ContentSizeFitter>().enabled=!compact;
                panel.GetComponent<VerticalLayoutGroup>().enabled=!compact;
                if(!compact)
                {
                    bossStrip.gameObject.SetActive(false);
                    nativeCommands.localScale=nativeTiers.localScale=Vector3.one;
                    CloseFlyout();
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
                    if(!hero)PoisonBadge(r,battle.Venoms[0]);
                    return r;
                }
                bossHero=Plate(true,out heroMeter);
                bossFoe=Plate(false,out foeMeter);
                if(battle.EscortFight is TriviaBattle.Tactical party){
                    RectTransform Ally(TriviaBattle.Tactical.Unit unit,int icon,out PlateMeters meters){
                        var r=GearPanel(bossOverlay,unit.Name,0,0,1,1,Color.clear);
                        meters=new PlateMeters();
                        PlateArt(r,unit.Name,unit,icon,meters);
                        return r;
                    }
                    bladePlate=Ally(party.Sword,13,out bladeMeters);
                    shieldPlate=Ally(party.Shield,9,out shieldMeters);
                }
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
            // Siege already provides three individually targetable spirit plates.
            bossFoe.gameObject.SetActive(battle.Frogs==null);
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
                battle.Frogs==null && Over(bossFoe)?$"{battle.EnemyHealth}/{battle.EnemyMaxHealth} HP    Fear {battle.PersonalFear}/{battle.BossFearCapacity}"+(battle.Venoms[0].Turns>0?"  -  Poison "+battle.Venoms[0].Damage+" HP x "+battle.Venoms[0].Turns:""):
                $"Round {battle.RoundNumber}    ·    World Fear {run.Fear}";
            if(battle.EscortFight is TriviaBattle.Tactical team){
                void UpdateAlly(RectTransform plate,PlateMeters bars,TriviaBattle.Tactical.Unit unit,float x,float y){
                    plate.gameObject.SetActive(!team.Servants);
                    plate.anchorMin=plate.anchorMax=new Vector2(x,y);
                    plate.pivot=new Vector2(.59f,0);
                    plate.sizeDelta=new Vector2(175,PlateHeight);
                    plate.localScale=bossHero.localScale;
                    plate.anchoredPosition=bossHero.anchoredPosition;
                    SetBarFill(bars.Health,(float)unit.HP/unit.Max);
                    SetBarFill(bars.Resource,(float)unit.Fear/unit.Cap);
                    if(Over(plate))bossRound.text=$"{unit.HP}/{unit.Max} HP    Faith {unit.Fear}/{unit.Cap}";
                }
                UpdateAlly(bladePlate,bladeMeters,team.Sword,.107f,.76f);
                UpdateAlly(shieldPlate,shieldMeters,team.Shield,.377f,.69f);
            }
            if(!compact)return;
            if(!bossStrip)BuildChapterDock(panel);
            bossStrip.gameObject.SetActive(true);
            RefreshChapterDock();

            PlaceTacticalPanel(panel,LayoutPart.ActionDock);
            static void Fit(RectTransform r,float l,float b,float right,float top,float scale=1)
            {
                r.pivot=Vector2.zero;
                r.anchorMin=new Vector2(l,b);
                r.anchorMax=new Vector2(l+(right-l)/scale,b+(top-b)/scale);
                r.offsetMin=r.offsetMax=Vector2.zero;
                r.localScale=Vector3.one*scale;
            }
            bool locked=System.Array.Exists(difficultyButtons,b=>b.transform.Find("Difficulty lock reason").gameObject.activeSelf);
            Fit(nativeTiers,.464f,.075f,.984f,.455f,locked?.66f:.87f);
        }
    }
}
