using static Advent_of_Code_2026.Day_06;

namespace Advent_of_Code_2026;

/// <summary>
/// A graph is specified that folds into a grid.
/// 
/// Part one: Find the center of the grid.
/// Part two: Given points 1, 2, and 3, find the coordinates of 2026.
/// </summary>
[Category(Category.Grid | Category.Graph)]
public class Day_06
{
    [Puzzle(answer: 700, O.μs100)]
    public int part_one(Inputs<ImmutableArray<int>> lines)
    {
        var ns = Init(lines);
        var _ = Distance(ns, out var id, [.. ns.Where(n => n?.Neighbors.Count is 2)]);
        return id;
    }

    [Puzzle(answer: "34,50", O.μs100)]
    public Point part_two(Inputs<ImmutableArray<int>> lines)
    {
        var ns = Init(lines);
        var d0 = Distance(ns, out _, ns.First(n => n?.Neighbors.Count is 2));
        var d1 = Distance(ns, out _, ns.First(n => n?.Neighbors.Count is 2 && d0[n.Id] is 40));

        var _1 = Pt(1); var _2 = Pt(2); var _3 = Pt(3); var t = Pt(2026);

        for (var i = 0; i < 8; i++)
        {
            var trans = _1 - Trans(i, 47, 30);
            if (trans == _2 - Trans(i, 29, 59) && trans == _3 - Trans(i, 56, 35))
                return Trans(i, t.X, t.Y) + trans;
        }
        throw new NoAnswer();

        Point Pt(int id)
        {
            var x = (d0[id] + d1[id] - 40) / 2;
            return (x, d0[id] - x);
        }
    }

    static int[] Distance(Node[] nodes, out int id, params Node[] init)
    {
        var dis = new int[2048]; var don = new bool[2048]; id = 0;
        var q = new Queue<Node>().EnqueueRange(init); var d = 0;
        foreach (var i in init) don[i.Id] = true;
        
        while (q.NotEmpty)
        {
            d++;
            foreach (var n in q.DequeueCurrent()) foreach(var x in n.Neighbors)
            {
                if (don[x.Id]) continue;
                id = x.Id;
                dis[id] = d;
                don[id] = true;
                q.Enqueue(x);
            }
        }
        return dis;
    }

    static Point Trans(int i, int x, int y) => i switch
    {
        0 => (x, y),           // Identity
        1 => (40 - y, x),      // Rotate 90°
        2 => (40 - x, 40 - y), // Rotate 180°
        3 => (y, 40 - x),      // Rotate 270°
        4 => (40 - x, y),      // Flip Horizontal
        5 => (x, 40 - y),      // Flip Vertical
        6 => (y, x),           // Transpose (X <-> Y)
        _ => (40 - y, 40 - x), // Anti-diagonal flip
    };

    public record Node(int Id, HashSet<Node> Neighbors)
    {
        public int Dis { get; set; } = -1;
    }

    static Node[] Init(Inputs<ImmutableArray<int>> lines)
    {
        var ns = new Node[2048];
        foreach (var id in lines.SelectMany(x => x)) ns[id] = new(id, []);
        foreach (var ids in lines)
        {
            var nod = ns[ids[0]];
            nod.Neighbors.AddRange(ids[1..].Select(i => ns[i]));
            foreach (var n in nod.Neighbors) ns[n.Id].Neighbors.Add(nod);
        }
        return ns;
    }

    static ImmutableArray<int> Parse(string s) => [.. s.Replace('-', ',').Int32s()];
}
