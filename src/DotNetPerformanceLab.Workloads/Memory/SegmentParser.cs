namespace DotNetPerformanceLab.Workloads.Memory;

public static class SegmentParser
{
    private const char Delimiter = ',';
    private const long Step = 104729;
    private const long FirstValue = 142857;
    private const long Modulus = 1_000_000_000;

    public static string CreateInput(int tokenCount)
    {
        var input = new StringBuilder();
        for (var index = 0; index < tokenCount; index++)
        {
            if (index > 0)
            {
                input.Append(Delimiter);
            }

            var value = (FirstValue + index * Step) % Modulus;
            input.Append(value.ToString(CultureInfo.InvariantCulture));
        }

        return input.ToString();
    }

    public static ParseResult ParseSplit(string input)
    {
        var tokens = input.Split(Delimiter);
        long sum = 0;
        foreach (var token in tokens)
        {
            if (!TryParseString(token, out var value))
            {
                return ParseResult.Invalid;
            }

            sum += value;
        }

        return new ParseResult(true, tokens.Length, sum);
    }

    public static ParseResult ParseSubstring(string input)
    {
        var start = 0;
        var count = 0;
        long sum = 0;
        while (true)
        {
            var delimiter = input.IndexOf(Delimiter, start);
            var end = delimiter < 0 ? input.Length : delimiter;
            if (!TryParseString(input.Substring(start, end - start), out var value))
            {
                return ParseResult.Invalid;
            }

            count++;
            sum += value;
            if (delimiter < 0)
            {
                return new ParseResult(true, count, sum);
            }

            start = delimiter + 1;
        }
    }

    public static ParseResult ParseSpan(string input)
    {
        var remaining = input.AsSpan();
        var count = 0;
        long sum = 0;
        while (true)
        {
            var delimiter = remaining.IndexOf(Delimiter);
            var token = delimiter < 0 ? remaining : remaining[..delimiter];
            // The numeric parser permits trailing NULs. The text format rejects them.
            if (!int.TryParse(token, NumberStyles.None, CultureInfo.InvariantCulture, out var value) ||
                token[^1] == '\0')
            {
                return ParseResult.Invalid;
            }

            count++;
            sum += value;
            if (delimiter < 0)
            {
                return new ParseResult(true, count, sum);
            }

            remaining = remaining[(delimiter + 1)..];
        }
    }

    private static bool TryParseString(string token, out int value)
    {
        return int.TryParse(token, NumberStyles.None, CultureInfo.InvariantCulture, out value) && token[^1] != '\0';
    }
}
