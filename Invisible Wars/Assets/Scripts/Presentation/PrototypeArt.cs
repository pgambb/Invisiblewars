using System.Collections;
using UnityEngine;

namespace InvisibleWars
{
    public sealed class PrototypeArt : MonoBehaviour
    {
        private const string ResourcePath = "PrototypeArt/";
        private const int ChestFrames = 5;
        private const float SpriteFrameSeconds = 1f / 12f;

        private MaterialPropertyBlock tileTexture;
        private readonly Vector3[] faceNormals = new Vector3[6];
        private GameObject die, secondDie, winnerFrame, secondWinnerFrame;
        private Sprite diceBracketSprite;
        private Material dieMaterial;
        private Material tileMaterial;
        private Mesh tileMesh;
        private MeshRenderer chest;
        private Texture2D[] chestFrames;
        private Coroutine chestAnimation;
        private PrototypeAudio sound;
        private System.Func<bool> paused;
        private float MapDelta => paused?.Invoke() == true ? 0f : Time.unscaledDeltaTime;

        public void Initialize(Transform treasureSpace, Transform innSpace, PrototypeAudio audio, System.Func<bool> isPaused = null)
        {
            sound = audio;
            paused = isPaused;
            CreateBoardTiles(treasureSpace, innSpace);
            CreateDie();
        }

        public static string HeroPrefix(HeroOccupation occupation) => occupation switch
        {
            HeroOccupation.ProdigalSon => "BoardProdigalSon",
            HeroOccupation.BibleScholar => "BoardScholar",
            HeroOccupation.Archaeologist => "BoardArchaeologist",
            HeroOccupation.Watchman => "BoardWatchman",
            HeroOccupation.Psalmist => "BoardPsalmist",
            HeroOccupation.Minister => "BoardMinister",
            _ => "BoardHero"
        };

        public IEnumerator RollDie(int result) => RollDice(result, 0, false);

        public void ShakeDice(float elapsed, bool two, bool reducedMotion)
        {
            if (die == null)
                return;
            SetDiceVisibility(two);
            PoseHeldDie(die.transform, elapsed, 0, reducedMotion);
            if (two)
                PoseHeldDie(secondDie.transform, elapsed, 1, reducedMotion);
        }

        private void SetDiceVisibility(bool two)
        {
            die.SetActive(true);
            secondDie.SetActive(two);
        }

        private static Vector3 DicePosition(int index, bool two, float progress)
        {
            float from = index == 0 ? -2.3f : -1.07f;
            float to = !two ? 1.55f : index == 0 ? .89f : 2.23f;
            return new Vector3(Mathf.Lerp(from, to, progress), index == 0 ? .55f : .30f, -1.4f);
        }

        private static void PoseHeldDie(Transform model, float elapsed, int index, bool reduced)
        {
            float time = reduced ? 0f : elapsed;
            model.localPosition = DicePosition(index, true, 0f) + HeldOffset(time, index);
            model.localRotation = HeldTumble(time, index);
        }

        private static Vector3 HeldOffset(float time, int index)
        {
            float pressure = Mathf.Clamp01(time * 12f);
            return new Vector3(.085f * Mathf.Sin(time * 31f + index * 2.4f),
                .072f * Mathf.Sin(time * 38f + index * 1.6f), 0f) * pressure;
        }

        private static Quaternion HeldTumble(float time, int index) =>
            Quaternion.Euler(21f + (1120f - index * 211f) * time,
                -29f + index * 72f + (867f + index * 199f) * time,
                12f + index * 19f - (432f + index * 113f) * time);

        public void AnchorDice(Transform camera)
        {
            if (die == null) return;
            var anchor = new GameObject("Following dice").transform;
            anchor.SetParent(camera,false);
            anchor.localPosition = new Vector3(0,0,-camera.position.z);
            foreach (var piece in new[] {die,secondDie,winnerFrame,secondWinnerFrame})
                if (piece != null) piece.transform.SetParent(anchor,false);
        }

        public void EndDiceShake()
        {
            if (die != null)
                die.SetActive(false);
            if (secondDie != null)
                secondDie.SetActive(false);
            if (winnerFrame != null)
                winnerFrame.SetActive(false);
            if (secondWinnerFrame != null)
                secondWinnerFrame.SetActive(false);
        }

