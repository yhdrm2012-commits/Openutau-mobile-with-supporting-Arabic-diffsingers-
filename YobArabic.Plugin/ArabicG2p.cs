
using System;
using System.Collections.Generic;
using OpenUtau.Api;

namespace YobArabic.Plugin;

public sealed class ArabicG2p : IG2p
{
    private static readonly Dictionary<string, string[]> Map = new(StringComparer.Ordinal)
    {
        ["ا"] = new[]{"a"}, ["أ"] = new[]{"a"}, ["إ"] = new[]{"i"}, ["آ"] = new[]{"aa"},
        ["ب"] = new[]{"b"}, ["ت"] = new[]{"t"}, ["ث"] = new[]{"th"}, ["ج"] = new[]{"j"},
        ["ح"] = new[]{"hh"}, ["خ"] = new[]{"kh"}, ["د"] = new[]{"d"}, ["ذ"] = new[]{"dh"},
        ["ر"] = new[]{"r"}, ["ز"] = new[]{"z"}, ["س"] = new[]{"s"}, ["ش"] = new[]{"sh"},
        ["ص"] = new[]{"s"}, ["ض"] = new[]{"d"}, ["ط"] = new[]{"t"}, ["ظ"] = new[]{"z"},
        ["ع"] = new[]{"aa"}, ["غ"] = new[]{"gh"}, ["ف"] = new[]{"f"}, ["ق"] = new[]{"q"},
        ["ك"] = new[]{"k"}, ["ل"] = new[]{"l"}, ["م"] = new[]{"m"}, ["ن"] = new[]{"n"},
        ["ه"] = new[]{"h"}, ["و"] = new[]{"w"}, ["ي"] = new[]{"y"}, ["ء"] = new[]{"aa"},
        ["ة"] = new[]{"h"}, ["ى"] = new[]{"a"}, ["ئ"] = new[]{"y"}, ["ؤ"] = new[]{"w"},
        ["َ"] = new[]{"a"}, ["ُ"] = new[]{"u"}, ["ِ"] = new[]{"i"}, ["ْ"] = new[]{"SP"},
        ["ّ"] = new[]{"SP"}, ["ً"] = new[]{"a"}, ["ٌ"] = new[]{"u"}, ["ٍ"] = new[]{"i"},
        ["ـ"] = Array.Empty<string>()
    };

    private static readonly HashSet<string> Vowels = new(StringComparer.Ordinal)
    {
        "a", "aa", "i", "u"
    };

    public bool IsValidSymbol(string symbol) =>
        Vowels.Contains(symbol) || Map.ContainsKey(symbol) || symbol == "SP" || symbol == "AP";

    public bool IsVowel(string symbol) => Vowels.Contains(symbol);
    public bool IsGlide(string symbol) => symbol == "y" || symbol == "w";

    public string[] Query(string grapheme) =>
        Map.TryGetValue(grapheme, out var value) ? value : Array.Empty<string>();

    public string[] UnpackHint(string hint, char separator = ' ')
    {
        if (string.IsNullOrWhiteSpace(hint)) return Array.Empty<string>();
        var result = new List<string>();
        foreach (var token in hint.Split(separator, StringSplitOptions.RemoveEmptyEntries))
            if (IsValidSymbol(token)) result.Add(token);
        return result.ToArray();
    }
}

