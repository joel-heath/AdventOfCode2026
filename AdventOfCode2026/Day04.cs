using AdventOfCode2026.Utilities;

namespace AdventOfCode2026;

public class Day04 : IDay
{
    public int Day => 4;
    public Dictionary<string, string> UnitTestsP1 { get; } = new()
    {
        { "rgbrgb", "3" },
        { "rgbrg", "3" },
        { "rrrrrr", "1" },
        { "rgbry", "5" },
        { "rgbrgbrgbr", "3" },
        { "?rv", "2" },
        { "o??v???y", "5" },
        { "??bg?v??", "4" },
        { "??b?????", "1" },
        { "???", "1" },
    };
    public Dictionary<string, string> UnitTestsP2 { get; } = new()
    {
        { "rgbry", "5" },
        { "rgbrgb", "3" },
        { "rgbrg", "3" },
        { "rrrrrr", "1" },
        { "rgbrgbrgbr", "3" },
        { "?rv", "2" },
        { "o??v???y", "5" },
        { "??bg?v??", "4" },
        { "??b?????", "1" },
        { "???", "1" },
    };

    public string SolvePart1(string input)
    {
        int cost = 0;
        foreach (var barcode in input.Lines())
        {
            string rawInstruction = $"{barcode[0]}";
            MutableString instruction = $"{barcode[0]}";
            string surplus = string.Empty;
            int j = 0;

            foreach (var (c, i) in barcode.Select((c, i) => (c, i)).Skip(1))
            {
                if (instruction[j] == '?') // warning: assuming greedy works 🙏
                    instruction[j] = c;

                if (c == instruction[j] || c == '?')
                {
                    surplus += c;
                    j = (j + 1) % instruction.Length;
                }
                else
                {
                    if (j > 0)
                    {
                        rawInstruction += surplus;
                        surplus = string.Empty;
                        j = 0;
                    }
                    rawInstruction += c;
                    instruction = rawInstruction; // undo our locking in of '?'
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