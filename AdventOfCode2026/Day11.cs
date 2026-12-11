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
        { "acc = acc + 48 if acc < 460\r\nacc = 1538 - acc\r\nacc = 2109 - acc if acc > 1055\r\nacc = acc + 513\r\nacc = acc + -8 if acc > 1554\r\nacc = 3937 - acc\r\nacc = 4773 - acc if acc > 2385\r\nacc = acc + 1 if acc > 2380\r\nacc = 4765 - acc if acc < 2382\r\nacc = acc + -1 if acc < 2384\r\nacc = 4769 - acc if acc < 2385\r\nacc = acc + -359", "40" },
    };

    static bool SatisfiesIf(Match ifMatch, long acc)
    {
        if (!ifMatch.Success) return true;

        char comparison = ifMatch.Groups[1].Value[0];
        long boundary = long.Parse(ifMatch.Groups[2].Value);

        if (comparison == '<')
            return acc < boundary;

        return acc > boundary;
    }

    static long CalcNewAcc(Match addMatch, Match subtractMatch, long acc)
    {
        long addend  = addMatch.Success      ? long.Parse(addMatch.Groups[1].Value)      : 0;
        long minuend = subtractMatch.Success ? long.Parse(subtractMatch.Groups[1].Value) : 0;

        if (addMatch.Success)
            return acc + addend;

        return minuend - acc;
    }

    static long CalcAcc(Match addMatch, Match subtractMatch, long newAcc)
    {
        long addend = addMatch.Success ? long.Parse(addMatch.Groups[1].Value) : 0;
        long minuend = subtractMatch.Success ? long.Parse(subtractMatch.Groups[1].Value) : 0;

        if (addMatch.Success)
            return newAcc - addend;

        return minuend - newAcc;
    }

    public string SolvePart1(string input)
    {
        long acc = 2026;

        foreach (var instruction in input.Lines())
        {
            Match ifMatch = Regex.Match(instruction, @"if acc ([<>]) (-?\d+)");
            Match addMatch = Regex.Match(instruction, @"acc = acc \+ (-?\d+)");
            Match subtractMatch = Regex.Match(instruction, @"acc = (-?\d+) - acc");

            long newAcc = CalcNewAcc(addMatch, subtractMatch, acc);

            if (SatisfiesIf(ifMatch, acc))
                acc = newAcc;
        }

        return $"{acc}";
    }

    public string SolvePart2(string input)
    {
        HashSet<long> ids = [2026];

        foreach (var instruction in input.Lines().Reverse())
        {
            Match ifMatch = Regex.Match(instruction, @"if acc ([<>]) (-?\d+)");
            Match addMatch = Regex.Match(instruction, @"acc = acc \+ (-?\d+)");
            Match subtractMatch = Regex.Match(instruction, @"acc = (-?\d+) - acc");

            List<long> newIds = [.. ids];
            ids = [];

            for (int i = 0; i < newIds.Count; i++)
            {
                long newAcc = newIds[i];
                long acc = CalcAcc(addMatch, subtractMatch, newAcc);

                if (SatisfiesIf(ifMatch, acc))
                    ids.Add(acc);

                if (!SatisfiesIf(ifMatch, newAcc))
                    ids.Add(newAcc);
            }
        }

        return $"{ids.Count}";
    }
}