using AdventOfCode2026.Utilities;
using System.Data;
using System.Threading.Tasks.Dataflow;

namespace AdventOfCode2026;

public class Day06 : IDay
{
    public int Day => 6;
    public Dictionary<string, string> UnitTestsP1 { get; } = new()
    {
        { "7-8\r\n6-9,8\r\n1-4,6\r\n5-7,6,2\r\n9-2,4\r\n3-1\r\n8-3", "6" },
    };
    public Dictionary<string, string> UnitTestsP2 { get; } = new()
    {
        { "TestInput1", "ExpectedOutput1" },
        { "TestInput2", "ExpectedOutput2" }
    };

    private Point[] dneighbours = [(1, 0), (1, 1), (-1, 0), (0, -1)];

    public string SolvePart1(string input)
    {
        Dictionary<long, HashSet<long>> connections =
            input.Split(Environment.NewLine)
                .Select(line => line.Split('-'))
                .ToDictionary(
                    line => long.Parse(line[0]),
                    line => line[1]
                        .Split(',')
                        .Select(long.Parse)
                        .ToHashSet());

        (long, HashSet<long>)[] frozenConns = [.. connections.Select(kvp => (kvp.Key, kvp.Value))];
        foreach (var (a, aConns) in frozenConns)
        {
            foreach (var b in aConns)
            {
                if (connections.TryGetValue(b, out var bConns))
                    bConns.Add(a);
                else
                    connections.Add(b, [a]);
            }
        }

        // foreach (var (light, conns) in connections)
        //    Console.WriteLine($"{light}: {string.Join(',', conns)}");

        InfiniteGrid<long> grid = new();
        grid[0, 0] = connections.Keys.First();
        var remaining = new Queue<long>(connection.Keys);
        while (remaining.TryDequeue(out long light))
        {
            HashSet<long> conns = [..connections[light]];

            Console.WriteLine($"{light}: {string.Join(',', conns)}");
            if (grid.TryGetPoint(light, out Point pos))
            {
                (Point p, long? l)[] neighbours = [..
                    dneighbours.Select(d => pos + d)
                        .Select<Point, (Point, long?)>(n => (n, grid.TryGetValue(n, out long l) ? l : null))
                ];

                foreach (var (p, maybeLight) in neighbours)
                {
                    if (maybeLight.HasValue)
                    {
                        var l = maybeLight.Value;
                        conns.Remove(l);
                    }
                    else if (conns.Count > 0)
                    {
                        var c = conns.First();
                        conns.Remove(c);
                        grid[p] = c;
                    }
                }
            }
            else
                remaining.Enqueue(light);
        }

        // ====
        Console.WriteLine();
        Console.WriteLine($"Width: {grid.Width}");
        Console.WriteLine($"Height: {grid.Height}");
        Console.WriteLine();

        for (long y = grid.MinY; y < grid.MaxY; y++)
        {
            for (long x = grid.MinX; x < grid.MaxX; x++)
            {
                if (grid.TryGetValue((x, y), out long n))
                    Console.Write(n);
                else
                    Console.Write(' ');

                if (x != grid.MaxX - 1)
                    Console.Write("--");

            }
            Console.WriteLine();
            Console.WriteLine(string.Concat(Enumerable.Repeat("|  ", (int)grid.Width)));
        }
        
        Console.WriteLine();
        Console.ReadKey();
        // ===

        return $"{grid[grid.MinX + grid.Width / 2, grid.MinY + grid.Height / 2]}";
    }

    public string SolvePart2(string input)
    {
        return $"{string.Empty}";
    }
}