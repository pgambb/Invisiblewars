using UnityEngine;

namespace InvisibleWars
{
    public static class GameVersion
    {
        public static string Current
        {
            get
            {
                var asset = Resources.Load<TextAsset>("BuildVersion");
                return Format(asset == null ? null : asset.text, Application.version);
            }
        }

        public static string Format(string text, string fallback)
        {
            var lines = (text ?? "").Replace("\r", "").Split('\n');
            string version = lines.Length > 0 ? lines[0].Trim() : "";
            if (string.IsNullOrEmpty(version)) version = fallback;
            string hash = lines.Length > 1 ? lines[1].Trim() : "";
            return "v" + version.TrimStart('v') + (string.IsNullOrEmpty(hash) ? "" : " (" + hash + ")");
        }
    }
}
