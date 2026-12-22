#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        internal IEnumerator PilfererMotionCheck()
        {
            if(!pilferer || enemyIdle!=NightPilfererArt.Frames("Idle")[0])throw new Exception("Campaign Pilferer not installed");
            EndWarning();enemy.texture=enemyIdle;
            var home=enemyFrame.anchoredPosition;
            var oldMenu=menuIsOpen;
            var idle=NightPilfererArt.Frames("Idle");
            foeGuard.Tick(enemy,enemyIdle,.25f,false);foeGuard.Tick(enemy,enemyIdle,.05f,false);
            if(Array.IndexOf(idle,enemy.texture)<0)throw new Exception("Pilferer guard model mismatch");
            foeGuard.Tick(enemy,enemyIdle,.05f,true);
            if(enemy.texture!=enemyIdle)throw new Exception("Reduced motion did not retain still pose");
            IEnumerator Flatten(IEnumerator action){
                var stack=new Stack<IEnumerator>();stack.Push(action);
                try{while(stack.Count>0){
                    var top=stack.Peek();if(!top.MoveNext()){(stack.Pop() as IDisposable)?.Dispose();continue;}
                    if(top.Current is IEnumerator nested)stack.Push(nested);else yield return top.Current;
                }}finally{while(stack.Count>0)(stack.Pop() as IDisposable)?.Dispose();}
            }
            try{
                foreach(bool reduced in new[]{false,true})foreach(var move in new[]{ThiefMove.Grab,ThiefMove.MissedGrab,ThiefMove.Stumbled}){
                    int contacts=0,frames=0;bool paused=false,held=false,rearShown=false;
                    var motion=Flatten(ThiefMotion(move,reduced,()=>{
                        contacts++;SetThiefItem(PrototypeArt.ReadTexture("ImprovisedCoin"));
                        if(!reduced && Vector2.Distance(home,enemyFrame.anchoredPosition)<10)throw new Exception("Pilferer stole without approaching hero");
                    }));
                    while(motion.MoveNext()){
                        frames++;
                        if(frames==2){
                            paused=true;menuIsOpen=()=>true;var point=enemyFrame.anchoredPosition;var pose=enemy.texture;
                            for(int n=0;n<3;n++){motion.MoveNext();if(enemyFrame.anchoredPosition!=point||enemy.texture!=pose)throw new Exception("Paused Pilferer moved: "+point+" to "+enemyFrame.anchoredPosition+" pose "+pose+" to "+enemy.texture);yield return null;}
                            menuIsOpen=oldMenu;
                        }
                        if(reduced && enemyFrame.anchoredPosition!=home)throw new Exception("Reduced-motion Pilferer travelled");
                        if(!rearShown&&!reduced&&Array.IndexOf(NightPilfererArt.Frames("Retreat"),enemy.texture)>=0){rearShown=true;yield return "pilferer-retreat";}
                        else if(contacts==1&&!held){held=true;yield return "pilferer-contact"+(reduced?"-reduced":"");}else yield return null;
                    }
                    if(!paused||contacts!=(move==ThiefMove.Grab?1:0)||enemyFrame.anchoredPosition!=home||striking)throw new Exception("Pilferer motion recovery/callback failed");
                    if(frames>30)throw new Exception("Pilferer scurry took too long");
                    SetThiefItem(null);
                }
                int dodgeContacts=0,dodgeFrames=0;
                var dodge=Flatten(Strike(true,true,false,()=>dodgeContacts++,reduced:false,enemyDodged:true));
                while(dodge.MoveNext())yield return ++dodgeFrames==4?"pilferer-dodge":null;
                if(dodgeContacts!=1||enemyFrame.anchoredPosition!=home)throw new Exception("Pilferer dodge recovery/contact failed");
                var escape=Flatten(ThiefMotion(ThiefMove.Fled,false,()=>throw new Exception("Escape stole twice")));
                int escapeFrame=0;while(escape.MoveNext())yield return ++escapeFrame==3?"pilferer-escape-away":null;
                if(enemy.enabled||!pilfererFinished)throw new Exception("Escaped Pilferer still active");
                var blocked=ThiefMotion(ThiefMove.Grab,false,()=>throw new Exception("Departed Pilferer stole"));
                if(blocked.MoveNext())throw new Exception("Departed Pilferer resumed");
                enemy.enabled=true;UsePilferer();
                var defeat=PilfererDefeat();while(defeat.MoveNext())yield return null;
                var final=enemy.texture;UpdateIdlePose();
                if(!pilfererFinished||final!=enemy.texture||final!=NightPilfererArt.Frames("Defeat")[19])throw new Exception("Defeated Pilferer resumed idle");
                yield return "pilferer-campaign-defeat";
                Debug.Log("PASS campaign Pilferer: shared guard/still fallback, approach/contact, single success callback, misses, pause, reduced motion, zippy escape, terminal defeat/departure");
            }finally{menuIsOpen=oldMenu;}
        }
    }
    public sealed partial class BoardActors
    {
        internal IEnumerator PilfererMapCheck()
        {
            var body=CreateFugitive(Vector3.zero);var renderer=body.GetComponent<SpriteRenderer>();
            try{
                if(renderer.sprite.texture!=NightPilfererArt.Frames("Idle")[0])throw new Exception("Fugitive used human model");
                foreach(bool reduced in new[]{false,true})foreach(float direction in new[]{-1f,1f}){
                    var target=body.position+Vector3.right*direction;
                    var motion=RunThiefTo(body,target,false,reduced,true);
                    while(motion.MoveNext())yield return null;
                    if(body.position!=target||renderer.flipX!=(direction<0)||renderer.sprite.texture!=NightPilfererArt.Frames("Escape")[15])
                        throw new Exception("Map escape facing or destination failed");
                }
                Debug.Log("PASS Pilferer map: creature fugitive, rear-facing chase left/right, reduced motion, exact destinations");
            }finally{Destroy(body.gameObject);}
        }
    }
}
#endif
