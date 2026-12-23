#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEngine;
namespace InvisibleWars
{
    public static class ScriptureReadingQA
    {
        public static void Run()
        {
            var cards=Resources.LoadAll<BibleQuestionBank>(string.Empty).SelectMany(b=>b.GetReviewedQuestions()).GroupBy(q=>q.Id).Select(g=>g.First()).ToArray();
            foreach(var q in cards){
                if(q.Format==QuestionFormat.BookOrder){if(!BibleBookOrder.Valid(q))throw new Exception("Invalid book order: "+q.Id);continue;}
                var passage=ScriptureReading.Passage(q.ScriptureReference);
                var reading=ScriptureReading.Review(q);
                if(string.IsNullOrWhiteSpace(passage)||System.Text.RegularExpressions.Regex.Replace(reading,@"<[^>]+>","")!=ScriptureReading.Passage(q.ScriptureReference,false))
                    throw new Exception("Incomplete reading: "+q.Id);
            }
            if(!ScriptureReading.Passage("Psalms 104:5-6").Contains("Who laid the foundations of the earth"))throw new Exception("Reported Psalm passage");
            if(!ScriptureReading.Passage("Genesis 1:31-2:2; Psalm 104:5,6").Contains("Genesis 2:2"))throw new Exception("Cross chapter / split citation");
            Debug.Log("PASS offline KJV passages, unaltered highlighted readings for "+cards.Length+" reviewed cards, including all verse-completion keys");
        }
    }
}
#endif
