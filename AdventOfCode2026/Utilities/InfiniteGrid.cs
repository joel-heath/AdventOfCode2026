using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Utilities;

public class InfiniteGrid<T> : IEnumerable<(Point P, T T)>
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
            if (p.X > MaxX) MaxX = p.X;
            if (p.X < MinX) MinX = p.X;
            if (p.Y > MaxY) MaxY = p.Y;
            if (p.Y < MinY) MinY = p.Y;
        }
    }

    public InfiniteGrid(IEnumerable<(T t, Point p)> points)
        : this(points.Select(p => (p.p, p.t))) { }

    public InfiniteGrid(Dictionary<Point, T> points)
        : this(points.Select(kvp => (kvp.Key, kvp.Value))) { }

    public InfiniteGrid(Dictionary<T, Point> points)
        : this(points.Select(kvp => (kvp.Value, kvp.Key))) { }

    public void Render()
    {
        Console.WriteLine();
        Console.WriteLine($"Width: {Width}");
        Console.WriteLine($"Height: {Height}");
        Console.WriteLine();

        int xWidth = points.Values.Select(v => v is null ? "null" : v.ToString()).Max(s => s is null ? 4 : s.Length) + 1;

        for (long y = MinY; y <= MaxY; y++)
        {
            for (long x = MinX; x <= MaxX; x++)
            {
                if (TryGetValue((x, y), out T? label))
                {
                    var rendered = label?.ToString() ?? "null";
                    Console.Write(rendered.PadRight(xWidth));
                }
                else
                    Console.Write(new string(' ', xWidth));
            }
            Console.WriteLine();
        }
        Console.WriteLine();
        Console.ReadKey();
    }

    public void RenderToFile(string path)
    {
        StringBuilder output = new();
        output.AppendLine();
        output.AppendLine($"Width: {Width}");
        output.AppendLine($"Height: {Height}");
        output.AppendLine();

        int xWidth = points.Values.Select(v => v is null ? "null" : v.ToString()).Max(s => s is null ? 4 : s.Length) + 1;

        for (long y = MinY; y <= MaxY; y++)
        {
            for (long x = MinX; x <= MaxX; x++)
            {
                if (TryGetValue((x, y), out T? label))
                {
                    var rendered = label?.ToString() ?? "null";
                    output.Append(rendered.PadRight(xWidth));
                }
                else
                    output.Append(' ', xWidth);
            }
            output.AppendLine();
        }
        output.AppendLine();

        File.WriteAllText(path, output.ToString());
    }
}

public static class GridExtensionMethods
{
    public static InfiniteGrid<T> Translate<T>(this InfiniteGrid<T> grid, Point delta)
        => new(grid.Select(p => (p.P + delta, p.T)));

    public static InfiniteGrid<T> Rotate<T>(this InfiniteGrid<T> grid)
        => new(grid.Select(p => (new Point(-p.P.Y, p.P.X), p.T)));

    public static InfiniteGrid<T> RotateClockwise<T>(this InfiniteGrid<T> grid)
        => new(grid.Select(p => (new Point(p.P.Y, -p.P.X), p.T)));

    public static InfiniteGrid<T> Rotate180<T>(this InfiniteGrid<T> grid)
        => new(grid.Select(p => (new Point(-p.P.X, -p.P.Y), p.T)));

    public static InfiniteGrid<T> RotateAbout<T>(this InfiniteGrid<T> grid, Point center)
        => grid.Translate(-center).Rotate().Translate(center);

    public static InfiniteGrid<T> Transpose<T>(this InfiniteGrid<T> grid)
        => new(grid.Select(p => (new Point(p.P.Y, p.P.X), p.T)));

    public static InfiniteGrid<T> Scale<T>(this InfiniteGrid<T> grid, long scaleFactor)
        => new(grid.Select(p => (p.P * scaleFactor, p.T)));

