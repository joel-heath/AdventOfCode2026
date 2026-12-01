using System.Diagnostics.CodeAnalysis;

namespace AdventOfCode2026;

public interface IDay
{
    int Day { get; }
    Dictionary<string, string> UnitTestsP1 { get; }
    Dictionary<string, string> UnitTestsP2 { get; }
    string SolvePart1(string input);
    string SolvePart2(string input);

    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Project assembly is rooted via TrimmerRootAssembly in the .csproj, so all IDay implementations are preserved.")]
    private static readonly Dictionary<string, Type> lookup = typeof(IDay).Assembly
        .GetTypes()
        .Where(t => typeof(IDay).IsAssignableFrom(t) && t != typeof(IDay))
        .ToDictionary(d => d.Name[3..]);

    public static IDay? TryGetDay(string dayStr) => lookup.TryGetValue(dayStr, out Type? value) ? (IDay?)Activator.CreateInstance(value) : null;
}