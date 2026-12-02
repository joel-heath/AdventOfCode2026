using AdventOfCode2026.Utilities;

namespace AdventOfCode2026;

public class Day02 : IDay
{
    public int Day => 2;
    public Dictionary<string, string> UnitTestsP1 { get; } = new()
    {
        { "obbvb", "16" },
        { "roygbv", "11" },
        { "vbgyor", "30" },
        { "vvvvvv", "35" },
    };
    public Dictionary<string, string> UnitTestsP2 { get; } = new()
    {
        { "TestInput1", "ExpectedOutput1" },
    };

    static class WaypointFactory
    {
        private static IEnumerable<char> GenerateWaypoints()
        {
            while (true)
            {
                yield return 'o';
                yield return 'y';
                yield return 'g';
                yield return 'b';
                yield return 'v';
                yield return 'r';
            }
        }

        private static IEnumerator<char> _waypoints = GenerateWaypoints().GetEnumerator();

        public static IEnumerable<char> Waypoints()
        {
            while (true)
            {
                _waypoints.MoveNext();
                yield return _waypoints.Current;
            }
        }

        public static void ResetWaypoints()
        {
            _waypoints = GenerateWaypoints().GetEnumerator();
        }
    }



    public string SolvePart1(string input)
    {
        WaypointFactory.ResetWaypoints();
        return $"{input.Sum(target => WaypointFactory.Waypoints().TakeUntilIncl(waypoint => waypoint == target).Count())}";
    }

    public string SolvePart2(string input)
    {
        return $"{string.Empty}";
    }
}