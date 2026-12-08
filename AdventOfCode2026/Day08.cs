using AdventOfCode2026.Utilities;

namespace AdventOfCode2026;

public class Day08 : IDay
{
    public int Day => 8;
    public Dictionary<string, string> UnitTestsP1 { get; } = new()
    {
        { "Seed: abcde\r\nPassword start: 60\r\nPassword length: 8", "dceacbed" },
    };
    public Dictionary<string, string> UnitTestsP2 { get; } = new()
    {
        { "TestInput1", "ExpectedOutput1" },
        { "TestInput2", "ExpectedOutput2" }
    };

    public string SolvePart1(string input)
    {
        // part two is DEFINITELY gonna be "oops we password start off by a factor of 1 million!"
        // and you'll have to use modular arithmetic

        string[] stuff = [..input.Lines().Select(l => l.Split(' ')[^1])];
        string seed = stuff[0];
        int start = int.Parse(stuff[1]) - 1;
        int length = int.Parse(stuff[2]);
        int end = start + length;

        for (int n = 0; n < end; n++)
            seed += string.Concat(seed[n..(n + n + 1)].Reverse());

        return $"{seed[start..end]}";
    }

    public string SolvePart2(string input)
    {
        return $"{string.Empty}";
    }
}