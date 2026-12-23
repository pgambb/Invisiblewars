using System.Collections.Generic;
using UnityEngine;

namespace InvisibleWars
{
    public sealed class BoardPathTiles : MonoBehaviour
    {
        [SerializeField, Range(.45f, .78f)] private float hexWidth = .74f;
        [SerializeField, Range(.11f, .22f)] private float trailWidth = .17f;
        [SerializeField] private Color stone = new Color32(177, 148, 104, 255);
        [SerializeField] private Color earth = new Color32(119, 91, 58, 232);

        private readonly List<Object> assets = new();
        private readonly Dictionary<(BoardSpace From, BoardSpace To), RoadVisual> trails = new();
        private AdventureRoads adventureRoads;
        private Material roadMaterial;
        private sealed class RoadVisual
        {
            internal Renderer renderer;
            internal GameObject gameObject => renderer.gameObject;
            internal bool forceRenderingOff { set => renderer.forceRenderingOff = value; }
            internal Color color { set { if(renderer is SpriteRenderer sprite) sprite.color=value; else if(renderer is LineRenderer line) line.startColor=line.endColor=value; } }
        }
        private SpriteRenderer[] tiles;
        private Sprite[] styles;
        private Sprite strip;
        private bool[] completed;
        private int[] arrivals;
        private BoardChapter chapter;
        private BoardSpace position;
        private bool choosing;
        private int highlighted = -1;

