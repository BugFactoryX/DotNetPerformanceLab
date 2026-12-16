namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class ScratchBufferWorkloadTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(16)]
    [InlineData(ScratchBufferWorkload.MaxStackLength)]
    public void HeapAndStackScratchBuffersComputeTheSameSum(int length)
    {
        var expected = Enumerable.Range(0, length).Sum(index => (long)((index * 3) ^ length));

        Assert.Equal(expected, ScratchBufferWorkload.UseHeapArray(length));
        Assert.Equal(expected, ScratchBufferWorkload.UseHeapSpan(length));
        Assert.Equal(expected, ScratchBufferWorkload.UseStackSpan(length));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(ScratchBufferWorkload.MaxStackLength + 1)]
    public void StackBufferRejectsUnsupportedLengths(int length)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ScratchBufferWorkload.UseStackSpan(length));
    }
}
