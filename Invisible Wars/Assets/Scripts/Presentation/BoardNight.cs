using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private SpriteRenderer nightTerrain;
        private Treasure? threatenedItem, stolenItem;
        private BoardSpace recoverySpace;
        private BoardEncounter pendingThief;
        private int chaseRoll;
        private bool chaseMoving;
        private int theftNight, theftSeconds, displayedPhase;
        private bool nightOpponent;
        private bool LionEncounter=>activeEncounter?.Darkness=="RoaringLion";
        private TextMeshPro recoveryLabel;
        private UnityEngine.UI.RawImage theftIcon;

        private void ResetNightBoard()
        {
            nightTerrain = GetComponentsInChildren<SpriteRenderer>(true)
                .FirstOrDefault(r => r.name.StartsWith("Illustrated", System.StringComparison.Ordinal));
            theftNight = displayedPhase = -1;
            threatenedItem = stolenItem = null;
            pendingThief = null;
            chaseMoving = false;
            if (theftIcon) theftIcon.gameObject.SetActive(false);
            if (recoveryLabel) Destroy(recoveryLabel.transform.parent.gameObject);
        }

        private void UpdateNightLight()
        {
            int phase = run.LightPhase;
            run.Encounters.RetireDarkness(run.AtNight||run.Idol?.Standing==true);
            if (BoardRun.UsesExploration(chapter) && phase != displayedPhase)
            {
                run.Encounters.SetNightWatch(run.AtNight, run.Position);
                boardActors.ShowNightWatch(run.Encounters);
            }
            if (chapter != BoardChapter.Moses)
            {
                Color tint = phase switch {
                    1 => new Color(1f,.76f,.61f), 2 => new Color(.52f,.63f,.81f),
                    3 => new Color(.96f,.85f,.79f), _ => Color.white };
                nightTerrain.color = reduceStoryMotion ? tint : Color.Lerp(nightTerrain.color, tint, 1f - Mathf.Exp(-3f * Time.deltaTime));
            }
            livingBoard?.SetDay(chapter == BoardChapter.Noah ? run.EdenMinutes / 60 % 24 : run.CompletedMoves);
            if ((phase != displayedPhase || BoardRun.UsesExploration(chapter)) && boardFear != null)
            {
                displayedPhase = phase;
                boardFear.text = $"{run.BoardTime}  |  World Fear {run.Fear}";
            }
        }

        private bool BeginNightTheft(BoardSpace space)
        {
            if (!BoardRun.UsesExploration(chapter) || !run.AtNight || stolenItem.HasValue ||
                theftNight == run.NightNumber || space == BoardSpace.Boss) return false;
            var thief = run.Encounters.NightThief;
            if (thief == null || thief.Defeated || thief != run.Encounters.At(space) || thief == run.Idol?.Bearer) return false;
            var targets = TreasureInventory.Pool.Where(item => treasures.Count(item) > 0 &&
                !TreasureInventory.IsTreasure(item) && !ProtectsFromPickpocket(item) &&
                TreasureInventory.StartingCharges(item) == 1 && CampaignLoot.DropRarity(item) >= 0).ToArray();
            if (targets.Length == 0) return false;
            var target = targets[Random.Range(0,targets.Length)];
            int rarity = CampaignLoot.DropRarity(target);
            var question = storyPool.Draw((QuestionDifficulty)rarity, QuestionFormat.MultipleChoice);
            if (question == null) return false;
            run.FinishMovement();
            moving = true;
            StartCoroutine(ShowThiefWarning(thief, target, question, rarity));
            return true;
        }

        private IEnumerator ShowThiefWarning(BoardEncounter thief, Treasure item, BibleQuestion question, int rarity)
        {
            // A pickpocket can force a stop midway through a planned route. Resolve the
            // volley before installing the theft question and its separate timer.
            if (VolleyDue)
            {
                yield return FireMosesVolley();
                if (InMosesQuiz) yield break;
            }
            FinishMosesMove();
            trapQuestion = question;
            pendingThief = thief;
            threatenedItem = item;
            theftNight = run.NightNumber;
            theftSeconds = 15 - rarity * 2;
            string warning = $"A pickpocket reaches for {TreasureInventory.Name(item)}!";
            message.text = warning;
            yield return boardActors.ThiefDash(thief, hero.position, reduceStoryMotion);
            moving = false;
            boardPanel.SetActive(false);
            trapPanel.gameObject.SetActive(true);
            if (!theftIcon) theftIcon = PouchIcon(trapPanel, .105f, .67f, 42);
            theftIcon.texture = ItemArt(item);
            theftIcon.gameObject.SetActive(theftIcon.texture != null);
            trapNotice.text = $"{warning}\nAnswer one {DifficultyName(trapQuestion.Difficulty)} question in {theftSeconds} seconds to strike first. A miss gives him a chance to steal.";
            trapProtect.gameObject.SetActive(false);
            trapTakeHit.gameObject.SetActive(false);
            trapHedge.gameObject.SetActive(false);
            trapContinue.gameObject.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(trapContinue.gameObject);
        }

        private bool ProtectsFromPickpocket(Treasure item) =>
            occupation == HeroOccupation.BibleScholar && treasures.InBackpack(item);

        private string ResolvePickpocket(bool correct)
        {
            battle.ResolveThiefRound(run, correct, Random.Range(0,100), () =>
            {
                if (!threatenedItem.HasValue || ProtectsFromPickpocket(threatenedItem.Value) ||
                    !treasures.RemoveCopy(threatenedItem.Value, false)) return false;
                stolenItem = threatenedItem;
                return true;
            });
            string report = battle.ThiefAction switch {
                ThiefMove.Grab => $"Stole {TreasureInventory.Name(stolenItem.Value)}. You have a question to stop his escape.",
                ThiefMove.MissedGrab => $"Steal missed. Next attempt {battle.StealChance}%.",
                ThiefMove.Stumbled => $"Escape failed. Next attempt {battle.EscapeChance}%.",
                ThiefMove.Fled => "Escape succeeded. The thief turns to run.",
                _ => ""
            };
            if (battle.Rushed) report += " Rushed! Next question timer +20%.";
            return "\n" + report;
        }

        private IEnumerator PresentThiefRound(IEnumerator ordinary)
        {
            yield return ordinary;
            if (battle == null || battle.IsFinished || battle.ThiefAction is ThiefMove.None or ThiefMove.Fled) yield break;
            yield return battleStage.ThiefMotion(battle.ThiefAction, reduceStoryMotion,
                () => { if (stolenItem.HasValue) battleStage.SetThiefItem(ItemArt(stolenItem.Value)); });
        }

        private static Texture2D ItemArt(Treasure item) => PrototypeArt.ReadTexture(
            item == Treasure.HolyOil ? "HolyOil" : "Improvised" + BattleStage.ImprovisedProp(item));

        private IEnumerator EscapeToBoard(bool alreadyAnimated=false)
        {
            if (chaseMoving) yield break;
            chaseMoving = moving = true;
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
            if (constructFighting)
            {
                yield return battleStage.ThiefMotion(ThiefMove.Fled,reduceStoryMotion,()=>{});
                OpenBoardConfirmation("The pickpocket escaped with the item.", LaunchConstruct, ReturnToConstruct, "Rematch", "Change setup");
                yield break;
            }
#endif
            recoverySpace = run.Position;
            if(!alreadyAnimated)yield return battleStage.ThiefMotion(ThiefMove.Fled,reduceStoryMotion,()=>{});
            LeaveRegularEncounter();
            boardPanel.SetActive(true);
            var fugitive = boardActors.CreateFugitive(spaces[(int)recoverySpace].position);
            recoveryLabel = new GameObject("Stolen item").AddComponent<TextMeshPro>();
            recoveryLabel.transform.SetParent(fugitive, false);
            recoveryLabel.transform.localPosition = Vector3.up * .72f;
            recoveryLabel.alignment = TextAlignmentOptions.Center;
            recoveryLabel.fontSize = 2;
            recoveryLabel.sortingOrder = 13;
            recoveryLabel.text = TreasureInventory.Name(stolenItem.Value);
            if (sceneryMovePending)
            {
                run.CompleteBoardMove();
                boardActors.ShowNightWatch(run.Encounters);
                sceneryMovePending = false;
            }
            yield return FleeAlongRoad();
        }

        private void UpdateThiefChase()
        {
            if (!recoveryLabel || moving || chaseMoving || battle != null || MenuIsOpen || storyRunning ||
                !boardPanel.activeInHierarchy || run.RemainingSteps > 0 || chaseRoll == run.RollNumber) return;
            StartCoroutine(FleeAlongRoad());
        }

        private IEnumerator FleeAlongRoad()
        {
            moving = chaseMoving = true;
            chaseRoll = run.RollNumber;
            UpdateControls();
            var body = recoveryLabel.transform.parent;
            int roll = Random.Range(1,5);
            string note = $"The thief rolled {roll} and ran toward the boss.";
            for (int step=0; run.AtNight && step<roll && recoverySpace!=BoardSpace.Boss; step++)
            {
                var exits = BoardRun.Exits(recoverySpace, chapter);
                if (!BoardRun.UsesExploration(chapter) && exits.Count == 0) break;
                if (BoardRun.UsesExploration(chapter))
                {
                    var distance = BoardRun.EdenDistances(BoardSpace.Boss, chapter);
                    recoverySpace = BoardRun.Roads(chapter)[(int)recoverySpace].OrderBy(next => distance[(int)next]).First();
                }
                else recoverySpace = exits[Random.Range(0,exits.Count)];
                yield return boardActors.RunThiefTo(body, spaces[(int)recoverySpace].position, false, reduceStoryMotion,true);
            }
            if (!run.AtNight || recoverySpace == BoardSpace.Boss)
            {
                if (!run.AtNight)
                {
                    Vector3 bush = livingBoard.ThiefBush(body.position);
                    yield return boardActors.RunThiefTo(body, bush, true, reduceStoryMotion,true);
                }
                yield return boardActors.ThiefSmoke(body, reduceStoryMotion);
                note = run.AtNight ? "The thief reached the boss and vanished in smoke." : "At dawn the thief jumped into the bushes and vanished.";
                Destroy(body.gameObject);
                recoveryLabel = null;
                stolenItem = null;
            }
            chaseMoving = moving = false;
            ResumeBoard(note);
        }

        private IEnumerator RecoverNightItem()
        {
            var item = stolenItem.Value;
            stolenItem = null;
            Destroy(recoveryLabel.transform.parent.gameObject);
            recoveryLabel = null;
            bool resolved = false;
            OfferLoot(item, "You caught the thief.", result => {
                message.text = result;
                boardPanel.SetActive(true);
                resolved = true;
            });
            while (!resolved) yield return null;
        }
    }

    public sealed partial class BoardActors
    {
        private Sprite pilfererMarker;

        private readonly Dictionary<BoardEncounter,Sprite> prePilfererSprites=new();
        private Sprite PilfererMarker=>pilfererMarker?pilfererMarker:pilfererMarker=CreateSprite(NightPilfererArt.Frames("Idle")[0],.69f);
        internal void ShowNightWatch(BoardEncounters encounters)
        {
            foreach(var encounter in encounters.All){
                if(markers.ContainsKey(encounter)||encounter.Darkness==null||encounter.Defeated)continue;
                var created=CreateMarker(encounter.Darkness,DarknessCreatureArt.Sprite(encounter.Darkness,"Idle",0,1.15f));
                created.transform.position=Position(encounter.Space);
                AddLevelBadge(created.transform,encounter.Level,false);markers.Add(encounter,created);
                foreach(var renderer in created.GetComponentsInChildren<Renderer>())renderer.forceRenderingOff=true;
            }
            foreach (var entry in markers)
            {
                var marker = entry.Value;
                bool night = entry.Key == encounters.NightThief || entry.Key == encounters.NightShadow;
                var eyes = marker.transform.Find("Night eyes");
                if(entry.Key==encounters.NightThief||entry.Key.Darkness!=null){
                    if(!prePilfererSprites.ContainsKey(entry.Key))prePilfererSprites[entry.Key]=marker.sprite;
                    SetMarkerSprite(marker,entry.Key.Darkness!=null?DarknessCreatureArt.Sprite(entry.Key.Darkness,"Idle",0,1.15f):PilfererMarker);marker.color=Color.white;
                    marker.sharedMaterial=marker.transform.Find("Encounter ground marker").GetComponent<SpriteRenderer>().sharedMaterial;
                    if(eyes)eyes.gameObject.SetActive(false);
                    continue;
                }
                if(prePilfererSprites.TryGetValue(entry.Key,out var prior)){
                    SetMarkerSprite(marker,prior);prePilfererSprites.Remove(entry.Key);
                    marker.sharedMaterial=markerMaterial;marker.color=Color.white;
                }
                if (!night && !eyes) continue;
                marker.sharedMaterial = night ? marker.transform.Find("Encounter ground marker").GetComponent<SpriteRenderer>().sharedMaterial : markerMaterial;
                marker.color = night ? new Color(.28f,.24f,.36f) : Color.white;
                if (!eyes)
                {
                    var pair = new GameObject("Night eyes");
                    pair.transform.SetParent(marker.transform,false);
                    edenEnemyArt.Remove(entry.Key);
                    pair.transform.localPosition = new Vector3(0,marker.sprite.bounds.max.y*.79f,0);
                    var glyph = pair.AddComponent<TextMeshPro>();
                    glyph.fontSize = 1.35f;
                    glyph.alignment = TextAlignmentOptions.Center;
                    glyph.sortingOrder = 10;
                    glyph.color = new Color(1,.16f,.09f);
                    glyph.fontStyle = FontStyles.Bold;
                    glyph.outlineWidth = .22f;
                    glyph.outlineColor = new Color32(198,24,12,255);
                    glyph.text = "\u2022\u2022";
                    eyes = pair.transform;
                }
                eyes.gameObject.SetActive(night);
            }
        }

        internal Transform CreateFugitive(Vector3 at)
        {
            var fugitive = CreateMarker("Escaping Night Pilferer", PilfererMarker);
            fugitive.transform.position = at + Vector3.left * .26f;
            fugitive.sharedMaterial = fugitive.transform.Find("Encounter ground marker").GetComponent<SpriteRenderer>().sharedMaterial;
            fugitive.color = Color.white;
            return fugitive.transform;
        }

        internal IEnumerator ThiefDash(BoardEncounter thief, Vector3 heroPoint, bool reduced)
        {
            if (!markers.TryGetValue(thief,out var marker) || reduced) yield break;
            var start = marker.transform.position;
            var end = heroPoint + Vector3.right * .65f;
            yield return RunThiefTo(marker.transform,end,false,reduced);
            yield return RunThiefTo(marker.transform,start,false,reduced,true);
            SetMarkerSprite(marker,PilfererMarker);
        }
    }
}
