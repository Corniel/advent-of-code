namespace Advent_of_Code_2026;

/// <summary>
/// There are trees on a grid.
///
/// Part one: Count the number of squares the trees form.
/// Part two:  Count the number of rotated squares the trees form.
/// </summary>
[Category(Category.Grid)]
public class Day_03
{
    [Example(answer: 5, Example._1)]
    [Example(answer: 91, Example._2)]
    [Puzzle(answer: 275, O.μs100)]
    public int part_one(CharGrid map) => Count(map, (s, f) => s.Y != f.Y);

    [Example(answer: 6, Example._1)]
    [Example(answer: 196, Example._2)]
    [Puzzle(answer: 906, O.ms)]
    public int part_two(CharGrid map) => Count(map, (s, f) => s.X <= f.X);

    static int Count(CharGrid map, Func<Point, Point, bool> skip)
    {
        var count = 0; Point[] ps = [.. map.Positions(p => p is '#')];

        for (var i = 0; i < ps.Length - 1; i++)
        {
            var f = ps[i];
            for (var j = i + 1; j < ps.Length; j++)
            {
                var s = ps[j];
                if (skip(s, f)) continue;
                var dt = (f - s).TurnLeft();
                if (map.Is('#', f + dt) && map.Is('#', s + dt)) count++;
            }
        }
        return count;
    }
}
