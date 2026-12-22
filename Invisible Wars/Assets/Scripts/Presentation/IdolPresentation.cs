using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private CanvasGroup idolAnnouncement;
        private Material idolMist;
        private float mistStrength, mistTime;
        private int shownIdolDays, shownIdolVisits;
        private bool showedIdolDefeat;
        private float idolDefeatNotice;

        private void CreateIdolPresentation(Transform screen)
        {
            var frame = AddPanel("Idol raised", screen, new Vector2(.24f,.27f), new Vector2(.76f,.73f));
            RpgUi.Frame(frame, new Color32(158,123,167,255));
            idolAnnouncement = frame.gameObject.AddComponent<CanvasGroup>();
            idolAnnouncement.interactable = false;
            idolAnnouncement.blocksRaycasts = false;
            var holder = new GameObject("Idol artwork area",typeof(RectTransform)).GetComponent<RectTransform>();
            holder.SetParent(frame,false);
            RpgUi.Place(holder,.16f,.35f,.84f,.96f);
            var image = new GameObject("Bronze ram", typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            image.transform.SetParent(holder,false);
            image.texture = PrototypeArt.ReadTexture("AbrahamRamIdol");
            image.raycastTarget = false;
            var aspect = image.gameObject.AddComponent<AspectRatioFitter>();
            aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            aspect.aspectRatio = 1;
            var title = AddText("Idol title",frame,new Vector2(.04f,.19f),new Vector2(.96f,.36f));
            title.text = "An idol has been raised";
            title.fontSizeMax = 40;
            title.fontStyle = FontStyles.Bold;
            title.color = RpgUi.Gold;
            var detail = AddText("Idol consequence",frame,new Vector2(.06f,.04f),new Vector2(.94f,.19f));
            detail.text = "Defeat the bearer or confront the spirit at the grove ahead. Each ally visited adds 1 World Fear.";
            detail.fontSizeMax = 20;
            frame.gameObject.SetActive(false);
        }

        private void UpdateIdolAtmosphere()
        {
            if (idolAnnouncement == null || run == null) return;
            var idol = run.Idol;
            bool raised = shownIdolDays == 4 && idol?.Standing == true;
            if (!showedIdolDefeat && shownIdolDays > 0 && idol?.Bearer?.Defeated == true)
            {
                showedIdolDefeat = true;
                idolDefeatNotice = Time.unscaledTime + 5;
                boardActors.ShowIdol(null);
            }
            prototypeAudio.SetIdolMusic(raised);
            mistStrength = Mathf.MoveTowards(mistStrength, raised ? 1 : 0, Time.unscaledDeltaTime);
            if (!reduceStoryMotion && !MenuIsOpen) mistTime += .14f * Time.unscaledDeltaTime;
            if(idolMist){idolMist.SetFloat("_Strength",mistStrength);idolMist.SetFloat("_Drift",mistTime);}
            battleStage?.SetIdolAtmosphere(mistStrength,mistTime);
        }

        private void PrepareIdolLandscape(SpriteRenderer ground)
        {
            if (idolMist == null) idolMist = new Material(Resources.Load<Shader>("PrototypeArt/IdolMist"));
            if (ground) ground.sharedMaterial = idolMist;
            if (edenTiles != null) foreach (var tile in edenTiles) tile.sharedMaterial = idolMist;
            idolMist.SetFloat("_Strength",0f);
            idolMist.SetFloat("_NightSweep",0f);
            mistStrength = 0;
            battleStage?.SetIdolAtmosphere(0,mistTime);
            groveSummoned = false;
            groveOpponent = null;
            shownIdolDays = shownIdolVisits = 0;
            showedIdolDefeat = false;
            idolDefeatNotice = 0;
            idolAnnouncement.gameObject.SetActive(false);
            prototypeAudio.SetIdolMusic(false);
        }

        private bool RestoreIdolPlaytest()
        {
            if(chapter!=BoardChapter.Genesis||chapterEntry?.IdolPlaytest!=true)return false;
            if(run.Idol?.RaiseForPlaytest(run)!=true)throw new System.InvalidOperationException("Could not prepare idol test checkpoint.");
            shownIdolDays=4;shownIdolVisits=0;mistStrength=1;
            idolMist.SetFloat("_Strength",1);
            battleStage?.SetIdolAtmosphere(1,mistTime);
            boardActors.ShowIdol(run.Idol);
            prototypeAudio.SetIdolMusic(true);
            return true;
        }

        private BoardEncounter groveOpponent;
        private bool groveSummoned;

        private IEnumerator SummonGrove()
        {
            groveSummoned = true;
            moving = true;
            boardPanel.SetActive(false);
            prototypeAudio.TollIdolBell();
            yield return boardActors.RecallIdol(run.Idol, reduceStoryMotion, () => MenuIsOpen);
            groveOpponent = new BoardEncounter(run.Position, BasicEnemy.FalseGuide, 3, FearSpecial.DarkGuard,false);
            moving = false;
            StartBattle(groveOpponent);
        }

        private void ReturnAfterBearer(string result) => StartCoroutine(ReturnAngel(result,false));

        private IEnumerator FinishGrove()
        {
            warriorHealth = battle.WarriorHealth;
            // Encounter cures leave the map source intact.
            CloseBattleView();
            battle = null;
            activeEncounter = groveOpponent = null;
            groveSummoned = false;
            battlePanel.SetActive(false);
            battleVitals.transform.parent.gameObject.SetActive(false);
            warriorFaith = BoardMaxFaith;
            yield return ReturnAngel("Grove destroyed · Faith fully restored",true);
        }

        private IEnumerator ReturnAngel(string result,bool startBoss)
        {
            moving = true;
            run.Idol.Shatter();
            boardActors.ShowIdol(null);
            boardPanel.SetActive(true);
            message.text = startBoss ? result : chapter == BoardChapter.Moses ? "The idol falls. The commander returns to the Last Camp." : "The idol falls. The fallen angel returns.";
            UpdateControls();
            yield return boardActors.GroveFlight(false,reduceStoryMotion,()=>MenuIsOpen);
            moving = false;
            if (startBoss)
            {
                StartBattle(null);
                BeginBattle();
            }
            else ResumeAfterEncounter(result);
        }

        private IEnumerator PresentIdolPhase()
        {
            var idol = run.Idol;
            if (idol?.Bearer == null || idol.Bearer.Defeated) yield break;
            boardActors.ShowIdol(idol);
            bool completed = idol.Standing && shownIdolDays < 4;
            shownIdolDays = idol.Days;
            if (completed)
            {
                prototypeAudio.SetIdolMusic(true);
                prototypeAudio.TollIdolBell();
                yield return boardActors.GroveFlight(true, reduceStoryMotion, () => MenuIsOpen);
                idolAnnouncement.gameObject.SetActive(true);
                for (float t=0; t<3.35f; t += MenuIsOpen ? 0 : Time.unscaledDeltaTime)
                {
                    idolAnnouncement.alpha = Mathf.Min(Mathf.Clamp01(t/.30f),Mathf.Clamp01((3.35f-t)/.65f));
                    float scale = reduceStoryMotion ? 1 : Mathf.Lerp(.94f,1,Mathf.SmoothStep(0,1,t/.40f));
                    idolAnnouncement.transform.localScale = Vector3.one * scale;
                    yield return null;
                }
                idolAnnouncement.gameObject.SetActive(false);
            }
            int gained = idol.Visits - shownIdolVisits;
            shownIdolVisits = idol.Visits;
            if (gained > 0) yield return boardActors.PulseIdolVisit(idol.Bearer.Space,gained,reduceStoryMotion);
        }
    }
}
