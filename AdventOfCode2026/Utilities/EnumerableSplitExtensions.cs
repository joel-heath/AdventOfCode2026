namespace AdventOfCode2026.Utilities;

[Flags]
public enum DelimiterBehavior
{
    Remove = 0,
    KeepAtEnd = 1,
    KeepAtStart = 2,
    Duplicate = KeepAtEnd | KeepAtStart,
}

public static class EnumerableSplitExtensions
{
    public static IEnumerable<T[]> Split<T>(
        this IEnumerable<T> source,
        T separator,
        DelimiterBehavior behavior = DelimiterBehavior.Remove,
        bool removeEmptyEntries = false,
        IEqualityComparer<T>? comparer = null)
    {
        var eq = comparer ?? EqualityComparer<T>.Default;
        return source.Split(item => eq.Equals(item, separator), behavior, removeEmptyEntries);
    }

    public static IEnumerable<T[]> Split<T>(
        this IEnumerable<T> source,
        Func<T, bool> predicate,
        DelimiterBehavior behavior = DelimiterBehavior.Remove,
        bool removeEmptyEntries = false)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);

        return SplitIterator(source, predicate, behavior, removeEmptyEntries);
    }

    public static IEnumerable<T[]> SplitAfter<T>(
        this IEnumerable<T> source,
        T separator,
        bool removeEmptyEntries = false,
        IEqualityComparer<T>? comparer = null) =>
        source.Split(separator, DelimiterBehavior.KeepAtEnd, removeEmptyEntries, comparer);

    public static IEnumerable<T[]> SplitAfter<T>(
        this IEnumerable<T> source,
        Func<T, bool> predicate,
        bool removeEmptyEntries = false) =>
        source.Split(predicate, DelimiterBehavior.KeepAtEnd, removeEmptyEntries);

    public static IEnumerable<T[]> SplitBefore<T>(
        this IEnumerable<T> source,
        T separator,
        bool removeEmptyEntries = false,
        IEqualityComparer<T>? comparer = null) =>
        source.Split(separator, DelimiterBehavior.KeepAtStart, removeEmptyEntries, comparer);

    public static IEnumerable<T[]> SplitBefore<T>(
        this IEnumerable<T> source,
        Func<T, bool> predicate,
        bool removeEmptyEntries = false) =>
        source.Split(predicate, DelimiterBehavior.KeepAtStart, removeEmptyEntries);

    public static IEnumerable<T[]> SplitOverlapping<T>(
        this IEnumerable<T> source,
        T separator,
        bool removeEmptyEntries = false,
        IEqualityComparer<T>? comparer = null) =>
        source.Split(separator, DelimiterBehavior.Duplicate, removeEmptyEntries, comparer);

    public static IEnumerable<T[]> SplitOverlapping<T>(
        this IEnumerable<T> source,
        Func<T, bool> predicate,
        bool removeEmptyEntries = false) =>
        source.Split(predicate, DelimiterBehavior.Duplicate, removeEmptyEntries);

    private static IEnumerable<T[]> SplitIterator<T>(
        IEnumerable<T> source,
        Func<T, bool> predicate,
        DelimiterBehavior behavior,
        bool removeEmptyEntries)
    {
        List<T> buffer = [];
        bool hasContent = false;

        foreach (var item in source)
        {
            if (predicate(item))
            {
                if (behavior.HasFlag(DelimiterBehavior.KeepAtEnd))
                {
                    buffer.Add(item);
                }

                if (!removeEmptyEntries || hasContent)
                {
                    yield return [.. buffer];
                }

                buffer.Clear();
                hasContent = false;

                if (behavior.HasFlag(DelimiterBehavior.KeepAtStart))
                {
                    buffer.Add(item);
                }
            }
            else
            {
                buffer.Add(item);
                hasContent = true;
            }
        }

        if (!removeEmptyEntries || hasContent)
        {
            yield return [.. buffer];
        }
    }
}