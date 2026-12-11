using AdventOfCode2026.Utilities;
using System.Text.RegularExpressions;
using static AdventOfCode2026.Day07;

namespace AdventOfCode2026;

public class Day11 : IDay
{
    public int Day => 11;
    public Dictionary<string, string> UnitTestsP1 { get; } = new()
    {
        { "acc = acc + 48 if acc < 460\r\nacc = 1538 - acc\r\nacc = 2109 - acc if acc > 1055\r\nacc = acc + 513\r\nacc = acc + -8 if acc > 1554\r\nacc = 3937 - acc\r\nacc = 4773 - acc if acc > 2385\r\nacc = acc + 1 if acc > 2380\r\nacc = 4765 - acc if acc < 2382\r\nacc = acc + -1 if acc < 2384\r\nacc = 4769 - acc if acc < 2385\r\nacc = acc + -359", "3545" },
    };
    public Dictionary<string, string> UnitTestsP2 { get; } = new()
    {
        { "TestInput1", "ExpectedOutput1" },
        { "TestInput2", "ExpectedOutput2" }
    };

    public string SolvePart1(string input)
    {
        long acc = 2026;

        foreach (var line in input.Lines())
        {
            Match ifMatch = Regex.Match(line, @"if acc ([<>]) (-?\d+)");
            Match addMatch = Regex.Match(line, @"acc = acc \+ (-?\d+)");
            Match subtractMatch = Regex.Match(line, @"acc = (-?\d+) - acc");

            long newAcc =
                addMatch.Success ? acc + long.Parse(addMatch.Groups[1].Value) :
                subtractMatch.Success ? long.Parse(subtractMatch.Groups[1].Value) - acc :
                throw new InvalidOperationException();

            if (!ifMatch.Success ||
                (ifMatch.Groups[1].Value == ">"
                    ? acc > long.Parse(ifMatch.Groups[2].Value)
                    : acc < long.Parse(ifMatch.Groups[2].Value)
            ))
                acc = newAcc;
        }

        return $"{acc}";
    }

    public string SolvePart2(string input)
    {
        return $"{string.Empty}";
    }
}