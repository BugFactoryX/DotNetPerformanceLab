namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class BoxingWorkloadTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(16)]
    [InlineData(512)]
    public void AllDispatchPathsComputeTheSameSum(int length)
    {
        AssertEquivalent(BoxingWorkload.CreateInput(length));
    }

    [Fact]
    public void BoxedAndValuePathsUseTheSameWideAccumulator()
    {
        AssertEquivalent([new(int.MaxValue), new(int.MaxValue), new(int.MinValue), new(-11)]);
    }

    private static void AssertEquivalent(NumericSample[] input)
    {
        var expected = input.Sum(sample => (long)sample.Value);

        Assert.Equal(expected, BoxingWorkload.SumValues(input));
        Assert.Equal(expected, BoxingWorkload.SumGenerically(input));
        Assert.Equal(expected, BoxingWorkload.SumWithUnboxing(input));
        Assert.Equal(expected, BoxingWorkload.SumThroughInterface(input));
    }
}
