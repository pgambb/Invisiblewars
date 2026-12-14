using System.Collections.Generic;

namespace InvisibleWars
{
    internal static class CombatIcons
    {
        private static readonly Dictionary<string, string> Marks = new()
        {
            ["sword"] = "0000011000011000011001011000011000011100001000000",
            ["discern"] = "0011100010001010101011101011101010101000100011100",
            ["rebuke"] = "0011100001010011111110010100001010001101101111111",
            ["blaze"] = "0001000001110000111000110110110101111000110111110",
            ["survey"] = "1110010101001011011101001010101110010010001111111",
            ["expose"] = "0111110110001110010011011101100100111000110111110",
            ["prayer"] = "0010100001010010101011101011011111000111000011100",
            ["darkness"] = "1100011011011000111000001000001110001101101100011",
            ["hands"] = "0001000010101010111010101010001110001111100111110",
            ["half"] = "1110111100010110001011000101100010110001011110111",
            ["summon"] = "0010100011111011111111001001111111110000011111111",
            ["blessed"] = "0001000001110000111000011100010101010010010111110",
            ["double"] = "0001001001101100100101000110110010011110001000000",
            ["field"] = "0001000001110001101101100011110101111000111111111",
            ["field-plus"] = "0001000010101000010001111111110101111000111111111",
            ["intervene"] = "0001000001110010010011101011011111000111000001000",
            ["advanced-2"] = "0000100011111011111110111110000010000000001111111",
            ["advanced-3"] = "1100011100100100111000111110001110010010011100011",
            ["advanced-5"] = "0001000001110001111100001000110101101111101111111",
            ["advanced-6"] = "0011100010101000111000001000001100001100001100000",
            ["advanced-8"] = "0001000001110001000101000001011111000111000111110",
            ["gift-1"] = "0011100001110000010000001000000101000011100001000",
            ["gift-2"] = "1100011101010110101011010101101010111111110001000",
            ["gift-3"] = "1111111100000110010011011101100100101010100011100",
            ["gift-4"] = "0110110100100110111011001001010001000101000001000",
            ["gift-5"] = "0000011000011000111000111110001110001100001100000",
            ["gift-6"] = "0011000010010000010000010000001000000000000010000",
            ["gift-7"] = "0011100011111011010111001001110101101111100011100",
            ["gift-8"] = "0111110100000110111011000001011110100001010000110",
            ["gift-9"] = "0011100010001001010100100010001110000101000110110",
        };

        internal static bool Pixel(string icon, int x, int y) =>
            Marks.TryGetValue(icon, out string mark) && x is >= 3 and <= 9 && y is >= 3 and <= 9 &&
            mark[(9 - y) * 7 + x - 3] == '1';

        internal static string Action(HeroOccupation hero, int slot) => (hero, slot) switch
        {
            (HeroOccupation.FutureWarrior, _) => "sword",
            (HeroOccupation.BibleScholar, 1) => "discern",
            (HeroOccupation.BibleScholar, 2) => "rebuke",
            (HeroOccupation.BibleScholar, _) => "blaze",
            (HeroOccupation.Archaeologist, 1) => "survey",
            (HeroOccupation.Archaeologist, _) => "expose",
            (HeroOccupation.ProdigalSon, 1) => "double",
            (HeroOccupation.ProdigalSon, 2) => "summon",
            (_, 1) => "prayer",
            _ => "darkness"
        };

        internal static string Mastery(HeroOccupation hero) => hero switch
        {
            HeroOccupation.FutureWarrior => "hands",
            HeroOccupation.BibleScholar => "half",
            HeroOccupation.Archaeologist => "summon",
            _ => "blessed"
        };
    }
}
