namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class VectorAggregationWorkloadTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(16)]
    [InlineData(1031)]
    [InlineData(32771)]
    public void SupportedVectorsPreserveTheExactWideSumAndScalarTail(int size)
    {
        var input = VectorAggregationWorkload.CreateInput(size);
        for (var index = 0; index < input.Length; index += 2)
        {
            input[index] = int.MaxValue;
        }

        var expected = input.Sum(static value => (long)value);

        Assert.Equal(expected, VectorAggregationWorkload.SumScalar(input));
        AssertVector(VectorAggregationWorkload.SupportsVector, () => VectorAggregationWorkload.SumVector(input), expected);
        AssertVector(VectorAggregationWorkload.SupportsVector128, () => VectorAggregationWorkload.SumVector128(input), expected);
        AssertVector(VectorAggregationWorkload.SupportsVector256, () => VectorAggregationWorkload.SumVector256(input), expected);
    }

    private static void AssertVector(bool supported, Func<long> run, long expected)
    {
        if (supported)
        {
            Assert.Equal(expected, run());
        }
        else
        {
            Assert.Throws<PlatformNotSupportedException>(() => run());
        }
    }
}
