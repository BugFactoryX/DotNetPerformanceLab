namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class InvocationWorkloadTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(16)]
    [InlineData(256)]
    public void InvocationPathsMatchTheDirectBatch(int length)
    {
        AssertEquivalent(SequenceWorkload.CreateInput(length));
    }

    [Fact]
    public void InvocationPathsPreserveIntegerOverflowSemantics()
    {
        AssertEquivalent([int.MinValue, -1, 0, 1, int.MaxValue]);
    }

    [Theory]
    [InlineData(nameof(InvocationWorkload.Mix))]
    [InlineData(nameof(InvocationWorkload.Offset))]
    public void DiscoveryAndCreationVariantsTargetTheSameMethod(string methodName)
    {
        var byName = InvocationWorkload.ResolveByName(methodName);
        var bySignature = InvocationWorkload.ResolveBySignature(methodName);
        var bound = InvocationWorkload.BindDelegate(byName);
        var compiled = InvocationWorkload.CompileExpression(bySignature);
        const int value = 913;
        var expected = methodName == nameof(InvocationWorkload.Mix)
            ? InvocationWorkload.Mix(value)
            : InvocationWorkload.Offset(value);

        Assert.Equal(byName, bySignature);
        Assert.Equal(expected, bound(value));
        Assert.Equal(expected, compiled(value));
    }

    [Fact]
    public void MissingMetadataFailsBothLookups()
    {
        const string missing = "MissingTarget";

        Assert.Throws<MissingMethodException>(() => InvocationWorkload.ResolveByName(missing));
        Assert.Throws<MissingMethodException>(() => InvocationWorkload.ResolveBySignature(missing));
    }

    private static void AssertEquivalent(int[] input)
    {
        var target = InvocationWorkload.ResolveBySignature(nameof(InvocationWorkload.Mix));
        var direct = InvocationWorkload.SumDirect(input);

        Assert.Equal(direct, InvocationWorkload.SumWithLookup(input));
        Assert.Equal(direct, InvocationWorkload.SumWithReflection(input, target));
        Assert.Equal(direct, InvocationWorkload.SumWithDelegate(input, InvocationWorkload.BindDelegate(target)));
        Assert.Equal(direct, InvocationWorkload.SumWithDelegate(input, InvocationWorkload.CompileExpression(target)));
    }
}
