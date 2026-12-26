using AdventOfCode2026.Utilities;

namespace AdventOfCode2026;

public enum EntryPoint { North, East, South, West }

public abstract record Room(char Label)
{
    private readonly long[,] distanceMap = new long[4, 4];

    public long this[EntryPoint from, EntryPoint to] => distanceMap[(int)from, (int)to];

    protected abstract int Width { get; }
    protected abstract long DistanceTo(EntryPoint from, EntryPoint to);

    public Point GetPoint(EntryPoint entryPoint)
        => entryPoint switch
        {
            EntryPoint.North => (Width / 2, 0),
            EntryPoint.East => (Width - 1, Width / 2),
            EntryPoint.South => (Width / 2, Width - 1),
            EntryPoint.West => (0, Width / 2),
            _ => throw new InvalidOperationException()
        };

    public EntryPoint GetEntryPoint(Point point)
    {
        for (EntryPoint ep = 0; (int)ep < 4; ep++)
            if (point == GetPoint(ep))
                return ep;

        throw new Exception($"{point} was not an Entry Point");
    }

    protected void ConstructDistanceMap()
    {
        for (int start = 0; start < 4; start++)
            for (int end = 0; end < 4; end++)
                distanceMap[start, end] = DistanceTo((EntryPoint)start, (EntryPoint)end);
    }
}

public record MundaneRoom : Room
{
    public Grid<char> Grid { get; }

    protected override int Width { get => Grid.Width; }

    protected override long DistanceTo(EntryPoint from, EntryPoint to)
    {
        Point start = GetPoint(from);
        Point end = GetPoint(to);
        
        HashSet<Point> visited = [];
        Queue<(Point, int)> frontier = [];
        frontier.Enqueue((start, 0));

        while (frontier.TryDequeue(out var el))
        {
            (Point point, int distance) = el;
            if (point == end) return distance;

            visited.Add(point);

            foreach (var next in Grid.Neighbours(point)
                .Where(n => Grid[n] != '#')
                .Where(n => !visited.Contains(n)))
                frontier.Enqueue((next, distance + 1));
        }

        return long.MaxValue;
    }

    public MundaneRoom(char label, Grid<char> grid) : base(label)
    {
        Grid = grid;
        ConstructDistanceMap();
    }
}

public record RecursiveRoom : Room
{
    public Grid<Room> Grid { get; }

    protected override int Width => Grid.Width;

    private (Point p, EntryPoint ep) Neighbour(Point p, EntryPoint ep)
    {
        EntryPoint opposite = (EntryPoint)((int)(ep + 2) % 4);

        Point neighbour = p + ep switch
        {
            EntryPoint.North => (0, -1),
            EntryPoint.East => (1, 0),
            EntryPoint.South => (0, 1),
            EntryPoint.West => (-1, 0),
            _ => throw new InvalidOperationException()
        };

        return (neighbour, opposite);
    }

    protected override long DistanceTo(EntryPoint from, EntryPoint to)
    {
        Point start = GetPoint(from);
        Point end = GetPoint(to);

        HashSet<(Point, EntryPoint)> visited = [];
        PriorityQueue<(Point, EntryPoint), long> frontier = new();
        frontier.Enqueue((start, from), 0);

        while (frontier.TryDequeue(out var state, out long distance))
        {
            if (state == (end, to)) return distance;
            if (!visited.Add(state)) continue;

            (Point point, EntryPoint entryPoint) = state;
            Room room = Grid[point];

            // stay in the same room but go to another exit
            foreach (EntryPoint ep in Utils.Range(4)
                .Select(i => (EntryPoint)i)
                .Where(ep => ep != entryPoint)
                .Where(ep => room[entryPoint, ep] < long.MaxValue) // cheeky optimisation
                .Where(ep => !visited.Contains((point, ep))))
                frontier.Enqueue((point, ep), distance + room[entryPoint, ep]);

            // go to the neighbouring room
            (Point p2, EntryPoint ep2) = Neighbour(point, entryPoint);
            if (Grid.Contains(p2) && !visited.Contains((p2, ep2)))
                frontier.Enqueue((p2, ep2), distance + room[entryPoint, ep2]);
        }

        return long.MaxValue;
    }

    public RecursiveRoom(char label, Grid<Room> grid) : base(label)
    {
        Grid = grid;
        ConstructDistanceMap();
    }
}

public class Day12 : IDay
{
    public int Day => 12;
    public Dictionary<string, string> UnitTestsP1 { get; } = new()
    {
        { "Room \"T\":\r\n\r\n92tt9\r\n2929t\r\nTTt2T\r\nttt29\r\n99t9t\r\n\r\n##.##\r\n##..#\r\n..#..\r\n#...#\r\n##.##\r\n\r\n\r\nRoom \"t\":\r\n\r\nt9tt9\r\n9t2tt\r\nt9t9t\r\ntt22t\r\n9tt29\r\n\r\n##.##\r\n##..#\r\n..#..\r\n#..##\r\n##.##\r\n\r\n\r\nRoom \"9\":\r\n\r\n92229\r\nttt9t\r\nt2ttt\r\nt9t29\r\n9tt9t\r\n\r\n##.##\r\n###.#\r\n..#..\r\n#.###\r\n##.##\r\n\r\n\r\nRoom \"2\":\r\n\r\n92299\r\n222t2\r\n222t2\r\n9t222\r\n29229\r\n\r\n##.##\r\n#..##\r\n..#..\r\n##..#\r\n##.##", "19472200" }
    };
    public Dictionary<string, string> UnitTestsP2 { get; } = new()
    {
        { "TestInput1", "ExpectedOutput1" },
        { "TestInput2", "ExpectedOutput2" }
    };

    public string SolvePart1(string input)
    {
        Dictionary<char, (MundaneRoom Mundane, Grid<char> Recursive)> rooms = input.Split(Environment.NewLine + Environment.NewLine + Environment.NewLine)
            .Select(room => room.Blocks())
            .Select(room => (
                    Mundane: new MundaneRoom(room[0][6], Grid<char>.FromString(room[2])),
                    Recursive: Grid<char>.FromString(room[1])))
            .ToDictionary(room => room.Mundane.Label, room => room);

        const int EXPANSIONS = 10;

        Dictionary<char, Room> current = rooms.ToDictionary(kvp => kvp.Key, kvp => (Room)kvp.Value.Mundane);

        foreach (var _ in Utils.Range(EXPANSIONS - 1))
            current = rooms.ToDictionary(kvp => kvp.Key, kvp => (Room)new RecursiveRoom(kvp.Key, kvp.Value.Recursive.ToGrid(label => current[label])));

        return $"{current['T'][EntryPoint.West, EntryPoint.East]}";
    }

    public string SolvePart2(string input)
    {
        return $"{string.Empty}";
    }
}