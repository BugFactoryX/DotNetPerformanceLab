namespace DotNetPerformanceLab.Workloads.Runtime;

public static class TieredCompilationWorkload
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long Sum(ReadOnlySpan<int> input)
    {
        long sum = 0;
        foreach (var value in input)
        {
            var mixed = unchecked((uint)value * 0x7feb352dU + 17U);
            mixed ^= mixed >> 16;
            mixed = unchecked(mixed * 0x846ca68bU);
            sum += mixed & 0x7fffffffU;
        }

        return sum;
    }
}
