using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Utilities;

internal class InfiniteGrid<T> : IEnumerable<(Point P, T T)>
{
    private Dictionary<Point, T> points;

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

    public bool TryGetPoint(T value, [MaybeNullWhen(false)] out Point point)
    {
        foreach (var (p, t) in points)
        {
            if (EqualityComparer<T>.Default.Equals(t, value))
            {
                point = p;
                return true;
            }
        }

        point = default;
        return false;
    }

    public Point PointOf(T value)
    {
        if (TryGetPoint(value, out var point))
            return point;

        throw new ArgumentException("Value not found");

    }

    public IEnumerator<(Point, T)> GetEnumerator()
    {
        foreach (var (p, t) in points)
            yield return (p, t);
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public void Translate(Point delta)
        => points = points.ToDictionary(kvp => kvp.Key + delta, kvp => kvp.Value);

    public void Rotate()
        => points = points.ToDictionary(kvp => new Point(-kvp.Key.Y, kvp.Key.X), kvp => kvp.Value);

    public void RotateAbout(Point center)
    {
        Translate(-center);
        Rotate();
        Translate(center);
    }

    public void Transpose()
        => points = points.ToDictionary(kvp => new Point(kvp.Key.Y, kvp.Key.X), kvp => kvp.Value);


    public void RotateClockwise()
        => points = points.ToDictionary(kvp => new Point(kvp.Key.Y, -kvp.Key.X), kvp => kvp.Value);

    public void Rotate180()
        => points = points.ToDictionary(kvp => new Point(-kvp.Key.X, -kvp.Key.Y), kvp => kvp.Value);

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
