namespace DotNetPerformanceLab.Workloads.Runtime;

public static class DispatchWorkload
{
    public static RuntimeOperation CreateReceiver(bool alternate) =>
        alternate ? new AlternateRuntimeOperation() : new PrimaryRuntimeOperation();

    public static IRuntimeOperation[] CreateReceivers(int length, bool polymorphic)
    {
        var receivers = new IRuntimeOperation[length];
        var primary = CreateReceiver(alternate: false);
        var alternate = polymorphic ? CreateReceiver(alternate: true) : primary;
        for (var index = 0; index < receivers.Length; index++)
        {
            receivers[index] = (index & 1) == 0 ? primary : alternate;
        }

        return receivers;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long SumDirect(ReadOnlySpan<int> input, PrimaryRuntimeOperation receiver)
    {
        long sum = 0;
        foreach (var value in input)
        {
            sum += receiver.Transform(value);
        }

        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long SumStatic(ReadOnlySpan<int> input)
    {
        long sum = 0;
        foreach (var value in input)
        {
            sum += Transform(value);
        }

        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long SumVirtual(ReadOnlySpan<int> input, RuntimeOperation receiver)
    {
        long sum = 0;
        foreach (var value in input)
        {
            sum += receiver.Transform(value);
        }

        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long SumInterface(ReadOnlySpan<int> input, IRuntimeOperation receiver)
    {
        long sum = 0;
        foreach (var value in input)
        {
            sum += receiver.Transform(value);
        }

        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long SumGeneric<T>(ReadOnlySpan<int> input, T receiver) where T : struct, IRuntimeOperation
    {
        long sum = 0;
        foreach (var value in input)
        {
            sum += receiver.Transform(value);
        }

        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long SumAtCallSite(ReadOnlySpan<int> input, ReadOnlySpan<IRuntimeOperation> receivers)
    {
        if (input.Length != receivers.Length)
        {
            throw new ArgumentException("The receiver count must match the input length.", nameof(receivers));
        }

        long sum = 0;
        for (var index = 0; index < input.Length; index++)
        {
            sum += receivers[index].Transform(input[index]);
        }

        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long SumWithInlineHint(ReadOnlySpan<int> input)
    {
        long sum = 0;
        foreach (var value in input)
        {
            sum += InlineTransform(value);
        }

        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long SumWithoutInlining(ReadOnlySpan<int> input)
    {
        long sum = 0;
        foreach (var value in input)
        {
            sum += CallTransform(value);
        }

        return sum;
    }

    internal static int Transform(int value) => unchecked(value * 17 + 3) & 4095;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int InlineTransform(int value) => Transform(value);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int CallTransform(int value) => Transform(value);
}
