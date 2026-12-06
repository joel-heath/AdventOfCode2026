using AdventOfCode2026.Utilities;

namespace AdventOfCode2026;

public class Day01 : IDay
{
    public int Day => 1;
    public Dictionary<string, string> UnitTestsP1 { get; } = new()
    {
        { "57\r\n57\r\n55\r\n57\r\n76\r\n78\r\n57\r\n45\r\n43\r\n78\r\n43\r\n76\r\n43\r\n78\r\n57\r\n45\r\n57\r\n76\r\n43\r\n43\r\n76", "186276" },
    };
    public Dictionary<string, string> UnitTestsP2 { get; } = new()
    {
        { "57\r\n57\r\n55\r\n57\r\n76\r\n78\r\n57\r\n45\r\n43\r\n78\r\n43\r\n76\r\n43\r\n78\r\n57\r\n45\r\n57\r\n76\r\n43\r\n43\r\n76", "193050" },
    };

    public string SolvePart1(string input)
        => $"{input.Lines()
            .Select(long.Parse)
            .CountBy(n => n)
            .OrderByDescending(n => n.Value)
            .Select(n => n.Key)
            .Take(3)
            .Aggregate((acc, x) => acc * x)}";

    public string SolvePart2(string input)
        => $"{input.Lines()
            .Select(long.Parse)
            .CountBy(n => n)
            .OrderBy(n => n.Value)
            .Select(n => n.Key)
            .Take(3)
            .Aggregate((acc, x) => acc * x)}";
}