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

    public string SolvePart1(string input)
    {
        char curr = 'r';
        int count = 0;

        foreach (var target in input)
        {
            count += DistanceTo(target, curr);
            curr = target;
        }

        return $"{count}";
    }

    public string SolvePart2(string input)
    {
        var counts = new Dictionary<char, int>(input.CountBy(n => n));
        (var bestOrder, var distance) =
            counts.Keys.Permute()
            .Select(perm => (perm, distance:int.Parse(SolvePart1(new string([.. perm])))))
            .MaxBy(t => t.distance);

        return $"{distance + bestOrder.Sum(col => (counts[col] - 1) * colors.Length)}";
    }
}