namespace DotNetPerformanceLab.Workloads.Runtime;

public static class VectorAggregationWorkload
{
    public static bool SupportsVector => Vector.IsHardwareAccelerated;
    public static bool SupportsVector128 => Vector128.IsHardwareAccelerated;
    public static bool SupportsVector256 => Vector256.IsHardwareAccelerated && (!X86Base.IsSupported || Avx2.IsSupported);

    public static int[] CreateInput(int size)
    {
        var input = new int[size];
        for (var index = 0; index < input.Length; index++)
        {
            input[index] = unchecked(index * 104729 + int.MinValue);
        }

        return input;
    }

    public static long SumScalar(ReadOnlySpan<int> input)
    {
        long sum = 0;
        foreach (var value in input)
        {
            sum += value;
        }

        return sum;
    }

    public static long SumVector(ReadOnlySpan<int> input)
    {
        if (!SupportsVector)
        {
            throw new PlatformNotSupportedException("Hardware-accelerated Vector<int> is unavailable.");
        }

        var low = Vector<long>.Zero;
        var high = Vector<long>.Zero;
        var width = Vector<int>.Count;
        var index = 0;
        for (; index <= input.Length - width; index += width)
        {
            Vector.Widen(new Vector<int>(input[index..]), out var lowValues, out var highValues);
            low += lowValues;
            high += highValues;
        }

        return Vector.Sum(low + high) + SumScalar(input[index..]);
    }

    public static long SumVector128(ReadOnlySpan<int> input)
    {
        if (!SupportsVector128)
        {
            throw new PlatformNotSupportedException("Hardware-accelerated Vector128<int> is unavailable.");
        }

        var low = Vector128<long>.Zero;
        var high = Vector128<long>.Zero;
        ref var source = ref MemoryMarshal.GetReference(input);
        var width = Vector128<int>.Count;
        var index = 0;
        for (; index <= input.Length - width; index += width)
        {
            var (lowValues, highValues) = Vector128.Widen(Vector128.LoadUnsafe(ref source, (nuint)index));
            low += lowValues;
            high += highValues;
        }

        return Vector128.Sum(low + high) + SumScalar(input[index..]);
    }

    public static long SumVector256(ReadOnlySpan<int> input)
    {
        if (!SupportsVector256)
        {
            throw new PlatformNotSupportedException("Hardware-accelerated Vector256<int> is unavailable.");
        }

        var low = Vector256<long>.Zero;
        var high = Vector256<long>.Zero;
        ref var source = ref MemoryMarshal.GetReference(input);
        var width = Vector256<int>.Count;
        var index = 0;
        for (; index <= input.Length - width; index += width)
        {
            var (lowValues, highValues) = Vector256.Widen(Vector256.LoadUnsafe(ref source, (nuint)index));
            low += lowValues;
            high += highValues;
        }

        return Vector256.Sum(low + high) + SumScalar(input[index..]);
    }
}
