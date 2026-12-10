using AdventOfCode2026.Utilities;
using System.Collections;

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
    
    static long BroadcastMode(Grid<char> region, List<(Point Location, Point Storage)> initRobots)
    {
        Console.WriteLine("It's broadcastin' time.");

        static string MemoKey(List<(Point Location, Point Storage)> robots) => string.Join('|', robots.Select(r => $"{r.Location:C}"));
        Dictionary<string, long> memo = [];
        memo[MemoKey(initRobots)] = 0;
        long bestSoFar = long.MaxValue;
        
        Stack<(List<(Point Location, Point Storage)> Robots, long Instructions)> stack = [];
        stack.Push((initRobots, 0));

        while (stack.TryPop(out var x))
        {
            (List<(Point Location, Point Storage)> robots, long instructions) = x;

            if (instructions >= bestSoFar) continue;

            if (robots.All(r => r.Location == r.Storage))
            {
                if (instructions < bestSoFar) { bestSoFar = instructions; Console.WriteLine(bestSoFar); }
                continue;
            }

            if (instructions + 1 >= bestSoFar) continue;

            List<List<(Point Next, Point Storage)>> directions = deltas
                .Select(d => robots
                    .Select(r => (Current: r.Location, Next: r.Location + d, r.Storage))
                    .Select(r => (r.Current, Next: region[r.Next] == '#' ? r.Current : r.Next, r.Storage)))
                .Where(robots => robots.Any(r => r.Current != r.Next))
                .OrderByDescending(robots => robots.Sum(r => r.Next.DistanceTo(r.Storage)))
                .Select(robots => robots.Select(r => (r.Next, r.Storage)))
                .ToList2();

            foreach (var newRobots in directions)
            {
                if (memo.TryGetValue(MemoKey(newRobots), out long seen) && instructions + 1 >= seen) continue;
                memo[MemoKey(newRobots)] = instructions + 1;

                long lowerBound = newRobots.Max(r => r.Next.DistanceTo(r.Storage));
                if (instructions + 1 + lowerBound >= bestSoFar) continue;

                stack.Push((newRobots, instructions + 1));
            }
        }

        return bestSoFar;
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
                BroadcastMode(region.region, region.robots)
            )
            .Aggregate((acc, region) => acc * region)}";
}