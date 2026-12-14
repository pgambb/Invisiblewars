using UnityEngine;

namespace InvisibleWars
{
    internal sealed partial class LivingBoard
    {
        // The well, market awning and houses share a yard above the caravan road.
        private static readonly Vector2[] CampSpots = { new(-7.18f,.10f), new(-6.55f,-.65f), new(-4.29f,-.66f) };
        private readonly int[] station = { 0, 1, 2 };
        private SpriteRenderer bubble;
        private int speaker, listener = 1;
        private float talkTime;

        private void BuildCamp()
        {
            for (int i = 0; i < people.Length; i++)
                people[i] = Add("Camp villager " + (i+1), i * 5, CampSpots[i], .52f);
            bubble = Add("Conversation", 24, Vector2.zero, .31f);
            bubble.gameObject.SetActive(false);
        }

        private void CampConversation(bool reduced, float dt)
        {
            var teller = people[speaker];
            var hearer = people[listener];
            Vector2 destination = CampSpots[station[listener]];
            float side = station[speaker] < station[listener] ? -1 : 1;
            Vector2 target = destination + new Vector2(side * .34f, -.045f);
            bool arrived = true;
            for (int i = 0; i < people.Length; i++)
            {
                var person = people[i];
                Vector2 goal = i == speaker ? target : CampSpots[station[i]];
                Vector2 pos = person.transform.position;
                Vector2 next = reduced ? goal : Vector2.MoveTowards(pos, goal, .65f * dt);
                bool walking = Vector2.Distance(next,goal) > .01f;
                if (walking) person.flipX = goal.x < pos.x;
                person.transform.position = next;
                person.sprite = atlas[i*5 + (walking ? 1 + Mathf.FloorToInt(clock * 4) % 2 : 0)];
                if (i == speaker) arrived = !walking;
            }
            if (arrived)
            {
                talkTime += dt;
                teller.flipX = side > 0;
                hearer.flipX = !teller.flipX;
            }
            bubble.gameObject.SetActive(arrived && ((talkTime > .45f && talkTime < 1.95f) ||
                (talkTime > 2.35f && talkTime < 3.8f)));
            var talking = talkTime < 2 ? teller : hearer;
            bubble.transform.position = talking.transform.position + new Vector3(.035f, .42f);
            if (talkTime < 4.65f) return;
            // The former listener carries the news. The previous speaker heads home.
            int previous = speaker;
            speaker = listener;
            listener = 3 - previous - speaker;
            talkTime = 0;
        }
    }
}