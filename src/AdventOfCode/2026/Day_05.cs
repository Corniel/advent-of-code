namespace Advent_of_Code_2026;

/// <summary>
/// There is set of instructions to manipulate numbers.
///
/// Part one: Find the total of numbers you can make with at most 3 instructions.
/// Part two: Find the total of numbers you can make.
/// </summary>
[Category(Category.ExpressionEvaluation)]
public class Day_05
{
    [Example(answer: 4268, "[9] [*9] [/2] [1->9] [oct] [bksp]")]
    [Puzzle(answer: 25445, "[oct] [1->9] [9] [/3] [0->5] [*9] [bksp] [*7] [4]", O.μs)]
    public int part_one(Inputs<int[]> buts) => Do(buts, 3);

    [Example(answer: 35332647, "[9] [*9] [/2] [1->9] [oct] [bksp]")]
    [Puzzle(answer: 38265882, "[oct] [1->9] [9] [/3] [0->5] [*9] [bksp] [*7] [4]", O.μs100)]
    public int part_two(Inputs<int[]> buts) => Do(buts, 99);

    private static int Do(Inputs<int[]> buts, int max)
    {
        var vals = new SimpleList<int>(10000) { 0 }; var done = new bool[10000]; done[0] = true;
        var dep = 0; var sum = 0; var cur = 1;

        while (cur != sum && dep++ < max)
        {
            cur = sum;
            foreach (var v in vals)
            {
                foreach (var but in buts)
                {
                    var n = but[v];
                    if (done[n] ^ (done[n] = true))
                    {
                        vals.Add(n); sum += n;
                    }
                }
            }
        }
        return sum;
    }

    static int[][] Parse(string s) => [.. s[1..^1].Split("] [").Select(But)];

    static int[] But(string i) => [.. Range(0, 10000).Select(v => i[0] switch
    {
        '*' => trim(v * (i[1] - '0')),
        '/' => trim(v / (i[1] - '0')),
        'o' => trim(Convert.ToString(v, 8).Int32()),
        'b' => v / 10,
        _ when i.Length is 4 => v.ToString().Replace(i[0], i[^1]).Int32(),
        _ => trim(v * 10 + i[0] - '0'),
    })];

    static int trim(int v) => v > 9999 ? 0 : v;
}
