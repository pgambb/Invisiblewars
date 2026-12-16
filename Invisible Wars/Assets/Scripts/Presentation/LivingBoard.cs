using UnityEngine;

namespace InvisibleWars
{
    // Scenery has its own clock and random stream, independent of combat and dice.
    internal sealed partial class LivingBoard : MonoBehaviour
    {
        private BoardChapter chapter;
        private Sprite[] atlas;
        private float clock;
        private int moves;
        private float familyPhaseStarted;
        private Transform[] spaces;
        private System.Random random;
        private readonly SpriteRenderer[] people = new SpriteRenderer[3];
        private SpriteRenderer bread, beam, lamp;
        private SpriteRenderer door, hoist;
        private float nextStrike = 4f;
        private AudioSource wood;
        private AudioClip knock;
        private bool beamQueued;
        private float lift;
        private static readonly Vector2 Door = new(1.42f, .92f);

        internal void Setup(BoardChapter board, Transform[] route, int seed)
        {
            chapter = board;
            spaces = route;
            random = new System.Random(seed ^ 12043);
            var texture = Resources.Load<Texture2D>("PrototypeArt/LivingBoardDetails");
            int tile = texture.width / 8;
            atlas = new Sprite[8 * (texture.height / tile)];
            for (int i = 0; i < atlas.Length; i++)
                atlas[i] = Sprite.Create(texture, new Rect(i % 8 * tile, texture.height - (1 + i / 8) * tile, tile, tile),
                    new Vector2(.5f, .05f), tile, 0, SpriteMeshType.FullRect);
            if (board == BoardChapter.Genesis) BuildValley();
            if (board == BoardChapter.Noah)
            {
                BuildWorksite();
                transform.position = route[(int)BoardSpace.RidgePath].position + new Vector3(-2f, .8f, 0);
            }
            if (board == BoardChapter.Joseph) BuildCamp();
            if (board is BoardChapter.Abraham or BoardChapter.Jacob) BuildBrush();
            gameObject.SetActive(false);
        }

        private SpriteRenderer Add(string label, int cell, Vector2 foot, float size, int layer = -2)
        {
            var child = new GameObject(label);
            child.transform.SetParent(transform, false);
            child.transform.position = foot;
            child.transform.localScale = Vector3.one * size;
            var image = child.AddComponent<SpriteRenderer>();
            image.sortingOrder = layer;
            image.sprite = atlas[cell];
            return image;
        }

        private void BuildWorksite()
        {
            Add("Family hut", 15, Door, .93f, -3);
            door = Add("Closed door", 32, Door, .93f);
            hoist = Add("Guide rope", 33, new Vector2(3.27f,1.39f), .6f);
            lamp = Add("Door light", 19, Door + new Vector2(-.085f, .06f), .22f);
            Add("Timber cradle", 18, new Vector2(3.27f, 1.12f), .81f, -3);
            beam = Add("Scaffold beam", 16, new Vector2(3.27f, .91f), .94f);
            for (int i = 0; i < people.Length; i++)
                people[i] = Add("Noah family " + (i + 1), i * 5, Door, .50f + .025f * (2-i));
            bread = Add("Shared loaf", 17, Door, .17f);
            wood = gameObject.AddComponent<AudioSource>();
            wood.playOnAwake = false;
            const int samples = 2205;
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / 22050f;
                data[i] = Mathf.Exp(-t * 58f) * (Mathf.Sin(t * 1430f) + .35f * Mathf.Sin(t * 3080f)) * .55f;
            }
            knock = AudioClip.Create("Timber seated", samples, 1, 22050, false);
            knock.SetData(data, 0);
        }

        internal void Arrive(BoardSpace space)
        {
            if (chapter == BoardChapter.Noah && space == BoardSpace.Rejoin) beamQueued = true;
        }

        internal void SetDay(int completedMoves)
        {
            if (completedMoves != moves) familyPhaseStarted = clock;
            moves = completedMoves;
        }

        internal void Tick(bool visible, bool reduced, Vector2 hero, float dt, float volume)
        {
            if (visible != gameObject.activeSelf) gameObject.SetActive(visible);
            if (!visible) return;
            clock += dt;
            if (chapter == BoardChapter.Noah) FamilyDay(reduced, dt, volume);
            if (chapter == BoardChapter.Joseph) CampConversation(reduced, dt);
            if (watcher != null) WatchBrush(reduced, hero, dt);
            if (chapter == BoardChapter.Genesis) ValleyWildlife(reduced, dt);
        }

        private void FamilyDay(bool reduced, float dt, float volume)
        {
            int phase = moves;
            bool meal = phase == 12;
            bool home = phase < 4 || phase >= 18;
            bool work = !home && !meal;
            lamp.gameObject.SetActive(home);
            lamp.color = phase < 4 || phase >= 20 ? new Color(.78f,.63f,.51f) : Color.white;
            bread.gameObject.SetActive(meal);
            for (int i = 0; i < people.Length; i++)
            {
                var person = people[i];
                Vector2 target = home ? Door : meal ? new Vector2(2.02f + .29f*i,  .88f + .06f*(i%2)) :
                    new Vector2(2.65f + .33f*i, 1.04f + .09f*(i%2));
                Vector2 pos = person.transform.localPosition;
                var next = reduced ? target : Vector2.MoveTowards(pos, target, (.46f + .055f*i) * dt);
                person.transform.localPosition = next;
                bool walking = Vector2.Distance(next, target) > .025f;
                person.gameObject.SetActive(!home || walking);
                person.flipX = walking ? target.x < pos.x : meal ? i == 2 : i == 2 && lift == 0f;
                int beat = Mathf.FloorToInt(clock * 3f + i);
                int pose = walking ? 1 + beat % 2 : meal ? 4 : work && (reduced || beat % 4 == 0) ? 3 : 0;
                person.sprite = atlas[i*5 + pose];
            }
            door.gameObject.SetActive(home && !people[2].gameObject.activeSelf && !people[0].gameObject.activeSelf);
            if (work && clock >= nextStrike && Vector2.Distance(people[0].transform.localPosition,Door) > 1f)
            {
                wood.PlayOneShot(knock, volume * .11f);
                nextStrike = clock + 2.4f;
            }
            if (meal)
            {
                var holder = people[reduced ? 1 : Mathf.FloorToInt(clock * .62f) % 3];
                bread.transform.localPosition = holder.transform.localPosition + new Vector3(.06f,.19f);
            }
            if (beamQueued && (work || lift > 0) && lift < 1f)
            {
                float previous = lift;
                lift = reduced ? 1f : Mathf.Min(1f, lift + dt / 3.4f);
                beam.transform.localPosition = new Vector2(3.27f, .91f + .48f * Mathf.SmoothStep(0,1,lift));
                hoist.transform.localPosition = new Vector2(3.27f,1.39f + .48f*lift);
                hoist.transform.localScale = new Vector3(.6f,.6f-.48f*lift,1);
                beam.transform.rotation = Quaternion.Euler(0,0, reduced ? 0 : 12f * Mathf.Sin(lift * Mathf.PI));
                if (previous < .88f && lift >= .88f) wood.PlayOneShot(knock, volume * .22f);
                if (previous < 1f && lift >= 1f) wood.PlayOneShot(knock, volume * .15f);
            }
        }

        private void OnDestroy()
        {
            if (atlas != null) foreach (var sprite in atlas) Destroy(sprite);
            if (knock != null) Destroy(knock);
        }
    }
}