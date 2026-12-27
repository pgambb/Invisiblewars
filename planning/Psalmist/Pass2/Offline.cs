using System;
using System.IO;
using System.Text.Json;
namespace UnityEngine {
    public class ScriptableObject { public string name; public static T CreateInstance<T>() where T:new()=>new T(); public static implicit operator bool(ScriptableObject s)=>s!=null; }
    class CreateAssetMenuAttribute:Attribute { public string fileName,menuName; }
    class SerializeField:Attribute {}
    class TextAreaAttribute:Attribute {public TextAreaAttribute(int a=0,int b=0){}}
    class RangeAttribute:Attribute {public RangeAttribute(int a,int b){}}
    public class TextAsset { public string text; public static implicit operator bool(TextAsset a)=>a!=null; }
    static class Resources {
        public static T Load<T>(string key) where T:class {
            var baseDir="Invisible Wars/Assets/";
            foreach(var dir in new[]{"Content/Resources/","Resources/"}){
                var path=baseDir+dir+key+".json";
                if(File.Exists(path))return new TextAsset{text=File.ReadAllText(path)} as T;
            }
            throw new Exception("Missing "+key);
        }
    }
    static class JsonUtility {
        static readonly JsonSerializerOptions j=new(){IncludeFields=true};
        public static T FromJson<T>(string s)=>JsonSerializer.Deserialize<T>(s,j);
    }
    static class Random {
        [ThreadStatic] public static System.Random source;
        public static int Range(int lo,int hi)=>source.Next(lo,hi);
    }
}
