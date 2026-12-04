using System.Text;

namespace AdventOfCode2026.Utilities;

// (i didnt feel like using List<char>)
public class MutableString
{
    private readonly StringBuilder _sb;

    public MutableString(string value = "") => _sb = new StringBuilder(value);
    private MutableString(StringBuilder sb) => _sb = new StringBuilder(sb.ToString());

    public int Length => _sb.Length;

    public char this[int index]
    {
        get => _sb[index];
        set => _sb[index] = value;
    }

    public static MutableString operator +(MutableString a, string b)
    {
        var copy = new MutableString(a._sb);
        copy._sb.Append(b);
        return copy;
    }

    public static MutableString operator +(MutableString a, char b)
    {
        var copy = new MutableString(a._sb);
        copy._sb.Append(b);
        return copy;
    }

    public static implicit operator MutableString(string s) => new(s);
    public override string ToString() => _sb.ToString();
}