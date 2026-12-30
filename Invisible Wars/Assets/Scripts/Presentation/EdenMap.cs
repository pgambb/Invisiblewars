using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private SpriteRenderer[] edenTiles;
        private SpriteRenderer edenPainting;
        private Vector3 edenCameraHome;
        private Bounds edenMapBounds;
        private bool followingEden;
        private Vector3? mapCameraCenter;
        private Mouse mapGestureMouse;
        private Vector2 mapPressPoint, mapLastPoint;
        private bool mapDragging, mapClickReleased;
        private int edenZoom = EdenZoomLevels.Length - 1;
        private bool edenChestOffer;
        private bool declinedEdenChest;
        private EdenRoadFog edenFog;

        private const int EdenInnPrice = 4;
        private bool edenPaidStay, edenTimeOnlyStay;

        private string InnWaitMessage => $"This inn can welcome you again in {run.InnWaitMinutes / 60}h {run.InnWaitMinutes % 60:00}m.";
        private BoardSpace[] edenPausedRoute;

        private void PassEdenStop(string result)
        {
            var rest = edenPausedRoute;
            edenPausedRoute = null;
            if (rest == null || run.RemainingSteps == 0) { ResumeBoard(result); return; }
            boardPanel.SetActive(true);
            StartCoroutine(Walk(result + " ", rest));
        }


        private void OfferSanctuaryRest()
        {
            if (run.InnWaitMinutes > 0)
            {
                PassEdenStop(InnWaitMessage);
                return;
            }
            bool wounded = CanBenefitFromRest;
            bool offerQuiz = wounded && HasInnQuestions();
            if (wounded && !offerQuiz && treasures.Count(Treasure.FishCoin) == 0)
            {
                PassEdenStop("No unused inn questions remain. You keep your silver.");
                return;
            }
            string offer = offerQuiz ? "Each of four correct answers restores 25% of maximum HP and Faith."
                : wounded ? "No full quiz remains. Use a Fish Coin inside to recover, or leave without paying."
                : "HP and Faith are full. This stay advances time without questions.";
            boardPanel.SetActive(false);
            OpenBoardConfirmation($"{offer} Stay camouflaged for 8 hours for {EdenInnPrice} silver and end your turn? This inn allows one stay per 24 hours. You have {campaignLoot.Silver} silver.",
                () =>
                {
                    if (campaignLoot.Silver < EdenInnPrice)
                    {
                        PassEdenStop("A stay costs 4 silver.");
                        return;
                    }
                    edenPausedRoute = null;
                    void Stay()
                    {
                        edenPaidStay = true;
                        edenTimeOnlyStay = !wounded;
                        run.FinishMovement();
                        LogGenesis("inn-start", $"quiz={offerQuiz} timeOnly={edenTimeOnlyStay} silver={campaignLoot.Silver}");
                        OpenRestStop(offerQuiz);
                    }
                    if (!DeferForVolley(Stay)) Stay();
                }, () => PassEdenStop("Passed the inn."), offerQuiz ? "Start quiz" : wounded ? "Fish Coin options" : "Time only · 4 silver", "Pass");
        }
        private bool HasInnQuestions() => HasRestQuestions(itemQuestionDeck);

        private void PromptEdenChest()
        {
            edenChestOffer = true;
            boardPanel.SetActive(true);
            LogGenesis("chest-choice", run.Position.ToString());
            message.text = $"A treasure chest lies beside the road. Moves left: {run.RemainingSteps}.";
            UpdateControls();
            EventSystem.current?.SetSelectedGameObject(upperButton.gameObject);
        }

        private void ResolveEdenChestChoice(bool search)
        {
            if (!edenChestOffer || MenuIsOpen || AdvancementOpen || !boardPanel.activeInHierarchy) return;
            edenChestOffer = false;
            if (!search)
            {
                declinedEdenChest = true;
                PassEdenStop("Passed the chest.");
                return;
            }
            edenPausedRoute = null;
            if (!DeferForVolley(SearchEdenChest)) SearchEdenChest();
        }

        private void SearchEdenChest()
        {
            if (TryLandOnTrap(endingTurn: true)) return;
            if (!run.TryOpenEdenChest()) { ResumeBoard("The chest is empty."); return; }
            run.FinishMovement();
            mosesArmed = hornMoving = jawboneArmed = false;
            prototypeArt.OpenExplorationChest(run.Position);
            if (run.TrappedChest == run.Position)
            {
                chestTrapReward = true;
                prototypeAudio.PlayTrapClank();
                ResolveLandedTrap();
                return;
            }
            AwardExplorationChest("Opened the chest.");
        }

        private bool chestTrapReward;
        private void AwardExplorationChest(string result)
        {
            var item = CampaignLoot.Draw(LootSource.Cache, Random.Range(0, 100), Random.Range(0, 100));
            int silverBefore = campaignLoot.Silver;
            int stash = campaignLoot.RollChestSilver(Random.Range(0, 100));
            if (stash > 0)
            {
                LogSilverChange("chest", silverBefore, $"position={run.Position}");
                result += $" Found a stash of {stash} silver.";
            }
            ShowVictoryRewards(item, result, CacheUpgradeChance, ResumeBoard);
        }
        private static readonly float[] EdenZoomLevels = { 1f, 1.5f, 2f, 3f };
        private readonly Dictionary<BoardSpace,List<Renderer>> edenLandmarks = new();
        private void ZoomEden(int change)
        {
            if (!MenuIsOpen && !AdvancementOpen && !pouchPanel.activeSelf)
                edenZoom = Mathf.Clamp(edenZoom+change,0,EdenZoomLevels.Length-1);
        }


        private readonly List<BoardSpace> edenPlan = new();
        private Button edenProceed, edenUndo, edenEnd;
        private const double TravelDoubleClickSeconds = .45;
        private BoardSpace? lastTravelClick;
        private double lastTravelClickAt;
        private BoardSpace PlanTip => edenPlan.Count == 0 ? run.Position : edenPlan[edenPlan.Count - 1];
        private bool PlanningTravel => run != null && run.NeedsRoute && !moving && !edenChestOffer
            && boardPanel.activeInHierarchy && !MenuIsOpen && !AdvancementOpen && !pouchPanel.activeSelf
            && !storyRunning && !onBattleStage && trivia == null;

        private void CancelMapGesture()
        {
            mapGestureMouse = null;
            mapDragging = mapClickReleased = false;
            lastTravelClick = null;
        }

        private void UpdateMapPointer()
        {
            mapClickReleased = false;
            bool autoFollow = (moving && !wildChoosing) || holdingRoll || storyRunning ||
                onBattleStage || frameExodus || seaSequence;
            if (autoFollow) mapCameraCenter = null;
            var mouse = Mouse.current;
            if (autoFollow || mouse == null || boardCamera == null || !boardPanel.activeInHierarchy ||
                MenuIsOpen || AdvancementOpen || Arranging || GuideIsOpen || trivia != null ||
                pouchPanel.activeSelf || boardEffectPrompt.activeSelf || fieldActionPanel && fieldActionPanel.activeSelf ||
                slingTargets && slingTargets.gameObject.activeSelf)
            {
                CancelMapGesture();
                return;
            }

            Vector2 point = mouse.position.ReadValue();
            var events = EventSystem.current;
            bool overUI = events?.IsPointerOverGameObject(mouse.deviceId) == true;
            bool onMap = boardCamera.pixelRect.Contains(point) && !overUI;
            if (mouse.rightButton.wasPressedThisFrame && onMap)
            {
                mapCameraCenter = null;
                CancelMapGesture();
                if (race != null) FollowWilderness(true);
                return;
            }
            if (mouse.leftButton.wasPressedThisFrame)
            {
                if (!onMap)
                {
                    CancelMapGesture();
                    return;
                }
                mapDragging = false;
                mapGestureMouse = mouse;
                mapPressPoint = mapLastPoint = point;
            }
            if (mapGestureMouse != mouse) return;

            float threshold = events?.pixelDragThreshold ?? 5;
            mapDragging |= (point - mapPressPoint).sqrMagnitude > threshold * threshold;
            if (mapDragging)
            {
                lastTravelClick = null;
                Vector3 shift = boardCamera.ScreenToWorldPoint(mapLastPoint) - boardCamera.ScreenToWorldPoint(point);
                mapCameraCenter = boardCamera.transform.position + shift;
                mapLastPoint = point;
            }
            if (mouse.leftButton.isPressed) return;

            if (mouse.leftButton.wasReleasedThisFrame && !mapDragging && onMap)
            {
                mapGestureMouse = null;
                mapClickReleased = true;
            }
            else CancelMapGesture();
        }

        private void UpdateEdenPlanner(bool choosing)
        {
            if (!choosing) lastTravelClick = null;
            else if (mapClickReleased)
            {
                Vector2 world = boardCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                var target = HitDiscoveredSpace(world);
                double now = Time.unscaledTimeAsDouble;
                bool doubleClick = target.HasValue && target == lastTravelClick && now - lastTravelClickAt <= TravelDoubleClickSeconds;
                lastTravelClick = doubleClick ? null : target;
                lastTravelClickAt = now;
                if (target is BoardSpace clicked)
                {
                    if (doubleClick)
                    {
                        if (TravelToClickedSpace(clicked)) return;
                    }
                    else AppendEdenHex(clicked);
                }
            }
            else if (Pointer.current is { } pointer && pointer is not Mouse && pointer.press.wasPressedThisFrame &&
                EventSystem.current?.IsPointerOverGameObject(pointer.deviceId) != true)
            {
                lastTravelClick = null;
                Vector2 world = boardCamera.ScreenToWorldPoint(pointer.position.ReadValue());
                foreach (var neighbor in BoardRun.Roads(chapter)[(int)PlanTip])
                    if (run.EdenSeen.Contains(neighbor) && boardPath.Contains(neighbor, world))
                    {
                        AppendEdenHex(neighbor);
                        break;
                    }
            }
            boardPath.ShowEdenPlan(choosing, run.Position, edenPlan, edenPlan.Count < run.RemainingSteps, run.EdenSeen);
        }

        private BoardSpace? HitDiscoveredSpace(Vector2 world)
        {
            BoardSpace? hit = null;
            float nearest = float.PositiveInfinity;
            foreach (var space in run.EdenSeen)
            {
                if (!boardPath.Contains(space, world)) continue;
                float distance = (world - (Vector2)spaces[(int)space].position).sqrMagnitude;
                if (distance >= nearest) continue;
                hit = space;
                nearest = distance;
            }
            return hit;
        }

        private bool TravelToClickedSpace(BoardSpace destination)
        {
            if (!PlanningTravel || !run.Explores || destination == run.Position) return false;
            if (edenPlan.Count == 0 || PlanTip != destination)
            {
                var route = run.FindExploredRoute(destination);
                if (route == null)
                {
                    message.text = "That space cannot be reached with the moves left.";
                    return false;
                }
                edenPlan.Clear();
                edenPlan.AddRange(route);
            }
            CommitEdenRoute(false);
            return true;
        }

        private void AppendEdenHex(BoardSpace space)
        {
            if (!PlanningTravel || !run.EdenSeen.Contains(space) || edenPlan.Count >= run.RemainingSteps || PlanTip == BoardSpace.Boss ||
                System.Array.IndexOf(BoardRun.Roads(chapter)[(int)PlanTip], space) < 0) return;
            edenPlan.Add(space);
            RefreshEdenPlanText();
        }

        private void RefreshEdenPlanText()
        {
            message.text = $"Route: {edenPlan.Count} of {run.RemainingSteps} moves. " +
                (edenPlan.Count == 0 ? "Click a connected space or double-click to travel." : "Proceed to walk, or End Turn to walk and finish.");
            RefreshEdenPlanButtons();
        }

        private UnityEngine.UI.Button scoutButton;

        private void RefreshEdenPlanButtons()
        {
            if (edenProceed == null) return;
            bool show = PlanningTravel;
            scoutButton.gameObject.SetActive(occupation == HeroOccupation.BibleScholar && !moving && run.Explores && EdenPatrolReady && run.Encounters.All.Any(ScoutEligible));
            if (moving || run.RemainingSteps == 0) edenPlan.Clear();
            edenProceed.gameObject.SetActive(show);
            edenUndo.gameObject.SetActive(show);
            edenEnd.gameObject.SetActive(show);
            edenProceed.interactable = edenUndo.interactable = edenPlan.Count > 0;
            if (!show) boardPath?.ShowEdenPlan(false, run.Position, edenPlan, false);
        }

        private void ProceedEdenRoute() => CommitEdenRoute(false);

        private void CommitEdenRoute(bool endTurn)
        {
            if (!PlanningTravel || edenPlan.Count == 0) return;
            lastTravelClick = null;
            var committed = edenPlan.ToArray();
            if (endTurn) run.EndTurnAfterRoute(committed.Length);
            edenPlan.Clear();
            StartCoroutine(Walk("", committed));
        }

        private void UndoEdenHex()
        {
            if (!PlanningTravel || edenPlan.Count == 0) return;
            lastTravelClick = null;
            edenPlan.RemoveAt(edenPlan.Count - 1);
            RefreshEdenPlanText();
        }

        private void EndEdenTurn()
        {
            if (!PlanningTravel) return;
            if (edenPlan.Count > 0)
            {
                CommitEdenRoute(true);
                return;
            }
            run.FinishMovement();
            mosesArmed = hornMoving = jawboneArmed = false;
            if (!DeferForVolley(ResolveEdenStop)) ResolveEdenStop();
        }

        private void ResolveEdenStop()
        {
            FinishMosesMove();
            var enemy = run.Encounters.At(run.Position);
            if (enemy != null) StartBattle(enemy);
            else if (run.TryResolveDeception(endedTurn: true)) StartCoroutine(ResolveDeception());
            else if (!TryLandOnTrap(endingTurn: true)) ResumeBoard("Turn ended. Roll to continue.");
        }

        private void InitializeEdenMap()
        {
            edenPainting = transform.Find("Illustrated Board Terrain").GetComponent<SpriteRenderer>();
            edenCameraHome = boardCamera.transform.position;
            prototypeArt.AnchorDice(boardCamera.transform);
            adventureScenery?.ApplyTerrain(edenPainting);
            var art = edenPainting.sprite;
            var rect = art.rect;
            float ppu = art.pixelsPerUnit;
            edenTiles = new SpriteRenderer[9];
            for (int row = 0; row < 3; row++)
                for (int col = 0; col < 3; col++)
                {
                    int x = Mathf.RoundToInt(rect.width * col / 3f);
                    int y = Mathf.RoundToInt(rect.height * row / 3f);
                    int w = Mathf.RoundToInt(rect.width * (col+1) / 3f) - x;
                    int h = Mathf.RoundToInt(rect.height * (row+1) / 3f) - y;
                    var tile = new GameObject($"Eden {col+1}, {row+1}").AddComponent<SpriteRenderer>();
                    tile.transform.SetParent(edenPainting.transform,false);
                    tile.transform.localPosition = new Vector3((x+w*.5f-art.pivot.x)/ppu,(y+h*.5f-art.pivot.y)/ppu,0);
                    if (chapter != BoardChapter.Genesis && adventureScenery?.HasTerrain!=true)
                    {
                        var texture = Resources.Load<Texture2D>($"{chapter}Regions/Region{row*3+col}");
                        tile.sprite = Sprite.Create(texture, new Rect(0,0,texture.width,texture.height), Vector2.one*.5f, texture.width*ppu/w, 0, SpriteMeshType.FullRect);
                        tile.transform.localScale = new Vector3(1, h*(float)texture.width/(w*texture.height),1);
                    }
                    else
                    {
                        tile.sprite = Sprite.Create(art.texture,new Rect(rect.x+x,rect.y+y,w,h),
                            Vector2.one*.5f,ppu,0,SpriteMeshType.FullRect);
                        if (chapter == BoardChapter.Moses && col > 0)
                        {
                            // Move the shared tile seam east so the surf sits just beyond
                            // the shore stop. Keep the outer bounds and crossing axis fixed.
                            float shift = rect.width * .031f;
                            tile.transform.localPosition += Vector3.right * (shift * .5f / ppu);
                            tile.transform.localScale = new Vector3(1 + (col == 1 ? shift : -shift) / w, 1, 1);
                        }
                    }
                    tile.sortingOrder = edenPainting.sortingOrder;
                    tile.sharedMaterial = edenPainting.sharedMaterial;
                    edenTiles[row*3+col] = tile;
                }
            edenMapBounds = edenTiles[0].bounds;
            foreach (var tile in edenTiles) edenMapBounds.Encapsulate(tile.bounds);
            edenPainting.enabled = false;
            edenFog = new GameObject("Unexplored Eden roads").AddComponent<EdenRoadFog>();
            edenFog.transform.SetParent(transform, false);
            edenFog.Initialize(spaces, chapter);
            var dock = (RectTransform)boardPanel.transform;
            edenProceed = AddButton("Proceed", dock, .325f, .476f, ProceedEdenRoute, DockButtonBottom, DockButtonTop);
            edenEnd = AddButton("End turn", dock, .635f, .743f, EndEdenTurn, DockButtonBottom, DockButtonTop);
            edenUndo = AddButton("Undo step", dock, .34f, .49f, UndoEdenHex, 1.12f, 1.55f);
            scoutButton = AddButton("Discernment", dock, .19f, .32f, () => ShowSlingTargets(true), 1.12f, 1.55f);
            RegisterMapAction(scoutButton);
            AddButton("+", dock,.944f,.978f,()=>ZoomEden(-1),1.12f,1.55f);
            AddButton("\u2212",dock,.900f,.934f,()=>ZoomEden(1),1.12f,1.55f);
            for(int i=0;i<spaces.Length;i++)
            {
                var parts = new List<Renderer>(spaces[i].GetComponentsInChildren<Renderer>(true));
                foreach(var suffix in new[]{" Label"," Label Back"})
                {
                    var child = transform.Find(spaces[i].name+suffix);
                    if ((BoardSpace)i == BoardSpace.Treasure && child != null) child.gameObject.SetActive(false);
                    if(child != null) parts.AddRange(child.GetComponentsInChildren<Renderer>(true));
                }
                edenLandmarks[(BoardSpace)i]=parts;
            }
        }

        private int edenPreparedRoll = -1;
        private int edenRecoveryRoll = -1;
        private bool firstEdenTravelHour;
        private bool EdenPatrolReady => !BoardRun.UsesExploration(chapter) || edenPreparedRoll == run.RollNumber;
        private bool EdenRecoveryPending => run.Explores && edenRecoveryRoll == run.RollNumber;

        private System.Collections.IEnumerator PrepareEdenRoll()
        {
            moving = true;
            edenPreparedRoll = run.RollNumber;
            firstEdenTravelHour = true;
            bool recovering = EdenRecoveryPending;
            UpdateControls();
            if (run.RollUnnaturalNight(Random.Range(0, 100)))
                yield return PresentUnnaturalNight();
            if (!recovering) message.text = "Patrols are moving.";
            run.MovePatrols(freezeNextPatrols, true, holdRoamingPatrols: recovering);
            if (recovering) LogGenesis("patrol-recovery", $"{run.Position} | roll {run.RollNumber} | roaming patrols held");
            yield return PresentPatrolMove();
            moving = false;
            var enemy = run.Encounters.At(run.Position);
            if (enemy != null) StartBattle(enemy);
            else ResumeBoard("Roll to move.");
        }

        private System.Collections.IEnumerator PresentUnnaturalNight()
        {
            if (treasures.Count(Treasure.ElijahMantle) > 0 && warriorFaith >= 8)
            {
                bool prevented = false;
                OpenBoardConfirmation("Spend 8 Faith on Elijah’s Mantle to block Unnatural Night?", () =>
                {
                    PayBoardFaith(8);
                    prevented = true;
                });
                while (boardEffectPrompt.activeSelf) yield return null;
                if (prevented) yield break;
            }
            FinishBoardBoon();
            run.CastUnnaturalNight();
            UpdateNightLight();
            prototypeAudio.PlayNightHorn();
            message.text = "Unnatural Night falls over the land. 12 World Fear spent.";
            RefreshBoardEffects();
            for (float t = 0; t < 2; t += MenuIsOpen ? 0 : Time.unscaledDeltaTime)
            {
                if (idolMist && !reduceStoryMotion)
                    idolMist.SetFloat("_NightSweep", Mathf.Sin(t * Mathf.PI / 2));
                yield return null;
            }
            if (idolMist) idolMist.SetFloat("_NightSweep", 0);
        }

        private void UpdateEdenMap()
        {
            foreach (var tile in edenTiles) tile.color = edenPainting.color;
            boardPath?.SetMapTint(edenPainting.color);
            if (frameExodus)
            {
                edenFog.Show(false, run);
                FrameExodus();
                followingEden = false;
                return;
            }
            bool mapPouchOpen = battle == null && pouchPanel && pouchPanel.activeInHierarchy;
            bool onMap = (boardPanel.activeInHierarchy || mapPouchOpen) && !storyRunning && !onBattleStage;
            edenFog.Show(onMap && !run.SeaOpened, run);
            adventureScenery?.Reveal(run,edenPainting,onMap);
            if (!onMap)
            {
                boardPath?.ShowEdenPlan(false, run.Position, edenPlan, false);
                if (followingEden && !InMosesQuiz) boardCamera.transform.position = edenCameraHome;
                followingEden = false;
                return;
            }
            if (run.Explores && !(chapter == BoardChapter.Moses && seaSequence) && !EdenPatrolReady && run.CanRoll && !moving && !MenuIsOpen && !AdvancementOpen && !edenChestOffer &&
                rollButton.gameObject.activeInHierarchy && !pouchPanel.activeSelf && (occupationBackdrop == null || !occupationBackdrop.activeSelf) &&
                !boardEffectPrompt.activeSelf && !betweenBoards && trivia == null && !ItemRollInProgress)
                StartCoroutine(PrepareEdenRoll());
            if (!mapPouchOpen && Mouse.current != null && EventSystem.current?.IsPointerOverGameObject() != true)
            {
                float wheel = Mouse.current.scroll.ReadValue().y;
                if (wheel != 0) ZoomEden(wheel > 0 ? -1 : 1);
            }
            float aspect = boardCamera.aspect;
            var target = hero.position;
            float requestedSize = Mathf.Max(5f, 8.15f / aspect) * EdenZoomLevels[edenZoom];
            // Near the southern edge leave the token above the bottom action dock.
            const float dockClearance = .18f;
            float dockSafeSize = Mathf.Max(1f, (target.y - edenMapBounds.min.y) / (2f * dockClearance));
            FrameInsideMap(mapCameraCenter ?? target, Mathf.Min(requestedSize, dockSafeSize));
            boardPath.RevealEdenPaths(run.EdenSeen);
            boardActors.RevealEdenActors(run);
            foreach(var landmark in edenLandmarks)
                foreach(var part in landmark.Value)
                    if(part != null) part.forceRenderingOff = part.name!="Inn Art" &&
                        (!run.EdenSeen.Contains(landmark.Key)||run.Explores&&!run.CanDetect(landmark.Key));
            prototypeArt.RefreshExplorationChests(run);
            followingEden = true;
        }

        private void FrameInsideMap(Vector3 target, float requestedSize)
        {
            // Keep a narrow strip of painted terrain beyond every viewport edge.
            var interior = edenMapBounds;
            interior.Expand(new Vector3(-.24f, -.24f, 0f));
            float aspect = boardCamera.aspect;
            float halfHeight = Mathf.Min(requestedSize, Mathf.Min(interior.extents.y, interior.extents.x / aspect));
            float halfWidth = halfHeight * aspect;
            boardCamera.orthographicSize = halfHeight;
            boardCamera.transform.position = new Vector3(
                Mathf.Clamp(target.x, interior.min.x + halfWidth, interior.max.x - halfWidth),
                Mathf.Clamp(target.y, interior.min.y + halfHeight, interior.max.y - halfHeight),
                edenCameraHome.z);
        }
    }
}
