using AdventOfCode2026.Utilities;

namespace AdventOfCode2026;

public class Day08 : IDay
{
    public int Day => 8;
    public Dictionary<string, string> UnitTestsP1 { get; } = new()
    {
        { "Seed: abcde\r\nPassword start: 60\r\nPassword length: 8", "dceacbed" },
    };
    public Dictionary<string, string> UnitTestsP2 { get; } = [];

    // EXPLAINING THE FORMULA:
    // The length of the string after each step is a sequence of triangle numbers (+ seed length)
    // i.e. L_N = N(N+1)/2 + |seed|
    // rearrange
    // => N^2 + N + 2(|seed| - L_N) = 0
    // quadratic formula

    static char GetChar(long index, string seed)
    {
        if (index < seed.Length)
            return seed[(int)index];

        long step = (long)Math.Floor(-1 + Math.Sqrt(1 - 8 * (seed.Length - index))) / 2;
        long stepIndex = step * (step + 1) / 2 + seed.Length;
        long offset = index - stepIndex;

        return GetChar(step + step - offset, seed);
    }

    static string Solve(string input, bool securityProtocol)
    {
        string[] lines = [.. input.Lines().Select(l => l.Split(' ')[^1])];
        string seed = lines[0];
        long start = int.Parse(lines[1]) - 1 + (securityProtocol ? 100000000000000 : 0);
        long length = int.Parse(lines[2]);

        return string.Concat(Utils.Range(start, length).Select(i => GetChar(i, seed)));
    }

    public string SolvePart1(string input)
        => Solve(input, false);

    public string SolvePart2(string input)
        => Solve(input, true);
}