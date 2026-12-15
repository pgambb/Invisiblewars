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
        internal void SetThiefItem(Texture2D art)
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
            if (thiefLoot) { thiefLoot.texture = art; thiefLoot.gameObject.SetActive(art != null); }
        }

        internal IEnumerator ThiefMotion(ThiefMove move, bool reduced, Action atGrip)
        {
            thiefRun ??= PrototypeArt.ReadFrames("NightThiefRun",6);
            thiefGrab ??= PrototypeArt.ReadFrames("NightThiefGrab",8);
            thiefSlip ??= PrototypeArt.ReadFrames("NightThiefSlip",10);
            bool grab = move is ThiefMove.Grab or ThiefMove.MissedGrab;
            bool failed = move is ThiefMove.MissedGrab or ThiefMove.Stumbled;
            var home = enemyFrame.anchoredPosition;
            var layout = (RectTransform)enemyFrame.parent;
            Vector2 offset = grab ? (Vector2)(layout.InverseTransformPoint(heroFrame.position) -
                layout.InverseTransformPoint(enemyFrame.position)) * .87f : Vector2.right * layout.rect.width * .13f;
            if (reduced) offset *= .08f;
            Rect facing = enemy.uvRect;
            striking = true;
            try
            {
                if (!grab) enemy.uvRect = new Rect(facing.x+facing.width,facing.y,-facing.width,facing.height);
                yield return Pose(thiefRun, .33f, home, home+offset);
                if (grab)
                {
                    yield return Pose(thiefGrab, .45f, home+offset, home+offset);
                    if (!failed) atGrip();
                }
                if (failed) yield return Pose(thiefSlip,.72f,home+offset,home+offset);
                if (move == ThiefMove.Fled)
                {
                    var puff = new GameObject("Escape smoke", typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
                    puff.rectTransform.SetParent(enemyFrame,false);
                    puff.rectTransform.anchorMin = Vector2.zero;
                    puff.rectTransform.anchorMax = Vector2.one;
                    puff.rectTransform.offsetMin = puff.rectTransform.offsetMax = Vector2.zero;
                    puff.texture = PrototypeArt.ReadTexture("NightThiefSmoke");
                    puff.raycastTarget = false;
                    if (thiefLoot) thiefLoot.gameObject.SetActive(false);
                    enemy.enabled = false;
                    try {
                        for(float t=0;t<1;t+=Time.unscaledDeltaTime/.45f) {
                            while (menuIsOpen?.Invoke()==true) yield return null;
                            puff.color = new Color(1,1,1,1-t);
                            puff.rectTransform.localScale = Vector3.one*(reduced?1:.65f+.75f*t);
                            yield return null;
                        }
                    } finally { Destroy(puff.gameObject); }
                }
                else
                {
                    enemy.uvRect = new Rect(enemy.uvRect.x+enemy.uvRect.width,facing.y,-enemy.uvRect.width,facing.height);
                    yield return Pose(thiefRun,.34f,home+offset,home);
                }
            }
            finally
            {
                enemyFrame.anchoredPosition=home;
                enemy.uvRect=facing;
                enemy.texture=enemyIdle;
                striking=false;
            }
            IEnumerator Pose(Texture2D[] frames,float duration,Vector2 from,Vector2 to)
            {
                for(float t=0;t<1;t+=Time.unscaledDeltaTime/duration)
                {
                    while (menuIsOpen?.Invoke()==true) yield return null;
                    enemy.texture=frames[Mathf.Min(frames.Length-1,(int)(t*frames.Length))];
                    enemyFrame.anchoredPosition=Vector2.Lerp(from,to,Mathf.SmoothStep(0,1,t));
                    yield return null;
                }
            }
        }
    }

    public sealed partial class BoardActors
    {
        private Sprite[] thiefStride;
        internal IEnumerator RunThiefTo(Transform body,Vector3 target,bool jump,bool reduced)
        {
            if (thiefStride == null)
                thiefStride=Array.ConvertAll(PrototypeArt.ReadFrames("NightThiefRun",6),frame=>CreateSprite(frame,.69f));
            var renderer=body.GetComponent<SpriteRenderer>();
            var start=body.position;
            renderer.flipX=target.x>start.x;
            for(float t=0;t<1;t+=Time.deltaTime/(reduced?.10f:.32f))
            {
                while(IsPaused) yield return null;
                body.position=Vector3.Lerp(start,target,t)+Vector3.up*(jump&&!reduced?.38f*Mathf.Sin(t*Mathf.PI):0);
                renderer.sprite=thiefStride[Mathf.Min(5,(int)(6*t))];
                yield return null;
            }
            body.position=target;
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
