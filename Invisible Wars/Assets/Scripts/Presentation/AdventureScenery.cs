using System;
using System.Collections.Generic;
using UnityEngine;

namespace InvisibleWars
{
    public sealed class AdventureScenery : MonoBehaviour
    {
        readonly List<(AdventureMapDefinition.Scenery Definition,SpriteRenderer Renderer)> pieces=new();
        readonly List<Sprite> sprites=new();
        AdventureMapDefinition map;
        Sprite shadow;
        Texture2D shade;
        readonly List<SpriteRenderer> shadows=new();
        void Ground(AdventureMapDefinition.Scenery prop)
        {
            if(!shadow)
            {
                shade=new Texture2D(64,64,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
                for(int y=0;y<64;y++)for(int x=0;x<64;x++)
                {
                    float r=new Vector2(x-31.5f,y-31.5f).magnitude/32;
                    shade.SetPixel(x,y,new Color(.14f,.07f,.025f,.63f*(1-Mathf.SmoothStep(0,1,r))));
                }
                shade.Apply(false,true);
                shadow=Sprite.Create(shade,new Rect(0,0,64,64),Vector2.one*.5f,64);
                sprites.Add(shadow);
            }
            var foot=new GameObject(prop.id+" ground shade").AddComponent<SpriteRenderer>();
            foot.transform.SetParent(transform,false);
            var shift=map.chapter==BoardChapter.Abraham ? new Vector2(.035f,.07f) : new Vector2(.08f,-.02f);
            foot.transform.localPosition=prop.position+shift*prop.height;
            foot.transform.localScale=new Vector3(prop.Width*1.36f,prop.height*.65f,1);
            foot.sprite=shadow;foot.sortingOrder=-1;foot.forceRenderingOff=true;
            shadows.Add(foot);
        }
        MaterialPropertyBlock textureBinding;
        public int Count=>pieces.Count;
        public void Initialize(AdventureRoads roads,Transform[] spaces)
        {
            map=roads.Definition;
            textureBinding=new MaterialPropertyBlock();
            var errors=AdventurePlacement.Validate(roads,spaces);
            if(errors.Count>0)throw new InvalidOperationException(map.chapter+" scenery validation: "+string.Join("; ",errors));
            foreach(var space in spaces)if(!space.GetComponent<AdventureDepthSort>())space.gameObject.AddComponent<AdventureDepthSort>();
            foreach(var prop in map.scenery)
            {
                var item=new GameObject(map.chapter+" scenery: "+prop.id).AddComponent<SpriteRenderer>();item.transform.SetParent(transform,false);item.transform.localPosition=prop.position;
                item.sprite=Sprite.Create(prop.texture,prop.Source,prop.pivot,prop.Source.height/prop.height,0,SpriteMeshType.FullRect);
                if(map.chapter is BoardChapter.Noah or BoardChapter.Abraham or BoardChapter.Jacob or BoardChapter.Joseph or BoardChapter.Moses or BoardChapter.Wilderness)
                {
                    Ground(prop);
                    item.flipX=map.chapter is BoardChapter.Joseph or BoardChapter.Moses or BoardChapter.Wilderness
                        ? prop.id is "Crags" or "Shelf" or "DryWell" or "Shade" or "Cairn" or "Barn" or "Slope" or "Upper" or "Dune" or "Wagon"
                        : map.chapter==BoardChapter.Jacob
                        ? prop.id is "NightRest" or "Lookout" or "Tether" or "Ridge" or "Crags" or "Oak" or "Hollow" or "Cistern" or "Thicket" or "Glade" or "Rock" or "BluffWest" or "Moon"
                        : map.chapter==BoardChapter.Abraham
                        ? prop.id is "Grove" or "Caravan" or "Citadel" or "Wadi" or "Ravine" or "Limestone" or "Rim" or "Shelf" or "River" or "Shade" or "Upper" or "Ruin" or "Dry"
                        : prop.id is "TowerWest" or "Courtyard" or "Farm" or "Shade" or "CutStone" or "Cedar";
                }
                sprites.Add(item.sprite);item.gameObject.AddComponent<AdventureDepthSort>();pieces.Add((prop,item));
                item.forceRenderingOff=true;
            }
        }
        public bool HasTerrain => map && map.terrain;
        public void ApplyTerrain(SpriteRenderer painting)
        {
            if(!map||!map.terrain)return;
            var old=painting.sprite;
            var replacement=Sprite.Create(map.terrain,new Rect(0,0,map.terrain.width,map.terrain.height),old.pivot/old.rect.size,old.pixelsPerUnit*map.terrain.width/old.rect.width,0,SpriteMeshType.FullRect);
            sprites.Add(replacement);painting.sprite=replacement;
            if(map.chapter==BoardChapter.Wilderness)
            {
                // Match the chase camera's safe extents, including the southern HUD margin.
                var size=painting.bounds.size;
                painting.transform.localScale=Vector3.Scale(painting.transform.localScale,
                    new Vector3(38f/size.x,21.375f/size.y,1));
            }
        }
        internal void Reveal(BoardRun run,SpriteRenderer terrain,bool onMap)
        {
            foreach(var foot in shadows)foot.forceRenderingOff=!onMap;
            foreach(var (prop,renderer) in pieces)
            {
                renderer.forceRenderingOff=!onMap;
                renderer.color=terrain.color;
                renderer.sharedMaterial=terrain.sharedMaterial;
                renderer.GetPropertyBlock(textureBinding);
                textureBinding.SetTexture("_MainTex",prop.texture);
                renderer.SetPropertyBlock(textureBinding);
            }
        }
        public SpriteRenderer Find(string id)
        {
            foreach(var piece in pieces)if(piece.Definition.id==id)return piece.Renderer;return null;
        }
        void OnDestroy(){if(shade)Destroy(shade);foreach(var sprite in sprites)if(sprite){if(Application.isPlaying)Destroy(sprite);else DestroyImmediate(sprite);}}
    }
}
