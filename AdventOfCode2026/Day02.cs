using AdventOfCode2026.Utilities;
using System.Drawing;

namespace AdventOfCode2026;

public class Day02 : IDay
{
    public int Day => 2;
    public Dictionary<string, string> UnitTestsP1 { get; } = new()
    {
        { "obbvb", "16" },
        { "roygbv", "11" },
        { "vbgyor", "30" },
        { "vvvvvv", "35" }
    };
    public Dictionary<string, string> UnitTestsP2 { get; } = new()
    {
        { "rybryb", "32" },
        { "vrvbvg", "33" },
        { "groovyyoyo", "55" },
        { "roygbvroygbvroygbv", "103" }
    };

    static readonly char[] colors = "roygbv".ToCharArray();

    static int DistanceTo(char target, char current)
    {
        var difference = colors.IndexOf(target) - colors.IndexOf(current);
        return difference <= 0 ? difference + colors.Length : difference;
    }

    static int CalculateDistance(char[] program)
        => program.Aggregate((curr: 'r', count: 0), (acc, target) => (target, acc.count + DistanceTo(target, acc.curr))).count;

    public string SolvePart1(string input)
        => $"{CalculateDistance(input.ToCharArray())}";

    public string SolvePart2(string input)
    {
        var counts = new Dictionary<char, int>(input.CountBy(n => n));
        var bestOrder = counts.Keys.Permute()
            .Select(p => p.ToArray())
            .MaxBy(CalculateDistance)!;

        return $"{bestOrder.Sum(col => (counts[col] - 1) * colors.Length) + CalculateDistance(bestOrder)}";
    }
}