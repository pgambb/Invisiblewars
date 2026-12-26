using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
#if UNITY_EDITOR
        // Test harnesses set this before scene Awake; player builds always use their own data folder.
        internal static string QuestionHistoryTestDirectory;
#endif
        private CampaignSaveStore saveStore;
        private CampaignSaveStore SaveStore => saveStore ??=
            new CampaignSaveStore(
#if UNITY_EDITOR
                QuestionHistoryTestDirectory ??
#endif
                Path.Combine(Application.persistentDataPath, "CampaignSaves"));
        private static bool resumeCheckpoint;
        private string saveId;
        private string saveName;
        private int encounterSeed;
        private bool checkpointAttempted;
        private TMP_InputField saveNameInput;
        private TMP_Text saveNameStatus;
        private Button loadGameButton;
        private Button newGameButton;
        private const string CopyrightNotice = "Copyright \u00A9 2026 Tinmandesign.";
        private RectTransform titleActions;
        private void DrawTitleActions(RectTransform main,bool preview)
        {
            main.GetComponent<Image>().color=Color.clear;
            ManuscriptButton Choice(string label,float y,Action run)
            {
                var button=InkButton(main,label,.15f,y,.85f,y+.435f,run);
                var text=AddText(label+" caption",(RectTransform)button.transform,new Vector2(.09f,.2f),new Vector2(.91f,.86f));
                text.text=label;
                text.fontSizeMax=35;
                text.fontStyle=FontStyles.Bold;
                text.alignment=TextAlignmentOptions.Center;
                text.raycastTarget=false;
                button.Bind(InkSprite("tab"),InkSprite("tab-selected"),text,null,null,null);
                if(preview)
                {
                    button.enabled=false;
                    button.image.raycastTarget=false;
                    button.Refresh(y>.4f);
                }
                return button;
            }
            var start=Choice("New game",.53f,OpenNameMenu);
            var resume=Choice("Load game",.045f,OpenLoadMenu);
            if(!preview){newGameButton=start;loadGameButton=resume;}
        }

        private GameObject mainTitleMenu;
        private GameObject nameMenu;
        private TMP_Text namedRunLabel;
        private GameObject loadMenu;
        private GameObject classMenu;
        private TMP_Text loadSummary;
        private TMP_Text loadStatus;
        private Button loadPrevious;
        private Button loadNext;
        private Button loadConfirm;
        private Button loadDelete;
        private GameObject deleteSaveMenu;
        private TMP_Text deleteSavePrompt;
        private Button deleteSaveCancel;
        private CampaignCheckpoint savePendingDeletion;
        private Button loadBack;
        private List<CampaignCheckpoint> savedCampaigns;
        private int selectedSave;

        private void CreateSaveControls(RectTransform titlePanel, RectTransform cover)
        {
            classMenu = titlePanel.gameObject;
            var startPage = new GameObject("Start page", typeof(RectTransform)).GetComponent<RectTransform>();
            startPage.SetParent(cover, false);
            startPage.anchorMin = Vector2.zero;
            startPage.anchorMax = Vector2.one;
            startPage.offsetMin = startPage.offsetMax = Vector2.zero;
            mainTitleMenu = startPage.gameObject;

            var beta = AddText("Beta version", startPage, new Vector2(.12f, .793f), new Vector2(.88f, .855f));
            beta.text = "Beta Version";
            beta.fontStyle = FontStyles.Bold;
            beta.fontSizeMax = 24f;
            beta.characterSpacing=6;
            beta.color = new Color32(254, 218, 143, 255);

            var copyright = AddText("Copyright", startPage, new Vector2(.025f, .015f), new Vector2(.60f, .08f));
            copyright.text = CopyrightNotice;
            copyright.alignment = TextAlignmentOptions.MidlineLeft;
            copyright.raycastTarget = false;
            var version = AddText("Release version", startPage, new Vector2(.76f, .015f), new Vector2(.975f, .08f));
            version.text = GameVersion.Current;
            version.alignment = TextAlignmentOptions.MidlineRight;
            version.fontSizeMax = 24f;
            version.raycastTarget = false;


            titleActions=AddPanel("Title menu",startPage,Vector2.zero,Vector2.one);
            DrawTitleActions(titleActions,false);
            var notePlate=AddPanel("Story and trivia note",startPage,new Vector2(.25f,.013f),new Vector2(.75f,.094f));
            notePlate.GetComponent<Image>().color = new Color32(7, 13, 29, 190);
            notePlate.GetComponent<Image>().raycastTarget = false;
            var note = AddText("Story and Bible sources", notePlate, new Vector2(0.055f, 0.1f), new Vector2(0.945f, 0.9f));
            note.fontSizeMax = 17f;
            note.color = RpgUi.Ivory;
            note.text = "The campaign story is a work of fiction.\nTrivia questions are based on the King James Version (KJV) of the Bible.";

            var prompt = AddPanel("Name your save", cover, new Vector2(0.25f, 0.24f), new Vector2(0.75f, 0.68f));
            nameMenu = prompt.gameObject;
            var nameHeading = AddText("Name heading", prompt, new Vector2(0.08f, 0.75f), new Vector2(0.92f, 0.93f));
            nameHeading.text = "Name your save";
            nameHeading.fontStyle = FontStyles.Bold;
            var inputFrame = AddPanel("Save name field", prompt, new Vector2(0.10f, 0.49f), new Vector2(0.90f, 0.72f));
            inputFrame.GetComponent<Image>().color = new Color32(55, 44, 35, 255);
            var viewport = AddPanel("Text viewport", inputFrame, new Vector2(0.04f, 0f), new Vector2(0.96f, 1f));
            viewport.GetComponent<Image>().enabled = false;
            viewport.gameObject.AddComponent<RectMask2D>();

            var text = AddSaveInputText("Name text", viewport);
            var placeholder = AddSaveInputText("Name placeholder", viewport);
            placeholder.color = RpgUi.Muted;
            placeholder.text = "Save name";
            saveNameInput = inputFrame.gameObject.AddComponent<TMP_InputField>();
            saveNameInput.targetGraphic = inputFrame.GetComponent<Image>();
            saveNameInput.textViewport = viewport;
            saveNameInput.textComponent = text;
            saveNameInput.placeholder = placeholder;
            saveNameInput.characterLimit = CampaignSaveStore.MaxNameLength;
            saveNameInput.lineType = TMP_InputField.LineType.SingleLine;

            saveNameStatus = AddText("Save name status", prompt, new Vector2(0.10f, 0.30f), new Vector2(0.90f, 0.46f));
            saveNameStatus.fontSizeMax = 20f;
            saveNameStatus.color = new Color32(255, 197, 134, 255);
            saveNameInput.onValueChanged.AddListener(_ => saveNameStatus.text = string.Empty);
            saveNameInput.onSubmit.AddListener(_ => ConfirmSaveName());
            AddButton("Cancel", prompt, 0.10f, 0.36f, ShowTitleMenu, 0.08f, 0.26f);
            AddButton("Choose class", prompt, 0.42f, 0.90f, ConfirmSaveName, 0.08f, 0.26f);
            AddButton("Back", titlePanel, 0.05f, 0.25f, OpenNameMenu, 0.04f, 0.15f);
            namedRunLabel = AddText("New save name", titlePanel, new Vector2(0.27f, 0.04f), new Vector2(0.59f, 0.15f));
            namedRunLabel.richText = false;
            nameMenu.SetActive(false);

            var overlay = AddPanel("Load Game Menu", cover, Vector2.zero, Vector2.one);
            overlay.GetComponent<Image>().color = new Color32(17, 12, 10, 225);
            loadMenu = overlay.gameObject;
            var panel = AddPanel("Saved campaigns", overlay, new Vector2(0.20f, 0.20f), new Vector2(0.80f, 0.80f));
            var heading = AddText("Load heading", panel, new Vector2(0.08f, 0.78f), new Vector2(0.92f, 0.95f));
            heading.text = "Load game";
            heading.fontStyle = FontStyles.Bold;
            loadSummary = AddText("Saved campaign details", panel, new Vector2(0.08f, 0.41f), new Vector2(0.92f, 0.77f));
            loadSummary.richText = false;
            loadStatus = AddText("Load notice", panel, new Vector2(0.08f, 0.29f), new Vector2(0.92f, 0.40f));
            loadStatus.fontSizeMax = 18f;
            loadPrevious = AddButton("Previous", panel, 0.08f, 0.32f, () => ChangeSave(-1), 0.18f, 0.28f);
            loadNext = AddButton("Next", panel, 0.68f, 0.92f, () => ChangeSave(1), 0.18f, 0.28f);
            loadBack = AddButton("Back", panel, 0.08f, 0.32f, CloseLoadMenu, 0.05f, 0.15f);
            loadConfirm = AddButton("Load board", panel, 0.65f, 0.92f, LoadSelectedSave, 0.05f, 0.15f);
            loadDelete = AddButton("Delete save", panel, 0.37f, 0.62f, AskToDeleteSave, 0.05f, 0.15f);
            loadMenu.SetActive(false);

            var confirm = AddPanel("Delete save confirmation", cover, new Vector2(0.25f, 0.30f), new Vector2(0.75f, 0.70f));
            deleteSaveMenu = confirm.gameObject;
            deleteSavePrompt = AddText("Delete save prompt", confirm, new Vector2(0.06f, 0.34f), new Vector2(0.94f, 0.93f));
            deleteSavePrompt.richText = false;
            deleteSaveCancel = AddButton("Cancel", confirm, 0.08f, 0.46f, CancelDeleteSave, 0.08f, 0.27f);
            var confirmDelete = AddButton("Delete permanently", confirm, 0.54f, 0.92f, DeleteSelectedSave, 0.08f, 0.27f);
            confirmDelete.GetComponent<Image>().color = new Color32(121, 59, 62, 255);
            deleteSaveMenu.SetActive(false);
        }

        private TMP_Text AddSaveInputText(string label, RectTransform viewport)
        {
            var text = AddText(label, viewport, Vector2.zero, Vector2.one);
            text.enableAutoSizing = false;
            text.fontSize = 18f;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.alignment = TextAlignmentOptions.MidlineLeft;
            text.richText = false;
            return text;
        }

        private void ShowTitleMenu()
        {
            classMenu.SetActive(false);
            nameMenu.SetActive(false);
            mainTitleMenu.SetActive(true);
            PlaceCombatFrame(titleActions,LayoutPart.TitleMenu);
            EventSystem.current?.SetSelectedGameObject(newGameButton.gameObject);
        }

        private void OpenNameMenu()
        {
            mainTitleMenu.SetActive(false);
            classMenu.SetActive(false);
            nameMenu.SetActive(true);
            saveNameStatus.text = "Enter a unique name for this adventure.";
            EventSystem.current?.SetSelectedGameObject(saveNameInput.gameObject);
            saveNameInput.ActivateInputField();
        }

        private void ConfirmSaveName()
        {
            if (!nameMenu.activeSelf || !NameNewCampaign())
                return;
            nameMenu.SetActive(false);
            classMenu.SetActive(true);
            namedRunLabel.text = saveName;
            classPreview = ClassPreview.Actions;
            PreviewOccupation(previewOccupation);
            EventSystem.current?.SetSelectedGameObject(occupationChoices[(int)previewOccupation].gameObject);
        }

        private bool NameNewCampaign()
        {
            var saves = ReadSaves(out _, out bool inaccessible);
            if (inaccessible)
            {
                saveNameStatus.text = "Couldn't open saves.";
                return false;
            }

            string name = saveNameInput.text.Trim();
            bool Exists(string candidate) =>
                saves.Exists(save => string.Equals(save.name, candidate, StringComparison.OrdinalIgnoreCase));

            if (name.Length == 0)
            {
                saveNameStatus.text = "Enter a save name.";
                return false;
            }
            else if (Exists(name))
            {
                saveNameStatus.text = "That name already has a save.";
                return false;
            }
            saveId = Guid.NewGuid().ToString("N");
            saveName = name;
            return true;
        }

        private List<CampaignCheckpoint> ReadSaves(out bool skippedFiles, out bool inaccessible)
        {
            inaccessible = false;
            try
            {
                return SaveStore.List(out skippedFiles);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Could not list campaign saves: {exception.Message}");
                inaccessible = true;
                skippedFiles = false;
                return new List<CampaignCheckpoint>();
            }
        }

        private void OpenLoadMenu()
        {
            savedCampaigns = ReadSaves(out bool skippedFiles, out bool inaccessible);
            loadStatus.text = inaccessible ? "Couldn't open local saves."
                : skippedFiles ? "Some saves couldn't be read." : string.Empty;
            selectedSave = 0;
            mainTitleMenu.SetActive(false);
            loadMenu.SetActive(true);
            ChangeSave(0);
            EventSystem.current?.SetSelectedGameObject((loadConfirm.interactable ? loadConfirm : loadBack).gameObject);
        }

        private void ChangeSave(int offset)
        {
            int count = savedCampaigns.Count;
            selectedSave = Mathf.Clamp(selectedSave + offset, 0, Mathf.Max(0, count - 1));
            loadPrevious.interactable = selectedSave > 0;
            loadNext.interactable = selectedSave + 1 < count;
            loadConfirm.interactable = loadDelete.interactable = count > 0;
            if (count == 0)
            {
                loadSummary.text = "No saved campaigns found.";
                return;
            }

            var save = savedCampaigns[selectedSave];
            save.TryRead(out BoardChapter board, out HeroOccupation hero, out _);
            loadSummary.text = $"{save.name}\n{ChapterDisplayName(board)}\n" +
                $"{HeroOccupations.Name(hero)}  ·  HP {save.health}  ·  Score {save.score:N0}\n{selectedSave + 1} of {count}";
        }

        private void AskToDeleteSave()
        {
            if (!loadMenu.activeSelf || savedCampaigns.Count == 0)
                return;
            savePendingDeletion = savedCampaigns[selectedSave];
            deleteSavePrompt.text = $"Delete the save \"{savePendingDeletion.name}\"?\nThis permanently removes the campaign checkpoint.";
            loadMenu.SetActive(false);
            deleteSaveMenu.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(deleteSaveCancel.gameObject);
        }

        private void CancelDeleteSave()
        {
            savePendingDeletion = null;
            deleteSaveMenu.SetActive(false);
            loadMenu.SetActive(true);
            EventSystem.current?.SetSelectedGameObject((loadDelete.interactable ? loadDelete : loadBack).gameObject);
        }

        private void DeleteSelectedSave()
        {
            if (!deleteSaveMenu.activeSelf || savePendingDeletion == null)
                return;
            var save = savePendingDeletion;
            try
            {
                SaveStore.Delete(save.id);
                savedCampaigns.Remove(save);
                loadStatus.text = "Save deleted.";
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Could not delete campaign save: {exception.Message}");
                loadStatus.text = "Couldn't delete the save.";
            }
            ChangeSave(0);
            CancelDeleteSave();
        }

        private void CloseLoadMenu()
        {
            loadMenu.SetActive(false);
            mainTitleMenu.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(loadGameButton.gameObject);
        }

        private static string ChapterScene(BoardChapter board) => board switch
        {
            BoardChapter.Noah => "NoahValley",
            BoardChapter.Abraham => "AbrahamWilderness",
            BoardChapter.Jacob => "JacobNight",
            BoardChapter.Joseph => "JosephCanaan",
            BoardChapter.Wilderness => "WildernessPursuit",
            BoardChapter.Moses => "MosesExodus",
            _ => "GeneratedBoardPrototype"
        };

        private static string ChapterDisplayName(BoardChapter board) => board switch
        {
            BoardChapter.Wilderness => "Forty Years in the Wilderness",
            BoardChapter.Noah => "Noah’s Valley",
            BoardChapter.Abraham => "Abraham — The Stolen Voice",
            BoardChapter.Jacob => "Jacob — The False Charge",
            BoardChapter.Joseph => "Joseph — A Father's Last Hope",
            BoardChapter.Moses => "Moses — Through the Sea",
            _ => "Genesis Wilderness"
        };

        private void LoadSelectedSave()
        {
            if (!loadMenu.activeSelf || savedCampaigns.Count == 0)
                return;
            var save = savedCampaigns[selectedSave];
            if (!save.TryRead(out BoardChapter board, out HeroOccupation hero, out TreasureInventory inventory))
                return;

            // Loading a board-start checkpoint abandons the last attempt, even after a crash.
            bool reset = save.ResetAttemptQuestions();
            if (save.SupplyLegacyStart(board, hero, inventory) || reset)
            {
                try { SaveStore.Write(save); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    Debug.LogWarning($"Could not update checkpoint: {ex.Message}");
                    OpenLoadMenu();
                    loadStatus.text = "Couldn't update this save. Check disk space and folder access, then try again.";
                    return;
                }
            }
            nextChapterEntry = EntryFromCheckpoint(save,hero,inventory);
            resumeCheckpoint = true;
            loadConfirm.interactable = false;
            SceneManager.LoadScene(ChapterScene(board));
        }

        private static ChapterEntry EntryFromCheckpoint(CampaignCheckpoint save,HeroOccupation hero,TreasureInventory inventory)
        {
            return new ChapterEntry
            {
                FirstAdvancedSkill = (AdvancedSkill)save.firstAdvancedSkill,
                Angels = save.angels,
                SpiritGift = (SpiritGift)save.spiritGift,
                Occupation = hero,
                Health = save.health,
                Faith = save.faith,
                Score = save.score,
                LootProgress = save.lootProgress,
                Inventory = inventory,
                UsedQuestions = new HashSet<string>(save.usedQuestions, StringComparer.Ordinal),
                QuestionHistory = save.questionHistory,
                Prayer = save.prayer,
                SaveId = save.id,
                SaveName = save.name,
                EncounterSeed = save.encounterSeed,
                IdolPlaytest = save.idolPlaytest && save.chapter == nameof(BoardChapter.Genesis),
                FaithBlessing = save.faithBlessing,
                LeadershipVictories = save.leadershipVictories,
                HipInjury = save.hipInjury,
                JosephProgress = save.josephDialogue,
                Gear = new HeroGear(save.weaponUpgrade, save.armorUpgrade, save.lastUpgradeLevel, save.knightLoadout, save.gearStorage)
            };
        }

        private void SaveBoardStart()
        {
            if (checkpointAttempted || saveId == null)
                return;
            checkpointAttempted = true;
            WriteBoardCheckpoint();
        }

        private void WriteBoardCheckpoint(bool finalJosephCheckpoint = false)
        {
            var save = new CampaignCheckpoint
            {
                version = CampaignCheckpoint.CurrentVersion,
                genesisSupplied = true,
                defeatHistoryTracked = true,
                prayer = prayer,
                id = saveId,
                name = saveName,
                chapter = chapter.ToString(),
                occupation = occupation.ToString(),
                health = warriorHealth,
                faith = warriorFaith,
                faithBlessing = faithBlessing,
                leadershipVictories = leadershipVictories.ToArray(),
                hipInjury = hipInjury,
                score = run.Score,
                expandedPouch = treasures.Expanded,
                lastConsumedTreasure = treasures.LastConsumed?.ToString(),
                lootProgress = campaignLoot.Progress,
                encounterSeed = encounterSeed,
                idolPlaytest = chapter == BoardChapter.Genesis && chapterEntry?.IdolPlaytest == true,
                savedUtcTicks = DateTime.UtcNow.Ticks,
                usedQuestions = chapterEntry?.UsedQuestions?.ToArray() ?? System.Array.Empty<string>(),
                questionHistory = questionHistory.ToArray(),
                knightLoadout = gear.Loadout,
                gearStorage = gear.Storage,
                weaponUpgrade = gear.Weapon,
                armorUpgrade = gear.Armor,
                lastUpgradeLevel = gear.LastUpgradeLevel,
                firstAdvancedSkill = (int)firstAdvancedSkill,
                angels = AngelCheckpoint.Capture(run.Angels),
                spiritGift = (int)spiritGift,
                josephDialogue = chapter == BoardChapter.Joseph ? josephProgress : null,
                inventory = TreasureInventory.Pool.Where(item => treasures.Count(item) > 0)
                    .Select(item => new CampaignCheckpoint.ItemStack { item = item.ToString(), count = treasures.Count(item), backpack = treasures.InBackpack(item) })
                    .ToArray()
            };

            try
            {
                SaveStore.Write(save);
                if (!finalJosephCheckpoint)
                    message.text = "Saved at board start · Roll the die to begin.";
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Could not write campaign save: {exception.Message}");
                if (!finalJosephCheckpoint)
                    message.text = "Couldn’t save at this board’s start. Roll the die to begin.";
            }
        }
    }
}
