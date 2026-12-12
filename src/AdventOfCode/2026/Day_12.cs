namespace Advent_of_Code_2026;

[Category(Category.Grid, Category.PathFinding)]
public class Day_12
{
    const int N = 0, E = 1, W = 3; const long OO = long.MaxValue;
    static readonly Vector[] Sides = [Vector.N, Vector.E, Vector.S, Vector.W];

    [Example(answer: 19472200, Example._1)]
    [Puzzle(answer: 1033088430771304, O.ms10)]
    public long part_one(GroupedLines groups)
    {
        var rooms = array(Rooms(groups));
        var costs = rooms.ToDictionary(r => r.Name, r => r.Cost);
        var nexts = costs.ToDictionary(c => c.Key, c => c.Value);

        for (var i = 0; i <= 8; i++)
        {
            foreach (var r in rooms) nexts[r.Name] = Costs(r, costs);
            (nexts, costs) = (costs, nexts);
        }
        return costs['T'][W, E];
    }

    [Puzzle(answer: 24, "Deliver The Supplies")]
    public int part_two(string _) => 24;

    static Nav Costs(Room room, Dictionary<char, Nav> current)
    {
        var nav = Nav.New();var grid = room.Grid; var borders = room.Borders;
        var q = new PriorityQueue<Cursor, long>(); var costs = new Dictionary<Cursor, long>();

        for (var from = N; from <= W; from++)
        {
            costs.Clear(); q.Clear();

            foreach (var p in borders[from]) Enqueue(new Cursor(p, Sides[from]), 0);

            while (q.TryDequeue(out var cur, out var cost))
            {
                if (costs[cur] != cost) continue;

                var nxt = current[grid[cur.Pos]];
                var side = (int)cur.Dir.CompassPoint() - 1;

                for (var to = N; to <= W; to++)
                {
                    var step = nxt[side, to];
                    if (step < OO) Enqueue(new Cursor(cur.Pos, Sides[to]), cost + step);
                }

                var next = cur.Pos + cur.Dir;
                if (grid.OnGrid(next))
                {
                    Enqueue(new Cursor(next, cur.Dir.CompassPoint().Flip()), cost + 1);
                }
            }

            for (var to = N; to <= W; to++)
            {
                nav[from, to] = borders[to].Min(pos => costs.GetValueOrDefault(new Cursor(pos, Sides[to]), OO));
            }

            void Enqueue(Cursor cur, long cost)
            {
                if (!costs.TryGetValue(cur, out var known) || cost < known)
                {
                    costs[cur] = cost; q.Enqueue(cur, cost);
                }
            }
        }
        return nav;
    }

    readonly record struct Nav(long[] Cost)
    {
        public long this[int fr, int to] { get => Cost[fr | to << 2]; set => Cost[fr | to << 2] = value; }
        public static Nav New() => new(new long[16]);
    }

    sealed record Room(char Name, CharGrid Grid, Point[][] Borders, Nav Cost);

    static IEnumerable<Room> Rooms(GroupedLines groups)
    {
        for (var i = 0; i < groups.Count; i += 4)
        {
            var grid = groups[i + 1].CharPixels().Grid();
            var cost = groups[i + 2].CharPixels().Grid().SetNeighbors(Neighbors.Grid);
            yield return new Room(
                groups[i][0][6],
                grid,
                [
                    [.. grid.Row(0).Select(p => p.Key)],
                    [.. grid.Col(grid.Cols - 1).Select(p => p.Key)],
                    [.. grid.Row(grid.Rows - 1).Select(p => p.Key)],
                    [.. grid.Col(0).Select(p => p.Key)],
                ],
                Init(cost));
        }
    }

    static Nav Init(CharGrid grid)
    {
        Point[] doors =
        [
            (grid.Cols / 2, 0),
            (grid.Cols - 1, grid.Rows / 2),
            (grid.Cols / 2, grid.Rows - 1),
            (0, grid.Rows / 2),
        ];
        var nav = Nav.New();

        for (var fr = N; fr <= W; fr++)
        {
            var dis = Dis(grid, doors[fr]);
            for (var to = N; to <= W; to++) nav[fr, to] = dis[doors[to]];
        }
        return nav;
    }

    static Grid<long> Dis(CharGrid grid, Point start)
    {
        var dis = new Grid<long>(grid.Cols, grid.Rows);
        foreach (var p in dis.Positions()) dis[p] = OO;

        var d = 0; var q = queue(start);

        while (q.NotEmpty)
        {
            d++;
            foreach (var p in q.DequeueCurrent())
            {
                foreach (var n in grid.Neighbors[p])
                {
                    if (grid[n] is '.' && dis[n] is OO)
                    {
                        dis[n] = d; q.Enqueue(n);
                    }
                }
            }
        }
        return dis;
    }
}
