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
        { "7-8\r\n6-9,8\r\n1-4,6\r\n5-7,6,2\r\n9-2,4\r\n3-1\r\n8-3", "12,22" },
    };

    private readonly Point[] dneighbours = [(1, 0), (0, 1), (-1, 0), (0, -1)];

    private static Dictionary<long, List<long>> CalculateConnections(string input)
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

        return connections.ToDictionary(kvp => kvp.Key, kvp => new List<long>(kvp.Value));
    }

    private InfiniteGrid<long> CreateGrid(Dictionary<long, List<long>> connections)
    {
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

        return grid;
    }

    public string SolvePart1(string input)
    {
        Dictionary<long, List<long>> connections = CalculateConnections(input);
        InfiniteGrid<long> grid = CreateGrid(connections);

        return $"{grid[grid.MinX + grid.Width / 2, grid.MinY + grid.Height / 2]}";
    }

    public string SolvePart2(string input)
    {
        Dictionary<long, List<long>> connections = CalculateConnections(input);
        InfiniteGrid<long> grid = CreateGrid(connections);

        (long id, Point correct1, Point correct2, Point correct3) = 
            UnitTestsP2.ContainsKey(input)
                ? (7, (11, 20), (10, 22), (12, 20))
                : (2026, (47, 30), (29, 59), (56, 35));


        grid = grid.Translate(correct1 - grid.PointOf(1));
        for (int i = 0; i < 4; i++)
        {
            grid = grid.RotateAbout(correct1);
            if (grid.PointOf(2) == correct2 && grid.PointOf(3) == correct3)
            {
                var pos = grid.PointOf(id);
                return $"{pos.X},{pos.Y}";
            }
        }

        grid = grid.Transpose();
        grid = grid.Translate(correct1 - grid.PointOf(1));
        for (int i = 0; i < 4; i++)
        {
            grid = grid.RotateAbout(correct1);
            if (grid.PointOf(2) == correct2 && grid.PointOf(3) == correct3)
            {
                var pos = grid.PointOf(id);
                return $"{pos:C}";
            }
        }

        return "Correct orientation and position not found";
    }
}