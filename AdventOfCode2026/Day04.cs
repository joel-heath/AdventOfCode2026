using AdventOfCode2026.Utilities;

namespace AdventOfCode2026;

public class Day04 : IDay
{
    public int Day => 4;
    public Dictionary<string, string> UnitTestsP1 { get; } = new()
    {
        { "rgbry", "5" },
    };
    public Dictionary<string, string> UnitTestsP2 { get; } = new()
    {
        { "TestInput1", "ExpectedOutput1" },
        { "TestInput2", "ExpectedOutput2" }
    };

    public string SolvePart1(string input)
    {
        int cost = 0;
        foreach (var barcode in input.Lines())
        {
            string instruction = $"{barcode[0]}";
            string surplus = string.Empty;
            int j = 0;

            foreach (var (c, i) in barcode.Select((c, i) => (c, i)).Skip(1))
            {
                if (c == instruction[j])
                {
                    surplus += c;
                    j = (j + 1) % instruction.Length;
                }
                else
                {
                    if (j > 0)
                    {
                        instruction += surplus;
                        surplus = string.Empty;
                        j = 0;
                    }
                    instruction += c;
                }
            }

            cost += instruction.Length;
        }

        return $"{cost}";
    }

    public string SolvePart2(string input)
    {
        return $"{string.Empty}";
    }
}