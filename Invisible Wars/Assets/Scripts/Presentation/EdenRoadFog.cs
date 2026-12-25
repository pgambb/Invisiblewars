using System.Collections.Generic;
using UnityEngine;

namespace InvisibleWars
{
    // Paint cloud banks over road corridors. Exploration cuts soft clearings through them.
    internal sealed class EdenRoadFog : MonoBehaviour
    {
        private const int Width = 648, Height = 366;
        private const float PixelsPerUnit = 12f;
        private readonly byte[] road = new byte[Width * Height];
        private readonly byte[] clear = new byte[Width * Height];
        private readonly Color32[] pixels = new Color32[Width * Height];
        private readonly Color32[] clouds = new Color32[Width * Height];
        private AdventureRoads adventureRoads;
        private byte[] worksite;
        private Transform[] stops;
        private BoardSpace[][] roads;
        private Texture2D texture;
        private Sprite sprite;
        private SpriteRenderer layer;
        private BoardRun lastRun;
        private int seenCount = -1;
        private bool transparentTerrain;
        private Material visibilityMaterial;
        private readonly byte[] current = new byte[Width * Height];
        private int visibilityHash;
        private readonly byte[] travelStart=new byte[Width*Height],travelEnd=new byte[Width*Height],travelMemory=new byte[Width*Height];
        private BoardRun travelMaskRun;
        private int travelMaskKey=-1;
        internal Material TerrainMaterial => visibilityMaterial;
        internal bool TerrainVisible => transparentTerrain;
        internal bool MapVisible => layer && layer.enabled && layer.gameObject.activeInHierarchy && !layer.forceRenderingOff;

        internal void Initialize(Transform[] spaces, BoardChapter chapter)
        {
            adventureRoads = transform.parent.GetComponent<AdventureRoads>();
            roads = BoardRun.Roads(chapter);
            stops = spaces;
            layer = gameObject.AddComponent<SpriteRenderer>();
            layer.sortingOrder = adventureRoads ? AdventureDepthSort.FogOrder : 20;
            texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
                { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            sprite = Sprite.Create(texture, new Rect(0, 0, Width, Height), Vector2.one * .5f,
                PixelsPerUnit, 0, SpriteMeshType.FullRect);
            layer.sprite = sprite;
            transparentTerrain=chapter==BoardChapter.Genesis;
            if(transparentTerrain)
            {
                visibilityMaterial=new Material(Resources.Load<Shader>("EdenVisibility"));
                layer.color=Color.clear;
                visibilityMaterial.SetTexture("_VisibilityMask",texture);
                var grade=Camera.main.GetComponent<EdenTerrainGrade>()??Camera.main.gameObject.AddComponent<EdenTerrainGrade>();
                grade.source=this;
                return;
            }
            if (chapter == BoardChapter.Noah) worksite = new byte[Width * Height];
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                {
                    if (worksite != null)
                    {
                        float east = Mathf.InverseLerp(8f, 13f, (x - Width * .5f) / PixelsPerUnit);
                        float north = Mathf.InverseLerp(5f, 9f, (y - Height * .5f) / PixelsPerUnit);
                        worksite[y * Width + x] = (byte)Mathf.RoundToInt(255 * Mathf.SmoothStep(0, 1, east * north));
                    }
                    float noise = .55f * Mathf.PerlinNoise(x * .019f + 9, y * .019f)
                        + .31f * Mathf.PerlinNoise(x * .064f, y * .064f + 4)
                        + .14f * Mathf.PerlinNoise(x * .16f, y * .16f);
                    float light = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.25f, .73f, noise));
                    clouds[y * Width + x] = Color.Lerp(new Color(.31f,.37f,.46f,.54f),
                        new Color(.92f,.94f,.95f,.94f), light);
                }
            if (adventureRoads)
            {
                for(int i=0;i<road.Length;i++) { road[i]=255; clouds[i].a=255; }
                return;
            }
            if (chapter == BoardChapter.Noah)
                Stroke(road, (int)BoardSpace.Boss, (int)BoardSpace.StandingStone, 12f);
            for (int i = 0; i < roads.Length; i++)
                foreach (var next in roads[i])
                    if ((int)next > i) Stroke(road, i, (int)next, 3.7f);
        }

