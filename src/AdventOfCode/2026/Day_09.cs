using Map = SmartAss.Collections.Grid<Advent_of_Code_2026.Day_09.Dir>;

namespace Advent_of_Code_2026;

/// <summary>
/// Their is mainbord has a grid with paths, some are damaged.
/// 
/// Part one: Resolve paths that can be determined based on their neigbors.
/// Part two: Resolve paths based on the fact that it is one loop.
/// </summary>
[Category(Category.Grid)]
public class Day_09
{
    [Example(answer: 290521, Example._1)]
    [Example(answer: 50104, Example._2)]
    [Example(answer: 1853455, Example._3)]
    [Puzzle(answer: 8117765593, O.ms)]
    public long part_one(CharPixels chars) => Cost(Repair(chars));

    [Example(answer: 662985, Example._1)]
    [Example(answer: 2663193, Example._3)]
    [Puzzle(answer: 8827908951, O.ms100)]
    public long part_two(CharPixels chars) => Cost(Connect(Repair(chars)));

    static long Cost(Map map)
    {
        var s = 0L;
        foreach (var (p, d) in map)
            s += (p.X * 1000 + (1 + p.Y)) * cost[d.Value];
        return s;
    }
    static readonly int[] cost = [0, 0, 0, 11, 0, 2, 5, 0, 0, 13, 3, 0, 7, 0, 0, 0];

    public readonly record struct Dir(byte Value)
    {
        public int Count => Bits.Byte.Count(Value);

        public bool Fixed => Count is 2;

        public Vector[] Options() => options[Value];

        private static readonly Vector[][] options = [[], [], [], [Vector.N, Vector.E], [], [Vector.N, Vector.S], [Vector.E, Vector.S], [Vector.N, Vector.E, Vector.S], [], [Vector.N, Vector.W], [Vector.E, Vector.W], [Vector.N, Vector.E, Vector.W], [Vector.S, Vector.W], [Vector.N, Vector.S, Vector.W], [Vector.E, Vector.S, Vector.W], [Vector.N, Vector.E, Vector.S, Vector.W]];

        public bool Has(Dir other) => (Value & other.Value) == other.Value;

        public static Dir operator |(Dir l, Dir r) => new((byte)(l.Value | r.Value));
        public static Dir operator ~(Dir d) => new((byte)(d.Value ^ 15));
        public static implicit operator Dir(Vector v) => new(cast[v.X + 1 | ((v.Y + 1) << 2)]);
        private static readonly byte[] cast = [0, 1, 0, 0, 8, 0, 2, 0, 0, 4];

        public static Dir New(char c) => new(c switch { '-' => 10, '|' => 5, 'F' => 6, '7' => 12, 'L' => 3, 'J' => 9, '#' => 0, _ => 15 });
    }

    static Map Repair(CharPixels pixels)
    {
        var map = pixels.Grid(Dir.New);
        var q = queue(map.Positions(p => !p.Fixed));
        var change = true;

        while (change)
        {
            change = false;

            foreach (var p in q.DequeueCurrent())
            {
                var cur = map[p]; Dir mus = default; Dir can = default;

                // For options we check if we can access our neighbors.
                foreach (var v in cur.Options())
                {
                    var tar = map.TryGet(p + v); Dir test = v.UTurn(); Dir flag = v;

                    if (tar.Has(test))
                    {
                        can |= flag;
                        if (tar.Fixed) mus |= flag;
                    }
                }

                if (mus.Fixed) { change = true; map[p] = mus; }
                else if (can.Fixed) { change = true; map[p] = can; }
                else
                {
                    change |= can != cur;
                    map[p] = can;
                    q.Enqueue(p);
                }
            }
        }
        return map;
    }

    static Map Connect(Map map)
    {
        var org = map.Copy();
        var path = array(map.Positions(p => p.Count > 2));
        var idx = new int[path.Length + 1]; var len = 0;

        while (len < path.Length && len >= 0)
        {
            var id = ++idx[len]; var p = path[len];

            if (id is 7)
            {
                map[p] = org[p];
                idx[len--] = 0;
            }
            else
            {
                var option = Dirs[id];
                map[p] = option;
                if (Fit(p, option, org[p], map) && Loop(p, map) == (len == path.Length - 1))
                {
                    len++;
                }
            }
        }
        return map;
    }

    static bool Fit(Point p, Dir test, Dir org, Map map)
    {
        if (!org.Has(test)) return false;

        // Can we access all neigbors?
        foreach (var v in test.Options())
            if (!map.TryGet(p + v).Has(v.UTurn())) return false;

        // Can fixed neigbors access us, but not back?
        foreach (var v in (~test).Options())
            if (map.TryGet(p + v) is { Fixed: true } n && n.Has(v.UTurn())) return false;

        return true;
    }

    // TODO: Keep tack of paths to not have to fully rewalk the whole path
    static bool Loop(Point s, Map map)
    {
        var done = new Grid<bool>(map.Cols, map.Rows);
        var cursors = array(map[s].Options().Select(v => new Cursor(s, v)));
        return cursors.Any(Do);

        bool Do(Cursor c)
        {

            while (true)
            {
                c = c.Move();
                var n = map[c.Pos];
                if (!n.Fixed) return false;
                if (done[c.Pos]) return true;
                done[c.Pos] = true;
                c = c.WithDir(n.Options().First(v => v != c.Dir.UTurn()));
            }
        }
    }

    static readonly Dir[] Dirs = [new(0), new(5), new(10), new(6), new(12), new(3), new(9)];
}
