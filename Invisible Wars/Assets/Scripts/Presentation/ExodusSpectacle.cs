using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace InvisibleWars
{
    internal sealed class ExodusSpectacle : MonoBehaviour
    {
        private Transform[] spaces;
        private Func<bool> paused, reduced;
        private Transform scenery;
        private Sprite[] luciferCharge;
        private SpriteRenderer terrain, moses, lucifer, pillar, sphere, bed;
        private readonly List<SpriteRenderer> waves = new(), marks = new();
        private readonly List<Sprite> owned = new();
        private Sprite soft, rest;
        private Texture2D brush;
        private float opening;
        private bool watersReturned;
        private GameObject army;
        private SpriteRenderer cloudFace;
        private readonly List<Texture2D> textures = new();
        private Sprite water, sand, smoke;
        private Vector3 shore, far, normal;
        private readonly SpriteRenderer[] spirits = new SpriteRenderer[3];
        private AudioSource effects, surf;

        internal void Setup(Transform[] points, Func<bool> menu, Func<bool> reduce)
        {
            if (scenery != null)
            {
                scenery.gameObject.SetActive(false);
                Destroy(scenery.gameObject);
                foreach (var sprite in owned)
                    if (sprite != soft && sprite != water && sprite != sand && sprite != smoke) Destroy(sprite);
                owned.RemoveAll(sprite => sprite != soft && sprite != water && sprite != sand && sprite != smoke);
            }
            waves.Clear();
            marks.Clear();
            spaces = points;
            paused = menu;
            reduced = reduce;
            settledSpirits = 0;
            opening = 0;
            watersReturned = false;
            scenery = new GameObject("Red Sea and pillar").transform;
            scenery.SetParent(transform, false);
            effects = scenery.gameObject.AddComponent<AudioSource>();
            surf = scenery.gameObject.AddComponent<AudioSource>();
            surf.loop = true;
            surf.clip = Resources.Load<AudioClip>("PrototypeAudio/SeaWind");
            surf.volume = .23f;
            terrain = transform.Find("Illustrated Board Terrain")?.GetComponent<SpriteRenderer>();
            shore = Point(ExodusRoute.Shore);
            far = Point(BoardSpace.Boss);
            Vector3 axis = (far - shore).normalized;
            normal = new Vector3(-axis.y, axis.x);
            if (soft == null)
            {
                brush = new Texture2D(64, 64);
                for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    float r = Vector2.Distance(new Vector2(x, y), Vector2.one * 31.5f) / 32;
                    brush.SetPixel(x,y,new Color(1,1,1,1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.73f,1,r))));
                }
                brush.Apply();
                soft = SpriteFor(brush);
            }
            if (water == null)
            {
                var wallArt = Resources.Load<Texture2D>("MosesRegions/SeaWall");
                water = Sprite.Create(wallArt, new Rect(0, 0, wallArt.width, wallArt.height),
                    Vector2.one * .5f, wallArt.width, 0, SpriteMeshType.FullRect);
                owned.Add(water);
                var bedArt = Resources.Load<Texture2D>("MosesRegions/SeaFloor");
                sand = Sprite.Create(bedArt, new Rect(0, 0, bedArt.width, bedArt.height),
                    Vector2.one * .5f, bedArt.width, 0, SpriteMeshType.FullRect);
                owned.Add(sand);
                smoke = LandscapeBrush(2);
            }
            float angle = Mathf.Atan2(axis.y, axis.x) * Mathf.Rad2Deg;
            Vector3 middle = (far + shore) / 2;
            float length = Vector3.Distance(shore, far);
            bed = Shape("Seabed", middle, new Vector2(length * 1.08f, 1), new Color(.84f,.77f,.65f), -3);
            bed.sprite = sand;
            bed.transform.localScale += Vector3.up*3;
            bed.transform.rotation = Quaternion.Euler(0,0,angle);
            for (int i=0;i<2;i++)
            {
                var wave = Shape("Sea swell", middle, new Vector2(length * 1.04f, 3.4f),
                    Color.white,-2);
                wave.sprite = water;
                wave.flipX = i == 1;
                wave.transform.rotation = bed.transform.rotation;
                waves.Add(wave);
            }
            pillar = Shape("Pillar", shore + Vector3.up, new Vector2(.6f,2.1f),Color.white,3);
            pillar.sprite = smoke;
            pillar.transform.localScale = new Vector3(.8f,8.4f,1);
            cloudFace = Shape("Cloud toward the army",shore, new Vector2(.7f,2.1f),new Color(.31f,.33f,.39f,.9f),2);
            cloudFace.sprite = smoke;
            cloudFace.transform.localScale = new Vector3(.9f,8.4f,1);
            cloudFace.enabled = false;
            army = new GameObject("Pursuing host");
            army.transform.SetParent(scenery, false);
            for (int i = 0; i < 13; i++)
            {
                Vector3 at = Point(ExodusRoute.LastCamp) + new Vector3(-.55f-i*.20f,.53f+.08f*Mathf.Sin(i));
                if (i % 3 == 0)
                {
                    var silhouette = Figure("MosesChariot",at,.25f);
                    silhouette.color = new Color(.34f,.31f,.31f);
                    silhouette.transform.SetParent(army.transform,true);
                }
                var torch = Shape("Distant torch",at+Vector3.up*.14f,new Vector2(.045f,.09f),new Color(1,.65f,.24f),4);
                torch.transform.SetParent(army.transform,true);
            }
            army.SetActive(false);
            Figure("MosesArcher",Point(BoardSpace.CreekBridge)+Vector3.up*.52f,.41f);
            Figure("MosesArcher",Point(BoardSpace.Reeds)+Vector3.up*.57f,.38f);
            Vector3 nearRock = Point(ExodusRoute.LastCamp) + new Vector3(-.75f, 1.35f);
            Shape("Rock of Moses",nearRock,new Vector2(.92f,.48f),new Color(.4f,.34f,.29f),4);
            moses = Figure("MosesRaised",nearRock + Vector3.up * .6f,1.05f);
            moses.flipX = true;
            rest = SpriteFor(Resources.Load<Texture2D>("Story/MosesRest"));
            lucifer = Figure("MosesLucifer",far + Vector3.up * 1.15f,1.25f);
            luciferCharge = new Sprite[5];
            for(int i=0;i<5;i++) luciferCharge[i]=SpriteFor(BattleStage.CelestialArt(BoardChapter.Moses,"Gather",i));
            lucifer.sprite = luciferCharge[0];
            lucifer.transform.localScale *= 1.75f;
            lucifer.enabled = false;
            sphere = Shape("Gathering darkness",lucifer.transform.position + Vector3.left*.28f,Vector2.zero,new Color(.17f,.03f,.25f),10);
            SetWaves();
        }

        private Vector3 Point(BoardSpace space) => spaces[(int)space].position;
        // Keep the long layers in local coordinates so both water walls follow the illustrated shoreline.
        private Sprite LandscapeBrush(int kind)
        {
            const int width = 256, height = 64;
            var texture = new Texture2D(width,height,TextureFormat.RGBA32,false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float u = x / (width - 1f), v = y / (height - 1f);
                float grain = Mathf.PerlinNoise(u*27, v*9);
                float ripples = Mathf.PerlinNoise(u*16, v*48+grain*2);
                float border = Mathf.Min(u,1-u)*9;
                float contour = Mathf.Sin(u*Mathf.PI)*.37f+.07f*grain;
                float alpha = Mathf.Clamp01((contour-Mathf.Abs(v-.5f))*10)*Mathf.Clamp01(border);
                float light = kind == 0 ? .58f+.42f*ripples : .68f+.32f*grain;
                if (kind == 2) alpha *= Mathf.PerlinNoise(u*7,v*5)*1.4f;
                if (kind == 0)
                {
                    float crest = .73f + .08f*Mathf.Sin(u*49 + grain*2) + .11f*grain;
                    float foot = .13f + .10f*Mathf.Sin(u*21);
                    float heightAboveFoot = Mathf.InverseLerp(foot,crest,v);
                    float foam = Mathf.SmoothStep(0,1,Mathf.InverseLerp(.77f,1,heightAboveFoot + .12f*ripples));
                    var face = Color.Lerp(new Color(.07f,.21f,.32f),new Color(.12f,.51f,.61f),heightAboveFoot);
                    face = Color.Lerp(face, new Color(.79f,.91f,.9f),foam);
                    face *= .78f + .34f * grain + .16f * ripples;
                    face.a = Mathf.Clamp01((crest-v)*23)*Mathf.Clamp01((v-foot)*19)*Mathf.Clamp01(border);
                    texture.SetPixel(x,y,face);
                }
                else texture.SetPixel(x,y,new Color(light,light,light,alpha));
            }
            texture.Apply();
            textures.Add(texture);
            var sprite = Sprite.Create(texture,new Rect(0,0,width,height),Vector2.one*.5f,width,0,SpriteMeshType.FullRect);
            owned.Add(sprite);
            return sprite;
        }
        private Sprite SpriteFor(Texture2D t)
        {
            var sprite = Sprite.Create(t,new Rect(0,0,t.width,t.height),Vector2.one*.5f,t.height,0,SpriteMeshType.FullRect);
            owned.Add(sprite);
            return sprite;
        }
        private SpriteRenderer Shape(string label, Vector3 at, Vector2 size, Color tint, int order)
        {
            var r = new GameObject(label).AddComponent<SpriteRenderer>();
            r.transform.SetParent(scenery,false);
            r.transform.position = at;
            r.transform.localScale = new Vector3(size.x,size.y,1);
            r.sprite = soft;
            r.color = tint;
            r.sortingOrder = order;
            return r;
        }
        private SpriteRenderer Figure(string name, Vector3 at, float size)
        {
            var r = Shape(name,at,Vector2.one*size,Color.white,8);
            r.sprite = SpriteFor(Resources.Load<Texture2D>("Story/"+name));
            return r;
        }
        internal void Sound(string name, Vector3 at, float gain)
        {
            var clip = Resources.Load<AudioClip>("PrototypeAudio/"+name);
            if (clip == null) return;
            effects.panStereo = Mathf.Clamp((at.x-Camera.main.transform.position.x)/8,-.85f,.85f);
            effects.PlayOneShot(clip,gain);
        }
        private IEnumerator Animate(float seconds, Action<float> draw)
        {
            for (float t=0;t<seconds;)
            {
                if (!paused()) { draw(Mathf.SmoothStep(0,1,t/seconds)); t+=Time.deltaTime; }
                yield return null;
            }
            draw(1);
        }
        internal void UpdateLandscape(int phase, bool atShore)
        {
            if (paused()) { if (surf.isPlaying) surf.Pause(); return; }
            if (atShore && !watersReturned && !surf.isPlaying && surf.clip != null) { surf.UnPause(); if (!surf.isPlaying) surf.Play(); }
            Color light = phase switch { 1 => new Color(1,.78f,.65f), 2 => new Color(.53f,.61f,.78f), 3 => new Color(.92f,.83f,.81f), _ => Color.white };
            if (terrain != null) terrain.color = Color.Lerp(terrain.color,light,Time.deltaTime*3);
            pillar.color = phase == 2 ? new Color(1,.59f,.21f,.87f) : new Color(.92f,.93f,.95f,.84f);
            if (!reduced()) pillar.transform.localScale = new Vector3(.62f+.045f*Mathf.Sin(Time.time*2),8.4f,1);
            if (atShore && !watersReturned) SetWaves();
        }
        private void SetWaves()
        {
            bed.enabled = opening > .001f;
            float reach = Mathf.SmoothStep(0f, 1f, opening);
            float length = Vector3.Distance(shore, far) * reach;
            var center = Vector3.Lerp(shore, far, reach * .5f);
            bed.transform.position = center;
            bed.transform.localScale = new Vector3(length * 1.045f, 4.5f * Mathf.Sqrt(reach) / sand.bounds.size.y, 1);
            for (int i=0;i<waves.Count;i++)
            {
                waves[i].enabled = opening > .001f;
                var tint = i == 0 ? new Color(.54f,.72f,.84f) : new Color(.37f,.54f,.70f);
                tint.a = Mathf.SmoothStep(0,1,opening*3);
                waves[i].color = tint;
                float drift = reduced() ? 0 : .026f*Mathf.Sin(Time.time*1.4f+i);
                waves[i].transform.localScale = new Vector3(length, (2.3f * Mathf.Sqrt(reach)) / water.bounds.size.y, 1);
                waves[i].transform.position = center + normal*((i%2==0?1:-1)*(.1f+Mathf.Sqrt(reach)*2.05f)+drift);
            }
        }
        internal IEnumerator Shore()
        {
            army.SetActive(true);
            cloudFace.enabled = true;
            cloudFace.transform.position = Point(ExodusRoute.LastCamp) + Vector3.up + Vector3.left*.32f;
            Sound("Hooves",Point(ExodusRoute.LastCamp),.24f);
            Vector3 from = pillar.transform.position;
            yield return Animate(reduced()? .35f:1.7f,t=>pillar.transform.position=Vector3.Lerp(from,Point(ExodusRoute.LastCamp)+Vector3.up,t));
        }
        internal IEnumerator PartSea()
        {
            yield return Animate(reduced()? .55f:3.2f,t=>{opening=t;SetWaves();});
            lucifer.enabled = true;
        }
        internal IEnumerator ReleaseSpirits()
        {
            Vector3 lip = lucifer.transform.position + new Vector3(-.22f,.22f,0);
            Vector3 landing = Point(ExodusRoute.Finale[11]);
            for (int i = 0; i < spirits.Length; i++)
            {
                Sound("SpiritCroak", lip, .55f);
                var rest = lucifer.transform.localScale;
                yield return Animate(reduced() ? .08f : .32f, t => { lucifer.sprite=luciferCharge[reduced()?4:Mathf.RoundToInt(4*Mathf.Sin(t*Mathf.PI))]; lucifer.transform.localScale=rest; });
                var actor = Shape("Crossing spirit " + (i+1), lip, Vector2.one, Color.white, 12);
                actor.sprite = SpriteFor(PrototypeArt.ReadTexture(BoardPrototypeController.SpiritArt[i]));
                spirits[i] = actor;
                yield return HopSpirit(actor, lip, landing);
                int stop = 6 + 2*i;
                yield return HopSpirit(actor, landing, Point(ExodusRoute.Finale[10]));
                // Continue down the passage while the next spirit emerges behind it.
                StartCoroutine(FinishSpiritHops(i, stop));
            }
            while (settledSpirits < spirits.Length) yield return null;
        }

        private int settledSpirits;
        private IEnumerator FinishSpiritHops(int i, int stop)
        {
            for (int step=9; step>=stop; step--)
                yield return HopSpirit(spirits[i], spirits[i].transform.position, Point(ExodusRoute.Finale[step]));
            settledSpirits++;
        }

        private IEnumerator HopSpirit(SpriteRenderer actor, Vector3 from, Vector3 to)
        {
            yield return Animate(reduced() ? .13f : .46f, t => {
                actor.transform.position = Vector3.Lerp(from,to,t) + Vector3.up*(reduced()?0:.65f*Mathf.Sin(t*Mathf.PI));
            });
        }

        internal void DismissSpirit(int i) => spirits[i].enabled = false;

        internal IEnumerator Volley(List<BoardSpace> targets, Func<IEnumerator> cover)
        {
            ClearVolley();
            Sound("ArcherWhistle",Point(targets[0]),.45f);
            foreach(var tile in targets) marks.Add(Shape("Volley warning",Point(tile),new Vector2(.59f,.27f),new Color(1,.43f,.13f,.72f),4));
            yield return Animate(.35f,t=>{});
            yield return cover();
            yield return Animate(.34f,t=>{});
            var arrows = new List<SpriteRenderer>();
            foreach(var tile in targets) arrows.Add(Shape("Descending arrow",Point(tile),new Vector2(.032f,.35f),new Color(.26f,.17f,.09f),9));
            Sound("BowShot",Point(targets[0]),.55f);
            Sound("ArrowRush",Point(targets[^1]),.35f);
            yield return Animate(.52f,t=>{
                for(int i=0;i<arrows.Count;i++)
                    arrows[i].transform.position=Point(targets[i])+(reduced()?Vector3.zero:Vector3.up*(1-t+Mathf.Sin(t*Mathf.PI))*1.4f+Vector3.left*(1-t));
            });
            Sound("GuardImpact",Point(targets[^1]),.3f);
            foreach(var arrow in arrows) Destroy(arrow.gameObject);
        }
        internal void ClearVolley()
        {
            foreach(var mark in marks) Destroy(mark.gameObject);
            marks.Clear();
        }
        internal IEnumerator ReturnWaters()
        {
            lucifer.enabled = false;
            yield return Animate(reduced() ? .55f : 2.1f,t=>{ opening=1-t; SetWaves(); });
            army.SetActive(false);
            watersReturned = true;
            surf.Stop();
        }

        internal IEnumerator Ambush(bool success, Vector3 hero)
        {
            lucifer.enabled=true;
            var aim=success?hero+Vector3.up*.4f:moses.transform.position;
            yield return Animate(reduced()?.45f:1.4f,t=>sphere.transform.localScale=Vector3.one*(.1f+t*.5f));
            var delta=aim-sphere.transform.position;
            var beam=Shape("Lucifer's beam",(aim+sphere.transform.position)/2,new Vector2(delta.magnitude,.14f),new Color(.47f,.16f,.66f),10);
            beam.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg);
            Sound("GuardImpact",aim,.6f);
            yield return Animate(.55f,t=>beam.color=Color.Lerp(new Color(.47f,.16f,.66f),Color.clear,t));
            var flash = Shape("Impact at the shore",aim,Vector2.one*.3f,success?Color.white:new Color(.6f,.24f,.75f),11);
            yield return Animate(.4f,t=>{
                flash.transform.localScale=Vector3.one*(reduced()?.55f:.3f+t);
                var tint=flash.color; tint.a=1-t; flash.color=tint;
            });
            sphere.enabled=false;
            if(success) moses.sprite=rest;
            else yield return Animate(reduced()?.25f:.8f,t=>moses.transform.rotation=Quaternion.Euler(0,0,-86*t));
            yield return Animate(.65f,t=>{});
        }
        private void OnDestroy()
        {
            foreach(var sprite in owned) Destroy(sprite);
            foreach(var t in textures) Destroy(t);
            if (brush!=null) Destroy(brush);
        }
    }
}