        internal void Show(bool visible, BoardRun run)
        {
            layer.forceRenderingOff = !visible;
            if(transparentTerrain){if(visible&&run!=null)UpdateTerrain(run);return;}
            if (!visible || run == null || (lastRun == run && seenCount == run.EdenSeen.Count)) return;
            lastRun = run;
            seenCount = run.EdenSeen.Count;
            System.Array.Clear(clear, 0, clear.Length);
            foreach (var stop in run.EdenSeen)
            {
                Stroke(clear, (int)stop, (int)stop, run.Chapter == BoardChapter.Noah && stop == BoardSpace.Boss ? 14f : 3.9f);
                foreach (var next in roads[(int)stop])
                    if ((int)next > (int)stop && run.EdenSeen.Contains(next))
                        Stroke(clear, (int)stop, (int)next, 3.9f);
            }
            bool hideWorksite = worksite != null && !run.EdenSeen.Contains(BoardSpace.Boss);
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = clouds[i];
                pixels[i].a = (byte)(clouds[i].a * road[i] * (255 - clear[i]) / 65025);
                if (hideWorksite && worksite[i] > pixels[i].a) pixels[i].a = worksite[i];
            }
            texture.SetPixels32(pixels);
            texture.Apply(false);
        }

        private void UpdateTerrain(BoardRun run)
        {
            run.RefreshEncounterDetection();
            run.EdenTerrainExplored.UnionWith(run.EdenSeen);
            int hash=17;foreach(var p in run.EdenTerrainExplored)hash^=((int)p+1)*7919;
            foreach(var p in run.EdenDetected)hash^=((int)p+1)*104729;
            visibilityMaterial.SetFloat("_TravelBlend",run.EdenTravelActive?Mathf.SmoothStep(0,1,run.EdenTravelProgress):0);
            if(run.EdenTravelActive)hash^=1048573+((int)run.EdenTravelFrom*397)+(int)run.EdenTravelTo*7919;
            if(lastRun==run&&visibilityHash==hash)return;
            lastRun=run;visibilityHash=hash;
            System.Array.Clear(clear,0,clear.Length);System.Array.Clear(current,0,current.Length);
            void Paint(byte[] mask,HashSet<BoardSpace> spaces)
            {
                foreach(var stop in spaces)
                {
                    Stroke(mask,(int)stop,(int)stop,4.6f);
                    foreach(var next in roads[(int)stop])if((int)next>(int)stop&&spaces.Contains(next))Stroke(mask,(int)stop,(int)next,4.6f);
                }
            }
            if(run.EdenTravelActive)
            {
                int key=(int)run.EdenTravelFrom*397+(int)run.EdenTravelTo;
                if(travelMaskRun!=run||travelMaskKey!=key)
                {
                    travelMaskRun=run;travelMaskKey=key;
                    System.Array.Clear(travelStart,0,travelStart.Length);System.Array.Clear(travelEnd,0,travelEnd.Length);System.Array.Clear(travelMemory,0,travelMemory.Length);
                    HashSet<BoardSpace> Range(BoardSpace origin){var set=new HashSet<BoardSpace>();var distances=BoardRun.EdenDistances(origin,run.Chapter);for(int i=0;i<distances.Length;i++)if(distances[i]<=EdenVisibilityPolicy.Range())set.Add((BoardSpace)i);return set;}
                    Paint(travelStart,Range(run.EdenTravelFrom));Paint(travelEnd,Range(run.EdenTravelTo));Paint(travelMemory,run.EdenTerrainExplored);
                }
                for(int i=0;i<pixels.Length;i++)
                {
                    clear[i]=System.Math.Max(travelMemory[i],travelStart[i]);
                    pixels[i]=new Color32(clear[i],travelStart[i],travelEnd[i],255);
                }
            }
            else
            {
                travelMaskKey=-1;
                Paint(clear,run.EdenTerrainExplored);
                Paint(current,run.EdenDetected);
                for(int i=0;i<pixels.Length;i++)pixels[i]=new Color32(clear[i],current[i],0,255);
            }
            texture.SetPixels32(pixels);texture.Apply(false);
        }

        internal bool IsFullyDiscovered(Bounds worldBounds)
        {
            if(!layer||!layer.enabled||!layer.gameObject.activeInHierarchy||layer.forceRenderingOff)return false;
            Vector2 a=transform.InverseTransformPoint(worldBounds.min),b=transform.InverseTransformPoint(worldBounds.max);
            a=a*PixelsPerUnit+new Vector2(Width,Height)*.5f;b=b*PixelsPerUnit+new Vector2(Width,Height)*.5f;
            if(a.x<0||a.y<0||b.x>=Width||b.y>=Height)return false;
            for(int y=Mathf.FloorToInt(a.y);y<=Mathf.CeilToInt(b.y);y++)for(int x=Mathf.FloorToInt(a.x);x<=Mathf.CeilToInt(b.x);x++)
                if(x>=Width||y>=Height||clear[y*Width+x]<254)return false;
            return true;
        }

        private void Stroke(byte[] mask, int from, int to, float radius)
        {
            if (adventureRoads && from != to)
            {
                var route = adventureRoads.Get((BoardSpace)from,(BoardSpace)to);
                for(int i=1;i<route.points.Length;i++)
                    StrokeSegment(mask,transform.InverseTransformPoint(route.points[i-1]),transform.InverseTransformPoint(route.points[i]),radius);
                return;
            }
            StrokeSegment(mask,transform.InverseTransformPoint(stops[from].position),transform.InverseTransformPoint(stops[to].position),radius);
        }

        private void StrokeSegment(byte[] mask, Vector2 a, Vector2 b, float radius)
        {
            Vector2 offset = new Vector2(Width, Height) * .5f;
            a = a * PixelsPerUnit + offset;
            b = b * PixelsPerUnit + offset;
            radius *= PixelsPerUnit;
            Vector2 direction = b - a;
            float lengthSquared = Mathf.Max(.0001f, direction.sqrMagnitude);
            Vector2 min = Vector2.Min(a, b) - Vector2.one * radius;
            Vector2 max = Vector2.Max(a, b) + Vector2.one * radius;
            for (int y = Mathf.Max(0, (int)min.y); y <= Mathf.Min(Height - 1, (int)max.y); y++)
                for (int x = Mathf.Max(0, (int)min.x); x <= Mathf.Min(Width - 1, (int)max.x); x++)
                {
                    Vector2 delta = new Vector2(x, y) - a;
                    float t = Mathf.Clamp01(Vector2.Dot(delta, direction) / lengthSquared);
                    float distance = (delta - direction * t).magnitude;
                    float coverage = Mathf.InverseLerp(radius, radius * .40f, distance);
                    int i = y * Width + x;
                    mask[i] = (byte)Mathf.Max(mask[i], Mathf.RoundToInt(255 * Mathf.SmoothStep(0, 1, coverage)));
                }
        }

        private void OnDestroy()
        {
            if(visibilityMaterial)Destroy(visibilityMaterial);
            if (sprite) Destroy(sprite);
            if (texture) Destroy(texture);
        }
    }
}
