using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        private Texture2D[] thiefRun, thiefGrab, thiefSlip;
        private RawImage thiefLoot;
        private bool pilferer,pilfererFinished;
        internal void UsePilferer()
        {
            pilferer=true;pilfererFinished=false;
            enemyIdle=NightPilfererArt.Frames("Idle")[0];
            enemySwing=NightPilfererArt.Frames("Grab");
            enemyHit=NightPilfererArt.Frames("Hit");enemyFall=NightPilfererArt.Frames("Defeat");
            thiefRun=NightPilfererArt.Frames("Run");thiefGrab=enemySwing;
            thiefSlip=enemyHit;freedVillager=null;attackContact=null;
            equippedStrike=new AttackFrameTiming(210,0,35,35,35,35,35,35,30,30,30,30,30,30);
            readyFrames=NightPilfererArt.Frames("Grab");skyReadyFrames=skyBowFrames=null;
            captorGuard=null;edenLiftFrames=null;enemyIsRanged=false;
            foeGuard=new GuardLoop(NightPilfererArt.Frames("Idle"),20);
            enemyIdentity=AngelicSpirit.Kind.Demon;AngelicSpirit.Set(enemy,enemyIdentity,false);
            enemy.rectTransform.localScale=Vector3.one;enemy.texture=enemyIdle;enemy.color=Color.white;
        }
        private IEnumerator PilfererDefeat()
        {
            pilfererFinished=true;SetThiefItem(null);
            var frames=NightPilfererArt.Frames("Defeat");
            for(float t=0;t<1;t+=Time.unscaledDeltaTime/.75f){
                while(menuIsOpen?.Invoke()==true || Time.timeScale==0)yield return null;
                enemy.texture=frames[reducedElements?frames.Length-1:Mathf.Min(frames.Length-1,(int)(t*frames.Length))];
                yield return null;
            }
            enemy.texture=frames[frames.Length-1];
        }
        internal void SetThiefItem(Texture2D art,RawImage actor=null)
        {
            if (art && !thiefLoot)
            {
                thiefLoot = new GameObject("Stolen item",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
                var rect = thiefLoot.rectTransform;
                rect.SetParent(enemyFrame,false);
                rect.anchorMin = new Vector2(.37f,.82f);
                rect.anchorMax = new Vector2(.63f,1.08f);
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                thiefLoot.raycastTarget = false;
            }
            if(thiefLoot && pilferer){
                var r=thiefLoot.rectTransform;r.SetParent((actor?actor:enemy).rectTransform,false);
                r.anchorMin=r.anchorMax=new Vector2(.41f,.48f);r.anchoredPosition=Vector2.zero;r.sizeDelta=new Vector2(36,36);
            }
            if (thiefLoot) { thiefLoot.texture = art; thiefLoot.gameObject.SetActive(art != null); }
        }

        internal IEnumerator ThiefMotion(ThiefMove move, bool reduced, Action atGrip, RawImage actor=null, RawImage victim=null, RawImage shadow=null)
        {
            thiefRun ??= PrototypeArt.ReadFrames("NightThiefRun",6);
            thiefGrab ??= PrototypeArt.ReadFrames("NightThiefGrab",8);
            thiefSlip ??= PrototypeArt.ReadFrames("NightThiefSlip",10);
            if(pilfererFinished || move==ThiefMove.None)yield break;
            var image=actor?actor:enemy;
            var body=actor?actor.rectTransform:enemyFrame;
            var defender=victim?victim.rectTransform:heroFrame;
            var shadowHome=shadow?shadow.rectTransform.anchoredPosition:Vector2.zero;
            bool grab = move is ThiefMove.Grab or ThiefMove.MissedGrab;
            bool failed = move is ThiefMove.MissedGrab or ThiefMove.Stumbled;
            var home = body.anchoredPosition;
            var layout = (RectTransform)body.parent;
            Vector2 offset = grab ? (Vector2)(layout.InverseTransformPoint(defender.position) -
                layout.InverseTransformPoint(body.position)) * 1.02f : Vector2.right * layout.rect.width * .13f;
            if (reduced) offset = Vector2.zero;
            Rect facing = image.uvRect;
            striking = true;
            try
            {
                if (!grab && !pilferer) image.uvRect = new Rect(facing.x+facing.width,facing.y,-facing.width,facing.height);
                yield return Pose(pilferer&&!grab?NightPilfererArt.Frames("Escape"):thiefRun, .22f, home, home+offset);
                if (grab)
                {
                    yield return Pose(thiefGrab, .32f, home+offset, home+offset,failed?null:atGrip);
                }
                if (failed) yield return Pose(thiefSlip,.25f,home+offset,home+offset);
                if (move == ThiefMove.Fled)
                {
                    pilfererFinished=pilferer;
                    var puff = new GameObject("Escape smoke", typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
                    puff.rectTransform.SetParent(body,false);
                    puff.rectTransform.anchorMin = Vector2.zero;
                    puff.rectTransform.anchorMax = Vector2.one;
                    puff.rectTransform.offsetMin = puff.rectTransform.offsetMax = Vector2.zero;
                    puff.texture = PrototypeArt.ReadTexture("NightThiefSmoke");
                    puff.raycastTarget = false;
                    if (thiefLoot) thiefLoot.gameObject.SetActive(false);
                    image.enabled = false;
                    try {
                        for(float t=0;t<1;t+=Time.unscaledDeltaTime/.45f) {
                            while (menuIsOpen?.Invoke()==true || Time.timeScale==0) yield return null;
                            puff.color = new Color(1,1,1,1-t);
                            puff.rectTransform.localScale = Vector3.one*(reduced?1:.65f+.75f*t);
                            yield return null;
                        }
                    } finally { Destroy(puff.gameObject); }
                }
                else
                {
                    if(!pilferer)image.uvRect = new Rect(image.uvRect.x+image.uvRect.width,facing.y,-image.uvRect.width,facing.height);
                    yield return Pose(pilferer&&grab?NightPilfererArt.Frames("Retreat"):thiefRun,.20f,home+offset,home);
                }
            }
            finally
            {
                body.anchoredPosition=home;
                if(shadow)shadow.rectTransform.anchoredPosition=shadowHome;
                image.uvRect=facing;
                image.texture=enemyIdle;
                striking=false;
            }
            IEnumerator Pose(Texture2D[] frames,float duration,Vector2 from,Vector2 to,Action contact=null)
            {
                bool contacted=false;
                for(float t=0;t<1;t+=Time.unscaledDeltaTime/duration)
                {
                    while (menuIsOpen?.Invoke()==true || Time.timeScale==0) yield return null;
                    image.texture=reduced?enemyIdle:frames[Mathf.Min(frames.Length-1,(int)(t*frames.Length))];
                    if(!contacted && t>=.5f){contacted=true;contact?.Invoke();}
                    body.anchoredPosition=Vector2.Lerp(from,to,Mathf.SmoothStep(0,1,t));
                    if(shadow)shadow.rectTransform.anchoredPosition=shadowHome+body.anchoredPosition-home;
                    yield return null;
                }
                enemyFrame.anchoredPosition=to;
                if(!contacted)contact?.Invoke();
            }
        }
    }

    public sealed partial class BoardActors
    {
        private Sprite[] thiefStride,thiefEscape;
        internal IEnumerator RunThiefTo(Transform body,Vector3 target,bool jump,bool reduced,bool fleeing=false)
        {
            if (thiefStride == null)
                thiefStride=Array.ConvertAll(NightPilfererArt.Frames("Run"),frame=>CreateSprite(frame,.69f));
            thiefEscape??=Array.ConvertAll(NightPilfererArt.Frames("Escape"),frame=>CreateSprite(frame,.69f));
            var frames=fleeing?thiefEscape:thiefStride;
            var renderer=body.GetComponent<SpriteRenderer>();
            var start=body.position;
            renderer.flipX=fleeing?target.x<start.x:target.x>start.x;
            for(float t=0;t<1;t+=Time.deltaTime/(reduced?.10f:.20f))
            {
                while(IsPaused) yield return null;
                body.position=Vector3.Lerp(start,target,t)+Vector3.up*(jump&&!reduced?.38f*Mathf.Sin(t*Mathf.PI):0);
                SetMarkerSprite(renderer,reduced?(fleeing?thiefEscape[0]:PilfererMarker):frames[Mathf.Min(frames.Length-1,(int)(frames.Length*t))]);
                yield return null;
            }
            body.position=target;SetMarkerSprite(renderer,fleeing?thiefEscape[thiefEscape.Length-1]:PilfererMarker);
        }

        internal IEnumerator ThiefSmoke(Transform body,bool reduced)
        {
            foreach(var child in body.GetComponentsInChildren<Renderer>()) child.enabled=false;
            var puff=new GameObject("Thief smoke").AddComponent<SpriteRenderer>();
            puff.transform.SetParent(body,false);
            puff.transform.localPosition=Vector3.up*.25f;
            puff.sprite=CreateSprite(PrototypeArt.ReadTexture("NightThiefSmoke"),.9f);
            puff.sortingOrder=15;
            for(float t=0;t<1;t+=Time.deltaTime/.48f)
            {
                while(IsPaused) yield return null;
                puff.transform.localScale=Vector3.one*(reduced?1:.5f+t);
                puff.color=new Color(1,1,1,1-t);
                yield return null;
            }
        }
    }
}