    public static InfiniteGrid<T> ScaleReciprocal<T>(this InfiniteGrid<T> grid, long scaleFactor)
        => new(grid.Select(p => (p.P / scaleFactor, p.T)));

    public static InfiniteGrid<T> ScaleAbout<T>(this InfiniteGrid<T> grid, long scaleFactor, Point center)
        => grid.Translate(-center).Scale(scaleFactor).Translate(center);

    public static InfiniteGrid<T> ScaleAboutReciprocal<T>(this InfiniteGrid<T> grid, long scaleFactor, Point center)
        => grid.Translate(-center).ScaleReciprocal(scaleFactor).Translate(center);

    public static InfiniteGrid<T> ScaleX<T>(this InfiniteGrid<T> grid, long scaleFactor)
        => new(grid.Select(p => (new Point(p.P.X * scaleFactor, p.P.Y), p.T)));

    public static InfiniteGrid<T> ScaleY<T>(this InfiniteGrid<T> grid, long scaleFactor)
        => new(grid.Select(p => (new Point(p.P.X, p.P.Y * scaleFactor), p.T)));

    public static InfiniteGrid<T> ScaleXReciprocal<T>(this InfiniteGrid<T> grid, long scaleFactor)
        => new(grid.Select(p => (new Point(p.P.X / scaleFactor, p.P.Y), p.T)));

    public static InfiniteGrid<T> ScaleYReciprocal<T>(this InfiniteGrid<T> grid, long scaleFactor)
        => new(grid.Select(p => (new Point(p.P.X, p.P.Y / scaleFactor), p.T)));

    /// <summary>
    /// Shrinks the grid to scale as much as possible, placing the top left corner at (0,0)
    /// Suitable for rendering
    /// </summary>
    public static InfiniteGrid<T> ShrinkEvenly<T>(this InfiniteGrid<T> grid)
    {
        var translated = grid.Translate((-grid.MinX, -grid.MinY)); // top left corner at 0,0

        List<Point> deltas = [.. translated.Select(p => p.P).Choose(2).Select(pair => pair.ToList()).Select(pair => pair[1] - pair[0])];

        long hcf = Utils.GCF(deltas.SelectMany(d => new List<long>() { d.X, d.Y }));

        return translated.ScaleReciprocal(hcf);
    }

    /// <summary>
    /// Shrinks the grid as much as possible, placing the top left corner at (0,0)
    /// Suitable for rendering
    /// Shrinks X and Y independently meaning co-axis scale not preserved
    /// </summary>
    public static InfiniteGrid<T> ShrinkIndependently<T>(this InfiniteGrid<T> grid)
    {
        var translated = grid.Translate((-grid.MinX, -grid.MinY)); // top left corner at 0,0

        List<Point> deltas = [.. translated.Select(p => p.P).Choose(2).Select(pair => pair.ToList()).Select(pair => pair[1] - pair[0])];

        long xHCF = Utils.GCF(deltas.Select(d => d.X));
        long yHCF = Utils.GCF(deltas.Select(d => d.Y));

        return translated.ScaleXReciprocal(xHCF).ScaleYReciprocal(yHCF);
    }

    /// <summary>
    /// Shrinks the grid maximally, not to scale, placing the top left corner at (0,0)
    /// Suitable for rendering
    /// </summary>
    public static InfiniteGrid<T> ShrinkUnevenly<T>(this InfiniteGrid<T> grid)
    {
        var xRanks = grid.Select(point => point.P.X)
            .Distinct()
            .OrderBy(x => x)
            .Select((x, index) => (x, index))
            .ToDictionary(point => point.x, point => (long)point.index);
        var yRanks = grid.Select(point => point.P.Y)
            .Distinct()
            .OrderBy(y => y)
            .Select((y, index) => (y, index))
            .ToDictionary(point => point.y, point => (long)point.index);

        return new InfiniteGrid<T>(grid.Select(point =>
            (new Point(xRanks[point.P.X], yRanks[point.P.Y]), point.T)));
    }
}
