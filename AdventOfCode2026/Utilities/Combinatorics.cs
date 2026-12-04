namespace AdventOfCode2026.Utilities;

public static class Combinatorics
{
    public static long Factorial(long n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);

        checked
        {
            long result = 1;
            for (long i = 2; i <= n; i++)
                result *= i;
            return result;
        }
    }

    public static long RisingFactorial(long x, long n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);

        checked
        {
            long result = 1;
            for (long i = 0; i < n; i++)
                result *= x + i;
            return result;
        }
    }

    public static long FallingFactorial(long x, long n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);

        checked
        {
            long result = 1;
            for (long i = 0; i < n; i++)
                result *= x - i;
            return result;
        }
    }

    public static long Choose(long n, long k)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(k);

        if (k == 0)
            return 1;

        if (n < 0)
        {
            long sign = (k & 1) == 0 ? 1 : -1;
            return checked(sign * Choose(-n + k - 1, k));
        }

        if (k > n)
            return 0;

        k = Math.Min(k, n - k);

        checked
        {
            long result = 1;
            for (long i = 1; i <= k; i++)
                result = result * (n - k + i) / i;
            return result;
        }
    }

    public static long Multichoose(long n, long k)
        => Choose(n + k - 1, k);

    public static long Permute(long n, long k)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(k);

        if (n >= 0 && k > n)
            return 0;

        return FallingFactorial(n, k);
    }

    public static long Multinomial(long n, params ReadOnlySpan<long> k)
    {
        long sum = 0;
        foreach (long r in k)
        {
            if (r < 0)
                throw new ArgumentOutOfRangeException(nameof(k), "Multinomial coefficients are undefined for negative r.");

            sum = checked(sum + r);
        }

        if (sum != n)
            return 0;

        checked
        {
            long result = 1;
            long runningSum = 0;
            foreach (long r in k)
            {
                runningSum += r;
                result *= Choose(runningSum, r);
            }
            return result;
        }
    }
}

public static class CombinatoricsExtensionMethods
{
    public static IEnumerable<T[]> Choose<T>(this IEnumerable<T> elements, int k)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(k);

        if (k == 0)
        {
            yield return [];
            yield break;
        }

        IReadOnlyList<T> list = elements as IReadOnlyList<T> ?? [.. elements];
        int n = list.Count;
        if (k > n)
            yield break;

        int[] indices = [.. Enumerable.Range(0, k)];

        while (true)
        {
            T[] result = new T[k];
            for (int i = 0; i < k; i++)
                result[i] = list[indices[i]];
            yield return result;

            int pos = k - 1;
            while (pos >= 0 && indices[pos] == n - k + pos)
                pos--;

            if (pos < 0)
                yield break;

            indices[pos]++;
            for (int i = pos + 1; i < k; i++)
                indices[i] = indices[i - 1] + 1;
        }
    }

    public static IEnumerable<T[]> Multichoose<T>(this IEnumerable<T> elements, int k)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(k);

        if (k == 0)
        {
            yield return [];
            yield break;
        }

        IReadOnlyList<T> list = elements as IReadOnlyList<T> ?? [.. elements];
        int n = list.Count;
        if (n == 0)
            yield break;

        int[] indices = new int[k];

        while (true)
        {
            T[] result = new T[k];
            for (int i = 0; i < k; i++)
                result[i] = list[indices[i]];
            yield return result;

            int pos = k - 1;
            while (pos >= 0 && indices[pos] == n - 1)
                pos--;

            if (pos < 0)
                yield break;

            int next = indices[pos] + 1;
            for (int i = pos; i < k; i++)
                indices[i] = next;
        }
    }

    public static IEnumerable<T[]> Permute<T>(this IEnumerable<T> elements)
    {
        T[] array = [.. elements];
        int n = array.Length;

        if (n == 0)
        {
            yield return [];
            yield break;
        }

        yield return [.. array];

        int[] c = new int[n];
        int i = 0;

        while (i < n)
        {
            if (c[i] < i)
            {
                int swapIndex = (i & 1) == 0 ? 0 : c[i];
                (array[swapIndex], array[i]) = (array[i], array[swapIndex]);
                yield return [.. array];
                c[i]++;
                i = 0;
            }
            else
            {
                c[i] = 0;
                i++;
            }
        }
    }
}