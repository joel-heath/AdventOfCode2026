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

    static int FindContainingRange(IEnumerable<Range> sortedRanges, long value)
        => sortedRanges.Select((r, i) => (r, i)).First(x =>
            x.r.Start <= value && value <= x.r.End
        ).i;

    static List<(Range Range, long Factor, long Offset)> ExecuteInstruction(List<(Range Range, long Factor, long Offset)> ranges, string instruction)
    {
        Match addMatch = Regex.Match(instruction, @"acc = acc \+ (-?\d+)");
        Match subtractMatch = Regex.Match(instruction, @"acc = (-?\d+) - acc");

        long addend = addMatch.Success ? long.Parse(addMatch.Groups[1].Value) : 0;
        long minuend = subtractMatch.Success ? long.Parse(subtractMatch.Groups[1].Value) : 0;

        List<(Range Range, long Factor, long Offset)> newRanges = [];

        foreach ((Range range, long factor, long offset) in ranges)
        {
            if (addMatch.Success)
                newRanges.Add((range, factor, offset + addend));
            else
                newRanges.Add((range, -factor, minuend - offset));
        }

        return newRanges;
    }

    public string SolvePart2(string input)
    {
        List<(Range Range, long Factor, long Offset)> ranges = [((long.MinValue, long.MaxValue), 1, 0)];

        foreach (var instruction in input.Lines())
        {
            Match ifMatch = Regex.Match(instruction, @"if acc ([<>]) (-?\d+)");

            List<(Range Range, long Factor, long Offset)> newRanges = [];

            if (!ifMatch.Success)
                newRanges.AddRange(ExecuteInstruction(ranges, instruction));
            else
            {
                char comparison = ifMatch.Groups[1].Value[0];
                long boundary = long.Parse(ifMatch.Groups[2].Value);

                int containingRangeIndex = FindContainingRange(ranges.Select(x => x.Range), boundary);
                (Range containingRange, long containingRangeFactor, long containingRangeOffset) = ranges[containingRangeIndex];

                if (comparison == '<')
                {
                    if (boundary == containingRange.Start) // no additional ranges needed
                    {
                        newRanges.AddRange(ExecuteInstruction(ranges[..containingRangeIndex], instruction));
                        newRanges.AddRange(ranges[containingRangeIndex..]);
                    }
                    else
                    {
                        newRanges.AddRange(ExecuteInstruction([
                            ..ranges[..containingRangeIndex],
                            (
                                (containingRange.Start, boundary - 1),
                                containingRangeFactor,
                                containingRangeOffset
                            )
                        ], instruction));

                        newRanges.AddRange([
                            (
                                (boundary, containingRange.End),
                                containingRangeFactor,
                                containingRangeOffset
                            ),
                            ..ranges[(containingRangeIndex + 1)..]
                        ]);
                    }
                }
                else
                {
                    if (boundary == containingRange.End) // no additional ranges needed
                    {
                        newRanges.AddRange(ranges[..(containingRangeIndex + 1)]);
                        newRanges.AddRange(ExecuteInstruction(ranges[(containingRangeIndex + 1)..], instruction));
                    }
                    else
                    {
                        newRanges.AddRange([
                            ..ranges[..containingRangeIndex],
                            (
                                (containingRange.Start, boundary),
                                containingRangeFactor,
                                containingRangeOffset
                            )
                        ]);
                        newRanges.AddRange(ExecuteInstruction([
                            (
                                (boundary + 1, containingRange.End),
                                containingRangeFactor,
                                containingRangeOffset
                            ),
                            ..ranges[(containingRangeIndex + 1)..]
                        ], instruction));
                    }
                }
            }

            ranges = newRanges;
        }

        long count = 0;

        Console.WriteLine();
        foreach ((Range range, long factor, long offset) in ranges)
        {
            long solution = (2026 - offset) * factor;

            string start = range.Start == long.MinValue ? "-inf" : $"{range.Start}";
            string end = range.End == long.MaxValue ? "+inf" : $"{range.End}";
            Console.WriteLine($"[{start}, {end}] -> {(factor == 1 ? "" : "-")}X + {offset} => {solution}");

            if (range.Start <= solution && solution <= range.End)
                count++;
        }

        return $"{count}";
    }
}