
using System;
using System.Collections.Generic;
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
        var output = new List<Phoneme>();

        foreach (var note in notes)
        {
            string lyric = note.lyric ?? "";
            string[] symbols = g2p.Query(lyric);

            if (symbols.Length == 0)
            {
                symbols = new[] { "SP" };
            }

            for (int i = 0; i < symbols.Length; i++)
            {
                output.Add(new Phoneme
                {
                    index = i,
                    phoneme = symbols[i],
                    position = note.position,
                    expressions = new List<PhonemeExpression>()
                });
            }
        }

        return new Result
        {
            phonemes = output.ToArray()
        };
    }
}
