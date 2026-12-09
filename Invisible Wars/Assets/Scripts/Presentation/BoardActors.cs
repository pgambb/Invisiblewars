using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace InvisibleWars
{
    public sealed class BoardActors : MonoBehaviour
    {
        private const float StepSeconds = 0.32f;
        private readonly List<Sprite> sprites = new List<Sprite>();
        private readonly Dictionary<BoardEncounter, SpriteRenderer> markers = new Dictionary<BoardEncounter, SpriteRenderer>();
        private readonly Dictionary<BasicEnemy, Sprite> enemySprites = new Dictionary<BasicEnemy, Sprite>();
        private readonly Dictionary<BasicEnemy, Sprite[]> patrolWalks = new Dictionary<BasicEnemy, Sprite[]>();
        private SpriteRenderer heroImage;
        private Sprite heroIdle;
        private Sprite[] heroWalk;
        private Transform[] spaces;
        private TMP_FontAsset levelFont;

        internal static string EnemyArtPrefix(BasicEnemy enemy) => enemy switch
        {
            BasicEnemy.Warrior => "BoardWarrior",
            BasicEnemy.Bowman => "BoardBowman",
            BasicEnemy.FalseProphet => "BoardProphet",
            BasicEnemy.FutureThug => "BoardThug",
            BasicEnemy.Firebrand or BasicEnemy.Hewer or BasicEnemy.RopeCutter or BasicEnemy.PitchBearer
                or BasicEnemy.ScaffoldWrecker or BasicEnemy.Overseer => "Board" + enemy,
            BasicEnemy.FalseGuide or BasicEnemy.CampInfiltrator or BasicEnemy.RavineAmbusher => "Board" + enemy,
            _ => throw new System.ArgumentOutOfRangeException(nameof(enemy))
        };

        public void Initialize(Transform hero, Transform[] boardSpaces, TMP_FontAsset font, BoardChapter chapter = BoardChapter.Genesis)
        {
            spaces = boardSpaces;
            levelFont = font;
            heroImage = hero.gameObject.AddComponent<SpriteRenderer>();
            heroImage.sortingOrder = 7;
            SetOccupation(HeroOccupation.FutureWarrior);
            foreach (BasicEnemy enemy in System.Enum.GetValues(typeof(BasicEnemy)))
            {
                string prefix = EnemyArtPrefix(enemy);
                enemySprites.Add(enemy, CreateSprite(PrototypeArt.ReadTexture(prefix), 0.91f));
                patrolWalks.Add(enemy, System.Array.ConvertAll(PrototypeArt.ReadFrames(prefix + "Walk", 6),
                    frame => CreateSprite(frame, 0.91f)));
            }

            var (bossArt, markerName) = chapter switch
            {
                BoardChapter.Abraham => ("BoardFalseWitness", "False Witness Marker"),
                BoardChapter.Noah => ("BoardCinderHerald", "Cinder Herald Marker"),
                _ => ("BoardFallenAngel", "Fallen Angel Marker")
            };
            var boss = CreateMarker(markerName,
                CreateSprite(PrototypeArt.ReadTexture(bossArt), 1.18f));
            boss.transform.position = Position(BoardSpace.Boss);
        }

        public void SetOccupation(HeroOccupation occupation)
        {
            if (heroWalk != null)
            {
                ReleaseSprite(heroIdle);
                foreach (var frame in heroWalk)
                    ReleaseSprite(frame);
            }
            string prefix = PrototypeArt.HeroPrefix(occupation);
            heroIdle = CreateSprite(PrototypeArt.ReadTexture(prefix + "Idle"), 1.08f);
            var walk = PrototypeArt.ReadFrames(prefix + "Walk", 6);
            heroWalk = System.Array.ConvertAll(walk, frame => CreateSprite(frame, 1.08f));
            heroImage.sprite = heroIdle;
            heroImage.flipX = true;
        }

        private void ReleaseSprite(Sprite sprite)
        {
            if (sprite != null)
            {
                sprites.Remove(sprite);
                Destroy(sprite);
            }
        }

        public void Reset(BoardEncounters encounters)
        {
            foreach (var marker in markers.Values)
            {
                marker.gameObject.SetActive(false);
                Destroy(marker.gameObject);
            }
            markers.Clear();

            heroImage.sprite = heroIdle;
            heroImage.flipX = true;
            foreach (var encounter in encounters.All)
            {
                string name = encounter.IsPatrol ? $"Patrol: {encounter.Enemy}" : $"Camp: {encounter.Enemy}";
                var marker = CreateMarker(name, enemySprites[encounter.Enemy]);
                marker.transform.position = Position(encounter.Space);
                if (encounter.Level > 1)
                    AddLevelBadge(marker.transform, encounter.Level);
                markers.Add(encounter, marker);
            }
        }

        private void AddLevelBadge(Transform marker, int level)
        {
            var badge = new GameObject("Enemy Level").AddComponent<TextMeshPro>();
            badge.transform.SetParent(marker, false);
            badge.transform.localPosition = new Vector3(0.23f, 0.48f, 0);
            badge.rectTransform.sizeDelta = new Vector2(0.42f, 0.24f);
            badge.font = levelFont;
            badge.fontSize = 1.9f;
            badge.alignment = TextAlignmentOptions.Center;
            badge.color = new Color32(255, 235, 170, 255);
            badge.outlineWidth = 0.25f;
            badge.text = $"L{level}";
            badge.sortingOrder = 7;
        }

        public IEnumerator MoveHero(Vector3 destination)
        {
            Transform actor = heroImage.transform;
            Vector3 from = actor.position;
            if (!Mathf.Approximately(from.x, destination.x))
                heroImage.flipX = destination.x > from.x;

            for (float elapsed = 0f; elapsed < StepSeconds; elapsed += Time.unscaledDeltaTime)
            {
                float progress = elapsed / StepSeconds;
                actor.position = Vector3.Lerp(from, destination, progress);
                int frame = Mathf.Min((int)(progress * heroWalk.Length), heroWalk.Length - 1);
                heroImage.sprite = heroWalk[frame] != null ? heroWalk[frame] : heroIdle;
                yield return null;
            }
            actor.position = destination;
            heroImage.sprite = heroIdle;
        }

        public IEnumerator MovePatrols()
        {
            var moves = new List<(SpriteRenderer Marker, Sprite Idle, Sprite[] Walk, Vector3 Start, Vector3 End, float Duration)>();
            float totalSeconds = 0f;
            foreach (var (encounter, marker) in markers)
            {
                Vector3 destination = Position(encounter.Space);
                if (encounter.IsPatrol && !encounter.Defeated && marker.transform.position != destination)
                {
                    Vector3 start = marker.transform.position;
                    float duration = Mathf.Clamp(Vector3.Distance(start, destination) / 8f, 0.38f, 1.15f);
                    if (!Mathf.Approximately(start.x, destination.x))
                        marker.flipX = destination.x > start.x;
                    moves.Add((marker, enemySprites[encounter.Enemy], patrolWalks[encounter.Enemy], start, destination, duration));
                    totalSeconds = Mathf.Max(totalSeconds, duration);
                }
            }

            if (moves.Count == 0)
                yield break;

            for (float elapsed = 0f; elapsed < totalSeconds; elapsed += Time.unscaledDeltaTime)
            {
                foreach (var (marker, idle, walk, start, end, duration) in moves)
                {
                    float progress = Mathf.Clamp01(elapsed / duration);
                    marker.transform.position = Vector3.Lerp(start, end, progress);
                    marker.sprite = progress < 1f ? walk[(int)(elapsed * 14f) % walk.Length] ?? idle : idle;
                }
                yield return null;
            }
            foreach (var (marker, idle, _, _, end, _) in moves)
            {
                marker.transform.position = end;
                marker.sprite = idle;
            }
        }

        public void Remove(BoardEncounter encounter)
        {
            if (encounter != null && markers.TryGetValue(encounter, out var marker))
                marker.gameObject.SetActive(false);
        }

        private Vector3 Position(BoardSpace space) =>
            spaces[(int)space].position + new Vector3(0f, 0.11f, 0f);

        private SpriteRenderer CreateMarker(string label, Sprite sprite)
        {
            var marker = new GameObject(label).AddComponent<SpriteRenderer>();
            marker.transform.SetParent(transform, false);
            marker.sprite = sprite;
            marker.sortingOrder = 6;
            return marker;
        }

        private Sprite CreateSprite(Texture2D texture, float height)
        {
            if (texture == null)
                return null;

            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.50f, 0.17f), texture.height / height);
            sprites.Add(sprite);
            return sprite;
        }

        private void OnDestroy()
        {
            foreach (var sprite in sprites)
                Destroy(sprite);
        }
    }
}
