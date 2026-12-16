namespace DotNetPerformanceLab.Workloads.Memory;

public static class BoxingWorkload
{
    public static NumericSample[] CreateInput(int length) =>
        Enumerable.Range(0, length).Select(static index => new NumericSample(index * 17 - 31)).ToArray();

    public static long SumValues(NumericSample[] input)
    {
        long sum = 0;
        foreach (var sample in input)
        {
            sum += ReadValue(sample);
        }

        return sum;
    }

    public static long SumGenerically<T>(T[] input) where T : struct, INumericSample
    {
        long sum = 0;
        foreach (var sample in input)
        {
            sum += ReadGeneric(sample);
        }

        return sum;
    }

    public static long SumWithUnboxing(NumericSample[] input)
    {
        long sum = 0;
        foreach (var sample in input)
        {
            sum += ReadObject(sample);
        }

        return sum;
    }

    public static long SumThroughInterface(NumericSample[] input)
    {
        long sum = 0;
        foreach (var sample in input)
        {
            sum += ReadInterface(sample);
        }

        return sum;
    }

    // Every variant crosses one call boundary so the JIT cannot erase the caller's boxing
    // by inlining the consumer and seeing that the reference never escapes the call.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ReadValue(NumericSample sample) => sample.Value;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ReadGeneric<T>(T sample) where T : struct, INumericSample => sample.Value;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ReadObject(object sample) => ((NumericSample)sample).Value;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ReadInterface(INumericSample sample) => sample.Value;
}
