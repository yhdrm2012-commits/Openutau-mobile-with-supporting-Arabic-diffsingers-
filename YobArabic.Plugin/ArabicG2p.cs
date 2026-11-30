
using System;
using System.Collections.Generic;
using OpenUtau.Api;

namespace YobArabic.Plugin;

public sealed class ArabicG2p : IG2p
{
    private static readonly Dictionary<char, string[]> Map = new()
    {
        ['ا'] = new[] { "aa" },
        ['أ'] = new[] { "ah" },
        ['إ'] = new[] { "ih" },
        ['آ'] = new[] { "aa" },

        ['ب'] = new[] { "b" },
        ['ت'] = new[] { "t" },
        ['ث'] = new[] { "th" },
        ['ج'] = new[] { "jh" },
        ['ح'] = new[] { "hh" },
        ['خ'] = new[] { "hh" },
        ['د'] = new[] { "d" },
        ['ذ'] = new[] { "dh" },
        ['ر'] = new[] { "r" },
        ['ز'] = new[] { "z" },
        ['س'] = new[] { "s" },
        ['ش'] = new[] { "sh" },
        ['ص'] = new[] { "s" },
        ['ض'] = new[] { "d" },
        ['ط'] = new[] { "t" },
        ['ظ'] = new[] { "dh" },
        ['ع'] = new[] { "aa" },
        ['غ'] = new[] { "hh" },
        ['ف'] = new[] { "f" },
        ['ق'] = new[] { "k" },
        ['ك'] = new[] { "k" },
        ['ل'] = new[] { "l" },
        ['م'] = new[] { "m" },
        ['ن'] = new[] { "n" },
        ['ه'] = new[] { "hh" },
        ['و'] = new[] { "w" },
        ['ي'] = new[] { "y" },
        ['ء'] = new[] { "hh" },
        ['ة'] = new[] { "ah" },
        ['ى'] = new[] { "aa" },
        ['ئ'] = new[] { "y" },
        ['ؤ'] = new[] { "w" },

        ['َ'] = new[] { "ah" },
        ['ُ'] = new[] { "uh" },
        ['ِ'] = new[] { "ih" },
        ['ً'] = new[] { "ah" },
        ['ٌ'] = new[] { "uh" },
        ['ٍ'] = new[] { "ih" },

        ['ْ'] = Array.Empty<string>(),
        ['ّ'] = Array.Empty<string>(),
        ['ـ'] = Array.Empty<string>()
    };

    private static readonly HashSet<string> Vowels = new()
    {
        "aa", "ae", "ah", "ao", "aw", "ay",
        "eh", "er", "ey", "ih", "iy",
        "ow", "oy", "uh", "uw"
    };

    private static readonly HashSet<string> ValidSymbols = new()
    {
        "AP", "SP",
        "aa", "ae", "ah", "ao", "aw", "ay",
        "b", "ch", "d", "dh", "dr", "dx",
        "eh", "er", "ey", "f", "g", "hh",
        "ih", "iy", "jh", "k", "l", "m",
        "n", "ng", "ow", "oy", "p", "r",
        "s", "sh", "t", "th", "tr",
        "uh", "uw", "v", "w", "y", "z", "zh"
    };

    public bool IsValidSymbol(string symbol) =>
        ValidSymbols.Contains(symbol);

    public bool IsVowel(string symbol) =>
        Vowels.Contains(symbol);

    public bool IsGlide(string symbol) =>
        symbol == "y" || symbol == "w";

    public string[] Query(string grapheme)
    {
        var result = new List<string>();

        foreach (char c in grapheme)
        {
            if (Map.TryGetValue(c, out var phones))
            {
                result.AddRange(phones);
            }
        }

        return result.ToArray();
    }

    public string[] UnpackHint(string hint, char separator = ' ')
    {
        if (string.IsNullOrWhiteSpace(hint))
            return Array.Empty<string>();

        var result = new List<string>();

        foreach (var token in hint.Split(
            separator,
            StringSplitOptions.RemoveEmptyEntries))
        {
            if (IsValidSymbol(token))
                result.Add(token);
        }

        return result.ToArray();
    }
}

