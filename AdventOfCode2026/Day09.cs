using AdventOfCode2026.Utilities;
using System.Diagnostics;

namespace AdventOfCode2026;

public class Day09 : IDay
{
    public int Day => 9;
    public Dictionary<string, string> UnitTestsP1 { get; } = new()
    {
        { "F-7\r\n|#|\r\nL-J", "50104" },
        { "...#..\r\n......\r\nF...F.\r\nL..7..\r\n......\r\n...#..", "290521" },
        { "..........\r\n.|.F..|...\r\n..|....-..\r\n...L.F-..J\r\nL...#...-.\r\n.....-...|\r\n..7#L..|..\r\n|.........\r\n..||..-.-.\r\n..........", "1853455" }
    };
    public Dictionary<string, string> UnitTestsP2 { get; } = new()
    {
        { "F7F7\r\n..||\r\n...|\r\nL..J", "idk" },
        { "...\r\n|#|\r\n...", "50104" },
        { "....\r\n....", "idk" },
        { "...#..\r\n......\r\nF...F.\r\nL..7..\r\n......\r\n...#..", "662985" },
        { "..........\r\n.|.F..|...\r\n..|....-..\r\n...L.F-..J\r\nL...#...-.\r\n.....-...|\r\n..7#L..|..\r\n|.........\r\n..||..-.-.\r\n..........", "2663193" }
    };

    readonly static Dictionary<char, int> printTimes = new()
    {
        { '#', 0 },
        { '.', 0 },
        { '|', 2 },
        { '-', 3 },
        { 'F', 5 },
        { '7', 7 },
        { 'L', 11 },
        { 'J', 13 }
    };

    readonly static Dictionary<char, Point[]> traceDeltas = new()
    {
        { '|', [(0, -1), (0,  1)] },
        { '-', [(1,  0), (-1, 0)] },
        { 'F', [(1,  0), (0,  1)] },
        { '7', [(-1, 0), (0,  1)] },
        { 'L', [(1,  0), (0, -1)] },
        { 'J', [(-1, 0), (0, -1)] }
    };

    static long CalculatePrintTime(Grid<char> pcb)
    {
        long total = 0;
        foreach ((Point p, char c) in pcb)
        {
            long baseTime = printTimes[c];
            long positionFactor = 1 + p.Y + 1000 * p.X;
            total += baseTime * positionFactor;
        }

        return total;
    }

    static List<char> GetTraceOptions(Grid<char> pcb, Point pos, DisjointSet<Point>? circuits = null)
    {
        List<char> options = ['|', '-', 'F', '7', 'L', 'J'];

        bool wallLeft = pos.X == 0 || (pcb[pos + (-1, 0)] is '#' or '|' or '7' or 'J');
        bool wallRight = pos.X == pcb.Width - 1 || (pcb[pos + (1, 0)] is '#' or '|' or 'F' or 'L');
        bool wallAbove = pos.Y == 0 || (pcb[pos + (0, -1)] is '#' or '-' or 'L' or 'J');
        bool wallBelow = pos.Y == pcb.Height - 1 || (pcb[pos + (0, 1)] is '#' or '-' or 'F' or '7');
        bool connectionLeft = pos.X > 0 && (pcb[pos + (-1, 0)] is '-' or 'F' or 'L');
        bool connectionRight = pos.X < pcb.Width - 1 && (pcb[pos + (1, 0)] is '-' or '7' or 'J');
        bool connectionAbove = pos.Y > 0 && (pcb[pos + (0, -1)] is '|' or 'F' or '7');
        bool connectionBelow = pos.Y < pcb.Height - 1 && (pcb[pos + (0, 1)] is '|' or 'L' or 'J');

        if (wallLeft)
        {
            options.Remove('-');
            options.Remove('7');
            options.Remove('J');
        }
        if (wallRight)
        {
            options.Remove('-');
            options.Remove('F');
            options.Remove('L');
        }
        if (wallAbove)
        {
            options.Remove('|');
            options.Remove('L');
            options.Remove('J');
        }
        if (wallBelow)
        {
            options.Remove('|');
            options.Remove('F');
            options.Remove('7');
        }
        if (connectionLeft)
        {
            options.Remove('|');
            options.Remove('F');
            options.Remove('L');
        }
        if (connectionRight)
        {
            options.Remove('|');
            options.Remove('7');
            options.Remove('J');
        }
        if (connectionAbove)
        {
            options.Remove('-');
            options.Remove('F');
            options.Remove('7');
        }
        if (connectionBelow)
        {
            options.Remove('-');
            options.Remove('L');
            options.Remove('J');
        }

        if (circuits is null || circuits.SetCount == 2)
            return options;

        // Does our addition close a circuit while other unconnected traces exist?
        // If so we remove that option
        // i.e. does our connection connect two points in the same set
        // Unless there are only two sets left, then we're doign the final connection yippeee

        if (options.Contains('-') && circuits.AreConnected(pos + (-1, 0), pos + (1, 0)))
            options.Remove('-');
        if (options.Contains('|') && circuits.AreConnected(pos + (0, -1), pos + (0, 1)))
            options.Remove('|');
        if (options.Contains('F') && circuits.AreConnected(pos + (1,  0), pos + (0, 1)))
            options.Remove('F');
        if (options.Contains('7') && circuits.AreConnected(pos + (-1, 0), pos + (0, 1)))
            options.Remove('7');
        if (options.Contains('L') && circuits.AreConnected(pos + (1,  0), pos + (0, -1)))
            options.Remove('L');
        if (options.Contains('J') && circuits.AreConnected(pos + (-1, 0), pos + (0, -1)))
            options.Remove('J');

        return options;
    }

