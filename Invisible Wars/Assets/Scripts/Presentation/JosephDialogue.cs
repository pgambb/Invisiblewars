using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace InvisibleWars
{
    [Serializable]
    internal sealed class JosephDialogueProgress
    {
        public string[] rescued = Array.Empty<string>();
        public string[] corrected = Array.Empty<string>();
        public string[] heard = Array.Empty<string>();
        public bool evidence;
        public bool revealed;

        internal bool AddRescue(string id) => Add(ref rescued, id);
        internal bool AddCorrection(string id) => Add(ref corrected, id);
        internal bool AddHeard(string id) => Add(ref heard, id);
        internal bool Rescued(string id) => rescued?.Contains(id) == true;
        internal bool Corrected(string id) => corrected?.Contains(id) == true;

        private static bool Add(ref string[] values, string id)
        {
            values ??= Array.Empty<string>();
            if (Array.IndexOf(values, id) >= 0)
                return false;
            Array.Resize(ref values, values.Length + 1);
            values[^1] = id;
            return true;
        }
    }

    public sealed partial class BoardPrototypeController
    {
        [Serializable]
        private sealed class JosephNpc
        {
            public string id, space, name;
            public bool possessed;
            public string[] before, rescued, after;
            public string repeatBefore, repeatRescued, repeatAfter;
        }

        [Serializable]
        private sealed class JosephNpcBank
        {
            public JosephNpc[] people;
            public string[] attacker, freed;
        }

        private JosephDialogueProgress josephProgress;
        private JosephNpcBank josephNpcBank;
        private readonly Dictionary<BoardSpace, JosephNpc> josephPeople = new();
        private GameObject josephDialogue;
        private TMP_Text josephDialogueName, josephDialogueText;
        private Button josephTalk, josephDialogueAdvance;
        private readonly List<(string Name, string Text)> josephPages = new();
        private int josephDialogueIndex;
        private Action josephDialogueDone;

        private void CreateJosephDialogue(Transform screen, RectTransform dock)
        {
            if (chapter != BoardChapter.Joseph)
                return;
            var asset = Resources.Load<TextAsset>("Story/JosephDialogue");
            josephNpcBank = asset == null ? new JosephNpcBank() : JsonUtility.FromJson<JosephNpcBank>(asset.text);
            foreach (var npc in josephNpcBank?.people ?? Array.Empty<JosephNpc>())
                if (Enum.TryParse(npc.space, out BoardSpace location))
                    josephPeople.Add(location, npc);

            josephTalk = AddButton("Talk", dock, .705f, .82f, TalkToJosephNpc, 1.08f, 1.43f);
            josephTalk.gameObject.SetActive(false);
            var shield = AddPanel("Household conversation backdrop", screen, Vector2.zero, Vector2.one);
            shield.GetComponent<Image>().color = new Color32(20, 15, 13, 92);
            var panel = AddPanel("Household conversation", shield, new Vector2(.15f, .17f), new Vector2(.85f, .46f));
            RpgUi.Frame(panel, RpgUi.Gold);
            josephDialogueName = AddText("Speaker", panel, new Vector2(.07f, .72f), new Vector2(.93f, .96f));
            josephDialogueName.color = RpgUi.Gold;
            josephDialogueName.alignment = TextAlignmentOptions.MidlineLeft;
            josephDialogueName.fontSizeMax = 22f;
            josephDialogueText = AddText("Conversation", panel, new Vector2(.07f, .28f), new Vector2(.93f, .72f));
            josephDialogueText.alignment = TextAlignmentOptions.MidlineLeft;
            josephDialogueAdvance = AddButton("Continue", panel, .68f, .93f, AdvanceJosephDialogue, .055f, .24f);
            josephDialogue = shield.gameObject;
            josephDialogue.SetActive(false);
        }

        private void RestoreJosephDialogue()
        {
            if (chapter != BoardChapter.Joseph)
                return;
            josephProgress ??= chapterEntry?.JosephProgress ?? new JosephDialogueProgress();
            foreach (var encounter in run.Encounters.All)
                if (josephPeople.TryGetValue(encounter.Origin, out var npc) && npc.possessed &&
                    josephProgress.Rescued(npc.id))
                {
                    encounter.Defeat();
                    encounter.Rewarded = true;
                }
        }

        private void UpdateJosephTalk()
        {
            if (josephTalk != null)
                josephTalk.gameObject.SetActive(!moving && run.CanRoll && JosephPersonHere(out _));
        }

        private bool JosephPersonHere(out JosephNpc npc)
        {
            if (josephPeople.TryGetValue(run.Position, out npc) && run.Encounters.At(run.Position) == null)
                return !npc.possessed || josephProgress?.Rescued(npc.id) == true;
            return false;
        }

        private void TalkToJosephNpc()
        {
            if (!MenuIsOpen && !moving && run.CanRoll && JosephPersonHere(out var npc))
                ShowJosephPerson(npc, true, () => ResumeBoard("You return to the road."));
        }

        private bool TryJosephConversation()
        {
            if (!run.LandedExactly || !JosephPersonHere(out var npc))
                return false;
            return ShowJosephPerson(npc, false, () =>
            {
                if (run.Position == BoardSpace.Inn)
                    PromptEdenInn();
                else
                    ResumeBoard("You return to the road.");
            });
        }

        private bool ShowJosephPerson(JosephNpc npc, bool repeat, Action done)
        {
            if (!npc.possessed && josephProgress.evidence)
                josephProgress.AddCorrection(npc.id);
            bool corrected = npc.possessed ? josephProgress.Rescued(npc.id) : josephProgress.Corrected(npc.id);
            string stage = josephProgress.revealed ? "returned" : corrected ? "corrected" : "before";
            var lines = josephProgress.revealed ? npc.after : corrected ? npc.rescued : npc.before;
            if (lines == null || lines.Length == 0)
                return false;
            bool first = josephProgress.AddHeard(npc.id + "." + stage);
            if (!first && !repeat)
                return false;
            var followUp = josephProgress.revealed ? npc.repeatAfter : corrected ? npc.repeatRescued : npc.repeatBefore;
            if (!first && !string.IsNullOrWhiteSpace(followUp))
                lines = new[] { followUp };
            SaveJosephDialogue();
            ShowJosephPages(lines.Select(text => (npc.name, text)), done);
            return true;
        }

        private void ShowJosephPages(IEnumerable<(string Name, string Text)> pages, Action done)
        {
            josephPages.Clear();
            josephPages.AddRange(pages);
            if (josephPages.Count == 0)
            {
                done();
                return;
            }
            josephDialogueIndex = 0;
            josephDialogueDone = done;
            boardPanel.SetActive(false);
            josephDialogue.SetActive(true);
            UpdateJosephPage();
            EventSystem.current?.SetSelectedGameObject(josephDialogueAdvance.gameObject);
        }

        private void UpdateJosephPage()
        {
            var (speaker, speech) = josephPages[josephDialogueIndex];
            josephDialogueName.text = speaker;
            josephDialogueText.text = speech;
        }

        private void AdvanceJosephDialogue()
        {
            if (MenuIsOpen || !josephDialogue.activeSelf)
                return;
            if (++josephDialogueIndex < josephPages.Count)
            {
                UpdateJosephPage();
                return;
            }
            josephDialogue.SetActive(false);
            var done = josephDialogueDone;
            josephDialogueDone = null;
            done?.Invoke();
        }

        private string JosephAttackerLine(BoardEncounter encounter)
        {
            if (chapter != BoardChapter.Joseph || encounter == null)
                return null;
            var lines = josephPeople.TryGetValue(encounter.Origin, out var npc) && npc.possessed ? npc.before : josephNpcBank?.attacker;
            return lines is { Length: > 0 } ? lines[Random.Range(0, lines.Length)] : null;
        }

        private string JosephFreedLine(BoardEncounter encounter)
        {
            if (chapter != BoardChapter.Joseph || encounter == null)
                return null;
            var lines = josephPeople.TryGetValue(encounter.Origin, out var npc) && npc.possessed ? npc.rescued : josephNpcBank?.freed;
            return lines is { Length: > 0 } ? lines[Random.Range(0, lines.Length)] : null;
        }

        private void RecordJosephRescue(BoardEncounter encounter)
        {
            if (chapter != BoardChapter.Joseph || encounter == null)
                return;
            josephProgress.evidence = true;
            if (josephPeople.TryGetValue(encounter.Origin, out var npc) && npc.possessed)
                josephProgress.AddRescue(npc.id);
            SaveJosephDialogue();
        }

        private void SaveJosephDialogue()
        {
            if (chapter != BoardChapter.Joseph || saveId == null)
                return;
            try
            {
                SaveStore.UpdateJosephDialogue(saveId, josephProgress);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
            {
                Debug.LogWarning($"Could not save Canaan dialogue progress. {error.Message}");
            }
        }

        private void FinishJosephRevelation()
        {
            josephProgress.revealed = true;
            josephProgress.evidence = true;
            if (battle != null)
            {
                warriorHealth = battle.WarriorHealth;
                warriorFaith = battle.Faith;
                battle = null;
            }
            WriteBoardCheckpoint(finalJosephCheckpoint: true);
            ShowJosephHousehold();
        }

        private void ShowJosephHousehold()
        {
            RestoreBoardRenderers();
            ShowJosephPages(josephPeople.Values
                .Where(npc => (!npc.possessed || josephProgress.Rescued(npc.id)) && npc.after is { Length: > 0 })
                .Select(npc => (npc.name, (josephProgress.AddHeard(npc.id + ".returned") || string.IsNullOrWhiteSpace(npc.repeatAfter))
                    ? npc.after[0] : npc.repeatAfter)), () =>
                {
                    SaveJosephDialogue();
                    HideBoardRenderers();
                    StartWaystation();
                });
            SaveJosephDialogue();
        }
    }
}
