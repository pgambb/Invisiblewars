using System;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    // One controller per Watchman figure. Frame changes on the actor never own the aura.
    internal sealed class WatchmanBurdenAura : MonoBehaviour
    {
        RawImage actor, hair;
        RectTransform stage;
        BurdenAuraMesh behind, front;
        Func<int> charge, capacity;
        Func<bool> reduced, paused, alive;
        Action<Vector2,float,float> groundPressure;
        bool stirringGround;
        TriviaBattle.Tactical.Shot playback;
        int visualBank, idleFrame = -1;
        bool applied, hitPulse, releasing;
        float clock, power, from, target, tween, burst, intake, discharge;
        float actorHeight;
        Vector2 feet, hook, fist, interception;

        internal float Power => power;
        internal float Burst => burst;
        internal bool Releasing => releasing;
        internal bool Visible => front && front.enabled;
        static readonly Texture2D[] locks = new Texture2D[7];

        internal void Bind(RawImage image, RectTransform theater, Func<int> readCharge, Func<int> readCapacity,
            Func<bool> reducedMotion, Func<bool> menuPaused, Func<bool> isAlive, Action<Vector2,float,float> pressure)
        {
            actor = image;
            stage = theater;
            charge = readCharge;
            capacity = readCapacity;
            reduced = reducedMotion;
            paused = menuPaused;
            alive = isAlive;
            groundPressure = pressure;
            behind = CreateLayer("Burden currents", false);
            front = CreateLayer("Burden sparks", true);
            hair = new GameObject("Hair movement", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            hair.rectTransform.SetParent(actor.rectTransform, false);
            hair.rectTransform.anchorMin = Vector2.zero;
            hair.rectTransform.anchorMax = Vector2.one;
            hair.rectTransform.offsetMin = hair.rectTransform.offsetMax = Vector2.zero;
            hair.raycastTarget = false;
            hair.enabled = false;
        }

        BurdenAuraMesh CreateLayer(string name, bool foreground)
        {
            var layer = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(BurdenAuraMesh))
                .GetComponent<BurdenAuraMesh>();
            var rect = layer.rectTransform;
            rect.SetParent(stage, false);
            rect.anchorMin = rect.anchorMax = Vector2.zero;
            layer.raycastTarget = false;
            layer.Foreground = foreground;
            layer.enabled = false;
            return layer;
        }

        internal void Track(Vector2 root, float height, Vector2 weapon, Vector2 knuckles, int idle = -1)
        {
            if (!stage) return;
            actorHeight = height;
            float effectScale = height * stage.rect.height;
            if (effectScale <= 0) return;
            feet = root;
            hook = Vector2.Scale(weapon - root, stage.rect.size) / effectScale;
            fist = Vector2.Scale(knuckles - root, stage.rect.size) / effectScale;
            idleFrame = idle;
        }

        internal void TrackGuard(Vector2 root, float height, int frame = -1)
        {
            float aspect = stage.rect.height / Mathf.Max(1, stage.rect.width);
            // Landmarks measured on the 360 px guard crop, relative to the boot line.
            Track(root + new Vector2(.024f * height * aspect, 0), height,
                root + new Vector2(.009f * height * aspect, .154f * height),
                root + new Vector2(.247f * height * aspect, .657f * height), frame);
        }

        internal void BeginShot(TriviaBattle.Tactical.Shot shot)
        {
            if (shot == null || ReferenceEquals(playback, shot)) return;
            playback = shot;
            visualBank = shot.bank;
            applied = hitPulse = releasing = false;
            discharge = 0;
        }

        internal void Contact()
        {
            if (playback == null || !playback.def || !playback.ok || applied || playback.after <= visualBank)
                return;
            visualBank = playback.after;
            applied = hitPulse = true;
            intake = 0;
            interception = fist + new Vector2(.33f, .10f);
        }

        internal void Release(float time, float impact)
        {
            if (playback == null || playback.spent <= 0) return;
            float gather = Mathf.Clamp01(time / Mathf.Max(.12f, impact));
            releasing = !applied;
            if (!applied && time >= impact)
            {
                applied = true;
                releasing = false;
                visualBank = playback.after;
                discharge = .01f;
            }
            front.Gather = behind.Gather = releasing ? Mathf.SmoothStep(0, 1, gather) : 0;
        }

        internal void FinishShot()
        {
            playback = null;
            releasing = false;
            front.Gather = behind.Gather = 0;
        }

        void LateUpdate()
        {
            if (!actor || !stage || !actor.isActiveAndEnabled || !alive() || actorHeight <= 0)
            {
                Hide();
                return;
            }

            bool still = reduced();
            float dt = paused() ? 0 : Mathf.Min(.06f, Time.unscaledDeltaTime);
            if (!still)
            {
                clock += dt;
                burst = Mathf.Max(0, burst - dt / .58f);
                if (hitPulse) intake += dt / .34f;
                if (discharge > 0) discharge += dt / .36f;
            }
            else
            {
                burst = 0;
                hitPulse = false;
                discharge = 0;
            }

            int actualCharge = charge();
            if (actualCharge < 0)
            {
                power = from = target = burst = 0;
                Hide();
                return;
            }
            int shown = playback == null ? actualCharge : visualBank;
            float next = Mathf.Clamp01(shown / (float)capacity());
            if (next != target)
            {
                if (!still && next >= 1 && target < 1) burst = 1;
                from = power;
                target = next;
                tween = 0;
            }
            tween = Mathf.Min(1, tween + dt / .32f);
            power = Mathf.SmoothStep(from, target, still ? 1 : tween);

            bool active = power > .001f || releasing || discharge is > 0 and < 1;
            if (!active)
            {
                Hide();
                return;
            }

            // Sort with the actor even when the combat theater sorts every figure after a move.
            int index = actor.transform.GetSiblingIndex();
            var rear = behind.transform;
            if (rear.GetSiblingIndex() + 1 != index)
                rear.SetSiblingIndex(rear.GetSiblingIndex() < index ? index - 1 : index);
            index = actor.transform.GetSiblingIndex();
            var near = front.transform;
            if (near.GetSiblingIndex() != index + 1)
                near.SetSiblingIndex(near.GetSiblingIndex() < index ? index : index + 1);

            if (burst > 0 && !still)
            {
                stirringGround = true;
                groundPressure(feet, Mathf.Lerp(.032f,.21f,1-burst), burst);
            }
            else StopGroundPressure();
            UpdateLayer(behind, still);
            UpdateLayer(front, still);

            // These cropped overlays belong to the standing pose. The persistent mesh
            // remains independent while the articulated action frames supply their own pose.
            bool movement = idleFrame >= 0 && power >= .81f && !still;
            if (movement)
            {
                int frame = (idleFrame + (int)(clock * 8)) % locks.Length;
                if (!locks[frame]) locks[frame] = Resources.Load<Texture2D>("WatchHair/Wave" + frame);
                hair.texture = locks[frame];
            }
            hair.enabled = movement && hair.texture;
            if (actor.material && actor.material.HasProperty("_BurdenBreeze"))
            {
                actor.material.SetFloat("_BurdenBreeze", movement ? Mathf.InverseLerp(.80f, 1, power) : 0);
                actor.material.SetFloat("_BurdenLight", Mathf.InverseLerp(.36f, 1, power));
            }
        }

        void UpdateLayer(BurdenAuraMesh layer, bool still)
        {
            layer.rectTransform.anchorMin = layer.rectTransform.anchorMax = feet;
            layer.rectTransform.anchoredPosition = Vector2.zero;
            layer.rectTransform.sizeDelta = new Vector2(stage.rect.height, stage.rect.height) * actorHeight * 2;
            layer.Stage = stage;
            layer.Height = actorHeight;
            layer.Power = power;
            layer.Clock = still ? .33f : clock;
            layer.Burst = burst;
            layer.Intake = hitPulse ? intake : 2;
            layer.Discharge = discharge is > 0 and < 1 ? discharge : 2;
            layer.Hook = hook;
            layer.Fist = fist;
            layer.Interception = interception;
            layer.ReleasePower = playback == null ? 0 : Mathf.Clamp01(100f * playback.spent / capacity());
            layer.Still = still;
            layer.Guard = idleFrame >= 0;
            layer.enabled = true;
            layer.SetVerticesDirty();
        }

        void Hide()
        {
            if (behind) behind.enabled = false;
            if (front) front.enabled = false;
            if (hair) hair.enabled = false;
            StopGroundPressure();
            if (actor && actor.material && actor.material.HasProperty("_BurdenBreeze"))
            {
                actor.material.SetFloat("_BurdenBreeze", 0);
                actor.material.SetFloat("_BurdenLight", 0);
            }
        }

        void StopGroundPressure()
        {
            if (!stirringGround) return;
            stirringGround = false;
            groundPressure(Vector2.zero, 0, 0);
        }

        void OnDisable() => Hide();

        void OnDestroy()
        {
            if (behind) Destroy(behind.gameObject);
            if (front) Destroy(front.gameObject);
        }
    }

    internal sealed class BurdenAuraMesh : MaskableGraphic
    {
        internal bool Foreground, Still, Guard;
        internal RectTransform Stage;
        internal float Height, Power, Clock, Burst, Gather, Intake, Discharge, ReleasePower;
        internal Vector2 Hook, Fist, Interception;
        static readonly Color Gold = new(1, .62f, .12f);
        static readonly Color WhiteGold = new(1, .96f, .71f);
        static readonly Color Dust = new(.92f, .65f, .37f);

        static float Band(float lo, float hi, float level) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(lo, hi, level));
        static float Wave(float x) => Mathf.Max(0, Mathf.Sin(x * Mathf.PI));
        static Color Tint(Color tint, float alpha) => new(tint.r, tint.g, tint.b, Mathf.Clamp01(alpha));

        protected override void OnPopulateMesh(VertexHelper vertices)
        {
            vertices.Clear();
            float power = Power * (1 - .78f * Gather);
            float outer = Band(.24f, .98f, power);
            float pressure = Band(.52f, .9f, Power);
            int streams = Foreground ? 6 : 12;
            for (int index = 0; index < streams; index++)
            {
                if (outer <= 0) break;
                float side = index % 2 == 0 ? -1 : 1;
                float key = index * 1.618f + (Foreground ? .33f : 0);
                float phase = Mathf.Repeat(Clock * (.42f + Power * .63f) + key, 1);
                float height = Mathf.Lerp(.58f, 1.47f + .12f * Burst, outer) * (.82f + .21f * Mathf.Repeat(key, 1));
                float baseX = side * (.09f + .24f * Mathf.Repeat(key * .63f, 1));
                const int sections = 18;
                for (int j = 0; j < sections; j++)
                {
                    float y = j / (float)(sections - 1);
                    float spread = .093f + .082f * outer;
                    float phaseY = 8 * y - Clock * (2 + Power * 2) + key;
                    float bend = Mathf.Sin(phaseY) * .075f + Mathf.Sin(phaseY * 1.81f) * outer * .025f;
                    float x = baseX * (1 + .48f * y + Burst * .23f) +
                        bend * (.24f + outer) + side * spread * Wave(y);
                    var p = new Vector2(x, y * height - .022f);
                    float flow = .37f + .63f * Mathf.Pow(.5f + .5f * Mathf.Cos((y - phase) * 15 + key), 2);
                    float width = (.012f + .053f * outer) * Mathf.Pow(Wave(y), .58f);
                    float opacity = Foreground ? .54f : .86f;
                    // Thin white ridges are reserved for the last step, with amber left in the wider ribbons.
                    bool ridge = index % 3 == 0 && power >= .93f;
                    if (ridge) { opacity = .99f; width *= .38f; }
                    float alpha = opacity * outer * flow * (.18f + .82f * Wave(y)) * (1 - Band(.78f, 1, y));
                    Add(vertices, p + Vector2.left * width, Tint(Gold, 0));
                    Add(vertices, p, Tint(ridge ? new Color(1,.99f,.90f) : Color.Lerp(Gold, WhiteGold, .26f + .74f * outer * Mathf.Repeat(key, 1)), alpha));
                    Add(vertices, p + Vector2.right * width, Tint(Gold, 0));
                    if (j <= 0) continue;
                    int i = vertices.currentVertCount - 6;
                    vertices.AddTriangle(i, i + 3, i + 1);
                    vertices.AddTriangle(i + 1, i + 3, i + 4);
                    vertices.AddTriangle(i + 1, i + 4, i + 2);
                    vertices.AddTriangle(i + 2, i + 4, i + 5);
                }
            }

            if (!Foreground)
            {
                SoftDisk(vertices, new Vector2(0, .06f), new Vector2(.3f + pressure * .32f, .058f + .06f * pressure),
                    Tint(Dust, .32f * pressure + Burst * .28f), 18);
                SoftDisk(vertices, new Vector2(0, .36f), new Vector2(.43f, .55f),
                    Tint(Gold, .22f * outer * outer), 18);
                for (int i = 0; i < 8 && pressure > 0; i++)
                {
                    float phase = Mathf.Repeat(i * .371f + Clock * (.64f + pressure * .27f), 1);
                    float x = (i % 2 == 0 ? -1 : 1) * (.14f + phase * (.42f + .34f * Burst));
                    SoftDisk(vertices, new Vector2(x, .028f + .025f * Wave(phase)),
                        new Vector2(.10f + phase * .12f, .012f + .012f * phase),
                        Tint(Dust, .26f * pressure * Wave(phase)), 8);
                }
                if (Burst > 0 && !Still)
                {
                    float width = .33f + .48f * (1 - Burst);
                    SoftDisk(vertices, new Vector2(0, .025f), new Vector2(width, .037f), Tint(Gold, .43f * Burst), 20);
                    SoftDisk(vertices, new Vector2(0, .125f), new Vector2(width * .56f, .22f), Tint(WhiteGold, .18f * Burst), 16);
                }
                return;
            }

            float ember = Band(.10f, .21f, Power);
            float rise = Band(.39f, .91f, Power);
            for (int i = 0; i < (Still ? 8 : 24); i++)
            {
                float key = Mathf.Repeat(i * .6180339f, 1);
                float phase = Mathf.Repeat(key + Clock * (.61f + rise * (.6f + key)), 1);
                Vector2 start = i % 2 == 0 ? Fist : Hook;
                Vector2 low = start + new Vector2((key - .5f) * .17f, phase * .13f);
                float direction = i % 2 == 0 ? -1 : 1;
                Vector2 high = new(direction * (.19f + key * .26f) + Mathf.Sin(phase * 7 + i) * .065f,
                    phase * phase * (.65f + rise * .75f));
                float alpha = Wave(phase) * ember * (i < 5 ? .51f + Power * .34f : rise * .48f);
                Spark(vertices, Vector2.Lerp(low, high, rise),
                    new Vector2(.005f + key * .005f, .012f + rise * (.024f + key * .016f)),
                    Tint(i % 3 == 0 ? WhiteGold : Gold, alpha));
            }

            float debris = Band(.79f, 1, Power);
            for (int i = 0; i < 8 && debris > 0 && !Still; i++)
            {
                float key = Mathf.Repeat(i * .732f, 1);
                float phase = Mathf.Repeat(key + Clock * (.13f + .08f * key), 1);
                var p = new Vector2((i % 2 == 0 ? 1 : -1) * (.24f + key * .23f + Burst * .11f),
                    .07f + Wave(phase) * (.12f + key * .37f));
                Spark(vertices, p, new Vector2(.012f + key * .018f, .013f + key * .012f),
                    Tint(new Color(.35f, .27f, .20f), debris * Wave(phase)));
                Spark(vertices, p + new Vector2(-.004f, .008f), new Vector2(.01f, .005f),
                    Tint(Dust, debris * Wave(phase)));
            }

            float weaponGlow = Mathf.Max(Band(.27f, .98f, Power), Gather * ReleasePower);
            SoftDisk(vertices, Hook, new Vector2(.056f + weaponGlow * .088f, .063f + weaponGlow * .073f),
                Tint(Gold, weaponGlow * .59f), 14);
            SoftDisk(vertices, Hook, new Vector2(.027f + .037f * weaponGlow, .048f),
                Tint(WhiteGold, Mathf.Pow(weaponGlow, 1.45f)), 12);
            if (Guard && weaponGlow > .3f)
            {
                for (int i = 1; i <= 6; i++)
                {
                    float t = i / 7f;
                    var link = Hook + new Vector2(-.038f * t, .28f * t);
                    float flicker = .48f + .52f * Mathf.Sin(t * 8 - Clock * 4 + 1) * Mathf.Sin(t * 8 - Clock * 4 + 1);
                    Spark(vertices, link, new Vector2(.014f,.019f), Tint(Gold, weaponGlow * flicker * .62f));
                }
            }
            if (!Still && (Gather > 0 || Intake < 1))
                for (int i = 0; i < 11; i++)
                {
                    float t = i / 10f;
                    var p = Vector2.Lerp(Intake < 1 ? Interception : Fist + new Vector2(-.12f, -.43f), Hook, t);
                    p += Vector2.up * Wave(t) * .17f;
                    float wave = Mathf.Exp(-Mathf.Pow((t - (Intake < 1 ? Intake : Gather)) * 5, 2));
                    Spark(vertices, p, new Vector2(.015f, .019f), Tint(WhiteGold, wave * .88f));
                }
            if (Discharge < 1 && !Still)
                SoftDisk(vertices, Hook, new Vector2(.08f + Discharge * .17f, .07f + Discharge * .105f),
                    Tint(WhiteGold, (1 - Discharge) * ReleasePower), 16);
        }

        void Add(VertexHelper mesh, Vector2 position, Color tint) =>
            mesh.AddVert(position * (Height * (Stage ? Stage.rect.height : 1)), tint, Vector2.zero);

        void SoftDisk(VertexHelper mesh, Vector2 center, Vector2 radii, Color tint, int sides)
        {
            if (tint.a <= .001f) return;
            int start = mesh.currentVertCount;
            Add(mesh, center, tint);
            for (int j = 0; j <= sides; j++)
            {
                float angle = j * Mathf.PI * 2 / sides;
                Add(mesh, center + Vector2.Scale(radii, new Vector2(Mathf.Cos(angle), Mathf.Sin(angle))), Tint(tint, 0));
                if (j > 0) mesh.AddTriangle(start, start + j, start + j + 1);
            }
        }

        void Spark(VertexHelper mesh, Vector2 center, Vector2 radii, Color tint)
        {
            if (tint.a <= .001f) return;
            int start = mesh.currentVertCount;
            Add(mesh, center + new Vector2(0, radii.y), Tint(tint, tint.a * .18f));
            Add(mesh, center + new Vector2(-radii.x, 0), tint);
            Add(mesh, center + new Vector2(.004f, -radii.y), Tint(tint, tint.a * .4f));
            Add(mesh, center + new Vector2(radii.x, 0), tint);
            mesh.AddTriangle(start, start + 1, start + 2);
            mesh.AddTriangle(start, start + 2, start + 3);
        }
    }
}
