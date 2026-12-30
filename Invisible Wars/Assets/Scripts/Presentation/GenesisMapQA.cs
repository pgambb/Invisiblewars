#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace InvisibleWars
{
    public static class GenesisMapQA
    {
        const BindingFlags F=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
        public static void Run()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/GeneratedBoardPrototype.unity");
            var controller=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
            var spaces=(Transform[])typeof(BoardPrototypeController).GetField("spaces",F).GetValue(controller);
            var network=controller.gameObject.AddComponent<AdventureRoads>();network.Initialize(spaces);
            var environment=controller.gameObject.AddComponent<AdventureEnvironment>();environment.Initialize(network);
            Assert(AdventurePlacement.Validate(network,spaces).Count==0,"Scenery clearance");
            var map=network.Definition;
            Assert(map.habitats.Length>=4 && map.ambientAnchors.Length>2 && map.flightCurves.Length>0,"Habitat authoring");
            foreach(var prop in map.scenery)
            {
                var ground=new AdventureHabitatRegion { boundary=new[]{new Vector2(-27,-15),new Vector2(27,-15),new Vector2(27,15),new Vector2(-27,15)} };
                Assert(!environment.CanOccupy(ground,prop.position),"Animal cannot occupy scenery footprint");
            }
            foreach(var habitat in map.habitats)
            {
                Assert(!environment.CanOccupy(habitat,new Vector2(100,100)),"Habitat boundary");
                foreach(var id in habitat.anchorIds)
                    Assert(Array.Exists(map.ambientAnchors,a=>a.id==id),"Habitat anchor reference");
            }
            var randomState=UnityEngine.Random.state;
            var ambientA=environment.CreateAmbientRandom(map.habitats[0],123);
            var ambientB=environment.CreateAmbientRandom(map.habitats[0],123);
            for(int i=0;i<50;i++)Assert(ambientA.Next()==ambientB.Next(),"Independent ambient seed");
            Assert(JsonUtility.ToJson(randomState)==JsonUtility.ToJson(UnityEngine.Random.state),"Ambient RNG isolation");
            Assert(AdventureDepthSort.Order(2)<AdventureDepthSort.Order(-2),"Ground depth ordering");
            Assert(AdventureDepthSort.Order(0,AdventureDepthSort.DepthBand.Air)<AdventureDepthSort.FogOrder,"Air remains beneath concealment");
            Assert(!environment.CanActivate(new Bounds(Vector3.zero,Vector3.one),Camera.main),"Missing concealment fails closed");
            int checkedRoads=0;
            for(int i=0;i<spaces.Length;i++)foreach(var next in BoardRun.Roads(BoardChapter.Genesis)[i])
            {
                var from=(BoardSpace)i;
                Assert(Vector3.Distance(network.At(from,next,0),spaces[i].position)<.0001f,"Start anchor");
                Assert(Vector3.Distance(network.At(from,next,1),spaces[(int)next].position)<.0001f,"End anchor");
                float min=float.MaxValue,max=0;
                for(int j=1;j<=20;j++)
                {
                    float t=j/20f;
                    Assert(Vector3.Distance(network.At(from,next,t),network.At(next,from,1-t))<.0001f,"Reverse path");
                    float step=Vector3.Distance(network.At(from,next,t),network.At(from,next,t-.05f));
                    min=Mathf.Min(min,step);max=Mathf.Max(max,step);
                }
                Assert(max/min<1.05f,"Steady traversal speed");checkedRoads++;
            }
            // Geometry must not consume Unity's random stream, nor alter seeded encounters.
            UnityEngine.Random.InitState(4567);var before=UnityEngine.Random.state;
            for(int i=0;i<1000;i++)network.At(BoardSpace.Start,BoardSpace.Warrior,i/999f);
            var after=UnityEngine.Random.state;Assert(JsonUtility.ToJson(before)==JsonUtility.ToJson(after),"Visual RNG independence");
            var paths=controller.gameObject.AddComponent<BoardPathTiles>();paths.Initialize(spaces,BoardChapter.Genesis);
            var fog=new GameObject("Genesis visibility QA").AddComponent<EdenRoadFog>();fog.transform.SetParent(controller.transform,false);fog.Initialize(spaces,BoardChapter.Genesis);
            var run=new BoardRun(33,BoardChapter.Genesis);
            paths.RevealEdenPaths(run.EdenSeen);fog.Show(true,run);
            var texture=(Texture2D)typeof(EdenRoadFog).GetField("texture",F).GetValue(fog);
            Assert(fog.TerrainVisible&&texture.GetPixel(0,0).r<.01f&&texture.GetPixel(0,0).g<.01f,"Unknown terrain uses grading, not opaque clouds");
            Assert(run.EdenSeen.SetEquals(new[]{BoardSpace.Start,BoardSpace.Warrior,BoardSpace.Fork,BoardSpace.WorkLane}),"Original daytime discovery distance");
            Assert(run.TryRoll(2),"Roll");Assert(run.TryChooseRoute(BoardSpace.Warrior),"Choose road");
            Assert(run.TryStep(out var destination,false,true)&&destination==BoardSpace.Warrior&&run.RemainingSteps==1,"One edge one move");
            Assert(run.TryChooseRoute(BoardSpace.Fork),"Choose second road");
            Assert(run.TryStep(out destination,false,true)&&destination==BoardSpace.Fork&&run.RemainingSteps==0,"Two edges two moves");
            string folder=Path.GetFullPath("../work/balance-v2/visual-review");Directory.CreateDirectory(folder);
            var camera=Camera.main;
            camera.orthographicSize=16;camera.transform.position=new Vector3(0,0,-10);
            Capture(camera,Path.Combine(folder,"GenesisCurvedRoads-hidden.png"));
            run.EdenSeen.Clear();for(int i=0;i<spaces.Length;i++)run.EdenSeen.Add((BoardSpace)i);
            paths.RevealEdenPaths(run.EdenSeen);fog.Show(true,run);
            Capture(camera,Path.Combine(folder,"GenesisCurvedRoads-overview.png"));
            Debug.Log($"GenesisMapQA PASS: {checkedRoads} directed traversals, reverse paths, speed, RNG, discovery, movement cost, concealed terrain. Rendered before/after discovery.");
            Debug.Log("GenesisHabitatQA PASS: placement, habitat boundaries, scenery exclusion, anchor references, isolated randomness, depth and concealment guard.");
        }
        public static IEnumerator CheckMapInput(BoardPrototypeController c)
        {
            object Get(object obj,string name) => obj.GetType().GetField(name,F).GetValue(obj);
            void Call(object obj,string name,params object[] args) => obj.GetType().GetMethod(name,F).Invoke(obj,args);
            Call(c,"FinishStory");
            c.enabled=false;
            if (Get(c,"occupationBackdrop") is GameObject backdrop) backdrop.SetActive(false);
            var board = (GameObject)Get(c,"boardPanel");
            board.SetActive(true);
            Call(c,"RestoreBoardRenderers");
            var run = (BoardRun)Get(c,"run");
            bool wilderness = run.Chapter == BoardChapter.Wilderness;
            var camera = (Camera)Get(c,"boardCamera");
            var pouch = (GameObject)Get(c,"pouchPanel");
            typeof(BoardPrototypeController).GetField("edenPreparedRoll",F).SetValue(c,run.RollNumber);
            typeof(BoardPrototypeController).GetField("edenZoom",F).SetValue(c,0);
            Call(c,"UpdateControls");

            void FrameMap() => Call(c,wilderness ? "UpdateWildView" : "UpdateEdenMap");
            FrameMap();
            var start = camera.transform.position;
            var center = camera.pixelRect.center;
            var inputSettings = InputSystem.settings;
            var editorInputBehavior = inputSettings.editorInputBehaviorInPlayMode;
            var backgroundBehavior = inputSettings.backgroundBehavior;
            inputSettings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            inputSettings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            EventSystem.current.SetSelectedGameObject(null);
            var keys = InputSystem.AddDevice<Keyboard>();
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                foreach (var device in new InputDevice[] { keys, mouse })
                    if (!device.enabled) InputSystem.EnableDevice(device);
                void PressItems(params Key[] held)
                {
                    InputSystem.QueueStateEvent(keys,new KeyboardState(held));
                    InputSystem.Update();
                    Assert(keys.iKey.isPressed==held.Contains(Key.I),"The test keyboard state was not delivered.");
                    Call(c,"UpdateItemsShortcut");
                }

                PressItems(Key.I);
                Assert(pouch.activeInHierarchy && !board.activeInHierarchy && (int)Get(c,"characterTab")==1,
                    "I did not open the Items tab.");
                InputSystem.Update();
                Call(c,"UpdateItemsShortcut");
                Assert(pouch.activeInHierarchy,"Holding I closed the pouch.");
                PressItems();
                PressItems(Key.I);
                Assert(!pouch.activeInHierarchy && board.activeInHierarchy,"I did not return to the board.");
                PressItems();
                Call(c,"OpenExitMenu");
                PressItems(Key.I);
                Assert(!pouch.activeInHierarchy,"I opened Items behind the pause menu.");
                PressItems();
                Call(c,"CloseExitMenu");

                var selection = (System.Collections.Generic.List<BoardSpace>)Get(c,"edenPlan");
                if (!wilderness)
                {
                    Assert(run.TryRoll(3),"Could not enter route planning.");
                    Call(c,"UpdateControls");
                    FrameMap();
                }
                var seen = new System.Collections.Generic.HashSet<BoardSpace>(run.EdenSeen);
                var heroSpace = run.Position;
                var roll = run.RollNumber;
                var steps = run.RemainingSteps;
                var events = EventSystem.current;
                Canvas.ForceUpdateCanvases();
                void Point(Vector2 point, ushort buttons = 0)
                {
                    InputSystem.QueueStateEvent(mouse,new MouseState { position=point, buttons=buttons });
                    InputSystem.Update();
                    events.currentInputModule.Process();
                    Call(c,"UpdateMapPointer");
                    Call(c,"UpdateRoutePresentation");
                    FrameMap();
                }

                var next = wilderness ? BoardSpace.Start : BoardRun.Roads(run.Chapter)[(int)heroSpace][0];
                var nodes = (Transform[])Get(c,"spaces");
                var press = wilderness ? center : (Vector2)camera.WorldToScreenPoint(nodes[(int)next].position);
                Point(press);
                Assert(!events.IsPointerOverGameObject(mouse.deviceId),"Route fixture is under the HUD.");
                Point(press,1);
                Assert(selection.Count==0,"Press committed a route before release.");
                float direction = start.x < 0 ? -1 : 1;
                var moved = press + Vector2.right * direction * 90;
                Point(moved,1);
                Point(moved);
                Assert(Vector3.Distance(start,camera.transform.position)>.2f && selection.Count==0,
                    "Dragging did not pan or changed the route.");
                var panned = camera.transform.position;
                Point(center);
                Assert(Vector3.Distance(panned,camera.transform.position)<.01f,"Panned view did not persist.");
                Point(center,2);
                Assert(Get(c,"mapCameraCenter")==null && Vector3.Distance(start,camera.transform.position)<.02f,
                    "Right-click did not restore normal framing.");
                Point(center);

                if (!wilderness)
                {
                    Point(press,1);
                    Point(press);
                    Assert(selection.Count==1 && selection[0]==next,"A short click did not select the expected road.");
                }
                Assert(run.Position==heroSpace && run.RollNumber==roll && run.RemainingSteps==steps && seen.SetEquals(run.EdenSeen),
                    "Viewing the map changed travel, dice allowance or discovery.");
                Debug.Log($"PASS {run.Chapter} map input: I opens and closes Items, pause blocks I, drag pans, right-click recenters, travel and discovery preserved.");

                if (wilderness) yield break;

                var shortRoll = new BoardRun(33, BoardChapter.Genesis);
                Assert(shortRoll.TryRoll(1) && shortRoll.FindExploredRoute(BoardSpace.Fork)==null,
                    "Quick travel offered a route beyond the current roll.");
                Assert(run.FindExploredRoute(BoardSpace.Inn)==null, "Quick travel offered an undiscovered destination.");
                run.EdenSeen.Remove(next);
                Assert(run.FindExploredRoute(BoardSpace.Fork)==null, "Quick travel planned through an undiscovered space.");
                run.EdenSeen.Add(next);
                Assert(run.FindExploredRoute(BoardSpace.Fork).SequenceEqual(new[] { next, BoardSpace.Fork }),
                    "Quick travel did not find the two-step route.");

                Call(c,"UndoEdenHex");
                foreach (var encounter in run.Encounters.All) encounter.Defeat();
                Assert(!run.ChestSpaces.Contains(next) && !run.ChestSpaces.Contains(BoardSpace.Fork),
                    "The quick-travel fixture starts on a chest route.");
                var destination = nodes[(int)BoardSpace.Fork].position;
                typeof(BoardPrototypeController).GetField("mapCameraCenter",F).SetValue(c,(Vector3?)destination);
                FrameMap();
                var farther = (Vector2)camera.WorldToScreenPoint(destination);
                Point(farther,1);
                Point(farther);
                Assert(selection.Count==0 && !(bool)Get(c,"moving"), "A single distant click started travel.");
                Point(farther,1);
                Point(farther);
                Assert((bool)Get(c,"moving") && run.Position==next && run.RemainingSteps==steps-1,
                    "The double-click did not begin the route from its first step.");
                double deadline = Time.realtimeSinceStartupAsDouble + 12;
                while ((bool)Get(c,"moving") && Time.realtimeSinceStartupAsDouble < deadline) yield return null;
                Assert(!(bool)Get(c,"moving") && run.Position==BoardSpace.Fork && run.RemainingSteps==steps-2,
                    "Quick travel did not walk to the destination and preserve the spare move.");
                Debug.Log("PASS Genesis double-click travel: single click waits, two clicks walk both roads, unseen spaces and over-budget routes are rejected, spare move preserved.");
            }
            finally
            {
                InputSystem.RemoveDevice(mouse);
                InputSystem.RemoveDevice(keys);
                inputSettings.backgroundBehavior = backgroundBehavior;
                inputSettings.editorInputBehaviorInPlayMode = editorInputBehavior;
            }
        }

        public static IEnumerator CheckPatrolRecovery(BoardPrototypeController controller)
        {
            const BoardSpace heroSpace = BoardSpace.Fork;
            var moses = new BoardRun(33, BoardChapter.Moses);
            var chariot = SetPatrolContacts(moses, heroSpace, BoardSpace.UpperRoute)[0];
            moses.MovePatrols(false, true, holdRoamingPatrols: true);
            Assert(chariot.Space == BoardSpace.UpperRoute && moses.Encounters.ChariotMoves.Count == 0,
                "A chariot moved during the recovery phase.");
            moses.MovePatrols(false, true);
            Assert(moses.Encounters.At(heroSpace) == chariot, "The next normal phase should allow chariot contact.");

            var type = typeof(BoardPrototypeController);
            controller.enabled = false;
            ((GameObject)type.GetField("occupationBackdrop", F).GetValue(controller)).SetActive(false);
            type.GetMethod("RestoreBoardRenderers", F).Invoke(controller, null);
            var run = (BoardRun)type.GetField("run", F).GetValue(controller);
            Assert(run.Chapter == BoardChapter.Genesis && run.CanRoll, "Expected the Genesis board at its opening roll.");
            var otherRoad = BoardRun.Roads(BoardChapter.Genesis)[(int)heroSpace].First(space => space != BoardSpace.Warrior);
            var patrols = SetPatrolContacts(run, heroSpace, BoardSpace.Warrior, otherRoad);
            type.GetField("edenPreparedRoll", F).SetValue(controller, -1);
            var gearField = type.GetField("gear", F);
            var gear = (HeroGear)gearField.GetValue(controller);
            gearField.SetValue(controller, gear.WithWear(gear.Worn(false).MaxHP));
            var items = (TreasureInventory)type.GetField("treasures", F).GetValue(controller);
            Assert(items.TryAdd(Treasure.RepairKit), "Could not grant the repair kit in the isolated fixture.");

            type.GetMethod("ResumeAfterOrdinaryVictory", F).Invoke(controller, new object[] { "Test victory." });
            type.GetMethod("UpdateEdenMap", F).Invoke(controller, null);
            var moving = type.GetField("moving", F);
            while ((bool)moving.GetValue(controller)) yield return null;
            var roll = (UnityEngine.UI.Button)type.GetField("rollButton", F).GetValue(controller);
            Assert(roll.IsInteractable() && patrols[0].Space == BoardSpace.Warrior && patrols[1].Space == otherRoad &&
                run.Encounters.At(heroSpace) == null, "Both patrols should hold while the player gets the board controls back.");
            type.GetMethod("ShowPouch", F).Invoke(controller, null);
            type.GetMethod("PressPouchUse", F).Invoke(controller, new object[] { Treasure.RepairKit });
            Assert(((HeroGear)gearField.GetValue(controller)).Worn(false).HP > 0,
                "The player should be able to repair broken armor before rolling.");
            type.GetMethod("ClosePouch", F).Invoke(controller, null);
            Assert(run.TryRoll(1), "The next roll should advance the roll number.");
            run.FinishMovement();
            var victoryWindow = type.GetProperty("EdenRecoveryPending", F);
            Assert(!(bool)victoryWindow.GetValue(controller), "Protection carried over to a later roll.");
            run.MovePatrols(false, true);
            var attacker = run.Encounters.At(heroSpace);
            Assert(patrols.Contains(attacker), "The next normal phase should allow foot patrol contact.");
            attacker.Defeat();
            var survivor = patrols.Single(patrol => patrol != attacker);
            var survivorSpace = survivor.Space;
            type.GetMethod("ResumeAfterOrdinaryVictory", F).Invoke(controller, new object[] { "Test patrol victory." });
            type.GetMethod("UpdateEdenMap", F).Invoke(controller, null);
            while ((bool)moving.GetValue(controller)) yield return null;
            Assert(roll.IsInteractable() && (int)type.GetField("edenPreparedRoll", F).GetValue(controller) == run.RollNumber &&
                survivor.Space == survivorSpace && run.Encounters.At(heroSpace) == null,
                "The second patrol should hold after the player defeats the first.");
            Debug.Log("PatrolRecovery PASS: two nearby patrols, repair from the pouch, refreshed protection after a patrol victory, and normal foot and chariot contact after the protected phase.");
        }

        private static BoardEncounter[] SetPatrolContacts(BoardRun run, BoardSpace hero, params BoardSpace[] origins)
        {
            typeof(BoardRun).GetProperty(nameof(BoardRun.Position), F).SetValue(run, hero);
            var patrols = run.Encounters.All.Where(enemy => enemy.IsPatrol).Take(origins.Length).ToArray();
            Assert(patrols.Length == origins.Length, "The fixture needs more active patrols.");
            foreach (var enemy in run.Encounters.All)
                if (!patrols.Contains(enemy)) enemy.Defeat();
            for (int i = 0; i < patrols.Length; i++) patrols[i].MoveTo(origins[i]);
            return patrols;
        }

        static void Assert(bool condition,string message){if(!condition)throw new Exception(message);}
        static void Capture(Camera camera,string path)
        {
            var texture=new RenderTexture(1600,900,24);var old=camera.targetTexture;var active=RenderTexture.active;
            camera.targetTexture=texture;camera.Render();RenderTexture.active=texture;
            var image=new Texture2D(1600,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1600,900),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());
            camera.targetTexture=old;RenderTexture.active=active;UnityEngine.Object.DestroyImmediate(image);texture.Release();UnityEngine.Object.DestroyImmediate(texture);
        }
    }
}
#endif
