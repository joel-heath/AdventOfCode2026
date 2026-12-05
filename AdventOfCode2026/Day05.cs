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
    {
        if (button == "[oct]")
            return long.Parse(Convert.ToString(cookTime, 8));

        if (button == "[bksp]")
            return $"{cookTime}".Length == 1 ? 0 : long.Parse($"{cookTime}"[..^1]);

        if (button[1] == '*')
            return cookTime * long.Parse($"{button[2]}");

        if (button[1] == '/')
            return cookTime / long.Parse($"{button[2]}");

        if (button.Length > 3) // [A->B]
            return long.Parse($"{cookTime}".Replace(button[1], button[4]));

        return long.Parse($"{cookTime}{button[1]}"); // [A]
    }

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
            if (newTime.ToString().Length <= 4 && seen.Add(newTime))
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