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
        private GameObject die;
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
            HeroOccupation.BibleScholar => "BoardScholar",
            HeroOccupation.Archaeologist => "BoardArchaeologist",
            HeroOccupation.Minister => "BoardMinister",
            _ => "BoardHero"
        };

        public IEnumerator RollDie(int result)
        {
            if (die == null)
                yield break;

            var camera = Camera.main;
            Vector3 towardCamera = camera != null ? -camera.transform.forward : Vector3.back;
            Vector3 localTowardCamera = transform.InverseTransformDirection(towardCamera);
            Quaternion settled = Quaternion.FromToRotation(faceNormals[result - 1], localTowardCamera);
            die.SetActive(true);
            sound.PlayDiceRoll();

            const float duration = 0.92f;
            const int hops = 3;
            int lastContact = 0;
            for (float elapsed = 0f; elapsed < duration; elapsed += MapDelta)
            {
                float progress = elapsed / duration;
                int contact = Mathf.FloorToInt(progress * hops);
                if (contact > lastContact)
                {
                    sound.PlayDiceBounce(contact);
                    lastContact = contact;
                }
                float travel = 1f - Mathf.Pow(1f - progress, 2f);
                float bounce = Mathf.Abs(Mathf.Sin(progress * Mathf.PI * hops)) * (1f - progress) * 0.85f;
                die.transform.localPosition = new Vector3(Mathf.Lerp(-2.3f, 1.55f, travel), 0.55f + bounce, -1.4f);
                float spin = Mathf.Min(progress, 0.76f);
                var tumble = Quaternion.Euler(24f + 730f * spin, 470f * spin, 190f * spin);
                float finish = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.70f, 1f, progress));
                die.transform.localRotation = Quaternion.Slerp(tumble, settled, finish);
                yield return null;
            }

            die.transform.localPosition = new Vector3(1.55f, 0.55f, -1.4f);
            die.transform.localRotation = settled;
            sound.PlayDiceSettle();
            yield return WaitOnBoard(0.50f);
            die.SetActive(false);
        }

        private IEnumerator WaitOnBoard(float seconds)
        {
            for (float elapsed = 0f; elapsed < seconds; elapsed += MapDelta)
                yield return null;
        }

        public void OpenTreasure()
        {
            if (chest != null && chestAnimation == null)
                chestAnimation = StartCoroutine(AnimateTreasure());
        }

        public void ResetBoard()
        {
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

            die.SetActive(false);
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
            tile.transform.SetPositionAndRotation(space.position + Vector3.back * 0.02f, space.rotation);
            tile.transform.SetParent(space, true);
            tile.GetComponent<MeshFilter>().sharedMesh = tileMesh;
            tile.sortingLayerID = original.sortingLayerID;
            tile.sortingOrder = original.sortingOrder;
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
            if (tileMesh != null)
                Destroy(tileMesh);
        }
    }
}
