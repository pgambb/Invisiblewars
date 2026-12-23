using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace InvisibleWars.Editor
{
    public static class GenesisScenerySetup
    {
        [MenuItem("Invisible Wars/Adventure Maps/Initialize Genesis scenery")]
        public static void Run()
        {
            foreach(var name in new[]{"Ground","ShadeTree","ShepherdShelter","ThornThicket"})
            {
                string path="Assets/Resources/GenesisScenery/"+name+".png";
                var importer=(TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType=TextureImporterType.Default;importer.alphaIsTransparency=name!="Ground";
                importer.mipmapEnabled=false;importer.isReadable=false;importer.maxTextureSize=2048;
                importer.textureCompression=TextureImporterCompression.CompressedHQ;importer.filterMode=FilterMode.Bilinear;importer.wrapMode=TextureWrapMode.Clamp;
                importer.SaveAndReimport();
            }
            var map=AssetDatabase.LoadAssetAtPath<AdventureMapDefinition>("Assets/Resources/GenesisAdventureMap.asset");
            if(map.scenery.Length>0){Debug.Log("Existing authored Genesis scenery preserved.");return;}
            EditorSceneManager.OpenScene("Assets/Scenes/GeneratedBoardPrototype.unity");
            var controller=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
            var data=new SerializedObject(controller).FindProperty("spaces");var spaces=new Transform[data.arraySize];
            for(int i=0;i<spaces.Length;i++)spaces[i]=(Transform)data.GetArrayElementAtIndex(i).objectReferenceValue;
            var roads=controller.gameObject.AddComponent<AdventureRoads>();roads.Initialize(spaces);
            map=roads.Definition;
            map.terrain=Resources.Load<Texture2D>("GenesisScenery/Ground");
            map.stream=new[]{new Vector2(-10.7f,15.2f),new Vector2(-10.3f,12),new Vector2(-9.7f,9),new Vector2(-8.6f,6.5f),new Vector2(-7.8f,4.35f),new Vector2(-6.4f,1.2f),new Vector2(-3,-.7f),new Vector2(-1.8f,-.5f)};
            map.streamHalfWidth=.42f;
            var props=new List<AdventureMapDefinition.Scenery>();
            void Place(string id,AdventureMapDefinition.SceneryKind kind,Vector2 wanted,float height)
            {
                string texture=kind.ToString();
                var prop=new AdventureMapDefinition.Scenery {id=id,kind=kind,texture=Resources.Load<Texture2D>("GenesisScenery/"+texture),height=height,
                    pivot=kind==AdventureMapDefinition.SceneryKind.ShadeTree?new Vector2(.48f,.115f):kind==AdventureMapDefinition.SceneryKind.ThornThicket?new Vector2(.5f,.25f):new Vector2(.5f,.16f),
                    footprintRadius=height*(kind==AdventureMapDefinition.SceneryKind.ShadeTree?.24f:kind==AdventureMapDefinition.SceneryKind.ThornThicket?.85f:.56f)};
                bool placed=false;
                for(int ring=0;ring<=5&&!placed;ring++)for(int step=0;step<(ring==0?1:16)&&!placed;step++)
                {
                    float angle=step*Mathf.PI/8;prop.position=wanted+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*ring*.5f;
                    if(!AdventurePlacement.LandingZonesClear(prop,spaces,roads.transform)||AdventurePlacement.RoadClearance(prop,roads)<AdventurePlacement.ActorClearance+.08f||AdventurePlacement.StreamDistance(prop.position,map)<map.streamHalfWidth+prop.footprintRadius+.15f)continue;
                    float width=height*prop.texture.width/prop.texture.height;
                    if(prop.position.x-width*prop.pivot.x< -26.7f||prop.position.x+width*(1-prop.pivot.x)>26.7f||prop.position.y-height*prop.pivot.y< -15||prop.position.y+height*(1-prop.pivot.y)>15)continue;
                    bool overlap=false;foreach(var other in props)if(Vector2.Distance(prop.position,other.position)<prop.footprintRadius+other.footprintRadius+.25f)overlap=true;
                    if(overlap)continue;
                    int nearest=0;float distance=float.MaxValue;for(int i=0;i<spaces.Length;i++){float d=Vector2.Distance(prop.position,controller.transform.InverseTransformPoint(spaces[i].position));if(d<distance){distance=d;nearest=i;}}
                    if(distance>4.6f)continue;prop.discoverAt=(BoardSpace)nearest;placed=true;
                }
                if(!placed)throw new InvalidOperationException("Could not place "+id+" without blocking a road.");
                props.Add(prop);
            }
            Place("family-shelter",AdventureMapDefinition.SceneryKind.ShepherdShelter,new Vector2(-22.5f,-1),2.2f);
            Place("resting-shelter",AdventureMapDefinition.SceneryKind.ShepherdShelter,new Vector2(-2.5f,7.5f),2.2f);
            Vector2[] trees={new(-24.5f,3),new(-24,6.6f),new(-22,10.3f),new(-17,6.7f),new(-16,3.6f),new(-14,5.8f),new(-12,8.7f),new(-7,8.3f),new(-6,11),new(-2,11.6f),new(1.8f,11),new(4.3f,6.3f),new(7.7f,9.6f),new(9.7f,7.1f),new(12.4f,5.7f),new(15.3f,4.4f),new(18.7f,5.8f),new(23.9f,7.2f),new(23.5f,2.5f),new(18.5f,.2f),new(14,-1.7f),new(10,-4.2f),new(18,-8.4f),new(22,-12.5f),new(-19,-2.8f),new(-14,-4.4f)};
            for(int i=0;i<trees.Length;i++)Place("shade-tree-"+(i+1),AdventureMapDefinition.SceneryKind.ShadeTree,trees[i],2.8f+(i%4)*.25f);
            Vector2[] thorns={new(-9,-6.1f),new(-6.5f,-8),new(-3.3f,-6),new(0,-6.7f),new(4.2f,-6.8f),new(7.2f,-4.8f),new(11.4f,-8),new(13.6f,-10.5f),new(-10.5f,-11.7f),new(-6,-11.7f)};
            for(int i=0;i<thorns.Length;i++)Place("thorn-thicket-"+(i+1),AdventureMapDefinition.SceneryKind.ThornThicket,thorns[i],1.15f+(i%3)*.1f);
            map.scenery=props.ToArray();
            GenesisHabitatSetup.Populate(map,roads);
            Debug.Log("Crossing center="+roads.transform.InverseTransformPoint(roads.Get(BoardSpace.CreekBank,BoardSpace.CreekBridge).At(.5f))+" water samples="+map.stream.Length+" water distance="+AdventurePlacement.StreamDistance(roads.transform.InverseTransformPoint(roads.Get(BoardSpace.CreekBank,BoardSpace.CreekBridge).At(.5f)),map));
            var errors=AdventurePlacement.Validate(roads,spaces);if(errors.Count>0)throw new InvalidOperationException(string.Join("; ",errors));
            EditorUtility.SetDirty(map);AssetDatabase.SaveAssets();Debug.Log("Genesis scenery authored and validated: "+props.Count+" independent objects.");
        }
    }
}
