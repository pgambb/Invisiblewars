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
        private Material markerMaterial;
        private MaterialPropertyBlock markerTexture;

        internal static string EnemyArtPrefix(BasicEnemy enemy) => enemy switch
        {
            BasicEnemy.Warrior => "BoardWarrior",
            BasicEnemy.Bowman => "BoardBowman",
            BasicEnemy.FalseProphet => "BoardProphet",
            BasicEnemy.FutureThug => "BoardThug",
            BasicEnemy.Firebrand or BasicEnemy.Hewer or BasicEnemy.RopeCutter or BasicEnemy.PitchBearer
                or BasicEnemy.ScaffoldWrecker or BasicEnemy.Overseer => "Board" + enemy,
            BasicEnemy.FalseGuide or BasicEnemy.CampInfiltrator or BasicEnemy.RavineAmbusher => "Board" + enemy,
            BasicEnemy.PossessedScout => "BoardRopeCutter",
            BasicEnemy.FalseMessenger => "BoardFalseGuide",
            BasicEnemy.ShepherdAmbusher => "BoardRavineAmbusher",
            BasicEnemy.ArmedInfiltrator => "BoardWarrior",
            _ => throw new System.ArgumentOutOfRangeException(nameof(enemy))
        };

        private System.Func<bool> paused;
        private bool IsPaused => paused?.Invoke() == true;

        public void Initialize(Transform hero, Transform[] boardSpaces, TMP_FontAsset font,
            BoardChapter chapter = BoardChapter.Genesis, System.Func<bool> isPaused = null)
        {
            spaces = boardSpaces;
            paused = isPaused;
            levelFont = font;
            var outlineShader = Resources.Load<Shader>("PrototypeArt/BoardActorOutline");
            if (outlineShader != null)
            {
                markerMaterial = new Material(outlineShader);
                markerTexture = new MaterialPropertyBlock();
            }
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
                BoardChapter.Jacob => ("BoardCinderHerald", "Sower of Strife Marker"),
                BoardChapter.Abraham => ("BoardFalseWitness", "False Witness Marker"),
                BoardChapter.Noah => ("BoardCinderHerald", "Cinder Herald Marker"),
                _ => ("BoardFallenAngel", "Fallen Angel Marker")
            };
            var boss = CreateMarker(markerName,
                CreateSprite(PrototypeArt.ReadTexture(bossArt), 1.18f));
            boss.transform.position = Position(BoardSpace.Boss);
            if (chapter == BoardChapter.Jacob)
            {
                var angel = CreateMarker("Wrestle the Angel", CreateSprite(PrototypeArt.ReadTexture("BoardFallenAngel"), 0.95f));
                angel.color = new Color(0.80f, 0.91f, 1f);
                angel.transform.position = Position(BoardSpace.JabbokBank);
                var ladder = new GameObject("Ladder Landmark").AddComponent<SpriteRenderer>();
                ladder.transform.SetParent(transform, false);
                ladder.transform.position = angel.transform.position + new Vector3(0.27f, 0.16f);
                ladder.transform.rotation = Quaternion.Euler(0f, 0f, -11f);
                ladder.sortingOrder = 6;
                ladder.sprite = CreateLadder();
            }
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
                AddLevelBadge(marker.transform, encounter.Level, encounter.IsPatrol);
                markers.Add(encounter, marker);
            }
        }

        private void AddLevelBadge(Transform marker, int level, bool patrol)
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
            badge.text = patrol ? $"> L{level}" : $"L{level}";
            badge.sortingOrder = 7;
        }

        public IEnumerator MoveHero(Vector3 destination)
        {
            Transform actor = heroImage.transform;
            Vector3 from = actor.position;
            if (!Mathf.Approximately(from.x, destination.x))
                heroImage.flipX = destination.x > from.x;

            for (float elapsed = 0f; elapsed < StepSeconds; elapsed += IsPaused ? 0f : Time.unscaledDeltaTime)
            {
                if (IsPaused) { yield return null; continue; }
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
                if (encounter.IsPatrol && !encounter.Defeated && !marker.name.StartsWith("Patrol:"))
                {
                    marker.name = $"Patrol: {encounter.Enemy}";
                    marker.transform.Find("Enemy Level").GetComponent<TextMeshPro>().text = $"> L{encounter.Level}";
                    marker.transform.Find("Encounter ground marker").GetComponent<SpriteRenderer>().color = new Color32(255, 186, 117, 255);
                }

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

            for (float elapsed = 0f; elapsed < totalSeconds; elapsed += IsPaused ? 0f : Time.unscaledDeltaTime)
            {
                if (IsPaused) { yield return null; continue; }
                foreach (var (marker, idle, walk, start, end, duration) in moves)
                {
                    float progress = Mathf.Clamp01(elapsed / duration);
                    marker.transform.position = Vector3.Lerp(start, end, progress);
                    SetMarkerSprite(marker, progress < 1f ? walk[(int)(elapsed * 14f) % walk.Length] ?? idle : idle);
                }
                yield return null;
            }
            foreach (var (marker, idle, _, _, end, _) in moves)
            {
                marker.transform.position = end;
                SetMarkerSprite(marker, idle);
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
            marker.sortingOrder = 6;
            if (markerMaterial != null)
                marker.sharedMaterial = markerMaterial;
            SetMarkerSprite(marker, sprite);
            var plate = new GameObject("Encounter ground marker").AddComponent<SpriteRenderer>();
            plate.transform.SetParent(marker.transform, false);
            plate.transform.localPosition = new Vector3(0f, 0.025f, 0f);
            plate.transform.localScale = new Vector3(0.48f, 0.21f, 1f);
            plate.sprite = MarkerPlate();
            plate.color = label.StartsWith("Patrol:") ? new Color32(255, 186, 117, 255) : new Color32(228, 213, 169, 225);
            plate.sortingOrder = 5;
            return marker;
        }

        private void SetMarkerSprite(SpriteRenderer marker, Sprite sprite)
        {
            if (marker.sprite == sprite)
                return;
            marker.sprite = sprite;
            if (markerMaterial != null && sprite != null)
            {
                markerTexture.SetTexture("_MainTex", sprite.texture);
                marker.SetPropertyBlock(markerTexture);
            }
        }

        private Sprite markerPlate;
        private Texture2D markerPlateTexture;
        private Texture2D ladderTexture;

        private Sprite CreateLadder()
        {
            const int width = 12;
            const int height = 22;
            ladderTexture = new Texture2D(width, height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                bool rail = x is 2 or 3 or 8 or 9;
                bool rung = x >= 2 && x <= 9 && y >= 3 && y <= 19 && y % 5 is 0 or 1;
                bool highlight = x is 2 or 8 || (rung && y % 5 == 1);
                ladderTexture.SetPixel(x, y, rail || rung
                    ? highlight ? new Color32(239, 210, 149, 255) : new Color32(128, 91, 56, 255)
                    : Color.clear);
            }
            ladderTexture.Apply();
            return CreateSprite(ladderTexture, 0.55f);
        }

        private Sprite MarkerPlate()
        {
            if (markerPlate != null)
                return markerPlate;
            const int size = 32;
            markerPlateTexture = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float distance = (new Vector2(x + 0.5f, y + 0.5f) - Vector2.one * size / 2f).magnitude;
                markerPlateTexture.SetPixel(x, y, distance > 15 ? Color.clear :
                    distance > 11 ? Color.white : new Color32(45, 27, 32, 240));
            }
            markerPlateTexture.Apply();
            markerPlate = Sprite.Create(markerPlateTexture, new Rect(0, 0, size, size), Vector2.one * 0.5f, size);
            sprites.Add(markerPlate);
            return markerPlate;
        }

        private Sprite CreateSprite(Texture2D texture, float height)
        {
            if (texture == null)
                return null;

            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.50f, 0.17f), texture.height / height, 0, SpriteMeshType.FullRect);
            sprites.Add(sprite);
            return sprite;
        }

        private void OnDestroy()
        {
            foreach (var sprite in sprites)
                Destroy(sprite);
            if (markerMaterial != null)
                Destroy(markerMaterial);
            if (markerPlateTexture != null)
                Destroy(markerPlateTexture);
            if (ladderTexture != null)
                Destroy(ladderTexture);
        }
    }
}