        public IEnumerator RollDice(int first, int second, bool reducedMotion, System.Action onSettled = null,
            float? heldSeconds = null)
        {
            if (die == null)
            {
                onSettled?.Invoke();
                yield break;
            }

            bool two = second > 0;
            var camera = Camera.main;
            Vector3 towardCamera = camera != null ? -camera.transform.forward : Vector3.back;
            Vector3 normal = transform.InverseTransformDirection(towardCamera);
            Quaternion firstFace = Quaternion.FromToRotation(faceNormals[first - 1], normal);
            Quaternion secondFace = two ? Quaternion.FromToRotation(faceNormals[second - 1], normal) : Quaternion.identity;
            SetDiceVisibility(two);
            sound.PlayDiceRoll();

            const float duration = .92f;
            const int hops = 3;
            int lastContact = 0;
            for (float elapsed = 0f; !reducedMotion && elapsed < duration; elapsed += MapDelta)
            {
                float progress = elapsed / duration;
                int contact = Mathf.FloorToInt(progress * hops);
                if (contact > lastContact)
                {
                    sound.PlayDiceBounce(contact);
                    lastContact = contact;
                }
                PoseRollingDie(die.transform, progress, elapsed, hops, firstFace, 0, two, heldSeconds);
                if (two)
                    PoseRollingDie(secondDie.transform, progress, elapsed, hops, secondFace, 1, true, heldSeconds);
                yield return null;
            }

            Settle(die.transform, DicePosition(0, two, 1f), firstFace);
            if (two)
            {
                Settle(secondDie.transform, DicePosition(1, true, 1f), secondFace);
                winnerFrame.transform.localPosition = DicePosition(0, true, 1f) + Vector3.back * .45f;
                secondWinnerFrame.transform.localPosition = DicePosition(1, true, 1f) + Vector3.back * .45f;
                winnerFrame.SetActive(first <= second);
                secondWinnerFrame.SetActive(second <= first);
            }
            sound.PlayDiceSettle();
            onSettled?.Invoke();
            yield return WaitOnBoard(two ? .90f : .50f);
            EndDiceShake();
        }

