using AdventOfCode2026.Utilities;

namespace AdventOfCode2026;

record Room(char Label, Grid<char> Recursive, Grid<char> Mundane);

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
        Dictionary<char, Room> rooms =
            input.Split(Environment.NewLine + Environment.NewLine + Environment.NewLine)
                .Select(room => room.Blocks())
                .Select(room => new Room(
                    room[0][6],
                    Grid<char>.FromString(room[1]),
                    Grid<char>.FromString(room[2])))
                .ToDictionary(room => room.Label, room => room);

        // calculate the full size of the thing
        // starting with T, perform 9 recusrive expansions + deploy in mundane mode

        const int EXPANSIONS = 10;

        // every room is the same and is square
        Room r = rooms.Values.First();
        int roomWidth = r.Recursive.Width;

        // expansions | total recusrive size
        // 0 | 1 = roomWidth ^ 0
        // 1 | roomWidth
        // 2 | roomWidth ^ 2
        // ...
        // then we add one for the mundane expansion. expansions = 10 instead of 9

        long expandedSize = (long)Math.Pow(roomWidth, EXPANSIONS);

        // to find each character that spawned it mnultipels of logs ?

        char GetCharacter(Point point)
        {
            // find its relative position first
            long x = point.X % roomWidth;
            long y = point.Y % roomWidth;

            var xPrev = point.X / roomWidth;
            var yPrev = point.Y / roomWidth;

            // that position within the computed grid
            char label = GetChar((xPrev, yPrev), EXPANSIONS - 1);
            Grid<char> room = rooms[label].Mundane;

            return room[x, y];
        }
        char GetChar(Point point, int expansions)
        {
            if (expansions == 0) return 'T';

            var xPrev = point.X / roomWidth;
            var yPrev = point.Y / roomWidth;

            char label = GetChar((xPrev, yPrev), expansions - 1);
            Grid<char> room = rooms[label].Recursive;

            // find the relative position
            long x = point.X % roomWidth;
            long y = point.Y % roomWidth;

            return room[x, y];
        }

        List<Point> startPoses = [..
            Utils.Range(expandedSize)
                .Select(y => (Point)(0, y))
                .Select(p => (p, c: GetCharacter(p)))
                .Where(el => el.c == '.')
                .Select(el => el.p)];

        List<Point> endPoses = [..
            Utils.Range(expandedSize)
                .Select(y => (Point)(expandedSize - 1, y))
                .Select(p => (p, c: GetCharacter(p)))
                .Where(el => el.c == '.')
                .Select(el => el.p)];

        Console.WriteLine(startPoses.Count);
        Console.WriteLine(endPoses.Count);

        return $"{string.Empty}";
    }

    public string SolvePart2(string input)
    {
        return $"{string.Empty}";
    }
}