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
        MaterialPropertyBlock textureBinding;
        public int Count=>pieces.Count;
        public void Initialize(AdventureRoads roads,Transform[] spaces)
        {
            map=roads.Definition;
            textureBinding=new MaterialPropertyBlock();
            var errors=AdventurePlacement.Validate(roads,spaces);
            if(errors.Count>0)throw new InvalidOperationException("Genesis scenery validation: "+string.Join("; ",errors));
            foreach(var space in spaces)if(!space.GetComponent<AdventureDepthSort>())space.gameObject.AddComponent<AdventureDepthSort>();
            foreach(var prop in map.scenery)
            {
                var item=new GameObject("Genesis scenery: "+prop.id).AddComponent<SpriteRenderer>();item.transform.SetParent(transform,false);item.transform.localPosition=prop.position;
                item.sprite=Sprite.Create(prop.texture,new Rect(0,0,prop.texture.width,prop.texture.height),prop.pivot,prop.texture.height/prop.height,0,SpriteMeshType.FullRect);
                sprites.Add(item.sprite);item.gameObject.AddComponent<AdventureDepthSort>();pieces.Add((prop,item));
                item.forceRenderingOff=true;
            }
        }
        public void ApplyTerrain(SpriteRenderer painting)
        {
            if(!map||!map.terrain)return;
            var old=painting.sprite;
            var replacement=Sprite.Create(map.terrain,new Rect(0,0,map.terrain.width,map.terrain.height),old.pivot/old.rect.size,old.pixelsPerUnit*map.terrain.width/old.rect.width,0,SpriteMeshType.FullRect);
            sprites.Add(replacement);painting.sprite=replacement;
        }
        internal void Reveal(BoardRun run,SpriteRenderer terrain,bool onMap)
        {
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
        void OnDestroy(){foreach(var sprite in sprites)if(sprite){if(Application.isPlaying)Destroy(sprite);else DestroyImmediate(sprite);}}
    }
}
