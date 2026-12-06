using System.Diagnostics.CodeAnalysis;

namespace AdventOfCode2026.Utilities;

internal class InfiniteGrid<T>
{
    private readonly Dictionary<Point, T> points;

    public long MinX { get; private set; }
    public long MaxX { get; private set; }
    public long MinY { get; private set; }
    public long MaxY { get; private set; }

    public long Width { get => MaxX - MinX; }
    public long Height { get => MaxY - MinY; }


    public T this[Point c]
    {
        get => points[c];
        set
        {
            points[c] = value;
            if (c.X > MaxX) MaxX = c.X;
            if (c.X < MinX) MinX = c.X;
            if (c.Y > MaxY) MaxY = c.Y;
            if (c.Y < MinY) MinY = c.Y;
        }
    }
    public T this[int x, int y]
    {
        get => this[(x, y)];
        set => this[(x, y)] = value;
    }
    public T this[long x, long y]
    {
        get => this[(x, y)];
        set => this[(x, y)] = value;
    }

    public bool ContainsPoint(Point p) => points.ContainsKey(p);
    public bool Contains(T t) => points.ContainsValue(t);

    public bool TryGetValue(Point p, [MaybeNullWhen(false)] out T value)
        => points.TryGetValue(p, out value);

    public bool TryGetPoint(T value, [MaybeNullWhen(false)] out Point key)
    {
        foreach (var (k, v) in points)
        {
            if (EqualityComparer<T>.Default.Equals(v, value))
            {
                key = k;
                return true;
            }
        }

        key = default;
        return false;
    }

    public InfiniteGrid()
    {
        points = [];
        MinX = 0;
        MaxX = 0;
        MinY = 0;
        MaxY = 0;
    }

    public InfiniteGrid(IEnumerable<(Point p, T t)> points) : this()
    {
        foreach (var (p, t) in points)
        {
            this.points.Add(p, t);
        }
    }

    public InfiniteGrid(Dictionary<Point, T> points)
        : this(points.Select(kvp => (kvp.Key, kvp.Value))) { }
}
