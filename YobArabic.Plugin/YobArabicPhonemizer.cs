
using System;
using OpenUtau.Api;
using OpenUtau.Core.Ustx;

namespace YobArabic.Plugin;

[Phonemizer("YobArabic", "AR Arabic", author: "Yobtan", language: "AR")]
public class YobArabicPhonemizer : Phonemizer
{
    private readonly ArabicG2p g2p = new();

    public override void SetSinger(USinger singer)
    {
    }

    public override Result Process(
        Note[] notes,
        Note? prev,
        Note? next,
        Note? prevNeighbour,
        Note? nextNeighbour,
        Note[] prevs)
    {
        var output = new Phoneme[notes.Length];

        for (int i = 0; i < notes.Length; i++)
        {
            string lyric = notes[i].lyric ?? "";

            string[] symbols = g2p.Query(lyric);

            string phoneme = symbols.Length > 0
                ? symbols[0]
                : lyric;

            output[i] = new Phoneme
            {
                phoneme = phoneme,
                position = notes[i].position,
                expressions = new System.Collections.Generic.List<PhonemeExpression>()
            };
        }

        return new Result { phonemes = output };
    }
}

