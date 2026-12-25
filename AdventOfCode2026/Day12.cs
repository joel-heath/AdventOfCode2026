using AdventOfCode2026.Utilities;
using System.Diagnostics;

namespace AdventOfCode2026;

public enum EntryPoint { North, East, South, West }

public record Room
{
    public char Label { get; init; }
    public Grid<char> Recursive { get; init; }
    public Grid<char> Mundane { get; init; }
    private readonly long[,] distanceMap;

    public long this[EntryPoint from, EntryPoint to]
    {
        get => distanceMap[(int)from, (int)to];
    }

    public EntryPoint GetEntryPoint(Point point)
    {
        for (EntryPoint ep = 0; (int)ep < 4; ep++)
            if (point == GetPoint(ep))
                return ep;

        throw new Exception($"{point} was not an Entry Point");
    }

    public Point GetPoint(EntryPoint entryPoint)
        => entryPoint switch
        {
            EntryPoint.North => (Mundane.Width / 2, 0),
            EntryPoint.East => (0, Mundane.Width / 2),
            EntryPoint.South => (Mundane.Width / 2, Mundane.Width - 1),
            EntryPoint.West => (Mundane.Width - 1, Mundane.Width / 2),
            _ => throw new InvalidOperationException()
        };

    private long DistanceTo(Point start, Point end)
    {
        HashSet<Point> visited = [];
        Queue<(Point, int)> frontier = [];
        frontier.Enqueue((start, 0));

        while (frontier.TryDequeue(out var el))
        {
            (Point point, int distance) = el;
            if (point == end) return distance;

            visited.Add(point);

            foreach (var next in Mundane.Neighbours(point)
                .Where(n => Mundane[n] != '#')
                .Where(n => !visited.Contains(n)))
                frontier.Enqueue((next, distance + 1));
        }

        return long.MaxValue;
    }

    public Room(char label, Grid<char> recursive, Grid<char> mundane)
    {
        Label = label;
        Recursive = recursive;
        Mundane = mundane;
        distanceMap = new long[4, 4];

        for (int start = 0; start < 4; start++)
        {
            for (int end = 0; end < 4; end++)
            {
                Point s = GetPoint((EntryPoint)start);
                Point e = GetPoint((EntryPoint)end);

                distanceMap[start, end] = DistanceTo(s, e);
            }
        }
    }
}

// should essentially implement the interface of Grid<Room> without actually storing a Grid<Room>

// THIS WHOLE THING MANAGES THREE POINT DOMAINS AT ONCE:
// 1. CHARACTERS, LIKE 0 '.', 1 '#', ...
// 2. ROOMS,      LIKE 0  T,  1  q, ...
// 3. RELATIVE,   char index relative inside a room rather than whole grid
// characters is assumed the default for indexing

public class Workshop
{
    // starting with T, perform 9 recusrive expansions + deploy in mundane mode
    const int EXPANSIONS = 10;
    private readonly Dictionary<char, Room> rooms;

    public int RoomWidth { get; } // width of a room
    public long RoomCount { get; } // no. of rooms / width in rooms
    public long CharacterWidth { get; } // width in characters

    public Point CharacterToRoom(Point charPoint) => (charPoint.X / RoomWidth, charPoint.Y / RoomWidth);
    public Point RoomToCharacter(Point roomPoint) => (roomPoint.X * RoomWidth, roomPoint.Y * RoomWidth); // gives the charIndex of the top left character in the room

    public Room GetRoomByRoomIndex(long x, long y) => GetRoomByRoomIndex((x, y));
    public Room GetRoomByRoomIndex(Point p) => GetRoomByCharIndex(RoomToCharacter(p));

    public Room GetRoomByCharIndex(long x, long y) => GetRoomByCharIndex((x, y));
    public Room GetRoomByCharIndex(Point p) => (Room)GetCharOrRoom(p, EXPANSIONS).Value;

    public Room this[long x, long y] => this[(x, y)];
    public Room this[Point p] => GetRoomByCharIndex(p);

    public IEnumerable<(Point p, Room r, EntryPoint ep)> Neighbours(Point charIndex)
        => CharacterToRoom(charIndex)
            .Adjacents()
            .Select((p, i) => (p, ep:(EntryPoint)i))
            .Where(n => 0 <= n.p.X && n.p.X < RoomCount)
            .Where(n => 0 <= n.p.Y && n.p.Y < RoomCount)
            .Select(n => (RoomToCharacter(n.p), GetRoomByRoomIndex(n.p), n.ep));

    // each given as char indices
    public (Point p, Room r) ConnectingRoom(Point point, EntryPoint ep)
    {
        Room room = GetRoomByCharIndex(point);
        Point relative = room.GetPoint(ep);
        Point characterStart = (point.X / RoomWidth * RoomWidth, point.Y / RoomWidth * RoomWidth);
        Point character = characterStart + relative;

        Point connecting = character + (ep switch
        {
            EntryPoint.North => (0, -1),
            EntryPoint.East => (1, 0),
            EntryPoint.South => (0, 1),
            EntryPoint.West => (-1, 0),
            _ => throw new UnreachableException()
        });

        return (connecting, GetRoomByCharIndex(connecting));
    }

