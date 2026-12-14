using UnityEngine;

namespace InvisibleWars
{
    internal sealed partial class LivingBoard
    {
        private readonly SpriteRenderer[] flock = new SpriteRenderer[5];
        private readonly SpriteRenderer[] shadows = new SpriteRenderer[3];
        private float herdTime = -6f, flightTime = -16f;
        private bool westbound;

        private void BuildValley()
        {
            for (int i = 0; i < flock.Length; i++)
                flock[i] = Add(i == 4 ? "Lamb" : "Sheep " + (i+1),28,Vector2.zero,i == 4 ? .45f : .62f);
            for (int i = 0; i < shadows.Length; i++)
            {
                shadows[i] = Add("Bird shadow " + (i+1),30,Vector2.zero,.65f-i*.08f);
                shadows[i].color = new Color(.76f,.72f,.67f,.44f);
            }
        }

        private void ValleyWildlife(bool reduced, float dt)
        {
            if (!reduced)
            {
                herdTime += dt;
                flightTime += dt;
                if (herdTime > 34f)
                {
                    herdTime = -random.Next(20,40);
                    westbound = !westbound;
                }
                if (flightTime > 6f) flightTime = -random.Next(16,32);
            }
            for (int i = 0; i < flock.Length; i++)
            {
                var animal = flock[i];
                float lag = i == 4 ? .9f * Mathf.Pow(Mathf.Sin(Mathf.Clamp01(herdTime/26f)*Mathf.PI),2) : 0f;
                float x = reduced ? -5.7f+i*.58f : -9.6f + herdTime*.72f - i*.61f - lag;
                if (!reduced && westbound) x=-x;
                animal.gameObject.SetActive(reduced || (herdTime>=0 && Mathf.Abs(x)<9.4f));
                animal.flipX = !reduced && westbound;
                float y = -2.92f + (i%2)*.19f + .07f*Mathf.Sin(x*.8f);
                animal.transform.position = new Vector2(x,y);
                animal.sprite = atlas[28 + (reduced ? 0 : Mathf.FloorToInt(clock*(i==4?4:3)+i)%2)];
            }
            for (int i=0;i<shadows.Length;i++)
            {
                var bird = shadows[i];
                float x = -10.4f + flightTime*3.75f - i*.52f;
                bird.gameObject.SetActive(!reduced && flightTime>=0 && Mathf.Abs(x)<9.35f);
                bird.transform.position = new Vector2(x,-2.72f + x*.035f + (i%2)*.26f);
                bird.sprite = atlas[30 + (Mathf.Repeat(clock+i*.1f,2.7f)<.22f ? 1 : 0)];
            }
        }
    }
}