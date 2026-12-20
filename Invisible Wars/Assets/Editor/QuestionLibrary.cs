using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace InvisibleWars.Editor
{
    // The editor exchanges plain data with the library. Players never load SQL drivers.
    public static class QuestionLibrary
    {
        [Serializable] class Choice { public string id, text; }
        [Serializable] class Card
        {
            public string id, prompt, correctAnswerId, scriptureReference, translation, explanation;
            public int difficulty, format, review;
            public Choice[] choices;
            public string[] wordOrder;
        }
        [Serializable] class Bank { public string name; public string[] ids; }
        [Serializable] class Group { public string identity; public string[] questionIds; }
        [Serializable] class Library { public Card[] cards; public Bank[] banks; public Group[] groups; }

        static string Work => Path.GetFullPath(Path.Combine(Application.dataPath,"../../work/question-library"));
        static string Catalog => "Assets/Content/Resources/QuestionRepeatGroups.json";
        static BibleQuestionBank[] Banks() => Resources.LoadAll<BibleQuestionBank>("")
            .OrderBy(b=>b.name,StringComparer.Ordinal).ToArray();

        static BibleQuestion[] Members(BibleQuestionBank bank)
        {
            var list = new SerializedObject(bank).FindProperty("questions");
            return Enumerable.Range(0,list.arraySize).Select(i=>
                (BibleQuestion)list.GetArrayElementAtIndex(i).objectReferenceValue).ToArray();
        }

        static Dictionary<string,BibleQuestion> Assets(BibleQuestionBank[] banks) =>
            AssetDatabase.FindAssets("t:BibleQuestion",new[]{"Assets/Content/Questions"})
                .Select(AssetDatabase.GUIDToAssetPath)
                .Concat(banks.Select(AssetDatabase.GetAssetPath)).Distinct()
                .SelectMany(path=>AssetDatabase.LoadAllAssetsAtPath(path).OfType<BibleQuestion>())
                .Concat(banks.SelectMany(Members)).Distinct().ToDictionary(q=>q.Id);

        static Card Data(BibleQuestion q) => JsonUtility.FromJson<Card>(JsonUtility.ToJson(q));

        [MenuItem("Invisible Wars/Question library/Snapshot current banks")]
        public static void Snapshot()
        {
            var banks = Banks();
            var library = JsonUtility.FromJson<Library>(File.ReadAllText(Catalog));
            library.cards = Assets(banks).Values.Where(q=>q.Review==QuestionReview.Reviewed)
                .OrderBy(q=>q.Id,StringComparer.Ordinal).Select(Data).ToArray();
            library.banks = banks.Select(b=>new Bank { name=b.name,
                ids=b.GetReviewedQuestions().Select(q=>q.Id).ToArray() }).ToArray();
            Directory.CreateDirectory(Work);
            File.WriteAllText(Path.Combine(Work,"unity.json"),JsonUtility.ToJson(library,true));
            Debug.Log($"Question library snapshot: {library.cards.Length} reviewed, {banks.Length} banks");
        }
        [Serializable] class RepeatFile { public Group[] groups; }
        static void Require(bool ok,string reason)
        {
            if (!ok) throw new InvalidDataException(reason);
        }

        static string Canonical(Library data)
        {
            data.groups=data.groups.OrderBy(g=>g.identity,StringComparer.Ordinal).ToArray();
            data.cards=data.cards.OrderBy(c=>c.id,StringComparer.Ordinal).ToArray();
            data.banks=data.banks.OrderBy(b=>b.name,StringComparer.Ordinal).ToArray();
            return JsonUtility.ToJson(data);
        }

        [MenuItem("Invisible Wars/Question library/Apply approved SQL export")]
        public static void ApplyExport()
        {
            Require(!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling,
                "Wait for compilation and leave Play Mode before importing.");
            var path=Path.Combine(Work,"staged.json");
            Require(File.Exists(path),"First use Check and export in Question Manager.");
            var staged=JsonUtility.FromJson<Package>(File.ReadAllText(path));
            var banks=Banks();
            Require(!banks.Any(b=>EditorUtility.IsDirty(b)) && !Assets(banks).Values.Any(q=>EditorUtility.IsDirty(q)),
                "There are unsaved bank or question changes. Review those before importing.");
            Snapshot();
            string current=File.ReadAllText(Path.Combine(Work,"unity.json"));
            string before=Canonical(JsonUtility.FromJson<Library>(current));
            string target=Canonical(staged.approved);
            Require(before==target || before==Canonical(staged.baseline),
                "Local question assets have changed. Review unity.json against the last SQL release.");
            if (before!=target)
            {
                if (!EditorUtility.DisplayDialog("Question Library",
                    $"Apply {staged.approved.cards.Length} approved cards to {banks.Length} banks? This saves question assets.",
                    "Apply approved cards","Cancel")) return;
                File.WriteAllText(Path.Combine(Work,"before.json"),current);
                Apply(staged.approved);
            }
            Verify();
            Require(Canonical(JsonUtility.FromJson<Library>(File.ReadAllText(Path.Combine(Work,"unity.json"))))==target,
                "Unity does not match the staged export. Inspect before.json and unity.json.");
            File.WriteAllText(Path.Combine(Work,"applied.json"),JsonUtility.ToJson(staged));
            Debug.Log("Approved SQL export verified. The next SQL export will record any new release.");
        }

        [Serializable] class Package { public Library baseline, approved; }
        public static void Verify()
        {
            QuestionHistoryQA.Audit();
            Snapshot();
        }

        public static void Publish()
        {
            Apply(JsonUtility.FromJson<Library>(File.ReadAllText(Path.Combine(Work,"approved.json"))));
        }

        static void Apply(Library approved)
        {
            var banks = Banks();
            var assets = Assets(banks);
            var target = approved.cards.ToDictionary(q=>q.id);
            var membership = approved.banks.ToDictionary(b=>b.name);
            Require(banks.Select(b=>b.name).ToHashSet().SetEquals(membership.Keys),"Unexpected bank names");
            Require(approved.cards.Length>0 && approved.cards.All(q=>q.review==1),"Approved cards required");
            Require(approved.banks.All(b=>b.ids.Length>0 && b.ids.All(target.ContainsKey)), "Missing card in bank");
            foreach (var card in approved.cards)
            {
                var check = ScriptableObject.CreateInstance<BibleQuestion>();
                try
                {
                    JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(card), check);
                    new TriviaAttempt(check,30);
                    Require(JsonUtility.ToJson(Data(check))==JsonUtility.ToJson(card),"Invalid card "+card.id);
                }
                finally { UnityEngine.Object.DestroyImmediate(check); }
            }

            // Save only changed objects. Keep GUIDs and embedded local file IDs.
            int changes=0;
            var dirty = new List<UnityEngine.Object>();
            foreach (var card in approved.cards)
            {
                bool create = !assets.TryGetValue(card.id, out var asset);
                if (!create && JsonUtility.ToJson(Data(asset))==JsonUtility.ToJson(card)) continue;
                if (create) asset=ScriptableObject.CreateInstance<BibleQuestion>();
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(card),asset);
                if (create)
                {
                    string filename = System.Text.RegularExpressions.Regex.Replace(card.id,"[^a-zA-Z0-9_-]","-");
                    string path = AssetDatabase.GenerateUniqueAssetPath("Assets/Content/Questions/"+filename+".asset");
                    AssetDatabase.CreateAsset(asset,path);
                    assets.Add(card.id,asset);
                }
                EditorUtility.SetDirty(asset);
                dirty.Add(asset);
                changes++;
            }
            foreach (var pair in assets)
            {
                if (target.ContainsKey(pair.Key) || pair.Value.Review==QuestionReview.Draft) continue;
                var fields=new SerializedObject(pair.Value);
                fields.FindProperty("review").intValue=(int)QuestionReview.Draft;
                fields.ApplyModifiedPropertiesWithoutUndo();
                dirty.Add(pair.Value);
                changes++;
            }
            foreach (var bank in banks)
            {
                var list=membership[bank.name].ids.Select(id=>assets[id]).ToArray();
                if (Members(bank).SequenceEqual(list)) continue;
                var fields=new SerializedObject(bank);
                var questions=fields.FindProperty("questions");
                questions.arraySize=list.Length;
                for(int i=0;i<list.Length;i++) questions.GetArrayElementAtIndex(i).objectReferenceValue=list[i];
                fields.ApplyModifiedPropertiesWithoutUndo();
                dirty.Add(bank);
                changes++;
            }
            foreach (var item in dirty) AssetDatabase.SaveAssetIfDirty(item);
            var current=JsonUtility.FromJson<RepeatFile>(File.ReadAllText(Catalog));
            current.groups=current.groups.OrderBy(x=>x.identity,StringComparer.Ordinal).ToArray();
            var desired=new RepeatFile { groups=approved.groups };
            if(JsonUtility.ToJson(current)!=JsonUtility.ToJson(desired))
            {
                File.WriteAllText(Catalog,JsonUtility.ToJson(desired,true));
                AssetDatabase.ImportAsset(Catalog,ImportAssetOptions.ForceSynchronousImport);
                changes++;
            }
            Snapshot();
            Debug.Log($"Question library published {approved.cards.Length} approved cards. Changed objects: {changes}");
        }
    }
}

