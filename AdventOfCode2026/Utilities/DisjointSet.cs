namespace AdventOfCode2026.Utilities;

public class DisjointSet<T>(IEqualityComparer<T>? comparer = null) where T : notnull
{
    private readonly Dictionary<T, T> _parent = [with(comparer)];
    private readonly Dictionary<T, int> _rank = [with(comparer)];
    private readonly Dictionary<T, int> _size = [with(comparer)];

    public int SetCount { get; private set; }
    public int ElementCount => _parent.Count;

    public DisjointSet(IEnumerable<T> items, IEqualityComparer<T>? comparer = null) : this(comparer)
    {
        foreach (var item in items)
            MakeSet(item);
    }

    public bool MakeSet(T item)
    {
        if (_parent.ContainsKey(item))
            return false;

        _parent[item] = item;
        _rank[item] = 0;
        _size[item] = 1;
        SetCount++;
        return true;
    }

    public T Find(T item)
    {
        if (!_parent.ContainsKey(item))
            throw new KeyNotFoundException($"The item '{item}' does not exist in the DisjointSet.");

        T root = item;
        while (!EqualityComparer<T>.Default.Equals(root, _parent[root]) && !_parent.Comparer.Equals(root, _parent[root]))
            root = _parent[root];

        T current = item;
        while (!_parent.Comparer.Equals(current, root))
        {
            T next = _parent[current];
            _parent[current] = root;
            current = next;
        }

        return root;
    }

    public bool Union(T x, T y, bool autoAdd = true)
    {
        if (autoAdd)
        {
            MakeSet(x);
            MakeSet(y);
        }

        T rootX = Find(x);
        T rootY = Find(y);

        if (_parent.Comparer.Equals(rootX, rootY))
            return false; // Already in the same set

        int rankX = _rank[rootX];
        int rankY = _rank[rootY];

        if (rankX < rankY)
        {
            _parent[rootX] = rootY;
            _size[rootY] += _size[rootX];
        }
        else if (rankX > rankY)
        {
            _parent[rootY] = rootX;
            _size[rootX] += _size[rootY];
        }
        else
        {
            _parent[rootY] = rootX;
            _size[rootX] += _size[rootY];
            _rank[rootX]++;
        }

        SetCount--;
        return true;
    }

    public int GetSetSize(T item)
        => _size[Find(item)];

    public bool Contains(T item)
        => _parent.ContainsKey(item);

    public bool AreConnected(T x, T y)
        => Contains(x) && Contains(y) && _parent.Comparer.Equals(Find(x), Find(y));

    public void Clear()
    {
        _parent.Clear();
        _rank.Clear();
        _size.Clear();
        SetCount = 0;
    }
}
