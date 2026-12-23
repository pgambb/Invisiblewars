using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
namespace InvisibleWars
{
    internal static class ScriptureReading
    {
        static Dictionary<string,List<string>> chapters;
        static void Load()
        {
            if(chapters!=null)return;
            var source=Resources.Load<TextAsset>("KJV");
            if(!source)throw new InvalidOperationException("Missing offline KJV text");
            var loaded=new Dictionary<string,List<string>>(StringComparer.OrdinalIgnoreCase);
            foreach(var line in source.text.Split('\n')){
                if(string.IsNullOrWhiteSpace(line))continue;
                var parts=line.TrimEnd('\r').Split(new[]{'\t'},4);
                string key=parts[0]+" "+parts[1];
                if(!loaded.TryGetValue(key,out var verses))loaded[key]=verses=new List<string>();
                if(int.Parse(parts[2])!=verses.Count+1)throw new InvalidOperationException("KJV verse sequence: "+key);
                verses.Add(parts[3]);
            }
            chapters=loaded;
        }
        internal static string Passage(string reference,bool includeReferences=true)
        {
            if(reference==BibleBookOrder.Reference)return string.Join("; ",BibleBookOrder.Books.Select((name,i)=>(i+1)+". "+name));
            Load();
            var result=new StringBuilder();
            foreach(var item in reference.Split(';')){
                var match=Regex.Match(item.Trim(),@"^(.+) (\d+):([\d,:\-]+)$");
                if(!match.Success)throw new FormatException("Unsupported Scripture reference: "+reference);
                string book=match.Groups[1].Value;
                if(book=="Psalm")book="Psalms";
                int chapter=int.Parse(match.Groups[2].Value);
                foreach(var span in match.Groups[3].Value.Split(',')){
                    var range=span.Split('-');
                    int first=int.Parse(range[0]),endChapter=chapter,last=first;
                    if(range.Length>1){
                        var end=range[1].Split(':');
                        if(end.Length==2)endChapter=int.Parse(end[0]);
                        last=int.Parse(end[end.Length-1]);
                    }
                    if(endChapter<chapter||first<1||last<1)throw new FormatException(reference);
                    for(int c=chapter;c<=endChapter;c++){
                        var verses=chapters[book+" "+c];
                        int start=c==chapter?first:1,stop=c==endChapter?last:verses.Count;
                        if(start>stop||stop>verses.Count)throw new FormatException(reference);
                        for(int v=start;v<=stop;v++){
                            if(result.Length>0)result.Append("\n\n");
                            if(includeReferences)result.Append(book).Append(' ').Append(c).Append(':').Append(v).Append("  ");
                            result.Append(verses[v-1]);
                        }
                    }
                }
            }
            return result.ToString();
        }
        internal static string Answer(BibleQuestion q)=>q.IsOrdered
            ?string.Join("; ",q.WordOrder.Select((id,i)=>(i+1)+". "+q.Choices.First(c=>c.Id==id).Text))
            :q.Choices.First(c=>c.Id==q.CorrectAnswerId).Text;
        // Highlight exact source substrings only; formatting never rewrites KJV wording.
        internal static string Review(BibleQuestion q)
        {
            if(q.Format==QuestionFormat.BookOrder)return "KJV Bible positions\n\n"+string.Join("\n",q.WordOrder.Select(id=>{var name=q.Choices.First(c=>c.Id==id).Text;return (Array.IndexOf(BibleBookOrder.Books,name)+1)+". "+name;}));
            string passage=Passage(q.ScriptureReference,false);
            var answers=q.IsOrdered
                ?q.WordOrder.Select(id=>q.Choices.First(c=>c.Id==id).Text)
                :new[]{Answer(q)};
            var marks=new bool[passage.Length];
            foreach(string answer in answers){
                string phrase=Regex.Replace(answer.Trim(),@"[\u2019']s$","").TrimEnd('.',',',';',':','!','?');
                if(phrase.Length==0||q.Format==QuestionFormat.TrueFalse)continue;
                foreach(Match m in Regex.Matches(passage,@"(?<!\w)"+Regex.Escape(phrase)+@"(?!\w)",RegexOptions.IgnoreCase))
                    for(int i=m.Index;i<m.Index+m.Length;i++)marks[i]=true;
            }
            // When the answer paraphrases a fact, the entire cited passage is its evidence.
            if(!marks.Any(x=>x))Array.Fill(marks,true);
            var result=new StringBuilder();
            for(int i=0;i<passage.Length;i++){
                if(marks[i]&&(i==0||!marks[i-1]))result.Append("<color=#E8C477>");
                result.Append(passage[i]);
                if(marks[i]&&(i==passage.Length-1||!marks[i+1]))result.Append("</color>");
            }
            return result.ToString();
        }
    }
}