    readonly union CharOrRoom(char, Room);
    private CharOrRoom GetCharOrRoom(Point point, int expansions)
    {
        if (expansions == 0) return 'T';

        var xPrev = point.X / RoomWidth;
        var yPrev = point.Y / RoomWidth;

        CharOrRoom cor = GetCharOrRoom((xPrev, yPrev), expansions - 1);
        if (cor is Room r) return r;

        char label = (char)cor.Value;
        Room room = rooms[label];

        if (expansions == 1) return room;

        // find the relative position
        long x = point.X % RoomWidth;
        long y = point.Y % RoomWidth;

        return room.Recursive[x, y];
    }


    public char GetCharacter(Point point)
    {
        // find its relative position first
        long x = point.X % RoomWidth;
        long y = point.Y % RoomWidth;

        var xPrev = point.X / RoomWidth;
        var yPrev = point.Y / RoomWidth;

        // that position within the computed grid
        char label = GetChar((xPrev, yPrev), EXPANSIONS - 1);
        Grid<char> room = rooms[label].Mundane;

        return room[x, y];
    }

    private char GetChar(Point point, int expansions)
    {
        if (expansions == 0) return 'T';

        var xPrev = point.X / RoomWidth;
        var yPrev = point.Y / RoomWidth;

        char label = GetChar((xPrev, yPrev), expansions - 1);
        Grid<char> room = rooms[label].Recursive;

        // find the relative position
        long x = point.X % RoomWidth;
        long y = point.Y % RoomWidth;

        return room[x, y];
    }

    public Workshop(string input)
    {
        rooms = input.Split(Environment.NewLine + Environment.NewLine + Environment.NewLine)
            .Select(room => room.Blocks())
            .Select(room => new Room(
                room[0][6],
                Grid<char>.FromString(room[1]),
                Grid<char>.FromString(room[2])))
            .ToDictionary(room => room.Label, room => room);

        // calculate the full size of the thing

        // every room is the same and is square
        Room r = rooms.Values.First();
        RoomWidth = r.Recursive.Width;

        // expansions | total recusrive size
        // 0 | 1 = roomWidth ^ 0
        // 1 | roomWidth
        // 2 | roomWidth ^ 2
        // ...
        // then we add one for the mundane expansion. expansions = 10 instead of 9

        CharacterWidth = (long)Math.Pow(RoomWidth, EXPANSIONS);
        RoomCount = CharacterWidth / RoomWidth;

        // WE NEED: map a point which is guaranteed to be an entryPoint of a room to the otherRoom it connects to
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
        Workshop workshop = new(input);

        // start poses are the midpoints of every left room
        IEnumerable<Point> startPoses =
            Utils.Range(workshop.RoomCount)
            .Select(index => index * workshop.RoomWidth)
            .Select(startY => (Point)(0, startY + workshop.RoomWidth / 2));

        // endPoses are the same but with ending X
        IEnumerable<Point> endPoses = startPoses.Select(p => (Point)(workshop.CharacterWidth - 1, p.Y));

        // perhaps more useful to have an isEnd function
        bool IsEnd(Point p) => p.X == workshop.CharacterWidth - 1 && p.Y % workshop.RoomWidth == workshop.RoomWidth / 2;

        long Heuristic(Point p)
        {
            // manhatten to nearest goal
            long before = p.Y / workshop.RoomWidth * workshop.RoomWidth;
            long after = before + workshop.RoomWidth;
            long closest = p.Y - before < workshop.RoomWidth / 2 ? before : after;

            long dx = (workshop.CharacterWidth - 1) - p.X;
            long dy = Math.Abs(p.Y - closest);

            return dx + dy;
        }

        // super-source and super-sink A*
        Dictionary<Point, long> memo = [];

        PriorityQueue<(Point pos, EntryPoint ep, long cost), long> frontier = new();
        foreach (var startPos in startPoses)
        {
            memo[startPos] = 0;
            frontier.Enqueue((startPos, EntryPoint.West, 0), Heuristic(startPos));
        }

        Console.WriteLine("Calculated start poses");

        while (frontier.TryDequeue(out var x, out _))
        {
            (Point pos, EntryPoint entryPoint, long cost) = x;

            if (cost > memo[pos]) continue;

            if (pos.X == workshop.CharacterWidth - 1)
                return $"{cost}";

            Room room = workshop[pos];
            foreach (var (p, r, ep) in workshop.Neighbours(pos))
            {
                long g = cost + room[entryPoint, ep];
                if (memo.TryGetValue(p, out long seenIn) && seenIn <= g) continue;

                EntryPoint newEp = (EntryPoint)((int)(ep + 2) % 4);

                memo[p] = g;
                frontier.Enqueue((p, newEp, g), g + Heuristic(p));
            }
        }

        throw new UnreachableException();
    }

    public string SolvePart2(string input)
    {
        return $"{string.Empty}";
    }
}