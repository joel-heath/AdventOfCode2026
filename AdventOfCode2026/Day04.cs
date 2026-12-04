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
        { "rro??\r\n?g\r\n?g???\r\n??r?????\r\n??g?\r\n??\r\nyy?v?o\r\n???v\r\nb?g??\r\n?y??v?or\r\n????r?o\r\n??\r\n?????\r\n?r??v?r", "16" },
    };

    private int BarcodeCost(string barcode)
    {
        instructions:
        for (int i = 1; i <= barcode.Length; i++)
        {
            MutableString instruction = barcode[..i];
            for (int j = 0; j < barcode.Length; j++)
            {
                char barChar = barcode[j];
                char instChar = instruction[j % instruction.Length];

                if (barChar != instChar && barChar != '?')
                {
                    if (instChar == '?')
                        instruction[j % instruction.Length] = barcode[j];
                    else
                        continue instructions;
                }
            }
            return instruction.Length;
        }
        return -1; // (unreachable)
    }

    public string SolvePart1(string input)
        => $"{input.Lines().Sum(BarcodeCost)}";

    public string SolvePart2(string input)
        => $"{BarcodeCost(string.Concat(input.Where(c => c != '\r' && c != '\n')))}";
}