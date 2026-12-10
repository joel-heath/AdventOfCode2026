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
        { "TestInput1", "ExpectedOutput1" },
        { "TestInput2", "ExpectedOutput2" }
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

    public string SolvePart1(string input)
        =>$"{input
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
    {
        // my part 2 prediction:
        // something about signal interference,
        // every robot in the same region recieves the same instruction

        return $"{string.Empty}";
    }
}