        public void Initialize(Transform[] spaces, BoardChapter board)
        {
            chapter = board;
            adventureRoads = GetComponent<AdventureRoads>();
            if (adventureRoads) { hexWidth = .61f; trailWidth = .46f; }
            if (board == BoardChapter.Moses)
                hexWidth = .56f;
            completed = new bool[spaces.Length];
            arrivals = new int[spaces.Length];
            tiles = new SpriteRenderer[spaces.Length];
            styles = new[]
            {
                MakeHex(stone, 105, 0), MakeHex(new Color32(132, 110, 79, 255), 128, 1),
                MakeHex(new Color32(224, 192, 128, 255), 138, 0),
                MakeHex(new Color32(255, 221, 145, 255), 155, 0),
                MakeHex(new Color32(201, 139, 112, 255), 156, 2),
                MakeHex(new Color32(255, 224, 150, 255), 159, 3)
            };
            strip = MakeSprite("Trail shading", adventureRoads ? 128 : 32, (x, y) =>
            {
                float distance = Mathf.Abs(y - .5f) * 2f;
                if (adventureRoads)
                {
                    // Periodic sampling keeps repeated road sections seamless at a stable world scale.
                    float angle=x*Mathf.PI*2;
                    float px=7+Mathf.Cos(angle)*2,py=7+Mathf.Sin(angle)*2;
                    float noise=Mathf.PerlinNoise(px+y*9,py+y*13);
                    float surfaceGrain=Mathf.PerlinNoise(px*6+y*27,py*6+y*31);
                    float edge=.79f+.16f*Mathf.PerlinNoise(px,py+y*3);
                    float alpha=(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(edge*.36f,edge,distance)))*(.78f+noise*.20f);
                    float light=.68f+noise*.24f+surfaceGrain*.12f;
                    return new Color(light,light*.97f,light*.91f,alpha);
                }
                float shade = distance < .57f ? 1f : distance < .81f ? .30f : .20f;
                float grain = Mathf.Repeat(x * 213f + y * 127f, .1f);
                return new Color(shade - grain, shade - grain, shade * .94f - grain,
                    Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(.80f, 1f, distance)));
            });
            if (adventureRoads)
            {
                strip.texture.wrapModeU=TextureWrapMode.Repeat;
                roadMaterial = new Material(Resources.Load<Shader>("AdventureRoad"));
                roadMaterial.mainTexture = strip.texture;
                assets.Add(roadMaterial);
            }
            for (int i = 0; i < spaces.Length; i++)
            {
                var space = spaces[i];
                if (space.TryGetComponent(out SpriteRenderer marker))
                    marker.enabled = false;
                DisableLegacy(space.parent, space.name + " Edge");
                var point = transform.InverseTransformPoint(space.position);
                tiles[i] = AddSprite(space.name + " Path Hex", styles[0], point, 2);
                tiles[i].transform.localScale = Vector3.one * hexWidth;
            }
            for (int i = 0; i < spaces.Length; i++)
            {
                var from = (BoardSpace)i;
                foreach (var to in BoardRun.Exits(from, chapter))
                {
                    var a = spaces[i];
                    var b = spaces[(int)to];
                    string name = $"{a.name} to {b.name}";
                    DisableLegacy(a.parent, name);
                    DisableLegacy(a.parent, name + " edge");
                    Vector2 start = transform.InverseTransformPoint(a.position);
                    Vector2 end = transform.InverseTransformPoint(b.position);
                    trails.Add((from, to), AddRoad(name + " Trail", from, to, start, end));
                    arrivals[(int)to]++;
                    if (IsCrossing(chapter, from, to))
                        AddCrossing(start, end);
                }
            }
            RenderTiles();
        }

        private RoadVisual AddRoad(string name, BoardSpace from, BoardSpace to, Vector2 start, Vector2 end)
        {
            if (!adventureRoads) return new RoadVisual { renderer = AddTrail(name,start,end,trailWidth,earth,0) };
            var line = new GameObject(name).AddComponent<LineRenderer>();
            line.transform.SetParent(transform,false);
            line.useWorldSpace = true;
            line.textureMode = LineTextureMode.Tile;
            line.sharedMaterial = roadMaterial;
            line.sortingOrder = 0;
            var route = adventureRoads.Get(from,to);
            line.positionCount = route.points.Length;
            line.SetPositions(route.points);
            line.widthMultiplier = route.width;
            line.widthCurve = new AnimationCurve(new Keyframe(0,.94f),new Keyframe(.26f,1.08f),new Keyframe(.58f,.93f),new Keyframe(.82f,1.04f),new Keyframe(1,.94f));
            line.numCapVertices = 3;
            line.numCornerVertices = 2;
            line.startColor = line.endColor = new Color32(184,151,99,255);
            return new RoadVisual { renderer=line };
        }

        private readonly List<SpriteRenderer> edenFord = new();
        private readonly Dictionary<SpriteRenderer,Color> fordBaseColors = new();
        internal void SetMapTint(Color tint)
        {
            if(!adventureRoads)return;
            roadMaterial.SetColor("_MapTint",tint);
            foreach(var tile in tiles)tile.color=tint;
            foreach(var plank in edenFord)
            {
                if(!fordBaseColors.TryGetValue(plank,out var original)){original=plank.color;fordBaseColors.Add(plank,original);}
                plank.color=original*tint;
            }
        }
        internal void RevealEdenPaths(HashSet<BoardSpace> seen)
        {
            for(int i=0;i<tiles.Length;i++)
                tiles[i].forceRenderingOff = !seen.Contains((BoardSpace)i);
            foreach (var road in trails)
                road.Value.forceRenderingOff = !adventureRoads && (!seen.Contains(road.Key.From) || !seen.Contains(road.Key.To));
            foreach (var plank in edenFord)
                plank.forceRenderingOff = !adventureRoads && (!seen.Contains(BoardSpace.CreekBank) || !seen.Contains(BoardSpace.CreekBridge));
        }

        internal void SetSeaRoute(bool opened)
        {
            if (chapter != BoardChapter.Moses) return;
            for (int i = 0; i < tiles.Length; i++)
                if (ExodusRoute.BeyondShore((BoardSpace)i))
                    tiles[i].gameObject.SetActive(opened);
            foreach (var (edge, trail) in trails)
                if (ExodusRoute.BeyondShore(edge.To))
                    trail.gameObject.SetActive(opened);
        }

        public void ResetRoute()
        {
            System.Array.Clear(completed, 0, completed.Length);
            position = BoardSpace.Start;
            choosing = false;
            highlighted = -1;
            RenderTiles();
        }

        private IReadOnlyList<BoardSpace> travelBranches;
        public void SetRoute(BoardSpace current, bool choose, int focus, IReadOnlyList<BoardSpace> options = null)
        {
            travelBranches = options;
            if (position == current && choosing == choose && highlighted == focus)
                return;
            if (position != current)
                completed[(int)position] = true;
            position = current;
            choosing = choose;
            highlighted = focus;
            RenderTiles();
        }

        private readonly List<SpriteRenderer> planMarkers = new();
        private int usedPlanMarkers;

        internal void ShowEdenPlan(bool visible, BoardSpace start, IReadOnlyList<BoardSpace> path, bool canExtend, HashSet<BoardSpace> seen = null)
        {
            usedPlanMarkers = 0;
            if (visible)
            {
                var from = start;
                foreach (var next in path)
                {
                    DrawPlanLeg(from, next, true);
                    from = next;
                }
                if (canExtend && from != BoardSpace.Boss)
                    foreach (var next in BoardRun.Roads(chapter)[(int)from])
                        if (seen != null && seen.Contains(next)) DrawPlanLeg(from, next, false);
            }
            for (int i = usedPlanMarkers; i < planMarkers.Count; i++)
                planMarkers[i].enabled = false;
        }

        private void DrawPlanLeg(BoardSpace from, BoardSpace to, bool planned)
        {
            Vector2 a = tiles[(int)from].transform.localPosition;
            Vector2 b = tiles[(int)to].transform.localPosition;
            if (adventureRoads)
            {
                for (int i=0;i<AdventureRoads.Samples;i++)
                {
                    Vector2 p=transform.InverseTransformPoint(adventureRoads.At(from,to,i/(float)AdventureRoads.Samples));
                    Vector2 q=transform.InverseTransformPoint(adventureRoads.At(from,to,(i+1)/(float)AdventureRoads.Samples));
                    var segment=GetPlanMarker(strip,(p+q)*.5f,3);
                    segment.color=planned?new Color32(255,205,91,235):new Color32(139,219,207,165);
                    segment.transform.localScale=new Vector3(Vector2.Distance(p,q)+.015f,trailWidth*(planned?.22f:.13f),1);
                    segment.transform.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(q.y-p.y,q.x-p.x)*Mathf.Rad2Deg);
                }
                var point=GetPlanMarker(styles[planned?3:2],b,4);
                point.transform.localScale=Vector3.one*hexWidth;
                point.transform.localRotation=Quaternion.identity;
                point.color=planned?Color.white:new Color(.58f,1,.94f,.83f);
                return;
            }
            var delta = b - a;
            var line = GetPlanMarker(strip, (a + b) * .5f, planned ? 23 : 21);
            line.color = planned ? new Color32(255, 191, 61, 240) : new Color32(139, 219, 207, 170);
            line.transform.localScale = new Vector3(delta.magnitude, trailWidth * (planned ? .56f : .28f), 1);
            line.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
            var hex = GetPlanMarker(styles[planned ? 3 : 2], b, planned ? 24 : 22);
            hex.transform.localScale = Vector3.one * hexWidth;
            hex.transform.localRotation = Quaternion.identity;
            hex.color = planned ? Color.white : new Color(.58f, 1f, .94f, .83f);
        }

        private SpriteRenderer GetPlanMarker(Sprite sprite, Vector2 point, int order)
        {
            if (usedPlanMarkers == planMarkers.Count)
                planMarkers.Add(AddSprite("Eden route preview", sprite, point, order));
            var marker = planMarkers[usedPlanMarkers++];
            marker.enabled = true;
            marker.sprite = sprite;
            marker.sortingOrder = order;
            marker.transform.localPosition = point;
            return marker;
        }

        public bool Contains(BoardSpace space, Vector2 world)
        {
            Vector2 point = (world - (Vector2)tiles[(int)space].transform.position) / hexWidth;
            return HexInset(point.x, point.y) >= 0;
        }

        private void RenderTiles()
        {
            for (int i = 0; i < tiles.Length; i++)
                tiles[i].sprite = styles[i == (int)position ? 5 : i == (int)BoardSpace.Boss ? 4 : completed[i] ? 1 : 0];
            foreach (var trail in trails.Values)
                trail.color = adventureRoads ? new Color32(184,151,99,255) : earth;
            if (!choosing)
                return;

            var branches = travelBranches ?? BoardRun.Exits(position, chapter);
            for (int i = 0; i < branches.Count; i++)
            {
                bool focused = i == highlighted;
                BoardSpace from = position, to = branches[i];
                if (to != BoardSpace.Boss)
                    tiles[(int)to].sprite = styles[focused ? 3 : 2];
                if (BoardRun.UsesExploration(chapter))
                {
                    if (trails.TryGetValue((from,to),out var forward)) forward.color = focused ? Color.yellow : stone;
                    if (trails.TryGetValue((to,from),out var reverse)) reverse.color = focused ? Color.yellow : stone;
                    continue;
                }
                while (trails.TryGetValue((from, to), out var line))
                {
                    line.color = focused ? new Color32(238, 194, 109, 255) : new Color32(188, 151, 94, 246);
                    var exits = BoardRun.Exits(to, chapter);
                    if (exits.Count != 1 || arrivals[(int)to] > 1)
                        break;
                    from = to;
                    to = exits[0];
                }
            }
        }

        private static void DisableLegacy(Transform parent, string name)
        {
            var legacy = parent.Find(name);
            if (legacy != null)
                legacy.gameObject.SetActive(false);
        }

        private static bool IsCrossing(BoardChapter board, BoardSpace from, BoardSpace to) => board switch
        {
            BoardChapter.Genesis => from == BoardSpace.CreekBank && to == BoardSpace.CreekBridge,
            BoardChapter.Noah => from == BoardSpace.CreekBank && to == BoardSpace.CreekBridge ||
                                 from == BoardSpace.Reeds && to == BoardSpace.BrokenCrossing,
            BoardChapter.Jacob => from == BoardSpace.TravelersTent && to == BoardSpace.TimberRuts ||
                                  from == BoardSpace.HighTrail && to == BoardSpace.MossRock ||
                                  from == BoardSpace.MossRock && to == BoardSpace.SupportBeams ||
                                  from == BoardSpace.SupportBeams && to == BoardSpace.LimestoneGate ||
                                  from == BoardSpace.LimestoneGate && to == BoardSpace.WadiShelf,
            _ => false
        };

        private void AddCrossing(Vector2 start, Vector2 end)
        {
            AddTrail("Ford decking", Vector2.Lerp(start, end, .12f), Vector2.Lerp(start, end, .88f),
                trailWidth * 1.48f, new Color32(139, 123, 99, 255), 0);
            Vector2 direction = (end - start).normalized;
            var normal = new Vector2(-direction.y, direction.x) * trailWidth * .65f;
            for (int i = 0; i < 4; i++)
            {
                var center = Vector2.Lerp(start, end, .29f + .14f * i);
                AddTrail("Ford stepping stone", center - normal, center + normal, .10f,
                    new Color32(185, 174, 151, 255), 1);
            }
        }

        private SpriteRenderer AddTrail(string label, Vector2 start, Vector2 end, float width, Color color, int order)
        {
            var sprite = AddSprite(label, strip, (start + end) * .5f, order);
            if (BoardRun.UsesExploration(chapter) && label.StartsWith("Ford ", System.StringComparison.Ordinal))
                edenFord.Add(sprite);
            Vector2 delta = end - start;
            sprite.transform.localScale = new Vector3(delta.magnitude, width, 1f);
            sprite.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
            sprite.color = color;
            return sprite;
        }

        private SpriteRenderer AddSprite(string label, Sprite sprite, Vector2 point, int order)
        {
            var renderer = new GameObject(label).AddComponent<SpriteRenderer>();
            renderer.transform.SetParent(transform, false);
            renderer.transform.localPosition = point;
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            return renderer;
        }

        private static float HexInset(float x, float y)
        {
            const float slope = .8660254f;
            return .48f * slope - Mathf.Max(Mathf.Abs(y), slope * Mathf.Abs(x) + .5f * Mathf.Abs(y));
        }

        private Sprite MakeHex(Color border, byte fillAlpha, int mark)
        {
            if (adventureRoads)
                return MakeSprite("Genesis ground marker",128,(x,y)=>
                {
                    float radius=new Vector2((x-.5f)*2,(y-.5f)*3.2f).magnitude;
                    if(radius>1)return Color.clear;
                    if(radius>.85f)return new Color(.18f,.13f,.08f,Mathf.InverseLerp(1,.94f,radius));
                    if(radius>.70f)return border;
                    float grain=Mathf.PerlinNoise(x*21,y*21)*.1f;
                    return new Color(.42f+grain,.33f+grain,.21f+grain,fillAlpha/255f);
                });
            return MakeSprite("Board hex", 128, (x, y) =>
            {
                float px = x - .5f, py = y - .5f;
                float inset = HexInset(px, py);
                if (inset < -.006f)
                    return Color.clear;
                if (inset < .032f)
                    return new Color(.14f, .10f, .075f, Mathf.SmoothStep(0, 1, (inset + .006f) / .012f));
                if (inset < .067f || mark == 2 && inset > .087f && inset < .111f)
                    return border;
                if (inset < .080f)
                    return new Color32(35, 26, 19, 255);
            if (mark == 1 && Mathf.Abs(px) + Mathf.Abs(py + .24f) < .051f ||
                    mark == 2 && Mathf.Abs(px) + Mathf.Abs(py + .21f) < .064f ||
                    mark == 3 && Mathf.Abs(px) < .09f && Mathf.Abs(py + .265f + .50f * Mathf.Abs(px)) < .029f)
                    return border;
                byte grain = (byte)(Mathf.Repeat(x * 391f + y * 613f, 12f));
                return new Color32((byte)(63 + grain), (byte)(46 + grain), (byte)(32 + grain), fillAlpha);
            });
        }

        private Sprite MakeSprite(string label, int size, System.Func<float, float, Color> pixel)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = label, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    pixels[y * size + x] = pixel((x + .5f) / size, (y + .5f) / size);
            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), Vector2.one * .5f, size,
                0, SpriteMeshType.FullRect);
            assets.Add(sprite);
            assets.Add(tex);
            return sprite;
        }

        private void OnDestroy()
        {
            foreach (var asset in assets)
                Destroy(asset);
        }
    }
}

