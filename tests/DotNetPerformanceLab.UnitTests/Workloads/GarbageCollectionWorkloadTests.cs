namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class GarbageCollectionWorkloadTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(64)]
    [InlineData(4096)]
    public void AllocationPathsProduceTheSameSumAndRespectTheirRetentionPolicy(int count)
    {
        var shortRoots = AllocationLifetimeWorkload.CreateSlots(1);
        var retained = AllocationLifetimeWorkload.CreateSlots(AllocationLifetimeWorkload.RetainedSlots);
        var reused = AllocationLifetimeWorkload.CreateSlots(AllocationLifetimeWorkload.RetainedSlots);
        var previousRetained = retained.ToArray();
        var previousReused = reused.ToArray();
        var expected = (long)count * (count + 1) / 2;

        Assert.Equal(expected, AllocationLifetimeWorkload.Allocate(count, shortRoots));
        Assert.Equal(expected, AllocationLifetimeWorkload.Allocate(count, retained));
        Assert.Equal(expected, AllocationLifetimeWorkload.Reuse(count, reused));
        Assert.Equal(count, shortRoots[0].Value);
        Assert.Equal(retained.Select(cell => cell.Value), reused.Select(cell => cell.Value));

        for (var index = 0; index < retained.Length; index++)
        {
            if (count != 0)
            {
                Assert.NotSame(previousRetained[index], retained[index]);
            }

            Assert.Same(previousReused[index], reused[index]);
        }
    }

    [Fact]
    public void AllocationBatchesRejectInvalidBounds()
    {
        var roots = AllocationLifetimeWorkload.CreateSlots(1);

        Assert.Throws<ArgumentOutOfRangeException>(() => AllocationLifetimeWorkload.Allocate(-1, roots));
        Assert.Throws<ArgumentOutOfRangeException>(() => AllocationLifetimeWorkload.Reuse(4097, roots));
        Assert.Throws<ArgumentOutOfRangeException>(() => AllocationLifetimeWorkload.Allocate(64, []));
    }

    [Theory]
    [InlineData(4096)]
    [InlineData(84960)]
    [InlineData(85008)]
    [InlineData(131072)]
    public void RepeatedLargeBufferVariantsProduceTheSameResult(int length)
    {
        var expected = 8L * length + 2 * Enumerable.Range(13, 8).Sum();

        Assert.Equal(expected, BufferPoolWorkload.AllocateRepeatedly(length));
        Assert.Equal(expected, BufferPoolWorkload.ProcessRepeatedly(new byte[length]));
    }
}
