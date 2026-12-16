namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class BufferPoolWorkloadTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(257)]
    [InlineData(131073)]
    public void PooledBufferMatchesNewArrayAndReturnsTheOriginalLease(int length)
    {
        const byte marker = 73;
        const byte untouched = 255;
        const int slack = 7;
        var pool = new TrackingPool(length + slack, untouched);

        var pooled = BufferPoolWorkload.RentAndProcess(pool, length, marker);
        var allocated = BufferPoolWorkload.AllocateAndProcess(length, marker);

        Assert.Equal(allocated, pooled);
        Assert.Equal(length == 0 ? 0 : (long)length + 2 * marker, pooled);
        Assert.Equal(length, pool.RequestedLength);
        Assert.Equal(1, pool.Rents);
        Assert.Equal(1, pool.Returns);
        Assert.Same(pool.Buffer, pool.ReturnedBuffer);
        Assert.True(pool.ClearRequested);
        Assert.All(pool.Buffer.AsSpan(0, length).ToArray(), value => Assert.Equal(marker, value));
        Assert.All(pool.Buffer.AsSpan(length).ToArray(), value => Assert.Equal(untouched, value));
    }

    [Theory]
    [InlineData(257)]
    [InlineData(131073)]
    public void RepeatedWorkOnARetainedLeaseMatchesAnOwnedArray(int length)
    {
        var pool = ArrayPool<byte>.Shared;
        var lease = pool.Rent(length);
        try
        {
            var allocated = BufferPoolWorkload.ProcessRepeatedly(new byte[length]);
            var pooled = BufferPoolWorkload.ProcessRepeatedly(lease.AsSpan(0, length));

            Assert.Equal(allocated, pooled);
        }
        finally
        {
            pool.Return(lease, clearArray: true);
        }
    }

    [Fact]
    public void FailureAfterRentStillReturnsTheOriginalLease()
    {
        // A test double supplies an undersized lease to force a failure while slicing.
        var pool = new TrackingPool(3, 0);

        Assert.Throws<ArgumentOutOfRangeException>(() => BufferPoolWorkload.RentAndProcess(pool, 4, 17));

        Assert.Equal(1, pool.Returns);
        Assert.Same(pool.Buffer, pool.ReturnedBuffer);
        Assert.True(pool.ClearRequested);
    }

    [Fact]
    public void InvalidLengthIsRejectedBeforeRent()
    {
        var pool = new TrackingPool(3, 0);

        Assert.Throws<ArgumentOutOfRangeException>(() => BufferPoolWorkload.RentAndProcess(pool, -1, 17));
        Assert.Throws<ArgumentOutOfRangeException>(() => BufferPoolWorkload.AllocateAndProcess(-1, 17));

        Assert.Equal(0, pool.Rents);
        Assert.Equal(0, pool.Returns);
    }

    private sealed class TrackingPool(int bufferLength, byte fill) : ArrayPool<byte>
    {
        public byte[] Buffer { get; } = Enumerable.Repeat(fill, bufferLength).ToArray();

        public byte[]? ReturnedBuffer { get; private set; }

        public int RequestedLength { get; private set; }

        public int Rents { get; private set; }

        public int Returns { get; private set; }

        public bool ClearRequested { get; private set; }

        public override byte[] Rent(int minimumLength)
        {
            RequestedLength = minimumLength;
            Rents++;
            return Buffer;
        }

        public override void Return(byte[] array, bool clearArray = false)
        {
            ReturnedBuffer = array;
            ClearRequested = clearArray;
            Returns++;
        }
    }
}
