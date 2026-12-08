namespace Advent_of_Code_2026;

/// <summary>
/// Given a seed and procedure involving the inverse of triangular numbers.
/// 
/// Part one: Get the password with a small offset.
/// Part two: Get the password with a large offset.
/// </summary>
/// <remarks>
/// On every step, the added chars are a triagilar number: 1 + 2 + 3 ...
/// So, if we know in which element of the sequance we are, we can determine
/// where that sequance starts. Then we know the relative position and if we
/// mirror it (the crypotgraphy applied) we know which element to choose. We
/// have to contiue this until we are in the range of the seed.
/// </remarks>
[Category(Category.Cryptography)]
public class Day_08
{
    [Example(answer: "dceacbed", "Seed: abcde;Password start: 60;Password length: 8")]
    [Puzzle(answer: "mfbscpmknbskmfbs", O.ns100)]
    public string part_one(Lines lines) => Pass(lines[0][6..], lines[1].Int32(), lines[2].Int32());

    [Example(answer: "edebcaac", "Seed: abcde;Password start: 60;Password length: 8")]
    [Puzzle(answer: "kcpmmksbnkcpbfmb", O.ns100)]
    public string part_two(Lines lines) => Pass(lines[0][6..], 100000000000000 + lines[1].Int32(), lines[2].Int32());

    private static string Pass(string seed, long start, int length)
    {
        mspan pass = stackalloc char[length];
        for (var i = 0; i < length; i++) pass[i] = seed[Idx(seed.Length, start + i)];
        return pass.ToString();
    }

    static int Idx(int length, long pos)
    {
        while (pos > length)
        {
            var n = Inverse(pos - length);
            var off = length + n.Triangular();
            pos = (2 * n) - pos + off;
        }
        return (int)pos - 1;
    }

    /// <summary>
    ///     √(8T + 1) - 1 
    /// n = -------------
    ///          2
    /// </summary>
    static long Inverse(long T) => (((8.0 * T + 1).Sqrt() - 1) / 2).Ceil();
}
