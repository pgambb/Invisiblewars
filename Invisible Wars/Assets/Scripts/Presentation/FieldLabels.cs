using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private Button nameTag;
        private TMP_Text nameCaption;
        private CanvasGroup detailedEnemy;
        private Image nameLife;
        private bool pinned;
        private TriviaBattle inspectedEncounter;
        private bool UsesChapterDock => tactics==null && battle?.Tabletop==true && !battle.IsAngelTrial &&
            !InMosesQuiz && battleStage && battleStage.HasDepth && !battleStage.Previewing;

        private void FieldLabels()
        {
            if(tactics==null && flyout)TrackFlyout();
            if(!enemyHealthLabel || !battleStage)return;
            bool active=onBattleStage && battle!=null && battleStage.HasDepth && !InMosesQuiz;
            if(!active && !nameTag)return;
            if(!nameTag)
            {
                var panel=(RectTransform)enemyHealthLabel.transform.parent;
                if(!panel.TryGetComponent(out detailedEnemy)) detailedEnemy=panel.gameObject.AddComponent<CanvasGroup>();
                nameTag=AddButton("Enemy details",(RectTransform)panel.parent,.609f,.806f,()=>pinned=!pinned,.86f,.903f);
                nameCaption=nameTag.GetComponentInChildren<TMP_Text>();
                nameLife=Motif(nameTag.GetComponent<RectTransform>(),.04f,0,.96f,.11f,new Color32(219,82,100,255));
            }
            if(inspectedEncounter!=battle){inspectedEncounter=battle;pinned=false;}
            bool chapter=active && UsesChapterDock;
            BossDisplay(chapter);
            bool visible=!chapter && active && !battleStage.Previewing && battle.Frogs==null && !MenuIsOpen && !battle.IsFinished && !questionPanel.activeInHierarchy;
            nameTag.gameObject.SetActive(visible);
            bool hover=visible && UnityEngine.InputSystem.Mouse.current!=null &&
                RectTransformUtility.RectangleContainsScreenPoint((RectTransform)nameTag.transform,
                    UnityEngine.InputSystem.Mouse.current.position.ReadValue(),null);
            bool details=!active || (visible && (hover || pinned));
            detailedEnemy.alpha=details?1:0;
            detailedEnemy.blocksRaycasts=details;
            if(!visible)return;
            nameCaption.text=enemyHealthLabel.text+"  "+enemyHealthNumber.text;
            nameLife.rectTransform.anchorMax=new Vector2(.04f+.92f*Mathf.Clamp01((float)battle.EnemyHealth/Mathf.Max(1,battle.EnemyMaxHealth)),.11f);
        }
    }
}
