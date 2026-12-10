namespace Advent_of_Code_2026;

/// <summary>
/// Find the shortes paths in a set of mazes.
/// 
/// Part one: Every bot navigates on its own.
/// Part two: Bots are lock-stepped.
/// </summary>
[Category(Category.PathFinding, Category.Grid)]
public class Day_10
{
    [Example(answer: 28 * 36 * 48, Example._1)]
    [Puzzle(answer: 43687987200, O.ms)]
    public long part_one(GroupedLines groups) => groups.AsParallel(Grid).Product(g => One(g, out _));

    [Example(answer: 21 * 16 * 34, Example._1)]
    [Puzzle(answer: 916164000L, O.ms100)]
    public long part_two(GroupedLines groups) => groups.AsParallel(Grid).Product(Two);

    static CharGrid Grid(string[] ls) => string.Join('\n', ls).CharPixels().Grid();

    static long One(CharGrid map, out Grid<int> dis)
    {
        dis = new Grid<int>(map.Cols, map.Rows).SetNeighbors(Neighbors.Grid);
        var tot = 0; var d = 0; var q = queue(map.Positions(p => p is 'S'));

        while (q.NotEmpty)
        {
            d++;
            foreach (var b in q.DequeueCurrent()) foreach (var n in dis.Neighbors[b])
            {
                if (dis[n] != 0) continue;
                if (map[n] is '.') { dis[n] = d; q.Enqueue(n); }
                if (map[n] is '@') { dis[n] = d; tot += d; }
            }
        }
        return tot;
    }

    static long Two(CharGrid map)
    {
        One(map, out var dis);

        var same = new Same(); var costs = new Dictionary<Point[], int>(same);
        var end = array(map.Positions(p => p is 'S'));
        var q = new PriorityQueue<Travel, int>();
        q.Enqueue(new Travel(0, [.. map.Positions(p => p is '@')]), 0);

        while (q.TryDequeue(out var travel, out var _))
        {
            foreach (var dir in CompassPoints.Primary.ToVectors())
            {
                var next = travel.Move(dir, map);
                if (costs.TryGetValue(next.Bots, out var cost) && cost <= next.Steps) { }
                else if (same.Equals(next.Bots, end)) return next.Steps;
                else { costs[next.Bots] = next.Steps; q.Enqueue(next, next.Prio(dis)); }
            }
        }
        throw new NoAnswer();
    }

    readonly record struct Travel(int Steps, Point[] Bots)
    {
        public override string ToString() => $"{Steps}, {string.Join(", ", Bots)}";

        public int Prio(Grid<int> dis) => Steps + Bots.Max(p => dis[p]);

        public Travel Move(Vector dir, CharGrid map)
        {
            var next = new Point[Bots.Length];

            for (var i = 0; i < next.Length; i++)
                next[i] = Do(Bots[i]);

            return new(Steps + 1, next);

            Point Do(Point p)
            {
                var n = p + dir;
                return map[n] is '#' ? p : n;
            }
        }
    }

    class Same : IEqualityComparer<Point[]>
    {
        public bool Equals(Point[] x, Point[] y)
        {
            for (var i = 0; i < x.Length; i++)
                if (x[i] != y[i]) return false;
            return true;
        }

        public int GetHashCode(Point[] obj)
        {
            var hash = obj[0].GetHashCode();
            for (var i = 1; i < obj.Length; i++) hash *= obj[i].GetHashCode();
            return hash.GetHashCode();
        }
    }
}
