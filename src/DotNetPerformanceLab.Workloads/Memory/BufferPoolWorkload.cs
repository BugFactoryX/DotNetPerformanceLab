namespace DotNetPerformanceLab.Workloads.Memory;

public static class BufferPoolWorkload
{
    public const int ReuseCount = 8;

    public static long AllocateAndProcess(int length, byte marker)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        return FillAndSample(new byte[length], marker);
    }

    public static long RentAndProcess(ArrayPool<byte> pool, int length, byte marker)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        var buffer = pool.Rent(length);
        try
        {
            return FillAndSample(buffer.AsSpan(0, length), marker);
        }
        finally
        {
            pool.Return(buffer, clearArray: true);
        }
    }

    public static long ProcessRepeatedly(Span<byte> buffer)
    {
        long total = 0;
        for (var pass = 0; pass < ReuseCount; pass++)
        {
            total += FillAndSample(buffer, (byte)(13 + pass));
        }

        return total;
    }

    public static long AllocateRepeatedly(int length)
    {
        long total = 0;
        for (var pass = 0; pass < ReuseCount; pass++)
        {
            total += AllocateAndProcess(length, (byte)(13 + pass));
        }

        return total;
    }

    private static long FillAndSample(Span<byte> buffer, byte marker)
    {
        buffer.Fill(marker);
        return buffer.IsEmpty ? 0 : (long)buffer.Length + buffer[0] + buffer[^1];
    }
}
