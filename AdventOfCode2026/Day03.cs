using AdventOfCode2026.Utilities;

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
        return $"{grid.AllPositions()
            .Where(p => grid[p] == '#')
            .Choose(2)
            .Select(p => p.ToTuple())
            .Where(p => p.A.X == p.B.X)
            .Select(p => (p.A, p.B, d: p.B.Y - p.A.Y))
            .Select(p => (C: p.A + (p.d, 0), D: p.B + (p.d, 0)))
            .Where(p => grid.Contains(p.C) && grid.Contains(p.D))
            .Count(p => grid[p.C] == '#' && grid[p.D] == '#')}";
    }

    public string SolvePart2(string input)
    {
        var grid = Grid<char>.FromString(input);
        return $"{grid.AllPositions()
            .Where(p => grid[p] == '#')
            .Choose(2)
            .Select(p => p.ToTuple())
            .Select(p => (p.A, p.B, d: p.B - p.A))
            .Select(p => (p.A, p.B, t: (p.d.Y, -p.d.X)))
            .Select(p => (C: p.A + p.t, D: p.B + p.t))
            .Where(p => grid.Contains(p.C) && grid.Contains(p.D))
            .Count(p => grid[p.C] == '#' && grid[p.D] == '#') / 2}";

    }
}