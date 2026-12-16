namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class RuntimeCompilationWorkloadTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(16)]
    [InlineData(256)]
    public void DispatchAndInliningPreserveTheExactSum(int size)
    {
        var input = SequenceWorkload.CreateInput(size);
        var receiver = new PrimaryRuntimeOperation();
        var expected = input.Sum(value => (long)(unchecked(value * 17 + 3) & 4095));

        Assert.Equal(expected, DispatchWorkload.SumStatic(input));
        Assert.Equal(expected, DispatchWorkload.SumDirect(input, receiver));
        Assert.Equal(expected, DispatchWorkload.SumVirtual(input, receiver));
        Assert.Equal(expected, DispatchWorkload.SumInterface(input, receiver));
        Assert.Equal(expected, DispatchWorkload.SumGeneric(input, new ValueRuntimeOperation()));
        Assert.Equal(expected, DispatchWorkload.SumWithInlineHint(input));
        Assert.Equal(expected, DispatchWorkload.SumWithoutInlining(input));
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 2)]
    public void ProfiledCallSiteChangesReceiverShapeWhilePreservingOutput(bool polymorphic, int types)
    {
        var input = SequenceWorkload.CreateInput(32);
        var receivers = DispatchWorkload.CreateReceivers(input.Length, polymorphic);

        Assert.Equal(types, receivers.Select(receiver => receiver.GetType()).Distinct().Count());
        Assert.Equal(DispatchWorkload.SumStatic(input), DispatchWorkload.SumAtCallSite(input, receivers));
    }

    [Fact]
    public void ProfiledCallSiteRejectsAnUnequalReceiverCount()
    {
        Assert.Throws<ArgumentException>(() => DispatchWorkload.SumAtCallSite([5], []));
    }

    [Fact]
    public void TieredWorkloadReturnsAStableChecksumOnSignedInputs()
    {
        int[] input = [0, 1, -1, int.MinValue, int.MaxValue];

        Assert.Equal(5_567_250_109L, TieredCompilationWorkload.Sum(input));
        Assert.Equal(0L, TieredCompilationWorkload.Sum([]));
    }
}
