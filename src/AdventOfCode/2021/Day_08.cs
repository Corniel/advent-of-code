namespace Advent_of_Code_2021;

/// <summary>
/// Numbers are decoded as 7-segement display.
///
/// Part one: Count the numbers 1 (has 2), 7 (has 3), 4 (has 4), and 8 (has 7).
/// Part two: Decode the nubers and get there total.
/// </summary>
/// <remarks>
/// .6.  the numbering of the segments of the displays
/// 5 4
/// .3.
/// 2.1
/// .0.
/// </remarks>
[Category(Category.BitManupilation, Category.Cryptography)]
public class Day_08
{
    [Example(answer: 26, Example._1)]
    [Puzzle(answer: 479, O.μs10)]
    public int part_one(Lines lines) => lines.As(line => line[61..])
        .SelectMany(line => line.Split(' '))
        .Count(w => w.Length is 2 or 3 or 4 or 7);

    [Example(answer: 5353, "acedgfb cdfbe gcdfa fbcad dab cefabd cdfgeb eafb cagedb ab | cdfeb fcadb cdfeb cdbaf")]
    [Example(answer: 61229, Example._1)]
    [Puzzle(answer: 1041746, O.μs10)]
    public int part_two(Lines lines) => lines.Sum(Decode);

    readonly int[] segments = new int[7];

    int Decode(string line)
    {
        span s = line; var s0 = s[..(line.IndexOf('|') - 1)]; var s1 = s[(line.IndexOf('|') + 1)..];
        var sum = 0; var num1 = 127; var num7 = 127; var len5 = 127; var len6 = 127;

        foreach (var r in s0.Split(' '))
        {
            switch (r.Length)
            {
                case 2: num1 = Display(s0[r]); break;
                case 3: num7 = Display(s0[r]); break;
                case 5: len5 &= Display(s0[r]); break;
                case 6: len6 &= Display(s0[r]); break;
            }
        }

        var seg06 = len5 & len6;
        var seg15 = len6 ^ seg06;

        segments[4] = (num7 & num1) & ~seg15;
        segments[3] = len5 ^ seg06;
        segments[1] = seg15 & num1;

        foreach (var r in s1.Split(' '))
            sum = sum * 10 + Val(r.Length, Display(s1[r]));

        return sum;
    }

    int Val(int len, int display)
        => len switch { 2 => 1, 3 => 7, 4 => 4, 7 => 8, 5 => Len5(display), _ => Len6(display) };

    int Len6(int display) => true switch
    {
        _ when (segments[3] & display) is 0 => 0,
        _ when (segments[4] & display) is 0 => 6,
        _ => 9,
    };

    int Len5(int display) => true switch
    {
        _ when (segments[1] & display) is 0 => 2,
        _ when (segments[4] & display) is 0 => 5,
        _ => 3,
    };

    static int Display(span str)
    {
        int mask = 0;
        foreach (var ch in str) mask |= 1 << (ch - 'a');
        return mask;
    }
}
