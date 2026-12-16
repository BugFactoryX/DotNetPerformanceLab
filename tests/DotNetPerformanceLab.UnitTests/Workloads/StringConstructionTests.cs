namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class StringConstructionTests
{
    [Theory]
    [InlineData("a", "", "ő", "🙂")]
    [InlineData("", "", "", "")]
    [InlineData("abc", "def", "ghi", "jkl")]
    public void FixedVariantsPreserveEveryFragment(string first, string second, string third, string fourth)
    {
        var expected = string.Join("", first, second, third, fourth);

        Assert.Equal(expected, StringConstruction.ConcatenateFour(first, second, third, fourth));
        Assert.Equal(expected, StringConstruction.BuildFour(first, second, third, fourth));
        Assert.Equal(expected, StringConstruction.InterpolateFour(first, second, third, fourth));
        Assert.Equal(expected, StringConstruction.ConcatFour(first, second, third, fourth));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(8)]
    [InlineData(64)]
    [InlineData(512)]
    public void BatchVariantsProduceTheSameTextInTheSameOrder(int size)
    {
        var fragments = StringConstruction.CreateFragments(size);
        var expected = string.Join("", fragments);

        Assert.Equal(size * StringConstruction.FragmentLength, expected.Length);
        Assert.Equal(expected, StringConstruction.Concatenate(fragments));
        Assert.Equal(expected, StringConstruction.Build(fragments));
        Assert.Equal(expected, StringConstruction.BuildPresized(fragments));
        Assert.Equal(expected, StringConstruction.Concat(fragments));
    }
}
