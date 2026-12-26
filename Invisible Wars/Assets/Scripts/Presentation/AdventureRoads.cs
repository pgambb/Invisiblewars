using System;
using System.Collections.Generic;
using UnityEngine;

namespace InvisibleWars
{
    // Shared sampled geometry: road surface, route preview, feet and fog use the same path.
    public sealed class AdventureRoads : MonoBehaviour
    {
        public const int Samples = 40;
        public sealed class Route
        {
            public readonly Vector3[] points;
            readonly float[] distances;
            public readonly float length, width;
            public Route(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float width)
            {
                this.width = width;
                points = new Vector3[Samples + 1]; distances = new float[Samples + 1];
                for (int i = 0; i <= Samples; i++)
                {
                    float t = i / (float)Samples, u = 1 - t;
                    points[i] = u*u*u*a + 3*u*u*t*b + 3*u*t*t*c + t*t*t*d;
                    if (i > 0) distances[i] = distances[i-1] + Vector3.Distance(points[i-1], points[i]);
                }
                length = distances[Samples];
            }
            public Vector3 At(float progress)
            {
                float distance = Mathf.Clamp01(progress) * length;
                int i = Array.BinarySearch(distances, distance);
                if (i >= 0) return points[i];
                i = Mathf.Clamp(~i, 1, Samples);
                return Vector3.Lerp(points[i-1], points[i], Mathf.InverseLerp(distances[i-1], distances[i], distance));
            }
        }
        readonly Dictionary<(BoardSpace, BoardSpace), Route> routes = new();
        Transform[] stops;
        public AdventureMapDefinition Definition { get; private set; }
        public int Count => routes.Count;
        public void Initialize(Transform[] spaces,BoardChapter chapter=BoardChapter.Genesis)
        {
            stops = spaces;
            Definition = Resources.Load<AdventureMapDefinition>(chapter+"AdventureMap");
            if(!Definition && chapter!=BoardChapter.Genesis)
            {
                generated=CampaignLandscape.Create(chapter,transform,spaces);
                Definition=generated;
            }
            if (!Definition || Definition.chapter != chapter || Definition.version != 1)
                throw new InvalidOperationException(chapter+" adventure-map definition is missing or has the wrong chapter.");
            foreach (var road in Definition.roads)
            {
                if (road == null || (int)road.from < 0 || (int)road.to < 0 || (int)road.from >= spaces.Length || (int)road.to >= spaces.Length || road.from == road.to)
                    throw new InvalidOperationException("Invalid adventure road endpoints.");
                if (!float.IsFinite(road.controlA.x) || !float.IsFinite(road.controlA.y) || !float.IsFinite(road.controlB.x) || !float.IsFinite(road.controlB.y) || !float.IsFinite(road.width) || road.width <= 0)
                    throw new InvalidOperationException("Adventure road has invalid geometry.");
                bool legal = false;
                foreach (var next in BoardRun.Exits(road.from,chapter)) if (next == road.to) legal = true;
                foreach (var next in BoardRun.Exits(road.to,chapter)) if (next == road.from) legal = true;
                if (!legal) throw new InvalidOperationException("Presentation cannot add a movement connection.");
                var key = Ordered(road.from, road.to);
                if (routes.ContainsKey(key)) throw new InvalidOperationException("Duplicate adventure road.");
                Vector3 a = spaces[(int)road.from].position, d = spaces[(int)road.to].position;
                Vector3 b = transform.TransformPoint(road.controlA), c = transform.TransformPoint(road.controlB);
                routes.Add(key, road.from == key.Item1 ? new Route(a,b,c,d,road.width) : new Route(d,c,b,a,road.width));
            }
            for (int i = 0; i < spaces.Length; i++)
                foreach (var next in BoardRun.Exits((BoardSpace)i,chapter))
                    if (!routes.ContainsKey(Ordered((BoardSpace)i, next)))
                        throw new InvalidOperationException($"Missing {chapter} road {i} to {next}.");
        }
        AdventureMapDefinition generated;
        void OnDestroy()
        {
            if(!generated)return;
            if(Application.isPlaying)Destroy(generated);else DestroyImmediate(generated);
        }
        static (BoardSpace, BoardSpace) Ordered(BoardSpace a, BoardSpace b) => (int)a < (int)b ? (a,b) : (b,a);
        public Route Get(BoardSpace a, BoardSpace b) => routes.TryGetValue(Ordered(a,b), out var route) ? route : null;
        public Vector3 At(BoardSpace a, BoardSpace b, float progress)
        {
            var route = Get(a,b);
            return route == null ? Vector3.Lerp(stops[(int)a].position,stops[(int)b].position,progress)
                : route.At((int)a < (int)b ? progress : 1-progress);
        }
        // Existing actor calls provide ground positions, including a stable sprite-anchor offset.
        public Vector3 Between(Vector3 a, Vector3 b, float progress)
        {
            int from = Nearest(a), to = Nearest(b);
            if (from == to || Get((BoardSpace)from,(BoardSpace)to) == null) return Vector3.Lerp(a,b,progress);
            Vector3 offsetA = a-stops[from].position, offsetB = b-stops[to].position;
            if (offsetA.sqrMagnitude > 1 || offsetB.sqrMagnitude > 1) return Vector3.Lerp(a,b,progress);
            return At((BoardSpace)from,(BoardSpace)to,progress) + Vector3.Lerp(offsetA,offsetB,progress);
        }
        int Nearest(Vector3 point)
        {
            int result = 0; float distance = float.MaxValue;
            for(int i=0;i<stops.Length;i++) { float d=(point-stops[i].position).sqrMagnitude; if(d<distance){distance=d;result=i;} }
            return result;
        }
    }
}
