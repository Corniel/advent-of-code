namespace Advent_of_Code_2026;

/// <summary>
/// There are barcodes containing (potentially) repeating sequences.
///
/// Part one: Detect the minimal period per instruction line.
/// Part two: Detect the minimal period per instruction as a hole.
/// </summary>
[Category(Category.SequenceProgression)]
public class Day_04
{
    [Example(answer: 16, "rgbrgbrgbr;?rv;o??v???y;??bg?v??;??b?????;???")]
    [Puzzle(answer: 8122, O.μs10)]
    public int part_one(Lines lines) => lines.As(Length).Sum();

    [Example(answer: 16, "rro??;?g;?g???;??r?????;??g?;??;yy?v?o;???v;b?g??;?y??v?or;????r?o;??;?????;?r??v?r")]
    [Puzzle(answer: 1902, O.μs100)]
    public int part_two(Lines lines) => Length(lines.Concat());

    public int Length(string str)
    {
        var p = 0; var max = str.Length;
        // The lowest period that matches.
        while (!Fit(str, ++p, max--)) ;
        return p;
    }

    // Checks if all colors fit period to test.
    static bool Fit(string str, int p, int max)
    {
        if (p == str.Length) return true;

        for (var i = 0; i < max; i++)
        {
            var c = str[i];
            if (c is '?') continue;
            for (var j = i + p; j < str.Length; j += p)
            {
                var n = str[j];
                if (n != '?' && n != c) return false;
            }
        }
        return true;
    }
}
