using AdventOfCode2026.Utilities;
using Google.OrTools.LinearSolver;
using System.Text.RegularExpressions;
using static AdventOfCode2026.Day07;

namespace AdventOfCode2026;

public class Day07 : IDay
{
    public int Day => 7;
    public Dictionary<string, string> UnitTestsP1 { get; } = new()
    {
        { "A is at 10606,13707\r\nB is +17,-161 from A\r\nC is -91,+60 from D\r\nE is at 10379,13888\r\nG is +0,-0 from H\r\nSHOVEL is between F and C\r\nF is at 9960,13817\r\nD is between E and B", "10185,13797" },
    };
    public Dictionary<string, string> UnitTestsP2 { get; } = [];

    public record IsAt(string Label, Point Location) { public override string ToString() => $"{Label} is at {Location:C}"; }
    public record IsFrom(string Label, Point Delta, string From) { public override string ToString() => $"{Label} is {Delta:C} from {From}"; }
    public record IsBetween(string Label, string Between1, string Between2) { public override string ToString() => $"{Label} is between {Between1} and {Between2}"; }

    public readonly union Instruction(IsAt, IsFrom, IsBetween) { public override string ToString() => Value?.ToString() ?? ""; }

    static Instruction ParseInstruction(string instruction)
    {
        Match match;
        if ((match = Regex.Match(instruction, @"(\w+) is at (\d+),(\d+)")).Success)
            return new IsAt(
                match.Groups[1].Value,
                (long.Parse(match.Groups[2].Value), long.Parse(match.Groups[3].Value))
            );
        if ((match = Regex.Match(instruction, @"(\w+) is ([+-]\d+),([+-]\d+) from (\w+)")).Success)
            return new IsFrom(
                match.Groups[1].Value,
                (long.Parse(match.Groups[2].Value), long.Parse(match.Groups[3].Value)),
                match.Groups[4].Value
            );
        if ((match = Regex.Match(instruction, @"(\w+) is between (\w+) and (\w+)")).Success)
            return new IsBetween(
                match.Groups[1].Value,
                match.Groups[2].Value,
                match.Groups[3].Value
            );

        throw new ArgumentException("Failed to parse instruction", nameof(instruction));
    }

    private static Dictionary<string, Point> FindCoordinates(string input)
    {
        Dictionary<string, Point> locations = [];
        Queue<Instruction> queue = new(input.Lines().Select(ParseInstruction));

        int queueCount = queue.Count;
        int loopCount = 0;
        while (queue.TryDequeue(out Instruction instruction))
        {
            loopCount++;
            if (queue.Count < queueCount)
            {
                loopCount = 0;
                queueCount = queue.Count;
            }
            else if (loopCount > queueCount)
                break;

            switch (instruction)
            {
                case IsAt isAt:
                    locations[isAt.Label] = isAt.Location;
                    break;

                case IsFrom isFrom:
                    if (locations.TryGetValue(isFrom.From, out Point fromLocation))
                        locations[isFrom.Label] = fromLocation + isFrom.Delta;
                    else
                        queue.Enqueue(instruction);

                    break;

                case IsBetween isBetween:
                    if (locations.TryGetValue(isBetween.Between1, out Point location1)
                        && locations.TryGetValue(isBetween.Between2, out Point location2))
                        locations[isBetween.Label] = (location1 + location2) / 2;
                    else if (locations.TryGetValue(isBetween.Label, out Point label)
                        && locations.TryGetValue(isBetween.Between1, out Point between1))
                        locations[isBetween.Between2] = label + (label - between1);
                    else if (locations.TryGetValue(isBetween.Label, out label)
                        && locations.TryGetValue(isBetween.Between2, out Point between2))
                        locations[isBetween.Between1] = label - (between2 - label);
                    else
                        queue.Enqueue(instruction);
                    break;
            }
        }

        return locations;
    }

    public string SolvePart1(string input)
        => $"{FindCoordinates(input)["SHOVEL"]:C}";

    public string SolvePart2(string input)
    {
        List<Instruction> instructions = [..input.Lines().Select(ParseInstruction)];

        using Solver solver = Solver.CreateSolver("GLOP");

        // add all variables, need a far for x and y of each point
        Dictionary<string, Variable> vars = instructions
            .SelectMany<Instruction, string>(i => i switch
            {
                IsAt isAt => [isAt.Label],
                IsFrom isFrom => [isFrom.Label, isFrom.From],
                IsBetween isBetween => [isBetween.Label, isBetween.Between1, isBetween.Between2]
            })
            .Distinct()
            .SelectMany<string, string>(name => [$"{name}_X", $"{name}_Y"])
            .ToDictionary(name => name, name => solver.MakeNumVar(0, double.PositiveInfinity, name));

        // add constraints
        foreach (var instruction in instructions)
        {
            switch (instruction)
            {
                case IsAt isAt:
                    solver.Add(vars[$"{isAt.Label}_X"] == isAt.Location.X);
                    solver.Add(vars[$"{isAt.Label}_Y"] == isAt.Location.Y);
                    break;

                case IsFrom isFrom:
                    // Label = From + Delta
                    // Label - From = Delta

                    solver.Add(
                        vars[$"{isFrom.Label}_X"]
                        -
                        vars[$"{isFrom.From}_X"]
                        ==
                        isFrom.Delta.X
                        );
                    solver.Add(
                        vars[$"{isFrom.Label}_Y"]
                        -
                        vars[$"{isFrom.From}_Y"]
                        ==
                        isFrom.Delta.Y
                        );
                    break;

                case IsBetween isBetween:
                    // Label = (B1 + B2) / 2
                    // Label = (1/2)B1 + (1/2)B2
                    // Label - (1/2)B1 - (1/2)B2 = 0

                    solver.Add(
                        vars[$"{isBetween.Label}_X"]
                        -
                        0.5 * vars[$"{isBetween.Between1}_X"]
                        -
                        0.5 * vars[$"{isBetween.Between2}_X"]
                        ==
                        0
                    );
                    solver.Add(
                        vars[$"{isBetween.Label}_Y"]
                        -
                        0.5 * vars[$"{isBetween.Between1}_Y"]
                        -
                        0.5 * vars[$"{isBetween.Between2}_Y"]
                        ==
                        0
                    );
                    break;
            }
        }

        
        solver.Solve();

        return $"{vars["X_X"].SolutionValue()},{vars["X_Y"].SolutionValue()}";
    }
}