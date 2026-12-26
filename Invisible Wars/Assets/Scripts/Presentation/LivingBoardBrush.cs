using System.Collections.Generic;
using UnityEngine;

namespace InvisibleWars
{
    internal sealed partial class LivingBoard
    {
        private readonly List<Vector2> bushes = new();
        private SpriteRenderer watcher;
        private int occupied = -1, glimpses;
        private float watchTime, quiet = 3.5f, nearestApproach;

        private float RouteClearance(Vector2 spot)
        {
            float minimum = float.PositiveInfinity;
            for (int i = 0; i < spaces.Length; i++)
            {
                Vector2 start = spaces[i].position;
                minimum = Mathf.Min(minimum, Vector2.Distance(start, spot));
                foreach (var exit in BoardRun.Exits((BoardSpace)i, chapter))
                {
                    Vector2 edge = (Vector2)spaces[(int)exit].position - start;
                    float along = Vector2.Dot(spot-start,edge) / Mathf.Max(.0001f,edge.sqrMagnitude);
                    minimum = Mathf.Min(minimum, Vector2.Distance(spot,start + Mathf.Clamp01(along)*edge));
                }
            }
            return minimum;
        }

        internal Vector3 ThiefBush(Vector3 foot)
        {
            // Pick an off-road landing on the camera-facing side of the yard.
            Vector2 spot = (Vector2)foot + Vector2.up * .85f;
            for (int i=0;i<10;i++)
            {
                float angle = (i + .5f) * Mathf.PI * .2f;
                Vector2 candidate = (Vector2)foot + new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*.9f;
                if (Mathf.Abs(candidate.x)<7.6f && Mathf.Abs(candidate.y)<3.6f && RouteClearance(candidate)>.36f)
                { spot=candidate; break; }
            }
            Add("Yard brush", 25, spot, .78f, 5);
            return spot;
        }

        private void BuildBrush()
        {
            var scenery=GetComponentInParent<AdventureRoads>()?.Definition.scenery;
            bool OverlapsScenery(Vector2 spot)
            {
                if(scenery==null)return false;
                foreach(var prop in scenery)
                    if(Mathf.Abs(spot.x-prop.position.x)<prop.Width*.5f+.34f &&
                       spot.y>prop.position.y-prop.height*prop.pivot.y-.6f &&
                       spot.y<prop.position.y+prop.height*(1-prop.pivot.y))return true;
                return false;
            }
            for (int i = 0; i < spaces.Length; i++)
            {
                Vector2 origin = spaces[i].position;
                for (int k = 0; k < 12; k++)
                {
                    float angle = (i * 2.4f + k * .524f);
                    var spot = origin + new Vector2(Mathf.Cos(angle),Mathf.Sin(angle)) * 1.17f;
                    bool outside = BoardRun.UsesExploration(chapter)
                        ? Mathf.Abs(spot.x) > 26f || Mathf.Abs(spot.y) > 14f
                        : Mathf.Abs(spot.x) > 7.8f || spot.y < -3.2f || spot.y > .48f;
                    if (outside || OverlapsScenery(spot) ||
                        bushes.Exists(p => Vector2.Distance(p,spot)<1.82f) || RouteClearance(spot)<.88f) continue;
                    bushes.Add(spot);
                    var leaves = Add("Wayside bush " + bushes.Count,25,spot,.71f + .045f*(i%4));
                    leaves.flipX = i%2 == 1;
                    if (chapter == BoardChapter.Jacob) leaves.color = new Color(.62f,.66f,.71f);
                    break;
                }
            }
            bool scout = chapter == BoardChapter.Jacob;
            watcher = Add(scout ? "Hidden lookout" : "Watching eyes",scout ? 27 : 26,Vector2.zero,
                scout ? .70f : .32f,scout ? -3 : -1);
            watcher.gameObject.SetActive(false);
        }

        private void WatchBrush(bool reduced, Vector2 hero, float dt)
        {
            if (bushes.Count < 2) return;
            if (quiet > 0)
            {
                quiet -= dt;
                watcher.gameObject.SetActive(false);
                return;
            }
            if (watchTime == 0)
            {
                int first=-1, second=-1;
                for (int i=0;i<bushes.Count;i++)
                {
                    if (i==occupied) continue;
                    float distance = (hero-bushes[i]).sqrMagnitude;
                    if (first<0 || distance < (hero-bushes[first]).sqrMagnitude) { second=first; first=i; }
                    else if(second<0 || distance < (hero-bushes[second]).sqrMagnitude) second=i;
                }
                if(first<0)return;
                occupied = glimpses==0 && second>=0 && random.Next(3)==0 ? second : first;
                nearestApproach = Vector2.Distance(hero,bushes[occupied]);
            }
            watchTime += dt;
            float distanceNow = Vector2.Distance(hero,bushes[occupied]);
            bool approached = watchTime > .5f && distanceNow < nearestApproach - .35f;
            if (approached || watchTime > 4.6f)
            {
                watchTime=0;
                glimpses=(glimpses+1)%3;
                quiet=glimpses==0 ? 8f+random.Next(5) : 1.35f;
                watcher.gameObject.SetActive(false);
                return;
            }
            bool scout = chapter == BoardChapter.Jacob;
            float peek = reduced ? 1f : Mathf.Clamp01(Mathf.Min(watchTime,4.6f-watchTime)*2.5f);
            watcher.transform.position = bushes[occupied] + (scout ? new Vector2(.14f, .02f+.23f*peek) : new Vector2(0,.20f));
            watcher.flipX = scout && ((hero.x < bushes[occupied].x) ^ (watchTime > 2.7f && !reduced));
            watcher.gameObject.SetActive(scout || reduced || !(watchTime>1.9f && watchTime<2.10f));
        }
    }
}