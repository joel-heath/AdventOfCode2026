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
        { "TestInput1", "ExpectedOutput1" },
        { "TestInput2", "ExpectedOutput2" }
    };

    static long PressButton(long cookTime, string button)
    {
        string time = cookTime.ToString();

        if (button == "[oct]")
            return long.Parse(Convert.ToString(cookTime, 8));

        if (button == "[bksp]")
            return time.Length == 1 ? 0 : long.Parse(time[..^1]);

        if (button[1] == '*')
            return cookTime * long.Parse($"{button[2]}");

        if (button[1] == '/')
            return cookTime / long.Parse($"{button[2]}");

        if (button.Length > 3) // [A->B]
            return long.Parse(time.Replace(button[1], button[4]));

        // [A]
        if (time == "0") return long.Parse($"{button[1]}");
        
        return long.Parse($"{time}{button[1]}");
    }

    public string SolvePart1(string input)
    {

        HashSet<long> cookTimes = [];
        string[] microwave = input.Split(' ');
        foreach (string[] buttons in microwave.Multichoose(3).SelectMany(b => b.Permute()))
        {
            long cookTime = 0;

            foreach (var button in buttons)
                cookTime = PressButton(cookTime, button);

            cookTimes.Add(cookTime);
        }

        return $"{cookTimes.Sum()}";
    }

    public string SolvePart2(string input)
    {
        return $"{string.Empty}";
    }
}