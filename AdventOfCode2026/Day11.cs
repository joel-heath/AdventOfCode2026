using AdventOfCode2026.Utilities;
using System.Text.RegularExpressions;

using Range = (long Start, long End);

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
        { "acc = acc + -359", "1" },
        { "acc = acc + -359\r\nacc = 4769 - acc if acc < 2385", "0" },
        { "acc = acc + -359\r\nacc = 4769 - acc if acc < 2385\r\nacc = acc + -1 if acc < 2384", "0" },
        { "acc = acc + -359\r\nacc = 4769 - acc if acc < 2385\r\nacc = acc + -1 if acc < 2384\r\nacc = 4765 - acc if acc < 2382", "0" },
        { "acc = acc + 10 if acc < 2016\r\nacc = acc + 10 if acc < 2026", "3" },
        { "acc = acc + 1 if acc < 2025\r\nacc = acc + 1 if acc < 2033\r\nacc = acc + -2 if acc > 2027\r\n", "1" },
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

    public string SolvePart1(string input)
    {
        long acc = 2026;

        foreach (var instruction in input.Lines())
        {
            Match ifMatch = Regex.Match(instruction, @"if acc ([<>]) (-?\d+)");
            Match addMatch = Regex.Match(instruction, @"acc = acc \+ (-?\d+)");
            Match subtractMatch = Regex.Match(instruction, @"acc = (-?\d+) - acc");

            long addend = addMatch.Success ? long.Parse(addMatch.Groups[1].Value) : 0;
            long minuend = subtractMatch.Success ? long.Parse(subtractMatch.Groups[1].Value) : 0;

            long newAcc = addMatch.Success ? acc + addend : minuend - acc;

            if (SatisfiesIf(ifMatch, acc))
                acc = newAcc;
        }

        return $"{acc}";
    }

    static Range? Intersect(Range r1, Range r2)
    {
        var start = Math.Max(r1.Start, r2.Start);
        var end = Math.Min(r1.End, r2.End);

        return end < start ? null : (start, end);
    }

    static List<Range> CombineRanges(IEnumerable<Range> ranges)
    {
        List<Range> ordered = [.. ranges.OrderBy(r => r.Start)];
        if (ordered.Count == 0) return [];
        
        List<Range> output = [ordered[0]];
        foreach (var range in ordered.Skip(1))
        {
            if (range.Start <= (output[^1].End + 1))
                output[^1] = (output[^1].Start, range.End);
            else
                output.Add(range);
        }

        return output;
    }

    public string SolvePart2(string input)
    {
        List<Range> ranges = [];
        ranges.Add((2026, 2026));

        foreach (var instruction in input.Lines().Reverse())
        {
            Match ifMatch = Regex.Match(instruction, @"if acc ([<>]) (-?\d+)");
            Match addMatch = Regex.Match(instruction, @"acc = acc \+ (-?\d+)");
            Match subtractMatch = Regex.Match(instruction, @"acc = (-?\d+) - acc");

            long addend = addMatch.Success ? long.Parse(addMatch.Groups[1].Value) : 0;
            long minuend = subtractMatch.Success ? long.Parse(subtractMatch.Groups[1].Value) : 0;

            char comparison = ifMatch.Success ? ifMatch.Groups[1].Value[0] : '\0';
            long boundary = ifMatch.Success ? long.Parse(ifMatch.Groups[2].Value) : 0;

            List<Range> newRanges = [.. ranges];
            ranges = [];

            foreach (Range newRange in newRanges)
            {
                Range range = addMatch.Success
                    ? (newRange.Start - addend, newRange.End - addend)
                    : (minuend - newRange.End, minuend - newRange.Start);

                if (!ifMatch.Success)
                    ranges.Add(range);
                else
                {
                    if (comparison == '<')
                    {
                        Range? r = Intersect(newRange, (boundary, long.MaxValue));
                        if (r.HasValue)
                            ranges.Add(r.Value);

                        r = Intersect(range, (long.MinValue, boundary - 1));
                        if (r.HasValue)
                            ranges.Add(r.Value);
                    }
                    else
                    {
                        Range? r = Intersect(newRange, (long.MinValue, boundary));
                        if (r.HasValue)
                            ranges.Add(r.Value);

                        r = Intersect(range, (boundary + 1, long.MaxValue));
                        if (r.HasValue)
                            ranges.Add(r.Value);
                    }
                }
            }

            ranges = CombineRanges(ranges);
        }

        return $"{ranges.Sum(range => range.End - range.Start + 1)}";
    }
}