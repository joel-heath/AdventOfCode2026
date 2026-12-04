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

        barcodes:
        foreach (var barcode in input.Lines())
        {
            instructions:
            for (int i = 1; i <= barcode.Length; i++)
            {
                MutableString instruction = barcode[..i];
                for (int j = 0; j < barcode.Length; j++)
                {
                    int k = j % instruction.Length;

                    if (instruction[k] == barcode[j])
                    {

                    }
                    else if (barcode[j] == '?')
                    {
                        // free win
                    }
                    else if (instruction[k] == '?')
                    {
                        instruction[k] = barcode[j];
                    }
                    else
                    {
                        continue instructions;
                    }
                }

                // it actually matched
                cost += instruction.Length;
                continue barcodes;
            }

        }

        return $"{cost}";
    }

    public string SolvePart2(string input)
    {
        return $"{string.Empty}";
    }
}