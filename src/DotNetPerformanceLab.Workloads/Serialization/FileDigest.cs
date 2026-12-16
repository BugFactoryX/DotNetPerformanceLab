namespace DotNetPerformanceLab.Workloads.Serialization;

public readonly record struct FileDigest(int Length, long Sum)
{
    public FileDigest Add(ReadOnlySpan<byte> bytes)
    {
        var sum = Sum;
        foreach (var value in bytes)
        {
            sum += value;
        }

        return new FileDigest(Length + bytes.Length, sum);
    }

    public FileDigest AddAscii(ReadOnlySpan<char> characters)
    {
        var sum = Sum;
        foreach (var value in characters)
        {
            sum += value;
        }

        return new FileDigest(Length + characters.Length, sum);
    }
}
