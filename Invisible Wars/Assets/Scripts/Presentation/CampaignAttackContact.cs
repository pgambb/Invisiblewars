using System;
using UnityEngine;

namespace InvisibleWars
{
    // Coordinates come from the weapon geometry in Blender's rendered contact pose.
    [Serializable]
    internal sealed class CampaignAttackContact
    {
        public string clip, style;
        public float x, y;
        [Serializable] private sealed class Library { public CampaignAttackContact[] attacks; }
        private static CampaignAttackContact[] contacts;
        internal static CampaignAttackContact Find(string clip)
        {
            if (contacts == null)
            {
                var entries = new System.Collections.Generic.List<CampaignAttackContact>();
                foreach (string file in new[] { "CampaignAttackContacts", "KnightContacts", "WhipContacts", "ScholarContacts", "MinisterContacts", "BrawlerContacts" })
                {
                    var asset = Resources.Load<TextAsset>("PrototypeArt/" + file);
                    if (asset) entries.AddRange(JsonUtility.FromJson<Library>(asset.text).attacks);
                }
                contacts = entries.ToArray();
            }
            return Array.Find(contacts, entry => entry.clip == clip);
        }

        private static readonly AttackFrameTiming Cut = new(325,0,80,110,135,80,110,100);
        private static readonly AttackFrameTiming Thrust = new(245,0,60,100,85,75,85,95);
        private static readonly AttackFrameTiming Heavy = new(440,0,100,150,190,85,135,135);
        private static readonly AttackFrameTiming Draw = new(470,300,95,205,170,80,105,95);

        public AttackFrameTiming Timing => style switch
        {
            "bow" => Draw,
            "jab" or "spear" => Thrust,
            "charge" or "chop" or "pot" => Heavy,
            _ => Cut
        };
        public Vector3 WorldPoint(RectTransform image, bool mirrored = false)
        {
            Rect rect = image.rect;
            return image.TransformPoint(new Vector3(rect.xMin+(mirrored ? 1f-x : x)*rect.width, rect.yMin+y*rect.height));
        }
    }
}
