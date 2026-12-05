using AdventOfCode2026.Utilities;
using System.Text.RegularExpressions;

namespace AdventOfCode2026;

public class Day05 : IDay
{
    public int Day => 5;
    public Dictionary<string, string> UnitTestsP1 { get; } = new()
    {
        { "[9] [*9] [/2] [1->9] [oct] [bksp]", "4268" },
    };
    public Dictionary<string, string> UnitTestsP2 { get; } = new()
    {
        { "[9] [*9] [/2] [1->9] [oct] [bksp]", "35332647" },
    };

    static long PressButton(long cookTime, string button)
        => button switch
        {
            "[oct]"                            => long.Parse(Convert.ToString(cookTime, 8)),
            "[bksp]"                           => cookTime / 10,
            ['[', '*', var A, ']']             => cookTime * (A - '0'),
            ['[', '/', var A, ']']             => cookTime / (A - '0'),
            ['[', var A, '-', '>', var B, ']'] => long.Parse($"{cookTime}".Replace(A, B)),
            ['[', var A, ']']                  => long.Parse($"{cookTime}{A}"),
            _ => throw new InvalidOperationException()
        };

    public string SolvePart1(string input)
        => $"{input.Split(' ')
            .Multichoose(3)
            .SelectMany(b => b.Permute())
            .Select(bs => bs.Aggregate(0L, (t, b) => PressButton(t, b)))
            .Distinct()
            .Sum()}";

    static void Traverse(long cookTime, string[] buttons, HashSet<long> seen)
    {
        foreach (var button in buttons)
        {
            long newTime = PressButton(cookTime, button);
            if ($"{newTime}".Length <= 4 && seen.Add(newTime))
                Traverse(newTime, buttons, seen);
        }
    }

    public string SolvePart2(string input)
    {
        HashSet<long> cookTimes = [];
        Traverse(0, input.Split(' '), cookTimes);
        return $"{cookTimes.Sum()}";
    }
}