using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace InvisibleWars.Editor
{
    public static class EdenLandingClearanceSetup
    {
        public static void RunAndReview()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/GeneratedBoardPrototype.unity");
            var controller=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
            var spaces=(Transform[])typeof(BoardPrototypeController).GetField("spaces",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(controller);
            var roads=controller.gameObject.AddComponent<AdventureRoads>();roads.Initialize(spaces);
            var map=roads.Definition;int moved=0;
            foreach(var prop in map.scenery)
            {
                if(AdventurePlacement.LandingZonesClear(prop,spaces,roads.transform))continue;
                var original=prop.position;bool found=false;
                for(int ring=1;ring<=20&&!found;ring++)for(int angle=0;angle<32&&!found;angle++)
                {
                    float radians=angle*Mathf.PI/16;
                    prop.position=original+new Vector2(Mathf.Cos(radians),Mathf.Sin(radians))*ring*.15f;
                    if(!AdventurePlacement.LandingZonesClear(prop,spaces,roads.transform)||AdventurePlacement.RoadClearance(prop,roads)<AdventurePlacement.ActorClearance||AdventurePlacement.StreamDistance(prop.position,map)<map.streamHalfWidth+prop.footprintRadius)continue;
                    if(Vector2.Distance(prop.position,roads.transform.InverseTransformPoint(spaces[(int)prop.discoverAt].position))>5)continue;
                    if(map.scenery.Any(other=>other!=prop&&Vector2.Distance(other.position,prop.position)<other.footprintRadius+prop.footprintRadius+.15f))continue;
                    float width=prop.height*prop.texture.width/prop.texture.height;
                    if(prop.position.x-width*prop.pivot.x< -27||prop.position.x+width*(1-prop.pivot.x)>27||prop.position.y-prop.height*prop.pivot.y< -15.1875f||prop.position.y+prop.height*(1-prop.pivot.y)>15.1875f)continue;
                    found=true;
                }
                if(!found){prop.position=original;throw new Exception("Cannot safely clear landing overlap: "+prop.id);}
                foreach(var anchor in map.ambientAnchors)if(anchor.sceneryId==prop.id)anchor.position=prop.position;
                moved++;Debug.Log("Landing clearance moved "+prop.id+" from "+original+" to "+prop.position);
            }
            var errors=AdventurePlacement.Validate(roads,spaces);if(errors.Count>0)throw new Exception(string.Join("; ",errors));
            EditorUtility.SetDirty(map);AssetDatabase.SaveAssetIfDirty(map);
            Debug.Log("LandingClearance PASS: "+moved+" props repositioned; 36 landing zones and road/water/scenery clearances validated.");
            GenesisMapPlaybackReview.RunVisibility();
        }
    }
}
