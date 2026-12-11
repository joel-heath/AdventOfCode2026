using AdventOfCode2026.Utilities;
using System.Diagnostics;
using System.Text.RegularExpressions;

using Range = (long Start, long End);

namespace AdventOfCode2026;

class RangeCollection
{
    List<Range> ranges;

    public void Add(Range range)
    {

    }
}

public class Day11 : IDay
{
    public int Day => 11;
    public Dictionary<string, string> UnitTestsP1 { get; } = new()
    {
        { "acc = acc + 48 if acc < 460\r\nacc = 1538 - acc\r\nacc = 2109 - acc if acc > 1055\r\nacc = acc + 513\r\nacc = acc + -8 if acc > 1554\r\nacc = 3937 - acc\r\nacc = 4773 - acc if acc > 2385\r\nacc = acc + 1 if acc > 2380\r\nacc = 4765 - acc if acc < 2382\r\nacc = acc + -1 if acc < 2384\r\nacc = 4769 - acc if acc < 2385\r\nacc = acc + -359", "3545" },
    };
    public Dictionary<string, string> UnitTestsP2 { get; } = new()
    {
        // { "acc = acc + -359", "1" },
        { "acc = acc + -359\r\nacc = 4769 - acc if acc < 2385", "2" },
        // { "acc = acc + -359\r\nacc = 4769 - acc if acc < 2385\r\nacc = acc + -1 if acc < 2384", "2" },
        // { "acc = acc + -359\r\nacc = 4769 - acc if acc < 2385\r\nacc = acc + -1 if acc < 2384\r\nacc = 4765 - acc if acc < 2382", "4" },

        // { "acc = acc + 10 if acc < 2016\r\nacc = acc + 10 if acc < 2026", "3" },
        // { "acc = acc + 1 if acc < 2025\r\nacc = acc + 1 if acc < 2033\r\nacc = acc + -2 if acc > 2027\r\n", "1" },
        // { "acc = acc + 48 if acc < 460\r\nacc = 1538 - acc\r\nacc = 2109 - acc if acc > 1055\r\nacc = acc + 513\r\nacc = acc + -8 if acc > 1554\r\nacc = 3937 - acc\r\nacc = 4773 - acc if acc > 2385\r\nacc = acc + 1 if acc > 2380\r\nacc = 4765 - acc if acc < 2382\r\nacc = acc + -1 if acc < 2384\r\nacc = 4769 - acc if acc < 2385\r\nacc = acc + -359", "40" },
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

    static Range? RestrictLeft(Range range, long boundary)
    {
        if (boundary <= range.Start) return null;
        if (boundary > range.End) return range;
        return (range.Start, boundary - 1);
    }

    public string SolvePart2(string input)
    {
        List<Range> ranges = [(2026, 2026)];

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

            foreach (Range range in newRanges)
            {
                if (addMatch.Success)
                {
                    if (!ifMatch.Success)
                    {
                        long start = range.Start - addend;
                        long end = range.End - addend;
                        ranges.Add((start, end));
                    }
                    else
                    {
                        if (comparison == '<')
                        {
                            // if boundary is beyond range's min then the target range passes through unchanged
                            if (boundary <= range.Start)
                            {
                                ranges.Add(range);

                                // maybe the numbers in the if add into our range
                                long start = range.Start - addend;
                                long end = range.End - addend;

                                // but can only add if these satisfy the if
                                // perhaps only half of it satisfies the if
                                Range? @new = RestrictLeft((start, end), boundary);
                                if (@new is not null)
                                    ranges.Add(@new.Value);
                            }
                            // if the boundary fits the full thing, no pass through, just a potential partial or whole range that maps into target range
                            else if (boundary > range.End)
                            {
                                long start = range.Start - addend;
                                long end = range.End - addend;

                                Range? @new = RestrictLeft((start, end), boundary);
                                if (@new is not null)
                                    ranges.Add(@new.Value);
                            }
                            // otherwise part can pass through
                            else
                            {
                                long start = range.Start - addend;
                                long end = (boundary - 1) - addend;

                                Range? @new = RestrictLeft((start, end), boundary);
                                if (@new is not null)
                                    ranges.Add(@new.Value);
                            }
                        }
                        else // (comparison == '<')
                        {

                        }
                    }
                }
                else // (subtractMatch.Success)
                {
                    if (!ifMatch.Success)
                    {
                        long start = minuend - range.End;
                        long end = minuend - range.Start;
                        ranges.Add((start, end));
                    }
                    else // (ifMatch.Success)
                    {

                    }
                }
            }

            // RangeCombiner
        }

        return $"{ranges.Sum(range => range.End - range.Start + 1)}";
    }
}