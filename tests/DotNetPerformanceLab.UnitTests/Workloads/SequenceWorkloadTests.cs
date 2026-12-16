namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class SequenceWorkloadTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(16)]
    [InlineData(4096)]
    public void VariantsProduceTheSameOrderedResults(int length)
    {
        AssertEquivalent(SequenceWorkload.CreateInput(length));
    }

    [Fact]
    public void VariantsAgreeOnNegativeValuesAndIntegerExtremes()
    {
        AssertEquivalent([int.MaxValue, 0, -4, int.MinValue, 8, int.MaxValue, -1]);
    }

    private static void AssertEquivalent(int[] input)
    {
        var filtered = input.Where(value => value % 4 == 0).ToArray();
        var projected = input.Select(value => unchecked(value * 3 + 1)).ToArray();
        var sum = input.Aggregate(0L, (total, value) => total + value);

        Assert.Equal(filtered, SequenceWorkload.FilterWithLinq(input));
        Assert.Equal(filtered, SequenceWorkload.FilterWithFor(input));
        Assert.Equal(filtered, SequenceWorkload.FilterWithForeach(input));
        Assert.Equal(projected, SequenceWorkload.ProjectWithLinq(input));
        Assert.Equal(projected, SequenceWorkload.ProjectWithFor(input));
        Assert.Equal(projected, SequenceWorkload.ProjectWithForeach(input));
        Assert.Equal(sum, SequenceWorkload.SumWithLinq(input));
        Assert.Equal(sum, SequenceWorkload.SumWithFor(input));
        Assert.Equal(sum, SequenceWorkload.SumWithForeach(input));
    }
}
