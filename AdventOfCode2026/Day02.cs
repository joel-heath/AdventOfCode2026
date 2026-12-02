using AdventOfCode2026.Utilities;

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

    public string SolvePart1(string input)
    {
        char[] colors = "roygbv".ToCharArray();
        int curr = 0;
        int count = 0;

        foreach (var target in input)
        {
            // find the NEXT occurrence, i.e. move at least one step every time
            do
            {
                curr = (curr + 1) % colors.Length;
                count++;
            }
            while (colors[curr] != target);
        }

        return $"{count}";
    }

    public string SolvePart2(string input)
    {
        return $"{string.Empty}";
    }
}