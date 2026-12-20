#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private RectTransform constructConsole;
        private Button consoleOpener, queueMove;
        private TMP_Text consoleMessage, movePageLabel;
        private readonly Button[] moveButtons = new Button[8];
        private readonly TMP_Text[] statValues = new TMP_Text[5];
        private readonly Button[] infiniteButtons = new Button[5];
        private readonly Button[,] adjustButtons = new Button[5, 2];
        private FearSpecial[] selectableMoves, nativeMoves;
        private FearSpecial selectedMove;
        private int movePage;

        private void CreateConstructControls()
        {
            if (constructConsole != null) return;
            consoleOpener = AddButton("Battle controls", (RectTransform)battlePanel.transform, .73f, .99f,
                OpenConstructControls, 1.02f, 1.19f);
            NativeButton(consoleOpener, nativeOutcomes, 48);
            constructConsole = AddPanel("Construct control overlay", battlePanel.transform.parent, Vector2.zero, Vector2.one);
            constructConsole.GetComponent<Image>().color = new Color(0, 0, 0, .68f);
            var panel = AddPanel("Battle controls", constructConsole, new Vector2(.09f,.11f), new Vector2(.91f,.89f));
            RpgUi.Frame(panel, RpgUi.Gold);
            Label("Battle controls", .035f,.89f,.49f,.98f);
            Label("Force a Fear ability", .53f,.79f,.96f,.89f);
            Label("Resources", .035f,.79f,.49f,.89f);
            var names = new[] {"Hero HP","Hero Faith","Enemy HP","Enemy Fear","World Fear"};
            for (int i=0;i<names.Length;i++)
            {
                var resource=(ConstructResource)i;
                float y=.68f-i*.122f;
                statValues[i]=Label(names[i],.03f,y,.225f,y+.09f);
                adjustButtons[i,0]=AddButton("-",panel,.23f,.285f,()=>Edit(resource,-1,false),y,y+.09f);
                adjustButtons[i,1]=AddButton("+",panel,.29f,.345f,()=>Edit(resource,1,false),y,y+.09f);
                infiniteButtons[i]=AddButton("Unlimited",panel,.35f,.505f,()=>Edit(resource,0,true),y,y+.09f);
            }
            for (int i=0;i<moveButtons.Length;i++)
            {
                int slot=i;
                float x=.53f+(i%2)*.224f, y=.665f-(i/2)*.12f;
                moveButtons[i]=AddButton("Fear ability",panel,x,x+.214f,()=>{
                    selectedMove=selectableMoves[movePage*moveButtons.Length+slot];
                    RefreshConstructControls();
                },y,y+.104f);
            }
            AddButton("<",panel,.53f,.61f,()=>MovePage(-1),.18f,.26f);
            movePageLabel=Label("",.62f,.18f,.86f,.26f);
            AddButton(">",panel,.88f,.962f,()=>MovePage(1),.18f,.26f);
            queueMove=AddButton("Force ability",panel,.53f,.962f,ForceSelectedFear,.065f,.158f);
            consoleMessage=Label("",.03f,.027f,.50f,.158f);
            AddButton("Close",panel,.85f,.965f,CloseConstructControls,.895f,.974f);
            constructConsole.gameObject.SetActive(false);

            TMP_Text Label(string value,float l,float b,float r,float t)
            {
                var label=AddText(value,panel,new Vector2(l,b),new Vector2(r,t));
                label.text=value;
                return label;
            }
        }

        private void OpenConstructControls()
        {
            if (MenuIsOpen || trivia!=null || battle==null || battle.IsFinished) return;
            nativeMoves=battle.ConstructMoves().Where(m=>m!=FearSpecial.None).Distinct().ToArray();
            selectableMoves=nativeMoves.Concat(Enum.GetValues(typeof(FearSpecial)).Cast<FearSpecial>()
                .Where(m=>m!=FearSpecial.None).OrderBy(FearSpecials.Name)).Distinct().ToArray();
            if(selectedMove==FearSpecial.None) selectedMove=battle.ArmedSpecial==FearSpecial.None ? selectableMoves[0] : battle.ArmedSpecial;
            movePage=Array.IndexOf(selectableMoves,selectedMove)/moveButtons.Length;
            consoleMessage.text=battle.IsAngelTrial ? "The Jabbok trial has no enemy Fear attacks." :
                "Enemy abilities appear first. Select a move, then force it.";
            battlePanel.SetActive(false);
            constructConsole.SetAsLastSibling();
            constructConsole.gameObject.SetActive(true);
            RefreshConstructControls();
            EventSystem.current?.SetSelectedGameObject(moveButtons[0].gameObject);
        }

        private void MovePage(int direction)
        {
            int pages=(selectableMoves.Length+moveButtons.Length-1)/moveButtons.Length;
            movePage=(movePage+direction+pages)%pages;
            RefreshConstructControls();
        }

        private void RefreshConstructControls()
        {
            Stat(0,"Hero HP",battle.WarriorHealth,battle.UnlimitedHeroHp);
            Stat(1,"Hero Faith",battle.Faith,battle.UnlimitedFaith);
            Stat(2,"Enemy HP",battle.EnemyHealth,battle.UnlimitedEnemyHp);
            Stat(3,"Enemy Fear",battle.ConstructEnemyFear,battle.UnlimitedEnemyFear);
            Stat(4,"World Fear",run.Fear,run.UnlimitedWorldFear);
            for(int i=0;i<moveButtons.Length;i++)
            {
                int index=movePage*moveButtons.Length+i;
                var button=moveButtons[i];
                button.gameObject.SetActive(index<selectableMoves.Length);
                if(index>=selectableMoves.Length) continue;
                var move=selectableMoves[index];
                button.GetComponentInChildren<TMP_Text>().text=FearSpecials.Name(move) + (Array.IndexOf(nativeMoves,move)>=0 ? " (assigned)" : "");
                button.image.color=move==selectedMove ? new Color32(145,102,41,255) : new Color32(62,49,40,255);
            }
            movePageLabel.text=$"{movePage+1} / {(selectableMoves.Length+moveButtons.Length-1)/moveButtons.Length}";
            queueMove.GetComponentInChildren<TMP_Text>().text=$"Force {FearSpecials.Name(selectedMove)} | {DifficultyName(battle.FearCounterTier)} | {battle.GiftFearCost(selectedMove)} Fear";
            queueMove.interactable=!battle.IsAngelTrial && battle.Turn is BattleTurn.AttackQuestion or BattleTurn.ChooseAction;
            void Stat(int i,string name,int value,bool infinite)
            {
                statValues[i].text=name+"  "+value;
                infiniteButtons[i].GetComponentInChildren<TMP_Text>().text=infinite ? "Unlimited: ON" : "Unlimited: off";
                adjustButtons[i,0].interactable=adjustButtons[i,1].interactable=!infinite;
            }
        }

        private void Edit(ConstructResource resource,int delta,bool toggle)
        {
            battle.EditConstructResource(run,resource,delta,toggle);
            UpdateBattleVitals();
            if(battle.IsFinished) CloseConstructControls();
            else RefreshConstructControls();
        }

        private void ForceSelectedFear()
        {
            bool applied=battle.ForceConstructFear(run,selectedMove,out string message);
            consoleMessage.text=message;
            if(applied)
            {
                fearCheckedForQuestion=true;
                battleStage.ClearFear();
                if(battle.ArmedSpecial!=FearSpecial.None) battleStage.ReadyFear(battle.ArmedSpecial,reduceStoryMotion);
                UpdateBattleVitals();
            }
            RefreshConstructControls();
        }

        private void CloseConstructControls()
        {
            constructConsole.gameObject.SetActive(false);
            battlePanel.SetActive(true);
            ShowBattleTurn();
            if(!battle.IsFinished) EventSystem.current?.SetSelectedGameObject(consoleOpener.gameObject);
        }

        private IEnumerator ConstructCheapShot(TriviaAttempt attempt)
        {
            double start=TriviaClock;
            while(trivia==attempt && !attempt.IsFinished && TriviaClock-start<2) yield return null;
            if(trivia==attempt && !attempt.IsFinished && battle.SpendCheapShot(run))
                yield return SwapCheapShotQuestion(attempt,SimulatedQuestion(activeQuestion.Difficulty));
        }
    }
}
#endif
