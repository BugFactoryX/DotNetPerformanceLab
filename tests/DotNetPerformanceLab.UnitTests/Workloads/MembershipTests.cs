namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class MembershipTests
{
    [Theory]
    [InlineData(16, 0, 0)]
    [InlineData(16, 50, 32)]
    [InlineData(16, 100, 64)]
    [InlineData(1024, 50, 32)]
    [InlineData(65536, 0, 0)]
    [InlineData(65536, 100, 64)]
    public void OrdinalMembershipCountsTheSameHits(int size, int hitPercent, int expected)
    {
        var keys = MembershipWorkload.CreateKeys(size);
        var probes = MembershipWorkload.CreateProbes(keys, hitPercent);
        var list = MembershipWorkload.BuildList(keys);
        var set = MembershipWorkload.BuildHashSet(keys);

        var listHits = MembershipWorkload.CountListHits(list, probes);
        var setHits = MembershipWorkload.CountHashSetHits(set, probes);

        Assert.Equal(expected, listHits);
        Assert.Equal(expected, setHits);
        Assert.Equal(list.Count, set.Count);
    }

    [Theory]
    [InlineData("key", true)]
    [InlineData("KEY", false)]
    [InlineData("", true)]
    [InlineData("missing", false)]
    public void DuplicateInputKeysKeepTheSameCaseSensitiveMembership(string probe, bool expected)
    {
        string[] keys = ["key", "key", "", "alpha"];

        var list = MembershipWorkload.BuildList(keys);
        var set = MembershipWorkload.BuildHashSet(keys);

        Assert.Equal(expected, list.Contains(probe));
        Assert.Equal(expected, set.Contains(probe));
    }
}
