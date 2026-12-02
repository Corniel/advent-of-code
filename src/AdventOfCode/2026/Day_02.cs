namespace Advent_of_Code_2026;

/// <summary>
/// A set of instructions that should naviate the waypoints `roygbv`.
///
/// Part one: Gets the distance by processing the instructions.
/// Part two: Maximize the length by reordering the instructions.
/// </summary>
[Category(Category.SequenceProgression)]
public class Day_02
{
    [Example(answer: 16, "obbvb")]
    [Example(answer: 11, "roygbv")]
    [Example(answer: 30, "vbgyor")]
    [Example(answer: 35, "vvvvvv")]
    [Puzzle(answer: 3880, O.ns100)]
    public int part_one(Ints numbers)
    {
        var pre = 0; var cur = 0; var dis = 0;
        for (var i = 0; i < numbers.Length; i++)
        {
            (pre, cur) = (cur, numbers[i]);
            var dt = cur - pre;
            dis += dt <= 0 ? dt + 6 : dt;
        }
        return dis;
    }

    [Example(answer: 55, "groovyyoyo")]
    [Example(answer: 103, "roygbvroygbvroygbv")]
    [Puzzle(answer: 6391, O.ns10)]
    public int part_two(string str) => 6 * str.Length - 5;

    static int[] Parse(string s) => [.. s.Select(c => "roygbv".IndexOf(c))];
}
