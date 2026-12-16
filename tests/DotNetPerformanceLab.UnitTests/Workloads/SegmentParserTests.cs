namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class SegmentParserTests
{
    [Theory]
    [InlineData("0", 1, 0)]
    [InlineData("00001,2,2147483647", 3, 2147483650L)]
    [InlineData("2147483647,2147483647", 2, 4294967294L)]
    public void AllParsersProduceTheSameExpectedCountAndSum(string input, int count, long sum)
    {
        var expected = new ParseResult(true, count, sum);

        Assert.Equal(expected, SegmentParser.ParseSplit(input));
        Assert.Equal(expected, SegmentParser.ParseSubstring(input));
        Assert.Equal(expected, SegmentParser.ParseSpan(input));
    }

    [Theory]
    [InlineData("")]
    [InlineData(",1")]
    [InlineData("1,")]
    [InlineData("1,,2")]
    [InlineData("1,abc")]
    [InlineData("1,+2")]
    [InlineData("1,-2")]
    [InlineData("1, 2")]
    [InlineData("1,2147483648")]
    [InlineData("1,2\0")]
    public void InvalidTokensInvalidateTheWholeInput(string input)
    {
        Assert.Equal(ParseResult.Invalid, SegmentParser.ParseSplit(input));
        Assert.Equal(ParseResult.Invalid, SegmentParser.ParseSubstring(input));
        Assert.Equal(ParseResult.Invalid, SegmentParser.ParseSpan(input));
    }

    [Theory]
    [InlineData(16)]
    [InlineData(256)]
    [InlineData(4096)]
    public void BenchmarkInputsPreserveEquivalence(int size)
    {
        var input = SegmentParser.CreateInput(size);

        var split = SegmentParser.ParseSplit(input);

        Assert.True(split.Success);
        Assert.Equal(size, split.Count);
        Assert.Equal(split, SegmentParser.ParseSubstring(input));
        Assert.Equal(split, SegmentParser.ParseSpan(input));
    }
}
