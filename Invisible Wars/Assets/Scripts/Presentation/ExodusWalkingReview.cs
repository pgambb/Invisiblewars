#if UNITY_EDITOR
using System;
using Quiz = InvisibleWars.TriviaBattle.JourneyQuiz;
using System.Collections;
using System.Reflection;
using System.Linq;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        public IEnumerator ExodusVolleyCheck()
        {
            enabled = false;
            StopAllCoroutines();
            storyRunning = moving = false;
            storyPanel.SetActive(false);
            if (occupationBackdrop) occupationBackdrop.SetActive(false);
            boardPanel.SetActive(true);
            RestoreBoardRenderers();
            RefreshBattleFrames();
            // Keep the test lane clear of randomly placed chests and traps.
            for(int i=0; i<run.ChestSpaces.Length; i++)
                if(run.ChestSpaces[i]==BoardSpace.CampWatch)run.ChestSpaces[i]=BoardSpace.Warrior;
            run.Encounters.TryRemoveTrap(BoardSpace.CampWatch);
            run.Encounters.TryRemoveTrap(BoardSpace.Start);
            edenPreparedRoll = run.RollNumber;
            UpdateEdenMap();
            ShowItemReward(Treasure.TravelersCloak, "Correct answer. You escaped the trap.");
            while (!rewardPanel.activeSelf) yield return null;
            yield return "Item-found";
            CloseReward();
            for (int attempt=0; !TryOfferUpgrade(100, _ => {}); attempt++)
                if (attempt>=20) throw new Exception("Equipment setup");
            while (!rewardPanel.activeSelf) yield return null;
            yield return "Equipment";
            CloseReward();
            boardPanel.SetActive(true);

            bool Visible() => GameObject.Find("Volley warning") || GameObject.Find("Descending arrow");
            void Stage(int steps, BoardSpace target)
            {
                if (!run.TryRoll(steps)) throw new Exception("Roll unavailable");
                firstEdenTravelHour = true;
                mosesMovePending = true;
                pendingMosesVolley = new System.Collections.Generic.List<BoardSpace> { target };
                edenPreparedRoll = run.RollNumber;
                UpdateControls();
                if (!PlanningTravel) throw new Exception($"Cannot plan at {run.Position}: board={boardPanel.activeSelf}, chest={edenChestOffer}, story={storyRunning}, battle={onBattleStage}, moving={moving}");
            }
            // A short Proceed is not an end, while moving toward an archer target.
            Stage(3, BoardSpace.Warrior);
            edenPlan.Add(BoardSpace.CampWatch);
            UndoEdenHex();
            if (Visible() || edenPlan.Count != 0) throw new Exception("Volley during route edit");
            edenPlan.Add(BoardSpace.CampWatch);
            ProceedEdenRoute();
            while (moving)
            {
                if (Visible()) throw new Exception("Early shot during partial walk");
                yield return null;
            }
            if (!PlanningTravel || run.RemainingSteps != 2 || pendingMosesVolley == null || Visible())
                throw new Exception("Partial walk used volley "+run.Position+" "+run.RemainingSteps);
            yield return "Before-End-Turn";
            EndEdenTurn();
            bool fired = false;
            while (moving)
            {
                if (Visible() && !fired) { fired = true; yield return "After-End-Turn"; }
                yield return null;
            }
            yield return null;
            if (!fired || Visible() || pendingMosesVolley != null || InMosesQuiz || mosesMovePending)
                throw new Exception("Miss failed to clear");
            Debug.Log("PASS Moses partial Proceed, undo, End Turn without a route, miss and cleanup");
            Stage(2, BoardSpace.CampWatch);
            edenPlan.Add(BoardSpace.Start);
            EndEdenTurn();
            fired = false;
            while (moving)
            {
                if (Visible())
                {
                    if (run.Position != BoardSpace.Start || run.RemainingSteps != 0) throw new Exception("Early queued volley");
                    fired = true;
                }
                yield return null;
            }
            yield return null;
            if (!fired || InMosesQuiz || Visible() || run.Position != BoardSpace.Start) throw new Exception("Queued End Turn failed");
            Debug.Log("PASS Moses queued End Turn");
            Stage(1, BoardSpace.CampWatch);
            edenPlan.Add(BoardSpace.CampWatch);
            ProceedEdenRoute();
            while (moving) yield return null;
            if (mosesQuiz != Quiz.Volley || pendingMosesVolley != null || run.RemainingSteps != 0)
                throw new Exception($"Exact landing missed defense at {run.Position} remaining={run.RemainingSteps} pending={pendingMosesVolley!=null} quiz={mosesQuiz} planning={PlanningTravel} moving={moving} board={boardPanel.activeSelf}");
            yield return null;
            if (!journeyPanel.activeInHierarchy || battlePanel.activeInHierarchy || battleVitals.transform.parent.gameObject.activeInHierarchy) throw new Exception("Journey HUD");
            yield return "Volley-defense";
            journeyItems.onClick.Invoke();
            if (!pouchPanel.activeSelf || journeyPanel.activeSelf) throw new Exception("Journey inventory");
            ClosePouch();
            if (!journeyPanel.activeSelf) throw new Exception("Journey return");
            journeyBegin.onClick.Invoke();
            if (!questionPanel.activeInHierarchy || trivia == null || journeyPanel.activeSelf) throw new Exception("Volley question handoff");
            questionPanel.SetActive(false);
            trivia = null;
            activeQuestion = null;
            Debug.Log("PASS Moses last movement point, hit, arrow defense and question handoff");
            FinishMosesMove();
            EndMosesQuiz();
            BeginMosesQuiz(Quiz.Shore);
            yield return "Shore";
            EndMosesQuiz();
            warriorFaith=BoardMaxFaith;
            BeginMosesQuiz(Quiz.Crossing);
            yield return "Crossing";
            if (!journeyPanel.activeSelf) throw new Exception("Missing crossing UI");
            EndMosesQuiz();
            Debug.Log("PASS shared shore and crossing actions");
            battlePanel.SetActive(false);
            battleVitals.transform.parent.gameObject.SetActive(false);
            CloseBattleView();
            foreach (int heroLevel in new[] { 1, 3, 7 })
            {
                run.SimulationLevel = heroLevel;
                BasicEnemy enemy = heroLevel == 3 ? BasicEnemy.Warrior : BasicEnemy.Bowman;
                StartBattle(new BoardEncounter(run.Position, enemy, 7, FearSpecial.None, false));
                beginBattleButton.onClick.Invoke();
                while (playingMoves) yield return null;
                int expected = TriviaBattle.Tactical.Limit(heroLevel);
                if (tactics.Foes.Count != expected || tactics.Foes[0].Level != 7 ||
                    tactics.Foes.Skip(1).Any(foe => foe.Level != 6) ||
                    tactics.Foes.Any(foe => foe.Data.Rank != 0 || foe.Card.FormationRank != 0 ||
                        foe.Data.EncounterId is not ("MosesGuard" or "MosesArcher") ||
                        !Title(foe).StartsWith("Egyptian ") || cast[foe].Idle.name != foe.Data.EncounterId ||
                        cast[foe].Guard == null || cast[foe].Attack.Any(frame => frame == null) ||
                        (foe.Data.Type == BasicEnemy.Bowman && !foe.Card.EnemyUsesRangedWeapon)))
                    throw new Exception($"Egypt foot soldiers do not use the expected {expected}-unit formation or art");
                yield return $"Egypt-foot-{expected}";
                if (heroLevel == 7)
                {
                    var t = tactics;
                    t.Defense = false;
                    t.NeedQuestion = true;
                    var victim = t.Focus = t.Foes[0];
                    victim.HP = 1;
                    foreach (var other in t.Foes.Skip(1)) other.HP = 0;
                    var host = cast[victim];
                    tactic = TriviaBattle.Tactical.Skill.Attack;
                    t.SetQuestion(tactic);
                    chosenValue = 4;
                    ResolveFormation(true, true);
                    if (!t.Won || t.Questions != 1) throw new Exception("Egypt finisher did not resolve exactly one question");
                    StartCoroutine(PlayTactics());
                    bool showedDeparture = false;
                    while (playingMoves)
                    {
                        if (GameObject.Find("Departing spirit"))
                        {
                            if (!reviewing || !control.gameObject.activeInHierarchy ||
                                control.GetComponent<CanvasGroup>()?.interactable != false ||
                                !host.Image.gameObject.activeInHierarchy)
                                throw new Exception("Deliverance began before the result or the host disappeared");
                            if (!showedDeparture)
                            {
                                showedDeparture = true;
                                yield return "Egypt-deliverance";
                            }
                        }
                        yield return null;
                    }
                    if (!showedDeparture || !host.Image.gameObject.activeInHierarchy ||
                        control.GetComponent<CanvasGroup>()?.interactable == false)
                        throw new Exception("Deliverance did not leave the host visible through the result");
                    Debug.Log("PASS deliverance plays after the result appears and the defeated host stays visible");
                }
                ClearFormation();
                CloseBattleView();
            }

            StartBattle(new BoardEncounter(run.Position, BasicEnemy.ArmedInfiltrator, 7, FearSpecial.None, true));
            if (!enemyIntroPanel.activeSelf) throw new Exception("Chariot intro absent");
            int patrolHP = battle.EnemyHealth;
            yield return null;
            yield return "Chariot";
            beginBattleButton.onClick.Invoke();
            if (enemyIntroPanel.activeSelf) throw new Exception("Chariot did not begin");
            while (playingMoves) yield return null;
            if (tactics.Foes.Count != 2 || tactics.Foes.Sum(foe => foe.Max) != patrolHP ||
                Math.Abs(tactics.Foes[0].HP - tactics.Foes[1].HP) > 1 ||
                tactics.Foes.Any(foe => foe.Data.EncounterId != "MosesChariot" || foe.Data.Rank != 0 ||
                    cast[foe].Idle.name != "MosesChariot" || !Title(foe).StartsWith("Egyptian Chariot")))
                throw new Exception("Chariot patrol did not preserve its HP across two separate targets");
            yield return "Egypt-chariots";
            Debug.Log("PASS Egypt foot formations at sizes two, three and four, and two chariots sharing one patrol's HP");
            ClearFormation();
            CloseBattleView();
            RestoreBoardRenderers();
            FrameExodus();
            bool reduced = reduceStoryMotion;
            reduceStoryMotion = true;
            bool arrived = false;
            IEnumerator Approach()
            {
                yield return exodus.PartSea();
                yield return exodus.ReleaseSpirits();
                arrived = true;
            }
            StartCoroutine(Approach());
            for (int frame=0; !arrived; frame++)
            {
                if (frame > 600) throw new Exception("Spirit approach timed out");
                yield return null;
            }
            reduceStoryMotion = reduced;
            RevealMosesCrossing();
            for (int i=0; i<SpiritArt.Length; i++)
            {
                var sprite = GameObject.Find("Crossing spirit "+(i+1)).GetComponent<SpriteRenderer>();
                var previous = spaces[(int)ExodusRoute.Finale[7+2*i]].position;
                if (sprite.flipX != (sprite.transform.position.x < previous.x)) throw new Exception("Spirit hop facing "+i);
            }
            yield return "Spirit-approach";
            for (int i = 0; i <= SpiritArt.Length; i++)
            {
                if (tactics != null) ClearFormation();
                CloseBattleView();
                battle = null;
                activeEncounter = null;
                bool spirit = i < SpiritArt.Length;
                crossingSpirit = spirit ? i : -1;
                var space = spirit ? ExodusRoute.Finale[6 + 2*i] : BoardSpace.CampWatch;
                typeof(BoardRun).GetProperty("Position").SetValue(run,space);
                StartBattle(new BoardEncounter(space, BasicEnemy.RavineAmbusher, 6+i, FearSpecial.WaterWave, false));
                if (spirit && (enemyIntroName.text != SpiritNames[i] || enemyPortrait.texture != PrototypeArt.ReadTexture(SpiritArt[i])))
                    throw new Exception("Wrong crossing introduction "+i);
                if (i == 0) yield return "Torrent-intro";
                beginBattleButton.onClick.Invoke();
                while (playingMoves) yield return null;
                yield return null;
                var foe = cast[tactics.Foes[0]];
                if ((foe.Image.uvRect.width < 0) != spirit || cast[tactics.Hero].Image.uvRect.width >= 0)
                    throw new Exception("Incorrect facing "+i);
                if (!spirit) break;
                if (tactics.Foes.Count != 1 || tactics.Foes[0].Data.Rank != 2 ||
                    foe.Idle != PrototypeArt.ReadTexture(SpiritArt[i])) throw new Exception("Wrong spirit "+i);
                yield return SpiritArt[i];
            }
            Debug.Log("PASS three crossing spirit portraits, facing and ordinary enemy reset");
            ClearFormation();
            CloseBattleView();
            battle = null;
            activeEncounter = null;
            run.Idol?.Shatter();
            StartBattle(null);
            if (!battle.IsBoss || encounterBadge.text != "Sub-boss encounter")
                throw new Exception("The Last Camp lost its scripted sub-boss");
            beginBattleButton.onClick.Invoke();
            while (playingMoves) yield return null;
            if (tactics.Foes.Count != 3 || tactics.Foes[0].Data.Rank != 3 ||
                tactics.Foes.Any(foe => foe.Data.EncounterId != null) ||
                cast[tactics.Foes[0]].Idle.name != "MosesCommander")
                throw new Exception("The Last Camp's commander or support changed");
            yield return "Egypt-last-camp";
            Debug.Log("PASS Last Camp Commander and scripted supports");
        }

        // Staged shore arrival. Exercise actual spectacle coroutines and crossing steps,
        // bypassing only the intervening story, questions, fights and campaign rewards.
        public IEnumerator ExodusWalkingCheck()
        {
            var tiles=(SpriteRenderer[])typeof(BoardPathTiles).GetField("tiles",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(boardPath);
            void CheckRoute(bool visible)
            {
                foreach(var space in ExodusRoute.Finale)
                {
                    if(!ExodusRoute.BeyondShore(space))continue;
                    var tile=tiles[(int)space];
                    if(tile.gameObject.activeInHierarchy!=visible || visible&&(!tile.enabled||tile.forceRenderingOff))
                        throw new Exception("Crossing visibility failed at "+space);
                }
            }

            moving=true;
            typeof(BoardRun).GetProperty("Position").SetValue(run,ExodusRoute.Shore);
            hero.position=spaces[(int)ExodusRoute.Shore].position;
            run.RevealEdenArrival();
            UpdateEdenMap();
            // Staged daylight and night inspection before the unchanged story cue.
            for(int i=0;i<960;i++)
            {
                pillarReviewFrame=i;
                yield return i switch {
                    90=>"Pillar-Cloud", 315=>"Pillar-Cloud-Detail",
                    570=>"Pillar-Fire", 795=>"Pillar-Fire-Detail", _=>null
                };
            }
            pillarReviewFrame=-1;
            seaSequence=frameExodus=true;
            CheckRoute(false);
            for(int i=0;i<54;i++)yield return null;
            yield return exodus.Shore();
            yield return "Exodus-Shore";
            var surfaces=GetComponentsInChildren<MeshFilter>();
            var strips=Array.FindAll(surfaces,f=>f.sharedMesh && f.sharedMesh.name is "Northern water" or "Southern water");
            if(strips.Length!=2)throw new Exception("Missing water profiles");
            var baseline=Array.ConvertAll(strips,f=>Array.ConvertAll(f.sharedMesh.vertices,f.transform.TransformPoint));
            void VerifyBed()
            {
                for(int s=0;s<strips.Length;s++)
                {
                    var points=strips[s].sharedMesh.vertices;
                    for(int j=0;j<points.Length;j++)
                        if(strips[s].transform.TransformPoint(points[j])!=baseline[s][j])
                            throw new Exception("Moving seabed sample "+j);
                }
            }
            yield return exodus.PartSea();
            CheckRoute(false);
            VerifyBed();
            yield return "Exodus-Parted";
            yield return exodus.ReleaseSpirits();
            RevealMosesCrossing();
            CheckRoute(true);
            yield return "Exodus-Route";
            var initial=new System.Collections.Generic.List<Vector4>();
            var later=new System.Collections.Generic.List<Vector4>();
            strips[0].sharedMesh.GetUVs(1,initial);
            for(int i=0;i<120;i++)yield return null;
            strips[0].sharedMesh.GetUVs(1,later);
            if(later[later.Count/2]==initial[initial.Count/2])throw new Exception("Water stopped moving at rest");
            HideBoardRenderers();
            RestoreBoardRenderers();
            CheckRoute(true);
            VerifyBed();
            for(int i=6;i<ExodusRoute.Finale.Length;i++)
            {
                run.BeginCrossingStep();
                if(!run.TryStep(out var stop)||stop!=ExodusRoute.Finale[i])
                    throw new Exception("Unexpected crossing step "+stop);
                yield return boardActors.MoveHero(spaces[(int)stop].position);
                if(hero.position!=spaces[(int)stop].position)throw new Exception("Missed crossing stop "+stop);
                if(i<=10 && i%2==0)exodus.DismissSpirit((i-6)/2);
            }
            yield return exodus.Ambush(true,hero.position);
            boardPath.SetSeaRoute(false);
            yield return exodus.ReturnWaters();
            CheckRoute(false);
            VerifyBed();
            Debug.Log("Red Sea PASS: fixed world samples, live stationary wave profile and board renderer restoration");
            yield return "Exodus-Returned";
            for(int i=0;i<60;i++)yield return null;
            moving=frameExodus=false;
            Debug.Log("Exodus PASS: shore, parting, spirit release, six trial stops, far bank, ambush, waters returned.");
        }

        public float ExodusOpening => exodus.Opening;
        int pillarReviewFrame=-1;
        public void FrameExodusReview()
        {
            if(pillarReviewFrame>=0)
            {
                int n=pillarReviewFrame%480;
                float zoom=Mathf.SmoothStep(0,1,Mathf.Clamp01((n-105)/60f));
                if(n>465)zoom=Mathf.SmoothStep(1,0,(n-465)/15f);
                exodus.UpdateLandscape(pillarReviewFrame<480?0:2,false);
                UpdateEdenMap();
                var focus=spaces[(int)ExodusRoute.Shore].position;
                FrameInsideMap(focus+new Vector3(2*(1-zoom),2.45f+zoom*.6f),Mathf.Lerp(5f,3.65f,zoom));
                return;
            }
            UpdateMosesScene();
            UpdateEdenMap();
        }
    }
}
#endif
