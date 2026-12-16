namespace DotNetPerformanceLab.Workloads.Memory;

public static class ScratchBufferWorkload
{
    public const int MaxStackLength = 256;

    public static long UseHeapArray(int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        var values = new int[length];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = ValueAt(index, length);
        }

        long sum = 0;
        foreach (var value in values)
        {
            sum += value;
        }

        return sum;
    }

    public static long UseHeapSpan(int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        return FillAndSum(new int[length]);
    }

    public static long UseStackSpan(int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(length, MaxStackLength);
        Span<int> buffer = stackalloc int[length];
        return FillAndSum(buffer);
    }

    private static long FillAndSum(Span<int> buffer)
    {
        for (var index = 0; index < buffer.Length; index++)
        {
            buffer[index] = ValueAt(index, buffer.Length);
        }

        long sum = 0;
        foreach (var value in buffer)
        {
            sum += value;
        }

        return sum;
    }

    private static int ValueAt(int index, int length) => unchecked((index * 3) ^ length);
}
