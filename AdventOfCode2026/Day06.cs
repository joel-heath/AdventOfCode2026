using AdventOfCode2026.Utilities;
using System.Data;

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

    private readonly Point[] dneighbours = [(1, 0), (0, 1), (-1, 0), (0, -1)];

    public string SolvePart1(string input)
    {
        Dictionary<long, HashSet<long>> connsInProgress =
            input.Split(Environment.NewLine)
                .Select(line => line.Split('-'))
                .ToDictionary(
                    line => long.Parse(line[0]),
                    line => line[1]
                        .Split(',')
                        .Select(long.Parse)
                        .ToHashSet());

        (long, HashSet<long>)[] frozenConns = [.. connsInProgress.Select(kvp => (kvp.Key, kvp.Value))];
        foreach (var (a, aConns) in frozenConns)
        {
            foreach (var b in aConns)
            {
                if (connsInProgress.TryGetValue(b, out var bConns))
                    bConns.Add(a);
                else
                    connsInProgress.Add(b, [a]);
            }
        }

        Dictionary<long, List<long>> connections = connsInProgress.ToDictionary(kvp => kvp.Key, kvp => new List<long>(kvp.Value));


        // foreach (var (light, conns) in connections)
        //    Console.WriteLine($"{light}: {string.Join(',', conns)}");

        InfiniteGrid<long> grid = new();

        // Fill in edges
        long prev = -1;
        long curr = connections.First(l => l.Value.Count == 2).Key;
        Point currPos = (0, 0);
        grid[0, 0] = curr;
        foreach (var dir in dneighbours)
        {
            while (true)
            {
                currPos += dir;
                List<long> neighbours = connections[curr];
                // we need to find the neighbour that is NOT the previous one
                // AND that has only 3 connections (still on the edge, the internal one has 4)
                long next = neighbours
                    .Where(n => n != prev)
                    .First(n => connections[n].Count <= 3);

                grid[currPos] = next;
                prev = curr;
                curr = next;

                // we reached the next corner
                if (connections[curr].Count == 2)
                    break;
            }
        }

        //DrawGrid(grid);

        // Fill in middle
        for (long x = grid.MinX + 1; x < grid.MaxX; x++)
        {
            for (long y = grid.MinY + 1; y < grid.MaxY; y++)
            {
                // Look at light to the left
                long parent = grid[x - 1, y];

                // we are the only remaining connection to it
                grid[x, y] = connections[parent].First(c => !grid.Contains(c)); // inneficient, check neighbours instead
            }
        }

        // DrawGrid(grid);

        return $"{grid[grid.MinX + grid.Width / 2, grid.MinY + grid.Height / 2]}";
    }

    private static void DrawGrid(InfiniteGrid<long> grid, int pad=4)
    {
        Console.Clear();
        Console.WriteLine($"Width: {grid.Width}");
        Console.WriteLine($"Height: {grid.Height}");
        Console.WriteLine();

        for (long y = grid.MinY; y <= grid.MaxY; y++)
        {
            for (long x = grid.MinX; x <= grid.MaxX; x++)
            {
                if (grid.TryGetValue((x, y), out long n))
                    Console.Write($"{n}".PadRight(pad, '-'));
                else
                    Console.Write(new string(' ', pad));

                if (x != grid.MaxX)
                    Console.Write("--");

            }
            Console.WriteLine();
            if (y != grid.MaxY)
                Console.WriteLine(string.Concat(Enumerable.Repeat($"{new string(' ', (pad - 1) /  2)}|  {new string(' ', pad / 2)}", (int)grid.Width + 1)));
        }
        Console.WriteLine();
        Console.ReadKey();
    }

    public string SolvePart2(string input)
    {
        return $"{string.Empty}";
    }
}