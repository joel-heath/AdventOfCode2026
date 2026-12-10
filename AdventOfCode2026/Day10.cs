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

    static readonly Point[] deltas = [(0, -1), (0, 1), (-1, 0), (1, 0)];
    
    static Grid<long> BuildDistanceMap(Grid<char> region, List<Point> shelters)
    {
        Grid<long> distanceMap = region.ToGrid(_ => -1L);
        foreach (var shelter in shelters)
        {
            Queue<(Point, long)> frontier = [];

            distanceMap[shelter] = 0;
            frontier.Enqueue((shelter, 0));

            while (frontier.TryDequeue(out var x))
            {
                (Point pos, long dist) = x;

                foreach (var neighbour in region.Neighbours(pos).Where(p => region[p] != '#' && distanceMap[p] == -1))
                {
                    distanceMap[neighbour] = dist + 1;
                    frontier.Enqueue((neighbour, dist + 1));
                }
            }
        }

        return distanceMap;
    }

    static long IndividuallyAddressableMode(Grid<char> grid, Point start, Point end)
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

    static long BroadcastMode(Grid<char> region, List<(Point Location, Point Shelter)> initRobots)
    {
        static string MemoKey(List<(Point Location, Point Shelter)> robots) => string.Join('|', robots.Select(r => $"{r.Location:C}"));
        Dictionary<string, long> memo = [];

        Grid<long> distanceMap = BuildDistanceMap(region, [.. initRobots.Select(r => r.Shelter)]);

        PriorityQueue<(List<(Point Location, Point Shelter)> Robots, long Instructions), long> queue = new();
        queue.Enqueue((initRobots, 0), 0);

        while (queue.TryDequeue(out var x, out _))
        {
            (List<(Point Location, Point Shelter)> robots, long instructions) = x;

            if (robots.All(r => r.Location == r.Shelter))
                return instructions;

            List<List<(Point Next, Point Shelter)>> directions = deltas
                .Select(d => robots
                    .Select(r => (Current: r.Location, Next: r.Location + d, r.Shelter))
                    .Select(r => (r.Current, Next: region[r.Next] == '#' ? r.Current : r.Next, r.Shelter)))
                .Where(robots => robots.Any(r => r.Current != r.Next))
                .Select(robots => robots.Select(r => (r.Next, r.Shelter)))
                .ToList2();

            foreach (var newRobots in directions)
            {
                long g = instructions + 1;
                long h = newRobots.Max(r => distanceMap[r.Next]);
                long f = g + h;

                if (memo.TryGetValue(MemoKey(newRobots), out long seenIn) && seenIn <= g) continue;
                memo[MemoKey(newRobots)] = g;

                queue.Enqueue((newRobots, g), f);
            }
        }

        return -1;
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
                region.Sum(g => IndividuallyAddressableMode(g.grid, g.start, g.end))
            )
            .Aggregate((acc, region) => acc * region)}";

    public string SolvePart2(string input)
        => $"{input
            .Split(Environment.NewLine + Environment.NewLine)
            .Select(Grid<char>.FromString)
            .Select(region => (region, robots: (List<(Point Start, Point Shelter)>)[..
                    region.Where(x => x.Value is '@').Select(x => x.Point).OrderBy(p => p.X).Zip(
                    region.Where(x => x.Value is 'S').Select(x => x.Point).OrderBy(p => p.X))]))
            .Select(region =>
                BroadcastMode(region.region, region.robots)
            )
            .Aggregate((acc, region) => acc * region)}";
}