    static bool FillInObviousTraces(Grid<char> pcb, Queue<Point> damaged, DisjointSet<Point>? circuits = null)
    {
        int watchdogCounter = 0;
        int watchdogTarget = damaged.Count;

        while (damaged.TryDequeue(out Point pos))
        {
            watchdogCounter++;
            if (damaged.Count < watchdogTarget)
            {
                watchdogTarget = damaged.Count;
                watchdogCounter = 0;
            }
            if (watchdogCounter > damaged.Count)
            {
                damaged.Enqueue(pos);
                break;
            }

            List<char> options = GetTraceOptions(pcb, pos);

            if (options.Count == 1)
                pcb[pos] = options[0];
            else
                damaged.Enqueue(pos);
        }

        return true;
    }

    public string SolvePart1(string input)
    {
        var pcb = Grid<char>.FromString(input);
        Queue<Point> damaged = new(pcb.Where(x => x.Value == '.').Select(x => x.Point));
        FillInObviousTraces(pcb, damaged);

        return $"{CalculatePrintTime(pcb)}";
    }

    static void FindInitialCircuits(Grid<char> pcb, DisjointSet<Point> circuits, Point a, HashSet<Point> unUnioned)
    {
        unUnioned.Remove(a);
        foreach (var b in traceDeltas[pcb[a]]
            .Select(d => a + d)
            .Where(pcb.Contains)
            .Where(b => pcb[b] is not ('#' or '.')))
        {
            if (!circuits.Union(a, b, autoAdd: false)) continue;
            FindInitialCircuits(pcb, circuits, b, unUnioned);
        }
    }

    public string SolvePart2(string input)
    {
        var pcb = Grid<char>.FromString(input);
        Queue<Point> damaged = new(pcb.Where(x => x.Value is '.').Select(x => x.Point));

        DisjointSet<Point> circuits = new(pcb.Where(x => x.Value is not '#').Select(x => x.Point));
        HashSet<Point> unUnioned = [.. pcb.Where(x => x.Value is not ('#' or '.')).Select(x => x.Point)];
        foreach (Point pos in (Point[])[..unUnioned])
        {
            if (!unUnioned.Contains(pos)) continue;
            FindInitialCircuits(pcb, circuits, pos, unUnioned);
        }

        FillInObviousTraces(pcb, damaged, circuits);

        Console.Write(Environment.NewLine + pcb.ToString());
        Console.ReadKey();

        return $"{CalculatePrintTime(pcb)}";

    }
}