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
        { "F-7\r\n|#|\r\nL-J", "50104" },
        { "...\r\n|#|\r\n...", "50104" },
        { "....\r\n....", "idk" },

        { "...#..\r\n......\r\nF...F.\r\nL..7..\r\n......\r\n...#..", "662985" },
        { "..........\r\n.|.F..|...\r\n..|....-..\r\n...L.F-..J\r\nL...#...-.\r\n.....-...|\r\n..7#L..|..\r\n|.........\r\n..||..-.-.\r\n..........", "2663193" }
    };

    private Dictionary<char, int> printTimes = new()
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

    private Dictionary<char, Point[]> traceDeltas = new()
    {
        { '|', [(0, -1), (0,  1)] },
        { '-', [(1,  0), (-1, 0)] },
        { 'F', [(1,  0), (0,  1)] },
        { '7', [(-1, 0), (0,  1)] },
        { 'L', [(1,  0), (0, -1)] },
        { 'J', [(-1, 0), (0, -1)] }
    };

    private long CalculatePrintTime(Grid<char> pcb)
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

    private List<char> GetTraceOptions(Grid<char> pcb, Point pos, bool mustExtendCircuit = false)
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

        if (mustExtendCircuit)
            options.RemoveAll(c => !ExtendsExistingCircuit(pcb, pos, c));

        return options;
    }

    private bool ExtendsExistingCircuit(Grid<char> pcb, Point pos, char trace)
    {
        bool connectionLeft = pos.X > 0 && (pcb[pos + (-1, 0)] is '-' or 'F' or 'L');
        bool connectionRight = pos.X < pcb.Width - 1 && (pcb[pos + (1, 0)] is '-' or '7' or 'J');
        bool connectionAbove = pos.Y > 0 && (pcb[pos + (0, -1)] is '|' or 'F' or '7');
        bool connectionBelow = pos.Y < pcb.Height - 1 && (pcb[pos + (0, 1)] is '|' or 'L' or 'J');

        return trace switch
        {
            '|' => connectionAbove || connectionBelow,
            '-' => connectionLeft  || connectionRight,
            'F' => connectionBelow || connectionRight,
            '7' => connectionBelow || connectionLeft,
            'L' => connectionAbove || connectionRight,
            'J' => connectionAbove || connectionLeft,
            _ => throw new UnreachableException()
        };
    }

    private bool FillInObviousTraces(Grid<char> pcb, Queue<Point> damaged)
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
            else if (options.Count == 0) // invalid solution, no point continuing
                return false;
            else
                damaged.Enqueue(pos);
        }

        return true;
    }

    private Grid<char>? FillInAllTraces(Grid<char> pcb, Queue<Point> damaged)
    {
        if (!FillInObviousTraces(pcb, damaged))
            return null;

        // If we filled them all in woohoo! we're done
        if (damaged.Count == 0)
        {
            // first check that its one loop
            HashSet<Point> unseen = [.. pcb.Where(x => x.Value != '#').Select(x => x.Point)];
            HashSet<Point> seen = [];

            Point prev = (-1, -1);
            Point curr = unseen.First();
            while (true)
            {
                unseen.Remove(curr);
                if (!seen.Add(curr))
                {
                    if (unseen.Count == 0) // we have a single closed loop !
                        return pcb;
                    else                   // we don't.
                        return null;
                }

                Point next = traceDeltas[pcb[curr]]
                    .Select(d => curr + d)
                    .First(p => p != prev);

                prev = curr;
                curr = next;
            }
        }

        // Check if the current state is invalid (any positions with no trace options)
        if (damaged.Select(p => GetTraceOptions(pcb, p)).Any(o => o.Count == 0))
            return null;
        
        // Otherwise, pick ONE place to set, then recurse.
        // Pick somewhere with minimum options (hopefully only 2 or sumn)
        (Point pos, List<char> options) = damaged
            .Select(p => (p, o: GetTraceOptions(pcb, p, mustExtendCircuit: true)))
            .Where(p => p.o.Count > 0)
            .MinBy(x => x.o.Count);

        foreach (char trace in options)
        {
            Queue<Point> newDamaged = new(damaged);
            Grid<char> newPcb = pcb.ToGrid();
            newPcb[pos] = trace;
            var res = FillInAllTraces(newPcb, newDamaged);
            if (res is not null) // we successfully filled all options
                return res;
        }

        return null;
    }

    public string SolvePart1(string input)
    {
        var pcb = Grid<char>.FromString(input);
        Queue<Point> damaged = new(pcb.Where(x => x.Value == '.').Select(x => x.Point));
        FillInObviousTraces(pcb, damaged);

        return $"{CalculatePrintTime(pcb)}";
    }

    public string SolvePart2(string input)
    {
        var pcb = Grid<char>.FromString(input);
        Queue<Point> damaged = new(pcb.Where(x => x.Value == '.').Select(x => x.Point));
        pcb = FillInAllTraces(pcb, damaged)!;

        //Console.WriteLine();
        //Console.WriteLine(pcb);
        //Console.WriteLine();
        
        return $"{CalculatePrintTime(pcb)}";

    }
}