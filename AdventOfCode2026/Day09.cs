using AdventOfCode2026.Utilities;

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
        { "TestInput1", "ExpectedOutput1" },
        { "TestInput2", "ExpectedOutput2" }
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

    public string SolvePart1(string input)
    {
        var pcb = Grid<char>.FromString(input);

        Queue<Point> damaged = new(pcb.Where(x => x.Value == '.').Select(x => x.Point));
        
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
                break;

            List<char> options = ['|', '-', 'F', '7', 'L', 'J'];

            bool wallLeft        = pos.X == 0              || (pcb[pos + (-1, 0)] is '#' or '|' or '7' or 'J');
            bool wallRight       = pos.X == pcb.Width  - 1 || (pcb[pos + (1,  0)] is '#' or '|' or 'F' or 'L');
            bool wallAbove       = pos.Y == 0              || (pcb[pos + (0, -1)] is '#' or '-' or 'L' or 'J');
            bool wallBelow       = pos.Y == pcb.Height - 1 || (pcb[pos + (0,  1)] is '#' or '-' or 'F' or '7');
            bool connectionLeft  = pos.X >  0              && (pcb[pos + (-1, 0)] is        '-' or 'F' or 'L');
            bool connectionRight = pos.X <  pcb.Width - 1  && (pcb[pos + (1,  0)] is        '-' or '7' or 'J');
            bool connectionAbove = pos.Y >  0              && (pcb[pos + (0, -1)] is        '|' or 'F' or '7');
            bool connectionBelow = pos.Y <  pcb.Height - 1 && (pcb[pos + (0,  1)] is        '|' or 'L' or 'J');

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

            if (options.Count == 1)
                pcb[pos] = options[0];
            else
                damaged.Enqueue(pos);
        }

        //Console.WriteLine();
        //Console.WriteLine();
        //Console.WriteLine(pcb.ToString());
        //Console.WriteLine();

        long total = 0;
        foreach ((Point p, char c) in pcb)
        {
            long baseTime = printTimes[c];
            long positionFactor = 1 + p.Y + 1000 * p.X;
            total += baseTime * positionFactor;
        }

        return $"{total}";
    }

    public string SolvePart2(string input)
    {
        return $"{string.Empty}";
    }
}