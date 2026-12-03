using AdventOfCode2026.Utilities;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace AdventOfCode2026;

public class Day03 : IDay
{
    public int Day => 3;
    public Dictionary<string, string> UnitTestsP1 { get; } = new()
    {
        { "#...#\r\n.....\r\n.....\r\n.....\r\n#...#", "1" },
        { ".#..#\r\n.....\r\n.....\r\n.#..#\r\n.....", "1" },
        { ".....\r\n.....\r\n.##..\r\n.##..\r\n.....", "1" },
        { "#.###\r\n.##.#\r\n##.##\r\n.#.#.\r\n.##.#", "1" },
        { "#..#\r\n.##.\r\n.##.\r\n#..#", "2" },
        { "#...#\r\n.....\r\n..#.#\r\n.....\r\n#.#.#", "2" },
        { "#...#..\r\n.......\r\n..#...#\r\n.......\r\n#...#..\r\n.......\r\n..#...#", "2" },
        { ".##..\r\n.##.#\r\n.....\r\n#.##.\r\n..##.", "2" },
        { "#.#.#\r\n.....\r\n#.#.#\r\n.....\r\n#.#.#", "5" },
        { "#####\r\n#####\r\n#####\r\n#####\r\n#####", "30" },
    };
    public Dictionary<string, string> UnitTestsP2 { get; } = new()
    {
        { "#...#\r\n.....\r\n.....\r\n.....\r\n#...#", "1" },
        { ".#...\r\n....#\r\n.....\r\n#....\r\n...#.", "1" },
        { "..#..\r\n.....\r\n#...#\r\n.....\r\n..#..", "1" },
        { "....#..\r\n.......\r\n#......\r\n.......\r\n......#\r\n.......\r\n..#....", "1" },
        { "#..#..#\r\n.......\r\n.......\r\n#..#..#\r\n.......\r\n.......\r\n#..#..#", "6" },
        { "..#....\r\n....#..\r\n.#....#\r\n...#...\r\n#....#.\r\n..#....\r\n....#..", "6" },
        { "#.###\r\n.##.#\r\n##.##\r\n.#.#.\r\n.##.#", "5" },
        { "#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######", "196" },
    };

    public string SolvePart1(string input)
    {
        var grid = Grid<char>.FromString(input);
        
        int squares = 0;
        for (int y1 = 0; y1 < grid.Height; y1++)
        {
            for (int x1 = 0; x1 < grid.Width; x1++)
            {
                if (grid[x1, y1] != '#') continue;

                for (int x2 = x1 + 1; x2 < grid.Width; x2++)
                {
                    if (grid[x2, y1] != '#') continue;

                    int width = x2 - x1;
                    int y2 = y1 + width;

                    if (y2 >= grid.Height) continue;
                    if (grid[x1, y2] != '#') continue;
                    if (grid[x2, y2] != '#') continue;

                    squares++;
                }
            }
        }

        return $"{squares}";
    }

    public string SolvePart2(string input)
    {
        var grid = Grid<char>.FromString(input);

        List<Point> trees = [.. grid.AllPositions().Where(p => grid[p] == '#')];
        List<(Point, Point)> pairs = [.. trees.Choose(2).Select(l => l.ToList()).Select(l => (a: l[0], b: l[1]))];

        int squares = 0;

        foreach (var (a, b) in pairs)
        {
            var difference = b - a;
            var transpose = (difference.Y, difference.X);

            Point c = a + transpose, d = b + transpose;

            if (grid.Contains(c) && grid.Contains(d) &&
                grid[c] == '#' && grid[d] == '#')
                squares++;
        }


        // a - c
        // |   |
        // b - d

        // (a, b) Square
        // (a, c) Square
        // (a, d) X

        // (b, c) X
        // (b, d) X
        // (c, d) X

        // we double count every square based on each pairing
        squares /= 2;

        return $"{squares}";
    }
}