using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace InvisibleWars.Editor
{
    [CustomEditor(typeof(AdventureMapDefinition))]
    public sealed class AdventureMapEditor : UnityEditor.Editor
    {
        [MenuItem("Invisible Wars/Adventure Maps/Create Genesis road definition")]
        public static void CreateGenesis()
        {
            const string path="Assets/Resources/GenesisAdventureMap.asset";
            if(AssetDatabase.LoadAssetAtPath<AdventureMapDefinition>(path)) { Debug.Log("Preserved existing Genesis definition."); return; }
            EditorSceneManager.OpenScene("Assets/Scenes/GeneratedBoardPrototype.unity");
            var controller=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
            var property=new SerializedObject(controller).FindProperty("spaces");
            var spaces=new Transform[property.arraySize];
            for(int i=0;i<spaces.Length;i++)spaces[i]=(Transform)property.GetArrayElementAtIndex(i).objectReferenceValue;
            var map=CreateInstance<AdventureMapDefinition>();
            var roads=new List<AdventureMapDefinition.Road>();
            var unique=new HashSet<(int,int)>();
            for(int i=0;i<spaces.Length;i++)foreach(var next in BoardRun.Exits((BoardSpace)i,BoardChapter.Genesis))
            {
                int a=Math.Min(i,(int)next), b=Math.Max(i,(int)next);
                if(!unique.Add((a,b)))continue;
                Vector2 start=controller.transform.InverseTransformPoint(spaces[a].position), end=controller.transform.InverseTransformPoint(spaces[b].position);
                Vector2 delta=end-start, normal=new Vector2(-delta.y,delta.x).normalized;
                bool crossing=a==(int)BoardSpace.CreekBank && b==(int)BoardSpace.CreekBridge;
                float bend=crossing?0:Mathf.Min(.65f,delta.magnitude*.11f)*(((a+b)%2==0)?1:-1);
                roads.Add(new AdventureMapDefinition.Road { from=(BoardSpace)a,to=(BoardSpace)b,
                    controlA=Vector2.Lerp(start,end,.32f)+normal*bend,controlB=Vector2.Lerp(start,end,.68f)+normal*bend,
                    width=crossing?.42f:.46f,crossing=crossing });
            }
            map.roads=roads.ToArray();
            AssetDatabase.CreateAsset(map,path); AssetDatabase.SaveAssets();
            Debug.Log($"Created Genesis presentation with {roads.Count} roads; graph untouched.");
        }
        public override void OnInspectorGUI()
        {
            EditorGUILayout.HelpBox("Presentation geometry only. The existing BoardRun graph controls legal moves. Select a road to tune its two scene handles. Save retains Undo/Redo.",MessageType.Info);
            DrawDefaultInspector();
            selected=EditorGUILayout.IntField("Road handle index",selected);
            sceneryIndex=EditorGUILayout.IntField("Scenery handle index (-1 hides)",sceneryIndex);
            habitatIndex=EditorGUILayout.IntField("Habitat handle index (-1 hides)",habitatIndex);
            terrainIndex=EditorGUILayout.IntField("Terrain region index (-1 hides)",terrainIndex);
            showAmbient=EditorGUILayout.Toggle("Show ambient anchors / flights",showAmbient);
            if(GUILayout.Button("Validate current map placement"))ValidateMap();
            foreach(var message in validation)EditorGUILayout.HelpBox(message,MessageType.Warning);
            if(GUILayout.Button("Save map asset"))AssetDatabase.SaveAssetIfDirty(target);
            if(GUI.changed)SceneView.RepaintAll();
        }
        int selected;
        int sceneryIndex=-1,habitatIndex=-1,terrainIndex=-1;
        bool showAmbient;
        readonly List<string> validation=new();
        void ValidateMap()
        {
            validation.Clear();
            var controller=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
            if(!controller){validation.Add("Open the Genesis board scene first.");return;}
            var data=new SerializedObject(controller).FindProperty("spaces");
            var spaces=new Transform[data.arraySize];
            for(int i=0;i<spaces.Length;i++)spaces[i]=(Transform)data.GetArrayElementAtIndex(i).objectReferenceValue;
            var temporary=new GameObject("Map validation") {hideFlags=HideFlags.HideAndDontSave};
            temporary.transform.SetPositionAndRotation(controller.transform.position,controller.transform.rotation);
            temporary.transform.localScale=controller.transform.lossyScale;
            try
            {
                var roads=temporary.AddComponent<AdventureRoads>();roads.Initialize(spaces);
                if(roads.Definition!=target){validation.Add("Select the active Genesis map definition.");return;}
                validation.AddRange(AdventurePlacement.Validate(roads,spaces));
                if(validation.Count==0)Debug.Log("Adventure map placement valid.",target);
            }
            catch(Exception ex){validation.Add(ex.Message);}
            finally{DestroyImmediate(temporary);}
        }
        void OnEnable()=>SceneView.duringSceneGui+=DrawRoads;
        void OnDisable()=>SceneView.duringSceneGui-=DrawRoads;
        void DrawRoads(SceneView view)
        {
            var map=(AdventureMapDefinition)target;
            var controller=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
            if(!controller || map.chapter!=BoardChapter.Genesis)return;
            var so=new SerializedObject(controller);
            if(so.FindProperty("chapter").enumValueIndex!=(int)BoardChapter.Genesis)return;
            var spaces=so.FindProperty("spaces");
            DrawEnvironment(map,controller.transform);
            for(int i=0;i<map.roads.Length;i++)
            {
                var road=map.roads[i];
                var a=(Transform)spaces.GetArrayElementAtIndex((int)road.from).objectReferenceValue;
                var d=(Transform)spaces.GetArrayElementAtIndex((int)road.to).objectReferenceValue;
                Vector3 b=controller.transform.TransformPoint(road.controlA),c=controller.transform.TransformPoint(road.controlB);
                Handles.DrawBezier(a.position,d.position,b,c,i==selected?Color.yellow:new Color(.6f,.8f,.7f,.5f),null,i==selected?4:2);
                if(i!=selected)continue;
                Handles.Label(a.position,$"{i}: {road.from} → {road.to} (1 move)");
                EditorGUI.BeginChangeCheck();
                var newB=Handles.PositionHandle(b,Quaternion.identity);
                var newC=Handles.PositionHandle(c,Quaternion.identity);
                if(EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(map,"Shape adventure road");
                    road.controlA=controller.transform.InverseTransformPoint(newB);road.controlB=controller.transform.InverseTransformPoint(newC);
                    EditorUtility.SetDirty(map);
                }
            }
        }
        void DrawEnvironment(AdventureMapDefinition map,Transform root)
        {
            if(sceneryIndex>=0&&sceneryIndex<map.scenery.Length)
            {
                var prop=map.scenery[sceneryIndex];var point=root.TransformPoint(prop.position);
                Handles.color=Color.cyan;Handles.DrawWireDisc(point,Vector3.forward,prop.footprintRadius);
                Handles.color=new Color(1,.6f,.2f);Handles.DrawWireDisc(point,Vector3.forward,prop.footprintRadius+AdventurePlacement.ActorClearance);
                Handles.Label(point,prop.id+" (footprint + clearance)");
                EditorGUI.BeginChangeCheck();var changed=Handles.PositionHandle(point,Quaternion.identity);
                if(EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(map,"Move adventure scenery and linked anchors");
                    Vector2 next=root.InverseTransformPoint(changed),delta=next-prop.position;
                    prop.position=next;
                    foreach(var anchor in map.ambientAnchors)if(anchor.sceneryId==prop.id)anchor.position+=delta;
                    EditorUtility.SetDirty(map);
                }
            }
            if(habitatIndex>=0&&habitatIndex<map.habitats.Length)
                DrawBoundary(map,root,map.habitats[habitatIndex].boundary,map.habitats[habitatIndex].id,Color.green);
            if(terrainIndex>=0&&terrainIndex<map.terrainRegions.Length)
                DrawBoundary(map,root,map.terrainRegions[terrainIndex].boundary,map.terrainRegions[terrainIndex].id,Color.magenta);
            if(!showAmbient)return;
            Handles.color=Color.cyan;
            foreach(var anchor in map.ambientAnchors)
            {
                var p=root.TransformPoint(anchor.position);Handles.DrawWireDisc(p,Vector3.forward,.15f);
                Handles.Label(p,anchor.id+" ["+anchor.kind+"]");
            }
            foreach(var curve in map.flightCurves)
                Handles.DrawBezier(root.TransformPoint(curve.start),root.TransformPoint(curve.end),root.TransformPoint(curve.controlA),root.TransformPoint(curve.controlB),Color.cyan,null,2);
        }
        void DrawBoundary(AdventureMapDefinition map,Transform root,Vector2[] points,string label,Color color)
        {
            Handles.color=color;
            for(int i=0;i<points.Length;i++)
            {
                var p=root.TransformPoint(points[i]);Handles.DrawLine(p,root.TransformPoint(points[(i+1)%points.Length]));
                Handles.Label(p,label+" / "+i);
                EditorGUI.BeginChangeCheck();var changed=Handles.PositionHandle(p,Quaternion.identity);
                if(EditorGUI.EndChangeCheck()){Undo.RecordObject(map,"Shape habitat or terrain region");points[i]=root.InverseTransformPoint(changed);EditorUtility.SetDirty(map);}
            }
        }
    }
}
