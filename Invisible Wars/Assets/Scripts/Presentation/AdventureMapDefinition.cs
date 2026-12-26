using System;
using UnityEngine;

namespace InvisibleWars
{
    // Presentation only. BoardRun remains the authority for legal movement and costs.
    [CreateAssetMenu(menuName = "Invisible Wars/Adventure map presentation")]
    public sealed class AdventureMapDefinition : ScriptableObject
    {
        [Serializable] public sealed class Road
        {
            public BoardSpace from, to;
            public Vector2 controlA, controlB;
            [Range(.2f, .8f)] public float width = .46f;
            public bool crossing;
        }
        public enum SceneryKind { ShadeTree, ShepherdShelter, ThornThicket, Building, Timber, Quarry, Rock, Reeds, Cart }
        [Serializable] public sealed class Scenery
        {
            public string id;
            public SceneryKind kind;
            public Texture2D texture;
            // Optional normalized atlas window. Older definitions use the whole texture.
            public Rect atlas;
            public Rect Source => atlas.width>0 && atlas.height>0
                ? new Rect(atlas.x*texture.width,atlas.y*texture.height,atlas.width*texture.width,atlas.height*texture.height)
                : new Rect(0,0,texture.width,texture.height);
            public float Width => height*Source.width/Source.height;
            public Vector2 position;
            public Vector2 pivot = new Vector2(.5f,.12f);
            public float height = 3;
            public float footprintRadius = .55f;
            public BoardSpace discoverAt;
        }
        public AdventureTerrainRegion[] terrainRegions=Array.Empty<AdventureTerrainRegion>();
        public AdventureHabitatRegion[] habitats=Array.Empty<AdventureHabitatRegion>();
        public AdventureAmbientAnchor[] ambientAnchors=Array.Empty<AdventureAmbientAnchor>();
        public AdventureFlightCurve[] flightCurves=Array.Empty<AdventureFlightCurve>();
        public Texture2D terrain;
        public Scenery[] scenery = Array.Empty<Scenery>();
        public Vector2[] stream = Array.Empty<Vector2>();
        public float streamHalfWidth = .45f;
        public int version = 1;
        public BoardChapter chapter = BoardChapter.Genesis;
        public Road[] roads = Array.Empty<Road>();
    }
}