        private static void PoseRollingDie(Transform model, float progress, float elapsed, int hops, Quaternion settled,
            int index, bool two, float? heldSeconds)
        {
            float travel = 1f - Mathf.Pow(1f - progress, 2f);
            float bounce = Mathf.Abs(Mathf.Sin(progress * Mathf.PI * hops)) * (1f - progress) * (index == 0 ? .85f : .59f);
            model.localPosition = DicePosition(index, two, travel) + Vector3.up * bounce;
            float spin = Mathf.Min(progress, .76f);
            var tumble = Quaternion.Euler(17f + (730f - index * 178f) * spin,
                -20f + index * 32f + (470f - index * 102f) * spin, (190f + index * 106f) * spin);
            if (heldSeconds is float releasedAt)
            {
                model.localPosition += HeldOffset(releasedAt, index) * (1f - Mathf.SmoothStep(0f, 1f, progress * 4f));
                tumble = HeldTumble(releasedAt + elapsed * (1f - .44f * progress), index);
            }
            float finish = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.70f, 1f, progress));
            model.localRotation = Quaternion.Slerp(tumble, settled, finish);
        }

        private static void Settle(Transform model, Vector3 position, Quaternion rotation)
        {
            model.localPosition = position;
            model.localRotation = rotation;
        }


        private IEnumerator WaitOnBoard(float seconds)
        {
            for (float elapsed = 0f; elapsed < seconds; elapsed += MapDelta)
                yield return null;
        }

        public void PlaceTreasure(Transform space)
        {
            if (chest == null) return;
            chest.transform.SetParent(space, true);
            chest.transform.position = space.position + Vector3.back * .02f;
        }

        private readonly System.Collections.Generic.Dictionary<BoardSpace, MeshRenderer> extraChests = new();

        internal void PlaceExplorationChests(BoardRun run, Transform[] spaces)
        {
            foreach (var old in extraChests.Values) Destroy(old.gameObject);
            extraChests.Clear();
            PlaceTreasure(spaces[(int)run.EdenChestSpace]);
            foreach (var site in run.ChestSpaces)
            {
                if (site == run.EdenChestSpace) continue;
                var marker = Instantiate(chest, spaces[(int)site]);
                marker.transform.localPosition = chest.transform.localPosition;
                SetTileTexture(marker, chestFrames[0]);
                extraChests.Add(site, marker);
            }
        }

        internal void RefreshExplorationChests(BoardRun run)
        {
            SetTreasureDiscovered(run.ChestVisible(run.EdenChestSpace));
            foreach (var entry in extraChests)
                entry.Value.forceRenderingOff = !run.ChestVisible(entry.Key);
        }

        internal void OpenExplorationChest(BoardSpace site)
        {
            if (extraChests.TryGetValue(site,out var marker)) SetTileTexture(marker,chestFrames[chestFrames.Length-1]);
            else OpenTreasure();
        }

        public void SetTreasureDiscovered(bool discovered)
        {
            if (chest != null) chest.forceRenderingOff = !discovered;
        }

        public void ShowTreasure(bool visible)
        {
            if (chest != null) chest.gameObject.SetActive(visible);
        }

        public void OpenTreasure()
        {
            if (chest != null && chestAnimation == null)
                chestAnimation = StartCoroutine(AnimateTreasure());
        }

        public void ResetBoard()
        {
            ShowTreasure(true);
            if (chestAnimation != null)
            {
                StopCoroutine(chestAnimation);
                chestAnimation = null;
            }

            if (chest != null)
                SetTileTexture(chest, chestFrames[0]);
        }

        private void CreateDie()
        {
            var model = Resources.Load<GameObject>(ResourcePath + "BoardDie");
            var shader = Resources.Load<Shader>(ResourcePath + "BoardDieSurface");
            if (model == null || shader == null)
                return;

            die = Instantiate(model, transform);
            die.name = "Rolling Board Die";
            var renderers = die.GetComponentsInChildren<MeshRenderer>();
            var body = System.Array.Find(renderers, item => item.name.StartsWith("Ivory", System.StringComparison.Ordinal));
            if (body == null)
            {
                Destroy(die);
                die = null;
                return;
            }

            float size = Mathf.Max(body.bounds.size.x, body.bounds.size.y, body.bounds.size.z);
            die.transform.localScale *= 0.86f / size;
            Vector3 center = die.transform.InverseTransformPoint(body.bounds.center);
            dieMaterial = new Material(shader);
            var tint = new MaterialPropertyBlock();
            foreach (var mesh in renderers)
            {
                mesh.sharedMaterial = dieMaterial;
                tint.SetColor("_Tint", mesh == body ? new Color32(246, 220, 162, 255) : new Color32(25, 30, 43, 255));
                mesh.SetPropertyBlock(tint);
            }

            for (int i = 0; i < faceNormals.Length; i++)
            {
                string prefix = $"Face_{i + 1}_Pip_";
                Vector3 sum = Vector3.zero;
                int count = 0;
                foreach (var mesh in renderers)
                {
                    if (!mesh.name.StartsWith(prefix, System.StringComparison.Ordinal))
                        continue;

                    sum += die.transform.InverseTransformPoint(mesh.bounds.center);
                    count++;
                }

                if (count == 0)
                {
                    Debug.LogError($"The board die is missing face {i + 1}.");
                    Destroy(die);
                    die = null;
                    return;
                }

                faceNormals[i] = (sum / count - center).normalized;
            }

            secondDie = Instantiate(die, transform);
            secondDie.name = "Violet Board Die";
            foreach (var mesh in secondDie.GetComponentsInChildren<MeshRenderer>())
            {
                bool isBody = mesh.name.StartsWith("Ivory", System.StringComparison.Ordinal);
                tint.SetColor("_Tint", isBody ? new Color32(135, 91, 177, 255) : new Color32(248, 230, 191, 255));
                mesh.SetPropertyBlock(tint);
            }
            var white = Texture2D.whiteTexture;
            diceBracketSprite = Sprite.Create(white, new Rect(0, 0, white.width, white.height), Vector2.one / 2f, white.width);
            winnerFrame = CreateDiceBracket("Ivory die selected");
            secondWinnerFrame = CreateDiceBracket("Violet die selected");
            EndDiceShake();
        }

        private GameObject CreateDiceBracket(string name)
        {
            var bracket = new GameObject(name);
            bracket.transform.SetParent(transform, false);
            foreach (float x in new[] { -.52f, .52f })
            foreach (float y in new[] { -.52f, .52f })
            {
                AddBracketStroke(bracket.transform, new Vector2(x - Mathf.Sign(x) * .11f, y), new Vector2(.22f, .045f));
                AddBracketStroke(bracket.transform, new Vector2(x, y - Mathf.Sign(y) * .11f), new Vector2(.045f, .22f));
            }
            return bracket;
        }

        private void AddBracketStroke(Transform bracket, Vector2 center, Vector2 dimensions)
        {
            var stroke = new GameObject("Selection corner").AddComponent<SpriteRenderer>();
            stroke.transform.SetParent(bracket, false);
            stroke.transform.localPosition = center;
            stroke.transform.localScale = new Vector3(dimensions.x, dimensions.y, 1f);
            stroke.sprite = diceBracketSprite;
            stroke.sortingOrder = 10;
            stroke.color = new Color32(255, 224, 132, 255);
        }


        private IEnumerator AnimateTreasure()
        {
            foreach (var frame in chestFrames)
            {
                if (frame != null)
                    SetTileTexture(chest, frame);
                yield return WaitOnBoard(SpriteFrameSeconds);
            }

            chestAnimation = null;
        }

        internal static Texture2D ReadTexture(string name)
        {
            if(name.Contains("Watchman"))return WatchAssets.Actor(name);
            var texture = Resources.Load<Texture2D>(ResourcePath + name);
            if (texture != null)
                texture.filterMode = FilterMode.Point;
            return texture;
        }

        internal static Texture2D[] ReadFrames(string name, int count)
        {
            var frames = new Texture2D[count];
            for (int i = 0; i < frames.Length; i++)
                frames[i] = ReadTexture($"{name}_{i:00}");
            return frames;
        }

        private void CreateBoardTiles(Transform treasureSpace, Transform innSpace)
        {
            var shader = Resources.Load<Shader>(ResourcePath + "BoardTileSurface");
            if (shader == null)
                return;

            tileMaterial = new Material(shader);
            tileTexture = new MaterialPropertyBlock();
            const float edge = 0.43f;
            tileMesh = new Mesh
            {
                vertices = new[] { new Vector3(-edge, -edge), new Vector3(edge, -edge),
                    new Vector3(-edge, edge), new Vector3(edge, edge) },
                uv = new[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one },
                triangles = new[] { 0, 2, 1, 1, 2, 3 }
            };
            tileMesh.RecalculateBounds();
            chestFrames = ReadFrames("Treasure", ChestFrames);
            chest = AddTile(treasureSpace, "Treasure Art", chestFrames[0]);
            AddTile(innSpace, "Inn Art", ReadTexture("InnTile"));
        }

        private MeshRenderer AddTile(Transform space, string name, Texture2D texture)
        {
            if (texture == null)
                return null;

            var original = space.GetComponent<SpriteRenderer>();
            var tile = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)).GetComponent<MeshRenderer>();
            tile.transform.SetPositionAndRotation(space.position + Vector3.back * 0.02f, Quaternion.identity);
            tile.transform.SetParent(space, true);
            tile.transform.localScale *= .77f;
            tile.GetComponent<MeshFilter>().sharedMesh = tileMesh;
            tile.sortingLayerID = original.sortingLayerID;
            tile.sortingOrder = 4;
            tile.sharedMaterial = tileMaterial;
            SetTileTexture(tile, texture);
            original.enabled = false;
            return tile;
        }

        private void SetTileTexture(MeshRenderer tile, Texture2D texture)
        {
            tileTexture.SetTexture("_MainTex", texture);
            tile.SetPropertyBlock(tileTexture);
        }

        private void OnDestroy()
        {
            if (dieMaterial != null)
                Destroy(dieMaterial);
            if (tileMaterial != null)
                Destroy(tileMaterial);
            if (diceBracketSprite != null)
                Destroy(diceBracketSprite);
            if (tileMesh != null)
                Destroy(tileMesh);
        }
    }
}
