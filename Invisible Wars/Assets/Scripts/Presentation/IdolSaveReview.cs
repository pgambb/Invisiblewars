#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEngine;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private IEnumerator IdolSaveCheck()
        {
            string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../work/idol-save-test/IdolTest.json"));
            var save=JsonUtility.FromJson<CampaignCheckpoint>(File.ReadAllText(path));
            if(!save.TryRead(out var board,out var hero,out var items)||board!=BoardChapter.Genesis||!save.idolPlaytest)
                throw new Exception("Invalid idol reproduction checkpoint");
            save=JsonUtility.FromJson<CampaignCheckpoint>(JsonUtility.ToJson(save));
            save.TryRead(out board,out hero,out items);
            chapterEntry=EntryFromCheckpoint(save,hero,items);
            saveId=null;constructFighting=false;chapter=board;occupation=hero;encounterSeed=save.encounterSeed;
            occupationBackdrop?.SetActive(false);mainTitleMenu.SetActive(false);loadMenu.SetActive(false);
            ResetBoard();RestoreBoardRenderers();boardPanel.SetActive(true);
            if(!run.Idol.Standing||shownIdolDays!=4||mistStrength!=1||idolMist.GetFloat("_Strength")!=1)
                throw new Exception("Loaded test checkpoint did not raise visible idol");
            var audioFlag=typeof(PrototypeAudio).GetField("idolActive",BindingFlags.NonPublic|BindingFlags.Instance);
            if(!(bool)audioFlag.GetValue(prototypeAudio))throw new Exception("Idol music not enabled on load");
            var bearer=run.Idol.Bearer;bearer.RevealProfile();int level=bearer.Level;
            run.Idol.RaiseForPlaytest(run);
            if(level!=bearer.Level||run.Encounters.IdolBearer!=bearer)throw new Exception("Idol init not idempotent");
            for(int i=0;i<55;i++)yield return i==50?"idol-save-active":null;
            StartBattle(bearer);if(enemyIntroPanel.activeSelf)BeginBattle();
            for(int i=0;i<35;i++)yield return i==30?"idol-save-bearer":null;
            if(battleEnemyName!="Idol Bearer"||!run.Idol.Standing)throw new Exception("Idol encounter not reproducible");
            save.chapter=nameof(BoardChapter.Noah);
            if(EntryFromCheckpoint(save,hero,items).IdolPlaytest)throw new Exception("Test flag leaked beyond Genesis");
            save.chapter=nameof(BoardChapter.Genesis);save.idolPlaytest=false;
            if(EntryFromCheckpoint(save,hero,items).IdolPlaytest)throw new Exception("Normal save acquired test flag");
            if(new BoardRun(save.encounterSeed).Idol.Standing)throw new Exception("Normal board starts with idol");
            Debug.Log("PASS idol test checkpoint: JSON roundtrip, normal load mapping, active bearer, gray board, music, encounter, idempotence and ordinary-save isolation");
        }
    }
}
#endif
