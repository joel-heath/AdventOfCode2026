using AdventOfCode2026.Utilities;

namespace AdventOfCode2026;

public class Day10 : IDay
{
    public int Day => 10;
    public Dictionary<string, string> UnitTestsP1 { get; } = new()
    {
        { "###################\r\n#@#...#@....#@....#\r\n#.#.#.#.###.#.#####\r\n#...#.#.#.#.#.#...#\r\n#.#####.#.#.#.#.#.#\r\n#....S#...#S#...#S#\r\n###################\r\n\r\n#########################\r\n#@..#.#@....#@..#.#@....#\r\n#.###.#.#####.#.#.#####.#\r\n#.....#.#...#.#.#.#.#...#\r\n#####.#.#.###.###.#.#.###\r\n#....S#....S#....S#....S#\r\n#########################\r\n\r\n#########################\r\n#@..#...#@....#.#@......#\r\n#.#.#.#.#.#####.#.#.#####\r\n#.#...#.#.#.....#.#.....#\r\n#.#######.#.###.#.#####.#\r\n#...#...#.#...#.#.#...#.#\r\n#.#.#.###.###.#.#.###.#.#\r\n#.#....S#.....#S#...#..S#\r\n#########################", "48384" },
    };
    public Dictionary<string, string> UnitTestsP2 { get; } = new()
    {
        { "###################\r\n#@#...#@....#@....#\r\n#.#.#.#.###.#.#####\r\n#...#.#.#.#.#.#...#\r\n#.#####.#.#.#.#.#.#\r\n#....S#...#S#...#S#\r\n###################\r\n\r\n#########################\r\n#@..#.#@....#@..#.#@....#\r\n#.###.#.#####.#.#.#####.#\r\n#.....#.#...#.#.#.#.#...#\r\n#####.#.#.###.###.#.#.###\r\n#....S#....S#....S#....S#\r\n#########################\r\n\r\n#########################\r\n#@..#...#@....#.#@......#\r\n#.#.#.#.#.#####.#.#.#####\r\n#.#...#.#.#.....#.#.....#\r\n#.#######.#.###.#.#####.#\r\n#...#...#.#...#.#.#...#.#\r\n#.#.#.###.###.#.#.###.#.#\r\n#.#....S#.....#S#...#..S#\r\n#########################", "11424" },
    };

    static long AStar(Grid<char> grid, Point start, Point end)
    {
        HashSet<Point> visited = [];
        PriorityQueue<(Point pos, long cost), long> queue = new();
        queue.Enqueue((start, 0), 0);

        while (queue.TryDequeue(out var x, out _))
        {
            (Point pos, long cost) = x;
            visited.Add(pos);

            if (pos == end)
                return cost;

            foreach (var p in grid.Neighbours(pos).Where(p => grid[p] != '#' && !visited.Contains(p)))
            {
                long g = cost + 1;
                long h = p.DistanceTo(end);
                long f = g + h;
                queue.Enqueue((p, g), f);
            }
        }

        return -1;
    }

    static readonly Point[] deltas = [(0, -1), (0, 1), (-1, 0), (1, 0)];
    static long bestSoFar = long.MaxValue;
    static Dictionary<string, long> memo = [];
    static string MemoKey(List<(Point Location, Point Storage)> robots)
        => string.Join('|', robots.Select(r => $"{r.Location:C}"));
    static long BroadcastMode(Grid<char> region, List<(Point Location, Point Storage)> currentRobots, long instructions)
    {
        if (instructions == 0) memo = []; // VERY IMPORTANT RESET MEMO EVERY NEW REGION

        if (instructions > bestSoFar)
            return long.MaxValue;

        if (currentRobots.All(r => r.Location == r.Storage))
            return instructions;

        if (memo.TryGetValue(MemoKey(currentRobots), out long remaining))
            return instructions + remaining;

        List<List<(Point Next, Point Storage)>> directions = deltas
            .Select(d => currentRobots
                .Select(r => (Current: r.Location, Next: r.Location + d, r.Storage))
                .Select(r => (r.Current, Next: region[r.Next] == '#' ? r.Current : r.Next, r.Storage)))
            .Where(robots => robots.Any(r => r.Current != r.Next))
            .OrderBy(robots => robots.Sum(r => r.Next.DistanceTo(r.Storage)))
            .Select(robots => robots.Select(r => (r.Next, r.Storage)))
            .ToList2();

        long best = long.MaxValue;
        foreach (var newRobots in directions)
            best = Math.Min(best, BroadcastMode(region, newRobots, instructions + 1));   

        // if we're the root entry, write to bestSoFar
        if (instructions == 0 && best < bestSoFar)
            bestSoFar = best;

        memo[MemoKey(currentRobots)] = best;
        return best;
    }

    public string SolvePart1(string input)
        => $"{input
            .Split(Environment.NewLine + Environment.NewLine)
            .Select(Grid<char>.FromString)
            .Select(region => region.Columns()
                .SplitOverlapping(col => col.All(c => c == '#'), removeEmptyEntries: true)
                .Select(grid => new Grid<char>(grid.ToArray2()))
                .Select(grid => (
                    grid: new Grid<char>(grid.Width, grid.Height, grid.Select(x => x.Value is '@' or 'S' ? '.' : x.Value)),
                    start: grid.First(x => x.Value == '@').Point,
                    end: grid.First(x => x.Value == 'S').Point)
                )
            )
            .Select(region =>
                region.Sum(g => AStar(g.grid, g.start, g.end))
            )
            .Aggregate((acc, region) => acc * region)}";

    public string SolvePart2(string input)
        => $"{input
            .Split(Environment.NewLine + Environment.NewLine)
            .Select(Grid<char>.FromString)
            .Select(region => (region, robots: (List<(Point Start, Point Storage)>)[..
                    region.Where(x => x.Value is '@').Select(x => x.Point).OrderBy(p => p.X).Zip(
                    region.Where(x => x.Value is 'S').Select(x => x.Point).OrderBy(p => p.X))]))
            .Select(region =>
                BroadcastMode(region.region, region.robots, 0)
            )
            .Aggregate((acc, region) => acc * region)}";
}