using System;
using UnityEngine;

namespace InvisibleWars
{
    [Flags] public enum AdventureTerrain
    {
        None=0, Grassland=1, Forest=2, TreeCanopy=4, River=8, Pond=16, Riverbank=32,
        RockyTerrain=64, FlowerBeds=128, OpenSky=256, Roads=512, Buildings=1024, RestrictedTerrain=2048
    }
    public enum AmbientMovementDomain { Ground, Water, Air }
    public enum AmbientAnchorKind { Perch, Grazing, WaterAccess }
    [Serializable] public sealed class AdventureTerrainRegion
    {
        public string id;
        public AdventureTerrain terrain;
        public Vector2[] boundary=Array.Empty<Vector2>();
    }
    [Serializable] public sealed class AdventureHabitatRegion
    {
        public string id;
        public Vector2[] boundary=Array.Empty<Vector2>();
        public AmbientMovementDomain domain;
        public AdventureTerrain allowedTerrain=AdventureTerrain.Grassland;
        public AdventureTerrain excludedTerrain=AdventureTerrain.River|AdventureTerrain.Pond|AdventureTerrain.Roads|AdventureTerrain.Buildings|AdventureTerrain.RestrictedTerrain;
        public float elevation;
        public int seedSalt;
        public string[] anchorIds=Array.Empty<string>();
    }
    [Serializable] public sealed class AdventureAmbientAnchor
    {
        public string id;
        public AmbientAnchorKind kind;
        public Vector2 position;
        public float elevation;
        public string sceneryId;
    }
    [Serializable] public sealed class AdventureFlightCurve
    {
        public string id,habitatId;
        public Vector2 start,controlA,controlB,end;
        public float elevation=5;
        public Vector2 Evaluate(float t){t=Mathf.Clamp01(t);float u=1-t;return u*u*u*start+3*u*u*t*controlA+3*u*t*t*controlB+t*t*t*end;}
    }
}
