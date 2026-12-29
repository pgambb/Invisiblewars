using System;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        WatchmanWarningView watchWarning;

        WatchmanWarningView GetWatchWarning()
        {
            if (watchWarning && watchWarning.transform.parent == theater) return watchWarning;
            var view = new GameObject("Watchman's Warning", typeof(RectTransform), typeof(CanvasRenderer), typeof(WatchmanWarningView));
            view.transform.SetParent(theater, false);
            watchWarning = view.GetComponent<WatchmanWarningView>();
            RpgUi.Place(watchWarning.rectTransform, 0, 0, 1, 1);
            watchWarning.raycastTarget = false;
            var encounter = tactics;
            var bearer = cast[encounter.Hero];
            watchWarning.Bind(
                () => encounter.Hero.Alive && encounter.WarningActive,
                () => MenuIsOpen || Time.timeScale == 0,
                () => reduceStoryMotion,
                () => (Vector2)bearer.Foot + new Vector2(.008f, .085f * bearer.Foot.z),
                () => encounter.Siege && run.AltarStanding,
                () =>
                {
                    if (!formationAltar) return new Vector2(.4f, .625f);
                    var field = theater.rect;
                    Vector3 world = formationAltar.rectTransform.TransformPoint(formationAltar.rectTransform.rect.center);
                    var local = theater.InverseTransformPoint(world);
                    return new Vector2(Mathf.InverseLerp(field.xMin, field.xMax, local.x),
                        Mathf.InverseLerp(field.yMin, field.yMax, local.y));
                },
                battleStage.SetWatchPressure);
            foreach (var unit in encounter.Foes)
                if (cast.TryGetValue(unit, out var enemy))
                    watchWarning.AddEnemy(() => unit.Alive, () => enemy.Foot);
            return watchWarning;
        }
    }

    internal sealed class WatchmanWarningView : MaskableGraphic
    {
        static readonly Color Gold = new(1, .69f, .23f);
        static readonly Color Light = new(1, .94f, .68f);
        readonly (Func<bool> visible, Func<Vector3> feet)[] enemies = new (Func<bool>, Func<Vector3>)[4];
        int enemyCount;
        Func<bool> active, paused, still, altar;
        Func<Vector2> heroCenter, altarCenter;
        Action<Vector2, float, float, float> terrain;
        bool playing, showBarrier, terrainMoving, drewEffects;
        float castTime = -1, heroHit = 1, altarHit = 1, wardAlpha;
        Vector2 palm, castOrigin;

        internal bool VisibleWard => wardAlpha > .015f;
        internal bool Motion => castTime >= .65f && castTime < 2.1f;
        internal bool HeroRipple => heroHit < .99f;
        internal bool AltarRipple => altarHit < .99f;

        internal void Bind(Func<bool> active, Func<bool> paused, Func<bool> still, Func<Vector2> hero,
            Func<bool> altar, Func<Vector2> altarCenter, Action<Vector2, float, float, float> terrain)
        {
            this.active = active;
            this.paused = paused;
            this.still = still;
            heroCenter = hero;
            this.altar = altar;
            this.altarCenter = altarCenter;
            this.terrain = terrain;
        }

        internal void AddEnemy(Func<bool> visible, Func<Vector3> feet)
        {
            if (enemyCount < enemies.Length) enemies[enemyCount++] = (visible, feet);
        }

        internal void Begin(TriviaBattle.Tactical.Shot shot)
        {
            playing = true;
            castTime = -1;
            showBarrier = shot.id == "Warning" && !shot.def ? VisibleWard : shot.warned || VisibleWard;
        }

        internal void Cast(float time, Vector2 hand)
        {
            if (castTime < .65f) castOrigin = hand;
            castTime = time;
            palm = hand;
            if (time >= 1.6f) showBarrier = true;
        }

        internal void Impact(bool altarContact)
        {
            if (altarContact) altarHit = 0;
            else heroHit = 0;
        }

        internal void End()
        {
            playing = false;
            castTime = -1;
            ResetTerrain();
        }

        void LateUpdate()
        {
            if (active == null) return;
            bool reduced = still();
            float dt = paused() ? 0 : Mathf.Min(.06f, Time.unscaledDeltaTime);
            heroHit = Mathf.Min(1, heroHit + dt / .46f);
            altarHit = Mathf.Min(1, altarHit + dt / .46f);
            float targetAlpha = (playing ? showBarrier : active()) ? 1 : 0;
            wardAlpha = Mathf.MoveTowards(wardAlpha, targetAlpha, reduced ? 1 : dt / .26f);
            if (castTime >= .65f && castTime < 1.61f && !reduced)
            {
                float p = Mathf.InverseLerp(.65f, 1.6f, castTime);
                float tremor = Mathf.Sin(p * 36) * (1 - Mathf.Clamp01(p * 5)) * .003f;
                terrainMoving = true;
                terrain(castOrigin, .015f + p * .89f, Mathf.Sin(Mathf.PI * Mathf.Clamp01(p + .12f)), tremor);
            }
            else ResetTerrain();
            bool draws = Motion || VisibleWard || HeroRipple || AltarRipple;
            if (draws || drewEffects) SetVerticesDirty();
            drewEffects = draws;
        }

        void ResetTerrain()
        {
            if (!terrainMoving) return;
            terrainMoving = false;
            terrain?.Invoke(Vector2.zero, 0, 0, 0);
        }

        protected override void OnDisable()
        {
            ResetTerrain();
            base.OnDisable();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (active == null || (!Motion && !VisibleWard && !HeroRipple && !AltarRipple)) return;
            Vector2 hero = Field(heroCenter());
            float h = rectTransform.rect.height;
            bool altarVisible = altar();
            bool reduced = still();
            Ward(mesh, hero, h * new Vector2(.09f, .153f), heroHit, reduced);
            if (altarVisible) Ward(mesh, Field(altarCenter()), h * new Vector2(.10f, .12f), altarHit, reduced);
            if (!Motion || reduced) return;
            if (castTime < 1.6f)
            {
                float p = Mathf.InverseLerp(.65f, 1.6f, castTime);
                Vector2 origin = Field(castOrigin);
                float travel = rectTransform.rect.width * (.03f + .78f * p);
                for (int band = 0; band < 3; band++)
                {
                    float lag = band * .039f;
                    var reach = new Vector2(Mathf.Max(h * .017f, travel - h * lag), h * (.025f + .26f * p));
                    Arc(mesh, origin, reach, -.96f, .91f, h * (.008f - band * .0018f),
                        Alpha(band == 0 ? Light : Gold, (.78f - band * .18f) * Mathf.Sin(Mathf.PI * (p * .83f + .16f))), 30);
                }
                Disk(mesh, origin + new Vector2(travel * .86f, -h * (.12f + .025f * p)),
                    h * new Vector2(.065f + .26f * p, .022f), Alpha(Gold, .31f * (1 - p)));
                Vector2 hand = Field(palm);
                Disk(mesh, hand, h * new Vector2(.040f, .052f), Alpha(Light, .86f * (1 - p)));
                foreach (var entry in enemies)
                {
                    if (entry.visible?.Invoke() != true) continue;
                    Vector3 step = entry.feet();
                    var weapon = Field(new Vector2(step.x - .03f, step.y + .122f * step.z));
                    float distance = (weapon.x - origin.x) / Mathf.Max(1, rectTransform.rect.width);
                    float lit = 1 - Mathf.Clamp01(Mathf.Abs((.03f + .78f * p) - distance) / .083f);
                    if (lit > 0)
                    {
                        Disk(mesh, weapon, h * new Vector2(.075f, .048f), Alpha(Gold, .54f * lit));
                        Arc(mesh, weapon, h * new Vector2(.052f, .058f), .37f, 2.72f, h * .0024f,
                            Alpha(Light, .82f * lit), 18);
                    }
                }
            }
            else
            {
                float p = Mathf.InverseLerp(1.6f, 2.1f, castTime);
                Return(mesh, hero, p, h);
                if (altarVisible) Return(mesh, Field(altarCenter()), p, h);
            }
        }

        void Ward(VertexHelper mesh, Vector2 at, Vector2 radius, float impact, bool reduced)
        {
            float h = rectTransform.rect.height;
            Arc(mesh, at, radius, -.83f, 1.45f, h * .0021f, Alpha(Gold, .27f * wardAlpha), 24);
            if (impact >= 1) return;
            float grow = reduced ? .42f : impact;
            float fade = 1 - impact;
            Vector2 contact = at + new Vector2(radius.x * .84f, radius.y * .18f);
            Disk(mesh, contact, h * new Vector2(.033f + grow * .035f, .038f + grow * .065f),
                Alpha(new Color(.32f,.76f,1f), .66f * fade));
            for (int i = 0; i < 2; i++)
                Arc(mesh, contact, radius * (.12f + grow * .82f + .12f * i),
                    .12f + i * .23f, Mathf.PI * 2 - .16f, h * .0043f,
                    Alpha(i == 0 ? Light : new Color(.32f,.76f,1f), fade * (.87f - .31f * i)), 22);
        }

        void Return(VertexHelper mesh, Vector2 to, float p, float height)
        {
            for (int i = 0; i < 5; i++)
            {
                float angle = (i - 1) * .69f;
                float shrink = Mathf.SmoothStep(1, 0, p);
                Vector2 from = new(Mathf.Cos(angle) * .31f * shrink, Mathf.Sin(angle) * .16f * shrink);
                Vector2 point = to + from * height;
                Vector2 tail = point + from.normalized * height * .091f;
                Stroke(mesh, tail, point, height * .005f, Alpha(Gold, .67f * (1 - p)));
            }
        }

        Vector2 Field(Vector2 normalized) => rectTransform.rect.min + Vector2.Scale(normalized, rectTransform.rect.size);
        static Color Alpha(Color source, float alpha) => new(source.r, source.g, source.b, Mathf.Clamp01(alpha));

        static void Arc(VertexHelper mesh, Vector2 center, Vector2 radius, float start, float end,
            float width, Color color, int steps)
        {
            if (color.a <= .002f) return;
            int first = mesh.currentVertCount;
            for (int i = 0; i <= steps; i++)
            {
                float u = i / (float)steps;
                float a = Mathf.Lerp(start, end, u);
                var direction = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                var point = center + Vector2.Scale(direction, radius);
                float alpha = Mathf.Sin(Mathf.PI * u);
                mesh.AddVert(point - direction * width, Alpha(color, 0), Vector2.zero);
                mesh.AddVert(point, Alpha(color, color.a * alpha), Vector2.zero);
                mesh.AddVert(point + direction * width, Alpha(color, 0), Vector2.zero);
                if (i == 0) continue;
                int k = first + (i - 1) * 3;
                mesh.AddTriangle(k, k + 3, k + 1);
                mesh.AddTriangle(k + 1, k + 3, k + 4);
                mesh.AddTriangle(k + 1, k + 4, k + 2);
                mesh.AddTriangle(k + 2, k + 4, k + 5);
            }
        }

        static void Disk(VertexHelper mesh, Vector2 center, Vector2 radius, Color color)
        {
            if (color.a <= .002f) return;
            int start = mesh.currentVertCount;
            mesh.AddVert(center, color, Vector2.zero);
            for (int i = 0; i <= 20; i++)
            {
                float t = i * Mathf.PI * .1f;
                Vector2 point = center + Vector2.Scale(radius, new Vector2(Mathf.Cos(t), Mathf.Sin(t)));
                mesh.AddVert(point, Alpha(color, 0), Vector2.zero);
                if (i > 0) mesh.AddTriangle(start, start + i, start + i + 1);
            }
        }

        static void Stroke(VertexHelper mesh, Vector2 tail, Vector2 head, float width, Color color)
        {
            var d = (head - tail).normalized;
            var edge = new Vector2(-d.y, d.x) * width;
            int i = mesh.currentVertCount;
            mesh.AddVert(tail, Alpha(color, 0), Vector2.zero);
            mesh.AddVert(head - edge, color, Vector2.zero);
            mesh.AddVert(head + d * width, Alpha(Light, color.a), Vector2.zero);
            mesh.AddVert(head + edge, color, Vector2.zero);
            mesh.AddTriangle(i, i + 1, i + 2);
            mesh.AddTriangle(i, i + 2, i + 3);
        }
    }
}
