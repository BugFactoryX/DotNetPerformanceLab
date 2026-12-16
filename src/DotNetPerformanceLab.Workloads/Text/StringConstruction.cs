namespace DotNetPerformanceLab.Workloads.Text;

public static class StringConstruction
{
    public const int FragmentLength = 64;

    public static string[] CreateFragments(int count, int fragmentLength = FragmentLength)
    {
        var fragments = new string[count];
        for (var index = 0; index < fragments.Length; index++)
        {
            fragments[index] = FormattableString.Invariant($"P{index:D3}").PadRight(fragmentLength, '.');
        }

        return fragments;
    }

    public static string ConcatenateFour(string first, string second, string third, string fourth) =>
        first + second + third + fourth;

    public static string BuildFour(string first, string second, string third, string fourth) =>
        new StringBuilder().Append(first).Append(second).Append(third).Append(fourth).ToString();

    public static string InterpolateFour(string first, string second, string third, string fourth) =>
        $"{first}{second}{third}{fourth}";

    public static string ConcatFour(string first, string second, string third, string fourth) =>
        string.Concat(first, second, third, fourth);

    public static string Concatenate(string[] fragments)
    {
        var text = string.Empty;
        foreach (var fragment in fragments)
        {
            text += fragment;
        }

        return text;
    }

    public static string Build(string[] fragments)
    {
        var builder = new StringBuilder();
        foreach (var fragment in fragments)
        {
            builder.Append(fragment);
        }

        return builder.ToString();
    }

    public static string BuildPresized(string[] fragments)
    {
        var length = 0;
        foreach (var fragment in fragments)
        {
            length = checked(length + fragment.Length);
        }

        var builder = new StringBuilder(length);
        foreach (var fragment in fragments)
        {
            builder.Append(fragment);
        }

        return builder.ToString();
    }

    public static string Concat(string[] fragments) => string.Concat(fragments);
}
